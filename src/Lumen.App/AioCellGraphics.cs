using Avalonia;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Energy Cells (6.0): a battery filled segment by segment up to a reading. Standing or lying, as a row of pills (battery
/// pack) or as a round glass cell with liquid. With full motion a charge wave runs through the lit segments, the top segment
/// blinks while it fills and the lightning bolt glows; the round cell's liquid sways and bubbles rise. Warning (above
/// 90 °C) turns the cell red.
/// </summary>
public sealed class ArtBattery : ArtMotion
{
    public static readonly Color WarnColour = Color.Parse("#FF3B3B");
    private bool warn;
    public ArtBattery(Color colour, int seed = 0) : base(colour, seed, 5) { }
    public bool Lying { get; init; }
    public bool Pills { get; init; }
    public bool Round { get; init; }
    public bool Bolt { get; init; }
    public int Segments { get; init; } = 10;
    public bool Warn { get => warn; set { if (warn == value) return; warn = value; InvalidateVisual(); } }
    private Color Tone => warn ? WarnColour : Color;

    public override void Render(DrawingContext c)
    {
        if (Round) RenderRound(c); else if (Pills) RenderPills(c); else RenderCase(c);
    }

    // How bright segment k of n is: the charge wave runs from the empty end to the full end.
    private double Wave(int k, int lit) => lit <= 0 ? 0 : .22 * Math.Max(0, Math.Cos((k / (double)Math.Max(1, lit) - (Phase * .25 % 1.4 - .2)) * Math.PI * 2.2));

    private void RenderCase(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 16) return;
        var tone = Tone;
        double capL = Lying ? Math.Max(3, w * .035) : Math.Max(3, h * .035);
        var shell = Lying ? new Rect(1, 1, w - capL - 2, h - 2) : new Rect(1, capL + 1, w - 2, h - capL - 2);
        var cap = Lying ? new Rect(w - capL - 1, h * .3, capL, h * .4) : new Rect(w * .3, 1, w * .4, capL + 1);
        double r = Math.Min(shell.Width, shell.Height) * .14;
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(150, 90, 96, 108)), null, cap, 1.5, 1.5);
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(200, 10, 12, 16)), new Pen(BlackDraw.B(Color.FromArgb(120, 200, 206, 216)), 1.6), shell, r, r);
        var inner = shell.Deflate(Math.Max(3, Math.Min(shell.Width, shell.Height) * .08));
        int n = Math.Max(1, Segments); double gap = Math.Max(1.5, (Lying ? inner.Width : inner.Height) * .02);
        double size = ((Lying ? inner.Width : inner.Height) - gap * (n - 1)) / n;
        double f = Level, filled = f * n; int lit = (int)Math.Ceiling(filled - 1e-6);
        for (int k = 0; k < n; k++)
        {
            var seg = Lying ? new Rect(inner.X + k * (size + gap), inner.Y, size, inner.Height) : new Rect(inner.X, inner.Bottom - (k + 1) * size - k * gap, inner.Width, size);
            double share = Math.Clamp(filled - k, 0, 1);
            if (share <= 0) { c.DrawRectangle(BlackDraw.B(Color.FromArgb(18, 255, 255, 255)), null, seg, 2, 2); continue; }
            bool top = k == lit - 1;
            double blink = top ? .65 + .35 * (.5 + .5 * Math.Sin(Phase * 2.4)) : 1;
            var colour = Palette.Mix(tone, Colors.White, Wave(k, lit));
            c.DrawRectangle(BlackDraw.B(BlackDraw.A(colour, blink * (.35 + .65 * share))), null, seg, 2, 2);
        }
        if (Bolt && !Lying)
        {
            var centre = new Point(w / 2, shell.Y + shell.Height * .52); double s = Math.Min(shell.Width * .32, shell.Height * .13);
            var bolt = Iso.Poly(new(centre.X + s * .25, centre.Y - s * 1.3), new(centre.X - s * .55, centre.Y + s * .12), new(centre.X - s * .02, centre.Y + s * .12),
                new(centre.X - s * .3, centre.Y + s * 1.3), new(centre.X + s * .6, centre.Y - s * .2), new(centre.X + s * .05, centre.Y - s * .2));
            byte a = (byte)(170 + 80 * (.5 + .5 * Math.Sin(Phase * 1.6)));
            c.DrawGeometry(BlackDraw.B(Color.FromArgb(a, 255, 255, 255)), null, bolt);
        }
    }

    private void RenderPills(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 30 || h < 8) return;
        var tone = Tone; int n = Math.Max(1, Segments); double gap = Math.Max(2, w * .012), size = (w - gap * (n - 1)) / n;
        double filled = Level * n; int lit = (int)Math.Ceiling(filled - 1e-6);
        for (int k = 0; k < n; k++)
        {
            var seg = new Rect(k * (size + gap), 0, size, h);
            double share = Math.Clamp(filled - k, 0, 1);
            if (share <= 0) { c.DrawRectangle(BlackDraw.B(Color.FromArgb(20, 255, 255, 255)), null, seg, size / 2, size / 2); continue; }
            bool top = k == lit - 1; double blink = top ? .65 + .35 * (.5 + .5 * Math.Sin(Phase * 2.4)) : 1;
            var colour = Palette.Mix(tone, Colors.White, Wave(k, lit));
            c.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops = { new(BlackDraw.A(Palette.Mix(colour, Colors.White, .3), blink), 0), new(BlackDraw.A(colour, blink), .5), new(BlackDraw.A(Palette.Mix(colour, Colors.Black, .3), blink), 1) }
            }, null, seg, size / 2, size / 2);
        }
    }

    private void RenderRound(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 16 || h < 40) return;
        var tone = Tone; double capH = Math.Max(4, h * .05), r = (w - 2) / 2;
        c.DrawRectangle(BlackDraw.V(Color.Parse("#D8DCE4"), Color.Parse("#7A808C")), null, new Rect(w * .33, 0, w * .34, capH + 2), 2, 2);
        var tube = new Rect(1, capH, w - 2, h - capH - 1);
        c.DrawRectangle(BlackDraw.H(Color.FromArgb(40, 255, 255, 255), Color.FromArgb(10, 255, 255, 255)), new Pen(BlackDraw.B(Color.FromArgb(90, 255, 255, 255)), 1), tube, r, r);
        double f = Level;
        if (f > 0)
        {
            double fill = Math.Max(r, (tube.Height - 6) * f), top = tube.Bottom - 3 - fill + Math.Sin(Phase) * 1.2;
            using (c.PushClip(new RoundedRect(tube.Deflate(3), r - 3)))
            {
                c.DrawRectangle(new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                    GradientStops = { new(Palette.Mix(tone, Colors.Black, .3), 0), new(Palette.Mix(tone, Colors.White, .2), .35), new(tone, .6), new(Palette.Mix(tone, Colors.Black, .35), 1) }
                }, null, new Rect(0, top, w, tube.Bottom - top));
                c.DrawRectangle(BlackDraw.B(Palette.Mix(tone, Colors.White, .45)), null, new Rect(0, top, w, 2));
                foreach (var b in Bubbles)
                    c.DrawEllipse(BlackDraw.B(Color.FromArgb(90, 255, 255, 255)), null, new Point(w * b.X, tube.Bottom - 3 - (tube.Bottom - 3 - top) * b.Y), b.Radius * .8, b.Radius * .8);
            }
        }
        // The plus sign of a cell, and the highlight.
        var plus = new Pen(BlackDraw.B(Color.FromArgb(210, 255, 255, 255)), Math.Max(1.5, w * .05)); var mid = new Point(w / 2, tube.Y + tube.Height * .5); double s = w * .1;
        c.DrawLine(plus, new Point(mid.X - s, mid.Y), new Point(mid.X + s, mid.Y)); c.DrawLine(plus, new Point(mid.X, mid.Y - s), new Point(mid.X, mid.Y + s));
        c.DrawRectangle(BlackDraw.B(Color.FromArgb(70, 255, 255, 255)), null, new Rect(w * .18, tube.Y + r * .6, Math.Max(2, w * .08), tube.Height * .6), w * .04, w * .04);
    }
}

