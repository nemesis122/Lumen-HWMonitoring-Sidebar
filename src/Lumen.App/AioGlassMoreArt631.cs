using Avalonia;
using Avalonia.Media;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the drawings of forty-two further animated designs chosen from the drafts 43–54 and 85–114. Like every drawing
/// of the glass designs they carry no numbers; the values are bound to their sensors beside them. Level glides to the
/// reading; Phase and Activity move them (Motion).
/// </summary>
public abstract class ArtGlassBase : ArtTubeBase
{
    protected ArtGlassBase(Color colour, int seed, int bubbles = 6) : base(colour, seed, bubbles) { }

    /// <summary>A glass ball filled to <paramref name="level"/>.</summary>
    protected void Ball(DrawingContext c, Point centre, double r, double level, Color colour)
    {
        var ball = new EllipseGeometry(new Rect(centre.X - r, centre.Y - r, 2 * r, 2 * r));
        c.DrawGeometry(TubeKit.W(14), null, ball);
        var inner = new EllipseGeometry(new Rect(centre.X - r + 2, centre.Y - r + 2, 2 * r - 4, 2 * r - 4));
        Liquid(c, inner, new Rect(centre.X - r, centre.Y - r, 2 * r, 2 * r), centre.Y + r - 2 * r * Math.Clamp(level, .03, .97), centre.Y + r, colour, Math.Min(2.5, r * .08));
        c.DrawGeometry(Iso3D.Shine, new Pen(TubeKit.W(110), 1.1), ball);
    }

    /// <summary>A glass vessel of any shape filled to <paramref name="level"/> of its box.</summary>
    protected void Vessel(DrawingContext c, Geometry shape, Rect box, double level, Color colour, double amplitude = 1.5)
    {
        c.DrawGeometry(TubeKit.W(14), null, shape);
        Liquid(c, shape, box, box.Bottom - box.Height * Math.Clamp(level, .02, .98), box.Bottom, colour, amplitude);
        c.DrawGeometry(null, new Pen(TubeKit.W(120), 1.2), shape);
    }

    /// <summary>A share of the unit interval that changes from one index to the next (spread like the golden ratio).</summary>
    protected static double Spread(int k, double offset = 0) => (k * .618034 + offset) % 1;
}

// ---------------------------------------------------------------- drafts 43–54

/// <summary>Crystal Prisms: a glowing crystal grows with the reading; its light pulses and a sparkle climbs it.</summary>
public sealed class ArtCrystalPrism : ArtGlassBase
{
    public ArtCrystalPrism(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        double cw = Math.Min(w * .42, 26), cx = w / 2, bottom = h - 4, height = (h - 8) * (.3 + .7 * Math.Clamp(Level, 0, 1)), top = bottom - height;
        double pulse = .6 + .4 * Math.Sin(Phase * (1 + Activity));
        c.DrawEllipse(Iso3D.Glow(Color, .45 * pulse), null, new Point(cx, bottom - height / 2), cw * 1.6, height * .6);
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(90, 0, 0, 0)), null, new Point(cx, bottom), cw * 1.2, 4);
        c.DrawGeometry(BlackDraw.V(Iso3D.Lighter(Color, .6), Color), null, BlackDraw.Poly(new Point(cx - cw, bottom - 10), new Point(cx - cw, top + cw * .8), new Point(cx, top), new Point(cx, bottom)));
        c.DrawGeometry(BlackDraw.V(Iso3D.Lighter(Color, .2), Iso3D.Darker(Color, .45)), null, BlackDraw.Poly(new Point(cx, bottom), new Point(cx, top), new Point(cx + cw, top + cw * .8), new Point(cx + cw, bottom - 10)));
        c.DrawGeometry(TubeKit.W(90), null, BlackDraw.Poly(new Point(cx - cw * .55, top + height * .3), new Point(cx - cw * .25, top + height * .12), new Point(cx - cw * .1, top + height * .3), new Point(cx - cw * .4, bottom - 14)));
        double t = (Phase * .2) % 1; var at = new Point(cx - cw * .5, bottom - 10 - t * (height - 10));
        c.DrawEllipse(Iso3D.Glow(Colors.White, .9 * (1 - t)), null, at, 4, 4);
    }
}

/// <summary>Infinity Pools: an isometric pool fills to the reading; rings ripple across the water (more with the load).</summary>
public sealed class ArtInfinityPool : ArtGlassBase
{
    public ArtInfinityPool(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 30) return;
        double L = Math.Min(w / 1.8, h / 1.6), D = L * .55, ox = w / 2, oy = h - L - 2 + D * .2;
        Point P(double x, double y, double z) => Iso3D.Iso(ox, oy - L * .1, x - L / 2, y - L / 2, z);
        c.DrawGeometry(BlackDraw.B(Color.Parse("#1C2430")), null, BlackDraw.Poly(P(0, L, 0), P(L, L, 0), P(L, L, -D), P(0, L, -D)));
        c.DrawGeometry(BlackDraw.B(Color.Parse("#141A22")), null, BlackDraw.Poly(P(L, 0, 0), P(L, L, 0), P(L, L, -D), P(L, 0, -D)));
        c.DrawGeometry(BlackDraw.B(Color.Parse("#2A3442")), null, BlackDraw.Poly(P(0, 0, 0), P(L, 0, 0), P(L, L, 0), P(0, L, 0)));
        double z = -D + D * Math.Clamp(Level, .05, 1) - 1.5;
        var water = BlackDraw.Poly(P(4, 4, z), P(L - 4, 4, z), P(L - 4, L - 4, z), P(4, L - 4, z));
        c.DrawGeometry(BlackDraw.V(Iso3D.Lighter(Color, .3), Iso3D.Darker(Color, .3)), null, water);
        using (c.PushGeometryClip(water))
            for (int k = 0; k < 3; k++)
            {
                double t = (Phase * (.1 + .25 * Activity) + k / 3.0) % 1; var centre = P(L * (.3 + .4 * Spread(k)), L * (.3 + .4 * Spread(k, .3)), z);
                c.DrawEllipse(null, new Pen(BlackDraw.B(Color.FromArgb((byte)(160 * (1 - t)), 255, 255, 255)), 1.2), centre, L * .45 * t, L * .26 * t);
            }
    }
}

/// <summary>Glass Spiral: the liquid climbs a glass coil to the reading; light runs up it.</summary>
public sealed class ArtGlassSpiral : ArtGlassBase
{
    public ArtGlassSpiral(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 30) return;
        double rx = w / 2 - 6, ry = Math.Min(rx * .22, h * .07), tw = Math.Max(4, Math.Min(w * .1, 10));
        var p = new List<Point>();
        for (int i = 0; i <= 240; i++) { double t = i / 240.0, a = t * Math.PI * 2 * 3.2; p.Add(new Point(w / 2 + Math.Cos(a) * rx, h - ry - 4 - t * (h - 2 * ry - 8) + Math.Sin(a) * ry)); }
        TubeKit.PathTube(c, p, tw, Color, Level, Phase * (1 + 2 * Activity), lights: 4);
    }
}

/// <summary>Plasma Globe: lightning arcs from the core to the glass; more and brighter arcs with the load.</summary>
public sealed class ArtPlasmaGlobe : ArtGlassBase
{
    public ArtPlasmaGlobe(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 30) return;
        double r = Math.Min(w / 2 - 2, h * .4), cx = w / 2, cy = r + 2;
        c.DrawGeometry(BlackDraw.V(Color.Parse("#2A2438"), Color.Parse("#121018")), null, BlackDraw.Poly(new Point(cx - r * .5, cy + r * .85), new Point(cx + r * .5, cy + r * .85), new Point(cx + r * .7, h - 1), new Point(cx - r * .7, h - 1)));
        c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(Iso3D.Lighter(Color, .3), .9), 0), new(BlackDraw.A(Color, .45), .25), new(Color.FromArgb(230, 18, 8, 30), 1) } }, null, new Point(cx, cy), r, r);
        int arcs = 3 + (int)Math.Round((Activity * .6 + Level * .4) * 9), step = (int)(Phase * 6);
        var rnd = new Random(step * 17 + 3);
        for (int k = 0; k < arcs; k++)
        {
            double a = rnd.NextDouble() * Math.PI * 2; var pts = new List<Point> { new(cx, cy) };
            for (int s = 1; s <= 6; s++) pts.Add(new Point(cx + Math.Cos(a) * r * s / 6.3 + (rnd.NextDouble() - .5) * r * .18, cy + Math.Sin(a) * r * s / 6.3 + (rnd.NextDouble() - .5) * r * .18));
            var g = TubeKit.Line(pts);
            c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .3), .35)), 3.5), g);
            c.DrawGeometry(null, new Pen(BlackDraw.B(Iso3D.Lighter(Color, .7)), 1.1), g);
        }
        c.DrawEllipse(BlackDraw.B(Colors.White), null, new Point(cx, cy), r * .12, r * .12);
        c.DrawEllipse(Iso3D.Shine, new Pen(TubeKit.W(100), 1.2), new Point(cx, cy), r, r);
    }
}

