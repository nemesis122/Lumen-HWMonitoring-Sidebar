using System.Net;
using System.Net.Http;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.2: Lumen on a phone – a small web server in the home network with a PIN asked once per device.</summary>
public class PhoneServerTests
{
    private static readonly byte[] Png = { 0x89, 0x50, 0x4E, 0x47, 1, 2, 3 };

    private static (PhoneServer Server, HttpClient Client, CookieContainer Cookies) Start(string pin = "4827", IEnumerable<string>? known = null, bool smooth = false)
    {
        var server = new PhoneServer(() => Png, () => pin, () => smooth, known);
        server.Start(0);
        var cookies = new CookieContainer();
        var client = new HttpClient(new HttpClientHandler { CookieContainer = cookies, UseProxy = false }) { BaseAddress = new Uri($"http://127.0.0.1:{server.Port}"), Timeout = TimeSpan.FromSeconds(10) };
        return (server, client, cookies);
    }

    private static Task<HttpResponseMessage> Pin(HttpClient c, string pin) => c.PostAsync("/pin", new FormUrlEncodedContent(new Dictionary<string, string> { ["pin"] = pin }));

    [Fact]
    public async Task A_new_device_sees_the_pin_form_and_no_picture()
    {
        var (server, c, _) = Start();
        using (server) using (c)
        {
            var page = await c.GetStringAsync("/");
            Assert.Contains("Enter the PIN", page);
            Assert.DoesNotContain("● LIVE", page);
            Assert.Equal(HttpStatusCode.Unauthorized, (await c.GetAsync("/frame")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await c.GetAsync("/nothing")).StatusCode);
        }
    }

    [Fact]
    public async Task The_right_pin_gives_the_device_a_key_and_the_live_picture()
    {
        var (server, c, cookies) = Start();
        using (server) using (c)
        {
            string? added = null; server.DeviceAdded += k => added = k;
            Assert.Equal(HttpStatusCode.Unauthorized, (await Pin(c, "1111")).StatusCode);
            Assert.Null(added);
            Assert.Equal(HttpStatusCode.OK, (await Pin(c, "4827")).StatusCode);
            Assert.NotNull(added);
            Assert.Equal(32, added!.Length);
            Assert.Equal(added, cookies.GetCookies(c.BaseAddress!)["lumen"]!.Value);
            Assert.Contains("● LIVE", await c.GetStringAsync("/"));
            var frame = await c.GetAsync("/frame");
            Assert.Equal(HttpStatusCode.OK, frame.StatusCode);
            Assert.Equal("image/png", frame.Content.Headers.ContentType!.MediaType);
            Assert.Equal(Png, await frame.Content.ReadAsByteArrayAsync());
            Assert.True(server.Watched);
            Assert.Single(server.Live);
        }
    }

    [Fact]
    public async Task Five_wrong_pins_lock_the_pin_for_a_while()
    {
        var (server, c, _) = Start();
        using (server) using (c)
        {
            for (int i = 0; i < 5; i++) Assert.Equal(HttpStatusCode.Unauthorized, (await Pin(c, "0000")).StatusCode);
            Assert.Equal((HttpStatusCode)429, (await Pin(c, "4827")).StatusCode);
        }
    }

    [Fact]
    public async Task A_device_known_from_the_settings_needs_no_pin_until_a_new_pin_is_made()
    {
        const string key = "0123456789abcdef0123456789abcdef";
        var (server, c, cookies) = Start(known: new[] { key });
        using (server) using (c)
        {
            cookies.Add(c.BaseAddress!, new Cookie("lumen", key));
            Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/frame")).StatusCode);
            server.ForgetDevices();
            Assert.Equal(HttpStatusCode.Unauthorized, (await c.GetAsync("/frame")).StatusCode);
        }
    }

    [Fact]
    public async Task Smooth_motion_asks_for_several_pictures_a_second()
    {
        var (server, c, _) = Start(smooth: true, known: new[] { "0123456789abcdef0123456789abcdef" });
        using (server) using (c)
        {
            c.DefaultRequestHeaders.Add("Cookie", "lumen=0123456789abcdef0123456789abcdef");
            Assert.Contains("const gap=120", await c.GetStringAsync("/"));
        }
    }

    [Fact]
    public void A_stopped_server_does_not_listen()
    {
        var (server, c, _) = Start();
        int port = server.Port;
        server.Stop(); c.Dispose();
        Assert.False(server.Running);
        using var probe = new System.Net.Sockets.TcpClient();
        Assert.ThrowsAny<Exception>(() => probe.Connect(IPAddress.Loopback, port));
    }

