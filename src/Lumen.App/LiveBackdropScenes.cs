using System;
using Avalonia;
using Avalonia.Media;

namespace Lumen.App;

/// <summary>
/// 6.2: eight more live backgrounds beside the ocean. Each one reacts to the PC like the ocean does: <c>energy</c> is the
/// load (CPU or graphics, whichever is higher), <c>heat</c> the temperature (0 cool … 1 hot), both gliding.
/// Aurora: the bands sway faster with the load. Stars: they fly past faster with the load, the nebula warms with the heat.
/// Rain: more drops run down the glass with the load. Lava: blobs rise, from orange to red with the heat.
/// Particles: more points link up with the load. Matrix: the signs fall faster with the load.
/// Clouds: they drift, and the sky follows the time of day. Sunset: the grid floor runs with the load.
/// Only shapes and gradients – no blur – so a background costs little.
/// </summary>
public sealed partial class LiveBackdrop
{
    private readonly struct Dot { public readonly double X, Y, Z, S; public Dot(double x, double y, double z, double s) { X = x; Y = y; Z = z; S = s; } }
    private Dot[]? dots;
    private double travel;

    private Dot[] Dots(int count)
    {
        if (dots == null || dots.Length != count)
        {
            var r = new Random(kind.GetHashCode() & 0xFFFF);
            dots = new Dot[count];
            for (int i = 0; i < count; i++) dots[i] = new Dot(r.NextDouble(), r.NextDouble(), r.NextDouble(), r.NextDouble());
        }
        return dots;
    }

    /// <summary>The scene's own clock: how far it has moved (speed follows the load).</summary>
    private void MoveScene(double dt) => travel += dt * (0.25 + 1.6 * energy);

