using Avalonia;
using Avalonia.Media;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the drawings of the thirty glass-tube designs chosen from the drafts 55–84. Like every drawing of the glass
/// designs they carry no numbers; the values are bound to their sensors beside them. Level glides to the reading; Phase
/// and Activity move them (Motion).
/// </summary>
internal static class TubeKit
{
    public static readonly Color Core = Color.Parse("#0E121A");
    public static IBrush W(byte a) => BlackDraw.B(Color.FromArgb(a, 255, 255, 255));
    public static Pen Round(IBrush b, double w) => new(b, w, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);

    public static StreamGeometry Line(IReadOnlyList<Point> points, bool closed = false)
    {
        var g = new StreamGeometry();
        using var s = g.Open();
        if (points.Count == 0) return g;
        s.BeginFigure(points[0], closed);
        for (int i = 1; i < points.Count; i++) s.LineTo(points[i]);
        s.EndFigure(closed);
        return g;
    }

    public static double Length(IReadOnlyList<Point> p)
    {
        double l = 0;
        for (int i = 1; i < p.Count; i++) l += Distance(p[i - 1], p[i]);
        return l;
    }

    private static double Distance(Point a, Point b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    /// <summary>The point at a share (0..1) of the way along a line.</summary>
    public static Point At(IReadOnlyList<Point> p, double share)
    {
        double total = Length(p), want = Math.Clamp(share, 0, 1) * total, run = 0;
        for (int i = 1; i < p.Count; i++)
        {
            double d = Distance(p[i - 1], p[i]);
            if (run + d >= want && d > 0) { double f = (want - run) / d; return new Point(p[i - 1].X + (p[i].X - p[i - 1].X) * f, p[i - 1].Y + (p[i].Y - p[i - 1].Y) * f); }
            run += d;
        }
        return p.Count > 0 ? p[^1] : new Point();
    }

    /// <summary>The part of a line between two shares (0..1) of its length.</summary>
    public static List<Point> Part(IReadOnlyList<Point> p, double from, double to)
    {
        var result = new List<Point>();
        if (p.Count < 2 || to <= from) return result;
        double total = Length(p), a = from * total, b = to * total, run = 0;
        result.Add(At(p, from));
        for (int i = 1; i < p.Count; i++)
        {
            run += Distance(p[i - 1], p[i]);
            if (run > a && run < b) result.Add(p[i]);
        }
        result.Add(At(p, to));
        return result;
    }

    /// <summary>A glass tube along a line: the glass, the dark inside, the liquid up to <paramref name="fill"/> of its
    /// length and light running along the liquid.</summary>
    public static void PathTube(DrawingContext c, IReadOnlyList<Point> p, double width, Color colour, double fill, double phase, bool closed = false, int lights = 4)
    {
        var g = Line(p, closed);
        c.DrawGeometry(null, Round(W(95), width), g);
        c.DrawGeometry(null, Round(BlackDraw.B(Core), Math.Max(1, width - 2.4)), g);
        fill = Math.Clamp(fill, 0, 1);
        if (fill > .005)
        {
            var part = Part(p, 0, fill);
            c.DrawGeometry(null, Round(BlackDraw.B(colour), Math.Max(1, width - 5)), Line(part));
            c.DrawGeometry(null, Round(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(colour, .5), .6)), Math.Max(.8, (width - 5) * .3)), Line(part));
            for (int k = 0; k < lights; k++)
            {
                double s = ((phase * .08 + k / (double)lights) % 1) * fill;
                c.DrawEllipse(W(190), null, At(p, s), Math.Max(1, width * .2), Math.Max(1, width * .2));
            }
        }
    }

    /// <summary>Light running round a closed line (or along an open one): <paramref name="count"/> short pieces of liquid.</summary>
    public static void Flow(DrawingContext c, IReadOnlyList<Point> p, double width, Color colour, double phase, int count, double piece)
    {
        var pen = Round(BlackDraw.B(colour), Math.Max(1, width - 5));
        for (int k = 0; k < count; k++)
        {
            double s = (phase * .05 + k / (double)count) % 1;
            double e = s + piece;
            if (e <= 1) c.DrawGeometry(null, pen, Line(Part(p, s, e)));
            else { c.DrawGeometry(null, pen, Line(Part(p, s, 1))); c.DrawGeometry(null, pen, Line(Part(p, 0, e - 1))); }
        }
    }

    public static void Glass(DrawingContext c, Geometry g, double shine = 1)
    {
        c.DrawGeometry(W(14), new Pen(W((byte)(110 * shine)), 1.2), g);
    }
}

/// <summary>The common base: a glass capsule with a waving liquid and highlights.</summary>
public abstract class ArtTubeBase : ArtMotion
{
    protected ArtTubeBase(Color colour, int seed, int bubbles = 6) : base(colour, seed, bubbles) { }

    /// <summary>A capsule in <paramref name="r"/> filled to <paramref name="level"/> (0..1).</summary>
    protected void Capsule(DrawingContext c, Rect r, double level, double radius, double amplitude, Color? colour = null)
    {
        var glass = new RectangleGeometry(r, radius, radius);
        c.DrawGeometry(TubeKit.W(14), null, glass);
        var inner = new RectangleGeometry(r.Deflate(2.5), Math.Max(0, radius - 2.5), Math.Max(0, radius - 2.5));
        double top = r.Bottom - 2.5 - (r.Height - 5) * Math.Clamp(level, .02, .98);
        Liquid(c, inner, r.Deflate(2.5), top, r.Bottom - 2.5, colour ?? Color, amplitude);
        c.DrawGeometry(null, new Pen(TubeKit.W(115), 1.2), glass);
        double sw = Math.Max(1.5, r.Width * .1);
        c.DrawRectangle(TubeKit.W(120), null, new Rect(r.X + r.Width * .18, r.Y + radius * .8, sw, Math.Max(0, r.Height - radius * 1.8)), sw / 2, sw / 2);
        c.DrawRectangle(TubeKit.W(55), null, new Rect(r.X + r.Width * .72, r.Y + radius, Math.Max(1, r.Width * .05), r.Height * .35), 1, 1);
    }
}

/// <summary>Aurora Tubes: a thick clear tube with a bright rim; colour blobs drift behind it (the layout).</summary>
public sealed class ArtAuroraTube : ArtTubeBase
{
    public ArtAuroraTube(Color colour, int seed) : base(colour, seed) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        var r = new Rect(3, 3, w - 6, h - 6);
        Capsule(c, r, Level, r.Width / 2, Math.Min(3, w * .05));
        c.DrawGeometry(null, new Pen(TubeKit.W(130), 2.4), new RectangleGeometry(r.Inflate(2.2), r.Width / 2 + 2.2, r.Width / 2 + 2.2));
    }
}

/// <summary>Test Tube Rack: a corked test tube in a wooden rack, mirrored in the glossy table.</summary>
public sealed class ArtRackTube : ArtTubeBase
{
    public ArtRackTube(Color colour, int seed) : base(colour, seed) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 40) return;
        double table = h * .8, tw = Math.Min(w * .55, 34), x = (w - tw) / 2, cork = Math.Max(5, tw * .35);
        var r = new Rect(x, cork + 2, tw, table - cork - 4);
        // The mirror image below the table.
        using (c.PushOpacity(.18))
        using (c.PushTransform(Matrix.CreateScale(1, -1) * Matrix.CreateTranslation(0, table * 2)))
            Capsule(c, r, Level, tw / 2, 0);
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(40, 0, 0, 0)), null, new Rect(0, table, w, h - table));
        c.DrawLine(new Pen(TubeKit.W(30), 1), new Point(0, table), new Point(w, table));
        Capsule(c, r, Level, tw / 2, Math.Min(2.5, tw * .07));
        c.DrawRectangle(BlackDraw.V(Color.Parse("#C08A4A"), Color.Parse("#7A522A")), null, new Rect(x - 2, 0, tw + 4, cork + 3), 3, 3);
        // The rack: a bar across and two legs.
        double bar = table * .55;
        c.DrawRectangle(BlackDraw.V(Color.Parse("#5A402A"), Color.Parse("#3A2A1A")), null, new Rect(0, bar, w, Math.Max(4, h * .04)), 2, 2);
        c.DrawRectangle(BlackDraw.B(Color.Parse("#2A1D10")), null, new Rect(1, bar, 3, table - bar));
        c.DrawRectangle(BlackDraw.B(Color.Parse("#2A1D10")), null, new Rect(w - 4, bar, 3, table - bar));
    }
}

