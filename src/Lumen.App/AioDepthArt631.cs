using Avalonia;
using Avalonia.Media;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the drawings of the twelve "3D &amp; modern" designs chosen from the drafts 31–42: Orb Podium, Industrial Tanks,
/// Glass Cards, Liquid Chrome, Neon Columns, Aquarium Cube, Lava Columns, Glass Rings, Holo Grid Bars, Soft Clay,
/// Glass Batteries and Floating Chip. Like every drawing of the glass designs they carry no numbers; the values are bound
/// to their sensors beside them. Level glides to the reading; Phase and Activity move them (Motion).
/// </summary>
internal static class Iso3D
{
    /// <summary>Isometric projection: x to the right-down, y to the left-down, z up.</summary>
    public static Point Iso(double ox, double oy, double x, double y, double z) => new(ox + (x - y) * .866, oy + (x + y) * .5 - z);
    public static Color Lighter(Color c, double t) => Palette.Mix(c, Colors.White, t);
    public static Color Darker(Color c, double t) => Palette.Mix(c, Colors.Black, t);
    public static IBrush Glow(Color c, double a) => new RadialGradientBrush { GradientStops = { new(BlackDraw.A(c, a), 0), new(BlackDraw.A(c, 0), 1) } };
    public static IBrush Shine => new RadialGradientBrush
    {
        GradientOrigin = new RelativePoint(.32, .25, RelativeUnit.Relative), Center = new RelativePoint(.32, .25, RelativeUnit.Relative),
        GradientStops = { new(Color.FromArgb(220, 255, 255, 255), 0), new(Color.FromArgb(40, 255, 255, 255), .25), new(Color.FromArgb(0, 255, 255, 255), .6) }
    };
}

/// <summary>Orb Podium: a glass sphere with a waving liquid stands on a round podium; its colour is mirrored in the floor.</summary>
public sealed class ArtOrbPodium : ArtMotion
{
    public ArtOrbPodium(Color colour, int seed) : base(colour, seed, 7) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 24) return;
        double podium = Math.Max(6, h * .1), r = Math.Min(w / 2 - 2, (h - podium * 1.6) / 2), cx = w / 2, cy = 1 + r, floor = cy + r + podium * .4;
        // The mirrored glow on the floor, the podium.
        c.DrawEllipse(Iso3D.Glow(Color, .4 + .25 * Activity), null, new Point(cx, floor + podium * .5), r * 1.05, podium * 1.1);
        c.DrawEllipse(BlackDraw.V(Color.Parse("#36404F"), Color.Parse("#141920")), new Pen(BlackDraw.B(Color.Parse("#4A5566")), 1), new Point(cx, floor), r * .82, podium * .55);
        c.DrawEllipse(BlackDraw.B(Color.Parse("#2A3240")), null, new Point(cx, floor - podium * .25), r * .78, podium * .42);
        var ball = new EllipseGeometry(new Rect(cx - r, cy - r, 2 * r, 2 * r));
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(18, 255, 255, 255)), null, ball);
        double top = cy + r - 2 * r * Math.Clamp(Level, .03, .97);
        var inner = new EllipseGeometry(new Rect(cx - r + 2.5, cy - r + 2.5, 2 * r - 5, 2 * r - 5));
        Liquid(c, inner, new Rect(cx - r, cy - r, 2 * r, 2 * r), top, cy + r, Color, Math.Min(4, r * .08));
        c.DrawGeometry(Iso3D.Shine, new Pen(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), 1.2), ball);
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(60, 255, 255, 255)), null, new Point(cx + r * .45, cy + r * .5), r * .12, r * .06);
    }
}

