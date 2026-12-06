using Avalonia.Headless;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>
/// 6.2, on request (LUMEN_ANIM_AUDIT = folder): the whole sidebar in every design while the numbers count and the drawings
/// glide to new readings. At a quarter, half and three quarters of the way and at the end it lists texts cut off, broken,
/// drawn below 9 px, outside the sidebar or on top of each other, drawing errors, and – at the end – any text that differs
/// from the same sidebar drawn without motion (a value missing, doubled or stuck halfway).
/// </summary>
public class AnimationAuditTests
{
    private static readonly HashSet<string> Units = new() { "°C", "°F", "%", "—", "—°", "W", "R", "V", "rpm" };

    [Fact]
    public void Lists_animation_problems_on_request() => UiHost.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("LUMEN_ANIM_AUDIT") is not { Length: > 0 } folder) return true;
        Directory.CreateDirectory(folder);
        var hardware = (Environment.GetEnvironmentVariable("LUMEN_ANIM_HW") ?? "demo,big-rig,apu-laptop").Split(',');
        var styles = Environment.GetEnvironmentVariable("LUMEN_ANIM_STYLES") is { Length: > 0 } only
            ? only.Split(',').Select(Enum.Parse<WidgetStyle>).ToList() : Settings.Selectable.ToList();
        var shard = Environment.GetEnvironmentVariable("LUMEN_SHARD") is { Length: > 0 } sh ? sh.Split('/').Select(int.Parse).ToArray() : new[] { 0, 1 };
        styles = styles.Where((_, i) => i % shard[1] == shard[0]).ToList();
        var active = (System.Collections.IDictionary)typeof(Motion).GetField("active", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        bool enabled = Motion.Enabled, animate = MotionClock.Animate; var probe = MotionClock.BatteryProbe;
        MotionClock.BatteryProbe = () => false; MotionClock.Covered = false;
        var lines = new List<string>(); var stats = new List<string>();
        var log = Path.Combine(folder, $"anim-{shard[0]}.tsv");
        foreach (var style in styles)
            foreach (var hw in hardware)
            {
                Window? window = null;
                try
                {
                    var (a, h) = HardwareVariants.For(hw);
                    var b = MotionAuditTests.Shift(a);
                    // Without motion: the texts the sidebar must end with.
                    Motion.Enabled = false; MotionClock.Animate = false; active.Clear();
                    SidebarView view; (view, window) = Show(style, hw);
                    view.Update(a, h); view.Update(b, h); Settle();
                    var expected = Texts(view);
                    window.Close(); Settle();
                    // With full motion: back to the first readings, then on to the second while counting and gliding.
                    Motion.Enabled = true; MotionClock.Animate = true;
                    (view, window) = Show(style, hw);
                    view.Update(a, h); Seek(active, 1.0); Settle();
                    view.Update(b, h);
                    stats.Add($"{style}\t{hw}\ttexts={expected.Count}\tanims={active.Count}");
                    foreach (var at in new[] { .25, .5, .75 })
                    {
                        Seek(active, at);
                        for (int i = 0; i < 4; i++) MotionClock.Step(1.0 / 30);
                        Settle();
                        Check(view, $"{style}\t{hw}\t{at:0.00}", lines);
                    }
                    Seek(active, 1.0); active.Clear();
                    for (int i = 0; i < 10; i++) MotionClock.Step(1.0 / 30);
                    Settle();
                    Check(view, $"{style}\t{hw}\tend", lines);
                    var got = Texts(view);
                    if (Environment.GetEnvironmentVariable("LUMEN_ANIM_PICS") == "1") { using var f = window.CaptureRenderedFrame(); f?.Save(Path.Combine(folder, $"{style}-{hw}.png")); }
                    foreach (var m in Diff(expected, got)) lines.Add($"{style}\t{hw}\tend\tdiffers\t{m}");
                }
                catch (Exception e) { lines.Add($"{style}\t{hw}\t-\terror\t{e.GetType().Name}: {e.Message}"); }
                finally { window?.Close(); active.Clear(); Settle(); }
                File.WriteAllLines(log, lines);
            }
        Motion.Enabled = enabled; MotionClock.Animate = animate; MotionClock.BatteryProbe = probe;
        File.WriteAllLines(log, lines); File.WriteAllLines(log.Replace(".tsv", "-stats.tsv"), stats);
        return true;
    }, 7200);

    private static (SidebarView View, Window Window) Show(WidgetStyle style, string hw)
    {
        if (AioDesigns.Desktop(style))
        {
            var (v, w) = DeskDesignTests.Show(style, hw, new Size(1920, 1080));
            return (v, w);
        }
        var s = Settings.Starter();
        DesignWidgetSelection.Apply(s, style);
        s.Pages = 1; foreach (var w in s.Widgets) w.Page = 1;
        s.FullScreen = false; s.Floating = false; s.Glass = false; s.Width = double.TryParse(Environment.GetEnvironmentVariable("LUMEN_ANIM_WIDTH"), out var wd) ? wd : 340; s.Columns = 1;
        // LUMEN_ANIM_ESS: "1" checks every design with Essentials, "large" with Essentials Large in a normal screen height.
        var ess = Environment.GetEnvironmentVariable("LUMEN_ANIM_ESS");
        s.Essentials = ess is "1" or "large"; s.EssentialsLarge = ess == "large";
        Settings.Normalize(s);
        var view = new SidebarView(s, Palette.For(s, true, null));
        var window = new Window { Width = SidebarView.WindowWidth(s), Height = double.TryParse(Environment.GetEnvironmentVariable("LUMEN_ANIM_HEIGHT"), out var hh) ? hh : ess == "large" ? 1040 : 3200, Content = view };
        window.Show();
        return (view, window);
    }

    private static void Settle() { for (int i = 0; i < 3; i++) Dispatcher.UIThread.RunJobs(); }

    /// <summary>Every running count and glide jumps to the same point of its way.</summary>
    private static void Seek(System.Collections.IDictionary active, double at)
    {
        double eased = 1 - Math.Pow(1 - at, 3);
        foreach (var anim in active.Values.Cast<object>().ToList())
        {
            var step = (Action<double>)anim.GetType().GetProperty("Step")!.GetValue(anim)!;
            try { step(at >= 1 ? 1.0 : eased); } catch { }
        }
    }

    private static List<string> Texts(Control root) => root.GetLogicalDescendants().OfType<TextBlock>()
        .Where(t => !string.IsNullOrWhiteSpace(t.Text) && SensorDetails.Visible(t, root) && t.Bounds.Width > 0).Select(t => t.Text!).ToList();

    private static IEnumerable<string> Diff(List<string> expected, List<string> got)
    {
        var left = expected.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
        var right = got.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
        foreach (var k in left.Keys.Union(right.Keys))
        {
            int l = left.GetValueOrDefault(k), r = right.GetValueOrDefault(k);
            if (l != r) yield return $"{k} ×{l} → ×{r}";
        }
    }

    private static void Check(SidebarView view, string tag, List<string> lines)
    {
        var found = new List<string>();
        DesignAuditTests.Inspect(view, tag, found);
        lines.AddRange(found.Where(l => l.Split('\t') is var f && !(f[3] == "tiny" && (Units.Contains(f[5]) || f[0] == nameof(WidgetStyle.AioPixel8)))));
        var texts = view.GetLogicalDescendants().OfType<TextBlock>().Where(t => !string.IsNullOrWhiteSpace(t.Text) && SensorDetails.Visible(t, view) && t.Bounds.Width > 0)
            .Select(t => (Text: t, Box: t.TransformToVisual(view) is { } m ? new Rect(t.Bounds.Size).TransformToAABB(m) : default)).ToList();
        foreach (var (t, box) in texts)
            if (box.X < -1 || box.Right > view.Bounds.Width + 1) lines.Add($"{tag}\toutside\t{box.X:0}..{box.Right:0}/{view.Bounds.Width:0}\t{t.Text}");
        // Two texts on top of each other: their ink boxes share more than a third of the smaller one.
        for (int i = 0; i < texts.Count; i++)
            for (int j = i + 1; j < texts.Count; j++)
            {
                var a = Ink(texts[i].Text, texts[i].Box); var b = Ink(texts[j].Text, texts[j].Box);
                var x = a.Intersect(b);
                if (x.Width <= 0 || x.Height <= 0) continue;
                double small = Math.Min(a.Width * a.Height, b.Width * b.Height);
                if (small > 0 && x.Width * x.Height > small / 3)
                    lines.Add($"{tag}\toverlap\t{a.X:0},{a.Y:0}\t{texts[i].Text} | {texts[j].Text}");
            }
        // A value shown twice: a row of the "missing values" list repeats a number the widget already shows itself.
        static string N(string t) => new string(t.Where(c => !char.IsWhiteSpace(c)).ToArray()).Replace('−', '-').ToLowerInvariant();
        foreach (var details in view.GetLogicalDescendants().OfType<SensorDetails>().Where(d => SensorDetails.Visible(d, view)))
        {
            var widget = details.GetLogicalAncestors().OfType<Control>().FirstOrDefault(c => c is IWidget);
            if (widget == null) continue;
            var native = widget.GetLogicalDescendants().OfType<TextBlock>().Where(t => !t.GetLogicalAncestors().OfType<SensorDetails>().Any() && SensorDetails.Visible(t, view) && !string.IsNullOrWhiteSpace(t.Text))
                .Select(t => N(t.Text!)).ToHashSet();
            static bool IsValue(TextBlock t) => (t.Text ?? "").Any(char.IsDigit)
                || (t.Text ?? "").Trim().Length >= 3 && t.GetLogicalParent() is Panel row && row.Children.OfType<TextBlock>().Count() >= 2 && row.Children.OfType<TextBlock>().Last() == t;
            foreach (var t in details.GetLogicalDescendants().OfType<TextBlock>().Where(t => SensorDetails.Visible(t, view) && IsValue(t)))
                if (native.Contains(N(t.Text!)) || native.Any(n => System.Text.RegularExpressions.Regex.Matches(n, @"[-+]?\d+(?:[.,]\d+)?(?:%|°c|°f|w|ghz|mhz|rpm|gb|v|h)?").Any(m => m.Value == N(t.Text!) && m.Value.Any(c => !char.IsDigit(c)))))
                    lines.Add($"{tag}	double	{widget.GetType().Name}	{t.Text}");
        }
        try
        {
            var size = view.Bounds.Size;
            using var bitmap = new RenderTargetBitmap(new PixelSize(Math.Max(1, (int)size.Width), Math.Max(1, (int)Math.Min(size.Height, 3200))));
            bitmap.Render(view);
        }
        catch (Exception e) { lines.Add($"{tag}\tdraw\t{e.GetType().Name}\t{e.Message}"); }
    }

    /// <summary>The part of a text box the letters cover (the box itself may be wider than its text).</summary>
    private static Rect Ink(TextBlock t, Rect box)
    {
        var m = new TextBlock { Text = t.Text, FontFamily = t.FontFamily, FontSize = t.FontSize, FontWeight = t.FontWeight, LetterSpacing = t.LetterSpacing, FontStretch = t.FontStretch };
        m.Measure(Size.Infinity);
        double scale = t.Bounds.Width > 0 ? box.Width / t.Bounds.Width : 1;
        double w = Math.Min(box.Width, m.DesiredSize.Width * scale), hgt = Math.Min(box.Height, m.DesiredSize.Height * scale);
        double x = t.TextAlignment switch { Avalonia.Media.TextAlignment.Right => box.Right - w, Avalonia.Media.TextAlignment.Center => box.X + (box.Width - w) / 2, _ => box.X };
        double y = box.Y + (box.Height - hgt) / 2;
        return new Rect(x, y, w, hgt * .8);
    }
}