/// <summary>Floating Islands: an island rises with the reading and bobs; a small waterfall runs off its edge.</summary>
public sealed class ArtFloatingIsland : ArtGlassBase
{
    public ArtFloatingIsland(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 40) return;
        double L = Math.Min(w / 1.8, h * .35), ox = w / 2, bob = Math.Sin(Phase * .9) * 2;
        double oy = h - L * 1.3 - (h - L * 2) * Math.Clamp(Level, 0, 1) + L * .5 + bob;
        Point P(double x, double y, double z) => Iso3D.Iso(ox, oy, x - L / 2, y - L / 2, z);
        c.DrawGeometry(BlackDraw.B(Color.Parse("#4A3A2A")), null, BlackDraw.Poly(P(0, L, 0), P(L, L, 0), P(L / 2, L / 2, -L * .9)));
        c.DrawGeometry(BlackDraw.B(Color.Parse("#33281D")), null, BlackDraw.Poly(P(L, 0, 0), P(L, L, 0), P(L / 2, L / 2, -L * .9)));
        c.DrawGeometry(BlackDraw.V(Color.Parse("#5AD07A"), Color.Parse("#2F9A50")), null, BlackDraw.Poly(P(0, 0, 0), P(L, 0, 0), P(L, L, 0), P(0, L, 0)));
        var edge = P(L, L * .6, 0); double fall = h - edge.Y;
        c.DrawRectangle(BlackDraw.V(BlackDraw.A(Iso3D.Lighter(Color, .5), .9), BlackDraw.A(Color, 0)), null, new Rect(edge.X - 2.5, edge.Y, 5, fall));
        double t = (Phase * (.3 + .5 * Activity)) % 1;
        c.DrawRectangle(TubeKit.W(170), null, new Rect(edge.X - 1.2, edge.Y + fall * t, 2.4, fall * .12));
        var tree = P(L * .35, L * .35, 0);
        c.DrawRectangle(BlackDraw.B(Color.Parse("#5A3A1A")), null, new Rect(tree.X - 1, tree.Y - L * .2, 2, L * .2));
        c.DrawEllipse(BlackDraw.B(Color.Parse("#2A9A50")), null, new Point(tree.X, tree.Y - L * .25), L * .16, L * .16);
    }
}

/// <summary>Glass Skyline: a glass tower grows with the reading; its windows light up and twinkle with the load.</summary>
public sealed class ArtGlassTower : ArtGlassBase
{
    public ArtGlassTower(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 12 || h < 40) return;
        double L = Math.Min(w / 1.8, 30), ox = w / 2, oy = h - L * .5 - 2, H = (oy - L * .5 - 4) * (.25 + .75 * Math.Clamp(Level, 0, 1));
        Point P(double x, double y, double z) => Iso3D.Iso(ox, oy, x - L / 2, y - L / 2, z);
        c.DrawGeometry(BlackDraw.V(BlackDraw.A(Iso3D.Lighter(Color, .3), .55), BlackDraw.A(Color, .3)), new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .5), .5)), 1), BlackDraw.Poly(P(0, L, 0), P(L, L, 0), P(L, L, H), P(0, L, H)));
        c.DrawGeometry(BlackDraw.V(BlackDraw.A(Color, .4), BlackDraw.A(Iso3D.Darker(Color, .4), .3)), new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .5), .4)), 1), BlackDraw.Poly(P(L, 0, 0), P(L, L, 0), P(L, L, H), P(L, 0, H)));
        c.DrawGeometry(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .7), .6)), null, BlackDraw.Poly(P(0, 0, H), P(L, 0, H), P(L, L, H), P(0, L, H)));
        int k = 0; var lit = BlackDraw.B(Color.Parse("#FFE9A0"));
        for (double z = 6; z < H - 4; z += 8)
            for (double x = L * .2; x < L * .9; x += L * .3, k++)
                if (Spread(k, Math.Floor(Phase * (.3 + Activity)) * .13) < .35 + .6 * Activity) { var p = P(x, L, z); c.DrawRectangle(lit, null, new Rect(p.X - 2, p.Y - 3, 4, 3)); }
    }
}

/// <summary>Gyroscope: rings of metal spin round a ball (faster with the load); the outer ring lights up to the reading.</summary>
public sealed class ArtGyroscope : ArtGlassBase
{
    public ArtGyroscope(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 30) return;
        double r = Math.Min(w / 2 - 3, h * .4), cx = w / 2, cy = r + 3, spin = Phase * (.6 + 2.4 * Activity);
        var metal = BlackDraw.H(Iso3D.Darker(Color, .3), Iso3D.Lighter(Color, .4));
        c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#555B66")), 3), new Point(cx, cy + r), new Point(cx, h - 5));
        c.DrawEllipse(BlackDraw.B(Color.Parse("#22262E")), null, new Point(cx, h - 4), r * .45, 3.5);
        c.DrawEllipse(null, new Pen(TubeKit.W(40), 5), new Point(cx, cy), r, r);
        c.DrawGeometry(null, new Pen(metal, 4.5, lineCap: PenLineCap.Round), BlackDraw.Arc(new Point(cx, cy), r, -Math.PI / 2, Math.PI * 2 * Math.Clamp(Level, .01, .999)));
        c.DrawEllipse(null, new Pen(metal, 2.5), new Point(cx, cy), r * .86 * Math.Abs(Math.Cos(spin)), r * .86);
        c.DrawEllipse(null, new Pen(metal, 2.5), new Point(cx, cy), r * .72, r * .72 * Math.Abs(Math.Cos(spin * 1.3 + 1)));
        using (c.PushTransform(Matrix.CreateTranslation(-cx, -cy) * Matrix.CreateRotation(.6) * Matrix.CreateTranslation(cx, cy)))
            c.DrawEllipse(null, new Pen(metal, 2), new Point(cx, cy), r * .6 * Math.Abs(Math.Sin(spin * .8)), r * .6);
        c.DrawEllipse(new RadialGradientBrush { GradientOrigin = new RelativePoint(.3, .3, RelativeUnit.Relative), GradientStops = { new(Colors.White, 0), new(Color, .6), new(Iso3D.Darker(Color, .4), 1) } }, null, new Point(cx, cy), r * .18, r * .18);
    }
}

/// <summary>Marble Run (lying): glass marbles roll along a rail; more marbles with the reading, faster with the load.</summary>
public sealed class ArtMarbleRun : ArtGlassBase
{
    public ArtMarbleRun(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 10) return;
        double r = Math.Min(h * .32, 7), y0 = r + 1, y1 = h - 3;
        c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#3A4250")), 3.5, lineCap: PenLineCap.Round), new Point(2, y0 + r), new Point(w - 2, y1));
        c.DrawLine(new Pen(TubeKit.W(30), 1), new Point(2, y0 + r - 2), new Point(w - 2, y1 - 2));
        int n = 1 + (int)Math.Round(Math.Clamp(Level, 0, 1) * 5);
        for (int k = 0; k < n; k++)
        {
            double t = (Phase * (.04 + .14 * Activity) + k / (double)n) % 1, x = 2 + r + (w - 4 - 2 * r) * t, y = y0 + (y1 - y0 - r) * t;
            var col = k % 2 == 0 ? Color : Iso3D.Lighter(Color, .45);
            c.DrawEllipse(new RadialGradientBrush { GradientOrigin = new RelativePoint(.35, .3, RelativeUnit.Relative), GradientStops = { new(Colors.White, 0), new(col, .45), new(Iso3D.Darker(col, .5), 1) } }, null, new Point(x, y), r, r);
        }
    }
}

/// <summary>Glass Turbine: a turbine behind glass spins with the load; the rim lights up to the reading.</summary>
public sealed class ArtGlassTurbine : ArtGlassBase
{
    private double turn;
    public ArtGlassTurbine(Color colour, int seed) : base(colour, seed, 0) { }
    protected override void Move(double dt) => turn += dt * (1 + 12 * Activity);
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 24) return;
        double r = Math.Min(w, h) / 2 - 4, cx = w / 2, cy = h / 2;
        c.DrawEllipse(BlackDraw.V(Color.Parse("#2A303A"), Color.Parse("#12161C")), new Pen(BlackDraw.B(Color.Parse("#3A4454")), 3), new Point(cx, cy), r + 3, r + 3);
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color), 3, lineCap: PenLineCap.Round), BlackDraw.Arc(new Point(cx, cy), r + 3, -Math.PI / 2, Math.PI * 2 * Math.Clamp(Level, .01, .999)));
        var blade = BlackDraw.V(Iso3D.Lighter(Color, .3), Iso3D.Darker(Color, .3));
        for (int k = 0; k < 9; k++)
        {
            double a = turn + k * Math.PI * 2 / 9;
            var tip = BlackDraw.Polar(new Point(cx, cy), r * .92, a); var side = BlackDraw.Polar(new Point(cx, cy), r * .55, a + .5);
            c.DrawGeometry(blade, null, BlackDraw.Poly(new Point(cx, cy), side, tip, BlackDraw.Polar(new Point(cx, cy), r * .3, a - .2)));
        }
        c.DrawEllipse(BlackDraw.B(Color.Parse("#2A313C")), new Pen(BlackDraw.B(Color.Parse("#8FA3B8")), 1), new Point(cx, cy), r * .2, r * .2);
        c.DrawEllipse(Iso3D.Shine, new Pen(TubeKit.W(70), 1.2), new Point(cx, cy), r, r);
    }
}

