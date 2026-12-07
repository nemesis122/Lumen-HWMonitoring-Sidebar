using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>
/// 6.3.1, on request (LUMEN_STABLE_AUDIT = folder): every design while the readings jump the way a real PC does –
/// network and drives from 0 B/s to 980 Mbit/s (every unit), loads from 2 to 100 %, temperatures, fans that stop and
/// start. A label that keeps its text must keep its place: it lists labels that move sideways or up and down, and widgets
/// whose top or bottom moves, between updates. LUMEN_STABLE_STYLES limits the designs, LUMEN_SHARD = i/n splits them.
/// </summary>
public class StabilityAuditTests
{
    private static Snapshot Step(Snapshot b, int i)
    {
        double[] rate = { 0, 6, 961, 4_600, 3_800_000, 125_000_000, 980, 61_000 };
        double[] load = { 2, 37, 100, 9, 64, 100, 5, 48 };
        double r = rate[i % rate.Length], l = load[i % load.Length], u = rate[(i + 3) % rate.Length];
        var cpu = b.Cpu! with { Load = l, Temperature = 30 + .69 * l, CoreLoads = b.Cpu!.CoreLoads.Select((_, k) => (l * (k % 3 + 1) / 3.0) % 100.0).ToArray(), PowerW = 20 + 1.4 * l, ClockMhz = 3000 + 18 * l };
        var gpus = b.Gpus.Select(g => g with { Load = l, Temperature = 30 + .6 * l, PowerW = 10 + 3 * l, FanRpm = l < 20 ? 0 : 600 + 30 * l }).ToArray();
        var fans = b.Fans?.Select((f, k) => f with { Rpm = f.Rpm <= 0 ? 0 : (i % 3 == 0 && k == 1 ? 0 : 300 + 55 * l) }).ToArray();
        var net = b.Network! with { DownloadBytesPerSecond = r, UploadBytesPerSecond = u };
        var disks = b.Disks.Select(d => d with { ReadBytesPerSecond = u, WriteBytesPerSecond = r }).ToArray();
        return b with { Cpu = cpu, Gpus = gpus, Fans = fans!, Network = net, Disks = disks };
    }

