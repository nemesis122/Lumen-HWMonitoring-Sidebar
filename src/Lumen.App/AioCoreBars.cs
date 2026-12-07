using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

public sealed partial class AioTile
{
    private AioCoreBars? coreBars;
    // The last per-core loads; a reading that drops out for a moment keeps the bars instead of rebuilding the card.
    private IReadOnlyList<double> lastCoreLoads = Array.Empty<double>();

    /// <summary>
    /// The load of every CPU core as a row of bars (K1, K2, …), placed right below the CPU part of every AIO design.
    /// Switched with the "Core load" choice in the settings; left out when the CPU or its per-core loads are missing.
    /// </summary>
    private void ReferenceCoreBars()
    {
        coreBars = null;
        var loads = lastCoreLoads;
        if (loads.Count < 2 || !AioReadings.Selected(settings, "aio.cpu.coreloads") || !referenceRows.Any(r => r.Group == "CPU")) return;
        // 6.3.1: the bars that fill with the load, as before 5.0.2, in every Isometric design (the user's choice).
        coreBars = new AioCoreBars(ink, muted, track) { Loads = loads, Heatmap = false };
        var section = new Border { Padding = new Thickness(9, 4, 9, 8), Child = coreBars, Tag = "aio-section" };
        // Right after the part of the design that shows the CPU values; otherwise after the hardware names.
        var cpuTexts = fields.Where(f => f.Key.StartsWith("aio.cpu.")).SelectMany(f => f.Value).ToHashSet();
        int at = -1;
        for (int i = 0; i < content.Children.Count && at < 0; i++)
            if (content.Children[i] is ILogical child && (child is TextBlock t && cpuTexts.Contains(t) || child.GetLogicalDescendants().OfType<TextBlock>().Any(cpuTexts.Contains))) at = i;
        if (at < 0) { content.Children.Add(section); return; }
        content.Children.Insert(at + 1, section);
    }

    private void UpdateCoreBars()
    {
        if (coreBars != null) coreBars.Loads = lastCoreLoads;
        if (mainboardCores != null) mainboardCores.Loads = lastCoreLoads;
    }
}

