using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;

namespace Lumen.App;

/// <summary>A drawing that moves: the shared clock calls <see cref="Advance"/> while it is on screen.</summary>
public interface IMotionArt
{
    /// <param name="dt">Seconds since the last frame.</param>
    /// <param name="full">True for the full motion (waves, bubbles, flow); false only lets values glide.</param>
    void Advance(double dt, bool full);
    bool IsEffectivelyVisible { get; }
}

/// <summary>
/// The one clock of all animated designs (6.0). It runs at 30 frames per second only while an animated drawing is on screen,
/// and it rests while a program fills the sidebar's monitor (a game or a video), while the PC runs on battery and when motion
/// is switched off. Settings → Appearance → Motion: Off (nothing moves), Subtle (values glide), Full (liquids, bubbles, flow).
/// </summary>
public static class MotionClock
{
    public const int FramesPerSecond = 30;
    private static readonly List<IMotionArt> shown = new();
    private static DispatcherTimer? timer;
    private static readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
    private static double last = -1;
    private static bool fineTimer;
    private static DateTime batteryChecked = DateTime.MinValue;
    private static bool battery;

    /// <summary>Full motion is allowed (Motion = Full). Values still glide with Subtle as long as <see cref="Motion.Enabled"/>.</summary>
    public static bool Animate { get; set; } = true;
    /// <summary>A program fills the monitor the sidebar is on.</summary>
    public static bool Covered { get; set; }
    /// <summary>Replaces the battery check (tests).</summary>
    public static Func<bool>? BatteryProbe { get; set; }

    public static bool OnBattery
    {
        get
        {
            if (BatteryProbe != null) return BatteryProbe();
            if ((DateTime.UtcNow - batteryChecked).TotalSeconds >= 10) { batteryChecked = DateTime.UtcNow; battery = ProbeBattery(); }
            return battery;
        }
    }

    /// <summary>6.3.1: Motion = Graphics only: the drawings move although values do not glide (<see cref="Motion.Enabled"/> off).</summary>
    public static bool GraphicsOnly { get; set; }
    /// <summary>True when anything may move at all (values glide or more).</summary>
    public static bool Moving => (Motion.Enabled || GraphicsOnly) && !Covered && !OnBattery;
    /// <summary>True when liquids, bubbles and flow move.</summary>
    public static bool Running => Moving && Animate;
    /// <summary>Drawings on screen, for tests.</summary>
    public static int Count => shown.Count;
    public static bool Ticking => timer?.IsEnabled == true;

    public static void Join(IMotionArt art)
    {
        if (!shown.Contains(art)) shown.Add(art);
        timer ??= new DispatcherTimer(TimeSpan.FromMilliseconds(1000.0 / FramesPerSecond), DispatcherPriority.Render, (_, _) => Tick());
        if (!timer.IsEnabled) { last = -1; FineTimer(true); timer.Start(); }
    }

    public static void Leave(IMotionArt art)
    {
        shown.Remove(art);
        if (shown.Count == 0) { timer?.Stop(); FineTimer(false); }
    }

    /// <summary>One frame of <paramref name="dt"/> seconds for every drawing on screen (frame renders, tests).</summary>
    public static void Step(double dt)
    {
        if (!Moving || !(dt > 0)) return;
        bool full = Animate;
        foreach (var art in shown.ToArray()) if (art.IsEffectivelyVisible) art.Advance(dt, full);
    }

    private static void Tick()
    {
        double now = clock.Elapsed.TotalSeconds, dt = last < 0 ? 0 : Math.Min(.25, now - last); last = now;
        if (!Moving || dt <= 0) return;
        bool full = Animate;
        foreach (var art in shown.ToArray()) if (art.IsEffectivelyVisible) art.Advance(dt, full);
    }

