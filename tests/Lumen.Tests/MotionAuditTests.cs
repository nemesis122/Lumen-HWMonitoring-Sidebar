using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>
/// On request only (LUMEN_MOTION_AUDIT = output file): how each all-in-one design moves - drawings that move all the time on
/// the motion clock, drawings that glide to a new reading, or only numbers.
/// </summary>
public class MotionAuditTests
{
    [Fact]
    public void Writes_the_motion_audit_on_request() => UiHost.Run(() =>
    {
        var file = Environment.GetEnvironmentVariable("LUMEN_MOTION_AUDIT");
        if (string.IsNullOrEmpty(file)) return true;
        var active = (System.Collections.IDictionary)typeof(Motion).GetField("active", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        bool enabled = Motion.Enabled, animate = MotionClock.Animate; var probe = MotionClock.BatteryProbe;
        Motion.Enabled = true; MotionClock.Animate = true; MotionClock.BatteryProbe = () => false; MotionClock.Covered = false;
        var lines = new List<string> { "style;clock;moves;glides;numbers;glideTypes" };
        foreach (var style in Settings.Selectable.Where(s => s.ToString().StartsWith("Aio")))
        {
            int before = MotionClock.Count;
            var (card, window) = NeoDesignTests.Show(style);
            try
            {
                int clock = MotionClock.Count - before;
                byte[] Pixels() { using var b = new RenderTargetBitmap(new PixelSize((int)card.Bounds.Width, (int)Math.Clamp(card.Bounds.Height, 1, 1400))); b.Render(card); using var m = new MemoryStream(); b.Save(m); return m.ToArray(); }
                var a = Pixels();
                for (int i = 0; i < 20; i++) MotionClock.Step(1.0 / 30);
                Dispatcher.UIThread.RunJobs();
                bool moves = !a.SequenceEqual(Pixels());
                active.Clear();
                var (snap, h) = HardwareVariants.For("demo");
                var other = Shift(snap);
                card.Update(other, h);
                var keys = active.Keys.Cast<object>().ToList();
                int numbers = keys.Count(k => k is TextBlock), glides = keys.Count - numbers;
                var types = string.Join(",", keys.Where(k => k is not TextBlock).Select(k => k.GetType().Name).Distinct());
                lines.Add($"{style};{clock};{moves};{glides};{numbers};{types}");
                active.Clear();
            }
            catch (Exception e) { lines.Add($"{style};ERR;{e.GetType().Name};;;"); }
            finally { window.Close(); }
        }
        Motion.Enabled = enabled; MotionClock.Animate = animate; MotionClock.BatteryProbe = probe;
        File.WriteAllLines(file, lines);
        return true;
    });

    /// <summary>The same readings, every number a little different (so each drawing has somewhere to glide to).</summary>
    internal static Snapshot Shift(Snapshot snap)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(snap);
        var shifted = System.Text.RegularExpressions.Regex.Replace(json, @"(?<=[:\[,])(\d+\.\d+)(?=[,\]}])", m => (double.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture) * .6 + 1).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture));
        return System.Text.Json.JsonSerializer.Deserialize<Snapshot>(shifted) ?? snap;
    }

    public static IEnumerable<object[]> AllInOne() => Settings.Selectable.Where(s => s.ToString().StartsWith("Aio")).Select(s => new object[] { s });

    /// <summary>6.1.0: with "Subtle" no design moves on its own, and every design is still the same picture after the clock ran.</summary>
    [Theory]
    [MemberData(nameof(AllInOne))]
    public void Every_design_stands_still_without_full_motion(WidgetStyle style) => UiHost.Run(() =>
    {
        bool enabled = Motion.Enabled, animate = MotionClock.Animate; var probe = MotionClock.BatteryProbe;
        Motion.Enabled = true; MotionClock.Animate = false; MotionClock.BatteryProbe = () => false; MotionClock.Covered = false;
        var (card, window) = NeoDesignTests.Show(style);
        try
        {
            byte[] Pixels() { using var b = new RenderTargetBitmap(new PixelSize((int)card.Bounds.Width, (int)Math.Clamp(card.Bounds.Height, 1, 1400))); b.Render(card); using var m = new MemoryStream(); b.Save(m); return m.ToArray(); }
            var still = Pixels();
            for (int i = 0; i < 30; i++) MotionClock.Step(1.0 / 30);
            Dispatcher.UIThread.RunJobs();
            Assert.True(still.SequenceEqual(Pixels()), $"{style} moved with subtle motion");
        }
        finally { window.Close(); Motion.Enabled = enabled; MotionClock.Animate = animate; MotionClock.BatteryProbe = probe; }
        return true;
    });

    /// <summary>6.1.0: with motion off a new reading shows at once, number for number, in every design (nothing counts or glides).</summary>
    [Theory]
    [MemberData(nameof(AllInOne))]
    public void With_motion_off_new_readings_show_at_once(WidgetStyle style) => UiHost.Run(() =>
    {
        bool enabled = Motion.Enabled;
        Motion.Enabled = false;
        var (card, window) = NeoDesignTests.Show(style);
        var (fresh, freshWindow) = NeoDesignTests.Show(style);
        try
        {
            var (snap, h) = HardwareVariants.For("demo"); var other = Shift(snap);
            card.Update(other, h); fresh.Update(other, h); Dispatcher.UIThread.RunJobs();
            var a = card.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
            var b = fresh.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
            Assert.Equal(b, a);
            Assert.Contains(a, t => t.Length > 0 && char.IsDigit(t[0]));
        }
        finally { window.Close(); freshWindow.Close(); Motion.Enabled = enabled; }
        return true;
    });

    /// <summary>6.1.0: with full motion a new reading counts and glides, and a design that moves keeps moving without errors.</summary>
    [Theory]
    [MemberData(nameof(AllInOne))]
    public void With_full_motion_every_design_takes_new_readings_and_runs(WidgetStyle style) => UiHost.Run(() =>
    {
        bool enabled = Motion.Enabled, animate = MotionClock.Animate; var probe = MotionClock.BatteryProbe;
        Motion.Enabled = true; MotionClock.Animate = true; MotionClock.BatteryProbe = () => false; MotionClock.Covered = false;
        var (card, window) = NeoDesignTests.Show(style);
        try
        {
            var (snap, h) = HardwareVariants.For("demo");
            for (int round = 0; round < 3; round++)
            {
                card.Update(round % 2 == 0 ? Shift(snap) : snap, h);
                for (int i = 0; i < 15; i++) MotionClock.Step(1.0 / 30);
                Dispatcher.UIThread.RunJobs();
            }
            using var bitmap = new RenderTargetBitmap(new PixelSize((int)card.Bounds.Width, (int)Math.Clamp(card.Bounds.Height, 1, 1400))); bitmap.Render(card);
            foreach (var art in card.GetLogicalDescendants().OfType<ArtMotion>()) { Assert.InRange(art.Level, 0, 1); Assert.InRange(art.Activity, 0, 1); }
        }
        finally { window.Close(); Motion.Enabled = enabled; MotionClock.Animate = animate; MotionClock.BatteryProbe = probe; }
        return true;
    });

    [Fact]
    public void Radar_and_orbits_turn_only_with_full_motion() => UiHost.Run(() =>
    {
        bool enabled = Motion.Enabled, animate = MotionClock.Animate; var probe = MotionClock.BatteryProbe;
        Motion.Enabled = true; MotionClock.BatteryProbe = () => false; MotionClock.Covered = false;
        try
        {
            foreach (var style in new[] { WidgetStyle.AioRadar, WidgetStyle.AioVioletOrbit })
            {
                var (card, window) = NeoDesignTests.Show(style);
                try
                {
                    byte[] Pixels() { using var b = new RenderTargetBitmap(new PixelSize((int)card.Bounds.Width, (int)Math.Clamp(card.Bounds.Height, 1, 1400))); b.Render(card); using var m = new MemoryStream(); b.Save(m); return m.ToArray(); }
                    MotionClock.Animate = false; var before = Pixels();
                    for (int i = 0; i < 20; i++) MotionClock.Step(1.0 / 30);
                    Dispatcher.UIThread.RunJobs(); Assert.True(before.SequenceEqual(Pixels()), $"{style} turned without full motion");
                    MotionClock.Animate = true;
                    for (int i = 0; i < 20; i++) MotionClock.Step(1.0 / 30);
                    Dispatcher.UIThread.RunJobs(); Assert.False(before.SequenceEqual(Pixels()), $"{style} did not turn with full motion");
                }
                finally { window.Close(); }
            }
        }
        finally { Motion.Enabled = enabled; MotionClock.Animate = animate; MotionClock.BatteryProbe = probe; }
        return true;
    });
}
