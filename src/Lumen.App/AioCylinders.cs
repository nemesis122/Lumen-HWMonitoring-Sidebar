using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Glass Cylinders (6.0, animated): every part a glass cylinder filled to its reading, the pump in cyan. Five arrangements:
/// Tall Rack (a row on a shelf and a list of the values), Staggered (processor and graphics on the upper shelf with value tags,
/// the rest below), Horizontal (a lying cylinder per part), Dual Wall (two large cylinders with the values inside, small ones
/// below) and Cross Section (the processor as one large cylinder cut open, tiles below). Above 90 °C processor and graphics
/// turn red. The cores are small cylinders too. Every number is bound to its sensor.
/// </summary>
public sealed partial class AioTile
{
    private static readonly Color PumpColour = Color.Parse("#12A4B4"); // 6.2 audit: deeper teal, so the white value on the liquid stays readable

    private Control? CylinderCores()
    {
        if (lastCoreLoads.Count < 2 || !AioReadings.Selected(settings, "aio.cpu.coreloads") || Rs("CPU").Length == 0) return null;
        coreBars = GlassLower ? GlassCores() : new AioCoreBars(nInk, nLabel, nTrack) { Loads = lastCoreLoads, Tag = "graphic" }; // 6.3.1: bars, as in the other designs
        TextColours.Bind(coreBars, "aio.cpu.coreloads");
        var caption = NText(L.T("CPU cores").ToUpperInvariant(), 10.5, nLabel, true); caption.LetterSpacing = 1.6; TextFonts.Mark(caption, TextRole.Title);
        return Stack(8, caption, coreBars);
    }

    // 6.2: a soft dark shadow under the white texts that stand on the light liquid surface (cyan, lilac: about 1.4 : 1 without it).
    private static Avalonia.Media.DropShadowEffect Shade() => new() { BlurRadius = 5, OffsetX = 0, OffsetY = 1, Color = Color.FromArgb(230, 0, 0, 0) };

