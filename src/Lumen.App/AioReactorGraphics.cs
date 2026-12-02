using Avalonia;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Reactor Core (6.0): rings inside one another round a glowing core, each ring closed along its reading. As full circles
/// (Rings, Twin Core, Satellites, Column) or as half arcs (Arc Stack). The rings glide to their readings; with full motion a
/// light runs along every ring, the core breathes and a fine scale turns round the outside. A warning ring (above 90 °C)
/// turns red.
/// </summary>
public sealed class ArtReactor : ArtMotion
{
    public static readonly Color WarnColour = Color.Parse("#FF3B3B");
    private sealed class Ring { public Color Colour; public double Level, Target; public bool First = true, Warn; }
    private readonly List<Ring> rings = new();

    public ArtReactor(Color core, int seed = 0) : base(core, seed, 0) { }
    /// <summary>Half arcs from left to right instead of full circles.</summary>
    public bool Arch { get; init; }
    /// <summary>The glowing disc in the middle (null: none).</summary>
    public Color? Core { get; set; }
    /// <summary>Ring width as a share of the radius.</summary>
    public double Thickness { get; init; } = .085;
    /// <summary>Space between rings as a share of the radius.</summary>
    public double Spacing { get; init; } = .05;
    /// <summary>A fine turning scale round the outside.</summary>
    public bool Scale { get; init; } = true;
    /// <summary>Size of the core as a share of the radius.</summary>
    public double CoreSize { get; init; } = .3;

    public int Add(Color colour) { rings.Add(new Ring { Colour = colour }); InvalidateVisual(); return rings.Count - 1; }

    public void Set(int ring, double? fraction)
    {
        var r = rings[ring];
        r.Target = Math.Clamp(fraction is double f && double.IsFinite(f) ? f : 0, 0, 1);
        if (r.First || !Motion.Enabled) { r.Level = r.Target; r.First = false; }
        InvalidateVisual();
    }

    public void Warn(int ring, bool warn) { if (rings[ring].Warn == warn) return; rings[ring].Warn = warn; InvalidateVisual(); }
    public bool Warning(int ring) => rings[ring].Warn;
    public double RingLevel(int ring) => rings[ring].Level;

    protected override void Glide(double dt) { foreach (var r in rings) r.Level = Toward(r.Level, r.Target, dt); }

    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 12) return;
        double R = Arch ? Math.Min(w / 2, h - 4) - 2 : Math.Min(w, h) / 2 - 2;
        var centre = Arch ? new Point(w / 2, h - 4 - R * .02) : new Point(w / 2, h / 2);
        double from = Arch ? Math.PI : -Math.PI / 2, sweep = Arch ? Math.PI : Math.PI * 2;
        if (Scale && !Arch)
        {
            var tick = new Pen(BlackDraw.B(Color.FromArgb(40, 255, 255, 255)), 1);
            for (int k = 0; k < 48; k++)
            {
                double a = k * Math.PI * 2 / 48 + Phase * .05, inner = R * (k % 4 == 0 ? .955 : .975);
                c.DrawLine(tick, new Point(centre.X + inner * Math.Cos(a), centre.Y + inner * Math.Sin(a)), new Point(centre.X + R * Math.Cos(a), centre.Y + R * Math.Sin(a)));
            }
        }
        double t = Math.Max(2.5, R * Thickness), outer = R * (Scale && !Arch ? .9 : 1) - t / 2;
        for (int i = 0; i < rings.Count; i++)
        {
            var ring = rings[i]; double r = outer - i * (t + R * Spacing); if (r < t) break;
            var colour = ring.Warn ? WarnColour : ring.Colour;
            c.DrawGeometry(null, new Pen(BlackDraw.B(Color.FromArgb(26, 255, 255, 255)), t) { LineCap = PenLineCap.Round }, BlackDraw.Arc(centre, r, from, sweep));
            double f = ring.Level; if (f <= .004) continue;
            c.DrawGeometry(null, new Pen(BlackDraw.B(BlackDraw.A(colour, .22)), t + 5) { LineCap = PenLineCap.Round }, BlackDraw.Arc(centre, r, from, sweep * f));
            c.DrawGeometry(null, new Pen(BlackDraw.B(colour), t) { LineCap = PenLineCap.Round }, BlackDraw.Arc(centre, r, from, sweep * f));
            // A light running along the filled part of the ring.
            double run = ((Phase * .16 + i * .23) % 1 + 1) % 1, a = from + sweep * f * run;
            c.DrawEllipse(BlackDraw.B(Color.FromArgb(150, 255, 255, 255)), null, new Point(centre.X + r * Math.Cos(a), centre.Y + r * Math.Sin(a)), t * .28, t * .28);
        }
        if (Core is Color core)
        {
            bool warn = rings.Count > 0 && rings[0].Warn; var tone = warn ? WarnColour : core;
            double rc = R * CoreSize, breathe = 1 + .06 * Math.Sin(Phase * 1.1);
            c.DrawEllipse(new RadialGradientBrush { GradientStops = { new(BlackDraw.A(tone, .45), 0), new(BlackDraw.A(tone, 0), 1) } }, null, centre, rc * 1.7 * breathe, rc * 1.7 * breathe);
            c.DrawEllipse(new RadialGradientBrush
            {
                GradientOrigin = new RelativePoint(.4, .35, RelativeUnit.Relative),
                GradientStops = { new(Palette.Mix(tone, Colors.White, .35), 0), new(tone, .6), new(Palette.Mix(tone, Colors.Black, .3), 1) }
            }, new Pen(BlackDraw.B(Palette.Mix(tone, Colors.White, .45)), 1.2), centre, rc, rc);
        }
    }
}