    /// <summary>
    /// 6.3.1: Windows ticks timers in steps of about 16 ms, so 30 frames a second came at 31 or 47 ms and the motion
    /// stuttered. While a drawing moves the timer is asked for 1 ms steps; that ends as soon as nothing moves any more.
    /// </summary>
    private static void FineTimer(bool on)
    {
        if (on == fineTimer || !OperatingSystem.IsWindows()) return;
        try { if (on) timeBeginPeriod(1); else timeEndPeriod(1); fineTimer = on; } catch { }
    }
    [DllImport("winmm.dll")] private static extern uint timeBeginPeriod(uint period);
    [DllImport("winmm.dll")] private static extern uint timeEndPeriod(uint period);

    [StructLayout(LayoutKind.Sequential)]
    private struct PowerStatus { public byte AcLine, Flag, Percent, SaverStatus; public int LifeTime, FullLifeTime; }
    [DllImport("kernel32.dll")] private static extern bool GetSystemPowerStatus(out PowerStatus status);

    /// <summary>True on a laptop running from its battery; desktops and unknown states count as mains power.</summary>
    private static bool ProbeBattery()
    {
        if (!OperatingSystem.IsWindows()) return false;
        try { return GetSystemPowerStatus(out var s) && s.AcLine == 0; } catch { return false; }
    }
}

/// <summary>Common part of the moving drawings: a level that glides to the reading, a phase and a few bubbles.</summary>
public abstract class ArtMotion : ArtDecoration, IMotionArt
{
    protected sealed class Bubble { public double X, Y, Speed, Radius; }
    protected readonly Bubble[] Bubbles;
    protected readonly Random Random;
    protected double Phase;
    protected readonly double Speed;
    private double level, target;
    private bool first = true;

    protected ArtMotion(Color colour, int seed, int bubbles = 6) : base(colour)
    {
        Random = new Random(seed * 31 + 7); Phase = Random.NextDouble() * Math.PI * 2; Speed = 2.2 + Random.NextDouble() * 1.4;
        Bubbles = new Bubble[bubbles];
        for (int i = 0; i < Bubbles.Length; i++) Bubbles[i] = new Bubble { X = .2 + .6 * Random.NextDouble(), Y = Random.NextDouble(), Speed = .5 + Random.NextDouble() * .7, Radius = 1.4 + Random.NextDouble() * 1.8 };
        AttachedToVisualTree += (_, _) => MotionClock.Join(this);
        DetachedFromVisualTree += (_, _) => MotionClock.Leave(this);
    }

    /// <summary>The level shown now (0..1).</summary>
    public double Level => level;
    /// <summary>The level it glides to (0..1).</summary>
    public double Target => target;
    /// <summary>How fast the drawing moves besides the level (the load or the pump), 0..1.</summary>
    public double Activity { get; set; } = .5;
    private readonly Dictionary<(double, double), double> runs = new();

    /// <summary>
    /// 6.3.1: a running phase that moves (<paramref name="a"/> + <paramref name="b"/> · Activity) times as fast as
    /// <see cref="Phase"/>. It is added up frame by frame, so a new reading changes how fast a drawing moves, never where it
    /// is: <c>Phase * (a + b * Activity)</c> jumped once a second and the further the longer Lumen ran.
    /// </summary>
    protected double Run(double a, double b = 0)
    {
        if (!runs.TryGetValue((a, b), out var value)) runs[(a, b)] = value = Phase * (a + b * Activity);
        return value;
    }

    /// <summary>A new reading: the level glides to it (the first one is taken at once, so a design opens filled).</summary>
    public void Set(double? fraction)
    {
        target = Math.Clamp(fraction is double f && double.IsFinite(f) ? f : 0, 0, 1);
        if (first || !Motion.Enabled) { level = target; first = false; }
        InvalidateVisual();
    }

    public void Advance(double dt, bool full)
    {
        if (!(dt > 0)) return;
        level += (target - level) * Math.Min(1, dt * 2.5);
        Glide(dt);
        if (full)
        {
            double step = dt * Speed * (.6 + .8 * Activity);
            Phase += step;
            if (runs.Count > 0) foreach (var key in runs.Keys.ToArray()) runs[key] += step * (key.Item1 + key.Item2 * Activity);
            foreach (var b in Bubbles)
            {
                b.Y += dt * b.Speed * (.12 + .25 * Activity);
                if (b.Y > 1) { b.Y -= 1; b.X = .2 + .6 * Random.NextDouble(); }
            }
            Move(dt);
        }
        InvalidateVisual();
    }

