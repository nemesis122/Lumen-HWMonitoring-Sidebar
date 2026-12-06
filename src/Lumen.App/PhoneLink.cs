using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// 6.2: connects the sidebar with the phone server. While a phone is watching, the sidebar is drawn into a picture
/// once a second (or about eight times a second with smooth motion); nobody watching costs nothing.
/// </summary>
public sealed class PhoneLink : IDisposable
{
    private readonly Settings settings;
    private readonly Action save;
    private readonly DispatcherTimer timer = new DispatcherTimer();
    private PhoneServer? server;
    private int port;
    private volatile byte[]? frame;

    public PhoneLink(Settings settings, Action save)
    {
        this.settings = settings; this.save = save;
        timer.Tick += (_, _) => Draw();
    }

    /// <summary>The sidebar content to draw (set again after every rebuild).</summary>
    public Control? Source { get; set; }
    private Window? phoneWindow;
    private SidebarView? phoneView;
    private string phoneBuiltFor = "";

    /// <summary>The phone's own design, drawn by a second, hidden sidebar in phone size (none = the sidebar itself).</summary>
    public SidebarView? PhoneView => phoneView;

    /// <summary>A copy of the settings for the phone: its design, one column in phone size.</summary>
    public static Settings? PhoneSettings(Settings settings)
    {
        if (string.IsNullOrEmpty(settings.PhoneDesign) || !Enum.TryParse<WidgetStyle>(settings.PhoneDesign, out var style)) return null;
        var copy = System.Text.Json.JsonSerializer.Deserialize<Settings>(System.Text.Json.JsonSerializer.Serialize(settings))!;
        Settings.Normalize(copy);
        DesignWidgetSelection.Apply(copy, style);
        copy.FullScreen = false; copy.Floating = false; copy.Edge = Edge.Left; copy.Columns = 1;
        copy.PhoneEnabled = false;
        return copy;
    }

    /// <summary>Builds (or drops) the phone's own sidebar after the settings changed.</summary>
    public void Refresh(Palette palette, Snapshot? last, History history)
    {
        var phone = server != null ? PhoneSettings(settings) : null;
        if (phone == null) { DropPhone(); return; }
        string key = System.Text.Json.JsonSerializer.Serialize(phone) + palette.Dark;
        if (key == phoneBuiltFor && phoneView != null) return;
        phoneBuiltFor = key;
        phoneView = new SidebarView(phone, palette, growValues: false);
        phoneWindow ??= new Window
        {
            Width = 420, Height = 910, ShowInTaskbar = false, ShowActivated = false, SystemDecorations = SystemDecorations.None,
            WindowStartupLocation = WindowStartupLocation.Manual, Position = new PixelPoint(-30000, -30000), Title = "Lumen phone",
            Background = Palette.Brush(palette.Surface)
        };
        phoneWindow.Background = Palette.Brush(palette.Surface);
        phoneWindow.Content = phoneView;
        if (!phoneWindow.IsVisible) phoneWindow.Show();
        if (last != null) phoneView.Update(last, history);
        frame = null;
    }

    /// <summary>New values for the phone's own sidebar.</summary>
    public void Update(Snapshot snapshot, History history) { if (server != null && server.Watched) phoneView?.Update(snapshot, history); }

    private void DropPhone()
    {
        phoneWindow?.Close(); phoneWindow = null; phoneView = null; phoneBuiltFor = "";
    }
    public PhoneServer? Server => server;
    /// <summary>Why the server could not start (the port is taken …), shown in the settings.</summary>
    public string? Problem { get; private set; }

    /// <summary>Starts, restarts or stops the server to match the settings.</summary>
    public void Apply()
    {
        if (!settings.PhoneEnabled) { Stop(); return; }
        if (server != null && port == settings.PhonePort) { timer.Interval = Gap; return; }
        Stop();
        try
        {
            var s = new PhoneServer(() => frame, () => settings.PhonePin, () => settings.PhoneSmooth, settings.PhoneDevices);
            s.DeviceAdded += key => Dispatcher.UIThread.Post(() => { settings.PhoneDevices.Add(key); Settings.Normalize(settings); save(); });
            s.Start(settings.PhonePort);
            server = s; port = settings.PhonePort; Problem = null;
            timer.Interval = Gap; timer.Start();
        }
        catch (Exception e) { Problem = e.Message; server = null; }
    }

    private TimeSpan Gap => TimeSpan.FromMilliseconds(settings.PhoneSmooth ? 120 : 1000);

    /// <summary>A new PIN: every device must enter it again.</summary>
    public void NewPin()
    {
        settings.PhonePin = PhoneServer.NewPin();
        settings.PhoneDevices.Clear();
        server?.ForgetDevices();
        save();
    }

    /// <summary>The address the phone opens, or null without a home network.</summary>
    public string? Address => PhoneServer.HomeAddress() is string ip ? $"http://{ip}:{settings.PhonePort}" : null;

    private void Draw()
    {
        Control? source = (Control?)phoneView ?? Source;
        if (server == null || source == null) return;
        // The first picture is drawn at once so the phone does not wait; later ones only while someone watches.
        if (frame != null && !server.Watched) return;
        frame = Picture(source);
    }

    /// <summary>The control drawn sharp (twice the size) as PNG.</summary>
    public static byte[]? Picture(Control control)
    {
        var size = control.Bounds.Size;
        if (size.Width < 1 || size.Height < 1) return null;
        try
        {
            using var bitmap = new RenderTargetBitmap(new PixelSize((int)Math.Ceiling(size.Width * 2), (int)Math.Ceiling(size.Height * 2)), new Vector(192, 192));
            bitmap.Render(control);
            using var stream = new MemoryStream();
            bitmap.Save(stream);
            return stream.ToArray();
        }
        catch { return null; }
    }

    private void Stop()
    {
        timer.Stop(); server?.Dispose(); server = null; frame = null; DropPhone();
    }

    public void Dispose() => Stop();
}