/// <summary>Neon Tesseract: two neon cubes turn inside each other (faster with the load); they glow brighter with the reading.</summary>
public sealed class ArtTesseract : ArtGlassBase
{
    public ArtTesseract(Color colour, int seed) : base(colour, seed, 0) { }
    private static IEnumerable<(Point A, Point B)> Cube(Point centre, double size, double a)
    {
        var pts = new List<Point>();
        foreach (int x in new[] { -1, 1 }) foreach (int y in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 })
        {
            double X = x * Math.Cos(a) - z * Math.Sin(a), Z = x * Math.Sin(a) + z * Math.Cos(a), Y = y * Math.Cos(.5) - Z * Math.Sin(.5);
            pts.Add(new Point(centre.X + X * size, centre.Y + Y * size));
        }
        for (int p = 0; p < 8; p++) for (int q = p + 1; q < 8; q++) if (int.PopCount(p ^ q) == 1) yield return (pts[p], pts[q]);
    }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 24) return;
        double s = Math.Min(w, h) * .3, a = Phase * (.15 + .5 * Activity); var centre = new Point(w / 2, h / 2);
        double glow = .35 + .65 * Math.Clamp(Level, 0, 1);
        foreach (var (size, turn) in new[] { (s, a), (s * .52, a + .9) })
            foreach (var (p, q) in Cube(centre, size, turn))
            {
                c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(Color, .25 * glow)), 6, lineCap: PenLineCap.Round), p, q);
                c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .4), glow)), 1.8, lineCap: PenLineCap.Round), p, q);
            }
    }
}

/// <summary>Honeycomb: a hexagonal cell fills with honey to the reading; the honey sways slowly and a drop forms.</summary>
public sealed class ArtHoneyCell : ArtGlassBase
{
    public ArtHoneyCell(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 16) return;
        double r = Math.Min(w / 2, h / 2.2) - 2, cx = w / 2, cy = r + 2;
        var hex = BlackDraw.Poly(Enumerable.Range(0, 6).Select(k => BlackDraw.Polar(new Point(cx, cy), r, Math.PI / 6 + k * Math.PI / 3)).ToArray());
        c.DrawGeometry(BlackDraw.B(Color.Parse("#2A1D0C")), new Pen(BlackDraw.B(Color.Parse("#5A3F14")), 3), hex);
        Liquid(c, hex, new Rect(cx - r, cy - r, 2 * r, 2 * r), cy + r - 2 * r * Math.Clamp(Level, .03, .97), cy + r, Color, Math.Min(2, r * .06));
        double t = (Phase * (.05 + .1 * Activity)) % 1;
        c.DrawEllipse(BlackDraw.B(Iso3D.Lighter(Color, .2)), null, new Point(cx, cy + r * .9 + t * (h - cy - r)), 2 + 2 * t, 2.5 + 3 * t);
    }
}

/// <summary>Wave Terrain (lying): wire lines of a landscape; the hills grow with the reading and roll with the load.</summary>
public sealed class ArtWaveTerrain : ArtGlassBase
{
    public ArtWaveTerrain(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 10) return;
        double amp = h * (.15 + .7 * Math.Clamp(Level, 0, 1));
        for (int k = 0; k < 4; k++)
        {
            double z = k / 3.0, y = h * .35 + h * .6 * z, a = amp * (.4 + .6 * z);
            var pts = new List<Point>();
            for (double x = 0; x <= w; x += 4) pts.Add(new Point(x, y - a * Math.Abs(Math.Sin(x / (w * .12) + Phase * (.6 + 1.6 * Activity) + k * .6)) * (.4 + .6 * Math.Exp(-Math.Pow((x - w / 2) / (w * .4), 2)))));
            c.DrawGeometry(null, new Pen(BlackDraw.H(Color, Iso3D.Lighter(Color, .5)), 1 + z), TubeKit.Line(pts));
        }
    }
}

// ---------------------------------------------------------------- drafts 85–114

/// <summary>Flask Chain: three glass balls in a chain; drops run from one to the next (faster with the load).</summary>
public sealed class ArtFlaskChain : ArtGlassBase
{
    public ArtFlaskChain(Color colour, int seed) : base(colour, seed, 3) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 30) return;
        double r = Math.Min(w / 6.2, h / 5);
        var at = new[] { new Point(r + 2, r + 2), new Point(w / 2, h / 2), new Point(w - r - 2, h - r - 2) };
        for (int k = 0; k < 2; k++)
        {
            var a = at[k]; var b = at[k + 1];
            var pipe = new List<Point> { new(a.X + r * .7, a.Y + r * .5), new((a.X + b.X) / 2 + r * .3, a.Y + r * .6), new(b.X - r * .7, b.Y - r * .5) };
            TubeKit.PathTube(c, pipe, 5, Color, 0, 0, lights: 0);
            double t = (Phase * (.15 + .4 * Activity) + k * .5) % 1;
            c.DrawEllipse(BlackDraw.B(Iso3D.Lighter(Color, .3)), null, TubeKit.At(pipe, t), 2.2, 2.2);
        }
        double l = Math.Clamp(Level, 0, 1);
        Ball(c, at[0], r, .3 + .6 * l, Color); Ball(c, at[1], r, .2 + .6 * l, Color); Ball(c, at[2], r, .1 + .7 * l, Color);
    }
}

/// <summary>Oil &amp; Water: water fills the tube to the reading; a layer of oil floats on it and oil drops rise through.</summary>
public sealed class ArtOilWater : ArtGlassBase
{
    public ArtOilWater(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        var r = new Rect(3, 3, w - 6, h - 6);
        Capsule(c, r, Level, r.Width / 2, 2);
        double top = r.Bottom - 2.5 - (r.Height - 5) * Math.Clamp(Level, .02, .98), layer = r.Height * .14, depth = r.Bottom - 6 - top;
        var oil = Color.Parse("#FFE27A");
        using (c.PushGeometryClip(new RectangleGeometry(r.Deflate(2.5), r.Width / 2 - 2.5, r.Width / 2 - 2.5)))
        {
            c.DrawRectangle(BlackDraw.B(BlackDraw.A(oil, .5)), null, new Rect(r.X, top - layer, r.Width, layer));
            for (int k = 0; k < 3 && depth > 8; k++)
            {
                double t = (Phase * (.08 + .15 * Activity) + k / 3.0) % 1;
                c.DrawEllipse(BlackDraw.B(BlackDraw.A(oil, .85)), null, new Point(r.X + r.Width * (.3 + .4 * Spread(k)), r.Bottom - 6 - t * depth), r.Width * .12, r.Width * .14);
            }
        }
    }
}

/// <summary>Vortex Tube: a whirl turns in the liquid (faster with the load); the liquid stands at the reading.</summary>
public sealed class ArtVortex : ArtGlassBase
{
    public ArtVortex(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 30) return;
        var r = new Rect(3, 3, w - 6, h - 6);
        Capsule(c, r, Level, r.Width / 2, 0);
        double top = r.Bottom - 2.5 - (r.Height - 5) * Math.Clamp(Level, .02, .98), depth = r.Bottom - 8 - top, cx = w / 2;
        for (int k = 0; k < 9 && depth > 10; k++)
        {
            double f = k / 9.0, y = top + 4 + f * depth, rx = r.Width * .42 * (1 - f * .85), shift = Math.Sin(Phase * (1 + 3 * Activity) + k * .8) * r.Width * .06;
            c.DrawEllipse(null, new Pen(TubeKit.W((byte)(60 + 100 * f)), 1.3), new Point(cx + shift, y), rx, Math.Max(1.5, rx * .16));
        }
    }
}