    /// <summary>Further values that glide like the level (a second ring); runs in Subtle too.</summary>
    protected virtual void Glide(double dt) { }

    /// <summary>A further gliding value: the first reading and motion off take it at once.</summary>
    protected static double Toward(double now, double target, double dt) => now + (target - now) * Math.Min(1, dt * 2.5);

    /// <summary>Extra movement of a drawing (pump, pulses).</summary>
    protected virtual void Move(double dt) { }

    /// <summary>A liquid with a waving surface inside <paramref name="clip"/>, filled from <paramref name="bottom"/> up to <paramref name="top"/>.</summary>
    protected void Liquid(DrawingContext c, Geometry clip, Rect box, double top, double bottom, Color colour, double amplitude)
    {
        using (c.PushGeometryClip(clip))
        {
            var body = new StreamGeometry();
            using (var s = body.Open())
            {
                s.BeginFigure(new Point(box.X - 2, top), true);
                const int steps = 18;
                for (int i = 1; i <= steps; i++)
                {
                    double x = box.X - 2 + (box.Width + 4) * i / steps;
                    s.LineTo(new Point(x, top + Math.Sin(Phase + i * .5) * amplitude));
                }
                s.LineTo(new Point(box.Right + 2, bottom + 2)); s.LineTo(new Point(box.X - 2, bottom + 2)); s.EndFigure(true);
            }
            c.DrawGeometry(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops = { new(Palette.Mix(colour, Colors.Black, .45), 0), new(Palette.Mix(colour, Colors.White, .22), .38), new(colour, .62), new(Palette.Mix(colour, Colors.Black, .5), 1) }
            }, null, body);
            // The lit surface and a glow above it.
            c.DrawRectangle(BlackDraw.V(BlackDraw.A(colour, 0), BlackDraw.A(colour, .25)), null, new Rect(box.X, top - box.Width * .4, box.Width, box.Width * .4));
            c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(150, 255, 255, 255)), 1.2), WaveLine(box, top, amplitude));
            double depth = bottom - top;
            if (depth > 8)
                foreach (var b in Bubbles)
                {
                    double y = bottom - b.Y * depth, r = b.Radius * Math.Clamp(box.Width / 50, .6, 1.8);
                    if (y < top + r + 2) continue;
                    c.DrawEllipse(null, new Pen(BlackDraw.B(Color.FromArgb(140, 255, 255, 255)), 1), new Point(box.X + b.X * box.Width, y), r, r);
                }
        }
    }

    private StreamGeometry WaveLine(Rect box, double top, double amplitude)
    {
        var g = new StreamGeometry();
        using var s = g.Open();
        s.BeginFigure(new Point(box.X - 2, top + Math.Sin(Phase) * amplitude), false);
        for (int i = 1; i <= 18; i++) s.LineTo(new Point(box.X - 2 + (box.Width + 4) * i / 18, top + Math.Sin(Phase + i * .5) * amplitude));
        s.EndFigure(false);
        return g;
    }

    protected static IBrush GlassShine => BlackDraw.H(Color.FromArgb(46, 255, 255, 255), Color.FromArgb(6, 255, 255, 255));
}