/// <summary>One bar per CPU core, filled and coloured by its load; core names and loads below when there is room.</summary>
public sealed class AioCoreBars : Control, IColourGraph, RedSkin.IOneColour
{
    /// <summary>Red designs: one red, no lighter second tone (set by RedSkin).</summary>
    public bool OneColour { get; set; }
    public bool Compact { get; set; }
    public bool NumbersOnly { get; init; }
    /// <summary>One cell per core, filled with the load colour; core name small at the top, load large in the middle.</summary>
    public bool Heatmap { get; init; }
    /// <summary>Desktop designs (5.8.0): the heatmap cells grow to fill the space they are given (at least 36 px high).</summary>
    public bool Fill { get; init; }
    /// <summary>3D bar chart (5.5.0): one isometric column per core on a floor grid, as tall as its load.</summary>
    public bool Iso { get; init; }
    /// <summary>Glass Cylinders (6.0): one small glass cylinder per core, filled to its load (orange, red when busy).</summary>
    public bool Cylinders { get; init; }
    /// <summary>6.3.1 glass lower part: one thin glass tube per core, filled to its load, the core and its load below.</summary>
    public bool Tubes { get; init; }
    /// <summary>Reactor Core (6.0): one small ring per core, closed along its load (orange, red when busy).</summary>
    public bool Rings { get; init; }
    /// <summary>Energy Cells (6.0): one small cell per core, filled to its load (orange, red when busy).</summary>
    public bool Cells { get; init; }
    /// <summary>Tachometer (6.0): one small dial per core, its needle at the load.</summary>
    public bool Needles { get; init; }
    /// <summary>Light designs (6.0): per core a glowing bulb, a neon line or a stack of LEDs, by <see cref="LightStyle"/>.</summary>
    public string? LightStyle { get; init; }
    private const double HeatCell = 32, HeatGap = 4;
    private readonly Color ink, muted, track;
    private IReadOnlyList<double> loads = Array.Empty<double>();
    public AioCoreBars(Color ink, Color muted, Color track) { this.ink = ink; this.muted = muted; this.track = track; }
    public IReadOnlyList<double> Loads
    {
        get => loads;
        set { bool countChanged = value.Count != loads.Count; loads = value.ToArray(); if (countChanged) InvalidateMeasure(); InvalidateVisual(); }
    }
    private const double Gap = 4, MinColumn = 15, Labels = 28;
    /// <summary>Cores per row: as many as fit with a readable name and load below; more cores wrap onto further rows.</summary>
    private int MostPerRow(double width) => Math.Max(1, Math.Min(loads.Count, (int)Math.Floor((width + Gap) / ((Heatmap ? 30 : NumbersOnly ? 27 : MinColumn) + Gap))));
    private int Rows(double width) => loads.Count == 0 ? 0 : (int)Math.Ceiling(loads.Count / (double)MostPerRow(width));
    // Rows are filled evenly (16 cores: 8 + 8, not 11 + 5).
    private int PerRow(double width) => Rows(width) == 0 ? 1 : (int)Math.Ceiling(loads.Count / (double)Rows(width));
    private double BarHeight(double width) => NumbersOnly ? 0 : Compact ? 14 : Rows(width) > 1 ? 34 : 46;
    // The height depends on the width and the number of cores only, never on the values, so nothing below moves.
    protected override Size MeasureOverride(Size available)
    {
        double width = double.IsFinite(available.Width) ? available.Width : 260;
        if (Iso) return new Size(width, Math.Min(190, width * .62));
        if (LightStyle != null)
        {
            if (loads.Count == 0) return new Size(width, 0);
            int across = Math.Max(1, Math.Min(loads.Count, (int)Math.Floor((width + 5) / (16 + 5))));
            int down = (int)Math.Ceiling(loads.Count / (double)across);
            double cell = LightStyle == "bulbs" ? 24 : 46;
            return new Size(width, down * cell + (down - 1) * 6);
        }
        if (Rings || Needles)
        {
            if (loads.Count == 0) return new Size(width, 0);
            int across = Math.Max(1, Math.Min(loads.Count, (int)Math.Floor((width + 5) / (18 + 5))));
            int down = (int)Math.Ceiling(loads.Count / (double)across);
            return new Size(width, down * 24 + (down - 1) * 6);
        }
        if (Tubes)
        {
            if (loads.Count == 0) return new Size(width, 0);
            int across = TubesAcross(loads.Count, width);
            int down = (int)Math.Ceiling(loads.Count / (double)across);
            return new Size(width, down * TubeRow + (down - 1) * 8);
        }
        if (Cylinders || Cells)
        {
            if (loads.Count == 0) return new Size(width, 0);
            int across = Math.Max(1, Math.Min(loads.Count, (int)Math.Floor((width + 5) / (16 + 5))));
            int down = (int)Math.Ceiling(loads.Count / (double)across);
            return new Size(width, down * 46 + (down - 1) * 6);
        }
        if (Heatmap && Fill)
        {
            if (loads.Count == 0) return new Size(width, 0);
            int across = Math.Max(1, Math.Min(loads.Count, (int)Math.Floor((width + HeatGap) / (44 + HeatGap))));
            int down = (int)Math.Ceiling(loads.Count / (double)across);
            return new Size(width, down * 38 + (down - 1) * HeatGap);
        }
        int rows = Rows(width);
        if (Heatmap) return new Size(width, rows * HeatCell + Math.Max(0, rows - 1) * HeatGap);
        return new Size(width, rows * (BarHeight(width) + Labels) + Math.Max(0, rows - 1) * 6);
    }
    internal static Color Heat(double f)
    {
        var stops = new (double At, Color C)[] { (0, Color.FromRgb(46, 110, 220)), (.35, Color.FromRgb(41, 211, 221)), (.7, Color.FromRgb(243, 188, 74)), (1, Color.FromRgb(255, 122, 107)) };
        f = Math.Clamp(f, 0, 1);
        for (int i = 1; i < stops.Length; i++)
            if (f <= stops[i].At)
            {
                double t = (f - stops[i - 1].At) / (stops[i].At - stops[i - 1].At); var a = stops[i - 1].C; var b = stops[i].C;
                return Color.FromRgb((byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));
            }
        return stops[^1].C;
    }
    /// <summary>Chosen colour or Red design: the load colours in that hue.</summary>
    public Color? Tint { get; set; }
    /// <summary>Value and label colours chosen in Appearance (null: the design's own).</summary>
    public Color? ValueInk { get; set; }
    public Color? LabelInk { get; set; }
    private void RenderRings(DrawingContext c, double w)
    {
        int n = loads.Count, across = Math.Max(1, Math.Min(n, (int)Math.Floor((w + 5) / (18 + 5))));
        int down = (int)Math.Ceiling(n / (double)across); int per = (int)Math.Ceiling(n / (double)down);
        double col = (w - 5 * (per - 1)) / per, r = Math.Min(col, 24) / 2 - 2;
        var track = new Pen(Palette.Brush(Color.FromArgb(30, 255, 255, 255)), 2.6);
        for (int i = 0; i < n; i++)
        {
            var centre = new Point((i % per) * (col + 5) + col / 2, (i / per) * 30 + 12);
            double f = double.IsFinite(loads[i]) ? Math.Clamp(loads[i] / 100, 0, 1) : 0;
            var colour = f >= .7 ? Color.Parse("#FF4D4D") : Color.Parse("#FF9A3D");
            if (Tint is Color tint) colour = RedSkin.Tint(colour, tint, OneColour);
            c.DrawEllipse(null, track, centre, r, r);
            if (f > .01) c.DrawGeometry(null, new Pen(Palette.Brush(colour), 2.6) { LineCap = PenLineCap.Round }, BlackDraw.Arc(centre, r, -Math.PI / 2, Math.PI * 2 * f));
        }
    }