/// <summary>Prism Tubes: the tube's edges split into red and cyan, stripes behind it bend; the split breathes with the load.</summary>
public sealed class ArtPrismTube : ArtTubeBase
{
    public ArtPrismTube(Color colour, int seed) : base(colour, seed) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        var r = new Rect(4, 3, w - 8, h - 6);
        using (c.PushGeometryClip(new RectangleGeometry(r, r.Width / 2, r.Width / 2)))
            for (double y = -w; y < h + w; y += 14)
            {
                double y0 = y + (Phase * 4) % 14;
                c.DrawLine(new Pen(TubeKit.W(18), 4), new Point(r.X, y0), new Point(r.Right, y0 + w * .2));
            }
        double split = 1.2 + 1.6 * Activity + .6 * Math.Sin(Phase);
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(170, 255, 42, 90)), 1.6), new RectangleGeometry(r.Translate(new Vector(-split, 0)), r.Width / 2, r.Width / 2));
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(170, 42, 216, 255)), 1.6), new RectangleGeometry(r.Translate(new Vector(split, 0)), r.Width / 2, r.Width / 2));
        Capsule(c, r, Level, r.Width / 2, Math.Min(3, w * .05));
    }
}

/// <summary>U-Tube Manometer: the liquid stands in both arms of a U; the higher the reading, the higher the right arm.</summary>
public sealed class ArtManometer : ArtMotion
{
    public ArtManometer(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 40) return;
        double tw = Math.Max(6, w * .14), gap = w - tw - w * .22, x0 = w * .06 + tw / 2, x1 = x0 + gap, top = tw / 2 + 1, bend = h - gap / 2 - tw / 2 - 1;
        var path = new List<Point> { new(x0, top) };
        for (int i = 0; i <= 24; i++) { double a = Math.PI - Math.PI * i / 24; path.Add(new Point((x0 + x1) / 2 + Math.Cos(a) * gap / 2, bend + Math.Sin(a) * gap / 2)); }
        path.Add(new Point(x1, top));
        double arm = bend - top, swing = Math.Sin(Phase * 1.3) * arm * .03 * (.4 + Activity);
        double diff = (Level - .5) * arm * .9 + swing, mid = top + arm * .5;
        double left = mid + diff / 2, right = mid - diff / 2;
        // The glass, the dark inside, the liquid from the left surface down round the bend up to the right surface.
        var g = TubeKit.Line(path);
        c.DrawGeometry(null, TubeKit.Round(TubeKit.W(95), tw), g);
        c.DrawGeometry(null, TubeKit.Round(BlackDraw.B(TubeKit.Core), tw - 2.4), g);
        var liquid = new List<Point> { new(x0, left) };
        liquid.AddRange(path.Skip(1).Take(path.Count - 2));
        liquid.Add(new Point(x1, right));
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color), tw - 5), TubeKit.Line(liquid));
        c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .5), .55)), Math.Max(1, tw * .22)), TubeKit.Line(liquid.Select(p => new Point(p.X - tw * .15, p.Y)).ToList()));
        c.DrawEllipse(TubeKit.W(170), null, new Point(x0, left), (tw - 5) / 2, 1.6);
        c.DrawEllipse(TubeKit.W(170), null, new Point(x1, right), (tw - 5) / 2, 1.6);
        // Shine and the scale.
        c.DrawLine(new Pen(TubeKit.W(110), 1.6), new Point(x0 - tw * .22, top + 4), new Point(x0 - tw * .22, bend));
        c.DrawLine(new Pen(TubeKit.W(110), 1.6), new Point(x1 - tw * .22, top + 4), new Point(x1 - tw * .22, bend));
        var tick = new Pen(BlackDraw.B(Color.Parse("#8B97A8")), 1);
        for (int k = 0; k <= 8; k++) { double y = top + 6 + (arm - 8) * k / 8; c.DrawLine(tick, new Point(x1 + tw / 2 + 3, y), new Point(x1 + tw / 2 + (k % 2 == 0 ? 9 : 6), y)); }
    }
}

/// <summary>Erlenmeyer Flasks: a flask with a fizzing liquid; bubbles climb and leave through the neck (more with the load).</summary>
public sealed class ArtFlask : ArtMotion
{
    public ArtFlask(Color colour, int seed) : base(colour, seed, 10) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 30) return;
        double cx = w / 2, neck = w * .16, top = h * .16, shoulder = top + h * .25, bottom = h - 2, half = w / 2 - 2;
        var flask = new StreamGeometry();
        using (var s = flask.Open())
        {
            s.BeginFigure(new Point(cx - neck, top), true); s.LineTo(new Point(cx - neck, shoulder));
            s.LineTo(new Point(cx - half, bottom - 6)); s.QuadraticBezierTo(new Point(cx - half, bottom), new Point(cx - half + 6, bottom));
            s.LineTo(new Point(cx + half - 6, bottom)); s.QuadraticBezierTo(new Point(cx + half, bottom), new Point(cx + half, bottom - 6));
            s.LineTo(new Point(cx + neck, shoulder)); s.LineTo(new Point(cx + neck, top)); s.EndFigure(true);
        }
        c.DrawGeometry(TubeKit.W(14), null, flask);
        double surface = bottom - (bottom - shoulder) * Math.Clamp(Level, .04, 1) - (Level > .98 ? (shoulder - top) * .2 : 0);
        Liquid(c, flask, new Rect(cx - half, top, 2 * half, bottom - top), surface, bottom, Color, Math.Min(2.5, w * .03));
        // Bubbles leaving through the neck.
        for (int k = 0; k < 4; k++)
        {
            double t = (Phase * (.12 + .3 * Activity) + k * .25) % 1;
            if (k >= 1 + (int)(Activity * 3.5)) continue;
            c.DrawEllipse(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .4), 1 - t)), null, new Point(cx + Math.Sin(t * 9 + k) * neck * .4, top - t * top * .9), 1.6 + (1 - t) * 1.4, 1.6 + (1 - t) * 1.4);
        }
        c.DrawGeometry(null, new Pen(TubeKit.W(120), 1.3), flask);
        c.DrawLine(new Pen(TubeKit.W(110), 2.4, lineCap: PenLineCap.Round), new Point(cx - neck + 3, shoulder + 4), new Point(cx - half + 8, bottom - 10));
        c.DrawRectangle(TubeKit.W(60), null, new Rect(cx - neck - 2, top - 2, neck * 2 + 4, 3), 1.5, 1.5);
    }
}