/// <summary>Glass Spheres (6.0): a glass ball on a small stand, filled with a waving liquid up to the reading.</summary>
public sealed class ArtGlassSphere : ArtMotion
{
    public ArtGlassSphere(Color colour, int seed) : base(colour, seed) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 16) return;
        double standH = h * .12, d = Math.Min(w, h - standH) - 2, r = d / 2;
        var centre = new Point(w / 2, 1 + r);
        // Glow on the table, the stand.
        c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(Color, .45), 0), new(BlackDraw.A(Color, 0), 1) } }, null, new Point(w / 2, centre.Y + r), r * .8, standH * .9);
        var stand = BlackDraw.Poly(new Point(w / 2 - r * .5, centre.Y + r * .92), new Point(w / 2 + r * .5, centre.Y + r * .92), new Point(w / 2 + r * .62, centre.Y + r + standH * .8), new Point(w / 2 - r * .62, centre.Y + r + standH * .8));
        c.DrawGeometry(BlackDraw.V(Color.Parse("#3A404A"), Color.Parse("#15181D")), new Pen(BlackDraw.B(Color.Parse("#4A515C")), 1), stand);
        // Glass, liquid, shine.
        var ball = new EllipseGeometry(new Rect(centre.X - r, centre.Y - r, d, d));
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(14, 255, 255, 255)), null, ball);
        var inner = new EllipseGeometry(new Rect(centre.X - r + 3, centre.Y - r + 3, d - 6, d - 6));
        double top = centre.Y + r - 3 - (d - 6) * Math.Max(.04, Level);
        Liquid(c, inner, new Rect(centre.X - r, centre.Y - r, d, d), top, centre.Y + r, Color, Math.Min(3.2, r * .07));
        c.DrawGeometry(new RadialGradientBrush
        {
            Center = new RelativePoint(.32, .28, RelativeUnit.Relative), GradientOrigin = new RelativePoint(.32, .28, RelativeUnit.Relative),
            GradientStops = { new(Color.FromArgb(70, 255, 255, 255), 0), new(Color.FromArgb(8, 255, 255, 255), .5), new(Color.FromArgb(30, 255, 255, 255), 1) }
        }, new Pen(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), 1.4), ball);
        using (c.PushTransform(Matrix.CreateRotation(-.6) * Matrix.CreateTranslation(centre.X - r * .38, centre.Y - r * .45)))
            c.DrawEllipse(BlackDraw.B(Color.FromArgb(150, 255, 255, 255)), null, new Point(0, 0), r * .22, r * .11);
    }
}

/// <summary>Potion Bottles (6.0): glass bottles of three shapes with a cork, filled with a bubbling liquid up to the reading.</summary>
public sealed class ArtPotionBottle : ArtMotion
{
    private readonly int shape;
    public ArtPotionBottle(Color colour, int seed, int shape) : base(colour, seed) => this.shape = Math.Abs(shape) % 3;

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 14 || h < 30) return;
        double corkH = h * .07, neck = w * .34, x0 = 1, x1 = w - 1, top = corkH, bottom = h - 4, neckEnd = top + (bottom - top) * .24;
        var body = new StreamGeometry();
        using (var s = body.Open())
        {
            double nl = w / 2 - neck / 2, nr = w / 2 + neck / 2;
            s.BeginFigure(new Point(nl, top), true);
            s.LineTo(new Point(nr, top));
            switch (shape)
            {
                case 0: // round flask
                {
                    double r = Math.Min((x1 - x0) / 2, (bottom - neckEnd) / 2);
                    s.LineTo(new Point(nr, bottom - 2 * r + r * .1));
                    s.ArcTo(new Point(nl, bottom - 2 * r + r * .1), new Size(r, r), 0, true, SweepDirection.Clockwise);
                    break;
                }
                case 1: // cone
                    s.LineTo(new Point(nr, neckEnd)); s.LineTo(new Point(x1, bottom - 6)); s.QuadraticBezierTo(new Point(x1, bottom), new Point(x1 - 6, bottom));
                    s.LineTo(new Point(x0 + 6, bottom)); s.QuadraticBezierTo(new Point(x0, bottom), new Point(x0, bottom - 6)); s.LineTo(new Point(nl, neckEnd));
                    break;
                default: // tall bottle with shoulders
                    s.LineTo(new Point(nr, neckEnd)); s.CubicBezierTo(new Point(x1, neckEnd + 6), new Point(x1, neckEnd + 10), new Point(x1, neckEnd + 26));
                    s.LineTo(new Point(x1, bottom - 8)); s.QuadraticBezierTo(new Point(x1, bottom), new Point(x1 - 8, bottom)); s.LineTo(new Point(x0 + 8, bottom));
                    s.QuadraticBezierTo(new Point(x0, bottom), new Point(x0, bottom - 8)); s.LineTo(new Point(x0, neckEnd + 26));
                    s.CubicBezierTo(new Point(x0, neckEnd + 10), new Point(x0, neckEnd + 6), new Point(nl, neckEnd));
                    break;
            }
            s.EndFigure(true);
        }
        c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(Color, .45), 0), new(BlackDraw.A(Color, 0), 1) } }, null, new Point(w / 2, bottom + 1), w * .55, 6);
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(14, 255, 255, 255)), null, body);
        double fill = Math.Max(.04, Level), lt = bottom - (bottom - neckEnd) * fill;
        Liquid(c, body, new Rect(x0, top, x1 - x0, bottom - top), lt, bottom, Color, Math.Min(2.6, w * .05));
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), 1.4), body);
        c.DrawRectangle(GlassShine, null, new Rect(x0 + w * .16, neckEnd + 8, Math.Max(2, w * .07), Math.Max(4, bottom - neckEnd - 24)), 2, 2);
        // Cork.
        c.DrawRectangle(BlackDraw.V(Color.Parse("#C08A4E"), Color.Parse("#7A5228")), null, new Rect(w / 2 - neck / 2 - 2, 0, neck + 4, corkH + 2), 3, 3);
    }
}

