using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Clear designs (6.0): as clear as possible, the values as large as the card allows, no pictures in the way. Numbers (a
/// row per part, the value huge on the right), Tiles (large tiles, processor and graphics across the full width), Duo
/// (processor and graphics as giant numbers, the rest in large figures below), Arcs (a half arc with the value inside per
/// part) and Bars (thick bars with the value on them). Above 90 °C processor and graphics turn red; the bars glide.
/// </summary>
public sealed partial class AioTile
{
    private void ClearTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        var parts = items.Select(i => (i.R, i.Caption, i.Art, Tint: NAcc(i.Colour))).ToList();
        if (Rs("Cooling").FirstOrDefault(r => r.Label.Contains("Pump", StringComparison.OrdinalIgnoreCase)) is { } pump)
        { parts.Add((pump, "Pump", "pump", PumpColour)); top.Add(pump.Key); }
        if (parts.Count == 0) return;
        TextBlock Caption(string text, Color colour, double size = 12)
        {
            var t = NText(text.ToUpperInvariant(), size, colour, true); t.TextTrimming = TextTrimming.CharacterEllipsis; t.LetterSpacing = 1.2; return t;
        }
        Control Centred(Control c) { c.HorizontalAlignment = HorizontalAlignment.Center; return c; }
        // A value in large digits; processor and graphics turn red above 90 °C.
        TextBlock Value((AioReading R, string Caption, string Art, Color Tint) p, double size)
        {
            var t = GValue(p.R, size); t.FontWeight = FontWeight.Bold;
            if (p.R.Group == "Cooling") { formats[t] = row => row.Number.HasValue ? Format.Number(row.Number) : "—"; t.Text = formats[t](p.R); }
            if (p.Art is "cpu" or "gpu" && settings.ValueColor == null)
            {
                void Heat(AioReading? row) => t.Foreground = Palette.Brush(Celsius(row) >= 90 ? ArtClearBar.WarnColour : Color.Parse("#F4F6F8"));
                Heat(p.R); watchers.Add((p.R.Key, Heat));
            }
            return t;
        }
        ArtClearBar Bar((AioReading R, string Caption, string Art, Color Tint) p, int seed, double height, bool arc = false)
        {
            var bar = new ArtClearBar(p.Tint, seed) { Height = height * g, Arc = arc };
            bool hot = p.Art is "cpu" or "gpu";
            void Read(AioReading? row) { bar.Set(row?.Fraction); if (hot) bar.Warn = Celsius(row) >= 90; }
            Read(p.R); watchers.Add((p.R.Key, Read));
            if (hot) Busy((p.R, p.Caption, p.Art, 0), a => bar.Activity = a);
            return bar;
        }
        Border Tile(Control child, Color tint) => new()
        {
            CornerRadius = new CornerRadius(14), Padding = new Thickness(12, 10), Child = child, BorderThickness = new Thickness(0, 3, 0, 0), BorderBrush = Palette.Brush(tint),
            Background = Palette.Brush(SeeThrough(Palette.Mix(nSurface, Colors.White, .05)))
        };

        var cpu = parts.FirstOrDefault(p => p.Art == "cpu"); var gpu = parts.FirstOrDefault(p => p.Art == "gpu");
        var heads = new[] { cpu, gpu }.Where(p => p.R != null).ToList();
        var rest = parts.Where(p => !heads.Contains(p)).ToList();
        var body = Stack(8);
        switch (Fam)
        {
            case NeoDesigns.Family.ClearNumbers:
                // A row per part: the name small on the left, the value huge on the right, a thin bar underneath.
                for (int k = 0; k < parts.Count; k++)
                {
                    var p = parts[k]; bool big = heads.Contains(p);
                    var name = Caption(p.Caption, p.Tint, 13); name.VerticalAlignment = VerticalAlignment.Center;
                    var value = FitRight(Value(p, big ? 50 : 38)); value.VerticalAlignment = VerticalAlignment.Center;
                    var row = Ui.Columns("Auto,*", name, value); row.ColumnSpacing = 12;
                    body.Children.Add(new Border { Padding = new Thickness(4, 2, 4, 8), BorderThickness = new Thickness(0, 0, 0, k < parts.Count - 1 ? 1 : 0), BorderBrush = Palette.Brush(Palette.Mix(nSurface, Colors.White, .08)), Child = Stack(4, row, Bar(p, k, 5)) });
                }
                break;
            case NeoDesigns.Family.ClearTiles:
                // Large tiles: processor and graphics across the full width, the other parts two by two.
                foreach (var (p, k) in heads.Select((p, k) => (p, k)))
                {
                    var head = Ui.Columns("*,Auto", Caption(p.Caption, nLabel, 13), FitRight(Value(p, 56)));
                    head.Children[0].VerticalAlignment = VerticalAlignment.Center;
                    body.Children.Add(Tile(Stack(6, head, Bar(p, k, 8)), p.Tint));
                }
                if (rest.Count > 0)
                    body.Children.Add(NGrid(rest.Select((p, k) => (Control)Tile(Stack(4, Caption(p.Caption, nLabel, 11.5), FitLeft(Value(p, 34)), Bar(p, k + 2, 6)), p.Tint)).ToArray(), Math.Min(2, rest.Count), 8));
                break;
            case NeoDesigns.Family.ClearDuo:
            {
                // Processor and graphics as giant numbers side by side; the other parts in large figures below.
                var big = heads.Count > 0 ? heads : parts.Take(1).ToList();
                body.Children.Add(NGrid(big.Select((p, k) => (Control)Stack(4, Centred(Caption(p.Caption, p.Tint, 14)), Centred(Fit(Value(p, 72))), Bar(p, k, 8))).ToArray(), Math.Max(1, big.Count), 14));
                var small = parts.Where(p => !big.Contains(p)).ToList();
                if (small.Count > 0)
                    body.Children.Add(new Border
                    {
                        Margin = new Thickness(0, 6, 0, 0), Padding = new Thickness(0, 10, 0, 0), BorderThickness = new Thickness(0, 1, 0, 0), BorderBrush = Palette.Brush(Palette.Mix(nSurface, Colors.White, .1)),
                        Child = NGrid(small.Select(p => (Control)Stack(2, Centred(Caption(p.Caption, p.Tint, 11)), Centred(Fit(Value(p, 32))))).ToArray(), Math.Min(3, small.Count), 8)
                    });
                break;
            }
            case NeoDesigns.Family.ClearArcs:
            {
                // A half arc per part with its value large inside; processor and graphics larger.
                Control ArcTile((AioReading R, string Caption, string Art, Color Tint) p, int k, double size, double text)
                {
                    var arc = Bar(p, k, size * .55, arc: true); arc.Width = size; arc.Height = size * .55;
                    var value = Fit(Value(p, text)); value.VerticalAlignment = VerticalAlignment.Bottom; value.HorizontalAlignment = HorizontalAlignment.Center; value.Margin = new Thickness(size * .2, 0, size * .2, 0);
                    var face = new Grid { Width = size, Height = size * .55, Children = { arc, value } };
                    return Stack(4, Centred(new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = size * g, Child = face }), Centred(Caption(p.Caption, nLabel, 11)));
                }
                var big = heads.Count > 0 ? heads : parts.Take(1).ToList();
                body.Children.Add(NGrid(big.Select((p, k) => ArcTile(p, k, 150, 40)).ToArray(), Math.Max(1, big.Count), 10));
                var small = parts.Where(p => !big.Contains(p)).ToList();
                if (small.Count > 0) body.Children.Add(NGrid(small.Select((p, k) => ArcTile(p, k + 2, 100, 26)).ToArray(), Math.Min(3, small.Count), 8));
                break;
            }
            default: // ClearBars
                // Thick bars, the name and the value written large on the bar itself.
                for (int k = 0; k < parts.Count; k++)
                {
                    var p = parts[k]; bool big = heads.Contains(p); double h = big ? 58 : 44;
                    var bar = Bar(p, k, h);
                    var name = Caption(p.Caption, Colors.White, big ? 14 : 12); name.VerticalAlignment = VerticalAlignment.Center; name.Margin = new Thickness(16, 0, 0, 0);
                    var value = FitRight(Value(p, big ? 36 : 28)); value.VerticalAlignment = VerticalAlignment.Center; value.Margin = new Thickness(0, 0, 14, 0);
                    var text = Ui.Columns("Auto,*", name, value); text.ColumnSpacing = 8;
                    body.Children.Add(new Grid { Height = h * g, Children = { bar, text } });
                }
                body.Spacing = 8;
                break;
        }
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 4), Child = body });
    }
}