/// <summary>Industrial Tanks: a metal tank with a sight glass showing the level, rivets and a pressure gauge whose needle
/// trembles with the load.</summary>
public sealed class ArtIndustrialTank : ArtMotion
{
    public ArtIndustrialTank(Color colour, int seed) : base(colour, seed, 4) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 40) return;
        double ry = Math.Max(4, w * .13), x0 = 2, x1 = w - 2, top = ry + 1, bottom = h - ry - 1;
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(120, 0, 0, 0)), null, new Point(w / 2, bottom + ry * .6), w / 2, ry * .9);
        var shell = new StreamGeometry();
        using (var s = shell.Open())
        {
            s.BeginFigure(new Point(x0, top), true); s.LineTo(new Point(x0, bottom));
            s.ArcTo(new Point(x1, bottom), new Size((x1 - x0) / 2, ry), 0, false, SweepDirection.CounterClockwise);
            s.LineTo(new Point(x1, top)); s.EndFigure(true);
        }
        c.DrawGeometry(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops = { new(Color.Parse("#252B35"), 0), new(Color.Parse("#5E6878"), .3), new(Color.Parse("#3A424F"), .55), new(Color.Parse("#171B22"), 1) }
        }, new Pen(BlackDraw.B(Color.Parse("#5A6474")), 1), shell);
        // Bands and rivets.
        foreach (double t in new[] { .22, .78 })
        {
            double y = top + (bottom - top) * t;
            c.DrawRectangle(BlackDraw.B(Color.FromArgb(70, 0, 0, 0)), null, new Rect(x0, y - 2, x1 - x0, 4));
            for (int k = 0; k < 6; k++) c.DrawEllipse(BlackDraw.B(Color.Parse("#8A94A4")), null, new Point(x0 + 4 + (x1 - x0 - 8) * k / 5, y), 1.2, 1.2);
        }
        c.DrawEllipse(BlackDraw.V(Color.Parse("#6B7686"), Color.Parse("#3A4250")), new Pen(BlackDraw.B(Color.Parse("#7A8596")), 1), new Point(w / 2, top), (x1 - x0) / 2, ry);
        c.DrawEllipse(BlackDraw.B(Color.Parse("#2A313C")), null, new Point(w / 2, top), (x1 - x0) * .32, ry * .6);
        // The sight glass with its level.
        double gw = Math.Max(7, w * .2), gx = w / 2 - gw / 2, gt = top + ry + 6, gb = bottom - 4;
        var sight = new RectangleGeometry(new Rect(gx, gt, gw, gb - gt), gw / 2, gw / 2);
        c.DrawGeometry(BlackDraw.B(Color.Parse("#081018")), null, sight);
        Liquid(c, sight, new Rect(gx, gt, gw, gb - gt), gb - (gb - gt) * Math.Clamp(Level, .03, .98), gb, Color, 1.2);
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(140, 200, 215, 230)), 1.2), sight);
        // The gauge.
        double gr = Math.Max(5, w * .14); var gc = new Point(x1 - gr - 3, top + ry + gr + 2);
        c.DrawEllipse(BlackDraw.B(Color.Parse("#DDE3EA")), new Pen(BlackDraw.B(Color.Parse("#2A313C")), 1.5), gc, gr, gr);
        double a = Math.PI * (.8 + 1.4 * Level) + Math.Sin(Phase * 3) * .06 * Activity;
        c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#D0342C")), 1.2), gc, BlackDraw.Polar(gc, gr * .8, a));
    }
}

/// <summary>Glass Cards: soft colour blobs drift behind frosted cards (the cards are separate controls on top).</summary>
public sealed class ArtColourBlobs : ArtMotion
{
    private readonly Color[] colours;
    public ArtColourBlobs(Color[] colours, int seed) : base(colours[0], seed, 0) { this.colours = colours; ClipToBounds = true; }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 10) return;
        double r = Math.Max(w, h) * .38;
        for (int k = 0; k < colours.Length; k++)
        {
            double t = Phase * .35 + k * 1.7;
            var at = new Point(w * (.5 + .38 * Math.Sin(t + k)), h * (.5 + .36 * Math.Cos(t * .8 + k * 2.1)));
            c.DrawEllipse(Iso3D.Glow(colours[k], .8 + .2 * Activity), null, at, r * (1 + .15 * Math.Sin(t * 1.3)), r * (.85 + .15 * Math.Cos(t)));
        }
    }
}

/// <summary>Glass Cards: a thin glowing bar in a card; it glides to the reading and a light runs along it.</summary>
public sealed class ArtCardBar : ArtMotion
{
    public ArtCardBar(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 2) return;
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(40, 255, 255, 255)), null, new Rect(0, 0, w, h), h / 2, h / 2);
        double f = w * Math.Clamp(Level, 0, 1); if (f < 1) return;
        c.DrawRectangle(BlackDraw.H(Iso3D.Darker(Color, .1), Iso3D.Lighter(Color, .3)), null, new Rect(0, 0, f, h), h / 2, h / 2);
        double x = f * ((Phase * .25) % 1);
        c.DrawEllipse(Iso3D.Glow(Colors.White, .8), null, new Point(x, h / 2), h * 3, h);
    }
}