/// <summary>Galileo Thermometer: coloured glass balls float in a tube; the warmer the reading, the more of them sink.</summary>
public sealed class ArtGalileo : ArtGlassBase
{
    private readonly double[] at = new double[6];
    public ArtGalileo(Color colour, int seed) : base(colour, seed, 0) { }
    protected override void Glide(double dt)
    {
        for (int k = 0; k < at.Length; k++) at[k] = Toward(at[k], (k + .5) / 6 < Target ? 0 : 1, dt * .6);
    }
    private static readonly Color[] tags = { Color.Parse("#FF4A4A"), Color.Parse("#FF9A2A"), Color.Parse("#FFD23A"), Color.Parse("#5AE07A"), Color.Parse("#3AB0FF"), Color.Parse("#B04AFF") };
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 50) return;
        var r = new Rect(3, 3, w - 6, h - 6);
        Capsule(c, r, .95, r.Width / 2, 0, Palette.Mix(Color, Colors.White, .55));
        double br = Math.Min(r.Width * .2, 9), slot = (r.Height - r.Width) / 6;
        for (int k = 0; k < 6; k++)
        {
            double up = at[k], x = w / 2 + (k % 2 == 0 ? -1 : 1) * r.Width * .2, bob = Math.Sin(Phase + k) * 1.2;
            double y = r.Bottom - r.Width * .5 - slot * (5 - k) * .45 - br - (r.Height - r.Width - slot * 3.2) * up * (1 - (5 - k) * .05) + bob;
            c.DrawEllipse(new RadialGradientBrush { GradientOrigin = new RelativePoint(.3, .3, RelativeUnit.Relative), GradientStops = { new(Colors.White, 0), new(tags[k], .5), new(Iso3D.Darker(tags[k], .4), 1) } }, null, new Point(x, y), br, br);
            c.DrawRectangle(BlackDraw.B(Color.Parse("#D9B24A")), null, new Rect(x - br * .5, y + br + 2, br, br * .5));
        }
    }
}

/// <summary>Glass Cradle: glass balls on strings; the outer ones swing (wider with the load) and every ball is filled to the reading.</summary>
public sealed class ArtGlassCradle : ArtGlassBase
{
    public ArtGlassCradle(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 40) return;
        double r = Math.Min(w / 12, h * .14), len = h - r - 6, x0 = w / 2 - 4 * r;
        c.DrawRectangle(BlackDraw.B(Color.Parse("#8B97A8")), null, new Rect(x0 - r * 2, 1, 12 * r, 4), 2, 2);
        double s = Math.Sin(Phase * 2), amp = .25 + .35 * Activity;
        for (int k = 0; k < 5; k++)
        {
            double a = k == 0 && s < 0 ? s * amp : k == 4 && s > 0 ? s * amp : 0, top = x0 + k * 2 * r;
            var ball = new Point(top + Math.Sin(a) * len, 3 + Math.Cos(a) * len);
            c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(140, 201, 211, 223)), 1), new Point(top, 3), ball);
            Ball(c, ball, r, Level, Color);
        }
    }
}

/// <summary>Glass Water Wheel: a wheel with glass cups turns in a stream (faster with the load); the cups hold the reading.</summary>
public sealed class ArtWaterWheel : ArtGlassBase
{
    private double turn;
    public ArtWaterWheel(Color colour, int seed) : base(colour, seed, 0) { }
    protected override void Move(double dt) => turn += dt * (.3 + 1.6 * Activity);
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 30) return;
        double R = Math.Min(w, h) / 2 - 10, cx = w / 2, cy = h / 2 + 4;
        var stream = new List<Point> { new(2, 2), new(cx * .7, 4), new(cx - R * .3, cy - R - 4) };
        TubeKit.Flow(c, stream, 6, Iso3D.Lighter(Color, .3), Phase * (2 + 4 * Activity), 5, .1);
        c.DrawEllipse(null, new Pen(BlackDraw.B(Color.Parse("#5A6474")), 3), new Point(cx, cy), R, R);
        for (int k = 0; k < 8; k++)
        {
            double a = turn + k * Math.PI / 4; var p = BlackDraw.Polar(new Point(cx, cy), R, a);
            c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#5A6474")), 1.6), new Point(cx, cy), p);
            Capsule(c, new Rect(p.X - 6, p.Y - 8, 12, 16), Level * (.5 + .5 * Math.Sin(a)), 4, 0);
        }
        c.DrawEllipse(BlackDraw.B(Color.Parse("#8B97A8")), null, new Point(cx, cy), 5, 5);
    }
}

/// <summary>Champagne Tower: a pyramid of glasses fills from the top glass by glass to the reading; a stream pours in.</summary>
public sealed class ArtChampagne : ArtGlassBase
{
    public ArtChampagne(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 40) return;
        double gw = Math.Min(w / 4.4, h / 3.2), row = (h - 8) / 4.2, fill = Math.Clamp(Level, 0, 1) * 10; int n = 0;
        for (int r = 0; r < 4; r++)
            for (int k = 0; k <= r; k++, n++)
            {
                double x = w / 2 + (k - r / 2.0) * gw * 1.1, y = 8 + r * row, f = Math.Clamp(fill - n, 0, 1);
                var bowl = new StreamGeometry();
                using (var s = bowl.Open()) { s.BeginFigure(new Point(x - gw / 2, y), true); s.QuadraticBezierTo(new Point(x, y + row * .7), new Point(x + gw / 2, y)); s.EndFigure(true); }
                c.DrawGeometry(TubeKit.W(16), new Pen(TubeKit.W(110), 1), bowl);
                if (f > 0) using (c.PushGeometryClip(bowl)) c.DrawRectangle(BlackDraw.V(Iso3D.Lighter(Color, .3), Color), null, new Rect(x - gw / 2, y + row * .35 * (1 - f), gw, row));
                c.DrawLine(new Pen(TubeKit.W(90), 1.4), new Point(x, y + row * .35), new Point(x, y + row * .7));
            }
        for (int k = 0; k < 3; k++) { double t = (Phase * (.4 + Activity) + k / 3.0) % 1; c.DrawEllipse(BlackDraw.B(Iso3D.Lighter(Color, .3)), null, new Point(w / 2, t * 8), 1.4, 2); }
    }
}

/// <summary>Cocktail Glasses: a glass with ice cubes that bob, rising bubbles and a straw; the drink stands at the reading.</summary>
public sealed class ArtCocktail : ArtGlassBase
{
    public ArtCocktail(Color colour, int seed) : base(colour, seed, 8) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 30) return;
        double top = h * .18, bottom = h - 2, wt = w * .44, wb = w * .32, cx = w / 2;
        var glass = BlackDraw.Poly(new Point(cx - wt, top), new Point(cx - wb, bottom), new Point(cx + wb, bottom), new Point(cx + wt, top));
        var box = new Rect(cx - wt, top, 2 * wt, bottom - top);
        Vessel(c, glass, box, Level, Color, 1.2);
        double surface = box.Bottom - box.Height * Math.Clamp(Level, .02, .98);
        using (c.PushGeometryClip(glass))
            for (int k = 0; k < 2; k++)
            {
                double s = w * .14, bob = Math.Sin(Phase * 1.4 + k * 2) * 2;
                using (c.PushTransform(Matrix.CreateRotation(.25 * (k == 0 ? 1 : -1)) * Matrix.CreateTranslation(cx + (k == 0 ? -s * .8 : s * .5), surface + s * .2 + k * s * .6 + bob)))
                    c.DrawRectangle(BlackDraw.B(Color.FromArgb(150, 223, 246, 255)), null, new Rect(-s / 2, -s / 2, s, s), 3, 3);
            }
        c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#FF5A8A")), Math.Max(2, w * .05), lineCap: PenLineCap.Round), new Point(cx + w * .1, 2), new Point(cx - w * .04, bottom - 6));
        c.DrawEllipse(BlackDraw.B(Color.Parse("#FFD23A")), new Pen(BlackDraw.B(Color.Parse("#C49A1A")), 1), new Point(cx + wt - 3, top), w * .1, w * .1);
    }
}

/// <summary>Archimedes Screw: a screw turns in a tilted glass tube (faster with the load) and lifts the water; the water in
/// it stands at the reading.</summary>
public sealed class ArtArchimedes : ArtGlassBase
{
    public ArtArchimedes(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 30) return;
        double len = Math.Sqrt(w * w + h * h) * .82, tw = Math.Min(h * .28, 26), angle = -Math.Atan2(h * .7, w);
        c.DrawRectangle(BlackDraw.B(BlackDraw.A(Color, .35)), null, new Rect(0, h - tw * .6, w * .45, tw * .6), 4, 4);
        using (c.PushTransform(Matrix.CreateTranslation(-len / 2, -tw / 2) * Matrix.CreateRotation(angle) * Matrix.CreateTranslation(w / 2, h / 2)))
        {
            var tube = new RectangleGeometry(new Rect(0, 0, len, tw), tw / 2, tw / 2);
            c.DrawGeometry(TubeKit.W(14), null, tube);
            c.DrawRectangle(BlackDraw.B(BlackDraw.A(Color, .55)), null, new Rect(3, 3, (len - 6) * Math.Clamp(Level, .03, 1), tw - 6), tw / 2 - 3, tw / 2 - 3);
            double step = tw * .8, off = (Phase * tw * (.3 + 1.2 * Activity)) % step;
            for (double x = off; x < len - 4; x += step)
                c.DrawGeometry(null, new Pen(BlackDraw.B(Iso3D.Lighter(Color, .3)), 2.2, lineCap: PenLineCap.Round), TubeKit.Line(new[] { new Point(x, 2), new Point(x + step * .35, tw / 2), new Point(x, tw - 2) }));
            c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#8B97A8")), 2), new Point(-3, tw / 2), new Point(len + 3, tw / 2));
            c.DrawGeometry(null, new Pen(TubeKit.W(115), 1.2), tube);
        }
    }
}

