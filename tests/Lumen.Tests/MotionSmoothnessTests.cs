using Avalonia.Headless;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>
/// 6.3.1: a new reading (once a second) changes how fast a drawing moves, never where it is. Before, positions were
/// Phase · (a + b · Activity): every new Activity made the picture jump, and the jump grew the longer Lumen ran.
/// </summary>
public class MotionSmoothnessTests
{
    [Fact]
    public void A_new_reading_changes_the_speed_not_the_position() => UiHost.Run(() =>
    {
        var probe = MotionClock.BatteryProbe; bool enabled = Motion.Enabled, animate = MotionClock.Animate, covered = MotionClock.Covered;
        MotionClock.BatteryProbe = () => false; MotionClock.Covered = false; Motion.Enabled = true; MotionClock.Animate = true;
        try
        {
            var arts = new (string Name, ArtMotion Art, double W, double H)[]
            {
                ("flow pipe", new ArtFlowPipe(Colors.DeepSkyBlue, 1), 160, 14),
                ("ringed planet", new ArtRingedPlanet(Colors.Orange, 2), 120, 120),
                ("vortex", new ArtVortex(Colors.MediumPurple, 3), 80, 160),
                ("jelly tube", new ArtJellyTube(Colors.LimeGreen, 4), 60, 160),
            };
            foreach (var (name, art, w, h) in arts)
            {
                var window = new Window { Width = w, Height = h, Content = art, Background = Brushes.Black };
                try
                {
                    window.Show();
                    art.Activity = .1;
                    for (int i = 0; i < 1800; i++) ((IMotionArt)art).Advance(1 / 30.0, true);   // a minute: the phase has grown
                    double calm = Step(art, window);
                    art.Activity = .9;                                                         // the next reading
                    double change = Step(art, window);
                    for (int i = 0; i < 5; i++) ((IMotionArt)art).Advance(1 / 30.0, true);
                    double busy = Step(art, window);                                           // the new, faster speed
                    Assert.True(change <= Math.Max(calm, busy) * 2.5 + 2, $"{name}: {change:0.00} after a new reading, {calm:0.00} before, {busy:0.00} at the new speed");
                }
                finally { window.Close(); }
            }
        }
        finally { MotionClock.BatteryProbe = probe; Motion.Enabled = enabled; MotionClock.Animate = animate; MotionClock.Covered = covered; }
        return true;
    });

    /// <summary>How much the picture changes in one frame (mean difference per channel).</summary>
    private static double Step(ArtMotion art, Window window)
    {
        var a = Picture(window); ((IMotionArt)art).Advance(1 / 30.0, true); var b = Picture(window);
        long sum = 0; for (int i = 0; i < a.Length; i++) sum += Math.Abs(a[i] - b[i]);
        return (double)sum / a.Length;
    }

    private static byte[] Picture(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        using var frame = window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();
        var bytes = new byte[buffer.RowBytes * buffer.Size.Height];
        System.Runtime.InteropServices.Marshal.Copy(buffer.Address, bytes, 0, bytes.Length);
        return bytes;
    }
}