    private void RenderLights(DrawingContext c, double w)
    {
        int n = loads.Count, across = Math.Max(1, Math.Min(n, (int)Math.Floor((w + 5) / (16 + 5))));
        int down = (int)Math.Ceiling(n / (double)across); int per = (int)Math.Ceiling(n / (double)down);
        double col = (w - 5 * (per - 1)) / per, cell = LightStyle == "bulbs" ? 24 : 46;
        for (int i = 0; i < n; i++)
        {
            double x = (i % per) * (col + 5) + col / 2, top = (i / per) * (cell + 6);
            double f = double.IsFinite(loads[i]) ? Math.Clamp(loads[i] / 100, 0, 1) : 0;
            var colour = f >= .7 ? Color.Parse("#FF4D4D") : Color.Parse("#FF9A3D");
            if (Tint is Color tint) colour = RedSkin.Tint(colour, tint, OneColour);
            switch (LightStyle)
            {
                case "bulbs":
                {
                    var warm = Tint != null ? Palette.Mix(Palette.Mix(colour, Colors.Black, .5), colour, f) : Palette.Mix(Color.Parse("#7A5A2A"), Color.Parse("#FFC870"), f); double r = Math.Min(col, 22) / 2 - 1; var p = new Point(x, top + cell / 2);
                    c.DrawEllipse(Palette.Brush(Color.FromArgb((byte)(40 + 120 * f), warm.R, warm.G, warm.B)), null, p, r * 1.4, r * 1.4);
                    c.DrawEllipse(Palette.Brush(warm), new Pen(Palette.Brush(Color.FromArgb(90, 255, 255, 255)), 1), p, r, r);
                    break;
                }
                case "neon":
                {
                    double bottom = top + cell, y = bottom - cell * Math.Max(.08, f);
                    c.DrawLine(new Pen(Palette.Brush(Color.FromArgb(26, 255, 255, 255)), 3) { LineCap = PenLineCap.Round }, new Point(x, top + 2), new Point(x, bottom - 2));
                    c.DrawLine(new Pen(Palette.Brush(Color.FromArgb(70, colour.R, colour.G, colour.B)), 7) { LineCap = PenLineCap.Round }, new Point(x, y + 2), new Point(x, bottom - 2));
                    c.DrawLine(new Pen(Palette.Brush(Palette.Mix(colour, Colors.White, .45)), 3) { LineCap = PenLineCap.Round }, new Point(x, y + 2), new Point(x, bottom - 2));
                    break;
                }
                default: // leds
                {
                    int leds = 7; double bw = Math.Min(col, 16), bh = (cell - (leds - 1) * 2) / leds; int lit = (int)Math.Round(f * leds);
                    for (int k = 0; k < leds; k++)
                        c.DrawRectangle(Palette.Brush(k < lit ? colour : Color.FromArgb(24, 255, 255, 255)), null, new Rect(x - bw / 2, top + cell - (k + 1) * bh - k * 2, bw, bh), 1.5, 1.5);
                    break;
                }
            }
        }
    }

