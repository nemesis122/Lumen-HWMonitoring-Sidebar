using Avalonia;
using Avalonia.Media;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the drawings of six new animated glass designs chosen by the user from the drafts: Hourglass, Water Cooling,
/// Drops, Ice Cubes, Porthole and Waterfall. Like every drawing of the glass designs they carry no numbers; the values are
/// bound to their sensors beside them. Level glides to the reading; Phase and Activity move them (Motion).
/// </summary>
public sealed class ArtHourglass : ArtMotion
{
    public ArtHourglass(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 40) return;
        double bar = Math.Max(4, h * .045), top = bar, bottom = h - bar, mid = (top + bottom) / 2, cx = w / 2, half = w / 2 - 6, neck = Math.Max(2.5, w * .035);
        var glass = new StreamGeometry();
        using (var s = glass.Open())
        {
            s.BeginFigure(new Point(cx - half, top), true);
            s.CubicBezierTo(new Point(cx - half, top + (mid - top) * .55), new Point(cx - neck * 1.2, mid - (mid - top) * .18), new Point(cx - neck, mid));
            s.CubicBezierTo(new Point(cx - neck * 1.2, mid + (bottom - mid) * .18), new Point(cx - half, bottom - (bottom - mid) * .55), new Point(cx - half, bottom));
            s.LineTo(new Point(cx + half, bottom));
            s.CubicBezierTo(new Point(cx + half, bottom - (bottom - mid) * .55), new Point(cx + neck * 1.2, mid + (bottom - mid) * .18), new Point(cx + neck, mid));
            s.CubicBezierTo(new Point(cx + neck * 1.2, mid - (mid - top) * .18), new Point(cx + half, top + (mid - top) * .55), new Point(cx + half, top));
            s.EndFigure(true);
        }
        var sand = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops = { new(Palette.Mix(Color, Colors.Black, .4), 0), new(Palette.Mix(Color, Colors.White, .25), .45), new(Palette.Mix(Color, Colors.Black, .35), 1) }
        };
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(16, 255, 255, 255)), null, glass);
        double filled = Math.Clamp(Level, .02, .98), bulb = mid - top - 2;
        using (c.PushGeometryClip(glass))
        {
            // The sand still above, resting in the funnel above the neck.
            double upper = (1 - filled) * bulb;
            if (upper > 1) c.DrawRectangle(sand, null, new Rect(0, mid - upper, w, upper));
            // The heap below: a rounded mound that grows with the reading.
            double heap = filled * (bottom - mid - 2);
            var mound = new StreamGeometry();
            using (var s = mound.Open())
            {
                s.BeginFigure(new Point(0, bottom + 1), true);
                s.LineTo(new Point(0, bottom - heap * .55));
                s.QuadraticBezierTo(new Point(cx, bottom - heap * 1.25), new Point(w, bottom - heap * .55));
                s.LineTo(new Point(w, bottom + 1)); s.EndFigure(true);
            }
            c.DrawGeometry(sand, null, mound);
            // The falling stream, grains running down it (faster with the load).
            if (upper > 1)
            {
                double y0 = mid, y1 = bottom - heap * .9;
                c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(Color, .7)), Math.Max(1.2, neck * .6)), new Point(cx, y0), new Point(cx, y1));
                for (int k = 0; k < 6; k++)
                {
                    double t = (Phase * (.35 + .5 * Activity) + k / 6.0) % 1;
                    c.DrawEllipse(BlackDraw.B(Palette.Mix(Color, Colors.White, .35)), null, new Point(cx, y0 + (y1 - y0) * t), neck * .55, neck * .55);
                }
            }
        }
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), 1.3), glass);
        // Shine on both bulbs.
        c.DrawLine(new Pen(GlassShine, Math.Max(2, w * .05), lineCap: PenLineCap.Round), new Point(cx - half * .72, top + bulb * .12), new Point(cx - half * .42, top + bulb * .7));
        c.DrawLine(new Pen(GlassShine, Math.Max(2, w * .05), lineCap: PenLineCap.Round), new Point(cx - half * .72, bottom - bulb * .12), new Point(cx - half * .45, mid + bulb * .35));
        // Frame: wooden plates top and bottom.
        var wood = BlackDraw.V(Color.Parse("#6B7686"), Color.Parse("#39414D"));
        c.DrawRectangle(wood, null, new Rect(2, 0, w - 4, bar), 3, 3);
        c.DrawRectangle(wood, null, new Rect(2, h - bar, w - 4, bar), 3, 3);
    }
}

