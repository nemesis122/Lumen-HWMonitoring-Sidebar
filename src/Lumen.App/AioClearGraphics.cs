using Avalonia;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Clear designs (6.0): a thick rounded bar or a half arc filled up to a reading. The fill glides to new readings; with full
/// motion a soft light passes along it now and then. Warning (above 90 °C) turns it red.
/// </summary>
public sealed class ArtClearBar : ArtMotion
{
    public static readonly Color WarnColour = Color.Parse("#FF3B3B");
    private bool warn;
    public ArtClearBar(Color colour, int seed = 0) : base(colour, seed, 0) { }
    /// <summary>A half arc instead of a bar.</summary>
    public bool Arc { get; init; }
    public bool Warn { get => warn; set { if (warn == value) return; warn = value; InvalidateVisual(); } }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 4) return;
        var tone = warn ? WarnColour : Color;
        if (Arc)
        {
            double R = Math.Min(w / 2, h) - 2, t = Math.Max(4, R * .16); var centre = new Point(w / 2, h - 2);
            c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(34, 255, 255, 255)), t) { LineCap = PenLineCap.Round }, BlackDraw.Arc(centre, R - t / 2, Math.PI, Math.PI));
            if (Level > .004)
            {
                c.DrawGeometry(null, new Pen(BlackDraw.B(tone), t) { LineCap = PenLineCap.Round }, BlackDraw.Arc(centre, R - t / 2, Math.PI, Math.PI * Level));
                double run = ((Phase * .1) % 1.6 + 1.6) % 1.6; if (run < 1)
                {
                    double a = Math.PI + Math.PI * Level * run;
                    c.DrawEllipse(BlackDraw.B(Color.FromArgb(120, 255, 255, 255)), null, new Point(centre.X + (R - t / 2) * Math.Cos(a), centre.Y + (R - t / 2) * Math.Sin(a)), t * .3, t * .3);
                }
            }
            return;
        }
        double r = h / 2;
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(30, 255, 255, 255)), null, new Rect(0, 0, w, h), r, r);
        if (Level <= .004) return;
        var fill = new Rect(0, 0, Math.Max(h, w * Level), h);
        c.DrawRectangle(BlackDraw.H(Palette.Mix(tone, Colors.Black, .12), Palette.Mix(tone, Colors.White, .12)), null, fill, r, r);
        double pass = ((Phase * .1) % 1.8 + 1.8) % 1.8 - .3;
        if (pass is > -.3 and < 1.3)
            using (c.PushClip(new RoundedRect(fill, r)))
                c.DrawRectangle(new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                    GradientStops = { new(Color.FromArgb(0, 255, 255, 255), 0), new(Color.FromArgb(55, 255, 255, 255), .5), new(Color.FromArgb(0, 255, 255, 255), 1) }
                }, null, new Rect(fill.Width * pass - h * 2, 0, h * 4, h));
    }
}