    private void RenderNeedles(DrawingContext c, double w)
    {
        int n = loads.Count, across = Math.Max(1, Math.Min(n, (int)Math.Floor((w + 5) / (18 + 5))));
        int down = (int)Math.Ceiling(n / (double)across); int per = (int)Math.Ceiling(n / (double)down);
        double col = (w - 5 * (per - 1)) / per, r = Math.Min(col, 24) / 2 - 1;
        var rim = new Pen(Palette.Brush(Color.FromArgb(60, 255, 255, 255)), 1);
        for (int i = 0; i < n; i++)
        {
            var centre = new Point((i % per) * (col + 5) + col / 2, (i / per) * 30 + 12);
            double f = double.IsFinite(loads[i]) ? Math.Clamp(loads[i] / 100, 0, 1) : 0;
            var colour = f >= .7 ? Color.Parse("#FF4D4D") : Color.Parse("#FF9A3D");
            if (Tint is Color tint) colour = RedSkin.Tint(colour, tint, OneColour);
            c.DrawEllipse(Palette.Brush(Color.FromArgb(200, 8, 9, 12)), rim, centre, r, r);
            double a = Math.PI * .75 + Math.PI * 1.5 * f;
            c.DrawLine(new Pen(Palette.Brush(colour), 2) { LineCap = PenLineCap.Round }, new Point(centre.X - Math.Cos(a) * r * .15, centre.Y - Math.Sin(a) * r * .15), new Point(centre.X + Math.Cos(a) * r * .75, centre.Y + Math.Sin(a) * r * .75));
        }
    }

    private void RenderCells(DrawingContext c, double w)
    {
        int n = loads.Count, across = Math.Max(1, Math.Min(n, (int)Math.Floor((w + 5) / (16 + 5))));
        int down = (int)Math.Ceiling(n / (double)across); int per = (int)Math.Ceiling(n / (double)down);
        double col = (w - 5 * (per - 1)) / per, cw = Math.Min(col, 18);
        var edge = new Pen(Palette.Brush(Color.FromArgb(110, 200, 206, 216)), 1);
        for (int i = 0; i < n; i++)
        {
            double x = (i % per) * (col + 5) + (col - cw) / 2, top = (i / per) * 52 + 3, bottom = top + 43;
            double f = double.IsFinite(loads[i]) ? Math.Clamp(loads[i] / 100, 0, 1) : 0;
            var colour = f >= .7 ? Color.Parse("#FF4D4D") : Color.Parse("#FF9A3D");
            if (Tint is Color tint) colour = RedSkin.Tint(colour, tint, OneColour);
            c.DrawRectangle(Palette.Brush(Color.FromArgb(150, 90, 96, 108)), null, new Rect(x + cw * .3, top - 3, cw * .4, 3), 1, 1);
            var shell = new Rect(x, top, cw, bottom - top);
            c.DrawRectangle(Palette.Brush(Color.FromArgb(200, 10, 12, 16)), edge, shell, 3, 3);
            var inner = shell.Deflate(2.5); double y = inner.Bottom - inner.Height * f;
            if (f > 0) c.DrawRectangle(Palette.Brush(colour), null, new Rect(inner.X, y, inner.Width, inner.Bottom - y), 2, 2);
        }
    }