/// <summary>Water Cooling: the reservoir, a tall glass tube with coolant, bubbles and a turning pump wheel at its foot.</summary>
public sealed class ArtReservoir : ArtMotion
{
    private double turn;
    public ArtReservoir(Color colour, int seed) : base(colour, seed, 9) { }
    protected override void Move(double dt) => turn += dt * (2 + 10 * Activity);

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 50) return;
        double pump = Math.Min(w * .9, h * .26), tube = h - pump - 4;
        var body = new RectangleGeometry(new Rect(2, 2, w - 4, tube), 10, 10);
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(16, 255, 255, 255)), null, body);
        double lt = 2 + tube - tube * Math.Max(.05, Level);
        Liquid(c, body, new Rect(2, 2, w - 4, tube), lt, 2 + tube, Color, Math.Min(3, w * .05));
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(130, 255, 255, 255)), 1.4), body);
        c.DrawRectangle(GlassShine, null, new Rect(w * .16, 10, Math.Max(2, w * .09), tube - 20), 2, 2);
        c.DrawRectangle(BlackDraw.V(Color.Parse("#4A5260"), Color.Parse("#252A33")), null, new Rect(0, 0, w, 6), 3, 3);
        // The pump housing with its wheel.
        var centre = new Point(w / 2, h - pump / 2 - 1); double r = pump / 2 - 2;
        c.DrawEllipse(BlackDraw.V(Color.Parse("#2A313C"), Color.Parse("#12161C")), new Pen(BlackDraw.B(Color.Parse("#4A5464")), 1.2), centre, r, r);
        c.DrawEllipse(BlackDraw.B(BlackDraw.A(Color, .25)), null, centre, r * .78, r * .78);
        for (int k = 0; k < 4; k++)
        {
            double a = turn + k * Math.PI / 2;
            c.DrawLine(new Pen(BlackDraw.B(Palette.Mix(Color, Colors.White, .3)), Math.Max(1.5, r * .16), lineCap: PenLineCap.Round),
                centre, new Point(centre.X + Math.Cos(a) * r * .7, centre.Y + Math.Sin(a) * r * .7));
        }
        c.DrawEllipse(BlackDraw.B(Color.Parse("#C9D3DF")), null, centre, r * .14, r * .14);
    }
}

/// <summary>Water Cooling: a glass hose; coolant segments run along it (faster with the pump).</summary>
public sealed class ArtFlowHose : ArtMotion
{
    public ArtFlowHose(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 6 || h < 20) return;
        var hose = new RectangleGeometry(new Rect(1, 0, w - 2, h), (w - 2) / 2, (w - 2) / 2);
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(30, 255, 255, 255)), new Pen(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), 1), hose);
        using (c.PushGeometryClip(hose))
        {
            double seg = Math.Max(10, w * 1.6), gap = seg * .55, step = seg + gap, offset = Phase * 18 * (.4 + Activity) % step;
            var fill = BlackDraw.H(Palette.Mix(Color, Colors.Black, .35), Palette.Mix(Color, Colors.White, .25));
            for (double y = -step + offset; y < h; y += step) c.DrawRectangle(fill, null, new Rect(2, y, w - 4, seg), (w - 4) / 2, (w - 4) / 2);
        }
    }
}