/// <summary>Condenser Tubes: the value tube inside a glass jacket; coolant winds round it in a spiral that turns with the load.</summary>
public sealed class ArtCondenser : ArtTubeBase
{
    public ArtCondenser(Color colour, int seed) : base(colour, seed, 4) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 40) return;
        double jw = w * .72, jx = (w - jw) / 2, top = h * .06, bottom = h * .94, cx = w / 2;
        var jacket = new RectangleGeometry(new Rect(jx, top, jw, bottom - top), 10, 10);
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(16, 122, 216, 255)), new Pen(BlackDraw.B(Color.FromArgb(90, 154, 224, 255)), 1), jacket);
        var coolant = Color.Parse("#7AD8FF");
        var back = new List<Point>(); var front = new List<Point>();
        for (double y = top + 6; y < bottom - 6; y += 2)
        {
            double a = (y - top) / 7 + Phase * (.6 + 1.6 * Activity);
            var p = new Point(cx + Math.Sin(a) * jw * .36, y);
            (Math.Cos(a) > 0 ? front : back).Add(p);
        }
        foreach (var p in back) c.DrawEllipse(BlackDraw.B(BlackDraw.A(coolant, .3)), null, p, 1.6, 1.6);
        Capsule(c, new Rect(cx - w * .11, 0, w * .22, h), Level, w * .11, 1.2);
        foreach (var p in front) c.DrawEllipse(BlackDraw.B(BlackDraw.A(coolant, .75)), null, p, 1.8, 1.8);
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(60, 154, 224, 255)), null, new Rect(jx + jw, top + 12, w - jx - jw, 6));
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(60, 154, 224, 255)), null, new Rect(0, bottom - 18, jx, 6));
    }
}

/// <summary>Jelly Tubes: a soft jelly fills the tube; its surface wobbles, more when the load moves and when it changes.</summary>
public sealed class ArtJellyTube : ArtTubeBase
{
    public ArtJellyTube(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        var r = new Rect(3, 3, w - 6, h - 6);
        double jiggle = Math.Abs(Target - Level) * 40 + .4 + Activity;
        Capsule(c, r, Level, r.Width / 2, Math.Min(w * .18, 2 + 3 * jiggle));
        double top = r.Bottom - (r.Height - 5) * Math.Clamp(Level, .02, .98);
        c.DrawEllipse(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .6), .85)), null, new Point(w / 2 + w * .12, top - 8 - Math.Abs(Math.Sin(Phase * 2)) * 6), w * .08, w * .08);
        c.DrawEllipse(TubeKit.W(45), null, new Point(w / 2, top + 16), r.Width * .3, 6);
    }
}

/// <summary>Lying Capsules: a lying glass capsule on a glass table; the liquid fills from the left and its front sloshes.</summary>
public sealed class ArtLyingCapsule : ArtMotion
{
    public ArtLyingCapsule(Color colour, int seed) : base(colour, seed, 5) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 8) return;
        double ch = h * .78;
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(110, 0, 0, 0)), null, new Point(w / 2, ch + (h - ch) * .5), w * .45, (h - ch) * .5);
        var tube = new RectangleGeometry(new Rect(1, 1, w - 2, ch - 2), (ch - 2) / 2, (ch - 2) / 2);
        c.DrawGeometry(TubeKit.W(16), null, tube);
        double front = 1 + (w - 2) * Math.Clamp(Level, .03, 1);
        using (c.PushGeometryClip(tube))
        {
            var body = new StreamGeometry();
            using (var s = body.Open())
            {
                s.BeginFigure(new Point(0, 0), true);
                for (int i = 0; i <= 10; i++) s.LineTo(new Point(front + Math.Sin(Phase * 1.4 + i * .7) * Math.Min(5, ch * .22) * (.5 + Activity), ch * i / 10));
                s.LineTo(new Point(0, ch)); s.EndFigure(true);
            }
            c.DrawGeometry(BlackDraw.V(Iso3D.Lighter(Color, .3), Iso3D.Darker(Color, .4)), null, body);
            foreach (var b in Bubbles)
            {
                double x = 4 + (front - 8) * b.Y, y = ch * (.25 + .5 * b.X);
                if (x > 4 && x < front - 4) c.DrawEllipse(null, new Pen(TubeKit.W(150), 1), new Point(x, y), b.Radius * .8, b.Radius * .8);
            }
            c.DrawRectangle(TubeKit.W(30), null, new Rect(1, 1, w - 2, ch * .35));
        }
        c.DrawGeometry(null, new Pen(TubeKit.W(115), 1.2), tube);
        c.DrawLine(new Pen(TubeKit.W(120), 1.6, lineCap: PenLineCap.Round), new Point(ch * .6, ch * .22), new Point(w - ch * .6, ch * .22));
    }
}

/// <summary>Glass Syringes: the plunger stands at the reading; the scale is printed on the glass.</summary>
public sealed class ArtSyringe : ArtTubeBase
{
    public ArtSyringe(Color colour, int seed) : base(colour, seed, 3) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 12 || h < 40) return;
        double bw = Math.Min(w * .6, 30), x = (w - bw) / 2, top = h * .3, bottom = h * .88;
        var barrel = new Rect(x, top, bw, bottom - top);
        Capsule(c, barrel, Level, 4, 0);
        double py = barrel.Bottom - 2.5 - (barrel.Height - 5) * Math.Clamp(Level, .02, .98) - Math.Sin(Phase * 2) * 1.2 * Activity;
        var metal = BlackDraw.H(Color.Parse("#9AA6B6"), Color.Parse("#DDE3EA"));
        c.DrawRectangle(BlackDraw.B(Color.Parse("#2A2F38")), null, new Rect(x + 3, py - 5, bw - 6, 5));
        c.DrawRectangle(metal, null, new Rect(w / 2 - bw * .1, Math.Max(4, py - h * .3), bw * .2, Math.Max(2, py - 5 - Math.Max(4, py - h * .3))));
        c.DrawRectangle(metal, null, new Rect(x - 5, Math.Max(0, py - h * .3 - 4), bw + 10, 5), 2.5, 2.5);
        c.DrawRectangle(BlackDraw.B(Color.Parse("#8B97A8")), null, new Rect(x - 7, top, bw + 14, 4), 2, 2);
        c.DrawGeometry(BlackDraw.B(Color.Parse("#9AA6B6")), null, BlackDraw.Poly(new Point(w / 2 - 4, bottom), new Point(w / 2 + 4, bottom), new Point(w / 2 + 1, h), new Point(w / 2 - 1, h)));
        var tick = new Pen(TubeKit.W(130), 1);
        for (int k = 0; k < 7; k++) { double y = top + 8 + (bottom - top - 14) * k / 6; c.DrawLine(tick, new Point(x + bw - 6, y), new Point(x + bw - 1, y)); }
    }
}

/// <summary>Glass Organ: an organ pipe of glass; light rises in it to the reading and glows at the mouth.</summary>
public sealed class ArtOrganPipe : ArtTubeBase
{
    public ArtOrganPipe(Color colour, int seed) : base(colour, seed, 3) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 40) return;
        double pw = Math.Min(w * .7, 30), x = (w - pw) / 2, foot = h * .1;
        var r = new Rect(x, 4, pw, h - foot - 4);
        Capsule(c, r, Level, pw / 2, 1, Palette.Mix(Color, Colors.White, .1));
        c.DrawGeometry(BlackDraw.V(Color.Parse("#4A5060"), Color.Parse("#2A2F38")), null, BlackDraw.Poly(new Point(x, h - foot), new Point(x + pw, h - foot), new Point(w / 2 + 2, h), new Point(w / 2 - 2, h)));
        double sing = .5 + .5 * Math.Sin(Phase * 2.4);
        c.DrawEllipse(Iso3D.Glow(Color, .35 + .4 * Activity * sing), null, new Point(w / 2, r.Bottom - (r.Height - 5) * Level), pw * .9, pw * .4);
    }
}

