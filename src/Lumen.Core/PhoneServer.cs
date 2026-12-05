using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace Lumen.Core;

/// <summary>
/// 6.2: Lumen on a phone or tablet. A small web server in the home network: the phone opens the address in its browser,
/// enters the PIN once and then sees the sidebar as a picture that is renewed every second (or several times a second
/// for animated designs). Only addresses of the own network are answered, the PIN is asked once per device (the
/// device then keeps a random key in a cookie), and after five wrong PINs the PIN is refused for a minute.
/// A plain socket server is used rather than HttpListener, which on Windows needs administrator rights for anything
/// but localhost.
/// </summary>
public sealed class PhoneServer : IDisposable
{
    public const int DefaultPort = 8765;
    private readonly Func<byte[]?> frame;
    private readonly Func<string> pin;
    private readonly Func<bool> smooth;
    private readonly ConcurrentDictionary<string, Device> devices = new();
    private TcpListener? listener;
    private CancellationTokenSource? stop;
    private int wrong; private DateTime lockedUntil = DateTime.MinValue;

    /// <summary>A phone or tablet that entered the PIN: what it is and when it last asked for a picture.</summary>
    public sealed record Device(string Key, string Name, DateTime LastSeen);

    /// <param name="frame">The current picture of the sidebar as PNG (null while none is ready).</param>
    /// <param name="pin">The PIN asked for once per device.</param>
    /// <param name="smooth">Whether the phone asks for several pictures a second.</param>
    /// <param name="known">Keys of devices that entered the PIN before (kept in the settings).</param>
    public PhoneServer(Func<byte[]?> frame, Func<string> pin, Func<bool> smooth, IEnumerable<string>? known = null)
    {
        this.frame = frame; this.pin = pin; this.smooth = smooth;
        foreach (var key in known ?? Array.Empty<string>()) devices[key] = new Device(key, "", DateTime.MinValue);
    }

    public int Port { get; private set; }
    public bool Running => listener != null;
    /// <summary>Raised when a device entered the right PIN (the settings keep its key).</summary>
    public event Action<string>? DeviceAdded;
    /// <summary>The devices that asked for a picture in the last 10 seconds.</summary>
    public IReadOnlyList<Device> Live => devices.Values.Where(d => DateTime.UtcNow - d.LastSeen < TimeSpan.FromSeconds(10)).OrderBy(d => d.Name).ToList();
    /// <summary>True while a device is watching, so the sidebar picture only needs to be drawn then.</summary>
    public bool Watched => devices.Values.Any(d => DateTime.UtcNow - d.LastSeen < TimeSpan.FromSeconds(5));

