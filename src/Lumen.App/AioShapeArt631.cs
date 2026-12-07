using Avalonia;
using Avalonia.Media;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the drawings of the twenty-four designs chosen from the drafts 145–168: glass vessels of many shapes with the
/// value inside (like AIO Glass Cylinders), lava lamps, portholes with scenes and tube arrangements. The drawings carry no
/// numbers; the values lie over them, bound to their sensors.
/// </summary>
public enum GlassShape { Dome, Pyramid, Block, Capsule, Donut, Goblet, Bottle, Bulb, Vase, Gem, Heart, Mug }

/// <summary>A glass vessel of one of the shapes, filled to the reading with a waving liquid; bubbles rise with the load.</summary>
public sealed class ArtShapeVessel : ArtGlassBase
{
    private readonly GlassShape shape;
    public ArtShapeVessel(Color colour, int seed, GlassShape shape) : base(colour, seed, 6) { this.shape = shape; }

    /// <summary>The share of the height where the value sits (its top), so it lies inside the glass.</summary>
    public static double FaceTop(GlassShape s) => s switch
    {
        GlassShape.Dome => .4, GlassShape.Pyramid => .5, GlassShape.Block => .32, GlassShape.Capsule => .28, GlassShape.Donut => .33,
        GlassShape.Goblet => .1, GlassShape.Bottle => .45, GlassShape.Bulb => .2, GlassShape.Vase => .22, GlassShape.Gem => .1,
        GlassShape.Heart => .25, _ => .25
    };

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 20) return;
        Geometry glass; Rect box; double cx = w / 2;
        switch (shape)
        {
            case GlassShape.Dome:
            {
                double baseH = Math.Max(5, h * .06), r = w / 2 - 2, bottom = h - baseH;
                var g = new StreamGeometry();
                using (var s = g.Open()) { s.BeginFigure(new Point(2, bottom), true); s.LineTo(new Point(2, Math.Max(r, bottom * .5))); s.ArcTo(new Point(w - 2, Math.Max(r, bottom * .5)), new Size(r, Math.Min(r, bottom * .5)), 0, false, SweepDirection.Clockwise); s.LineTo(new Point(w - 2, bottom)); s.EndFigure(true); }
                glass = g; box = new Rect(2, 2, w - 4, bottom - 2);
                c.DrawRectangle(BlackDraw.V(Color.Parse("#4A505C"), Color.Parse("#22262E")), null, new Rect(0, bottom, w, baseH), 3, 3);
                break;
            }
            case GlassShape.Pyramid:
                glass = BlackDraw.Poly(new Point(cx, 2), new Point(w - 2, h - 2), new Point(2, h - 2)); box = new Rect(2, 2, w - 4, h - 4); break;
            case GlassShape.Block:
            {
                double d = w * .2;
                glass = BlackDraw.Poly(new Point(2, d + 2), new Point(d + 2, 2), new Point(w - 2, 2), new Point(w - 2, h - d - 2), new Point(w - d - 2, h - 2), new Point(2, h - 2));
                box = new Rect(2, 2, w - 4, h - 4);
                break;
            }
            case GlassShape.Capsule:
            {
                double ch = Math.Min(h - 4, w * .55); var r = new Rect(2, (h - ch) / 2, w - 4, ch);
                glass = new RectangleGeometry(r, ch / 2, ch / 2); box = r; break;
            }
            case GlassShape.Donut:
            {
                double R = Math.Min(w, h) / 2 - 2, r = R * .5; var centre = new Point(cx, h / 2);
                var outer = new EllipseGeometry(new Rect(centre.X - R, centre.Y - R, 2 * R, 2 * R));
                var inner = new EllipseGeometry(new Rect(centre.X - r, centre.Y - r, 2 * r, 2 * r));
                glass = new CombinedGeometry(GeometryCombineMode.Exclude, outer, inner); box = new Rect(centre.X - R, centre.Y - R, 2 * R, 2 * R); break;
            }
            case GlassShape.Goblet:
            {
                double bowl = h * .62, stem = h * .9;
                var g = new StreamGeometry();
                using (var s = g.Open()) { s.BeginFigure(new Point(2, 2), true); s.LineTo(new Point(w - 2, 2)); s.QuadraticBezierTo(new Point(w - 2, bowl), new Point(cx, bowl + h * .04)); s.QuadraticBezierTo(new Point(2, bowl), new Point(2, 2)); s.EndFigure(true); }
                glass = g; box = new Rect(2, 2, w - 4, bowl + h * .04 - 2);
                var stemPen = new Pen(TubeKit.W(110), Math.Max(2, w * .05));
                c.DrawLine(stemPen, new Point(cx, bowl + h * .04), new Point(cx, stem));
                c.DrawRectangle(TubeKit.W(60), new Pen(TubeKit.W(110), 1), new Rect(cx - w * .25, stem, w * .5, h - stem - 1), 3, 3);
                break;
            }
            case GlassShape.Bottle:
            {
                double neck = w * .18, shoulder = h * .3, top = h * .1;
                var g = new StreamGeometry();
                using (var s = g.Open())
                {
                    s.BeginFigure(new Point(cx - neck, top), true); s.LineTo(new Point(cx - neck, h * .18)); s.QuadraticBezierTo(new Point(2, h * .22), new Point(2, shoulder + h * .1));
                    s.LineTo(new Point(2, h - 8)); s.QuadraticBezierTo(new Point(2, h - 1), new Point(9, h - 1)); s.LineTo(new Point(w - 9, h - 1)); s.QuadraticBezierTo(new Point(w - 2, h - 1), new Point(w - 2, h - 8));
                    s.LineTo(new Point(w - 2, shoulder + h * .1)); s.QuadraticBezierTo(new Point(w - 2, h * .22), new Point(cx + neck, h * .18)); s.LineTo(new Point(cx + neck, top)); s.EndFigure(true);
                }
                glass = g; box = new Rect(2, shoulder, w - 4, h - shoulder - 1);
                c.DrawRectangle(BlackDraw.V(Color.Parse("#C08A4A"), Color.Parse("#7A522A")), null, new Rect(cx - neck - 2, 0, neck * 2 + 4, top + 3), 3, 3);
                break;
            }
            case GlassShape.Bulb:
            {
                double r = w / 2 - 2, neckY = h * .78, socket = h - neckY;
                var g = new StreamGeometry();
                using (var s = g.Open())
                {
                    s.BeginFigure(new Point(cx - w * .17, neckY), true); s.QuadraticBezierTo(new Point(cx - w * .2, h * .6), new Point(2, Math.Min(r, h * .4)));
                    s.ArcTo(new Point(w - 2, Math.Min(r, h * .4)), new Size(r, Math.Min(r, h * .4)), 0, false, SweepDirection.Clockwise);
                    s.QuadraticBezierTo(new Point(cx + w * .2, h * .6), new Point(cx + w * .17, neckY)); s.EndFigure(true);
                }
                glass = g; box = new Rect(2, 2, w - 4, neckY - 2);
                c.DrawRectangle(BlackDraw.H(Color.Parse("#7A8696"), Color.Parse("#C9D3DF")), null, new Rect(cx - w * .17, neckY, w * .34, socket - 1), 3, 3);
                double glow = .25 + .5 * Activity;
                c.DrawEllipse(Iso3D.Glow(Color, glow), null, new Point(cx, h * .4), w * .6, h * .45);
                break;
            }
            case GlassShape.Vase:
            {
                var g = new StreamGeometry();
                using (var s = g.Open())
                {
                    s.BeginFigure(new Point(w * .2, 2), true); s.CubicBezierTo(new Point(-w * .1, h * .35), new Point(w * .45, h * .5), new Point(w * .05, h - 2));
                    s.LineTo(new Point(w * .95, h - 2)); s.CubicBezierTo(new Point(w * .55, h * .5), new Point(w * 1.1, h * .35), new Point(w * .8, 2)); s.EndFigure(true);
                }
                glass = g; box = new Rect(2, 2, w - 4, h - 4); break;
            }
            case GlassShape.Gem:
                glass = BlackDraw.Poly(new Point(w * .25, 2), new Point(w * .75, 2), new Point(w - 2, h * .3), new Point(cx, h - 2), new Point(2, h * .3));
                box = new Rect(2, 2, w - 4, h - 4); break;
            case GlassShape.Heart:
            {
                double beat = 1 + .03 * Math.Max(0, Math.Sin(Phase * (1 + 2 * Activity) * 2));
                var g = new StreamGeometry();
                using (var s = g.Open())
                {
                    s.BeginFigure(new Point(cx, h - 2), true);
                    s.CubicBezierTo(new Point(-w * .2, h * .55), new Point(w * .05, -h * .05), new Point(cx, h * .25));
                    s.CubicBezierTo(new Point(w * .95, -h * .05), new Point(w * 1.2, h * .55), new Point(cx, h - 2)); s.EndFigure(true);
                }
                using (c.PushTransform(Matrix.CreateTranslation(-cx, -h / 2) * Matrix.CreateScale(beat, beat) * Matrix.CreateTranslation(cx, h / 2)))
                {
                    Vessel(c, g, new Rect(2, 2, w - 4, h - 4), Level, Color, Math.Min(2.5, w * .03));
                    c.DrawGeometry(Iso3D.Shine, null, g);
                }
                return;
            }
            default: // Mug
            {
                double mw = w * .78;
                glass = new RectangleGeometry(new Rect(2, 2, mw - 2, h - 4), 8, 8); box = new Rect(2, 2, mw - 2, h - 4);
                var handle = new StreamGeometry();
                using (var s = handle.Open()) { s.BeginFigure(new Point(mw, h * .2), false); s.LineTo(new Point(w - 6, h * .2)); s.QuadraticBezierTo(new Point(w - 2, h * .2), new Point(w - 2, h * .3)); s.LineTo(new Point(w - 2, h * .65)); s.QuadraticBezierTo(new Point(w - 2, h * .75), new Point(w - 6, h * .75)); s.LineTo(new Point(mw, h * .75)); s.EndFigure(false); }
                c.DrawGeometry(null, new Pen(TubeKit.W(110), Math.Max(3, w * .07)), handle);
                break;
            }
        }
        Vessel(c, glass, box, Level, Color, Math.Min(2.5, w * .03));
        if (shape == GlassShape.Mug)
        {
            double y = box.Bottom - box.Height * Math.Clamp(Level, .02, .98);
            for (int k = 0; k < 6; k++) c.DrawEllipse(TubeKit.W(200), null, new Point(box.X + 6 + (box.Width - 12) * k / 5, y - 1 + Math.Sin(Phase * 2 + k) * 1.2), box.Width * .1, Math.Max(2, box.Width * .06));
        }
        if (shape is GlassShape.Block)
        {
            double d = w * .2; var edge = new Pen(TubeKit.W(80), 1);
            c.DrawLine(edge, new Point(2, d + 2), new Point(w - d - 2, d + 2)); c.DrawLine(edge, new Point(w - d - 2, d + 2), new Point(w - d - 2, h - 2)); c.DrawLine(edge, new Point(w - d - 2, d + 2), new Point(w - 2, 2));
        }
        if (shape is GlassShape.Gem)
        {
            var edge = new Pen(TubeKit.W(70), 1);
            c.DrawLine(edge, new Point(2, h * .3), new Point(w - 2, h * .3));
            c.DrawLine(edge, new Point(w * .4, h * .3), new Point(cx, h - 2)); c.DrawLine(edge, new Point(w * .6, h * .3), new Point(cx, h - 2));
            double t = (Phase * .15) % 1; c.DrawEllipse(Iso3D.Glow(Colors.White, .8 * (1 - t)), null, new Point(w * (.25 + .5 * t), h * .3), 5, 5);
        }
        if (shape is not (GlassShape.Donut or GlassShape.Pyramid))
            c.DrawLine(new Pen(GlassShine, Math.Max(2, w * .05), lineCap: PenLineCap.Round), new Point(box.X + box.Width * .14, box.Y + box.Height * .25), new Point(box.X + box.Width * .12, box.Y + box.Height * .7));
    }
}