/// <summary>Capillary Drops: a fine glass capillary; drops of liquid climb it, more and faster with the reading and the load.</summary>
public sealed class ArtCapillary : ArtMotion
{
    public ArtCapillary(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 6 || h < 30) return;
        double cw = Math.Max(5, Math.Min(w * .3, 11)), x = (w - cw) / 2, bottom = h - 8;
        var tube = new RectangleGeometry(new Rect(x, 1, cw, bottom - 1), cw / 2, cw / 2);
        c.DrawGeometry(TubeKit.W(14), new Pen(TubeKit.W(85), 1), tube);
        int drops = 3 + (int)Math.Round(Level * 9);
        using (c.PushGeometryClip(tube))
            for (int k = 0; k < drops; k++)
            {
                double speed = .05 + .08 * ((k * 37) % 11) / 11.0, len = cw * (1.1 + ((k * 13) % 7) / 4.0);
                double y = bottom - ((Phase * speed * (.5 + Activity) + k / (double)drops) % 1) * (bottom + len);
                c.DrawRectangle(BlackDraw.B(Color), null, new Rect(x + 2, y, cw - 4, len), (cw - 4) / 2, (cw - 4) / 2);
                c.DrawRectangle(TubeKit.W(150), null, new Rect(x + 2.6, y + 1, Math.Max(1, cw * .15), len - 3));
            }
        c.DrawRectangle(BlackDraw.B(Color.Parse("#2A2F38")), null, new Rect(w / 2 - cw * 1.3, bottom, cw * 2.6, 8), 3, 3);
        c.DrawEllipse(BlackDraw.B(Iso3D.Lighter(Color, .3)), null, new Point(w / 2, bottom + 4), 2.2, 2.2);
    }
}

/// <summary>Frosted Glow Tubes: a glowing core behind frosted glass; it rises to the reading and breathes.</summary>
public sealed class ArtFrostedGlow : ArtMotion
{
    public ArtFrostedGlow(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        var r = new Rect(3, 3, w - 6, h - 6);
        double core = Math.Max(3, w * .16), cx = w / 2, bottom = r.Bottom - 6, lit = bottom - (bottom - r.Y - 8) * Math.Clamp(Level, .03, 1);
        double breathe = .75 + .25 * Math.Sin(Phase * (1 + Activity));
        for (int k = 4; k >= 1; k--)
            c.DrawRectangle(BlackDraw.B(BlackDraw.A(Color, .1 * breathe)), null, new Rect(cx - core / 2 - k * 4, lit - k * 4, core + k * 8, bottom - lit + k * 6), core + k * 4, core + k * 4);
        c.DrawRectangle(TubeKit.W(18), null, new Rect(cx - core / 2, r.Y + 8, core, bottom - r.Y - 8), core / 2, core / 2);
        c.DrawRectangle(BlackDraw.B(Iso3D.Lighter(Color, .45)), null, new Rect(cx - core / 2, lit, core, bottom - lit), core / 2, core / 2);
        var glass = new RectangleGeometry(r, r.Width / 2, r.Width / 2);
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(24, 223, 232, 245)), new Pen(TubeKit.W(65), 1), glass);
        c.DrawRectangle(TubeKit.W(55), null, new Rect(r.X + r.Width * .15, r.Y + r.Width * .5, Math.Max(2, r.Width * .1), r.Height - r.Width * 1.2), 2, 2);
    }
}

/// <summary>Tube Maze: liquid runs through a winding tube (faster with the load) into a flask that fills to the reading.</summary>
public sealed class ArtTubeMaze : ArtMotion
{
    public ArtTubeMaze(Color colour, int seed) : base(colour, seed, 4) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 40) return;
        double tw = Math.Max(5, Math.Min(w, h) * .075), flaskW = w * .28, mazeW = w - flaskW - tw, rows = 4, rh = (h * .62) / rows;
        var path = new List<Point>();
        for (int k = 0; k < rows; k++)
        {
            double y = tw + k * rh;
            if (k % 2 == 0) { path.Add(new Point(tw, y)); path.Add(new Point(mazeW, y)); }
            else { path.Add(new Point(mazeW, y)); path.Add(new Point(tw, y)); }
        }
        double fx = w - flaskW / 2 - 2, lastY = path[^1].Y;
        path.Add(new Point(tw, lastY + rh)); path.Add(new Point(fx, lastY + rh)); path.Add(new Point(fx, h * .66));
        TubeKit.PathTube(c, path, tw, BlackDraw.A(Color, .3), 1, 0, lights: 0);
        TubeKit.Flow(c, path, tw, Color, Phase * (1 + 3 * Activity), 6, .06);
        // The flask at the end.
        var flask = new RectangleGeometry(new Rect(w - flaskW - 2, h * .64, flaskW, h * .36 - 2), flaskW * .3, flaskW * .3);
        c.DrawGeometry(TubeKit.W(14), null, flask);
        var box = new Rect(w - flaskW - 2, h * .64, flaskW, h * .36 - 2);
        Liquid(c, flask, box, box.Bottom - box.Height * Math.Clamp(Level, .04, .97), box.Bottom, Color, 1.5);
        c.DrawGeometry(null, new Pen(TubeKit.W(120), 1.2), flask);
    }
}

/// <summary>Tube Letters: the part's name written in glass tubes; the letters fill along their strokes to the reading and
/// light runs through them.</summary>
public sealed class ArtTubeLetters : ArtMotion
{
    // Strokes on a grid of 4 × 6 (x right, y down); each letter is one or more lines.
    private static readonly Dictionary<char, double[][]> font = new()
    {
        ['A'] = new[] { new double[] { 0, 6, 0, 0, 4, 0, 4, 6 }, new double[] { 0, 3, 4, 3 } },
        ['B'] = new[] { new double[] { 0, 0, 3, 0, 4, 1, 4, 2, 3, 3, 0, 3 }, new double[] { 0, 0, 0, 6, 3, 6, 4, 5, 4, 4, 3, 3 } },
        ['C'] = new[] { new double[] { 4, 0, 0, 0, 0, 6, 4, 6 } },
        ['D'] = new[] { new double[] { 0, 0, 3, 0, 4, 1, 4, 5, 3, 6, 0, 6, 0, 0 } },
        ['E'] = new[] { new double[] { 4, 0, 0, 0, 0, 6, 4, 6 }, new double[] { 0, 3, 3, 3 } },
        ['F'] = new[] { new double[] { 4, 0, 0, 0, 0, 6 }, new double[] { 0, 3, 3, 3 } },
        ['G'] = new[] { new double[] { 4, 0, 0, 0, 0, 6, 4, 6, 4, 3, 2, 3 } },
        ['H'] = new[] { new double[] { 0, 0, 0, 6 }, new double[] { 4, 0, 4, 6 }, new double[] { 0, 3, 4, 3 } },
        ['I'] = new[] { new double[] { 2, 0, 2, 6 }, new double[] { 1, 0, 3, 0 }, new double[] { 1, 6, 3, 6 } },
        ['J'] = new[] { new double[] { 4, 0, 4, 6, 0, 6, 0, 4 } },
        ['K'] = new[] { new double[] { 0, 0, 0, 6 }, new double[] { 4, 0, 0, 3, 4, 6 } },
        ['L'] = new[] { new double[] { 0, 0, 0, 6, 4, 6 } },
        ['M'] = new[] { new double[] { 0, 6, 0, 0, 2, 3, 4, 0, 4, 6 } },
        ['N'] = new[] { new double[] { 0, 6, 0, 0, 4, 6, 4, 0 } },
        ['O'] = new[] { new double[] { 0, 0, 4, 0, 4, 6, 0, 6, 0, 0 } },
        ['P'] = new[] { new double[] { 0, 6, 0, 0, 4, 0, 4, 3, 0, 3 } },
        ['Q'] = new[] { new double[] { 0, 0, 4, 0, 4, 6, 0, 6, 0, 0 }, new double[] { 2.5, 4.5, 4.5, 6.5 } },
        ['R'] = new[] { new double[] { 0, 6, 0, 0, 4, 0, 4, 3, 0, 3, 4, 6 } },
        ['S'] = new[] { new double[] { 4, 0, 0, 0, 0, 3, 4, 3, 4, 6, 0, 6 } },
        ['T'] = new[] { new double[] { 0, 0, 4, 0 }, new double[] { 2, 0, 2, 6 } },
        ['U'] = new[] { new double[] { 0, 0, 0, 6, 4, 6, 4, 0 } },
        ['V'] = new[] { new double[] { 0, 0, 2, 6, 4, 0 } },
        ['W'] = new[] { new double[] { 0, 0, 1, 6, 2, 3, 3, 6, 4, 0 } },
        ['X'] = new[] { new double[] { 0, 0, 4, 6 }, new double[] { 4, 0, 0, 6 } },
        ['Y'] = new[] { new double[] { 0, 0, 2, 3, 4, 0 }, new double[] { 2, 3, 2, 6 } },
        ['Z'] = new[] { new double[] { 0, 0, 4, 0, 0, 6, 4, 6 } },
        ['0'] = new[] { new double[] { 0, 0, 4, 0, 4, 6, 0, 6, 0, 0 } },
        ['1'] = new[] { new double[] { 1, 1, 2, 0, 2, 6 } },
        ['2'] = new[] { new double[] { 0, 0, 4, 0, 4, 3, 0, 3, 0, 6, 4, 6 } },
        ['3'] = new[] { new double[] { 0, 0, 4, 0, 4, 6, 0, 6 }, new double[] { 1, 3, 4, 3 } },
        [':'] = new[] { new double[] { 2, 1.6, 2, 2 }, new double[] { 2, 4.6, 2, 5 } },
        ['.'] = new[] { new double[] { 2, 5.6, 2, 6 } },
    };