    [Fact]
    public void Lists_on_request() => UiHost.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("LUMEN_STABLE_AUDIT") is not { Length: > 0 } folder) return true;
        Directory.CreateDirectory(folder);
        var styles = Environment.GetEnvironmentVariable("LUMEN_STABLE_STYLES") is { Length: > 0 } only
            ? only.Split(',').Select(Enum.Parse<WidgetStyle>).ToList() : Settings.Selectable.ToList();
        var shard = Environment.GetEnvironmentVariable("LUMEN_SHARD") is { Length: > 0 } sh ? sh.Split('/').Select(int.Parse).ToArray() : new[] { 0, 1 };
        styles = styles.Where((_, k) => k % shard[1] == shard[0]).ToList();
        bool enabled = Motion.Enabled, animate = MotionClock.Animate;
        Motion.Enabled = false; MotionClock.Animate = false;
        var lines = new List<string>(); int checkedCount = 0;
        L.Use("en");
        foreach (var style in styles)
        foreach (var essentials in new[] { false, true })
        {
            try
            {
                if (AioDesigns.Contains(style) && AioDesigns.Desktop(style) && essentials) continue;
                var (b, h) = HardwareVariants.For("big-rig");
                var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); s.Width = 340; s.Essentials = essentials; s.EssentialsLarge = essentials && Environment.GetEnvironmentVariable("LUMEN_STABLE_LARGE") == "1";
                s.Pages = 1; foreach (var w in s.Widgets) w.Page = 1;
                var hardware = new[] { WidgetKind.Cpu, WidgetKind.Gpu, WidgetKind.Memory, WidgetKind.Drives, WidgetKind.Network, WidgetKind.Cooling, WidgetKind.Overview };
                foreach (var w in s.Widgets) if (!hardware.Contains(w.Kind)) w.Visible = false;
                bool desk = AioDesigns.Contains(style) && AioDesigns.Desktop(style);
                if (desk) { s.FullScreen = true; s.Columns = 1; }
                Settings.Normalize(s);
                var view = new SidebarView(s, Palette.For(s, true, null));
                var window = new Window { Width = desk ? 1920 : SidebarView.WindowWidth(s), Height = desk ? 1080 : 1300, Content = view };
                window.Show();
                // One round first: a fan or drive that was never seen running is not shown yet, as on a real PC after start.
                for (int k = 0; k < 8; k++) { view.Update(Step(b, k), h); Dispatcher.UIThread.RunJobs(); }
                var seen = new Dictionary<string, List<Rect>>();
                var cards = new Dictionary<int, List<(double Top, double Bottom)>>();
                for (int i = 0; i < 8; i++)
                {
                    view.Update(Step(b, i), h); Dispatcher.UIThread.RunJobs(); window.CaptureRenderedFrame();
                    var texts = view.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible && !string.IsNullOrWhiteSpace(t.Text)).ToList();
                    foreach (var g in texts.GroupBy(t => t.Text!))
                    {
                        int n = 0;
                        foreach (var t in g)
                        {
                            if (t.TransformToVisual(view) is not { } m) continue;
                            var key = g.Key + "#" + n++;
                            if (!seen.TryGetValue(key, out var list)) seen[key] = list = new();
                            list.Add(new Rect(t.Bounds.Size).TransformToAABB(m));
                        }
                    }
                    int c = 0;
                    foreach (var card in view.GetVisualDescendants().OfType<Control>().Where(x => x.IsEffectivelyVisible && (x is Card || x is SummaryTile || x is OverviewTile || x is AioTile)))
                    {
                        var p = card.TranslatePoint(default, view); if (p == null) continue;
                        if (!cards.TryGetValue(c, out var l)) cards[c] = l = new();
                        l.Add((p.Value.Y, p.Value.Y + card.Bounds.Height)); c++;
                    }
                }
                string tag = $"{style}\t{(essentials ? "ess" : "plain")}";
                foreach (var (key, rects) in seen)
                {
                    if (rects.Count < 8) continue;                      // only labels that keep their text all the time
                    string text = key[..key.LastIndexOf('#')];
                    if (text.Any(char.IsDigit) || text.Trim().Length < 2 || text.StartsWith(' ')) continue;   // " %": a unit that follows its number
                    double dx = rects.Max(r => r.X) - rects.Min(r => r.X), dy = rects.Max(r => r.Y) - rects.Min(r => r.Y);
                    if (dx > 1.5) lines.Add($"{tag}\tsideways\t{dx:0.0}\t{text}");
                    if (dy > 1.5) lines.Add($"{tag}\tupdown\t{dy:0.0}\t{text}");
                }
                foreach (var (k, list) in cards)
                {
                    if (list.Count < 8) continue;
                    double dt = list.Max(x => x.Top) - list.Min(x => x.Top), db = list.Max(x => x.Bottom) - list.Min(x => x.Bottom);
                    if (dt > 2 || db > 2) lines.Add($"{tag}\twidget\t{Math.Max(dt, db):0.0}\twidget {k}");
                }
                window.Close(); checkedCount++;
            }
            catch (Exception e) { lines.Add($"{style}\t{(essentials ? "ess" : "plain")}\terror\t0\t{e.GetType().Name}: {e.Message}"); }
        }
        Motion.Enabled = enabled; MotionClock.Animate = animate;
        File.WriteAllLines(Path.Combine(folder, $"stable-{shard[0]}.tsv"), lines); File.WriteAllText(Path.Combine(folder, $"checked-{shard[0]}.txt"), $"{styles.Count} designs, {checkedCount} views");
        return true;
    }, 3600);
}

public class StabilityPictures
{
    [Fact]
    public void Draws_on_request() => UiHost.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("LUMEN_STABLE_PICS") is not { Length: > 0 } spec) return true;
        var parts = spec.Split(':'); var style = Enum.Parse<WidgetStyle>(parts[0]); var folder = parts[1];
        Directory.CreateDirectory(folder);
        bool enabled = Motion.Enabled; Motion.Enabled = false;
        L.Use("en");
        var (b, h) = HardwareVariants.For("big-rig");
        var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); s.Width = 340; s.Essentials = parts.Length > 2 && parts[2] == "ess"; s.Pages = 1; foreach (var w in s.Widgets) w.Page = 1;
        var hardware = new[] { WidgetKind.Cpu, WidgetKind.Gpu, WidgetKind.Memory, WidgetKind.Drives, WidgetKind.Network, WidgetKind.Cooling, WidgetKind.Overview };
        foreach (var w in s.Widgets) if (!hardware.Contains(w.Kind)) w.Visible = false;
        Settings.Normalize(s);
        var view = new SidebarView(s, Palette.For(s, true, null));
        var window = new Window { Width = SidebarView.WindowWidth(s), Height = 1300, Content = view }; window.Show();
        var step = typeof(StabilityAuditTests).GetMethod("Step", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
        for (int i = 0; i < 8; i++)
        {
            for (int k = 0; k < 2; k++) { view.Update((Snapshot)step.Invoke(null, new object[] { b, i })!, h); Dispatcher.UIThread.RunJobs(); }
            using var f = window.CaptureRenderedFrame(); f?.Save(Path.Combine(folder, $"s{i}.png"));
        }
        Motion.Enabled = enabled; window.Close();
        return true;
    });
}