/// <summary>Drops: a glass drop that fills up to the reading; the surface sloshes and bubbles rise.</summary>
public sealed class ArtGlassDrop : ArtMotion
{
    public ArtGlassDrop(Color colour, int seed) : base(colour, seed, 7) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 24) return;
        double r = Math.Min(w / 2 - 2, h * .34), cx = w / 2, cy = h - r - 3, tip = 2;
        var drop = new StreamGeometry();
        using (var s = drop.Open())
        {
            s.BeginFigure(new Point(cx, tip), true);
            s.CubicBezierTo(new Point(cx + r * .2, tip + (cy - tip) * .35), new Point(cx + r, cy - r * .55), new Point(cx + r, cy));
            s.ArcTo(new Point(cx - r, cy), new Size(r, r), 0, false, SweepDirection.Clockwise);
            s.CubicBezierTo(new Point(cx - r, cy - r * .55), new Point(cx - r * .2, tip + (cy - tip) * .35), new Point(cx, tip));
            s.EndFigure(true);
        }
        c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(Color, .4), 0), new(BlackDraw.A(Color, 0), 1) } }, null, new Point(cx, h - 2), r * .9, 4);
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(14, 255, 255, 255)), null, drop);
        double bottom = cy + r, lt = bottom - (bottom - tip - 6) * Math.Max(.04, Level);
        Liquid(c, drop, new Rect(cx - r, tip, 2 * r, bottom - tip), lt, bottom, Color, Math.Min(3, r * .08));
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(125, 255, 255, 255)), 1.4), drop);
        c.DrawLine(new Pen(GlassShine, Math.Max(2.5, r * .14), lineCap: PenLineCap.Round), new Point(cx - r * .62, cy + r * .1), new Point(cx - r * .3, cy - r * .7));
    }
}

/// <summary>Ice Cubes: a cube of ice that melts as the reading rises (the temperature): it shrinks, drops run off it and
/// the puddle under it grows.</summary>
public sealed class ArtIceCube : ArtMotion
{
    public ArtIceCube(Color colour, int seed) : base(colour, seed, 0) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 24) return;
        double melt = Math.Clamp((Level - .25) / .7, 0, 1), size = Math.Min(w * .78, h * .8) * (1 - melt * .55);
        double floor = h - 6, cx = w / 2;
        // The puddle.
        double pw = w * (.3 + .32 * melt);
        c.DrawEllipse(new RadialGradientBrush
        {
            GradientStops = { new(Color.FromArgb(170, 143, 220, 255), 0), new(Color.FromArgb(60, 95, 195, 255), .7), new(Color.FromArgb(0, 95, 195, 255), 1) }
        }, null, new Point(cx, floor), pw, 4 + 4 * melt);
        // The cube: frosted, lighter at the top left, a rounded bottom where it has melted.
        var cube = new Rect(cx - size / 2, floor - size - 1, size, size);
        var ice = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = { new(Color.FromArgb(225, 233, 251, 255), 0), new(Color.FromArgb(120, 159, 220, 245), .5), new(Color.FromArgb(185, 95, 182, 224), 1) }
        };
        double round = size * (.12 + .25 * melt);
        c.DrawRectangle(ice, new Pen(BlackDraw.B(Color.FromArgb(190, 230, 251, 255)), 1.2), cube, round, round);
        c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(230, 255, 255, 255)), Math.Max(2, size * .06), lineCap: PenLineCap.Round),
            new Point(cube.X + size * .14, cube.Y + size * .14), new Point(cube.X + size * .36, cube.Y + size * .14));
        var crack = new Pen(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), 1);
        c.DrawLine(crack, new Point(cube.X + size * .55, cube.Y + size * .3), new Point(cube.X + size * .68, cube.Y + size * .55));
        c.DrawLine(crack, new Point(cube.X + size * .68, cube.Y + size * .55), new Point(cube.X + size * .6, cube.Y + size * .72));
        // Melt water running down the sides and dropping into the puddle.
        int runs = (int)Math.Round(1 + melt * 4);
        for (int k = 0; k < runs; k++)
        {
            double x = cube.X + size * (.18 + .64 * k / Math.Max(1, runs - 1 + (runs == 1 ? 1 : 0)));
            double t = (Phase * (.25 + .4 * Activity) + k * .37) % 1;
            double y = cube.Y + size * .35 + (floor - cube.Y - size * .35) * t;
            c.DrawEllipse(BlackDraw.B(Color.FromArgb(200, 191, 239, 255)), null, new Point(x, y), 1.8, 2.6);
        }
    }
}