    private static IBrush Vertical(Color top, Color bottom) => new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        GradientStops = { new GradientStop(top, 0), new GradientStop(bottom, 1) }
    };

    private static IBrush Glow(Color c, double alpha) => new RadialGradientBrush
    {
        GradientStops = { new GradientStop(Color.FromArgb((byte)(255 * alpha), c.R, c.G, c.B), 0), new GradientStop(Color.FromArgb(0, c.R, c.G, c.B), 1) }
    };

    private static double Frac(double v) => v - Math.Floor(v);

    private void DrawScene(DrawingContext c, double w, double h)
    {
        var all = new Rect(0, 0, w, h);
        switch (kind)
        {
            case "aurora":
            {
                c.FillRectangle(Vertical(Color.Parse("#020814"), Color.Parse("#061A22")), all);
                foreach (var d in Dots(70)) c.FillRectangle(new SolidColorBrush(Colors.White, 0.25 + 0.5 * d.S), new Rect(d.X * w, d.Y * h, 1.2, 1.2));
                Color[] tones = { Color.Parse("#3CFFAA"), Color.Parse("#50C8FF"), Color.Parse("#AA5AFF"), Color.Parse("#3CFFAA") };
                for (int b = 0; b < 4; b++)
                    for (int layer = 0; layer < 3; layer++)
                    {
                        var g = new StreamGeometry();
                        using (var x = g.Open())
                        {
                            double baseY = h * (0.18 + b * 0.19);
                            for (double px = 0; px <= w + 8; px += 8)
                            {
                                double y = baseY + Math.Sin(px / 46.0 + travel * (1 + b * .3) + b) * (18 + 18 * energy);
                                if (px == 0) x.BeginFigure(new Point(px, y), false); else x.LineTo(new Point(px, y));
                            }
                            x.EndFigure(false);
                        }
                        c.DrawGeometry(null, new Pen(new SolidColorBrush(tones[b], 0.10 + 0.05 * (2 - layer)), 30 - layer * 9, lineCap: PenLineCap.Round), g);
                    }
                break;
            }
            case "stars":
            {
                c.FillRectangle(new SolidColorBrush(Color.Parse("#03030A")), all);
                var nebula = Palette.Mix(Color.Parse("#3C3CC8"), Color.Parse("#C83CA0"), heat);
                c.DrawEllipse(Glow(nebula, 0.45), null, new Point(w * .62, h * .62), w * .9, h * .45);
                var center = new Point(w / 2, h / 2);
                foreach (var d in Dots(160))
                {
                    double z = Frac(d.Z + travel * 0.18);                  // 0 far … 1 near
                    double ang = d.X * Math.PI * 2, dist = (0.05 + d.Y) * Math.Max(w, h) * z * z;
                    var p = new Point(center.X + Math.Cos(ang) * dist, center.Y + Math.Sin(ang) * dist);
                    double streak = 2 + 14 * z * (0.3 + energy);
                    var tail = new Point(p.X - Math.Cos(ang) * streak, p.Y - Math.Sin(ang) * streak);
                    c.DrawLine(new Pen(new SolidColorBrush(Colors.White, 0.2 + 0.7 * z), 0.6 + z), tail, p);
                }
                break;
            }
            case "rain":
            {
                c.FillRectangle(Vertical(Color.Parse("#1B2836"), Color.Parse("#0B121A")), all);
                var bokeh = Palette.Mix(Color.Parse("#FFC878"), Color.Parse("#FF7A3D"), heat);
                var r = Dots(110);
                for (int i = 0; i < 14; i++) c.DrawEllipse(Glow(bokeh, 0.35), null, new Point(r[i].X * w, h * (.55 + .45 * r[i].Y)), 14 + 26 * r[i].S, 14 + 26 * r[i].S);
                int drops = (int)(40 + 70 * energy);
                for (int i = 14; i < 14 + drops && i < r.Length; i++)
                {
                    double y = Frac(r[i].Y + travel * (0.08 + 0.12 * r[i].S)) * (h + 40) - 20, x = r[i].X * w, s = 1.2 + 2.4 * r[i].S;
                    c.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#C8E1FF"), 0.14), s * 0.6), new Point(x, y - 26 * r[i].S), new Point(x, y));
                    c.DrawEllipse(new SolidColorBrush(Color.Parse("#C8E1FF"), 0.45), null, new Point(x, y), s, s * 1.35);
                }
                break;
            }
            case "lava":
            {
                c.FillRectangle(Vertical(Color.Parse("#1A0602"), Color.Parse("#3A0C02")), all);
                var hot = Palette.Mix(Color.Parse("#FFBE3C"), Color.Parse("#FF3C14"), heat);
                foreach (var d in Dots(11))
                {
                    double y = h - Frac(d.Y + travel * (0.04 + 0.05 * d.S)) * (h + 160) + 80;
                    double x = d.X * w + Math.Sin(travel + d.Z * 6) * 14, s = 22 + 46 * d.S;
                    c.DrawEllipse(Glow(hot, 0.9), null, new Point(x, y), s, s * (0.9 + 0.2 * Math.Sin(travel * 2 + d.Z * 9)));
                }
                break;
            }
            case "particles":
            {
                c.FillRectangle(new SolidColorBrush(Color.Parse("#070B14")), all);
                var tone = Palette.Mix(Color.Parse("#5AAAFF"), Color.Parse("#FF8A5A"), heat);
                int count = (int)(26 + 34 * energy);
                var ds = Dots(60);
                var pts = new Point[count];
                for (int i = 0; i < count; i++)
                    pts[i] = new Point((ds[i].X + Math.Sin(travel * 0.6 + ds[i].Z * 9) * .04) * w, (ds[i].Y + Math.Cos(travel * 0.5 + ds[i].S * 9) * .04) * h);
                double reach = 70;
                for (int i = 0; i < count; i++)
                    for (int j = i + 1; j < count; j++)
                    {
                        double dd = Math.Sqrt(Math.Pow(pts[i].X - pts[j].X, 2) + Math.Pow(pts[i].Y - pts[j].Y, 2));
                        if (dd < reach) c.DrawLine(new Pen(new SolidColorBrush(tone, 0.45 * (1 - dd / reach)), 0.8), pts[i], pts[j]);
                    }
                foreach (var p in pts) c.DrawEllipse(new SolidColorBrush(tone), null, p, 1.8, 1.8);
                break;
            }
            case "matrix":
            {
                c.FillRectangle(new SolidColorBrush(Color.Parse("#020804")), all);
                const double step = 15;
                int columns = (int)(w / 13) + 1;
                var ds = Dots(Math.Max(1, columns));
                var face = new Typeface("Consolas");
                for (int col = 0; col < columns; col++)
                {
                    var d = ds[col];
                    int length = 8 + (int)(d.S * 18);
                    double head = Frac(d.Y + travel * (0.12 + 0.1 * d.Z)) * (h + length * step);
                    for (int k = 0; k < length; k++)
                    {
                        double y = head - k * step;
                        if (y < -step || y > h + step) continue;
                        char glyph = (char)(0x30A0 + (int)(Frac(d.X * 97 + k * 0.37 + Math.Floor(travel * 3) * 0.13) * 90));
                        var brush = new SolidColorBrush(k == 0 ? Color.Parse("#D8FFE0") : Color.Parse("#28FF78"), k == 0 ? 0.9 : 0.75 * (1 - (double)k / length));
                        c.DrawText(new FormattedText(glyph.ToString(), System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, 12, brush), new Point(col * 13, y));
                    }
                }
                break;
            }
            case "clouds":
            {
                // The sky follows the time of day: night blue, morning, day, evening.
                double hour = DateTime.Now.TimeOfDay.TotalHours;
                (Color top, Color bottom) sky = hour < 6 || hour >= 21 ? (Color.Parse("#060B1A"), Color.Parse("#16264A"))
                    : hour < 9 ? (Color.Parse("#3A5A8C"), Color.Parse("#F2B48C"))
                    : hour < 18 ? (Color.Parse("#1C3D6E"), Color.Parse("#8FB3D9"))
                    : (Color.Parse("#2A1E4A"), Color.Parse("#E88A5A"));
                c.FillRectangle(Vertical(sky.top, sky.bottom), all);
                bool night = hour < 6 || hour >= 21;
                foreach (var d in Dots(9))
                {
                    double x = Frac(d.X + travel * (0.015 + 0.02 * d.S)) * (w + 160) - 80, y = h * (0.08 + 0.85 * d.Y);
                    for (int puff = 0; puff < 5; puff++)
                    {
                        double s = 18 + 16 * d.Z + (puff % 2) * 6;
                        c.DrawEllipse(Glow(night ? Color.Parse("#8C96B4") : Colors.White, night ? 0.25 : 0.55), null, new Point(x + puff * 20, y + Math.Sin(puff) * 6), s * 1.4, s);
                    }
                }
                break;
            }
            case "sunset":
            {
                double horizon = h * 0.58;
                c.FillRectangle(Vertical(Color.Parse("#1A0530"), Color.Parse("#4A0C58")), new Rect(0, 0, w, horizon));
                c.FillRectangle(new SolidColorBrush(Color.Parse("#07020E")), new Rect(0, horizon, w, h - horizon));
                double sun = Math.Min(w, h) * 0.24;
                using (c.PushClip(new Rect(0, 0, w, horizon)))
                using (c.PushOpacity(0.6))
                {
                    c.DrawEllipse(Vertical(Color.Parse("#FFD23A"), Color.Parse("#FF3FA8")), null, new Point(w / 2, horizon - sun * 0.35), sun, sun);
                    for (int i = 0; i < 5; i++)
                        c.FillRectangle(new SolidColorBrush(Color.Parse("#4A0C58")), new Rect(w / 2 - sun, horizon - sun * 0.35 + sun * (0.1 + i * 0.16), sun * 2, 2 + i * 1.4));
                }
                var pen = new Pen(new SolidColorBrush(Color.FromArgb(120, 255, 79, 216)), 1.2);
                for (int j = -12; j <= 12; j++) c.DrawLine(pen, new Point(w / 2 + j * w * 0.03, horizon), new Point(w / 2 + j * w * 0.22, h));
                double shift = Frac(travel * 0.5);
                for (int k = 0; k < 12; k++)
                {
                    double t = (k + shift) / 12.0, y = horizon + (h - horizon) * t * t;
                    c.DrawLine(pen, new Point(0, y), new Point(w, y));
                }
                break;
            }
        }
    }
}