/// <summary>Liquid Chrome: a mirror-chrome blob that morphs all the time (faster with the load); it grows with the reading
/// and carries the part's colour in its reflections.</summary>
public sealed class ArtChromeBlob : ArtMotion
{
    public ArtChromeBlob(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 16) return;
        double cx = w / 2, cy = h * .46, max = Math.Min(w, h * .92) / 2 - 3, r = max * (.62 + .38 * Math.Clamp(Level, 0, 1));
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(110, 0, 0, 0)), null, new Point(cx, h - h * .06), r * .8, h * .045);
        var blob = new StreamGeometry();
        using (var s = blob.Open())
        {
            const int n = 48;
            for (int i = 0; i <= n; i++)
            {
                double a = Math.PI * 2 * i / n;
                double k = 1 + .07 * Math.Sin(3 * a + Phase) + .05 * Math.Sin(5 * a - Phase * 1.3) + .03 * Math.Sin(2 * a + Phase * .7);
                var p = new Point(cx + Math.Cos(a) * r * k, cy + Math.Sin(a) * r * k * .94);
                if (i == 0) s.BeginFigure(p, true); else s.LineTo(p);
            }
            s.EndFigure(true);
        }
        c.DrawGeometry(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new(Color.Parse("#F4F7FB"), 0), new(Color.Parse("#9AA4B2"), .3), new(Color.Parse("#1A1E25"), .5),
                new(Iso3D.Darker(Color, .2), .68), new(Iso3D.Lighter(Color, .45), .85), new(Color.Parse("#2A3038"), 1)
            }
        }, new Pen(BlackDraw.B(Color.FromArgb(90, 255, 255, 255)), 1), blob);
        // Moving highlights.
        using (c.PushGeometryClip(blob))
        {
            c.DrawEllipse(BlackDraw.B(Color.FromArgb(200, 255, 255, 255)), null, new Point(cx - r * (.35 + .08 * Math.Sin(Phase)), cy - r * .5), r * .22, r * .1);
            c.DrawEllipse(BlackDraw.B(Color.FromArgb(90, 255, 255, 255)), null, new Point(cx + r * .4, cy + r * (.35 + .05 * Math.Cos(Phase))), r * .16, r * .06);
        }
    }
}

/// <summary>Neon Columns: a glowing tube on a small synthwave floor; it lights up from the floor to the reading and flickers softly.</summary>
public sealed class ArtNeonColumn : ArtMotion
{
    public ArtNeonColumn(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        double floor = h * .86, tw = Math.Max(5, w * .32), cx = w / 2;
        // The floor grid.
        var grid = new Pen(BlackDraw.B(BlackDraw.A(Color, .35)), 1);
        for (int k = -3; k <= 3; k++) c.DrawLine(grid, new Point(cx + k * w * .08, floor), new Point(cx + k * w * .3, h));
        double scroll = (Phase * .3) % 1;
        for (int k = 0; k < 4; k++) { double t = (k + scroll) / 4, y = floor + (h - floor) * t * t; c.DrawLine(grid, new Point(0, y), new Point(w, y)); }
        double top = 4, lit = floor - (floor - top) * Math.Clamp(Level, .02, 1);
        // Dark glass, then the lit part with its glow.
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(30, 255, 255, 255)), new Pen(BlackDraw.B(Color.FromArgb(70, 255, 255, 255)), 1), new Rect(cx - tw / 2, top, tw, floor - top), tw / 2, tw / 2);
        double flicker = .85 + .15 * Math.Sin(Phase * 7 + Speed) * (.4 + .6 * Activity);
        for (int k = 3; k >= 1; k--)
            c.DrawRectangle(BlackDraw.B(BlackDraw.A(Color, .12 * flicker)), null, new Rect(cx - tw / 2 - k * 3, lit - k * 3, tw + k * 6, floor - lit + k * 3), tw / 2 + k * 3, tw / 2 + k * 3);
        c.DrawRectangle(BlackDraw.H(Iso3D.Darker(Color, .15), Iso3D.Lighter(Color, .35)), null, new Rect(cx - tw / 2, lit, tw, floor - lit), tw / 2, tw / 2);
        c.DrawRectangle(BlackDraw.B(BlackDraw.A(Colors.White, .7 * flicker)), null, new Rect(cx - tw * .12, lit + 3, tw * .24, Math.Max(0, floor - lit - 6)), tw * .12, tw * .12);
        c.DrawEllipse(Iso3D.Glow(Color, .55 * flicker), null, new Point(cx, floor), tw * 1.8, tw * .5);
    }
}