/// <summary>Porthole: a brass porthole with bolts; behind the glass the water sloshes up to the reading, a fish swims by.</summary>
public sealed class ArtPorthole : ArtMotion
{
    private double swim;
    public ArtPorthole(Color colour, int seed) : base(colour, seed, 8) { swim = Random.NextDouble(); }
    protected override void Move(double dt) => swim = (swim + dt * (.05 + .08 * Activity)) % 1;

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height, d = Math.Min(w, h) - 2; if (d < 24) return;
        double r = d / 2, inner = r * .78; var centre = new Point(w / 2, h / 2);
        c.DrawEllipse(new RadialGradientBrush
        {
            Center = new RelativePoint(.38, .32, RelativeUnit.Relative), GradientOrigin = new RelativePoint(.38, .32, RelativeUnit.Relative),
            GradientStops = { new(Color.Parse("#FFE3A0"), 0), new(Color.Parse("#B8862E"), .6), new(Color.Parse("#5A3C10"), 1) }
        }, null, centre, r, r);
        for (int k = 0; k < 8; k++)
        {
            double a = k * Math.PI / 4, br = (r + inner) / 2;
            c.DrawEllipse(BlackDraw.B(Color.Parse("#5A3C10")), new Pen(BlackDraw.B(Color.Parse("#FFE3A0")), .6), new Point(centre.X + Math.Cos(a) * br, centre.Y + Math.Sin(a) * br), r * .05, r * .05);
        }
        var window = new EllipseGeometry(new Rect(centre.X - inner, centre.Y - inner, 2 * inner, 2 * inner));
        c.DrawGeometry(BlackDraw.B(Color.Parse("#0A1620")), null, window);
        double bottom = centre.Y + inner, lt = bottom - 2 * inner * Math.Max(.04, Level);
        Liquid(c, window, new Rect(centre.X - inner, centre.Y - inner, 2 * inner, 2 * inner), lt, bottom, Color, Math.Min(4, inner * .08));
        // A fish crosses the window when there is water for it.
        double depth = bottom - lt;
        if (depth > inner * .5)
            using (c.PushGeometryClip(window))
            {
                double x = centre.X - inner * 1.4 + swim * inner * 2.8, y = lt + depth * .55 + Math.Sin(Phase) * inner * .06, s = inner * .16;
                var fish = BlackDraw.B(Color.Parse("#FFB347"));
                c.DrawEllipse(fish, null, new Point(x, y), s, s * .45);
                c.DrawGeometry(fish, null, BlackDraw.Poly(new Point(x - s * .8, y), new Point(x - s * 1.5, y - s * .5), new Point(x - s * 1.5, y + s * .5)));
                c.DrawEllipse(BlackDraw.B(Color.Parse("#111111")), null, new Point(x + s * .55, y - s * .1), s * .1, s * .1);
            }
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), 1.2), window);
        using (c.PushTransform(Matrix.CreateRotation(-.7) * Matrix.CreateTranslation(centre.X - inner * .45, centre.Y - inner * .5)))
            c.DrawEllipse(BlackDraw.B(Color.FromArgb(70, 255, 255, 255)), null, new Point(0, 0), inner * .32, inner * .1);
    }
}