    private readonly string text;
    public ArtTubeLetters(Color colour, int seed, string text) : base(colour, seed, 0)
    {
        this.text = new string((text ?? "").ToUpperInvariant().Where(ch => ch != ' ').Take(4).ToArray());
        if (this.text.Length == 0) this.text = "O";
    }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 16) return;
        int n = text.Length;
        double cell = Math.Min(w / (n * 5.2), h / 7.4), tw = Math.Max(3, cell * .9), ox = (w - cell * (n * 5 - 1)) / 2, oy = (h - cell * 6) / 2;
        var strokes = new List<List<Point>>();
        for (int i = 0; i < n; i++)
        {
            if (!font.TryGetValue(text[i], out var letter)) letter = font['O'];
            foreach (var s in letter)
            {
                var line = new List<Point>();
                for (int k = 0; k + 1 < s.Length; k += 2) line.Add(new Point(ox + (i * 5 + s[k]) * cell, oy + s[k + 1] * cell));
                strokes.Add(line);
            }
        }
        // The fill runs through all strokes one after the other.
        double total = strokes.Sum(TubeKit.Length), want = total * Math.Clamp(Level, 0, 1), run = 0;
        foreach (var s in strokes)
        {
            double len = TubeKit.Length(s), share = len > 0 ? Math.Clamp((want - run) / len, 0, 1) : 0;
            TubeKit.PathTube(c, s, tw, Color, share, Phase * (1 + 2 * Activity) + run * .01, lights: share > 0 ? 2 : 0);
            run += len;
        }
    }
}

/// <summary>Helix Tubes: two glass tubes twisted like a helix; it turns (faster with the load) and fills from below.</summary>
public sealed class ArtHelixTubes : ArtMotion
{
    public ArtHelixTubes(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 40) return;
        double amp = w / 2 - 6, cx = w / 2, tw = Math.Max(4, w * .09), turn = Phase * (.5 + 1.5 * Activity);
        var a = new List<Point>(); var b = new List<Point>();
        for (double y = 4; y <= h - 4; y += 2) { double t = y / (h / 3.2) * Math.PI + turn; a.Add(new Point(cx + Math.Sin(t) * amp, y)); b.Add(new Point(cx - Math.Sin(t) * amp, y)); }
        for (int k = 0; k < a.Count; k += 6) c.DrawLine(new Pen(TubeKit.W(35), 2.4), a[k], b[k]);
        a.Reverse(); b.Reverse();
        TubeKit.PathTube(c, a, tw, Color, Level, Phase, lights: 2);
        TubeKit.PathTube(c, b, tw, Iso3D.Lighter(Color, .4), Level, Phase + 3, lights: 2);
    }
}

/// <summary>Heart Tube: a heart of glass tube that beats (faster with the load) and fills along its line to the reading.</summary>
public sealed class ArtHeartTube : ArtMotion
{
    public ArtHeartTube(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 24) return;
        double beatT = (Phase * (.35 + .6 * Activity)) % 1, beat = beatT < .12 ? Math.Sin(beatT / .12 * Math.PI) : beatT is > .2 and < .3 ? .6 * Math.Sin((beatT - .2) / .1 * Math.PI) : 0;
        double s = Math.Min(w, h) / 2 - 5, scale = s * (1 + .05 * beat), cx = w / 2, cy = h / 2 + s * .08;
        var p = new List<Point>();
        for (int i = 0; i <= 120; i++)
        {
            double t = Math.PI + Math.PI * 2 * i / 120;
            double x = 16 * Math.Pow(Math.Sin(t), 3), y = 13 * Math.Cos(t) - 5 * Math.Cos(2 * t) - 2 * Math.Cos(3 * t) - Math.Cos(4 * t);
            p.Add(new Point(cx + x / 17 * scale, cy - y / 17 * scale));
        }
        c.DrawEllipse(Iso3D.Glow(Color, .25 + .45 * beat), null, new Point(cx, cy), scale * 1.1, scale);
        TubeKit.PathTube(c, p, Math.Max(5, s * .16), Color, Level, Phase * 2, lights: 3);
    }
}

/// <summary>Tube Atom: three glass orbits round a glowing core; liquid races round them (faster with the load); the core
/// grows with the reading.</summary>
public sealed class ArtTubeAtom : ArtMotion
{
    public ArtTubeAtom(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 24) return;
        double r = Math.Min(w, h) / 2 - 4, cx = w / 2, cy = h / 2, tw = Math.Max(4, r * .12);
        for (int k = 0; k < 3; k++)
        {
            double rot = k * Math.PI / 3 + Phase * .05;
            var orbit = new List<Point>();
            for (int i = 0; i <= 60; i++)
            {
                double t = Math.PI * 2 * i / 60, x = Math.Cos(t) * r, y = Math.Sin(t) * r * .34;
                orbit.Add(new Point(cx + x * Math.Cos(rot) - y * Math.Sin(rot), cy + x * Math.Sin(rot) + y * Math.Cos(rot)));
            }
            TubeKit.PathTube(c, orbit, tw, BlackDraw.A(Color, .25), 1, 0, true, 0);
            TubeKit.Flow(c, orbit, tw, Color, Phase * (2 + 5 * Activity) + k * 7, 2, .18);
        }
        double core = r * (.16 + .14 * Math.Clamp(Level, 0, 1));
        c.DrawEllipse(Iso3D.Glow(Color, .6), null, new Point(cx, cy), core * 2.2, core * 2.2);
        c.DrawEllipse(new RadialGradientBrush { GradientOrigin = new RelativePoint(.35, .3, RelativeUnit.Relative), GradientStops = { new(Colors.White, 0), new(Iso3D.Lighter(Color, .2), .4), new(Color, 1) } }, null, new Point(cx, cy), core, core);
    }
}