/// <summary>Hologram Towers (6.0): a projector ring with a cone of light and a tower of glowing slices that grows with the
/// reading and floats gently; a scan line runs up the tower.</summary>
public sealed class ArtHoloTower : ArtMotion
{
    private double scan;
    public ArtHoloTower(Color colour, int seed) : base(colour, seed, 0) { }
    protected override void Move(double dt) { scan = (scan + dt * (.35 + .5 * Activity)) % 1; }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 40) return;
        double baseY = h - 10, rx = w * .46, ry = Math.Max(4, w * .13), slice = Math.Max(5, w * .19);
        double towerH = (h - 30) * Math.Max(.05, Level), floatY = Math.Sin(Phase * .6) * 3;
        // Light cone.
        var cone = BlackDraw.Poly(new Point(w / 2 - rx, baseY), new Point(w / 2 - rx * .32, baseY - towerH - 14), new Point(w / 2 + rx * .32, baseY - towerH - 14), new Point(w / 2 + rx, baseY));
        c.DrawGeometry(BlackDraw.V(BlackDraw.A(Color, 0), BlackDraw.A(Color, .16)), null, cone);
        // Projector ring.
        c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(Color, .5), 0), new(BlackDraw.A(Color, 0), 1) } }, null, new Point(w / 2, baseY), rx * 1.2, ry * 1.6);
        c.DrawEllipse(null, new Pen(BlackDraw.B(Palette.Mix(Color, Colors.White, .3)), 2.4), new Point(w / 2, baseY), rx, ry);
        c.DrawEllipse(null, new Pen(BlackDraw.B(BlackDraw.A(Color, .6)), 1), new Point(w / 2, baseY), rx * .7, ry * .7);
        // Slices.
        int n = Math.Max(1, (int)Math.Round(towerH / (slice * 1.05)));
        double half = w * .2;
        for (int k = 0; k < n; k++)
        {
            double y = baseY - 8 - k * slice * 1.05 + floatY, a = .3 + .55 * (k + 1) / n;
            var diamond = BlackDraw.Poly(new Point(w / 2 - half, y), new Point(w / 2, y - slice * .36), new Point(w / 2 + half, y), new Point(w / 2, y + slice * .36));
            c.DrawGeometry(BlackDraw.B(BlackDraw.A(Color, a * .55)), new Pen(BlackDraw.B(BlackDraw.A(Palette.Mix(Color, Colors.White, .4), a)), 1), diamond);
        }
        // Scan line.
        double sy = baseY - 8 - scan * (n * slice * 1.05) + floatY;
        c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(150, 255, 255, 255)), 1.2), new Point(w / 2 - half * .9, sy), new Point(w / 2 + half * .9, sy));
    }
}