    public void Start(int port = DefaultPort)
    {
        if (listener != null) return;
        TcpListener l;
        // IPv4 and IPv6 together where the PC has IPv6, else IPv4 alone.
        try { l = new TcpListener(IPAddress.IPv6Any, port); l.Server.DualMode = true; l.Start(); }
        catch (SocketException e) when (e.SocketErrorCode is SocketError.AddressFamilyNotSupported or SocketError.ProtocolNotSupported) { l = new TcpListener(IPAddress.Any, port); l.Start(); } listener = l; Port = ((IPEndPoint)l.LocalEndpoint).Port; stop = new CancellationTokenSource();
        var token = stop.Token;
        _ = Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient client;
                try { client = await l.AcceptTcpClientAsync(token); } catch { break; }
                _ = Task.Run(() => Serve(client));
            }
        });
    }

    public void Stop()
    {
        stop?.Cancel(); try { listener?.Stop(); } catch { }
        listener = null; stop = null;
    }

    public void Dispose() => Stop();

    /// <summary>Forgets every device (a new PIN was made): each must enter the PIN again.</summary>
    public void ForgetDevices() => devices.Clear();

    /// <summary>Addresses of the own network: private IPv4 ranges, link-local and loopback, also as IPv6.</summary>
    public static bool IsLocal(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
        if (IPAddress.IsLoopback(address)) return true;
        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            var b = address.GetAddressBytes();
            return b[0] == 10 || (b[0] == 172 && b[1] >= 16 && b[1] <= 31) || (b[0] == 192 && b[1] == 168) || (b[0] == 169 && b[1] == 254);
        }
        if (address.AddressFamily == AddressFamily.InterNetworkV6)
            return address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || (address.GetAddressBytes()[0] & 0xFE) == 0xFC;
        return false;
    }

    /// <summary>The address of this PC in the home network (the first working network adapter with a gateway).</summary>
    public static string? HomeAddress()
    {
        try
        {
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up || nic.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel) continue;
                var props = nic.GetIPProperties();
                if (!props.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any))) continue;
                var ip = props.UnicastAddresses.FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork && IsLocal(a.Address));
                if (ip != null) return ip.Address.ToString();
            }
        }
        catch { }
        return null;
    }

    /// <summary>A new four-digit PIN.</summary>
    public static string NewPin() => RandomNumberGenerator.GetInt32(0, 10000).ToString("0000");

    private async Task Serve(TcpClient client)
    {
        using var _ = client;
        try
        {
            client.ReceiveTimeout = 5000; client.SendTimeout = 5000;
            var remote = ((IPEndPoint)client.Client.RemoteEndPoint!).Address;
            using var stream = client.GetStream();
            var request = await ReadHead(stream);
            if (request == null) return;
            if (!IsLocal(remote)) { await Send(stream, 403, "text/plain", Encoding.UTF8.GetBytes("Only devices in the same network.")); return; }
            var (method, path, headers) = request.Value;
            var cookie = headers.TryGetValue("cookie", out var c) ? c : "";
            var key = cookie.Split(';').Select(x => x.Trim()).FirstOrDefault(x => x.StartsWith("lumen="))?[6..] ?? "";
            bool known = key.Length > 0 && devices.ContainsKey(key);
            string agent = headers.TryGetValue("user-agent", out var ua) ? ua : "";
            var query = path.Contains('?') ? path[(path.IndexOf('?') + 1)..] : ""; path = path.Split('?')[0];
            if (method == "POST" && path == "/pin")
            {
                var body = headers.TryGetValue("x-body", out var b) ? b : "";
                var given = body.Split('&').Select(p => p.Split('=')).FirstOrDefault(p => p[0] == "pin")?.ElementAtOrDefault(1) ?? "";
                if (DateTime.UtcNow < lockedUntil) { await Send(stream, 429, "text/plain", Encoding.UTF8.GetBytes("wait")); return; }
                if (given != pin()) { if (++wrong >= 5) { lockedUntil = DateTime.UtcNow.AddMinutes(1); wrong = 0; } await Send(stream, 401, "text/plain", Encoding.UTF8.GetBytes("wrong")); return; }
                wrong = 0;
                var fresh = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
                devices[fresh] = new Device(fresh, DeviceName(agent), DateTime.UtcNow);
                DeviceAdded?.Invoke(fresh);
                await Send(stream, 200, "text/plain", Encoding.UTF8.GetBytes("ok"), $"Set-Cookie: lumen={fresh}; Path=/; Max-Age=31536000; HttpOnly; SameSite=Strict\r\n");
                return;
            }
            if (path == "/frame")
            {
                if (!known) { await Send(stream, 401, "text/plain", Encoding.UTF8.GetBytes("pin")); return; }
                devices[key] = devices[key] with { LastSeen = DateTime.UtcNow, Name = devices[key].Name.Length > 0 ? devices[key].Name : DeviceName(agent) };
                var png = frame();
                if (png == null) { await Send(stream, 503, "text/plain", Encoding.UTF8.GetBytes("starting")); return; }
                await Send(stream, 200, "image/png", png, "Cache-Control: no-store\r\n");
                return;
            }
            if (path == "/" || path == "/index.html")
            {
                await Send(stream, 200, "text/html; charset=utf-8", Encoding.UTF8.GetBytes(Page(known, smooth())), "Cache-Control: no-store\r\n");
                return;
            }
            await Send(stream, 404, "text/plain", Encoding.UTF8.GetBytes("not found"));
        }
        catch { }
    }

    /// <summary>A short name for the device from its browser: "iPhone · Safari", "Android · Chrome" …</summary>
    public static string DeviceName(string agent)
    {
        string device = agent.Contains("iPhone") ? "iPhone" : agent.Contains("iPad") ? "iPad" : agent.Contains("Android") ? (agent.Contains("Mobile") ? "Android phone" : "Android tablet")
            : agent.Contains("Windows") ? "Windows" : agent.Contains("Mac OS") ? "Mac" : "Device";
        string browser = agent.Contains("Edg/") ? "Edge" : agent.Contains("Firefox") ? "Firefox" : agent.Contains("Chrome") || agent.Contains("CriOS") ? "Chrome" : agent.Contains("Safari") ? "Safari" : "Browser";
        return device + " · " + browser;
    }

    private static async Task<(string Method, string Path, Dictionary<string, string> Headers)?> ReadHead(NetworkStream stream)
    {
        var buffer = new byte[8192]; int total = 0; int end = -1;
        while (total < buffer.Length)
        {
            int n = await stream.ReadAsync(buffer.AsMemory(total, buffer.Length - total));
            if (n <= 0) break; total += n;
            end = IndexOf(buffer, total);
            if (end >= 0) break;
        }
        if (end < 0) return null;
        var head = Encoding.ASCII.GetString(buffer, 0, end).Split("\r\n");
        var first = head[0].Split(' ');
        if (first.Length < 2) return null;
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in head.Skip(1)) { int i = line.IndexOf(':'); if (i > 0) headers[line[..i].Trim().ToLowerInvariant()] = line[(i + 1)..].Trim(); }
        if (headers.TryGetValue("content-length", out var len) && int.TryParse(len, out var length) && length is > 0 and < 1024)
        {
            var body = new byte[length]; int have = Math.Min(length, total - end - 4);
            Array.Copy(buffer, end + 4, body, 0, have);
            while (have < length) { int n = await stream.ReadAsync(body.AsMemory(have, length - have)); if (n <= 0) break; have += n; }
            headers["x-body"] = Encoding.ASCII.GetString(body, 0, have);
        }
        return (first[0], first[1], headers);
    }

    private static int IndexOf(byte[] b, int count)
    {
        for (int i = 3; i < count; i++) if (b[i - 3] == '\r' && b[i - 2] == '\n' && b[i - 1] == '\r' && b[i] == '\n') return i - 3;
        return -1;
    }

    private static async Task Send(NetworkStream stream, int status, string type, byte[] body, string extra = "")
    {
        string reason = status switch { 200 => "OK", 401 => "Unauthorized", 403 => "Forbidden", 404 => "Not Found", 429 => "Too Many Requests", _ => "Service Unavailable" };
        var head = Encoding.ASCII.GetBytes($"HTTP/1.1 {status} {reason}\r\nContent-Type: {type}\r\nContent-Length: {body.Length}\r\n{extra}Connection: close\r\n\r\n");
        await stream.WriteAsync(head); await stream.WriteAsync(body); await stream.FlushAsync();
    }

    /// <summary>The page on the phone: the PIN form, or the sidebar filling the screen (renewed by the browser), with the screen kept on.</summary>
    private static string Page(bool known, bool smooth) => $$$"""
<!DOCTYPE html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover">
<meta name="apple-mobile-web-app-capable" content="yes"><meta name="theme-color" content="#000"><title>Lumen</title>
<style>html,body{margin:0;height:100%;background:#000;color:#e8ecf2;font-family:system-ui,sans-serif;overflow:hidden}
#top{position:fixed;top:0;left:0;right:0;font-size:12px;letter-spacing:1px;color:#9aa4b2;text-align:center;padding:calc(env(safe-area-inset-top) + 6px) 0 4px}
#top b{color:#3ddc84}#v{position:fixed;inset:calc(env(safe-area-inset-top) + 26px) 0 env(safe-area-inset-bottom) 0;display:flex;align-items:center;justify-content:center}
#v img{max-width:100%;max-height:100%;object-fit:contain}#pin{display:flex;flex-direction:column;align-items:center;justify-content:center;height:100%;gap:16px}
input{font-size:34px;letter-spacing:12px;width:180px;text-align:center;background:#111;color:#ffc531;border:1px solid #444;border-radius:10px;padding:8px}
button{font-size:18px;padding:10px 28px;border-radius:10px;border:0;background:#2f7bf5;color:#fff}#msg{color:#ff6a6a;min-height:20px}</style></head><body>
{{{(known ? """<div id="top">LUMEN · <span id="pc"></span> <b>● LIVE</b></div><div id="v"><img id="f" alt=""></div>""" :
"""<div id="pin"><div>LUMEN</div><div style="font-size:14px;color:#9aa4b2">Enter the PIN shown in Lumen → Settings → Extras</div><input id="p" inputmode="numeric" maxlength="4" autofocus><button onclick="go()">OK</button><div id="msg"></div><div style="font-size:12px;color:#777">Only once per device.</div></div>""")}}}
<script>
async function go(){const r=await fetch('/pin',{method:'POST',headers:{'Content-Type':'application/x-www-form-urlencoded'},body:'pin='+encodeURIComponent(document.getElementById('p').value)});
 if(r.ok)location.reload();else document.getElementById('msg').textContent=r.status==429?'Too many tries – wait a minute.':'Wrong PIN';}
const img=document.getElementById('f');
if(img){const gap={{{(smooth ? 120 : 1000)}}};let wake=null;
 async function keep(){try{wake=await navigator.wakeLock.request('screen')}catch(e){}}keep();document.addEventListener('visibilitychange',()=>{if(document.visibilityState==='visible')keep()});
 async function next(){try{const r=await fetch('/frame?'+Date.now(),{cache:'no-store'});if(r.status==401){location.reload();return}
  if(r.ok){const b=await r.blob();const u=URL.createObjectURL(b);img.onload=()=>URL.revokeObjectURL(u);img.src=u}}catch(e){}setTimeout(next,gap)}next();}
</script></body></html>
""";
}