/// <summary>Waterfall: water falls from two ledges into a pool; it falls harder with more network traffic (Activity) and
/// the pool fills with the reading.</summary>
public sealed class ArtWaterfall : ArtMotion
{
    public ArtWaterfall(Color colour, int seed) : base(colour, seed, 12) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 60 || h < 50) return;
        double ledge = h * .14, fallL = w * .36, fallR = w * .64, pool = h * (.2 + .18 * Math.Clamp(Level, 0, 1)), poolTop = h - pool;
        var rock = BlackDraw.V(Color.Parse("#3A4450"), Color.Parse("#1C2229"));
        c.DrawRectangle(rock, null, new Rect(0, ledge * .4, fallL, ledge), 4, 4);
        c.DrawRectangle(rock, null, new Rect(fallR, ledge * .4, w - fallR, ledge), 4, 4);
        // The falling water: several streams; their light bands run down.
        int streams = 5 + (int)Math.Round(Activity * 5);
        for (int k = 0; k < streams; k++)
        {
            double x = fallL + (fallR - fallL) * (k + .5) / streams, top = ledge * .9, len = poolTop - top + 4;
            c.DrawLine(new Pen(BlackDraw.V(Color.FromArgb(220, 191, 243, 255), BlackDraw.A(Color, .85)), (fallR - fallL) / streams * .75, lineCap: PenLineCap.Round), new Point(x, top), new Point(x, top + len));
            double t = (Phase * (.4 + .9 * Activity) + k * .23) % 1;
            c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(160, 255, 255, 255)), (fallR - fallL) / streams * .45, lineCap: PenLineCap.Round),
                new Point(x, top + len * t), new Point(x, top + len * Math.Min(1, t + .12)));
        }
        // The pool, its waving surface, the spray where the water lands.
        var basin = new RectangleGeometry(new Rect(0, poolTop - 8, w, pool + 8));
        Liquid(c, basin, new Rect(0, poolTop - 8, w, pool + 8), poolTop, h, Color, Math.Min(3, h * .02));
        c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(Color.FromArgb(200, 232, 251, 255), 0), new(Color.FromArgb(0, 232, 251, 255), 1) } }, null,
            new Point(w / 2, poolTop + 1), (fallR - fallL) * (.6 + .3 * Activity), 6 + 4 * Activity);
    }
}

/// <summary>Waterfall (the values below): a lying glass tube that fills from the left to the reading; its waving front
/// moves and bubbles drift along.</summary>
public sealed class ArtWaveTube : ArtMotion
{
    public ArtWaveTube(Color colour, int seed) : base(colour, seed, 5) { }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 8) return;
        var tube = new RectangleGeometry(new Rect(1, 1, w - 2, h - 2), (h - 2) / 2, (h - 2) / 2);
        c.DrawGeometry(BlackDraw.B(Color.FromArgb(16, 255, 255, 255)), null, tube);
        double front = 1 + (w - 2) * Math.Max(.03, Level);
        using (c.PushGeometryClip(tube))
        {
            var body = new StreamGeometry();
            using (var s = body.Open())
            {
                s.BeginFigure(new Point(0, 0), true);
                const int steps = 10;
                for (int i = 0; i <= steps; i++)
                {
                    double y = h * i / steps;
                    s.LineTo(new Point(front + Math.Sin(Phase * 1.3 + i * .7) * Math.Min(4, h * .18), y));
                }
                s.LineTo(new Point(0, h)); s.EndFigure(true);
            }
            c.DrawGeometry(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops = { new(Palette.Mix(Color, Colors.White, .25), 0), new(Color, .5), new(Palette.Mix(Color, Colors.Black, .45), 1) }
            }, null, body);
            foreach (var b in Bubbles)
            {
                double x = 4 + (front - 8) * b.Y, y = h * (.25 + .5 * b.X);
                if (x > 4 && x < front - 4) c.DrawEllipse(null, new Pen(BlackDraw.B(Color.FromArgb(150, 255, 255, 255)), 1), new Point(x, y), b.Radius * .8, b.Radius * .8);
            }
            c.DrawRectangle(BlackDraw.B(Color.FromArgb(22, 255, 255, 255)), null, new Rect(1, 1, w - 2, (h - 2) * .4));
        }
        c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(110, 255, 255, 255)), 1.1), tube);
    }
}