/// <summary>Lava Lamps (with the value): a lamp of glass; wax blobs rise and sink in it, faster with the load, and the wax
/// fills it to the reading.</summary>
public sealed class ArtLavaLampValue : ArtGlassBase
{
    public ArtLavaLampValue(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 40) return;
        double cx = w / 2, top = h * .08, bottom = h * .8, tw = w * .2, bw = w * .42;
        var lamp = BlackDraw.Poly(new Point(cx - tw, top), new Point(cx + tw, top), new Point(cx + bw, bottom), new Point(cx - bw, bottom));
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(40, Color.R, Color.G, Color.B)), null, lamp);
        var metal = BlackDraw.V(Color.Parse("#8B95A5"), Color.Parse("#4A505C"));
        c.DrawGeometry(metal, null, BlackDraw.Poly(new Point(cx - tw, top), new Point(cx - tw * .7, 1), new Point(cx + tw * .7, 1), new Point(cx + tw, top)));
        c.DrawGeometry(metal, null, BlackDraw.Poly(new Point(cx - bw, bottom), new Point(cx + bw, bottom), new Point(cx + bw * 1.2, h - 1), new Point(cx - bw * 1.2, h - 1)));
        using (c.PushGeometryClip(lamp))
        {
            c.DrawEllipse(Iso3D.Glow(Color, .55), null, new Point(cx, bottom), bw * 1.3, (bottom - top) * .5);
            double wax = bottom - (bottom - top) * .12 * (.3 + Level);
            c.DrawEllipse(BlackDraw.B(Color), null, new Point(cx, bottom + 2), bw, bottom - wax);
            for (int k = 0; k < 4; k++)
            {
                double t = (Phase * (.05 + .1 * Activity) * (1 + k * .3) + Spread(k)) % 1, y = bottom - 6 - Math.Sin(t * Math.PI) * (bottom - top - 12) * (.4 + .6 * Level);
                double r = w * (.07 + .04 * Spread(k, .3));
                c.DrawEllipse(BlackDraw.V(Iso3D.Lighter(Color, .3), Color), null, new Point(cx + (Spread(k, .7) - .5) * tw * 1.4, y), r, r * 1.2);
            }
        }
        c.DrawGeometry(null, new Pen(TubeKit.W(110), 1.2), lamp);
        c.DrawLine(new Pen(GlassShine, Math.Max(2, w * .04), lineCap: PenLineCap.Round), new Point(cx - tw * .7, top + 8), new Point(cx - bw * .65, bottom - 8));
    }
}

