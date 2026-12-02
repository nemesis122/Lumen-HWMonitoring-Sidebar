using Avalonia;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Cockpit gauge (6.0): a round instrument with a scale, numbers and a red line; the needle glides to the reading and,
/// with full motion, trembles a little under load like a real one.
/// </summary>
public sealed class ArtCockpitGauge : ArtMotion
{
    public ArtCockpitGauge(Color colour, int seed = 0) : base(colour, seed, 0) { }
    /// <summary>Scale numbers 0 … Max in steps of 10 (none when 0).</summary>
    public int Max { get; init; } = 100;
    public bool Numbers { get; init; } = true;

    public override void Render(DrawingContext c)
    {
        double s = Math.Min(Bounds.Width, Bounds.Height); if (s < 40) return;
        var centre = new Point(Bounds.Width / 2, Bounds.Height / 2); double R = s / 2 - 2;
        const double from = Math.PI * .75, sweep = Math.PI * 1.5;
        c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(Color.Parse("#1A1D24"), 0), new(Color.Parse("#0A0B0F"), 1) } }, new Pen(BlackDraw.B(Color.Parse("#3A3F4A")), Math.Max(2, R * .05)), centre, R, R);
        c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(Color.Parse("#FF3B3B"), .85)), R * .07), BlackDraw.Arc(centre, R * .86, from + sweep * .82, sweep * .18));
        var tick = new Pen(BlackDraw.B(Color.FromArgb(170, 255, 255, 255)), 1.2);
        int steps = 50;
        for (int k = 0; k <= steps; k++)
        {
            double a = from + sweep * k / steps, inner = R * (k % 5 == 0 ? .76 : .82);
            c.DrawLine(k % 5 == 0 ? new Pen(BlackDraw.B(Color.FromArgb(230, 255, 255, 255)), 1.8) : tick, new Point(centre.X + inner * Math.Cos(a), centre.Y + inner * Math.Sin(a)), new Point(centre.X + R * .9 * Math.Cos(a), centre.Y + R * .9 * Math.Sin(a)));
            if (Numbers && k % 5 == 0 && R > 60)
            {
                var text = new FormattedText((Max * k / steps).ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                    new Typeface(Ui.GraphFont, FontStyle.Normal, FontWeight.SemiBold), R * .1, BlackDraw.B(Color.FromArgb(200, 255, 255, 255)));
                c.DrawText(text, new Point(centre.X + R * .63 * Math.Cos(a) - text.Width / 2, centre.Y + R * .63 * Math.Sin(a) - text.Height / 2));
            }
        }
        double tremble = Math.Sin(Phase * 13) * .006 * Activity;
        double na = from + sweep * Math.Clamp(Level + tremble, 0, 1);
        var tip = new Point(centre.X + R * .84 * Math.Cos(na), centre.Y + R * .84 * Math.Sin(na));
        var tail = new Point(centre.X - R * .14 * Math.Cos(na), centre.Y - R * .14 * Math.Sin(na));
        c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(Color, .35)), R * .06) { LineCap = PenLineCap.Round }, tail, tip);
        c.DrawLine(new Pen(BlackDraw.B(Color), Math.Max(2, R * .03)) { LineCap = PenLineCap.Round }, tail, tip);
        c.DrawEllipse(BlackDraw.B(Color.Parse("#E8EAEE")), null, centre, R * .06, R * .06);
    }
}

