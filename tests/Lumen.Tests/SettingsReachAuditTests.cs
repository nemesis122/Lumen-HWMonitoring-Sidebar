using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>
/// 6.2, on request (LUMEN_REACH_AUDIT = folder): does every design follow the settings? For the whole sidebar in each design it
/// lists texts that cannot be read in the dark or the light theme (text colour too close to what is behind it), texts that do
/// not grow with "Text size", and widgets whose graphics do not grow with "Graphic size".
/// </summary>
public class SettingsReachAuditTests
{
    [Fact]
    public void Lists_settings_that_do_not_reach_a_design_on_request() => UiHost.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("LUMEN_REACH_AUDIT") is not { Length: > 0 } folder) return true;
        Directory.CreateDirectory(folder);
        var styles = Environment.GetEnvironmentVariable("LUMEN_REACH_STYLES") is { Length: > 0 } only
            ? only.Split(',').Select(Enum.Parse<WidgetStyle>).ToList() : Settings.Selectable.ToList();
        var shard = Environment.GetEnvironmentVariable("LUMEN_SHARD") is { Length: > 0 } sh ? sh.Split('/').Select(int.Parse).ToArray() : new[] { 0, 1 };
        styles = styles.Where((_, i) => i % shard[1] == shard[0]).ToList();
        var lines = new List<string>();
        var log = System.IO.Path.Combine(folder, $"reach-{shard[0]}.tsv");
        Motion.Enabled = false; MotionClock.Animate = false;
        foreach (var style in styles)
        {
            try
            {
                // Themes: every text stands out from what is drawn behind it.
                foreach (var theme in new[] { ThemeMode.Dark, ThemeMode.Light })
                    Measure(style, s => s.Theme = theme, (view, window) => Contrast(view, $"{style}\t{theme}", lines));
                // Text size and graphic size.
                var baseTexts = new List<(string Text, double Size)>(); var baseArt = new Dictionary<string, double>();
                var fractions = new Dictionary<string, double>();
                Measure(style, _ => { }, (view, _) => { baseTexts = Texts(view); baseArt = Art(view); fractions = new(Fractions); });
                var bigTexts = new List<(string Text, double Size)>();
                Measure(style, s => s.TextScale = 1.4, (view, _) => bigTexts = Texts(view));
                foreach (var g in baseTexts.GroupBy(t => t.Text))
                {
                    var after = bigTexts.Where(t => t.Text == g.Key).Select(t => t.Size).ToList();
                    if (after.Count == 0) continue;
                    double before = g.Max(t => t.Size), now = after.Max();
                    if (now < before * 1.12 && g.Key is not ("DEMO" or "HW" or "INFO") && !AioDesigns.Desktop(style)) lines.Add($"{style}\ttext-size\t{before:0.0}→{now:0.0}px\t{g.Key}");
                }
                var bigArt = new Dictionary<string, double>();
                Measure(style, s => { foreach (var w in s.Widgets) w.GraphicScale = 1.6; }, (view, _) => bigArt = Art(view));
                foreach (var (widget, area) in baseArt)
                {
                    double now = bigArt.GetValueOrDefault(widget);
                    if (area > 200 && now < area * 1.2 && fractions.GetValueOrDefault(widget) < .8) lines.Add($"{style}\tgraphic-size\t{area:0}→{now:0}px² (widest {fractions.GetValueOrDefault(widget):P0})\t{widget}");
                }
            }
            catch (Exception e) { lines.Add($"{style}\terror\t{e.GetType().Name}\t{e.Message}"); }
            File.WriteAllLines(log, lines);
        }
        Motion.Enabled = true; MotionClock.Animate = true;
        lines.Add($"#\tchecked {Checked} texts for contrast");
        File.WriteAllLines(log, lines);
        return true;
    }, 7200);

    private static void Measure(WidgetStyle style, Action<Settings> change, Action<SidebarView, Window> look)
    {
        var (snap, h) = HardwareVariants.For("demo");
        SidebarView view; Window window;
        if (AioDesigns.Desktop(style)) (view, window) = DeskDesignTests.Show(style, "demo", new Size(1920, 1040), s => { change(s); });
        else
        {
            var s = Settings.Starter();
            DesignWidgetSelection.Apply(s, style);
            s.Pages = 1; foreach (var w in s.Widgets) w.Page = 1;
            s.FullScreen = false; s.Floating = false; s.Glass = false; s.Width = 340; s.Columns = 1;
            change(s);
            Settings.Normalize(s);
            view = new SidebarView(s, Palette.For(s, s.Theme != ThemeMode.Light, null));
            window = new Window { Width = SidebarView.WindowWidth(s), Height = 3600, Content = view };
            window.Show();
            for (int i = 0; i < 3; i++) { view.Update(snap, h); Dispatcher.UIThread.RunJobs(); }
        }
        try { look(view, window); } finally { window.Close(); Dispatcher.UIThread.RunJobs(); }
    }

    private static IEnumerable<TextBlock> Visible(Control root) => root.GetLogicalDescendants().OfType<TextBlock>()
        .Where(t => !string.IsNullOrWhiteSpace(t.Text) && SensorDetails.Visible(t, root) && t.Bounds.Width > 0 && t.Bounds.Height > 0);

    private static double Scale(Visual v, Visual root) => v.TransformToVisual(root) is { } m ? Math.Sqrt(Math.Abs(m.M11 * m.M22 - m.M12 * m.M21)) : 1;

    private static List<(string Text, double Size)> Texts(SidebarView view) => Visible(view).Select(t => (t.Text!, t.FontSize * Scale(t, view))).ToList();

    /// <summary>How much of its widget's width the widest graphic already takes (a full-width picture cannot grow).</summary>
    private static readonly Dictionary<string, double> Fractions = new();

    /// <summary>The area of the pictures and graphs in each widget (charts, meters, rings, part pictures).</summary>
    private static Dictionary<string, double> Art(SidebarView view)
    {
        var result = new Dictionary<string, double>();
        Fractions.Clear();
        int index = 0;
        foreach (var widget in view.GetLogicalDescendants().OfType<Control>().Where(c => c is IWidget && c.IsEffectivelyVisible))
        {
            index++;
            double area = 0, widest = 0;
            foreach (var c in widget.GetLogicalDescendants().OfType<Control>().Where(c => c.IsEffectivelyVisible && c.Bounds.Width > 2 && c.Bounds.Height > 2
                && (c is IColourGraph || c is Image || c is Shape || c.Tag as string == "graphic")
                && !c.GetLogicalAncestors().OfType<Control>().Any(a => a is IColourGraph || a is Image || a.Tag as string == "graphic")))
            {
                double s = Scale(c, view);
                area += c.Bounds.Width * c.Bounds.Height * s * s;
                widest = Math.Max(widest, c.Bounds.Width * s / Math.Max(1, widget.Bounds.Width * Scale(widget, view)));
            }
            string name = index + ":" + widget.GetType().Name;
            result[name] = result.GetValueOrDefault(name) + area;
            Fractions[name] = Math.Max(Fractions.GetValueOrDefault(name), widest);
        }
        return result;
    }

    /// <summary>Texts whose colour is too close to the colour behind them (contrast below 1.6 : 1).</summary>
    private static void Contrast(SidebarView view, string tag, List<string> lines)
    {
        var size = view.Bounds.Size;
        int w = (int)size.Width, h = (int)Math.Min(size.Height, 3600);
        if (w < 1 || h < 1) return;
        using var bitmap = new RenderTargetBitmap(new PixelSize(w, h));
        bitmap.Render(view);
        var bytes = new byte[w * h * 4];
        var pin = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        try { bitmap.CopyPixels(new PixelRect(0, 0, w, h), pin.AddrOfPinnedObject(), bytes.Length, w * 4); } finally { pin.Free(); }
        foreach (var t in Visible(view))
        {
            if (t.Foreground is not ISolidColorBrush brush) continue;
            double opacity = brush.Opacity * t.GetVisualAncestors().OfType<Visual>().Prepend(t).Aggregate(1.0, (o, v) => o * v.Opacity);
            if (opacity < 0.5) continue;                                       // a deliberate faint background number
            if (t.TransformToVisual(view) is not { } m) continue;
            var box = new Rect(t.Bounds.Size).TransformToAABB(m);
            int x0 = Math.Max(0, (int)box.X), y0 = Math.Max(0, (int)box.Y), x1 = Math.Min(w, (int)box.Right), y1 = Math.Min(h, (int)box.Bottom);
            if (x1 - x0 < 2 || y1 - y0 < 2) continue;
            // What is behind the text: the most common colour just around its box.
            // Sampled on a ring 2 px around the text box, where no letter is drawn.
            var counts = new Dictionary<int, int>();
            int ax = Math.Max(0, x0 - 2), ay = Math.Max(0, y0 - 2), bx = Math.Min(w - 1, x1 + 1), by = Math.Min(h - 1, y1 + 1);
            for (int y = ay; y <= by; y++)
                for (int x = ax; x <= bx; x++)
                {
                    if (y != ay && y != by && x != ax && x != bx) continue;
                    int i = (y * w + x) * 4;
                    int key = (bytes[i + 2] >> 3) << 10 | (bytes[i + 1] >> 3) << 5 | bytes[i] >> 3;
                    counts[key] = counts.GetValueOrDefault(key) + 1;
                }
            int back = counts.MaxBy(k => k.Value).Key;
            var behind = Color.FromRgb((byte)((back >> 10 & 31) << 3), (byte)((back >> 5 & 31) << 3), (byte)((back & 31) << 3));
            double ratio = Ratio(brush.Color, behind);
            Checked++;
            if (ratio < 1.6) lines.Add($"{tag}\tcontrast\t{ratio:0.00} {brush.Color} on {behind}\t{t.Text}");
        }
    }

    private static int Checked;

    private static double Luminance(Color c)
    {
        static double L(byte v) { double s = v / 255.0; return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4); }
        return 0.2126 * L(c.R) + 0.7152 * L(c.G) + 0.0722 * L(c.B);
    }

    private static double Ratio(Color a, Color b) { double x = Luminance(a), y = Luminance(b); return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05); }
}