public enum PortholeScene { Space, Lava, Reef, Storm }

/// <summary>Portholes with scenes: a brass porthole with space, lava, a reef or a storm behind it; a light arc on the rim
/// shows the reading and the scene moves faster with the load.</summary>
public sealed class ArtPortholeScene : ArtGlassBase
{
    private readonly PortholeScene scene;
    public ArtPortholeScene(Color colour, int seed, PortholeScene scene) : base(colour, seed, 5) { this.scene = scene; }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 30) return;
        double R = Math.Min(w, h) / 2 - 1, r = R * .8, cx = w / 2, cy = h / 2; var centre = new Point(cx, cy);
        c.DrawEllipse(BlackDraw.D((Color.Parse("#E8C878"), 0), (Color.Parse("#B8862A"), .5), (Color.Parse("#6A4A1A"), 1)), null, centre, R, R);
        for (int k = 0; k < 8; k++) c.DrawEllipse(BlackDraw.B(Color.Parse("#F0D890")), null, BlackDraw.Polar(centre, (R + r) / 2, k * Math.PI / 4 + .39), R * .04, R * .04);
        var window = new EllipseGeometry(new Rect(cx - r, cy - r, 2 * r, 2 * r));
        double speed = .3 + 1.2 * Activity, l = Math.Clamp(Level, 0, 1);
        using (c.PushGeometryClip(window))
        {
            switch (scene)
            {
                case PortholeScene.Space:
                    c.DrawEllipse(BlackDraw.B(Color.Parse("#05041A")), null, centre, r, r);
                    for (int k = 0; k < 30; k++)
                    {
                        double x = (Spread(k) * 2 * r - Phase * speed * 8 * (.5 + Spread(k, .5))) % (2 * r); if (x < 0) x += 2 * r;
                        c.DrawEllipse(TubeKit.W((byte)(150 + 100 * Spread(k, .2))), null, new Point(cx - r + x, cy - r + 2 * r * Spread(k, .37)), .9, .9);
                    }
                    var planet = new Point(cx + r * .35, cy + r * .35);
                    c.DrawEllipse(new RadialGradientBrush { GradientOrigin = new RelativePoint(.35, .3, RelativeUnit.Relative), GradientStops = { new(Iso3D.Lighter(Color, .3), 0), new(Iso3D.Darker(Color, .5), 1) } }, null, planet, r * .35, r * .35);
                    c.DrawEllipse(null, new Pen(BlackDraw.B(Color.FromArgb(200, 232, 200, 138)), 2), planet, r * .58, r * .12);
                    break;
                case PortholeScene.Lava:
                    c.DrawEllipse(BlackDraw.B(Color.Parse("#2A0A04")), null, centre, r, r);
                    var lava = new List<Point> { new(cx - r, cy + r) };
                    double surface = cy + r - 2 * r * (.2 + .6 * l);
                    for (double x = -r; x <= r; x += 4) lava.Add(new Point(cx + x, surface + Math.Sin(x / (r * .25) + Phase * speed) * r * .06));
                    lava.Add(new Point(cx + r, cy + r));
                    c.DrawGeometry(BlackDraw.V(Color.Parse("#FFB02A"), Color.Parse("#B02A0A")), null, TubeKit.Line(lava, true));
                    for (int k = 0; k < 3; k++) { double t = (Phase * speed * .1 + k / 3.0) % 1; c.DrawEllipse(BlackDraw.B(Color.Parse("#FFE14A")), null, new Point(cx - r * .5 + k * r * .5, cy + r - t * (cy + r - surface)), r * .06, r * .06); }
                    break;
                case PortholeScene.Reef:
                    c.DrawEllipse(BlackDraw.V(Color.Parse("#1A6AB0"), Color.Parse("#0A2A5A")), null, centre, r, r);
                    var coral = new Pen(BlackDraw.B(Color.Parse("#FF6A8A")), r * .08, lineCap: PenLineCap.Round);
                    for (int k = 0; k < 4; k++) { double x = cx - r * .6 + k * r * .4, sway = Math.Sin(Phase * speed + k) * r * .06; c.DrawLine(coral, new Point(x, cy + r), new Point(x + sway, cy + r * (.35 + .15 * Spread(k)))); }
                    int fish = 1 + (int)Math.Round(l * 3);
                    for (int k = 0; k < fish; k++)
                    {
                        double t = (Phase * speed * .05 * (1 + k * .4) + Spread(k, .2)) % 1; var at = new Point(cx - r + 2 * r * t, cy - r * .4 + k * r * .25); double s = r * .1;
                        var f = BlackDraw.B(k % 2 == 0 ? Color.Parse("#FFC23A") : Color.Parse("#FF8A3A"));
                        c.DrawEllipse(f, null, at, s, s * .55); c.DrawGeometry(f, null, BlackDraw.Poly(new Point(at.X - s * .8, at.Y), new Point(at.X - s * 1.5, at.Y - s * .5), new Point(at.X - s * 1.5, at.Y + s * .5)));
                    }
                    foreach (var b in Bubbles) c.DrawEllipse(null, new Pen(TubeKit.W(150), 1), new Point(cx - r * .6 + r * 1.2 * b.X, cy + r - b.Y * 2 * r), b.Radius, b.Radius);
                    break;
                default:
                    c.DrawEllipse(BlackDraw.B(Color.Parse("#1A2030")), null, centre, r, r);
                    for (int k = 0; k < 3; k++) { double x = cx - r + ((Spread(k) * 2 * r + Phase * speed * 6) % (2.6 * r)) - r * .3; c.DrawEllipse(BlackDraw.B(Color.FromArgb(220, (byte)(74 + k * 10), (byte)(84 + k * 10), (byte)(102 + k * 10))), null, new Point(x, cy - r * .45 + k * r * .12), r * .55, r * .25); }
                    double flash = (Phase * speed * .7) % 1;
                    if (flash < .12 + .1 * Activity)
                    {
                        c.DrawEllipse(BlackDraw.B(Color.FromArgb(50, 255, 255, 230)), null, centre, r, r);
                        var bolt = new List<Point> { new(cx + r * .1, cy - r * .3), new(cx - r * .05, cy), new(cx + r * .08, cy), new(cx - r * .1, cy + r * .4) };
                        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.Parse("#FFE86A")), 2.5, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), TubeKit.Line(bolt));
                    }
                    break;
            }
        }
        // The reading as a light arc on the inner rim.
        c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(Color, .9)), Math.Max(2, R * .05), lineCap: PenLineCap.Round), BlackDraw.Arc(centre, r + R * .04, Math.PI * .75, Math.PI * 1.5 * Math.Clamp(l, .01, 1)));
        c.DrawEllipse(null, new Pen(TubeKit.W(70), 1), centre, r, r);
        using (c.PushTransform(Matrix.CreateRotation(-.6) * Matrix.CreateTranslation(cx - r * .42, cy - r * .48)))
            c.DrawEllipse(TubeKit.W(60), null, new Point(0, 0), r * .3, r * .1);
    }
}