/// <summary>Thermometer (6.0): a glass thermometer with a bulb and a scale; the column glides to the reading, the bulb glows.</summary>
public sealed class ArtThermometer : ArtMotion
{
    private bool warn;
    public ArtThermometer(Color colour, int seed = 0) : base(colour, seed, 0) { }
    public bool Warn { get => warn; set { if (warn == value) return; warn = value; InvalidateVisual(); } }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 14 || h < 60) return;
        var tone = warn ? ArtEdisonBulb.WarnColour : Color;
        double br = w * .42, cx = w / 2, by = h - br - 1, tw = w * .36, top = tw / 2 + 1;
        var glass = new Pen(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), 1.2);
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(26, 255, 255, 255)), glass, new Rect(cx - tw / 2, 1, tw, by - 1), tw / 2, tw / 2);
        for (int k = 1; k < 10; k++) { double y = by - br - (by - br - top) * k / 10; c.DrawLine(glass, new Point(cx + tw / 2 + 2, y), new Point(cx + tw / 2 + (k % 5 == 0 ? 7 : 4), y)); }
        double inner = tw * .45, columnTop = by - br * .4 - (by - br * .4 - top) * Level;
        var mercury = BlackDraw.H(Palette.Mix(tone, Colors.White, .25), Palette.Mix(tone, Colors.Black, .25));
        c.DrawRectangle(mercury, null, new Rect(cx - inner / 2, columnTop, inner, by - columnTop), inner / 2, inner / 2);
        double pulse = .5 + .5 * Math.Sin(Phase * 1.2);
        c.DrawEllipse(BlackDraw.B(BlackDraw.A(tone, .18 + .12 * pulse * Level)), null, new Point(cx, by), br * 1.5, br * 1.5);
        c.DrawEllipse(new RadialGradientBrush { GradientOrigin = new RelativePoint(.4, .35, RelativeUnit.Relative), GradientStops = { new(Palette.Mix(tone, Colors.White, .45), 0), new(tone, .6), new(Palette.Mix(tone, Colors.Black, .3), 1) } },
            glass, new Point(cx, by), br, br);
    }
}

/// <summary>Energy can (6.0): a drinks can with a vertical brand name, filled in colour up to the reading; with full motion it fizzes.</summary>
public sealed class ArtCan : ArtMotion
{
    private bool warn;
    public ArtCan(Color colour, int seed = 0) : base(colour, seed, 7) { }
    public bool Warn { get => warn; set { if (warn == value) return; warn = value; InvalidateVisual(); } }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 50) return;
        var tone = warn ? ArtEdisonBulb.WarnColour : Color;
        double lid = Math.Max(4, h * .05);
        var metal = BlackDraw.H(Color.Parse("#C9CDD6"), Color.Parse("#6A707C"));
        c.DrawRectangle(metal, null, new Rect(w * .12, 0, w * .76, lid), 2, 2);
        c.DrawRectangle(metal, null, new Rect(w * .12, h - lid, w * .76, lid), 2, 2);
        var body = new Rect(1, lid, w - 2, h - 2 * lid);
        c.DrawRectangle(BlackDraw.H(Color.Parse("#2A2E36"), Color.Parse("#14161B")), null, body, 3, 3);
        double y = body.Bottom - body.Height * Level;
        var fill = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops = { new(Palette.Mix(tone, Colors.Black, .35), 0), new(Palette.Mix(tone, Colors.White, .25), .3), new(tone, .6), new(Palette.Mix(tone, Colors.Black, .45), 1) }
        };
        if (Level > 0)
            using (c.PushClip(new RoundedRect(body, 3)))
            {
                c.DrawRectangle(fill, null, new Rect(body.X, y, body.Width, body.Bottom - y));
                foreach (var b in Bubbles) c.DrawEllipse(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), null, new Point(body.X + body.Width * b.X, body.Bottom - (body.Bottom - y) * b.Y), b.Radius * .7, b.Radius * .7);
            }
        // The brand, written down the can.
        var brand = new FormattedText("LUMEN", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            new Typeface(Ui.DesignFont(Ui.FamilyFor("anton")), FontStyle.Normal, FontWeight.Bold), Math.Min(w * .55, body.Height / 4.2), BlackDraw.B(Color.FromArgb(220, 255, 255, 255)));
        using (c.PushTransform(Matrix.CreateTranslation(-brand.Width / 2, -brand.Height / 2) * Matrix.CreateRotation(-Math.PI / 2) * Matrix.CreateTranslation(w / 2, body.Y + body.Height / 2)))
            c.DrawText(brand, new Point(0, 0));
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(60, 255, 255, 255)), null, new Rect(w * .16, body.Y + 4, Math.Max(1.5, w * .07), body.Height - 8), 1, 1);
    }
}