/// <summary>Retro Thermometer: a red column climbs the glass to the reading above its bulb.</summary>
public sealed class ArtRetroThermo : ArtGlassBase
{
    public ArtRetroThermo(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 12 || h < 50) return;
        double bulb = Math.Min(w * .3, 12), cx = w / 2, tw = bulb * .8, top = 6, bottom = h - bulb * 2;
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(26, 232, 226, 212)), new Pen(TubeKit.W(40), 1), new Rect(cx - w * .4, 1, w * .8, h - 2), 8, 8);
        var red = Color.Parse("#E83A3A");
        c.DrawRectangle(TubeKit.W(20), new Pen(TubeKit.W(100), 1), new Rect(cx - tw / 2, top, tw, bottom - top + bulb), tw / 2, tw / 2);
        double y = bottom - (bottom - top - 4) * Math.Clamp(Level, 0, 1) + Math.Sin(Phase * 3) * .6 * Activity;
        c.DrawRectangle(BlackDraw.B(red), null, new Rect(cx - tw * .28, y, tw * .56, bottom - y + bulb));
        c.DrawEllipse(BlackDraw.B(red), new Pen(TubeKit.W(100), 1), new Point(cx, h - bulb - 2), bulb, bulb);
        c.DrawEllipse(TubeKit.W(120), null, new Point(cx - bulb * .35, h - bulb * 1.35), bulb * .25, bulb * .25);
        var tick = new Pen(BlackDraw.B(Color.FromArgb(150, 201, 211, 223)), 1);
        for (int k = 0; k <= 8; k++) { double ty = top + 6 + (bottom - top - 10) * k / 8; c.DrawLine(tick, new Point(cx + tw / 2 + 2, ty), new Point(cx + tw / 2 + (k % 2 == 0 ? 7 : 5), ty)); }
    }
}

/// <summary>Bell Jar: coloured fog drifts under a glass bell; it is denser with the reading and swirls faster with the load.</summary>
public sealed class ArtBellJar : ArtGlassBase
{
    public ArtBellJar(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 40) return;
        double r = w / 2 - 6, cx = w / 2, bottom = h - 8, top = bottom - (h - 14);
        var bell = new StreamGeometry();
        using (var s = bell.Open())
        {
            s.BeginFigure(new Point(cx - r, bottom), true); s.LineTo(new Point(cx - r, top + r));
            s.ArcTo(new Point(cx + r, top + r), new Size(r, r), 0, false, SweepDirection.Clockwise); s.LineTo(new Point(cx + r, bottom)); s.EndFigure(true);
        }
        c.DrawGeometry(TubeKit.W(12), null, bell);
        using (c.PushGeometryClip(bell))
            for (int k = 0; k < 7; k++)
            {
                double t = Phase * (.15 + .5 * Activity) + k * .9, y = bottom - (bottom - top) * Math.Clamp(Level, .15, 1) * Spread(k, .1);
                c.DrawEllipse(Iso3D.Glow(Color, .25 + .45 * Level), null, new Point(cx + Math.Sin(t) * r * .5, y), r * .55, r * .28);
            }
        c.DrawGeometry(null, new Pen(TubeKit.W(115), 1.2), bell);
        c.DrawRectangle(BlackDraw.B(Color.Parse("#3A3F4A")), null, new Rect(2, bottom, w - 4, h - bottom), 3, 3);
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(60, 255, 255, 255)), new Pen(TubeKit.W(100), 1), new Point(cx, top + 2), 4, 4);
    }
}

/// <summary>Soap Bubbles: shimmering bubbles rise out of the tube and burst; more of them with the load.</summary>
public sealed class ArtSoapBubbles : ArtGlassBase
{
    public ArtSoapBubbles(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 12 || h < 40) return;
        double tubeTop = h * .55;
        Capsule(c, new Rect(3, tubeTop, w - 6, h - tubeTop - 2), Level, (w - 6) / 2, 1.5);
        int n = 2 + (int)Math.Round(Activity * 6);
        for (int k = 0; k < n; k++)
        {
            double t = (Phase * (.06 + .05 * Spread(k)) + Spread(k, .4)) % 1, r = 3 + 5 * Spread(k, .2) * (1 - t * .3);
            var at = new Point(w / 2 + Math.Sin(t * 8 + k) * w * .22, tubeTop - 4 - t * (tubeTop - r - 4));
            if (t > .92) continue;
            c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(Color.FromArgb(0, 255, 255, 255), .6), new(BlackDraw.A(Iso3D.Lighter(Color, .4), .55), 1) } }, new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .5), .7)), .8), at, r, r);
            c.DrawEllipse(TubeKit.W(170), null, new Point(at.X - r * .35, at.Y - r * .4), r * .28, r * .15);
        }
    }
}

/// <summary>Glass Fountain: water falls from bowl to bowl (harder with the load); the pool fills to the reading.</summary>
public sealed class ArtFountain : ArtGlassBase
{
    public ArtFountain(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 40) return;
        double cx = w / 2; var water = Iso3D.Lighter(Color, .3);
        c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#8B97A8")), 3), new Point(cx, h * .2), new Point(cx, h - 2));
        double jet = h * (.08 + .12 * Activity);
        c.DrawLine(new Pen(BlackDraw.V(BlackDraw.A(water, .2), water), 2.5, lineCap: PenLineCap.Round), new Point(cx, h * .2 - jet), new Point(cx, h * .2));
        for (int k = 0; k < 3; k++)
        {
            double y = h * (.2 + k * .28), rx = w * (.16 + k * .14), f = k == 2 ? Math.Clamp(Level, .1, 1) : .8;
            var bowl = new StreamGeometry();
            using (var s = bowl.Open()) { s.BeginFigure(new Point(cx - rx, y), true); s.QuadraticBezierTo(new Point(cx, y + h * .15), new Point(cx + rx, y)); s.EndFigure(true); }
            c.DrawGeometry(BlackDraw.B(BlackDraw.A(Color, .35 + .3 * f)), new Pen(TubeKit.W(120), 1), bowl);
            foreach (int side in new[] { -1, 1 })
            {
                double x = cx + side * rx, len = h * .22;
                for (int d = 0; d < 3; d++) { double t = (Phase * (.4 + 1.2 * Activity) + d / 3.0) % 1; c.DrawEllipse(BlackDraw.B(water), null, new Point(x + side * t * 6, y + t * len), 1.4, 2.2); }
            }
        }
    }
}

/// <summary>Glowing Ampoules: an ampoule with a glowing serum at the reading; the glow pulses with the load.</summary>
public sealed class ArtAmpoule : ArtGlassBase
{
    public ArtAmpoule(Color colour, int seed) : base(colour, seed, 3) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 40) return;
        double r = Math.Min(w * .32, 11), cx = w / 2, top = 2, neck = h * .2, body = h * .28;
        var shape = new StreamGeometry();
        using (var s = shape.Open())
        {
            s.BeginFigure(new Point(cx, top), true); s.LineTo(new Point(cx - r * .35, neck)); s.QuadraticBezierTo(new Point(cx - r * .3, body - r * .3), new Point(cx - r, body));
            s.LineTo(new Point(cx - r, h - r)); s.QuadraticBezierTo(new Point(cx - r, h - 1), new Point(cx, h - 1)); s.QuadraticBezierTo(new Point(cx + r, h - 1), new Point(cx + r, h - r));
            s.LineTo(new Point(cx + r, body)); s.QuadraticBezierTo(new Point(cx + r * .3, body - r * .3), new Point(cx + r * .35, neck)); s.EndFigure(true);
        }
        double pulse = .6 + .4 * Math.Sin(Phase * (1 + 2 * Activity)), y = h - 1 - (h - body) * Math.Clamp(Level, .04, 1);
        c.DrawEllipse(Iso3D.Glow(Color, .5 * pulse), null, new Point(cx, (y + h) / 2), r * 2, (h - y) * .7 + r);
        Vessel(c, shape, new Rect(cx - r, body, 2 * r, h - body), Level, Iso3D.Lighter(Color, .25 * pulse), .8);
        c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#FFD23A")), 1.5), new Point(cx - r * .6, neck + 3), new Point(cx + r * .6, neck + 3));
    }
}