    [Theory]
    [InlineData("192.168.1.23", true)] [InlineData("10.0.0.5", true)] [InlineData("172.16.4.1", true)] [InlineData("172.31.255.1", true)]
    [InlineData("169.254.3.3", true)] [InlineData("127.0.0.1", true)] [InlineData("::1", true)] [InlineData("fe80::1", true)] [InlineData("fd12::1", true)]
    [InlineData("::ffff:192.168.0.9", true)] [InlineData("8.8.8.8", false)] [InlineData("172.32.0.1", false)] [InlineData("100.64.0.1", false)]
    [InlineData("2001:db8::1", false)] [InlineData("::ffff:1.1.1.1", false)]
    public void Only_the_home_network_is_answered(string address, bool local) => Assert.Equal(local, PhoneServer.IsLocal(IPAddress.Parse(address)));

    [Theory]
    [InlineData("Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) AppleWebKit/605.1.15 Version/17.0 Mobile/15E148 Safari/604.1", "iPhone · Safari")]
    [InlineData("Mozilla/5.0 (Linux; Android 14; Pixel 8) AppleWebKit/537.36 Chrome/120.0 Mobile Safari/537.36", "Android phone · Chrome")]
    [InlineData("Mozilla/5.0 (Linux; Android 13; SM-X700) AppleWebKit/537.36 Chrome/120.0 Safari/537.36", "Android tablet · Chrome")]
    public void Devices_get_a_short_name(string agent, string name) => Assert.Equal(name, PhoneServer.DeviceName(agent));

    [Fact]
    public void The_settings_keep_a_four_digit_pin_a_valid_port_and_only_real_device_keys()
    {
        var s = Settings.Starter();
        Assert.False(s.PhoneEnabled);
        s.PhonePin = "12a"; s.PhonePort = 80; s.PhoneDevices = new List<string> { "nope", "0123456789abcdef0123456789abcdef", "0123456789abcdef0123456789abcdef" };
        Settings.Normalize(s);
        Assert.Matches("^[0-9]{4}$", s.PhonePin);
        Assert.Equal(PhoneServer.DefaultPort, s.PhonePort);
        Assert.Equal(new[] { "0123456789abcdef0123456789abcdef" }, s.PhoneDevices);
        string pin = s.PhonePin; Settings.Normalize(s);
        Assert.Equal(pin, s.PhonePin);
        Assert.Matches("^[0-9]{4}$", PhoneServer.NewPin());
    }

    private static SettingsWindow Extras(Settings s)
    {
        typeof(SettingsWindow).GetField("pageIndex", BindingFlags.NonPublic | BindingFlags.Static)!.SetValue(null, 4);
        var win = new SettingsWindow(s, Palette.For(true, false), () => { }, () => new[] { "Demo" }, new IntegratedGraphicsOptionTests.TestPlatform());
        typeof(SettingsWindow).GetMethod("Build", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(win, null);
        Dispatcher.UIThread.RunJobs();
        return win;
    }

    [Fact]
    public void Switched_on_the_extras_show_the_qr_code_and_the_pin() => UiHost.Run(() =>
    {
        SettingsWindow.Phone = null; SettingsWindow.PhoneAddressForPreview = "http://192.168.1.23:8765";
        var s = Settings.Starter(); s.PhonePin = "4827";
        var off = Extras(s);
        try { Assert.DoesNotContain(off.GetLogicalDescendants(), c => (c as Control)?.Tag as string == "phone-qr"); }
        finally { off.Close(); }
        s.PhoneEnabled = true;
        var on = Extras(s);
        try
        {
            var all = on.GetLogicalDescendants().OfType<Control>().ToList();
            Assert.Contains(all, c => c.Tag as string == "phone-qr");
            Assert.Equal("4 8 2 7", all.OfType<TextBlock>().Single(t => t.Tag as string == "phone-pin").Text);
            Assert.Equal("http://192.168.1.23:8765", all.OfType<TextBlock>().Single(t => t.Tag as string == "phone-address").Text);
            var newPin = all.OfType<Button>().Single(b => b.Tag as string == "phone-new-pin");
            s.PhoneDevices.Add("0123456789abcdef0123456789abcdef");
            newPin.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            Assert.Empty(s.PhoneDevices);
            Assert.Matches("^[0-9]{4}$", s.PhonePin);
        }
        finally { on.Close(); SettingsWindow.PhoneAddressForPreview = null; }
        return true;
    });
}