/// <summary>Aquarium Cube: an isometric glass cube filled to the reading; fish swim and bubbles rise.</summary>
public sealed class ArtAquariumCube : ArtMotion
{
    public ArtAquariumCube(Color colour, int seed) : base(colour, seed, 6) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 24) return;
        double L = Math.Min(w / 1.732, h / 2) - 1, ox = w / 2, oy = h - 1 - L;
        Point Q(double x, double y, double z) => Iso3D.Iso(ox, oy, x, y, z);
        double water = L * Math.Clamp(Level, .05, .96);
        var back = new Pen(BlackDraw.B(Color.FromArgb(60, 255, 255, 255)), 1);
        c.DrawLine(back, Q(0, 0, 0), Q(0, 0, L)); c.DrawLine(back, Q(0, 0, 0), Q(L, 0, 0)); c.DrawLine(back, Q(0, 0, 0), Q(0, L, 0));
        // Water: front faces and the top surface.
        double wave = Math.Sin(Phase) * Math.Min(2, L * .03);
        var left = BlackDraw.Poly(Q(0, L, 0), Q(L, L, 0), Q(L, L, water + wave), Q(0, L, water - wave));
        var right = BlackDraw.Poly(Q(L, 0, 0), Q(L, L, 0), Q(L, L, water + wave), Q(L, 0, water + wave * .3));
        var surface = BlackDraw.Poly(Q(0, 0, water - wave * .3), Q(L, 0, water + wave * .3), Q(L, L, water + wave), Q(0, L, water - wave));
        c.DrawGeometry(BlackDraw.V(BlackDraw.A(Iso3D.Lighter(Color, .1), .75), BlackDraw.A(Iso3D.Darker(Color, .45), .9)), null, left);
        c.DrawGeometry(BlackDraw.V(BlackDraw.A(Color, .6), BlackDraw.A(Iso3D.Darker(Color, .6), .9)), null, right);
        c.DrawGeometry(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .45), .55)), null, surface);
        // Fish on the front face, bubbles.
        using (c.PushGeometryClip(left))
        {
            for (int k = 0; k < 2; k++)
            {
                double t = (Phase * .08 * (1 + k * .4) + k * .5) % 1, x = L * t, z = water * (.3 + .35 * k);
                var at = Q(x, L, z); double s = L * .08; var fish = Iso3D.Lighter(k == 0 ? Color.Parse("#FF9A3D") : Color.Parse("#FFE14D"), .1);
                c.DrawEllipse(BlackDraw.B(fish), null, at, s, s * .55);
                c.DrawGeometry(BlackDraw.B(fish), null, BlackDraw.Poly(new Point(at.X - s * .8, at.Y), new Point(at.X - s * 1.5, at.Y - s * .5), new Point(at.X - s * 1.5, at.Y + s * .5)));
            }
            foreach (var b in Bubbles)
            {
                var at = Q(L * b.X, L, water * b.Y);
                c.DrawEllipse(null, new Pen(BlackDraw.B(Color.FromArgb(160, 255, 255, 255)), 1), at, b.Radius * .8, b.Radius * .8);
            }
        }
        // Glass edges and a shine.
        var edge = new Pen(BlackDraw.B(Color.FromArgb(150, 255, 255, 255)), 1.2);
        c.DrawGeometry(null, edge, BlackDraw.Poly(Q(0, L, 0), Q(L, L, 0), Q(L, 0, 0), Q(L, 0, L), Q(0, 0, L), Q(0, L, L)));
        c.DrawLine(edge, Q(L, L, 0), Q(L, L, L)); c.DrawLine(edge, Q(0, L, L), Q(L, L, L)); c.DrawLine(edge, Q(L, 0, L), Q(L, L, L)); c.DrawLine(edge, Q(0, L, 0), Q(0, L, L));
        c.DrawLine(new Pen(GlassShine, Math.Max(2, L * .06)), Q(L * .15, L, L * .9), Q(L * .15, L, L * .2));
    }
}