    /// <summary>Tubes in a row: as many as fit, but at most half the cores (at least 8), so 16 cores make two rows of
    /// readable tubes also in wide panels (6.3.1, Lab Tubes Glass Edition).</summary>
    private static int TubesAcross(int n, double w) => Math.Max(1, Math.Min(Math.Min(n, (int)Math.Floor((w + 4) / (12 + 4))), Math.Max(8, (int)Math.Ceiling(n / 2.0))));

    /// <summary>6.3.1 (the user's choice, variant D): short tubes and large values, without the "C1 … C16" names.</summary>
    private const double TubeBottom = 46, TubeValue = 18, TubeRow = TubeBottom + 4 + TubeValue + 3;

    private static bool problemWritten;
    /// <summary>6.3.1: a drawing problem of one tube no longer stops the others; the first one is written to
    /// %TEMP%\Lumen-render-problem.txt (the phone picture showed only the first tube on one PC).</summary>
    private static void Problem(Exception e)
    {
        if (problemWritten) return; problemWritten = true;
        try { System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "Lumen-render-problem.txt"), DateTime.Now + "\n" + e); } catch { }
    }

    private void RenderTubes(DrawingContext c, double w)
    {
        int n = loads.Count, across = TubesAcross(n, w);
        int down = (int)Math.Ceiling(n / (double)across); int per = (int)Math.Ceiling(n / (double)down);
        double col = (w - 4 * (per - 1)) / per, tw = Math.Min(col, 16);
        var number = new Typeface(Ui.GraphFont, FontStyle.Normal, FontWeight.SemiBold);
        var rim = new Pen(Palette.Brush(Color.FromArgb(110, 255, 255, 255)), 1);
        for (int i = 0; i < n; i++)
        try
        {
            double row = (i / per) * (TubeRow + 8), cx = (i % per) * (col + 4) + col / 2, top = row + (i % 2) * 3, bottom = row + TubeBottom;
            var tube = new Rect(cx - tw / 2, top, tw, bottom - top);
            double f = double.IsFinite(loads[i]) ? Math.Clamp(loads[i] / 100, 0, 1) : 0;
            var colour = Tint is Color tint ? RedSkin.Tint(Heat(f), tint, OneColour) : Heat(f);
            var glass = new RectangleGeometry(tube, tw / 2, tw / 2);
            c.DrawGeometry(Palette.Brush(Color.FromArgb(18, 255, 255, 255)), null, glass);
            if (f > 0)
            {
                // 6.3.1: the liquid is its own rounded shape – no clip, which the phone picture (RenderTargetBitmap) mixed up.
                double y = tube.Bottom - 2 - (tube.Height - 4) * Math.Max(.04, f), lh = tube.Bottom - y, r = Math.Min(tw / 2, lh / 2);
                c.DrawRectangle(new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                    GradientStops = { new(Palette.Mix(colour, Colors.Black, .35), 0), new(Palette.Mix(colour, Colors.White, .3), .4), new(Palette.Mix(colour, Colors.Black, .4), 1) }
                }.ToImmutable(), null, new Rect(tube.X, y, tw, lh), r, r);
                c.DrawRectangle(Palette.Brush(Color.FromArgb(170, 255, 255, 255)), null, new Rect(tube.X + r * .5 + 1, y, Math.Max(1, tw - r - 2), 1.2));
            }
            c.DrawGeometry(null, rim, glass);
            c.DrawLine(new Pen(Palette.Brush(Color.FromArgb(120, 255, 255, 255)), Math.Max(1, tw * .16)), new Point(tube.X + tw * .3, top + tw * .6), new Point(tube.X + tw * .3, bottom - tw * .6));
            // 6.3.1: the number shrinks its font to fit the column (no transform: the phone picture is drawn without one).
            void Centered(string text, Typeface face, Color color, double y)
            {
                var ft = new FormattedText(text, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, face, TubeValue, Palette.Brush(color));
                double full = ft.Height;
                if (ft.Width > col + 3) ft = new FormattedText(text, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, face, Math.Max(7, TubeValue * (col + 3) / ft.Width), Palette.Brush(color));
                c.DrawText(ft, new Point(cx - ft.Width / 2, y + (full - ft.Height) / 2));
            }
            Centered(double.IsFinite(loads[i]) ? Math.Round(loads[i]).ToString("0") : "—", number, ValueInk ?? ink, row + TubeBottom + 4);
        }
        catch (Exception e) { Problem(e); }
    }

    private void RenderCylinders(DrawingContext c, double w)
    {
        int n = loads.Count, across = Math.Max(1, Math.Min(n, (int)Math.Floor((w + 5) / (16 + 5))));
        int down = (int)Math.Ceiling(n / (double)across); int per = (int)Math.Ceiling(n / (double)down);
        double col = (w - 5 * (per - 1)) / per, cw = Math.Min(col, 22), ry = cw * .22;
        var rim = new Pen(Palette.Brush(Color.FromArgb(110, 255, 255, 255)), 1);
        for (int i = 0; i < n; i++)
        {
            double x = (i % per) * (col + 5) + (col - cw) / 2, top = (i / per) * 52 + ry + 1, bottom = top + 46 - 2 * ry - 2;
            double f = double.IsFinite(loads[i]) ? Math.Clamp(loads[i] / 100, 0, 1) : 0;
            var colour = f >= .7 ? Color.Parse("#FF4D4D") : Color.Parse("#FF9A3D");
            if (Tint is Color tint) colour = RedSkin.Tint(colour, tint, OneColour);
            c.DrawRectangle(Palette.Brush(Color.FromArgb(22, 255, 255, 255)), null, new Rect(x, top, cw, bottom - top));
            if (f > 0)
            {
                double y = bottom - (bottom - top) * f;
                var body = new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                    GradientStops = { new(Palette.Mix(colour, Colors.Black, .4), 0), new(Palette.Mix(colour, Colors.White, .15), .35), new(Palette.Mix(colour, Colors.Black, .45), 1) }
                };
                c.DrawRectangle(body, null, new Rect(x, y, cw, bottom - y));
                c.DrawEllipse(body, null, new Point(x + cw / 2, bottom), cw / 2, ry);
                c.DrawEllipse(Palette.Brush(Palette.Mix(colour, Colors.White, .4)), null, new Point(x + cw / 2, y), cw / 2, ry);
            }
            c.DrawEllipse(null, rim, new Point(x + cw / 2, top), cw / 2, ry);
            c.DrawLine(rim, new Point(x, top), new Point(x, bottom)); c.DrawLine(rim, new Point(x + cw, top), new Point(x + cw, bottom));
        }
    }

    private void RenderIso(DrawingContext c, double w, double h)
    {
        int n = loads.Count, columns = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(n))), rows = (int)Math.Ceiling(n / (double)columns);
        const double cell = 38, box = 24;
        double floorW = columns * cell, floorD = rows * cell;
        // Fit the floor (and room for the tallest column) into the box.
        double s = Math.Min((w - 8) / ((floorW + floorD) * Lumen.App.Iso.Cos), (h - 6) / ((floorW + floorD) * Lumen.App.Iso.Sin + 100));
        var o = new Point(w / 2 - (floorW - floorD) / 2 * Lumen.App.Iso.Cos * s, h - 4 - (floorW + floorD) * Lumen.App.Iso.Sin * s);
        var line = new Pen(Palette.Brush(Color.FromArgb(40, (Tint ?? ink).R, (Tint ?? ink).G, (Tint ?? ink).B)), 1);
        for (int i = 0; i <= columns; i++) c.DrawLine(line, Lumen.App.Iso.P(i * cell, 0, 0, o, s), Lumen.App.Iso.P(i * cell, floorD, 0, o, s));
        for (int i = 0; i <= rows; i++) c.DrawLine(line, Lumen.App.Iso.P(0, i * cell, 0, o, s), Lumen.App.Iso.P(floorW, i * cell, 0, o, s));
        var order = Enumerable.Range(0, n).OrderBy(i => i % columns + i / columns).ToArray();
        foreach (int i in order)
        {
            double f = double.IsFinite(loads[i]) ? Math.Clamp(loads[i] / 100, 0, 1) : 0;
            var colour = Tint is Color tint ? RedSkin.Tint(Heat(f), tint, OneColour) : Heat(f);
            Lumen.App.Iso.Box(c, (i % columns) * cell + (cell - box) / 2, (i / columns) * cell + (cell - box) / 2, box, box, 6 + f * 94, colour, o, s);
        }
    }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width; if (loads.Count == 0 || w < 10) return;
        if (Heatmap) { RenderHeatmap(c, w); return; }
        if (Iso) { RenderIso(c, w, Bounds.Height); return; }
        if (Tubes) { RenderTubes(c, w); return; }
        if (Cylinders) { RenderCylinders(c, w); return; }
        if (Rings) { RenderRings(c, w); return; }
        if (Cells) { RenderCells(c, w); return; }
        if (Needles) { RenderNeedles(c, w); return; }
        if (LightStyle != null) { RenderLights(c, w); return; }
        int perRow = PerRow(w); double barHeight = BarHeight(w);
        double col = (w - Gap * (perRow - 1)) / perRow;
        double radius = Math.Min(5, col / 2);
        var typeface = new Typeface(Ui.GraphFont, FontStyle.Normal, FontWeight.Medium);
        var number = new Typeface(Ui.GraphFont, FontStyle.Normal, FontWeight.SemiBold);
        double size = Math.Clamp(col * .5, 8, 11);
        var back = Palette.Brush(Color.FromArgb(Math.Max(track.A, (byte)120), track.R, track.G, track.B));
        double peak = NumbersOnly ? loads.Where(double.IsFinite).DefaultIfEmpty(0).Max() : 0;
        for (int i = 0; i < loads.Count; i++)
        {
            double x = (i % perRow) * (col + Gap), top = (i / perRow) * (barHeight + Labels + 6);
            double f = double.IsFinite(loads[i]) ? Math.Clamp(loads[i] / 100, 0, 1) : 0;
            if (NumbersOnly)
                c.DrawRectangle(back, null, new Rect(x, top, col, Labels), radius, radius);
            else
            {
                c.DrawRectangle(back, null, new Rect(x, top, col, barHeight), radius, radius);
                double h = Math.Max(Math.Min(radius * 2, barHeight), barHeight * f);
                c.DrawRectangle(Palette.Brush(Tint is Color tint ? RedSkin.Tint(Heat(f), tint, OneColour) : Heat(f)),
                    null, new Rect(x, top + barHeight - h, col, h), radius, radius);
            }
            void Centered(string text, Typeface face, Color color, double y)
            {
                var ft = new FormattedText(text, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, face, size, Palette.Brush(color));
                double s = ft.Width > col + Gap - 1 ? (col + Gap - 1) / ft.Width : 1;
                using (c.PushTransform(Matrix.CreateTranslation(-(x + col / 2), -y) * Matrix.CreateScale(s, s) * Matrix.CreateTranslation(x + col / 2, y)))
                    c.DrawText(ft, new Point(x + col / 2 - ft.Width / 2, y));
            }
            Centered("C" + (i + 1), typeface, LabelInk is Color li ? li : muted, top + barHeight + 2);
            Centered(double.IsFinite(loads[i]) ? Math.Round(loads[i]).ToString("0") + (NumbersOnly ? " %" : "") : "—", number, NumbersOnly && peak > 0 && loads[i] == peak && Tint is Color highlight ? highlight : ValueInk ?? ink, top + barHeight + 14);
        }
    }

    private void RenderHeatmap(DrawingContext c, double w)
    {
        int perRow = PerRow(w);
        double col = (w - HeatGap * (perRow - 1)) / perRow, cell = HeatCell, nameSize = 8.5, numberSize = 12.5, top0 = 0;
        if (Fill)
        {
            // The arrangement that gives the largest cells (cells at most twice as wide as high), rows filled evenly.
            double h = Bounds.Height, best = -1;
            for (int tried = 1; tried <= loads.Count; tried++)
            {
                int down = (int)Math.Ceiling(loads.Count / (double)tried), across = (int)Math.Ceiling(loads.Count / (double)down);
                double cw = (w - HeatGap * (across - 1)) / across, ch = (h - HeatGap * (down - 1)) / down;
                if (ch < 34 || cw < 34) continue;
                // Empty places in the last row count against an arrangement (16 cores: 4 × 4 or 8 × 2 rather than 6 + 6 + 4).
                double score = Math.Min(cw, ch * 2) * Math.Min(ch, cw * 1.2) * loads.Count / (across * down);
                if (score > best) { best = score; perRow = across; col = cw; cell = Math.Min(ch, cw * 1.2); }
            }
            nameSize = Math.Clamp(cell * .2, 11.5, 15); numberSize = Math.Clamp(cell * .4, 12.5, 34);
            int rows = (int)Math.Ceiling(loads.Count / (double)perRow);
            top0 = Math.Max(0, (h - rows * cell - (rows - 1) * HeatGap) / 2);
        }
        var name = new Typeface(Ui.GraphFont, FontStyle.Normal, FontWeight.Medium);
        var number = new Typeface(Ui.GraphFont, FontStyle.Normal, FontWeight.SemiBold);
        var empty = Color.FromArgb(Math.Max(track.A, (byte)120), track.R, track.G, track.B);
        for (int i = 0; i < loads.Count; i++)
        {
            double x = (i % perRow) * (col + HeatGap), y = top0 + (i / perRow) * (cell + HeatGap);
            // A shorter last row is centred.
            int last = loads.Count - (loads.Count - 1) / perRow * perRow;
            if (Fill && i / perRow == (loads.Count - 1) / perRow && last < perRow) x += (perRow - last) * (col + HeatGap) / 2;
            double f = double.IsFinite(loads[i]) ? Math.Clamp(loads[i] / 100, 0, 1) : 0;
            var heat = Tint is Color tint ? RedSkin.Tint(Heat(f), tint, OneColour) : Heat(f);
            // Idle cores stay a calm dark cell with a hint of colour; the cell fills with colour as the load rises.
            var fill = Palette.Mix(empty, heat, .18 + .72 * Math.Sqrt(f));
            c.DrawRectangle(Palette.Brush(fill), new Pen(Palette.Brush(Color.FromArgb(70, heat.R, heat.G, heat.B)), 1), new Rect(x + .5, y + .5, col - 1, cell - 1), Fill ? 8 : 5, Fill ? 8 : 5);
            void Draw(string text, Typeface face, double size, Color color, double top)
            {
                var ft = new FormattedText(text, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, face, size, Palette.Brush(color));
                double s = ft.Width > col - 4 ? (col - 4) / ft.Width : 1;
                using (c.PushTransform(Matrix.CreateTranslation(-(x + col / 2), -top) * Matrix.CreateScale(s, s) * Matrix.CreateTranslation(x + col / 2, top)))
                    c.DrawText(ft, new Point(x + col / 2 - ft.Width / 2, top));
            }
            double top = Fill ? y + (cell - nameSize * 1.3 - numberSize * 1.25) / 2 : y + 2;
            Draw("C" + (i + 1), name, nameSize, LabelInk ?? Color.FromArgb(190, ink.R, ink.G, ink.B), top);
            Draw(double.IsFinite(loads[i]) ? Math.Round(loads[i]).ToString("0") : "—", number, numberSize, ValueInk ?? ink, Fill ? top + nameSize * 1.3 : y + 13);
        }
    }
}
