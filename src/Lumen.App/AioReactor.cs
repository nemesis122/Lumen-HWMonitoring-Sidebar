using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Reactor Core (6.0, animated): every part a ring round a glowing core, the pump in cyan. Rings (all parts as rings inside
/// one another), Twin Core (processor and graphics as double rings for temperature and load, small rings below), Arc Stack
/// (half arcs and value boxes), Satellites (the processor in the middle, the other parts orbiting it) and Column (a ring, a
/// bar and the value per part). Above 90 °C processor and graphics turn red. The cores are small rings too.
/// </summary>
public sealed partial class AioTile
{
    private Control? ReactorCores()
    {
        if (lastCoreLoads.Count < 2 || !AioReadings.Selected(settings, "aio.cpu.coreloads") || Rs("CPU").Length == 0) return null;
        coreBars = GlassLower ? GlassCores() : new AioCoreBars(nInk, nLabel, nTrack) { Loads = lastCoreLoads, Tag = "graphic" }; // 6.3.1: bars, as in the other designs
        TextColours.Bind(coreBars, "aio.cpu.coreloads");
        var caption = NText(L.T("CPU cores").ToUpperInvariant(), 10.5, nLabel, true); caption.LetterSpacing = 1.6; TextFonts.Mark(caption, TextRole.Title);
        return Stack(8, caption, coreBars);
    }

    private void ReactorTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top, NeoDesigns.Family? layout = null)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        var parts = items.Select(i => (i.R, i.Caption, i.Art, Tint: NAcc(i.Colour))).ToList();
        if (Rs("Cooling").FirstOrDefault(r => r.Label.Contains("Pump", StringComparison.OrdinalIgnoreCase)) is { } pump)
        { parts.Add((pump, "Pump", "pump", PumpColour)); top.Add(pump.Key); }
        if (parts.Count == 0) return;

        TextBlock Caption(string text, Color colour, double size = 10.5)
        {
            var t = NText(text.ToUpperInvariant(), size, colour, true); t.TextTrimming = TextTrimming.CharacterEllipsis; t.LetterSpacing = 1.4; return t;
        }
        Control Centred(Control c) { c.HorizontalAlignment = HorizontalAlignment.Center; return c; }
        TextBlock Value(AioReading r, double size)
        {
            var t = GValue(r, size);
            if (r.Group == "Cooling") { formats[t] = row => row.Number.HasValue ? Format.Number(row.Number) : "—"; t.Text = formats[t](r); }
            return t;
        }
        Border Glass(Control child) => new()
        {
            CornerRadius = new CornerRadius(14), Padding = new Thickness(10), Child = child,
            Background = BlackDraw.V(SeeThrough(Color.Parse("#121722")), SeeThrough(Color.Parse("#080A0F"))), BorderBrush = Palette.Brush(Color.Parse("#232A35")), BorderThickness = new Thickness(1)
        };
        Control Sized(Control c, double size) => new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = size * g, Height = size * g, Child = c };
        // A ring bound to a reading; processor and graphics temperatures warn above 90 °C.
        void Ring(ArtReactor art, AioReading r, Color colour, bool warns)
        {
            int index = art.Add(colour);
            void Read(AioReading? row) { art.Set(index, row?.Fraction); if (warns) art.Warn(index, Celsius(row) >= 90); }
            Read(r); watchers.Add((r.Key, Read));
        }
        void Part(ArtReactor art, (AioReading R, string Caption, string Art, Color Tint) p) => Ring(art, p.R, p.Tint, p.Art is "cpu" or "gpu");
        // Temperature and load of processor or graphics as two rings.
        void Twin(ArtReactor art, (AioReading R, string Caption, string Art, Color Tint) p)
        {
            Part(art, p);
            var load = p.Art == "cpu" ? R("load") : p.Art == "gpu" ? R("load", "GPU", p.R.Device) : null;
            if (load != null && load.Key != p.R.Key) Ring(art, load, Palette.Mix(p.Tint, Colors.White, .3), false);
            if (p.Art is "cpu" or "gpu") Busy((p.R, p.Caption, p.Art, 0), a => art.Activity = a);
        }
        Control Face(Control art, double size, params Control[] inside)
        {
            var text = Stack(0, inside); text.VerticalAlignment = VerticalAlignment.Center; text.HorizontalAlignment = HorizontalAlignment.Center;
            text.MaxWidth = size * .62;
            var grid = new Grid { Width = size, Height = size, Children = { art, text } };
            return Centred(Sized(grid, size));
        }

        var cpu = parts.FirstOrDefault(p => p.Art == "cpu"); var gpu = parts.FirstOrDefault(p => p.Art == "gpu");
        var heads = new[] { cpu, gpu }.Where(p => p.R != null).ToList();
        var body = Stack(10);
        switch (layout ?? Fam)
        {
            case NeoDesigns.Family.RxRings:
            {
                // Every part a ring, outside in; the processor temperature in the core; the values listed below.
                var art = new ArtReactor(NAcc(0), 1) { Width = 300, Height = 300, Thickness = .07, Spacing = .04, Core = cpu.R != null ? cpu.Tint : null, CoreSize = .17 };
                foreach (var p in parts.Take(7)) Part(art, p);
                if (cpu.R != null) Busy((cpu.R, cpu.Caption, cpu.Art, 0), a => art.Activity = a);
                body.Children.Add(cpu.R != null ? Face(art, 300, Centred(Fit(Value(cpu.R, 26)))) : Centred(Sized(art, 300)));
                // The processor's value is in the core; the legend names the others (no value twice).
                var legend = parts.Where(p => cpu.R == null || !ReferenceEquals(p.R, cpu.R)).Select(p =>
                {
                    var line = Ui.Columns("Auto,*", Caption(p.Caption, p.Tint, 10), FitLeft(Value(p.R, 13))); line.ColumnSpacing = 4; return (Control)line;
                }).ToArray();
                if (legend.Length > 0) body.Children.Add(NGrid(legend, Math.Min(3, legend.Length), 6));
                body = Stack(0, Glass(body));
                break;
            }
            case NeoDesigns.Family.RxTwin:
            {
                // Processor and graphics: temperature and load as a double ring round the core; the others as small rings.
                var big = heads.Count > 0 ? heads : parts.Take(1).ToList();
                var rest = parts.Where(p => !big.Contains(p)).ToList();
                body.Children.Add(NGrid(big.Select((p, k) =>
                {
                    var art = new ArtReactor(p.Tint, k) { Width = 150, Height = 150, Thickness = .1, Spacing = .05, Scale = false, Core = p.Tint, CoreSize = .3 };
                    Twin(art, p);
                    return (Control)Stack(4, Face(art, 150, Centred(Fit(Value(p.R, 22)))), Centred(Caption(p.Caption, nLabel, 11)));
                }).ToArray(), Math.Max(1, big.Count), 8));
                if (rest.Count > 0)
                    body.Children.Add(NGrid(rest.Select((p, k) =>
                    {
                        var art = new ArtReactor(p.Tint, k + 2) { Width = 96, Height = 96, Thickness = .12, Scale = false };
                        Part(art, p);
                        return Face(art, 96, Centred(Fit(Value(p.R, 17))), Centred(Caption(p.Caption, nLabel, 10.5)));
                    }).ToArray(), Math.Min(3, rest.Count), 8));
                body = Stack(0, Glass(body));
                break;
            }
            case NeoDesigns.Family.RxArc:
            {
                // Half arcs inside one another, the processor's core at the foot; a box with the value of every part.
                var art = new ArtReactor(NAcc(0), 1) { Width = 300, Height = 170, Arch = true, Thickness = .085, Spacing = .045, Core = cpu.R != null ? cpu.Tint : null, CoreSize = .17 };
                foreach (var p in parts.Take(6)) Part(art, p);
                if (cpu.R != null) Busy((cpu.R, cpu.Caption, cpu.Art, 0), a => art.Activity = a);
                var scene = new Grid { Width = 300, Height = 170, Children = { art } };
                body.Children.Add(Centred(new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = 300 * g, Child = scene }));
                var boxes = parts.Select(p => (Control)new Border
                {
                    CornerRadius = new CornerRadius(8), Padding = new Thickness(4, 5), BorderThickness = new Thickness(1), BorderBrush = Palette.Brush(BlackDraw.A(p.Tint, .45)),
                    Background = Palette.Brush(SeeThrough(Color.Parse("#0B0E14"))), Child = Stack(0, Centred(Fit(Value(p.R, 16))), Centred(Fit(Caption(p.Caption, nLabel, 10.5))))
                }).ToArray();
                body.Children.Add(NGrid(boxes, Math.Min(5, boxes.Length), 5));
                body = Stack(0, Glass(body));
                break;
            }
            case NeoDesigns.Family.RxSatellites:
            {
                // The processor in the middle (temperature and load), the other parts as small rings orbiting it.
                var centre = cpu.R != null ? cpu : parts[0];
                var orbit = parts.Where(p => !ReferenceEquals(p.R, centre.R)).ToList();
                var shown = orbit.Take(6).ToList(); var spare = orbit.Skip(6).ToList();
                var canvas = new Canvas { Width = 320, Height = 300 };
                var core = new ArtReactor(centre.Tint, 1) { Width = 150, Height = 150, Thickness = .09, Spacing = .05, Core = centre.Tint, CoreSize = .3 };
                Twin(core, centre);
                var face = Face(core, 150, Centred(Fit(Value(centre.R, 24))));
                Canvas.SetLeft(face, 85); Canvas.SetTop(face, 75); canvas.Children.Add(face);
                var angles = new[] { -120.0, -20, 160, 60, -70, 115 };
                for (int k = 0; k < shown.Count; k++)
                {
                    var p = shown[k]; double a = angles[k] * Math.PI / 180, size = 64;
                    var art = new ArtReactor(p.Tint, k + 2) { Width = size, Height = size, Thickness = .13, Scale = false };
                    Part(art, p);
                    var moon = Stack(1, Face(art, size, Centred(Fit(Value(p.R, 13)))), Centred(Caption(p.Caption, p.Tint, 10.5)));
                    moon.Width = 76;
                    Canvas.SetLeft(moon, 160 + 118 * Math.Cos(a) - 38); Canvas.SetTop(moon, 150 + 112 * Math.Sin(a) - 38); canvas.Children.Add(moon);
                }
                body.Children.Add(Centred(new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = 320 * g, Child = canvas }));
                if (spare.Count > 0)
                    body.Children.Add(NGrid(spare.Select(p => (Control)Stack(0, Caption(p.Caption, p.Tint, 10), FitLeft(Value(p.R, 16)))).ToArray(), Math.Min(3, spare.Count), 8));
                body = Stack(0, Glass(body));
                break;
            }
            default: // RxColumn
            {
                // A row per part: a small reactor ring, name and bar, the value large on the right.
                var rows = parts.Select((p, k) =>
                {
                    var art = new ArtReactor(p.Tint, k) { Width = 46, Height = 46, Thickness = .16, Scale = false, Core = p.Tint, CoreSize = .3 };
                    Part(art, p);
                    var meter = new AioMeter(p.Tint, nTrack, 0) { Height = 5 }; meters.Add((p.R.Key, meter));
                    var middle = Stack(5, Caption(p.Caption, nInk, 11), meter); middle.VerticalAlignment = VerticalAlignment.Center;
                    var value = FitRight(Value(p.R, 24)); value.VerticalAlignment = VerticalAlignment.Center;
                    var row = Ui.Columns("Auto,*,Auto", Sized(art, 46), middle, value); row.ColumnSpacing = 10;
                    return (Control)row;
                }).ToArray();
                body = Stack(0, Glass(Stack(12, rows)));
                break;
            }
        }
        content.Children.Add(new Border { Tag = "aio-section", Child = body });
    }
}