/// <summary>Coffee cup (6.0): a cup on its saucer, filled up to the reading; with full motion steam rises from it.</summary>
public sealed class ArtCup : ArtMotion
{
    private bool warn;
    public ArtCup(Color colour, int seed = 0) : base(colour, seed, 0) { }
    public bool Warn { get => warn; set { if (warn == value) return; warn = value; InvalidateVisual(); } }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 30) return;
        var tone = warn ? ArtEdisonBulb.WarnColour : Color;
        double steamH = h * .28, cupTop = steamH, cupW = w * .72, cupH = h - steamH - h * .1, x = (w - cupW) / 2 - w * .05;
        // Steam: three soft wisps rising and fading, stronger the hotter (fuller) the cup.
        for (int k = 0; k < 3; k++)
        {
            double t = ((Phase * .12 + k / 3.0) % 1 + 1) % 1, sx = x + cupW * (.3 + .2 * k);
            var wisp = new StreamGeometry();
            using (var s = wisp.Open())
            {
                s.BeginFigure(new Point(sx, cupTop - 2 - steamH * t * .3), false);
                for (int i = 1; i <= 6; i++) s.LineTo(new Point(sx + Math.Sin(Phase * .8 + i * 1.1 + k) * w * .03, cupTop - 2 - steamH * (t * .3 + i * .11)));
                s.EndFigure(false);
            }
            c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb((byte)(90 * (1 - t) * (.3 + .7 * Level)), 255, 255, 255)), 1.6) { LineCap = PenLineCap.Round }, wisp);
        }
        var cup = new StreamGeometry();
        using (var s = cup.Open())
        {
            s.BeginFigure(new Point(x, cupTop), true); s.LineTo(new Point(x + cupW, cupTop));
            s.CubicBezierTo(new Point(x + cupW, cupTop + cupH * .7), new Point(x + cupW * .85, cupTop + cupH), new Point(x + cupW * .5, cupTop + cupH));
            s.CubicBezierTo(new Point(x + cupW * .15, cupTop + cupH), new Point(x, cupTop + cupH * .7), new Point(x, cupTop)); s.EndFigure(true);
        }
        c.DrawEllipse(null, new Pen(BlackDraw.B(Color.Parse("#E6E8EC")), Math.Max(2, w * .05)), new Point(x + cupW + w * .03, cupTop + cupH * .38), w * .09, cupH * .22);
        c.DrawGeometry(BlackDraw.H(Color.Parse("#F2F3F5"), Color.Parse("#B8BCC4")), null, cup);
        double y = cupTop + 3 + (cupH - 6) * (1 - Level);
        if (Level > 0)
            using (c.PushGeometryClip(cup))
                c.DrawRectangle(BlackDraw.V(Palette.Mix(tone, Colors.White, .15), Palette.Mix(tone, Colors.Black, .25)), null, new Rect(x + 3, y + Math.Sin(Phase) * .8, cupW - 6, cupTop + cupH - y));
        c.DrawEllipse(BlackDraw.H(Color.Parse("#E6E8EC"), Color.Parse("#9AA0AA")), null, new Point(x + cupW / 2, h - h * .06), cupW * .62, h * .05);
    }
}