/// <summary>Glass Bamboo: bamboo canes of glass; segment by segment they fill to the reading and a leaf sways.</summary>
public sealed class ArtGlassBamboo : ArtTubeBase
{
    public ArtGlassBamboo(Color colour, int seed) : base(colour, seed, 2) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 12 || h < 40) return;
        double bw = Math.Min(w * .55, 30), x = (w - bw) / 2 - w * .08, seg = h / 4;
        for (int k = 0; k < 4; k++)
        {
            double top = h - (k + 1) * seg, fill = Math.Clamp(Level * 4 - k, 0, 1);
            Capsule(c, new Rect(x, top + 2, bw, seg - 3), fill, bw * .35, fill > 0 && fill < 1 ? 1.2 : 0);
            c.DrawRectangle(BlackDraw.B(Color.FromArgb(180, 154, 176, 138)), null, new Rect(x - 3, top + seg - 3, bw + 6, 4), 2, 2);
        }
        double sway = Math.Sin(Phase * (.8 + Activity)) * .25, lx = x + bw, ly = h * .22;
        using (c.PushTransform(Matrix.CreateRotation(-.7 + sway) * Matrix.CreateTranslation(lx + 6, ly)))
        {
            c.DrawEllipse(BlackDraw.B(Color.Parse("#4AC04A")), null, new Point(w * .12, 0), w * .14, Math.Max(2, w * .05));
            c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#2A8A2A")), 1), new Point(0, 0), new Point(w * .24, 0));
        }
    }
}

/// <summary>Tube Sun: glass rays round a glowing core; the liquid in each ray reaches out with the reading and flickers with the load.</summary>
public sealed class ArtTubeSun : ArtMotion
{
    public ArtTubeSun(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 24) return;
        double r = Math.Min(w, h) / 2 - 3, cx = w / 2, cy = h / 2, r0 = r * .34, tw = Math.Max(3.5, r * .11);
        for (int k = 0; k < 12; k++)
        {
            double a = k * Math.PI / 6 + Phase * .04, wave = 1 + .18 * Math.Sin(Phase * (1 + 2 * Activity) + k * 1.7) * (.4 + Activity);
            var ray = new List<Point> { new(cx + Math.Cos(a) * r0, cy + Math.Sin(a) * r0), new(cx + Math.Cos(a) * (r - tw / 2), cy + Math.Sin(a) * (r - tw / 2)) };
            var hue = Palette.Mix(Color, Iso3D.Lighter(Color, .5), (k % 3) / 3.0);
            TubeKit.PathTube(c, ray, tw, hue, Math.Clamp(Level * wave, .05, 1), 0, lights: 0);
        }
        c.DrawEllipse(Iso3D.Glow(Iso3D.Lighter(Color, .3), .9), null, new Point(cx, cy), r0 * 1.15, r0 * 1.15);
        c.DrawEllipse(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .6), .8)), null, new Point(cx, cy), r0 * .45, r0 * .45);
    }
}

/// <summary>Hex Crystal Tubes: a six-sided glass prism; the liquid with its lit top facet rises to the reading.</summary>
public sealed class ArtHexTube : ArtMotion
{
    public ArtHexTube(Color colour, int seed) : base(colour, seed, 4) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 12 || h < 40) return;
        double hw = Math.Min(w * .8, 44) / 2, cx = w / 2, cap = hw * .4, top = cap + 1, bottom = h - cap - 1;
        Point[] Ring(double y) => new[] { new Point(cx - hw, y), new Point(cx - hw / 2, y - cap), new Point(cx + hw / 2, y - cap), new Point(cx + hw, y), new Point(cx + hw / 2, y + cap), new Point(cx - hw / 2, y + cap) };
        var body = BlackDraw.Poly(new Point(cx - hw, top), new Point(cx - hw, bottom), new Point(cx - hw / 2, bottom + cap), new Point(cx + hw / 2, bottom + cap), new Point(cx + hw, bottom), new Point(cx + hw, top), new Point(cx + hw / 2, top - cap), new Point(cx - hw / 2, top - cap));
        c.DrawGeometry(TubeKit.W(14), new Pen(TubeKit.W(100), 1), body);
        double ly = bottom - (bottom - top) * Math.Clamp(Level, .03, 1) + Math.Sin(Phase) * 1.2;
        var fill = BlackDraw.Poly(new Point(cx - hw + 2, ly), new Point(cx - hw + 2, bottom), new Point(cx - hw / 2, bottom + cap - 2), new Point(cx + hw / 2, bottom + cap - 2), new Point(cx + hw - 2, bottom), new Point(cx + hw - 2, ly));
        c.DrawGeometry(BlackDraw.H(Iso3D.Darker(Color, .1), Iso3D.Darker(Color, .5)), null, fill);
        c.DrawRectangle(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .45), .45)), null, new Rect(cx - hw / 2, ly, hw, bottom + cap - 2 - ly));
        foreach (var b in Bubbles)
        {
            double y = bottom - b.Y * (bottom - ly);
            if (y > ly + 4) c.DrawEllipse(null, new Pen(TubeKit.W(140), 1), new Point(cx - hw * .7 + hw * 1.4 * b.X, y), b.Radius * .8, b.Radius * .8);
        }
        c.DrawGeometry(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .55), .85)), null, BlackDraw.Poly(Ring(ly)));
        var edge = new Pen(TubeKit.W(70), 1);
        c.DrawLine(edge, new Point(cx - hw / 2, top + cap), new Point(cx - hw / 2, bottom + cap));
        c.DrawLine(edge, new Point(cx + hw / 2, top + cap), new Point(cx + hw / 2, bottom + cap));
        c.DrawGeometry(null, edge, BlackDraw.Poly(Ring(top)));
    }
}

/// <summary>Tube Post: capsules shoot through a loop of glass tube; more capsules with the reading, faster with the load.</summary>
public sealed class ArtTubePost : ArtMotion
{
    public ArtTubePost(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 30) return;
        double tw = Math.Max(7, Math.Min(w, h) * .12), m = tw / 2 + 1, rr = Math.Min(w, h) * .22;
        var loop = new List<Point>();
        void Corner(double cx, double cy, double from) { for (int i = 0; i <= 8; i++) { double a = from + Math.PI / 2 * i / 8; loop.Add(new Point(cx + Math.Cos(a) * rr, cy + Math.Sin(a) * rr)); } }
        Corner(w - m - rr, m + rr, -Math.PI / 2); Corner(w - m - rr, h - m - rr, 0); Corner(m + rr, h - m - rr, Math.PI / 2); Corner(m + rr, m + rr, Math.PI);
        loop.Add(loop[0]);
        TubeKit.PathTube(c, loop, tw, Color, 0, 0, true, 0);
        int capsules = 1 + (int)Math.Round(Level * 5);
        for (int k = 0; k < capsules; k++)
        {
            double s = (Phase * (.03 + .1 * Activity) + k / (double)capsules) % 1;
            var a = TubeKit.At(loop, s); var b = TubeKit.At(loop, Math.Min(1, s + .045));
            var pen = new Pen(BlackDraw.B(k % 2 == 0 ? Color : Iso3D.Lighter(Color, .35)), tw - 4, lineCap: PenLineCap.Round);
            c.DrawLine(pen, a, b);
            c.DrawLine(new Pen(TubeKit.W(140), 1.2, lineCap: PenLineCap.Round), a, b);
        }
        c.DrawRectangle(BlackDraw.B(Color.Parse("#2A2F38")), null, new Rect(w * .3, h - m - tw * .9, w * .4, tw * 1.8), 3, 3);
    }
}

