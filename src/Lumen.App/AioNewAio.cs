using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// New AIO designs (6.0, animated): Reactor, Cockpit, Power Cells, Glass Cylinders, Nixie, Thermometer, Lava Tower, Solar
/// System, Energy Cans and Coffee. Each has a picture of its own on top, in a background of its own colour; the usual panels
/// follow below. Reactor, Power Cells and Glass Cylinders use the drawings of Reactor Core, Energy Cells and Glass Cylinders.
/// </summary>
public sealed partial class AioTile
{
    private Control? NewAioCores()
    {
        if (lastCoreLoads.Count < 2 || !AioReadings.Selected(settings, "aio.cpu.coreloads") || Rs("CPU").Length == 0) return null;
        var bars = Fam switch
        {
            NeoDesigns.Family.AioRx => new AioCoreBars(nInk, nLabel, nTrack) { Rings = true },
            NeoDesigns.Family.AioCockpit => new AioCoreBars(nInk, nLabel, nTrack) { Needles = true },
            NeoDesigns.Family.AioPower or NeoDesigns.Family.AioCans or NeoDesigns.Family.AioLava => new AioCoreBars(nInk, nLabel, nTrack) { Cells = true },
            NeoDesigns.Family.AioCyl or NeoDesigns.Family.AioCoffee => new AioCoreBars(nInk, nLabel, nTrack) { Cylinders = true },
            NeoDesigns.Family.AioThermo => new AioCoreBars(nInk, nLabel, nTrack) { LightStyle = "neon" },
            NeoDesigns.Family.AioSolar => new AioCoreBars(nInk, nLabel, nTrack) { LightStyle = "bulbs" },
            _ => new AioCoreBars(nInk, nLabel, nTrack) { LightStyle = "leds", Tint = Color.Parse("#FF8A2A") }
        };
        bars.Loads = lastCoreLoads; bars.Tag = "graphic"; coreBars = bars;
        TextColours.Bind(coreBars, "aio.cpu.coreloads");
        var caption = NText(L.T("Cores").ToUpperInvariant(), 10.5, nLabel, true); caption.LetterSpacing = 1.6; TextFonts.Mark(caption, TextRole.Title);
        return Stack(8, caption, coreBars);
    }