/// <summary>Tube Equalizer: a tube jumps like an equalizer bar around the reading (wilder with the load); its peak mark falls back slowly.</summary>
public sealed class ArtEqTube : ArtGlassBase
{
    private double peak;
    public ArtEqTube(Color colour, int seed) : base(colour, seed, 0) { }
    private double Shown => Math.Clamp(Level * (.8 + .2 * Math.Sin(Phase * 4 + Speed * 3)) + .08 * Activity * Math.Sin(Phase * 7.3), .03, 1);
    protected override void Move(double dt) => peak = Math.Max(Shown, peak - dt * .25);
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 8 || h < 30) return;
        var r = new Rect(3, 3, w - 6, h - 6);
        Capsule(c, r, Shown, r.Width / 2, 0);
        double py = r.Bottom - 2.5 - (r.Height - 5) * Math.Clamp(peak, Shown, 1);
        c.DrawRectangle(BlackDraw.B(Iso3D.Lighter(Color, .5)), null, new Rect(r.X + 2, py - 2, r.Width - 4, 2.5), 1, 1);
    }
}

/// <summary>Rain Cloud: a cloud rains into a tube (harder with the load); the tube fills to the reading.</summary>
public sealed class ArtRainCloud : ArtGlassBase
{
    public ArtRainCloud(Color colour, int seed) : base(colour, seed, 4) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 40) return;
        double cloud = h * .28, cx = w / 2, cw = w * .4;
        var grey = BlackDraw.V(Color.Parse("#B8C2CE"), Color.Parse("#7A8696"));
        c.DrawEllipse(grey, null, new Point(cx - cw * .45, cloud * .62), cw * .38, cloud * .32);
        c.DrawEllipse(grey, null, new Point(cx + cw * .1, cloud * .45), cw * .5, cloud * .42);
        c.DrawEllipse(grey, null, new Point(cx + cw * .6, cloud * .65), cw * .32, cloud * .28);
        c.DrawRectangle(grey, null, new Rect(cx - cw * .8, cloud * .55, cw * 1.7, cloud * .38), cloud * .18, cloud * .18);
        double tw = Math.Min(w * .42, 34), tubeTop = h * .5;
        int drops = 4 + (int)Math.Round(Activity * 8);
        for (int k = 0; k < drops; k++)
        {
            double t = (Phase * (.3 + .4 * Spread(k)) + Spread(k, .5)) % 1, x = cx - cw * .6 + cw * 1.2 * Spread(k, .2), y = cloud + t * (tubeTop - cloud);
            c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .4), .9)), 1.6, lineCap: PenLineCap.Round), new Point(x, y), new Point(x - 1.5, y + 5));
        }
        Capsule(c, new Rect(cx - tw / 2, tubeTop, tw, h - tubeTop - 2), Level, tw / 2, 1.5 + Activity);
    }
}

/// <summary>Galaxy Bottle: a spiral galaxy turns inside a corked bottle (faster with the load); it shines brighter with the reading.</summary>
public sealed class ArtGalaxyBottle : ArtGlassBase
{
    public ArtGalaxyBottle(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 40) return;
        double cx = w / 2, r = w / 2 - 2, neck = w * .12, shoulder = h * .3, top = h * .1;
        var bottle = new StreamGeometry();
        using (var s = bottle.Open())
        {
            s.BeginFigure(new Point(cx - neck, top), true); s.LineTo(new Point(cx - neck, shoulder - r * .3));
            s.QuadraticBezierTo(new Point(cx - r, shoulder), new Point(cx - r, shoulder + r * .6)); s.LineTo(new Point(cx - r, h - 8));
            s.QuadraticBezierTo(new Point(cx - r, h - 1), new Point(cx - r + 8, h - 1)); s.LineTo(new Point(cx + r - 8, h - 1));
            s.QuadraticBezierTo(new Point(cx + r, h - 1), new Point(cx + r, h - 8)); s.LineTo(new Point(cx + r, shoulder + r * .6));
            s.QuadraticBezierTo(new Point(cx + r, shoulder), new Point(cx + neck, shoulder - r * .3)); s.LineTo(new Point(cx + neck, top)); s.EndFigure(true);
        }
        c.DrawGeometry(BlackDraw.B(Color.Parse("#0A0620")), null, bottle);
        double gy = (shoulder + h) / 2, turn = Phase * (.08 + .3 * Activity), glow = .4 + .6 * Math.Clamp(Level, 0, 1);
        using (c.PushGeometryClip(bottle))
        {
            c.DrawEllipse(Iso3D.Glow(Color, .6 * glow), null, new Point(cx, gy), r * .9, r * .45);
            for (int arm = 0; arm < 2; arm++)
                for (int k = 0; k < 40; k++)
                {
                    double t = k / 40.0, a = turn + arm * Math.PI + t * 4.5, d = r * .08 + t * r * .78;
                    c.DrawEllipse(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .5 - t * .3), glow * (1 - t * .6))), null, new Point(cx + Math.Cos(a) * d, gy + Math.Sin(a) * d * .42), 1.3 - t * .5, 1.3 - t * .5);
                }
            for (int k = 0; k < 24; k++)
                c.DrawEllipse(BlackDraw.B(Color.FromArgb((byte)(120 + 135 * Math.Abs(Math.Sin(Phase * 1.3 + k))), 255, 255, 255)), null, new Point(cx - r + 2 * r * Spread(k), shoulder + (h - shoulder) * Spread(k, .37)), .7, .7);
        }
        c.DrawEllipse(BlackDraw.B(Colors.White), null, new Point(cx, gy), r * .06, r * .04);
        c.DrawGeometry(null, new Pen(TubeKit.W(120), 1.2), bottle);
        c.DrawRectangle(BlackDraw.V(Color.Parse("#C08A4A"), Color.Parse("#7A522A")), null, new Rect(cx - neck - 2, 0, neck * 2 + 4, top + 4), 3, 3);
    }
}

/// <summary>Glass Gears: two glass gears with oil in their hubs turn into each other (faster with the load); the oil stands at the reading.</summary>
public sealed class ArtGlassGears : ArtGlassBase
{
    private double turn;
    public ArtGlassGears(Color colour, int seed) : base(colour, seed, 0) { }
    protected override void Move(double dt) => turn += dt * (.2 + 2 * Activity);
    private void Gear(DrawingContext c, Point centre, double r, int teeth, double angle)
    {
        var pts = new Point[teeth * 4];
        for (int i = 0; i < teeth; i++)
        {
            double a = angle + i * Math.PI * 2 / teeth, s = Math.PI / teeth;
            pts[i * 4] = BlackDraw.Polar(centre, r * .82, a - s * .55); pts[i * 4 + 1] = BlackDraw.Polar(centre, r, a - s * .3);
            pts[i * 4 + 2] = BlackDraw.Polar(centre, r, a + s * .3); pts[i * 4 + 3] = BlackDraw.Polar(centre, r * .82, a + s * .55);
        }
        c.DrawGeometry(TubeKit.W(26), new Pen(TubeKit.W(130), 1), BlackDraw.Poly(pts));
        Ball(c, centre, r * .45, Level, Color);
        c.DrawEllipse(BlackDraw.B(TubeKit.Core), null, centre, r * .12, r * .12);
    }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 24) return;
        double r1 = Math.Min(w * .3, h * .45), r2 = r1 * .66;
        var a = new Point(r1 + 2, h / 2 - r1 * .15); var b = new Point(a.X + (r1 + r2) * .86, a.Y + (r1 + r2) * .45);
        if (b.Y + r2 > h) b = new Point(b.X, h - r2 - 1);
        Gear(c, a, r1, 12, turn); Gear(c, b, r2, 8, -turn * 12 / 8 + .2);
    }
}

/// <summary>Wave Tank (lying): waves roll through a glass box; the water stands at the reading and moves faster with the load.</summary>
public sealed class ArtWaveTank : ArtGlassBase
{
    public ArtWaveTank(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 10) return;
        var box = new RectangleGeometry(new Rect(1, 1, w - 2, h - 2), 5, 5);
        c.DrawGeometry(TubeKit.W(14), null, box);
        double level = h - 2 - (h - 4) * Math.Clamp(Level, .05, 1), amp = Math.Min(h * .18, 6) * (.4 + Activity);
        var pts = new List<Point> { new(0, h) };
        for (double x = 0; x <= w; x += 4) pts.Add(new Point(x, level + Math.Sin(x / (w * .1) - Phase * (1 + 2 * Activity)) * amp));
        pts.Add(new Point(w, h));
        using (c.PushGeometryClip(box))
        {
            c.DrawGeometry(BlackDraw.V(Iso3D.Lighter(Color, .2), Iso3D.Darker(Color, .35)), null, TubeKit.Line(pts, true));
            c.DrawGeometry(null, new Pen(TubeKit.W(170), 1.3), TubeKit.Line(pts.Skip(1).Take(pts.Count - 2).ToList()));
        }
        c.DrawGeometry(null, new Pen(TubeKit.W(110), 1.1), box);
    }
}