    private void CylinderTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top, NeoDesigns.Family? layout = null)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        // The pump joins the parts (only a reading called "Pump": another fan must not move up when it is switched off).
        var parts = items.Select(i => (i.R, i.Caption, i.Art, Tint: NAcc(i.Colour))).ToList();
        if (Rs("Cooling").FirstOrDefault(r => r.Label.Contains("Pump", StringComparison.OrdinalIgnoreCase)) is { } pump)
        { parts.Add((pump, "Pump", "pump", PumpColour)); top.Add(pump.Key); }
        if (parts.Count == 0) return;

        TextBlock Caption(string text, Color colour, double size = 10.5)
        {
            var t = NText(text.ToUpperInvariant(), size, colour, true); t.TextTrimming = TextTrimming.CharacterEllipsis; t.LetterSpacing = 1.6; t.Effect = Shade(); return t;
        }
        Control Centred(Control c) { c.HorizontalAlignment = HorizontalAlignment.Center; return c; }
        TextBlock Value(AioReading r, double size)
        {
            var t = GValue(r, size); t.Effect = Shade();
            if (r.Group == "Cooling") { formats[t] = row => row.Number.HasValue ? Format.Number(row.Number) + " rpm" : "—"; t.Text = formats[t](r); }
            return t;
        }
        // A cylinder bound to its reading; processor and graphics warn above 90 °C.
        ArtGlassCylinder Cylinder((AioReading R, string Caption, string Art, Color Tint) p, int seed, double w, double h, bool lying = false, bool cut = false, bool marks = false)
        {
            var art = new ArtGlassCylinder(p.Tint, seed, lying, cut) { Width = w, Height = h, Marks = marks };
            bool hot = p.Art is "cpu" or "gpu";
            void Read(AioReading? row) { art.Set(row?.Fraction); if (hot) art.Warn = Celsius(row) >= 90; }
            Read(p.R); watchers.Add((p.R.Key, Read));
            if (p.Art is "cpu" or "gpu") Busy((p.R, p.Caption, p.Art, 0), a => art.Activity = a);
            return art;
        }
        Control Sized(Control c, double w, double h) => new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = w, Height = h, Child = c };
        Border Shelf() => new()
        {
            Height = 12, CornerRadius = new CornerRadius(3), Margin = new Thickness(0, -4, 0, 0), Tag = "graphic",
            Background = BlackDraw.V(Color.Parse("#3A3F4A"), Color.Parse("#14161B")), BorderBrush = Palette.Brush(Color.Parse("#4A505C")), BorderThickness = new Thickness(0, 1, 0, 0)
        };
        Border Glass(Control child) => new()
        {
            CornerRadius = new CornerRadius(14), Padding = new Thickness(10, 10), Child = child,
            Background = BlackDraw.V(SeeThrough(Color.Parse("#121722")), SeeThrough(Color.Parse("#080A0F"))), BorderBrush = Palette.Brush(Color.Parse("#232A35")), BorderThickness = new Thickness(1)
        };
        Control Dot(Color colour) => new Border { Width = 7, Height = 7, CornerRadius = new CornerRadius(4), Background = Palette.Brush(colour), VerticalAlignment = VerticalAlignment.Center, Tag = "graphic" };

        var cpu = parts.FirstOrDefault(p => p.Art == "cpu"); var gpu = parts.FirstOrDefault(p => p.Art == "gpu");
        var heads = new[] { cpu, gpu }.Where(p => p.R != null).ToList();
        var rest = parts.Where(p => !heads.Contains(p)).ToList();
        var body = Stack(10);
        switch (layout ?? Fam)
        {
            case NeoDesigns.Family.CylRack:
            {
                // A row of tall cylinders on a shelf, the values listed below.
                var row = new Grid { Height = 210 * g };
                for (int k = 0; k < parts.Count; k++)
                {
                    row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                    var cyl = Sized(Cylinder(parts[k], k, 46, 200, marks: true), 52 * g, 200 * g); cyl.VerticalAlignment = VerticalAlignment.Bottom;
                    Grid.SetColumn(cyl, k); row.Children.Add(cyl);
                }
                var list = Stack(7, parts.Select(p =>
                {
                    var bar = new Border { Width = 3, Height = 14, CornerRadius = new CornerRadius(1), Background = Palette.Brush(p.Tint), VerticalAlignment = VerticalAlignment.Center, Tag = "graphic" };
                    var line = Ui.Columns("Auto,Auto,*,Auto", Dot(p.Tint), bar, Caption(p.Caption, nInk, 12), FitRight(Value(p.R, 16))); line.ColumnSpacing = 6;
                    return (Control)line;
                }).ToArray());
                body.Children.Add(Glass(Stack(0, row, Shelf())));
                body.Children.Add(Glass(list));
                break;
            }
            case NeoDesigns.Family.CylStaggered:
            {
                // Processor and graphics on the upper shelf with a value tag each; chips with the other values; the other cylinders below.
                Control Tag((AioReading R, string Caption, string Art, Color Tint) p) => Centred(new Border
                {
                    CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 3), BorderThickness = new Thickness(1), BorderBrush = Palette.Brush(Color.Parse("#3A4250")),
                    Background = Palette.Brush(SeeThrough(Color.Parse("#0B0E14"))), Child = Stack(0, Centred(Caption(p.Caption, nInk, 10)), Centred(Fit(Value(p.R, 18))))
                });
                var upper = heads.Count > 0 ? heads : parts.Take(2).ToList();
                var lower = parts.Where(p => !upper.Contains(p)).ToList();
                var shelf = NGrid(upper.Select((p, k) => (Control)Stack(6, Tag(p), Centred(Sized(Cylinder(p, k, 70, 130), 76 * g, 130 * g)))).ToArray(), Math.Max(1, upper.Count), 10);
                var block = Stack(0, shelf, Shelf());
                if (lower.Count > 0)
                {
                    var chips = lower.Select(p => (Control)new Border
                    {
                        CornerRadius = new CornerRadius(6), Padding = new Thickness(6, 3), BorderThickness = new Thickness(1), BorderBrush = Palette.Brush(Color.Parse("#2A303B")),
                        Child = Centred(Ui.Row(4, Caption(p.Caption, nLabel, 9.5), Value(p.R, 12)))
                    }).ToArray();
                    block.Children.Add(new Border { Margin = new Thickness(0, 8), Child = NGrid(chips, Math.Min(3, chips.Length), 6) });
                    var cylinders = NGrid(lower.Select((p, k) => Centred(Sized(Cylinder(p, k + 2, 64, 110), 68 * g, 110 * g))).ToArray(), Math.Min(3, lower.Count), 8);
                    block.Children.Add(cylinders); block.Children.Add(Shelf());
                }
                body.Children.Add(Glass(block));
                break;
            }
            case NeoDesigns.Family.CylHorizontal:
            {
                // One panel per part: name and value, a lying cylinder underneath.
                for (int k = 0; k < parts.Count; k++)
                {
                    var p = parts[k];
                    var head = Ui.Columns("Auto,*,Auto", Dot(p.Tint), Caption(p.Caption, nLabel, 10.5), FitRight(Value(p.R, 19))); head.ColumnSpacing = 6;
                    var cyl = Cylinder(p, k, 280, 34, lying: true); cyl.Width = double.NaN; cyl.Height = 34 * g;
                    body.Children.Add(Glass(Stack(8, head, cyl)));
                }
                break;
            }
            case NeoDesigns.Family.CylDual:
            {
                // Two large cylinders with the values inside; the other parts as small ones with their values inside.
                Control Inside((AioReading R, string Caption, string Art, Color Tint) p, int seed, double w, double h, double text)
                {
                    var face = Stack(0, Centred(Caption(p.Caption, Colors.White, Math.Max(10, text * .38))), Centred(Fit(Value(p.R, text))));
                    face.VerticalAlignment = VerticalAlignment.Top; face.Margin = new Thickness(4, h * .26, 4, 0);
                    return Centred(Sized(new Grid { Width = w, Height = h, Children = { Cylinder(p, seed, w, h, marks: true), face } }, w * g, h * g));
                }
                var big = heads.Count > 0 ? heads : parts.Take(2).ToList();
                var small = parts.Where(p => !big.Contains(p)).ToList();
                body.Children.Add(NGrid(big.Select((p, k) => Inside(p, k, 140, 230, 30)).ToArray(), Math.Max(1, big.Count), 8));
                if (small.Count > 0) body.Children.Add(NGrid(small.Select((p, k) => Inside(p, k + 2, 92, 120, 17)).ToArray(), Math.Min(3, small.Count), 8));
                body.Children.Insert(0, new Border { Height = 2 });
                break;
            }
            default: // CylCross
            {
                // The processor as one large cylinder cut open, its value inside; the other parts as tiles with a bar.
                // Only the processor takes the large cylinder: without it (switched off) the others stay tiles, nothing moves up.
                var main = cpu;
                if (main.R != null)
                {
                    var face = Stack(0, Centred(Caption(main.Caption, Colors.White, 12)), Centred(Fit(Value(main.R, 44))));
                    face.VerticalAlignment = VerticalAlignment.Top; face.Margin = new Thickness(20, 110, 20, 0);
                    body.Children.Add(Glass(Centred(Sized(new Grid { Width = 260, Height = 290, Children = { Cylinder(main, 0, 260, 290, cut: true), face } }, 260 * g, 290 * g))));
                }
                var tiles = parts.Where(p => main.R == null || !ReferenceEquals(p.R, main.R)).Select(p =>
                {
                    var meter = new AioMeter(p.Tint, nTrack, 0) { Height = 4 }; meters.Add((p.R.Key, meter));
                    var head = Ui.Columns("Auto,*", Dot(p.Tint), Caption(p.Caption, nLabel, 9.5)); head.ColumnSpacing = 5;
                    return (Control)Glass(Stack(4, head, FitLeft(Value(p.R, 20)), meter));
                }).ToArray();
                if (tiles.Length > 0) body.Children.Add(NGrid(tiles, Math.Min(2, tiles.Length), 8));
                break;
            }
        }
        content.Children.Add(new Border { Tag = "aio-section", Child = body });
    }
}