/// <summary>
/// Tachometer Shift Lights (6.0): a row of shift lights like on a racing wheel, lit up to the processor's load — green,
/// then amber, then red. With full motion the lights at the edge flicker as they come on, and at the red line (90 % and
/// more) the whole row flashes.
/// </summary>
public sealed class ArtShiftRow : ArtMotion
{
    public ArtShiftRow() : base(Colors.White, 9, 0) { }
    public int Count { get; init; } = 13;
    public static Color LightColour(int k, int n) => k < n * .46 ? Color.Parse("#2EDB6E") : k < n * .85 ? Color.Parse("#FFB02E") : Color.Parse("#FF3B3B");

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 40 || h < 6) return;
        int n = Math.Max(3, Count); double gap = w * .012, d = Math.Min(h - 2, (w - gap * (n - 1)) / n), r = d / 2;
        double start = (w - (d * n + gap * (n - 1))) / 2, lit = Level * n;
        bool redline = Level >= .9, flash = redline && Math.Sin(Phase * 3.2) < 0;
        for (int k = 0; k < n; k++)
        {
            var centre = new Point(start + r + k * (d + gap), h / 2);
            var colour = LightColour(k, n);
            double on = Math.Clamp(lit - k, 0, 1);
            if (on > 0 && k == (int)Math.Floor(lit) && on < 1) on *= .6 + .4 * Math.Abs(Math.Sin(Phase * 4 + k));
            if (flash) on *= .35;
            c.DrawEllipse(BlackDraw.B(Color.FromArgb(28, 255, 255, 255)), null, centre, r, r);
            if (on <= 0) continue;
            c.DrawEllipse(BlackDraw.B(BlackDraw.A(colour, .3 * on)), null, centre, r * 1.45, r * 1.45);
            c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(Palette.Mix(colour, Colors.White, .4), on), 0), new(BlackDraw.A(colour, on), .7) } }, null, centre, r, r);
        }
    }
}