/// <summary>Prism Rainbow (lying): white light breaks in a glass prism; the rainbow reaches further with the reading and shimmers with the load.</summary>
public sealed class ArtPrismRainbow : ArtGlassBase
{
    public ArtPrismRainbow(Color colour, int seed) : base(colour, seed, 0) { }
    private static readonly Color[] bands = { Color.Parse("#FF3A3A"), Color.Parse("#FF9A2A"), Color.Parse("#FFE23A"), Color.Parse("#3AFF7A"), Color.Parse("#3AB0FF"), Color.Parse("#7A3AFF") };
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 50 || h < 14) return;
        double px = w * .22, cy = h / 2, ph = h - 2;
        c.DrawLine(new Pen(BlackDraw.B(Colors.White), 2), new Point(0, cy + ph * .15), new Point(px, cy));
        c.DrawGeometry(TubeKit.W(30), new Pen(TubeKit.W(150), 1), BlackDraw.Poly(new Point(px, 1), new Point(px + ph * .55, h - 1), new Point(px - ph * .55, h - 1)));
        double end = px + 6 + (w - px - 8) * Math.Clamp(Level, .05, 1);
        for (int k = 0; k < bands.Length; k++)
        {
            double y = cy - ph * .32 + ph * .64 * k / 5 + Math.Sin(Phase * (1 + 2 * Activity) + k) * Activity;
            c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(bands[k], .85)), Math.Max(1.5, h * .08)), new Point(px + 4, cy), new Point(end, y));
        }
    }
}

/// <summary>Water Clock: water drips from vessel to vessel (faster with the load); the top vessel holds the reading.</summary>
public sealed class ArtWaterClock : ArtGlassBase
{
    public ArtWaterClock(Color colour, int seed) : base(colour, seed, 2) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 40) return;
        double vw = w * .46, vh = h * .26; double l = Math.Clamp(Level, 0, 1);
        double[] fill = { l, .25 + .5 * (1 - l), .2 + .6 * l };
        for (int k = 0; k < 3; k++)
        {
            double x = (w - vw) * k / 2, y = (h - vh) * k / 2;
            Capsule(c, new Rect(x, y, vw, vh), fill[k], 6, 1);
            if (k < 2)
            {
                double t = (Phase * (.3 + .7 * Activity) + k * .5) % 1, sx = x + vw * .8, sy = y + vh, ty = y + (h - vh) / 2;
                c.DrawEllipse(BlackDraw.B(Iso3D.Lighter(Color, .3)), null, new Point(sx + (w - vw) / 2 * .15 * t, sy + t * (ty - sy)), 1.8, 2.4);
            }
        }
    }
}

/// <summary>Plasma Tubes: lightning flickers through a gas tube; more flashes with the load, brighter with the reading.</summary>
public sealed class ArtPlasmaTube : ArtGlassBase
{
    public ArtPlasmaTube(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 40) return;
        double cap = 6, cx = w / 2, tw = w - 6;
        var tube = new RectangleGeometry(new Rect(3, cap, tw, h - 2 * cap), tw / 2, tw / 2);
        c.DrawGeometry(BlackDraw.B(BlackDraw.A(Color, .06 + .12 * Level)), new Pen(TubeKit.W(90), 1), tube);
        var metal = BlackDraw.B(Color.Parse("#5A6474"));
        c.DrawRectangle(metal, null, new Rect(cx - tw * .3, 0, tw * .6, cap + 1)); c.DrawRectangle(metal, null, new Rect(cx - tw * .3, h - cap - 1, tw * .6, cap + 1));
        int bolts = 1 + (int)Math.Round(Activity * 2.5); var rnd = new Random((int)(Phase * 8) * 13 + (int)(Speed * 100));
        double glow = .45 + .55 * Math.Clamp(Level, 0, 1);
        for (int b = 0; b < bolts; b++)
        {
            var pts = new List<Point>();
            for (double y = cap + 2; y <= h - cap - 2; y += 10) pts.Add(new Point(cx + (rnd.NextDouble() - .5) * tw * .7, y));
            var g = TubeKit.Line(pts);
            c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(Color, .35 * glow)), 4), g);
            c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .6), glow)), 1.2), g);
        }
    }
}

/// <summary>Centrifuge: test tubes race round the rotor (faster with the load); they are filled to the reading.</summary>
public sealed class ArtCentrifuge : ArtGlassBase
{
    private double turn;
    public ArtCentrifuge(Color colour, int seed) : base(colour, seed, 0) { }
    protected override void Move(double dt) => turn += dt * (.5 + 9 * Activity);
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 30) return;
        double r = Math.Min(w, h) / 2 - 3, cx = w / 2, cy = h / 2;
        c.DrawEllipse(BlackDraw.B(Color.Parse("#141824")), new Pen(BlackDraw.B(Color.Parse("#3A4250")), 2.5), new Point(cx, cy), r, r);
        for (int k = 0; k < 8; k++)
        {
            double a = turn + k * Math.PI / 4;
            using (c.PushTransform(Matrix.CreateRotation(a) * Matrix.CreateTranslation(cx, cy)))
            {
                var tube = new Rect(r * .3, -r * .1, r * .58, r * .2);
                c.DrawRectangle(TubeKit.W(16), new Pen(TubeKit.W(110), 1), tube, r * .1, r * .1);
                c.DrawRectangle(BlackDraw.B(k % 2 == 0 ? Color : Iso3D.Lighter(Color, .35)), null, new Rect(tube.Right - 2 - (tube.Width - 4) * Math.Clamp(Level, .05, 1), -r * .07, (tube.Width - 4) * Math.Clamp(Level, .05, 1), r * .14), r * .07, r * .07);
            }
        }
        c.DrawEllipse(BlackDraw.B(Color.Parse("#8B97A8")), null, new Point(cx, cy), r * .17, r * .17);
        c.DrawGeometry(null, new Pen(TubeKit.W(80), 2), BlackDraw.Arc(new Point(cx, cy), r * .92, Math.PI * 1.1, .8));
    }
}

/// <summary>Pipette &amp; Dish: a pipette holds the reading; drops fall into a dish (faster with the load) and rings spread.</summary>
public sealed class ArtPipette : ArtGlassBase
{
    public ArtPipette(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 50) return;
        double cx = w / 2, pw = Math.Max(8, w * .12), ptop = h * .08, pbot = h * .52, dish = h * .86;
        c.DrawRectangle(BlackDraw.B(Color.Parse("#D0D6DE")), null, new Rect(cx - pw * .9, 0, pw * 1.8, ptop + 4), 4, 4);
        Capsule(c, new Rect(cx - pw / 2, ptop, pw, pbot - ptop), Level, pw / 2, 0);
        c.DrawGeometry(TubeKit.W(30), new Pen(TubeKit.W(100), 1), BlackDraw.Poly(new Point(cx - pw * .35, pbot - 2), new Point(cx + pw * .35, pbot - 2), new Point(cx + 1, pbot + h * .1), new Point(cx - 1, pbot + h * .1)));
        double t = (Phase * (.25 + .7 * Activity)) % 1, start = pbot + h * .1;
        c.DrawEllipse(BlackDraw.B(Color), null, new Point(cx, start + t * (dish - start)), 2.2, 3);
        double rx = w / 2 - 3;
        c.DrawEllipse(TubeKit.W(14), new Pen(TubeKit.W(115), 1), new Point(cx, dish), rx, h * .1);
        for (int k = 0; k < 3; k++)
        {
            double s = (Phase * (.25 + .7 * Activity) + k / 3.0) % 1;
            c.DrawEllipse(null, new Pen(BlackDraw.B(BlackDraw.A(Color, 1 - s)), 1.2), new Point(cx, dish), rx * .9 * s, h * .08 * s);
        }
    }
}

/// <summary>Glass Stalactites: a glass stalactite grows down with the reading; a drop forms at its tip and falls.</summary>
public sealed class ArtStalactite : ArtGlassBase
{
    public ArtStalactite(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 40) return;
        double cw = Math.Min(w * .42, 20), cx = w / 2, len = (h - 16) * (.3 + .7 * Math.Clamp(Level, 0, 1));
        c.DrawRectangle(BlackDraw.B(Color.Parse("#1A2230")), null, new Rect(0, 0, w, 5));
        c.DrawGeometry(BlackDraw.V(BlackDraw.A(Color, .55), BlackDraw.A(Iso3D.Lighter(Color, .3), .35)), new Pen(TubeKit.W(115), 1), BlackDraw.Poly(new Point(cx - cw, 4), new Point(cx, 4 + len), new Point(cx + cw, 4)));
        c.DrawGeometry(TubeKit.W(70), null, BlackDraw.Poly(new Point(cx - cw * .45, 4), new Point(cx - 1, 4 + len * .8), new Point(cx + cw * .1, 4)));
        double t = (Phase * (.12 + .35 * Activity)) % 1, grow = Math.Min(1, t * 3), fall = Math.Max(0, t * 1.5 - .5);
        c.DrawEllipse(BlackDraw.B(Iso3D.Lighter(Color, .3)), null, new Point(cx, 4 + len + 3 + fall * (h - len - 8)), 1 + 2 * grow, 1.5 + 2.5 * grow);
    }
}

