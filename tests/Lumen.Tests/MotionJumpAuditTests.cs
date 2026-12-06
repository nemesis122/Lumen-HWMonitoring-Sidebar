using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.2, on request (LUMEN_JUMP_AUDIT = folder): while new readings count and glide, does anything in the sidebar move
/// up or down? Lists every text whose place changes during the motion, and widgets whose height changes.</summary>
public class MotionJumpAuditTests
{
    [Fact]
    public void Lists_jumps_during_motion_on_request() => UiHost.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("LUMEN_JUMP_AUDIT") is not { Length: > 0 } folder) return true;
        Directory.CreateDirectory(folder);
        var styles = Environment.GetEnvironmentVariable("LUMEN_JUMP_STYLES") is { Length: > 0 } only
            ? only.Split(',').Select(Enum.Parse<WidgetStyle>).ToList() : Settings.Selectable.Where(s => !AioDesigns.Contains(s)).ToList();
        var active = (System.Collections.IDictionary)typeof(Motion).GetField("active", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        var lines = new List<string>();
        Motion.Enabled = true; MotionClock.Animate = true; MotionClock.BatteryProbe = () => false;
        foreach (var style in styles)
        {
            var (a, h) = HardwareVariants.For("demo");
            var b = MotionAuditTests.Shift(a);
            var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); s.Width = 340; Settings.Normalize(s);
            var view = new SidebarView(s, Palette.For(s, true, null));
            var window = new Window { Width = SidebarView.WindowWidth(s), Height = 1400, Content = view };
            window.Show();
            try
            {
                view.Update(a, h); Seek(active, 1); active.Clear(); Settle();
                view.Update(a, h); Seek(active, 1); active.Clear(); Settle();
                var start = Places(view);
                view.Update(b, h);
                var frames = new List<Dictionary<string, Rect>>();
                foreach (var t in new[] { 0.0, .2, .4, .6, .8, 1.0 }) { Seek(active, t); Settle(); frames.Add(Places(view)); }
                active.Clear(); Settle();
                foreach (var key in start.Keys)
                {
                    var ys = frames.Where(f => f.ContainsKey(key)).Select(f => f[key].Y).Append(start[key].Y).ToList();
                    double jump = ys.Max() - ys.Min();
                    if (jump > 2) lines.Add($"{style}\tmoves\t{jump:0}px\t{key}");
                }
            }
            catch (Exception e) { lines.Add($"{style}\terror\t{e.Message}"); }
            finally { window.Close(); active.Clear(); Settle(); }
            File.WriteAllLines(Path.Combine(folder, "jumps.tsv"), lines);
        }
        File.WriteAllLines(Path.Combine(folder, "jumps.tsv"), lines);
        return true;
    }, 7200);

    private static void Settle() { for (int i = 0; i < 3; i++) Dispatcher.UIThread.RunJobs(); }

    private static void Seek(System.Collections.IDictionary active, double at)
    {
        double eased = 1 - Math.Pow(1 - at, 3);
        foreach (var anim in active.Values.Cast<object>().ToList())
            try { ((Action<double>)anim.GetType().GetProperty("Step")!.GetValue(anim)!)(at >= 1 ? 1 : eased); } catch { }
    }

    /// <summary>Where each label sits (labels keep their text while numbers count, so they are the anchors).</summary>
    private static Dictionary<string, Rect> Places(SidebarView view)
    {
        var result = new Dictionary<string, Rect>();
        int i = 0;
        foreach (var t in view.GetLogicalDescendants().OfType<TextBlock>().Where(t => !string.IsNullOrWhiteSpace(t.Text) && t.FontFeatures == null && SensorDetails.Visible(t, view)))
        {
            if (t.TransformToVisual(view) is not { } m) continue;
            var box = new Rect(t.Bounds.Size).TransformToAABB(m);
            result.TryAdd(t.Text + "#" + (i++), box);
        }
        return result;
    }
}