    private void NewAioTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top)
    {
        switch (Fam)
        {
            case NeoDesigns.Family.AioRx: ReactorTop(items, top, NeoDesigns.Family.RxTwin); return;
            case NeoDesigns.Family.AioPower: CellsTop(items, top, NeoDesigns.Family.CellDual); return;
            case NeoDesigns.Family.AioCyl: CylinderTop(items, top, NeoDesigns.Family.CylDual); return;
        }
        double g = settings.ActiveWidget?.Graphics ?? 1;
        var parts = items.Select(i => (i.R, i.Caption, i.Art, Tint: NAcc(i.Colour))).ToList();
        if (Rs("Cooling").FirstOrDefault(r => r.Label.Contains("Pump", StringComparison.OrdinalIgnoreCase)) is { } pump)
        { parts.Add((pump, "Pump", "pump", Fam == NeoDesigns.Family.AioNixie ? NAcc(0) : PumpColour)); top.Add(pump.Key); }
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
        Control Sized(Control c, double w, double h) => new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = w * g, Height = h * g, Child = c };
        void Bind(ArtMotion art, (AioReading R, string Caption, string Art, Color Tint) p, Action<bool>? warn = null)
        {
            bool hot = p.Art is "cpu" or "gpu";
            void Read(AioReading? row) { art.Set(row?.Fraction); if (hot) warn?.Invoke(Celsius(row) >= 90); }
            Read(p.R); watchers.Add((p.R.Key, Read));
            if (hot) Busy((p.R, p.Caption, p.Art, 0), a => art.Activity = a);
        }
        Control Column((AioReading R, string Caption, string Art, Color Tint) p, Control art, double size) =>
            Stack(5, art, Centred(Fit(Value(p.R, size))), Centred(Caption(p.Caption, nLabel, 9.5)));
        int Across(int n) => n <= 6 ? n : (n + 1) / 2;

        var cpu = parts.FirstOrDefault(p => p.Art == "cpu"); var gpu = parts.FirstOrDefault(p => p.Art == "gpu");
        var heads = new[] { cpu, gpu }.Where(p => p.R != null).ToList();
        var rest = parts.Where(p => !heads.Contains(p)).ToList();
        Control body;
        switch (Fam)
        {
            case NeoDesigns.Family.AioCockpit:
            {
                // Three instruments like a car's dashboard: the processor large in the middle, graphics and memory to the sides.
                var ram = parts.FirstOrDefault(p => p.Art == "ram");
                var middle = cpu.R != null ? cpu : parts[0];
                var sides = new[] { gpu, ram }.Where(p => p.R != null && !ReferenceEquals(p.R, middle.R)).ToList();
                var canvas = new Canvas { Width = 330, Height = 200 };
                Control Gauge((AioReading R, string Caption, string Art, Color Tint) p, double size, double x, double y, double text, int seed)
                {
                    var art = new ArtCockpitGauge(Color.Parse("#FF3B3B"), seed) { Width = size, Height = size, Numbers = size > 150 };
                    Bind(art, p);
                    var face = Stack(0, Centred(Fit(Value(p.R, text))), Centred(Caption(p.Caption, nLabel, Math.Max(10.5, text * .4))));
                    face.VerticalAlignment = VerticalAlignment.Bottom; face.Margin = new Thickness(size * .2, 0, size * .2, size * .12);
                    var grid = new Grid { Width = size, Height = size, Children = { art, face } };
                    Canvas.SetLeft(grid, x); Canvas.SetTop(grid, y); return grid;
                }
                if (sides.Count > 0) canvas.Children.Add(Gauge(sides[0], 112, 0, 80, 15, 2));
                if (sides.Count > 1) canvas.Children.Add(Gauge(sides[1], 112, 218, 80, 15, 3));
                canvas.Children.Add(Gauge(middle, 196, 67, 2, 26, 1));
                var stack = Stack(10, Centred(new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = 330 * g, Child = canvas }));
                var shown = sides.Append(middle).Select(p => p.R).ToHashSet();
                var tiles = parts.Where(p => !shown.Contains(p.R)).Select(p => (Control)new Border
                {
                    CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 5), BorderThickness = new Thickness(1), BorderBrush = Palette.Brush(Color.Parse("#2E323C")),
                    Background = Palette.Brush(SeeThrough(Color.Parse("#050608"))), Child = Stack(0, Caption(p.Caption, nLabel, 10), FitLeft(Value(p.R, 20)))
                }).ToArray();
                if (tiles.Length > 0) stack.Children.Add(NGrid(tiles, Math.Min(3, tiles.Length), 6));
                body = stack;
                break;
            }
            case NeoDesigns.Family.AioNixie:
            {
                // Nixie tubes: the numbers glow orange inside glass tubes with their mesh.
                var glow = new Avalonia.Media.DropShadowEffect { BlurRadius = 12, OffsetX = 0, OffsetY = 0, Color = Color.Parse("#FF6A00"), Opacity = .95 };
                Control Tube((AioReading R, string Caption, string Art, Color Tint) p, double w, double h, double size, int tubes, int seed)
                {
                    var digits = Value(p.R, size); digits.Effect = glow; digits.HorizontalAlignment = HorizontalAlignment.Center; digits.VerticalAlignment = VerticalAlignment.Center;
                    if (settings.ValueColor == null) digits.Foreground = Palette.Brush(Color.Parse("#FFB25A"));
                    var art = new ArtNixieGlass(seed) { Tubes = tubes };
                    var grid = new Grid { Width = w, Height = h, Children = { art, new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Margin = new Thickness(6, 4), Child = digits } } };
                    return Stack(4, Centred(Caption(p.Caption, nLabel, 10)), Centred(Sized(grid, w, h)));
                }
                var big = heads.Count > 0 ? heads : parts.Take(1).ToList();
                var stack = Stack(12, NGrid(big.Select((p, k) => Tube(p, 140, 96, 56, 2, k)).ToArray(), Math.Max(1, big.Count), 10));
                var small = parts.Where(p => !big.Contains(p)).ToList();
                if (small.Count > 0) stack.Children.Add(NGrid(small.Select((p, k) => Tube(p, 96, 54, 28, 3, k + 2)).ToArray(), Math.Min(3, small.Count), 8));
                body = stack;
                break;
            }
            case NeoDesigns.Family.AioThermo:
            {
                var cells = parts.Select((p, k) =>
                {
                    var art = new ArtThermometer(p.Tint, k) { Width = 40, Height = 220 };
                    Bind(art, p, w => art.Warn = w);
                    return Column(p, Centred(Sized(art, 44, 220)), 19);
                }).ToArray();
                body = NGrid(cells, Across(cells.Length), 4);
                break;
            }
            case NeoDesigns.Family.AioLava:
            {
                // A large lamp for the processor, smaller ones for the other parts.
                Control Lamp((AioReading R, string Caption, string Art, Color Tint) p, double w, double h, double text, int seed)
                {
                    var lamp = new ArtLavaLamp(seed * 7 + 3) { Width = w, Height = h };
                    lamp.Set(p.R.Fraction, Celsius(p.R)); watchers.Add((p.R.Key, row => lamp.Set(row?.Fraction, Celsius(row))));
                    return Column(p, Centred(Sized(lamp, w, h)), text);
                }
                var main = cpu.R != null ? cpu : parts[0];
                var others = parts.Where(p => !ReferenceEquals(p.R, main.R)).ToList();
                var right = NGrid(others.Select((p, k) => Lamp(p, 44, 120, 15, k + 1)).ToArray(), Math.Min(3, Math.Max(1, others.Count)), 4);
                var row = Ui.Columns("Auto,*", Lamp(main, 100, 250, 26, 0), right); row.ColumnSpacing = 8;
                right.VerticalAlignment = VerticalAlignment.Center;
                body = others.Count > 0 ? row : Lamp(main, 100, 250, 26, 0);
                break;
            }
            case NeoDesigns.Family.AioSolar:
            {
                var sun = new ArtSolar(Color.Parse("#FFC233")) { Height = 220 * g };
                foreach (var p in parts.Take(8))
                {
                    int k = sun.Add(p.Tint);
                    sun.Set(k, p.R.Fraction); watchers.Add((p.R.Key, row => sun.Set(k, row?.Fraction)));
                }
                if (cpu.R != null) Busy((cpu.R, cpu.Caption, cpu.Art, 0), a => sun.Activity = a);
                var legend = parts.Select(p =>
                {
                    var dot = new Border { Width = 8, Height = 8, CornerRadius = new CornerRadius(4), Background = Palette.Brush(p.Tint), VerticalAlignment = VerticalAlignment.Center, Tag = "graphic" };
                    var line = Ui.Columns("Auto,Auto,*", dot, Caption(p.Caption, nLabel, 9.5), FitLeft(Value(p.R, 14))); line.ColumnSpacing = 5; return (Control)line;
                }).ToArray();
                body = Stack(10, sun, NGrid(legend, Math.Min(3, legend.Length), 6));
                break;
            }
            case NeoDesigns.Family.AioCans:
            {
                var cans = parts.Select((p, k) =>
                {
                    var art = new ArtCan(p.Tint, k) { Width = 44, Height = 200 };
                    Bind(art, p, w => art.Warn = w);
                    return Column(p, Centred(Sized(art, 46, 200)), 19);
                }).ToArray();
                body = NGrid(cans, Across(cans.Length), 4);
                break;
            }
            default: // AioCoffee
            {
                var big = heads.Count > 0 ? heads : parts.Take(1).ToList();
                var small = parts.Where(p => !big.Contains(p)).ToList();
                Control Cup((AioReading R, string Caption, string Art, Color Tint) p, double w, double h, double text, int seed)
                {
                    var art = new ArtCup(p.Tint, seed) { Width = w, Height = h };
                    Bind(art, p, warn => art.Warn = warn);
                    return Column(p, Centred(Sized(art, w, h)), text);
                }
                var stack = Stack(8, NGrid(big.Select((p, k) => Cup(p, 140, 150, 26, k)).ToArray(), Math.Max(1, big.Count), 8));
                if (small.Count > 0) stack.Children.Add(NGrid(small.Select((p, k) => Cup(p, 90, 96, 17, k + 2)).ToArray(), Math.Min(3, small.Count), 6));
                body = stack;
                break;
            }
        }
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 4), Child = body });
    }
}