/// <summary>A plain glass tube for the tube arrangements (value inside): filled to the reading, the surface waves.</summary>
public sealed class ArtValueTube : ArtGlassBase
{
    public ArtValueTube(Color colour, int seed) : base(colour, seed, 5) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 8 || h < 20) return;
        var r = new Rect(2, 2, w - 4, h - 4);
        Capsule(c, r, Level, Math.Min(r.Width, r.Height) / 2, Math.Min(2.5, w * .05));
    }
}

/// <summary>Tube Bundle: one thin glass tube per processor core, tied together; each fills to its core's load.</summary>
public sealed class ArtTubeBundle : ArtGlassBase
{
    private IReadOnlyList<double> loads = Array.Empty<double>();
    private double[] shown = Array.Empty<double>();
    public ArtTubeBundle(Color colour, int seed) : base(colour, seed, 0) { }
    public IReadOnlyList<double> Loads { get => loads; set { loads = value ?? Array.Empty<double>(); if (shown.Length != loads.Count) shown = loads.Select(v => v / 100).ToArray(); InvalidateVisual(); } }
    protected override void Glide(double dt) { for (int k = 0; k < shown.Length && k < loads.Count; k++) shown[k] = Toward(shown[k], Math.Clamp(loads[k] / 100, 0, 1), dt); }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; int n = shown.Length; if (w < 30 || h < 30 || n == 0) return;
        double step = w / n, tw = Math.Max(4, step * .78);
        for (int k = 0; k < n; k++)
        {
            double x = k * step + (step - tw) / 2, top = 2 + (k % 2) * 6;
            var hue = Palette.Mix(Color, Iso3D.Lighter(Color, .55), (double)k / Math.Max(1, n - 1));
            var tube = new Rect(x, top, tw, h - top - 2);
            var glass = new RectangleGeometry(tube, tw / 2, tw / 2);
            c.DrawGeometry(TubeKit.W(14), null, glass);
            double y = tube.Bottom - 2 - (tube.Height - 4) * Math.Clamp(shown[k], .03, 1);
            using (c.PushGeometryClip(glass)) c.DrawRectangle(BlackDraw.H(hue, Iso3D.Lighter(hue, .35)), null, new Rect(x, y + Math.Sin(Phase + k) * .8, tw, tube.Bottom - y));
            c.DrawGeometry(null, new Pen(TubeKit.W(100), 1), glass);
            c.DrawLine(new Pen(TubeKit.W(110), Math.Max(1, tw * .15)), new Point(x + tw * .28, top + tw), new Point(x + tw * .28, tube.Bottom - tw));
        }
        c.DrawRectangle(BlackDraw.V(Color.Parse("#C08A4A"), Color.Parse("#7A522A")), null, new Rect(0, h * .62, w, Math.Max(4, h * .04)), 2, 2);
    }
}