/// <summary>Lava Columns: a glossy glass capsule; glowing lava fills it to the reading and blobs rise in it.</summary>
public sealed class ArtLavaColumn : ArtMotion
{
    public ArtLavaColumn(Color colour, int seed) : base(colour, seed, 5) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 30) return;
        double r = (w - 4) / 2, bottom = h - 6;
        c.DrawEllipse(Iso3D.Glow(Color, .5), null, new Point(w / 2, bottom + 2), w * .7, 6);
        var capsule = new RectangleGeometry(new Rect(2, 2, w - 4, bottom - 2), r, r);
        c.DrawGeometry(BlackDraw.B(Color.Parse("#1A1210")), new Pen(BlackDraw.B(Color.Parse("#5A3A2A")), 1), capsule);
        double top = bottom - (bottom - 2) * Math.Clamp(Level, .03, .98);
        using (c.PushGeometryClip(capsule))
        {
            c.DrawRectangle(BlackDraw.V(Iso3D.Lighter(Color, .45), Iso3D.Darker(Color, .55)), null, new Rect(0, top, w, bottom - top + 2));
            var blob = BlackDraw.B(Iso3D.Lighter(Color, .6));
            foreach (var b in Bubbles)
            {
                double y = bottom - b.Y * (bottom - top), rr = r * (.25 + .25 * b.Radius / 3.2);
                if (y < top + rr) continue;
                c.DrawEllipse(blob, null, new Point(2 + (w - 4) * b.X, y), rr, rr * 1.15);
            }
            c.DrawEllipse(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .7), .7)), null, new Point(w / 2, top), r, Math.Max(1.5, r * .18));
        }
        // Gloss: an edge gradient and a long highlight.
        c.DrawGeometry(BlackDraw.H(Color.FromArgb(80, 255, 255, 255), Color.FromArgb(10, 255, 255, 255)), null, new RectangleGeometry(new Rect(2, 2, (w - 4) * .45, bottom - 2), r, r));
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), null, new Rect(w * .24, r * .8, Math.Max(1.5, w * .09), Math.Max(0, bottom - r * 2.2)), 2, 2);
    }
}

/// <summary>Glass Rings: a lying glass torus; the liquid in it fills up to the reading and runs round (faster with the load).</summary>
public sealed class ArtGlassTorus : ArtMotion
{
    public ArtGlassTorus(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 16) return;
        double thick = Math.Min(w * .13, h * .28), rx = w / 2 - thick / 2 - 2, ry = Math.Min(rx * .45, (h - thick) / 2 - 6), cx = w / 2, cy = h / 2 - 2;
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(120, 0, 0, 0)), null, new Point(cx, cy + ry + thick * .9), rx, thick * .35);
        var ring = new EllipseGeometry(new Rect(cx - rx, cy - ry, 2 * rx, 2 * ry));
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.Parse("#1A2230")), thick), ring);
        // The liquid: everything below the level line, clipped to the ring.
        double level = cy + ry + thick / 2 - (2 * ry + thick) * Math.Clamp(Level, .03, .98);
        using (c.PushGeometryClip(new RectangleGeometry(new Rect(0, level, w, h))))
        {
            c.DrawGeometry(null, new Pen(BlackDraw.V(Iso3D.Lighter(Color, .3), Iso3D.Darker(Color, .35)), thick - 5), ring);
            // Light running round in the liquid.
            for (int k = 0; k < 6; k++)
            {
                double a = Phase * (.35 + .6 * Activity) + k * Math.PI / 3;
                c.DrawEllipse(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), null, new Point(cx + Math.Cos(a) * rx, cy + Math.Sin(a) * ry), thick * .16, thick * .1);
            }
        }
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(60, 255, 255, 255)), thick), ring);
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), 1.5), new EllipseGeometry(new Rect(cx - rx + 2, cy - ry - thick * .3, 2 * rx - 4, 2 * ry)));
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(90, 255, 255, 255)), 1), new EllipseGeometry(new Rect(cx - rx - thick / 2, cy - ry - thick / 2, 2 * rx + thick, 2 * ry + thick)));
    }
}