/// <summary>Bubble Tea: tea at the reading with tapioca pearls that bounce (wilder with the load) and a straw.</summary>
public sealed class ArtBubbleTea : ArtGlassBase
{
    public ArtBubbleTea(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 30) return;
        double top = h * .2, bottom = h - 2, wt = w * .44, wb = w * .36, cx = w / 2;
        var cup = BlackDraw.Poly(new Point(cx - wt, top), new Point(cx - wb, bottom), new Point(cx + wb, bottom), new Point(cx + wt, top));
        Vessel(c, cup, new Rect(cx - wt, top, 2 * wt, bottom - top), Level, Color, 1);
        double pr = Math.Max(2.5, w * .07);
        using (c.PushGeometryClip(cup))
            for (int k = 0; k < 10; k++)
            {
                double jump = Math.Abs(Math.Sin(Phase * (1 + 2 * Activity) + k * 1.3)) * pr * 3 * Activity;
                c.DrawEllipse(BlackDraw.B(Color.Parse("#2A1A10")), null, new Point(cx - wb + pr + (2 * wb - 2 * pr) * (k % 5) / 4.0, bottom - pr - (k / 5) * pr * 1.7 - jump), pr, pr);
            }
        c.DrawEllipse(TubeKit.W(30), new Pen(TubeKit.W(110), 1), new Point(cx, top), wt, h * .05);
        c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#FF5A8A")), Math.Max(3, w * .09), lineCap: PenLineCap.Round), new Point(cx + w * .1, 1), new Point(cx, bottom - 6));
    }
}

/// <summary>Hydroponics: a plant in a jar of water; the water stands at the reading and the leaves sway (more with the load).</summary>
public sealed class ArtHydroponic : ArtGlassBase
{
    public ArtHydroponic(Color colour, int seed) : base(colour, seed, 4) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 40) return;
        double jarTop = h * .42, cx = w / 2;
        Capsule(c, new Rect(3, jarTop, w - 6, h - jarTop - 2), Level, 10, 1.2);
        var root = new Pen(BlackDraw.B(Color.FromArgb(200, 232, 224, 192)), 1.2);
        for (int k = 0; k < 5; k++) c.DrawLine(root, new Point(cx, jarTop + 3), new Point(cx + (k - 2) * w * .07 + Math.Sin(Phase + k) * 1.5, jarTop + (h - jarTop) * (.45 + .08 * k)));
        double sway = Math.Sin(Phase * (.7 + Activity)) * (.08 + .15 * Activity);
        var leaf = BlackDraw.V(Color.Parse("#5AD07A"), Color.Parse("#2F9A50"));
        foreach (int side in new[] { -1, 1 })
            using (c.PushTransform(Matrix.CreateRotation(side * .5 + sway) * Matrix.CreateTranslation(cx, jarTop)))
                c.DrawEllipse(leaf, null, new Point(side * w * .08, -jarTop * .45), w * .12, jarTop * .45);
    }
}

/// <summary>Moon Jar: a glowing moon in a glass ball; its phase shows the reading and stars twinkle round it.</summary>
public sealed class ArtMoonJar : ArtGlassBase
{
    public ArtMoonJar(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 30) return;
        double R = Math.Min(w / 2, (h - 8) / 2) - 2, cx = w / 2, cy = R + 2, r = R * .72;
        for (int k = 0; k < 14; k++)
            c.DrawEllipse(BlackDraw.B(Color.FromArgb((byte)(80 + 175 * Math.Abs(Math.Sin(Phase * (.6 + Activity) + k * 1.7))), 255, 255, 255)), null, new Point(cx - R + 2 * R * Spread(k), cy - R + 2 * R * Spread(k, .41)), .8, .8);
        c.DrawEllipse(Iso3D.Glow(Color.Parse("#FFF4C8"), .35), null, new Point(cx, cy), r * 1.5, r * 1.5);
        var moon = new EllipseGeometry(new Rect(cx - r, cy - r, 2 * r, 2 * r));
        c.DrawGeometry(new RadialGradientBrush { GradientOrigin = new RelativePoint(.4, .4, RelativeUnit.Relative), GradientStops = { new(Color.Parse("#FFFBE8"), 0), new(Color.Parse("#C8C0A8"), 1) } }, null, moon);
        double l = Math.Clamp(Level, 0, 1);
        // The shadow slides off to the left as the reading grows: new moon at 0, full moon at 1.
        using (c.PushGeometryClip(moon)) c.DrawEllipse(BlackDraw.B(Color.FromArgb(230, 10, 12, 20)), null, new Point(cx - 2.05 * r * l, cy), r * 1.02, r * 1.05);
        c.DrawEllipse(Iso3D.Shine, new Pen(TubeKit.W(100), 1.2), new Point(cx, cy), R, R);
        c.DrawRectangle(BlackDraw.B(Color.Parse("#3A3F4A")), null, new Rect(cx - R * .5, cy + R + 1, R, Math.Max(4, h - cy - R - 2)), 3, 3);
    }
}

/// <summary>Cryo Tubes: an icy tube with cold fog drifting round it and frost sparkles; the liquid stands at the reading.</summary>
public sealed class ArtCryoTube : ArtGlassBase
{
    public ArtCryoTube(Color colour, int seed) : base(colour, seed, 3) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        var r = new Rect(4, 3, w - 8, h - 6);
        Capsule(c, r, Level, r.Width / 2, 1, Palette.Mix(Color, Colors.White, .45));
        for (int k = 0; k < 5; k++)
        {
            double t = Phase * (.1 + .3 * Activity) + k * 1.3;
            c.DrawEllipse(Iso3D.Glow(Color.Parse("#E8FBFF"), .3), null, new Point(w / 2 + Math.Sin(t) * w * .35, h * (.15 + .17 * k) + Math.Cos(t) * 3), w * .4, h * .06);
        }
        for (int k = 0; k < 6; k++)
        {
            byte a = (byte)(60 + 195 * Math.Abs(Math.Sin(Phase * 2 + k * 2.1)));
            var p = new Point(r.X + r.Width * Spread(k, .2), r.Y + r.Height * Spread(k, .65));
            c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(a, 232, 251, 255)), 1), new Point(p.X - 2.5, p.Y), new Point(p.X + 2.5, p.Y));
            c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(a, 232, 251, 255)), 1), new Point(p.X, p.Y - 2.5), new Point(p.X, p.Y + 2.5));
        }
    }
}

/// <summary>Glass Rockets: a glass rocket holds fuel at the reading; its flame flickers bigger with the load.</summary>
public sealed class ArtGlassRocket : ArtGlassBase
{
    public ArtGlassRocket(Color colour, int seed) : base(colour, seed, 4) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 50) return;
        double cx = w / 2, bw = w * .3, nose = h * .3, tail = h * .72;
        var body = new StreamGeometry();
        using (var s = body.Open())
        {
            s.BeginFigure(new Point(cx, 2), true); s.QuadraticBezierTo(new Point(cx + bw * 1.05, nose * .55), new Point(cx + bw, nose));
            s.LineTo(new Point(cx + bw, tail)); s.LineTo(new Point(cx - bw, tail)); s.LineTo(new Point(cx - bw, nose));
            s.QuadraticBezierTo(new Point(cx - bw * 1.05, nose * .55), new Point(cx, 2)); s.EndFigure(true);
        }
        Vessel(c, body, new Rect(cx - bw, nose * .5, 2 * bw, tail - nose * .5), Level, Color, 1.2);
        var fin = BlackDraw.B(Color.Parse("#8B97A8"));
        c.DrawGeometry(fin, null, BlackDraw.Poly(new Point(cx - bw, tail - h * .14), new Point(cx - bw * 1.7, tail + h * .04), new Point(cx - bw, tail)));
        c.DrawGeometry(fin, null, BlackDraw.Poly(new Point(cx + bw, tail - h * .14), new Point(cx + bw * 1.7, tail + h * .04), new Point(cx + bw, tail)));
        double flame = h * (.08 + .17 * Activity) * (.8 + .2 * Math.Sin(Phase * 9));
        c.DrawEllipse(Iso3D.Glow(Color.Parse("#FFB04A"), .9), null, new Point(cx, tail + flame * .55), bw * .8, flame * .7);
        c.DrawGeometry(BlackDraw.V(Color.Parse("#FFF6C0"), Color.FromArgb(0, 255, 120, 40)), null, BlackDraw.Poly(new Point(cx - bw * .45, tail), new Point(cx + bw * .45, tail), new Point(cx, tail + flame)));
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(60, 255, 255, 255)), new Pen(TubeKit.W(130), 1), new Point(cx, nose + (tail - nose) * .2), bw * .35, bw * .35);
    }
}