/// <summary>
/// Coolant Loop (6.0): a custom water loop. Reservoir with rising bubbles, tubes to the processor and graphics blocks and the
/// radiator, a spinning pump. The coolant flows faster with the pump and takes the colour of the processor temperature
/// (it turns red only at the warning). The blocks and the radiator are empty frames: their values sit on top as text.
/// The scene is drawn in a 330 × 240 space; <see cref="Blocks"/> tells where the value frames go.
/// </summary>
public sealed class ArtCoolantLoop : ArtMotion
{
    public static readonly Size Space = new(330, 240);
    /// <summary>Processor block, graphics block (in the 330 × 240 space).</summary>
    public static readonly Rect[] Blocks = { new(104, 14, 132, 86), new(104, 116, 132, 86) };
    private double flow, pump;
    private Color coolant;

    public ArtCoolantLoop(Color colour) : base(colour, 5, 7) { coolant = colour; }

    /// <summary>The coolant colour (the processor temperature colour).</summary>
    public void Tint(Color colour) { coolant = colour; InvalidateVisual(); }
    public double Flow => flow;
    protected override void Move(double dt)
    {
        flow = (flow + dt * (18 + 60 * Activity)) % 40;
        pump = (pump + dt * (200 + 700 * Activity)) % 360;
    }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 40) return;
        double s = Math.Min(w / Space.Width, h / Space.Height);
        using var _ = c.PushTransform(Matrix.CreateScale(s, s) * Matrix.CreateTranslation((w - Space.Width * s) / 2, (h - Space.Height * s) / 2));
        void Tube(params Point[] p)
        {
            var g = new StreamGeometry(); using (var q = g.Open()) { q.BeginFigure(p[0], false); for (int i = 1; i < p.Length; i++) q.LineTo(p[i]); q.EndFigure(false); }
            c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(40, 255, 255, 255)), 14) { LineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round }, g);
            c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(coolant, .85)), 8) { LineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round }, g);
            c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(150, 255, 255, 255)), 2) { DashStyle = new DashStyle(new double[] { 3, 7 }, -flow / 2), LineCap = PenLineCap.Round }, g);
        }
        // Tubes: reservoir → processor → graphics → radiator → pump → reservoir.
        Tube(new Point(52, 40), new Point(104, 40));
        Tube(new Point(236, 57), new Point(268, 57), new Point(268, 72));
        Tube(new Point(268, 190), new Point(268, 222), new Point(170, 222), new Point(170, 202));
        Tube(new Point(170, 100), new Point(170, 116));
        Tube(new Point(104, 186), new Point(70, 186), new Point(52, 186));
        // Reservoir.
        var res = new Rect(14, 14, 40, 150);
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(14, 255, 255, 255)), null, res, 20, 20);
        var resInner = new RoundedRect(res.Deflate(4), 16).Rect;
        double lt = resInner.Bottom - resInner.Height * (.55 + .35 * Math.Max(.05, Level));
        Liquid(c, new RectangleGeometry(new RoundedRect(res.Deflate(4), 16).Rect), resInner, lt, resInner.Bottom, coolant, 2);
        c.DrawRectangle(null, new Pen(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), 1.4), res, 20, 20);
        c.DrawRectangle(GlassShine, null, new Rect(res.X + 7, res.Y + 18, 5, res.Height - 36), 2, 2);
        // Pump with a spinning rotor.
        var pc = new Point(34, 196);
        c.DrawEllipse(BlackDraw.B(Color.Parse("#14171C")), new Pen(BlackDraw.B(Color.Parse("#3A414E")), 3), pc, 26, 26);
        using (c.PushTransform(Matrix.CreateRotation(pump * Math.PI / 180) * Matrix.CreateTranslation(pc.X, pc.Y)))
            for (int k = 0; k < 6; k++)
            {
                double a = k * Math.PI / 3;
                var blade = BlackDraw.Poly(new Point(0, 0), BlackDraw.Polar(new Point(0, 0), 20, a - .25), BlackDraw.Polar(new Point(0, 0), 21, a + .15));
                c.DrawGeometry(BlackDraw.B(Color.Parse("#D8DDE6")), null, blade);
            }
        c.DrawEllipse(BlackDraw.B(Color.Parse("#2A303A")), new Pen(BlackDraw.B(coolant), 1.5), pc, 5, 5);
        // Blocks (frames only) and radiator.
        foreach (var b in Blocks)
        {
            c.DrawRectangle(BlackDraw.V(Color.Parse("#171B22"), Color.Parse("#0E1116")), new Pen(BlackDraw.B(BlackDraw.A(coolant, .8)), 2), b, 12, 12);
            c.DrawRectangle(BlackDraw.B(BlackDraw.A(coolant, .12)), null, b.Deflate(6), 8, 8);
        }
        var rad = new Rect(252, 72, 34, 118);
        c.DrawRectangle(BlackDraw.B(Color.Parse("#14171C")), new Pen(BlackDraw.B(Color.Parse("#3A414E")), 1.5), rad, 6, 6);
        for (int k = 0; k < 9; k++) c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#3A414E")), 3), new Point(rad.X + 5, rad.Y + 10 + k * 12), new Point(rad.Right - 5, rad.Y + 10 + k * 12));
    }
}