/// <summary>Wind Chimes: a glass tube hangs from its string and swings (more with the load); it is filled to the reading.</summary>
public sealed class ArtWindChime : ArtTubeBase
{
    public ArtWindChime(Color colour, int seed) : base(colour, seed, 3) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 12 || h < 40) return;
        double tw = Math.Min(w * .5, 26), angle = Math.Sin(Phase * 1.1) * (.03 + .1 * Activity), top = h * .1;
        c.DrawRectangle(BlackDraw.B(Color.Parse("#8A6A4A")), null, new Rect(0, 0, w, Math.Max(3, h * .025)), 2, 2);
        using (c.PushTransform(Matrix.CreateTranslation(-w / 2, 0) * Matrix.CreateRotation(angle) * Matrix.CreateTranslation(w / 2, 0)))
        {
            c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#C9D3DF")), 1), new Point(w / 2, 0), new Point(w / 2, top));
            Capsule(c, new Rect((w - tw) / 2, top, tw, h - top - 2), Level, tw / 2, 1.5 + 2 * Activity);
        }
    }
}

/// <summary>Drip Chambers: a bag empties into a drip chamber; drops fall faster with the load; the bag holds the reading.</summary>
public sealed class ArtDripChamber : ArtTubeBase
{
    public ArtDripChamber(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 50) return;
        double bw = w * .8, bx = (w - bw) / 2, bh = h * .38, cx = w / 2;
        var bag = new RectangleGeometry(new Rect(bx, 2, bw, bh), bw * .18, bw * .18);
        c.DrawGeometry(TubeKit.W(14), null, bag);
        Liquid(c, bag, new Rect(bx, 2, bw, bh), 2 + bh - bh * Math.Clamp(Level, .04, .96), 2 + bh, Color, 1.2);
        c.DrawGeometry(null, new Pen(TubeKit.W(115), 1.2), bag);
        double ct = bh + 10, cw = Math.Max(10, w * .3), chH = h * .34;
        var chamber = new Rect(cx - cw / 2, ct, cw, chH);
        c.DrawLine(new Pen(TubeKit.W(80), 3), new Point(cx, bh + 2), new Point(cx, ct));
        Capsule(c, chamber, .22, cw * .4, .8);
        for (int k = 0; k < 2; k++)
        {
            double t = (Phase * (.15 + .5 * Activity) + k * .5) % 1, y = ct + 4 + t * chH * .7;
            c.DrawEllipse(BlackDraw.B(Iso3D.Lighter(Color, .35)), null, new Point(cx, y), cw * .1, cw * .14);
        }
        var hose = new StreamGeometry();
        using (var s = hose.Open()) { s.BeginFigure(new Point(cx, ct + chH), false); s.CubicBezierTo(new Point(cx, h), new Point(cx + w * .3, h - 10), new Point(cx + w * .35, h)); s.EndFigure(false); }
        c.DrawGeometry(null, new Pen(TubeKit.W(80), 3), hose);
    }
}

/// <summary>Glitter Tubes: glitter swirls in the liquid; wild under load, sinking when idle.</summary>
public sealed class ArtGlitterTube : ArtTubeBase
{
    public ArtGlitterTube(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        var r = new Rect(3, 3, w - 6, h - 6);
        Capsule(c, r, Level, r.Width / 2, 1.2);
        double top = r.Bottom - (r.Height - 5) * Math.Clamp(Level, .02, .98), depth = r.Bottom - 4 - top;
        if (depth < 6) return;
        using (c.PushGeometryClip(new RectangleGeometry(r.Deflate(3), r.Width / 2 - 3, r.Width / 2 - 3)))
            for (int k = 0; k < 26; k++)
            {
                double u = ((k * 0.618) % 1), v = ((k * 0.381 + .2) % 1);
                double settle = 1 - Activity * .9, swirl = Phase * (.2 + .9 * Activity) + k;
                double y = top + depth * Math.Clamp(v * (1 - settle * .6) + settle * .6 + Math.Sin(swirl) * .12 * Activity, 0, 1);
                double x = r.X + 4 + (r.Width - 8) * ((u + Math.Sin(swirl * .7) * .2 * Activity + 1) % 1);
                byte a = (byte)(120 + 135 * Math.Abs(Math.Sin(swirl * 1.7)));
                double s = 1.2 + (k % 3) * .4;
                c.DrawGeometry(BlackDraw.B(Color.FromArgb(a, 255, 255, 255)), null, BlackDraw.Poly(new Point(x, y - s), new Point(x + s, y), new Point(x, y + s), new Point(x - s, y)));
            }
    }
}

/// <summary>Infinity Tube: liquid circles without end in a glass tube shaped like ∞; more liquid with the reading, faster with the load.</summary>
public sealed class ArtInfinityTube : ArtMotion
{
    public ArtInfinityTube(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 16) return;
        double a = w / 2 - 6, cx = w / 2, cy = h / 2, tw = Math.Max(4, Math.Min(h * .14, w * .07));
        var p = new List<Point>();
        for (int i = 0; i <= 120; i++)
        {
            double t = Math.PI * 2 * i / 120, d = 1 + Math.Sin(t) * Math.Sin(t);
            p.Add(new Point(cx + a * Math.Cos(t) / d, cy + Math.Min(a, h * .95) * Math.Sin(t) * Math.Cos(t) / d * 1.25));
        }
        c.DrawEllipse(Iso3D.Glow(Color, .25), null, new Point(cx, cy), a, h * .45);
        TubeKit.PathTube(c, p, tw, Color, 0, 0, true, 0);
        int pieces = 3;
        TubeKit.Flow(c, p, tw, Color, Phase * (1.5 + 5 * Activity), pieces, Math.Clamp(Level, .04, .95) / pieces);
        TubeKit.Flow(c, p, tw - 2, Iso3D.Lighter(Color, .4), Phase * (1.5 + 5 * Activity), pieces, Math.Clamp(Level, .04, .95) / pieces * .3);
    }
}

/// <summary>Pulse Line Tubes: the line of a heartbeat made of glass tube; the beat runs through it (faster with the load) and
/// its spike grows with the reading.</summary>
public sealed class ArtPulseTube : ArtMotion
{
    public ArtPulseTube(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 12) return;
        double mid = h * .62, spike = (h * .5) * (.35 + .65 * Math.Clamp(Level, 0, 1)), tw = Math.Max(3, Math.Min(h * .18, 8));
        double[] xs = { 0, .32, .36, .4, .44, .48, .53, .58, .66, .7, .74, 1 };
        double[] ys = { 0, 0, -.25, 0, 0, -1, .65, 0, 0, -.3, 0, 0 };
        var p = xs.Select((x, i) => new Point(2 + (w - 4) * x, mid + ys[i] * spike)).ToList();
        TubeKit.PathTube(c, p, tw, BlackDraw.A(Color, .25), 1, 0, lights: 0);
        double head = (Phase * (.1 + .25 * Activity)) % 1, tail = Math.Max(0, head - .35);
        c.DrawGeometry(null, TubeKit.Round(BlackDraw.B(Color), Math.Max(1, tw - 4)), TubeKit.Line(TubeKit.Part(p, tail, head)));
        var at = TubeKit.At(p, head);
        c.DrawEllipse(Iso3D.Glow(Color, .9), null, at, tw * 2, tw * 2);
        c.DrawEllipse(BlackDraw.B(Colors.White), null, at, tw * .4, tw * .4);
    }
}

/// <summary>Glass Bricks: glass bricks stack up to the reading; a new brick drops on and wobbles.</summary>
public sealed class ArtGlassBricks : ArtMotion
{
    private int shown = -1;
    private double drop;
    public ArtGlassBricks(Color colour, int seed) : base(colour, seed, 0) { }
    protected override void Move(double dt) => drop = Math.Max(0, drop - dt * 3);

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 12 || h < 40) return;
        int n = (int)Math.Round(Math.Clamp(Level, 0, 1) * 10);
        if (shown >= 0 && n > shown) drop = 1;
        shown = n;
        double bh = (h - 2) / 10, bw = Math.Min(w - 4, 52), x = (w - bw) / 2;
        for (int k = 0; k < 10; k++)
        {
            bool on = k < n; double y = h - 1 - (k + 1) * bh;
            double dx = 0, dy = 0;
            if (on && k == n - 1) { dy = -drop * drop * bh * 2; dx = Math.Sin(Phase * 9) * drop * 2 + Math.Sin(Phase * 2) * .6 * Activity; }
            var r = new Rect(x + dx, y + dy + 1, bw, bh - 2);
            c.DrawRectangle(on ? BlackDraw.V(Iso3D.Lighter(Color, .15), Iso3D.Darker(Color, .25)) : TubeKit.W(12), new Pen(TubeKit.W(80), 1), r, 3, 3);
            if (on) c.DrawRectangle(TubeKit.W(100), null, new Rect(r.X + 3, r.Y + 2, r.Width - 6, Math.Max(1, r.Height * .2)), 1, 1);
        }
    }
}