/// <summary>
/// Solar system (6.0): a sun with the name in the middle and a planet per part on its orbit, as large as its reading. With
/// full motion the planets travel round the sun, the inner ones faster.
/// </summary>
public sealed class ArtSolar : ArtMotion
{
    private sealed class Planet { public Color Colour; public double Level, Target; public bool First = true; }
    private readonly List<Planet> planets = new();
    public ArtSolar(Color sun) : base(sun, 11, 0) { }
    public int Add(Color colour) { planets.Add(new Planet { Colour = colour }); return planets.Count - 1; }
    public void Set(int k, double? f)
    {
        var p = planets[k]; p.Target = Math.Clamp(f is double v && double.IsFinite(v) ? v : 0, 0, 1);
        if (p.First || !Motion.Enabled) { p.Level = p.Target; p.First = false; }
        InvalidateVisual();
    }
    protected override void Glide(double dt) { foreach (var p in planets) p.Level = Toward(p.Level, p.Target, dt); }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 60 || h < 40) return;
        var centre = new Point(w / 2, h / 2); double rx = w / 2 - 12, ry = h / 2 - 10;
        var rnd = new Random(5);
        for (int k = 0; k < 40; k++) c.DrawEllipse(BlackDraw.B(Color.FromArgb((byte)(60 + rnd.Next(120)), 255, 255, 255)), null, new Point(rnd.NextDouble() * w, rnd.NextDouble() * h), .8, .8);
        int n = Math.Max(1, planets.Count);
        for (int k = 0; k < planets.Count; k++)
        {
            double f = (k + 1.6) / (n + 1.2), orx = rx * f, ory = ry * f;
            c.DrawEllipse(null, new Pen(BlackDraw.B(Color.FromArgb(40, 255, 255, 255)), 1), centre, orx, ory);
            double a = k * 2.2 + Phase * .12 / Math.Sqrt(f);
            var p = new Point(centre.X + orx * Math.Cos(a), centre.Y + ory * Math.Sin(a));
            double r = 4 + 7 * planets[k].Level;
            c.DrawEllipse(BlackDraw.B(BlackDraw.A(planets[k].Colour, .25)), null, p, r * 1.7, r * 1.7);
            c.DrawEllipse(new RadialGradientBrush { GradientOrigin = new RelativePoint(.35, .3, RelativeUnit.Relative), GradientStops = { new(Palette.Mix(planets[k].Colour, Colors.White, .4), 0), new(planets[k].Colour, .6), new(Palette.Mix(planets[k].Colour, Colors.Black, .35), 1) } }, null, p, r, r);
        }
        double sr = Math.Min(rx, ry) * .26, glow = 1 + .05 * Math.Sin(Phase);
        c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(Color, .5), 0), new(BlackDraw.A(Color, 0), 1) } }, null, centre, sr * 2 * glow, sr * 2 * glow);
        c.DrawEllipse(new RadialGradientBrush { GradientOrigin = new RelativePoint(.4, .35, RelativeUnit.Relative), GradientStops = { new(Palette.Mix(Color, Colors.White, .5), 0), new(Color, .7), new(Palette.Mix(Color, Colors.Black, .2), 1) } }, null, centre, sr, sr);
        var name = new FormattedText("LUMEN", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(Ui.GraphFont, FontStyle.Normal, FontWeight.Bold), sr * .42, BlackDraw.B(Color.Parse("#3A2400")));
        c.DrawText(name, new Point(centre.X - name.Width / 2, centre.Y - name.Height / 2));
    }
}

/// <summary>Nixie tube glass (6.0): the glass, the anode mesh and a warm glow behind the digits; with full motion the glow flickers.</summary>
public sealed class ArtNixieGlass : ArtMotion
{
    public ArtNixieGlass(int seed = 0) : base(Color.Parse("#FF8A2A"), seed, 0) { }
    public int Tubes { get; init; } = 2;

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 30) return;
        int n = Math.Max(1, Tubes); double gap = 4, tw = (w - gap * (n - 1)) / n;
        double flicker = .85 + .15 * Math.Sin(Phase * 7.3) * Math.Sin(Phase * 3.1);
        var mesh = new Pen(BlackDraw.B(Color.FromArgb(28, 255, 190, 120)), .8);
        for (int k = 0; k < n; k++)
        {
            var tube = new Rect(k * (tw + gap), 0, tw, h);
            c.DrawRectangle(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(Color, .32 * flicker), 0), new(BlackDraw.A(Color, .04), 1) } }, new Pen(BlackDraw.B(Color.FromArgb(70, 255, 220, 180)), 1), tube, tw * .45, tw * .45);
            using (c.PushClip(new RoundedRect(tube.Deflate(2), tw * .4)))
            {
                for (double x = tube.X + 4; x < tube.Right; x += 6) c.DrawLine(mesh, new Point(x, tube.Y), new Point(x, tube.Bottom));
                for (double y = tube.Y + 4; y < tube.Bottom; y += 6) c.DrawLine(mesh, new Point(tube.X, y), new Point(tube.Right, y));
            }
            c.DrawRectangle(BlackDraw.B(Color.FromArgb(50, 255, 255, 255)), null, new Rect(tube.X + tw * .14, tube.Y + h * .08, Math.Max(1.5, tw * .06), h * .5), 1, 1);
        }
    }
}