/// <summary>Isometric Flow (6.0): a line from a part to its value; light pulses run along it, faster with the load.</summary>
public sealed class ArtFlowLine : ArtMotion
{
    private double run;
    public ArtFlowLine(Color colour, int seed) : base(colour, seed, 0) { run = new Random(seed).NextDouble(); }
    protected override void Move(double dt) { run = (run + dt * (.25 + .9 * Activity)) % 1; }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 8) return;
        double y = h / 2;
        c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(Color, .28)), 2), new Point(0, y), new Point(w, y));
        c.DrawEllipse(BlackDraw.B(Color), null, new Point(2, y), 3, 3);
        for (int k = 0; k < 2; k++)
        {
            double x = ((run + k * .5) % 1) * w;
            c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(Color, .9), 0), new(BlackDraw.A(Color, 0), 1) } }, null, new Point(x, y), 9, 5);
            c.DrawEllipse(BlackDraw.B(Palette.Mix(Color, Colors.White, .5)), null, new Point(x, y), 2, 2);
        }
    }
}

/// <summary>
/// 6.0: data pulses for wire drawings (Isometric Core, Mainboard): small lights that run along polylines while full motion
/// is on. The drawing calls <see cref="Draw"/> for every wire; the pulses stand still when motion is off.
/// </summary>
public static class WirePulse
{
    /// <summary>The points of an "M x,y L x,y …" path.</summary>
    public static Point[] Points(string path)
    {
        var numbers = System.Text.RegularExpressions.Regex.Matches(path, @"-?\d+(\.\d+)?").Select(m => double.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        var points = new Point[numbers.Length / 2];
        for (int i = 0; i < points.Length; i++) points[i] = new Point(numbers[2 * i], numbers[2 * i + 1]);
        return points;
    }

    /// <summary>The point at <paramref name="share"/> (0..1) of the way along a polyline.</summary>
    public static Point At(IReadOnlyList<Point> points, double share)
    {
        double total = 0; for (int i = 1; i < points.Count; i++) total += Distance(points[i - 1], points[i]);
        if (points.Count == 0) return default;
        double left = total * Math.Clamp(share, 0, 1);
        for (int i = 1; i < points.Count; i++)
        {
            double d = Distance(points[i - 1], points[i]);
            if (left <= d && d > 0) { double t = left / d; return new Point(points[i - 1].X + (points[i].X - points[i - 1].X) * t, points[i - 1].Y + (points[i].Y - points[i - 1].Y) * t); }
            left -= d;
        }
        return points[^1];
    }

    private static double Distance(Point a, Point b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    /// <summary>One light on a wire, at a place given by the clock (<paramref name="time"/>) and the wire's own offset.</summary>
    public static void Draw(DrawingContext c, IReadOnlyList<Point> points, Color colour, double time, double offset, double speed = .45)
    {
        if (points.Count < 2) return;
        double share = ((time * speed + offset) % 1 + 1) % 1;
        var p = At(points, share);
        c.DrawEllipse(BlackDraw.B(BlackDraw.A(colour, .28)), null, p, 4.5, 4.5);
        c.DrawEllipse(BlackDraw.B(Palette.Mix(colour, Colors.White, .55)), null, p, 1.8, 1.8);
    }
}

/// <summary>Keeps a plain control on the motion clock: its time runs while full motion is on and it is on screen.</summary>
public sealed class MotionTime : IMotionArt
{
    private readonly Control owner;
    public double Time { get; private set; }
    public MotionTime(Control owner, double start = 0)
    {
        this.owner = owner; Time = start;
        owner.AttachedToVisualTree += (_, _) => MotionClock.Join(this);
        owner.DetachedFromVisualTree += (_, _) => MotionClock.Leave(this);
    }
    public bool IsEffectivelyVisible => owner.IsEffectivelyVisible;
    public void Advance(double dt, bool full)
    {
        if (!full || !(dt > 0)) return;
        Time += dt; owner.InvalidateVisual();
    }
}

/// <summary>
/// 6.1.0: keeps the illustration of a part alive. Its light breathes on the motion clock, faster and deeper the busier the
/// part is (processor and graphics follow their own load, the other parts the processor's). Only the opacity changes, so no
/// layout moves; with motion off, in full-screen programs and on battery the picture stands still.
/// </summary>
public sealed class PartPulse : IMotionArt
{
    private readonly Control picture; private readonly Func<double> load; private readonly double start;
    private double phase, activity = .2, sinceRead = 9, strength = 1;
    public PartPulse(Control picture, Func<double> load, double start = 0)
    {
        this.picture = picture; this.load = load; this.start = phase = start;
        picture.AttachedToVisualTree += (_, _) => MotionClock.Join(this);
        picture.DetachedFromVisualTree += (_, _) => MotionClock.Leave(this);
    }
    public bool IsEffectivelyVisible => picture.IsEffectivelyVisible;
    /// <summary>How busy the part is (0..1), for tests.</summary>
    public double Activity => activity;
    /// <summary>Holds every part picture still (tests that measure which designs move: the pulse is only a small light).</summary>
    public static bool Resting { get; set; }
    public void Advance(double dt, bool full)
    {
        // Without the full motion the picture keeps the strength it has: nothing changes on screen any more.
        if (!full || !(dt > 0) || Resting) return;
        sinceRead += dt;
        if (sinceRead >= 1) { sinceRead = 0; try { activity += (Math.Clamp(load(), 0, 1) - activity) * .6; } catch { } }
        phase += dt * (.9 + 3.6 * activity);
        double next = 1 - (.05 + .2 * activity) * (.5 - .5 * Math.Cos(phase));
        if (Math.Abs(next - strength) < .008) return;
        strength = next; picture.Opacity = next;
    }
}

/// <summary>
/// 6.1.0: the planets of the gallery Orbit designs travel slowly round their orbits with the full motion (inner orbit
/// fastest); with less motion they stay where they are. The caption travels under its planet.
/// </summary>
public sealed class OrbitSpin : IMotionArt
{
    private readonly Control host; private readonly double cx, cy;
    private readonly List<(Control Planet, Control Label, double Radius, double Angle, int Orbit)> planets = new();
    private double turned;
    public OrbitSpin(Control host, double cx, double cy)
    {
        this.host = host; this.cx = cx; this.cy = cy;
        host.AttachedToVisualTree += (_, _) => MotionClock.Join(this);
        host.DetachedFromVisualTree += (_, _) => MotionClock.Leave(this);
    }
    public void Add(Control planet, Control label, double radius, double angle, int orbit) => planets.Add((planet, label, radius, angle, orbit));
    public bool IsEffectivelyVisible => host.IsEffectivelyVisible;
    /// <summary>How far the orbits have turned so far (radians on the inner orbit), for tests.</summary>
    public double Turned => turned;
    public void Advance(double dt, bool full)
    {
        if (!full || !(dt > 0)) return;
        turned += dt * .12;
        foreach (var (planet, label, radius, angle, orbit) in planets)
        {
            double a = angle + turned / (1 + orbit * .6), x = cx + radius * Math.Cos(a), y = cy + radius * Math.Sin(a);
            Canvas.SetLeft(planet, x - 25); Canvas.SetTop(planet, y - 25); Canvas.SetLeft(label, x - 30); Canvas.SetTop(label, y + 25);
        }
    }
}