/// <summary>Glass Pipeline: coolant runs through a glass pipe with flanges (faster with the load); a gauge shows the reading.</summary>
public sealed class ArtGlassPipeline : ArtMotion
{
    public ArtGlassPipeline(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 12) return;
        double pipe = Math.Min(h * .5, 18), y = h - pipe / 2 - 2, gr = Math.Min(h - pipe - 4, 16) / 2;
        var tube = new RectangleGeometry(new Rect(0, y - pipe / 2, w, pipe), pipe / 2, pipe / 2);
        c.DrawGeometry(TubeKit.W(14), new Pen(TubeKit.W(95), 1), tube);
        using (c.PushGeometryClip(tube))
        {
            double seg = pipe * 1.4, gap = pipe * .4, step = seg + gap, off = (Phase * pipe * (1 + 4 * Activity)) % step;
            for (double x = -step + off; x < w; x += step) c.DrawRectangle(BlackDraw.V(Iso3D.Lighter(Color, .2), Iso3D.Darker(Color, .3)), null, new Rect(x, y - pipe / 2 + 2.5, seg, pipe - 5), 2, 2);
            c.DrawRectangle(TubeKit.W(40), null, new Rect(0, y - pipe / 2 + 1, w, pipe * .25));
        }
        foreach (double fx in new[] { .12, .5, .88 }) c.DrawRectangle(BlackDraw.B(Color.Parse("#5A6474")), null, new Rect(w * fx - 3, y - pipe / 2 - 3, 6, pipe + 6), 1.5, 1.5);
        if (gr >= 4)
        {
            var gc = new Point(w * .31, gr + 1);
            c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#5A6474")), 3), new Point(gc.X, gc.Y + gr), new Point(gc.X, y - pipe / 2));
            c.DrawEllipse(BlackDraw.B(Color.Parse("#DDE3EA")), new Pen(BlackDraw.B(Color.Parse("#2A313C")), 1.5), gc, gr, gr);
            c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#D0342C")), 1.4), gc, BlackDraw.Polar(gc, gr * .8, Math.PI * (.8 + 1.4 * Level) + Math.Sin(Phase * 4) * .04 * Activity));
            var wheel = new Point(w * .69, gr + 1);
            c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#5A6474")), 3), new Point(wheel.X, wheel.Y + gr * .7), new Point(wheel.X, y - pipe / 2));
            c.DrawEllipse(null, new Pen(BlackDraw.B(Color.Parse("#D0342C")), 2.5), wheel, gr * .7, gr * .7);
        }
    }
}

/// <summary>Distillation Column: a glass column with trays; tray by tray it fills to the reading and bubbles rise through
/// the filled trays.</summary>
public sealed class ArtDistillation : ArtMotion
{
    public ArtDistillation(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 50) return;
        double cw = Math.Min(w * .8, 64), x = (w - cw) / 2, top = 6, bottom = h - 2, trays = 6, step = (bottom - top - 8) / trays;
        var column = new RectangleGeometry(new Rect(x, top, cw, bottom - top), 12, 12);
        c.DrawGeometry(TubeKit.W(14), null, column);
        double full = Math.Clamp(Level, 0, 1) * trays;
        using (c.PushGeometryClip(column))
            for (int k = 0; k < trays; k++)
            {
                double y = bottom - 8 - k * step, f = Math.Clamp(full - k, 0, 1);
                c.DrawRectangle(BlackDraw.B(Color.FromArgb(150, 139, 151, 168)), null, new Rect(x + 3, y, cw - 6, 3));
                if (f <= 0) continue;
                double lh = step * .4 * f;
                c.DrawRectangle(BlackDraw.V(Iso3D.Lighter(Color, .15), Iso3D.Darker(Color, .3)), null, new Rect(x + 4, y - lh, cw - 8, lh));
                for (int b = 0; b < 3; b++)
                {
                    double t = (Phase * (.3 + .6 * Activity) + b / 3.0 + k * .17) % 1;
                    c.DrawEllipse(null, new Pen(TubeKit.W(150), 1), new Point(x + cw * (.25 + .25 * b), y - lh - t * step * .5), 1.6, 1.6);
                }
            }
        c.DrawGeometry(null, new Pen(TubeKit.W(115), 1.2), column);
        c.DrawRectangle(TubeKit.W(60), null, new Rect(x + cw * .18, top + 12, Math.Max(2, cw * .06), bottom - top - 28), 2, 2);
        if (full >= trays - .01)
            for (int k = 0; k < 3; k++) { double t = (Phase * .2 + k / 3.0) % 1; c.DrawEllipse(BlackDraw.B(Color.FromArgb((byte)(120 * (1 - t)), 255, 255, 255)), null, new Point(w / 2 + Math.Sin(t * 6) * 4, top - t * 6), 3 + t * 4, 2 + t * 2); }
    }
}

/// <summary>Ringed Planets: a glass planet filled to the reading; a glass ring tube circles it and liquid runs round the ring
/// (faster with the load).</summary>
public sealed class ArtRingedPlanet : ArtMotion
{
    public ArtRingedPlanet(Color colour, int seed) : base(colour, seed, 5) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 24) return;
        double rx = w / 2 - 5, ry = Math.Min(rx * .3, h * .2), r = Math.Min(rx * .55, h / 2 - 3), cx = w / 2, cy = h / 2, tw = Math.Max(4, rx * .1);
        // The back half of the ring (above the planet's centre), the planet, then the front half.
        var back = new List<Point>(); var front = new List<Point>();
        for (int i = 0; i <= 40; i++) { double t = Math.PI + Math.PI * i / 40; back.Add(new Point(cx + Math.Cos(t) * rx, cy + Math.Sin(t) * ry)); }
        for (int i = 0; i <= 40; i++) { double t = Math.PI * i / 40; front.Add(new Point(cx + Math.Cos(t) * rx, cy + Math.Sin(t) * ry)); }
        double speed = Phase * (1 + 4 * Activity);
        TubeKit.PathTube(c, back, tw, Color, 0, 0, lights: 0);
        TubeKit.Flow(c, back, tw, Color, speed, 2, .22);
        var ball = new EllipseGeometry(new Rect(cx - r, cy - r, 2 * r, 2 * r));
        c.DrawGeometry(BlackDraw.B(Iso3D.Darker(Color, .75)), null, ball);
        Liquid(c, ball, new Rect(cx - r, cy - r, 2 * r, 2 * r), cy + r - 2 * r * Math.Clamp(Level, .04, .96), cy + r, Color, Math.Min(3, r * .08));
        c.DrawGeometry(Iso3D.Shine, new Pen(TubeKit.W(100), 1.2), ball);
        TubeKit.PathTube(c, front, tw, Color, 0, 0, lights: 0);
        TubeKit.Flow(c, front, tw, Color, speed + 10, 2, .22);
        c.DrawGeometry(null, new Pen(TubeKit.W(110), 1.2), TubeKit.Line(front.Select(p => new Point(p.X, p.Y - tw * .3)).ToList()));
    }
}
