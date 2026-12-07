using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>
/// 6.3.1: the design picker can show only the animated designs (liquids, bubbles, light, flow). Which designs move is
/// measured here: every design is drawn, the motion clock runs one second, and the picture is compared. Set
/// LUMEN_ANIMATED_LIST=file to write the measured list (for <see cref="AnimatedDesigns"/>).
/// </summary>
public class AnimatedDesignsTests
{
    internal static bool Moves(WidgetStyle style)
    {
        // Measured as Motion "Graphics only": values do not glide, so only the drawings can change the picture.
        bool enabled = Motion.Enabled, animate = MotionClock.Animate, only = MotionClock.GraphicsOnly; var probe = MotionClock.BatteryProbe;
        Motion.Enabled = false; MotionClock.GraphicsOnly = true; MotionClock.Animate = true; MotionClock.BatteryProbe = () => false; MotionClock.Covered = false; PartPulse.Resting = true;   // a part picture's pulse is only a small light, and it runs on the real clock
        Window window; SidebarView view;
        if (AioDesigns.Desktop(style)) (view, window) = DeskDesignTests.Show(style, "demo", new Size(1600, 900));
        else
        {
            var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); s.Width = 340; s.Pages = 1;
            view = new SidebarView(s, Palette.For(s, true, null));
            window = new Window { Width = 340, Height = 1400, Content = view }; window.Show();
            var (snap, h) = HardwareVariants.For("demo");
            for (int i = 0; i < 3; i++) { view.Update(snap, h); Dispatcher.UIThread.RunJobs(); }
        }
        try
        {
            byte[] Pixels() { using var f = window.CaptureRenderedFrame()!; using var m = new MemoryStream(); f.Save(m); return m.ToArray(); }
            // Wait until the picture rests (pictures that load late); one that never rests counts by its drawings on the clock.
            var before = Pixels(); bool rests = false;
            for (int k = 0; k < 10 && !rests; k++) { Dispatcher.UIThread.RunJobs(); var again = Pixels(); rests = again.SequenceEqual(before); before = again; }
            if (!rests) return MotionClock.Count > 0;
            for (int i = 0; i < 30; i++) MotionClock.Step(1.0 / 30);
            Dispatcher.UIThread.RunJobs();
            var after = Pixels();
            if (Environment.GetEnvironmentVariable("LUMEN_ANIMATED_FRAMES") is { Length: > 0 } frames)
            {
                Directory.CreateDirectory(frames);
                File.WriteAllBytes(Path.Combine(frames, style + "-a.png"), before); File.WriteAllBytes(Path.Combine(frames, style + "-b.png"), after);
            }
            return !before.SequenceEqual(after);
        }
        finally { window.Close(); Motion.Enabled = enabled; MotionClock.GraphicsOnly = only; MotionClock.Animate = animate; MotionClock.BatteryProbe = probe; PartPulse.Resting = false; }
    }

    [Fact]
    public void The_list_of_animated_designs_is_right() => UiHost.Run(() =>
    {
        var file = Environment.GetEnvironmentVariable("LUMEN_ANIMATED_LIST");
        // The whole measurement takes minutes; normally a sample of moving and still designs is checked.
        var styles = file is { Length: > 0 } ? Settings.Selectable.ToList()
            : new List<WidgetStyle> { WidgetStyle.AioGlassTubes, WidgetStyle.AioLavaLamp, WidgetStyle.AioCylindersRack, WidgetStyle.Standard, WidgetStyle.Table, WidgetStyle.AioPrecision };
        var moving = styles.Where(Moves).ToList();
        if (file is { Length: > 0 }) File.WriteAllLines(file, moving.Select(m => m.ToString()));
        foreach (var style in styles) Assert.True(AnimatedDesigns.Contains(style) == moving.Contains(style), $"{style}: moves {moving.Contains(style)}, listed {AnimatedDesigns.Contains(style)}");
        return true;
    }, 900);
}
