using Avalonia;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Edison bulb (6.0): a filament bulb hanging on its wire, glowing as bright as its reading in the part's colour. With full
/// motion the bulb sways a little and the filament flickers like a real one; above 90 °C it glows red.
/// </summary>
public sealed class ArtEdisonBulb : ArtMotion
{
    public static readonly Color WarnColour = Color.Parse("#FF3B3B");
    private bool warn;
    public ArtEdisonBulb(Color colour, int seed = 0) : base(colour, seed, 0) { }
    public bool Warn { get => warn; set { if (warn == value) return; warn = value; InvalidateVisual(); } }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 50) return;
        var tone = warn ? WarnColour : Color;
        double sway = Math.Sin(Phase * .5) * 1.6 * Math.PI / 180;
        using (c.PushTransform(Matrix.CreateTranslation(-w / 2, 0) * Matrix.CreateRotation(sway) * Matrix.CreateTranslation(w / 2, 0)))
        {
            double capTop = h * .38, capH = h * .1, bulbTop = capTop + capH, rx = w * .42, ry = (h - bulbTop) * .5 - 1, cy = bulbTop + ry;
            c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(110, 160, 166, 176)), 1), new Point(w / 2, 0), new Point(w / 2, capTop));
            var brass = BlackDraw.H(Color.Parse("#7A5A2A"), Color.Parse("#D8B26A"));
            c.DrawRectangle(brass, null, new Rect(w / 2 - w * .17, capTop, w * .34, capH), 2, 2);
            for (int k = 1; k < 4; k++) c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(120, 60, 40, 10)), 1), new Point(w / 2 - w * .17, capTop + capH * k / 4), new Point(w / 2 + w * .17, capTop + capH * k / 4));
            // Brightness: the reading, with a soft flicker.
            double flicker = 1 - .07 * Math.Max(0, Math.Sin(Phase * 5.3) * Math.Sin(Phase * 2.1 + 1));
            double glow = (.15 + .85 * Level) * flicker;
            c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(tone, .55 * glow), 0), new(BlackDraw.A(tone, 0), 1) } }, null, new Point(w / 2, cy), w * .9, ry * 1.5);
            c.DrawEllipse(new RadialGradientBrush
            {
                GradientOrigin = new RelativePoint(.45, .4, RelativeUnit.Relative),
                GradientStops = { new(BlackDraw.A(Palette.Mix(tone, Colors.White, .35), .35 + .5 * glow), 0), new(BlackDraw.A(tone, .25 + .35 * glow), .7), new(BlackDraw.A(Palette.Mix(tone, Colors.Black, .4), .5), 1) }
            }, new Pen(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), 1), new Point(w / 2, cy), rx, ry);
            // The filament: a zigzag glowing white-hot with the reading.
            var wire = new StreamGeometry();
            using (var s = wire.Open())
            {
                double x0 = w / 2 - rx * .32, top = cy - ry * .35, bottom = cy + ry * .3;
                s.BeginFigure(new Point(w / 2 - rx * .12, bulbTop), false); s.LineTo(new Point(x0, bottom));
                for (int k = 0; k < 4; k++) s.LineTo(new Point(x0 + rx * .64 * (k + 1) / 4, k % 2 == 0 ? top : bottom));
                s.LineTo(new Point(w / 2 + rx * .12, bulbTop)); s.EndFigure(false);
            }
            c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(Palette.Mix(tone, Colors.White, .7), .4 + .6 * glow)), 1.4), wire);
            c.DrawRectangle(BlackDraw.B(Color.FromArgb(70, 255, 255, 255)), null, new Rect(w / 2 - rx * .7, cy - ry * .6, Math.Max(1.5, w * .06), ry * .8), 1, 1);
        }
    }
}

/// <summary>Neon tube (6.0): a glowing line lit up to its reading. With full motion it hums and now and then flickers.</summary>
public sealed class ArtNeonBar : ArtMotion
{
    private bool warn;
    public ArtNeonBar(Color colour, int seed = 0) : base(colour, seed, 0) { }
    public bool Warn { get => warn; set { if (warn == value) return; warn = value; InvalidateVisual(); } }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 4) return;
        var tone = warn ? ArtEdisonBulb.WarnColour : Color; double y = h / 2, t = Math.Max(2, h * .35);
        c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(30, 255, 255, 255)), t) { LineCap = PenLineCap.Round }, new Point(t, y), new Point(w - t, y));
        double x = t + (w - 2 * t) * Level; if (Level <= .003) return;
        // A hum, and a short flicker now and then (more often while warning).
        double hum = .9 + .1 * Math.Sin(Phase * 9), dip = Math.Sin(Phase * (warn ? 3.1 : 1.3) + Speed) > (warn ? .7 : .985) ? .35 : 1;
        double on = hum * dip;
        c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(tone, .22 * on)), t * 3.5) { LineCap = PenLineCap.Round }, new Point(t, y), new Point(x, y));
        c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(tone, .9 * on)), t) { LineCap = PenLineCap.Round }, new Point(t, y), new Point(x, y));
        c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(Palette.Mix(tone, Colors.White, .7), on)), Math.Max(1, t * .35)) { LineCap = PenLineCap.Round }, new Point(t, y), new Point(x, y));
    }
}

/// <summary>
/// RGB strip (6.0): a strip of LEDs lit up to its reading. Processor and graphics in their colour (red while warning), the
/// other parts in a rainbow that flows along the strip with full motion.
/// </summary>
public sealed class ArtLedStrip : ArtMotion
{
    private bool warn;
    public ArtLedStrip(Color colour, int seed = 0) : base(colour, seed, 0) { }
    public bool Rainbow { get; init; }
    public int Count { get; init; } = 24;
    public bool Warn { get => warn; set { if (warn == value) return; warn = value; InvalidateVisual(); } }

    private static Color Hue(double hue)
    {
        hue = (hue % 1 + 1) % 1; double r = Math.Abs(hue * 6 - 3) - 1, g = 2 - Math.Abs(hue * 6 - 2), b = 2 - Math.Abs(hue * 6 - 4);
        static byte B(double v) => (byte)(Math.Clamp(v, 0, 1) * 255);
        return Color.FromRgb(B(r), B(g), B(b));
    }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 6) return;
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(200, 8, 9, 12)), new Pen(BlackDraw.B(Color.FromArgb(40, 255, 255, 255)), 1), new Rect(.5, .5, w - 1, h - 1), h / 2, h / 2);
        int n = Math.Max(4, Count); double pad = h * .22, gap = Math.Max(1.5, w * .006), size = (w - 2 * pad - gap * (n - 1)) / n;
        double lit = Level * n;
        for (int k = 0; k < n; k++)
        {
            var led = new Rect(pad + k * (size + gap), pad, size, h - 2 * pad);
            double on = Math.Clamp(lit - k, 0, 1);
            if (on <= 0) { c.DrawRectangle(BlackDraw.B(Color.FromArgb(22, 255, 255, 255)), null, led, size * .3, size * .3); continue; }
            var colour = warn ? ArtEdisonBulb.WarnColour : Rainbow ? Hue(.83 + k / (double)n * .45 - Phase * .03) : Color;
            c.DrawRectangle(BlackDraw.B(BlackDraw.A(colour, .25 * on)), null, led.Inflate(1.5), size * .4, size * .4);
            c.DrawRectangle(BlackDraw.B(BlackDraw.A(colour, on)), null, led, size * .3, size * .3);
        }
    }
}