/// <summary>Holo Grid Bars: a translucent isometric bar on a glowing floor tile; it grows with the reading and a scan line runs up it.</summary>
public sealed class ArtHoloGridBar : ArtMotion
{
    public ArtHoloGridBar(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 30) return;
        double L = Math.Min(w / 1.732 * .55, h * .18), ox = w / 2, oy = h - L * .75 - 2;
        Point P(double x, double y, double z) => Iso3D.Iso(ox, oy, x - L / 2, y - L / 2, z);
        double tile = L * 1.5; Point T(double x, double y) => Iso3D.Iso(ox, oy, x - tile / 2, y - tile / 2, 0);
        // Floor tile with a grid.
        c.DrawGeometry(BlackDraw.B(BlackDraw.A(Color, .1)), new Pen(BlackDraw.B(BlackDraw.A(Color, .45)), 1), BlackDraw.Poly(T(0, 0), T(tile, 0), T(tile, tile), T(0, tile)));
        var thin = new Pen(BlackDraw.B(BlackDraw.A(Color, .22)), 1);
        for (int k = 1; k < 3; k++) { c.DrawLine(thin, T(tile * k / 3, 0), T(tile * k / 3, tile)); c.DrawLine(thin, T(0, tile * k / 3), T(tile, tile * k / 3)); }
        double H = (oy - 4 - L * .5) * Math.Clamp(Level, .03, 1);
        var left = BlackDraw.Poly(P(0, L, 0), P(L, L, 0), P(L, L, H), P(0, L, H));
        var right = BlackDraw.Poly(P(L, 0, 0), P(L, L, 0), P(L, L, H), P(L, 0, H));
        var top = BlackDraw.Poly(P(0, 0, H), P(L, 0, H), P(L, L, H), P(0, L, H));
        c.DrawGeometry(BlackDraw.V(BlackDraw.A(Iso3D.Lighter(Color, .2), .55), BlackDraw.A(Color, .2)), new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .4), .8)), 1), left);
        c.DrawGeometry(BlackDraw.V(BlackDraw.A(Color, .45), BlackDraw.A(Iso3D.Darker(Color, .3), .15)), new Pen(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .4), .6)), 1), right);
        c.DrawGeometry(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .6), .75)), null, top);
        // The scan line running up the bar.
        double z = H * ((Phase * (.15 + .25 * Activity)) % 1);
        var scan = new Pen(BlackDraw.B(Color.FromArgb(200, 255, 255, 255)), 1.3);
        c.DrawLine(scan, P(0, L, z), P(L, L, z)); c.DrawLine(scan, P(L, L, z), P(L, 0, z));
        c.DrawEllipse(Iso3D.Glow(Color, .5), null, P(L / 2, L / 2, H), L * .9, L * .45);
    }
}

/// <summary>Soft Clay: a soft clay disc with a thick ring; the coloured part follows the reading, a small ball rides its end
/// and the disc breathes softly.</summary>
public sealed class ArtClayRing : ArtMotion
{
    public ArtClayRing(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 20) return;
        double breathe = 1 + .025 * Math.Sin(Phase * 1.4), r = (Math.Min(w, h) / 2 - 4) * breathe, cx = w / 2, cy = h / 2 - 1;
        var centre = new Point(cx, cy);
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(70, 0, 0, 0)), null, new Point(cx + r * .06, cy + r * .1), r, r);
        var clay = Palette.Mix(Color, Color.Parse("#2A2E38"), .78);
        c.DrawEllipse(new RadialGradientBrush
        {
            GradientOrigin = new RelativePoint(.35, .3, RelativeUnit.Relative), Center = new RelativePoint(.4, .35, RelativeUnit.Relative),
            GradientStops = { new(Iso3D.Lighter(clay, .25), 0), new(clay, .6), new(Iso3D.Darker(clay, .3), 1) }
        }, null, centre, r, r);
        double ring = r * .7, thick = r * .24;
        c.DrawGeometry(null, new Pen(BlackDraw.B(Iso3D.Darker(clay, .3)), thick), new EllipseGeometry(new Rect(cx - ring, cy - ring, 2 * ring, 2 * ring)));
        double sweep = Math.PI * 2 * Math.Clamp(Level, .01, .999), from = -Math.PI / 2;
        c.DrawGeometry(null, new Pen(BlackDraw.B(Iso3D.Darker(Color, .25)), thick, lineCap: PenLineCap.Round), BlackDraw.Arc(new Point(cx + 1, cy + 1.5), ring, from, sweep));
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color), thick * .82, lineCap: PenLineCap.Round), BlackDraw.Arc(centre, ring, from, sweep));
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(90, 255, 255, 255)), thick * .22, lineCap: PenLineCap.Round), BlackDraw.Arc(new Point(cx - thick * .12, cy - thick * .15), ring, from, sweep));
        var end = BlackDraw.Polar(centre, ring, from + sweep); double bob = Math.Sin(Phase * 2) * thick * .08;
        c.DrawEllipse(new RadialGradientBrush
        {
            GradientOrigin = new RelativePoint(.3, .3, RelativeUnit.Relative), Center = new RelativePoint(.35, .35, RelativeUnit.Relative),
            GradientStops = { new(Colors.White, 0), new(Iso3D.Lighter(Color, .4), .45), new(Color, 1) }
        }, null, new Point(end.X, end.Y + bob), thick * .55, thick * .55);
    }
}

