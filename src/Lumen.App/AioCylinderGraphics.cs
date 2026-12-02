using Avalonia;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Glass Cylinders (6.0): a glass cylinder filled with coloured liquid up to a reading. Standing (Tall Rack, Staggered,
/// Dual Wall), lying (Horizontal) or cut open (Cross Section). With full motion the surface sways, bubbles rise and a light
/// runs along a lying cylinder; above 90 °C <see cref="Warn"/> turns the liquid red and lets it pulse.
/// </summary>
public sealed class ArtGlassCylinder : ArtMotion
{
    public static readonly Color WarnColour = Color.Parse("#FF3B3B");
    private bool warn;
    public ArtGlassCylinder(Color colour, int seed = 0, bool lying = false, bool cut = false) : base(colour, seed, lying ? 0 : 6) { Lying = lying; Cut = cut; }
    public bool Lying { get; }
    public bool Cut { get; }
    /// <summary>Scale marks along the right side.</summary>
    public bool Marks { get; init; }
    /// <summary>Warning (above 90 °C): the liquid turns red.</summary>
    public bool Warn { get => warn; set { if (warn == value) return; warn = value; InvalidateVisual(); } }

    private Color Liquor => warn ? WarnColour : Color;

    public override void Render(DrawingContext c)
    {
        if (Lying) RenderLying(c); else RenderStanding(c);
    }

    private static LinearGradientBrush Across(Color colour, bool vertical) => new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = vertical ? new RelativePoint(0, 1, RelativeUnit.Relative) : new RelativePoint(1, 0, RelativeUnit.Relative),
        GradientStops = { new(Palette.Mix(colour, Colors.Black, .42), 0), new(Palette.Mix(colour, Colors.White, .18), .3), new(colour, .55), new(Palette.Mix(colour, Colors.Black, .5), 1) }
    };

    private void RenderStanding(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 12 || h < 30) return;
        double rx = w / 2 - 1, ry = Math.Min(w * .2, h * .12), top = ry + 1, bottom = h - ry - 1, cx = w / 2;
        var colour = Liquor;
        var glass = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops = { new(Color.FromArgb(52, 255, 255, 255), 0), new(Color.FromArgb(12, 255, 255, 255), .25), new(Color.FromArgb(6, 255, 255, 255), .8), new(Color.FromArgb(40, 255, 255, 255), 1) }
        };
        c.DrawRectangle(glass, null, new Rect(1, top, w - 2, bottom - top));
        c.DrawEllipse(BlackDraw.B(Color.FromArgb(26, 255, 255, 255)), null, new Point(cx, bottom), rx, ry);
        double f = Level;
        if (f > 0)
        {
            double sway = Math.Sin(Phase) * ry * .12, y = bottom - (bottom - top) * f + sway * .4;
            // A soft glow round the liquid, stronger while warning.
            double pulse = warn ? .5 + .5 * Math.Sin(Phase * 2.2) : 0;
            c.DrawRectangle(BlackDraw.B(BlackDraw.A(colour, .16 + .14 * pulse)), null, new Rect(-2, y - 2, w + 4, bottom - y + ry + 4), rx * .4, rx * .4);
            c.DrawRectangle(Across(colour, false), null, new Rect(1, y, w - 2, bottom - y));
            c.DrawEllipse(Across(colour, false), null, new Point(cx, bottom), rx, ry);
            if (Cut) DrawCut(c, cx, rx, ry, y, bottom, colour);
            // Bubbles rising in the liquid.
            double depth = bottom - y;
            if (depth > ry * 2)
                using (c.PushClip(new Rect(2, y + ry * .6, w - 4, depth - ry * .6)))
                    foreach (var b in Bubbles)
                        c.DrawEllipse(BlackDraw.B(Color.FromArgb(90, 255, 255, 255)), null, new Point(1 + (w - 2) * b.X, bottom - depth * b.Y), b.Radius * w / 60, b.Radius * w / 60);
            // The surface, lighter, tilting a little.
            var surface = new RadialGradientBrush { GradientStops = { new(Palette.Mix(colour, Colors.White, .5), 0), new(Palette.Mix(colour, Colors.White, .22), 1) } };
            c.DrawEllipse(surface, new Pen(BlackDraw.B(Palette.Mix(colour, Colors.White, .6)), 1), new Point(cx, y), rx - 1, ry * (1 + .08 * Math.Sin(Phase * 1.3)));
        }
        var rim = new Pen(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), 1);
        c.DrawEllipse(null, rim, new Point(cx, top), rx, ry);
        c.DrawLine(rim, new Point(1, top), new Point(1, bottom)); c.DrawLine(rim, new Point(w - 1, top), new Point(w - 1, bottom));
        var foot = new StreamGeometry();
        using (var s = foot.Open()) { s.BeginFigure(new Point(1, bottom), false); s.ArcTo(new Point(w - 1, bottom), new Size(rx, ry), 0, false, SweepDirection.CounterClockwise); s.EndFigure(false); }
        c.DrawGeometry(null, rim, foot);
        // The highlight down the left and the scale marks down the right.
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(70, 255, 255, 255)), null, new Rect(w * .14, top + ry, Math.Max(2, w * .07), (bottom - top) * .72), w * .03, w * .03);
        if (Marks)
        {
            var mark = new Pen(BlackDraw.B(Color.FromArgb(70, 255, 255, 255)), 1);
            for (int k = 1; k < 10; k++) { double y = bottom - (bottom - top) * k / 10; c.DrawLine(mark, new Point(w * (k % 5 == 0 ? .78 : .84), y + ry * .5), new Point(w * .92, y + ry * .45)); }
        }
    }

    /// <summary>Cross section: a wedge taken out of the front, its two cut faces in a darker shade.</summary>
    private static void DrawCut(DrawingContext c, double cx, double rx, double ry, double y, double bottom, Color colour)
    {
        Point On(double degrees, double at) { double a = degrees * Math.PI / 180; return new Point(cx + rx * Math.Cos(a), at + ry * Math.Sin(a)); }
        var dark = Palette.Mix(colour, Colors.Black, .3); var darker = Palette.Mix(colour, Colors.Black, .5);
        Geometry Face(double degrees)
        {
            var g = new StreamGeometry();
            using var s = g.Open();
            s.BeginFigure(new Point(cx, y), true); s.LineTo(On(degrees, y)); s.LineTo(On(degrees, bottom)); s.LineTo(new Point(cx, bottom)); s.EndFigure(true);
            return g;
        }
        c.DrawGeometry(BlackDraw.V(Palette.Mix(colour, Colors.White, .08), dark), new Pen(BlackDraw.B(Palette.Mix(colour, Colors.White, .4)), 1), Face(20));
        c.DrawGeometry(BlackDraw.V(dark, darker), new Pen(BlackDraw.B(Palette.Mix(colour, Colors.White, .3)), 1), Face(95));
    }

    private void RenderLying(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 10) return;
        double ry = h / 2 - 1, rx = Math.Min(h * .22, w * .08), left = rx + 1, right = w - rx - 1, cy = h / 2;
        var colour = Liquor;
        c.DrawRectangle(BlackDraw.V(Color.FromArgb(46, 255, 255, 255), Color.FromArgb(10, 255, 255, 255)), null, new Rect(left, 1, right - left, h - 2));
        double f = Level;
        if (f > 0)
        {
            double x = left + (right - left) * f;
            c.DrawRectangle(Across(colour, true), null, new Rect(left, 1, x - left, h - 2));
            c.DrawEllipse(Across(colour, true), null, new Point(left, cy), rx, ry);
            // A light running along the liquid.
            double run = ((Phase * .18) % 1 + 1) % 1;
            using (c.PushClip(new Rect(left, 1, x - left, h - 2)))
                c.DrawRectangle(new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                    GradientStops = { new(Color.FromArgb(0, 255, 255, 255), 0), new(Color.FromArgb(60, 255, 255, 255), .5), new(Color.FromArgb(0, 255, 255, 255), 1) }
                }, null, new Rect(left + (right - left) * run - h, 1, h * 2, h - 2));
            c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(Palette.Mix(colour, Colors.White, .45), 0), new(Palette.Mix(colour, Colors.White, .15), 1) } }, null,
                new Point(x, cy), rx * (1 + .1 * Math.Sin(Phase * 1.3)), ry - 1);
        }
        var rim = new Pen(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), 1);
        c.DrawEllipse(null, rim, new Point(right, cy), rx, ry);
        c.DrawLine(rim, new Point(left, 1), new Point(right, 1)); c.DrawLine(rim, new Point(left, h - 1), new Point(right, h - 1));
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(60, 255, 255, 255)), null, new Rect(left + 4, h * .18, (right - left) * .8, Math.Max(1.5, h * .08)), 1, 1);
    }
}