/// <summary>Glass Batteries: an isometric glass battery block; the charge fills it to the reading and light stripes run up
/// while it works.</summary>
public sealed class ArtGlassBattery : ArtMotion
{
    public ArtGlassBattery(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 30) return;
        double L = Math.Min(w / 1.732 * .95, h * .32), ox = w / 2, oy = h - L - 2, H = oy - 12 - L * .5;
        Point P(double x, double y, double z) => Iso3D.Iso(ox, oy, x - L / 2, y - L / 2, z);
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(110, 0, 0, 0)), null, P(L / 2, L / 2, -2), L * 1.1, L * .45);
        double charge = H * Math.Clamp(Level, .03, .98);
        var left = BlackDraw.Poly(P(0, L, 0), P(L, L, 0), P(L, L, charge), P(0, L, charge));
        var right = BlackDraw.Poly(P(L, 0, 0), P(L, L, 0), P(L, L, charge), P(L, 0, charge));
        c.DrawGeometry(BlackDraw.V(Iso3D.Lighter(Color, .15), Iso3D.Darker(Color, .35)), null, left);
        c.DrawGeometry(BlackDraw.V(Iso3D.Darker(Color, .15), Iso3D.Darker(Color, .6)), null, right);
        c.DrawGeometry(BlackDraw.B(BlackDraw.A(Iso3D.Lighter(Color, .5), .85)), null, BlackDraw.Poly(P(0, 0, charge), P(L, 0, charge), P(L, L, charge), P(0, L, charge)));
        // Light stripes running up the charge.
        using (c.PushGeometryClip(left))
            for (int k = 0; k < 3; k++)
            {
                double z = charge * ((Phase * (.12 + .3 * Activity) + k / 3.0) % 1);
                c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), 2), P(0, L, z), P(L, L, z));
            }
        // The glass box, its edges, the terminal on top.
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(22, 255, 255, 255)), null, BlackDraw.Poly(P(0, L, 0), P(L, L, 0), P(L, 0, 0), P(L, 0, H), P(0, 0, H), P(0, L, H)));
        var edge = new Pen(BlackDraw.B(Color.FromArgb(150, 255, 255, 255)), 1.1);
        c.DrawGeometry(null, edge, BlackDraw.Poly(P(0, L, 0), P(L, L, 0), P(L, 0, 0), P(L, 0, H), P(0, 0, H), P(0, L, H)));
        c.DrawLine(edge, P(L, L, 0), P(L, L, H)); c.DrawLine(edge, P(0, L, H), P(L, L, H)); c.DrawLine(edge, P(L, 0, H), P(L, L, H));
        double t = L * .3;
        Point Tp(double x, double y, double z) => P(L / 2 - t / 2 + x, L / 2 - t / 2 + y, H + z);
        c.DrawGeometry(BlackDraw.B(Color.Parse("#8A94A4")), null, BlackDraw.Poly(Tp(0, t, 0), Tp(t, t, 0), Tp(t, 0, 0), Tp(t, 0, 6), Tp(0, 0, 6), Tp(0, t, 6)));
        c.DrawGeometry(BlackDraw.B(Color.Parse("#C9D3DF")), null, BlackDraw.Poly(Tp(0, 0, 6), Tp(t, 0, 6), Tp(t, t, 6), Tp(0, t, 6)));
        c.DrawLine(new Pen(GlassShine, Math.Max(2, L * .08)), P(L * .2, L, H * .9), P(L * .2, L, H * .15));
    }
}

/// <summary>Floating Chip: an isometric chip that hovers above its shadow; coolant runs through channels on its top and the
/// die glows with the reading.</summary>
public sealed class ArtFloatingChip : ArtMotion
{
    public ArtFloatingChip(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 24 || h < 24) return;
        double L = Math.Min(w / 1.732 * .92, h * .6), hover = h * .1 + Math.Sin(Phase * 1.2) * h * .035, ox = w / 2, oy = h - L / 2 - 3, T = Math.Max(3, L * .07);
        Point G(double x, double y) => Iso3D.Iso(ox, oy, x - L / 2, y - L / 2, 0);
        Point P(double x, double y, double z) => Iso3D.Iso(ox, oy, x - L / 2, y - L / 2, z + hover);
        // Shadow shrinks as it rises.
        double s = 1 - (hover - h * .065) / (h * .2);
        c.DrawGeometry(BlackDraw.B(Color.FromArgb((byte)(90 * s), 0, 0, 0)), null, BlackDraw.Poly(G(L * .08, L * .08), G(L * .92, L * .08), G(L * .92, L * .92), G(L * .08, L * .92)));
        // Board and pins.
        c.DrawGeometry(BlackDraw.B(Color.Parse("#15301F")), null, BlackDraw.Poly(P(0, L, 0), P(L, L, 0), P(L, L, T), P(0, L, T)));
        c.DrawGeometry(BlackDraw.B(Color.Parse("#0E2216")), null, BlackDraw.Poly(P(L, 0, 0), P(L, L, 0), P(L, L, T), P(L, 0, T)));
        var top = BlackDraw.Poly(P(0, 0, T), P(L, 0, T), P(L, L, T), P(0, L, T));
        c.DrawGeometry(BlackDraw.B(Color.Parse("#1F4A2E")), new Pen(BlackDraw.B(Color.Parse("#3E7A52")), 1), top);
        var gold = new Pen(BlackDraw.B(Color.Parse("#D9B24A")), Math.Max(1, L * .02));
        for (int k = 1; k < 8; k++) { c.DrawLine(gold, P(L * k / 8, L, T * .5), P(L * k / 8, L + L * .05, T * .5)); c.DrawLine(gold, P(L, L * k / 8, T * .5), P(L + L * .05, L * k / 8, T * .5)); }
        // Coolant channels: a square loop round the die; segments run along it.
        double a = L * .14, b = L * .86;
        Point[] loop = { P(a, a, T), P(b, a, T), P(b, b, T), P(a, b, T), P(a, a, T) };
        var channel = new StreamGeometry(); using (var g = channel.Open()) { g.BeginFigure(loop[0], false); foreach (var p in loop.Skip(1)) g.LineTo(p); g.EndFigure(false); }
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(120, 0, 0, 0)), L * .07), channel);
        c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(Color, .35)), L * .05), channel);
        double perimeter = 4, pos = (Phase * (.25 + .6 * Activity)) % perimeter;
        for (int k = 0; k < 8; k++)
        {
            double u = (pos + k * .5) % perimeter; int side = (int)u; double f = u - side;
            var from = loop[side]; var to = loop[side + 1];
            var at = new Point(from.X + (to.X - from.X) * f, from.Y + (to.Y - from.Y) * f);
            c.DrawEllipse(BlackDraw.B(Iso3D.Lighter(Color, .35)), null, at, L * .03, L * .02);
        }
        // The die glows with the reading.
        double d1 = L * .32, d2 = L * .68, glow = .25 + .75 * Math.Clamp(Level, 0, 1);
        var die = BlackDraw.Poly(P(d1, d1, T + 2), P(d2, d1, T + 2), P(d2, d2, T + 2), P(d1, d2, T + 2));
        c.DrawEllipse(Iso3D.Glow(Color, .6 * glow), null, P(L / 2, L / 2, T + 2), L * .5, L * .28);
        c.DrawGeometry(BlackDraw.V(BlackDraw.A(Iso3D.Lighter(Color, .3), .4 + .6 * glow), BlackDraw.A(Iso3D.Darker(Color, .2), .4 + .6 * glow)), new Pen(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), 1), die);
    }
}
