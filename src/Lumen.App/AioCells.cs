using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Energy Cells (6.0, animated): every part a battery charged up to its reading, the pump in cyan. Vertical (standing
/// batteries with a lightning bolt), Horizontal (a lying battery per part), Dual (processor and graphics as large batteries,
/// small ones below), Pack (a battery pack: a row of pills per part) and Round (round glass cells with liquid). Above 90 °C
/// processor and graphics turn red. The cores are small cells too.
/// </summary>
public sealed partial class AioTile
{
    private Control? CellCores()
    {
        if (lastCoreLoads.Count < 2 || !AioReadings.Selected(settings, "aio.cpu.coreloads") || Rs("CPU").Length == 0) return null;
        coreBars = GlassLower ? GlassCores() : new AioCoreBars(nInk, nLabel, nTrack) { Loads = lastCoreLoads, Tag = "graphic" }; // 6.3.1: bars, as in the other designs
        TextColours.Bind(coreBars, "aio.cpu.coreloads");
        var caption = NText(L.T("CPU cores").ToUpperInvariant(), 10.5, nLabel, true); caption.LetterSpacing = 1.6; TextFonts.Mark(caption, TextRole.Title);
        return Stack(8, caption, coreBars);
    }

    private void CellsTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top, NeoDesigns.Family? layout = null)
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
        Control Sized(Control c, double w, double h) => new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = w * g, Height = h * g, Child = c };
        ArtBattery Cell((AioReading R, string Caption, string Art, Color Tint) p, int seed, double w, double h, bool lying = false, bool pills = false, bool round = false, bool bolt = false, int segments = 10)
        {
            var art = new ArtBattery(p.Tint, seed) { Width = w, Height = h, Lying = lying, Pills = pills, Round = round, Bolt = bolt, Segments = segments };
            bool hot = p.Art is "cpu" or "gpu";
            void Read(AioReading? row) { art.Set(row?.Fraction); if (hot) art.Warn = Celsius(row) >= 90; }
            Read(p.R); watchers.Add((p.R.Key, Read));
            if (hot) Busy((p.R, p.Caption, p.Art, 0), a => art.Activity = a);
            return art;
        }
        Control Column((AioReading R, string Caption, string Art, Color Tint) p, Control art, double value) =>
            Stack(6, art, Centred(Fit(Value(p.R, value))), Centred(Caption(p.Caption, nLabel, 9.5)));

        var cpu = parts.FirstOrDefault(p => p.Art == "cpu"); var gpu = parts.FirstOrDefault(p => p.Art == "gpu");
        var heads = new[] { cpu, gpu }.Where(p => p.R != null).ToList();
        Control body;
        switch (layout ?? Fam)
        {
            case NeoDesigns.Family.CellVertical:
            {
                var cells = parts.Select((p, k) => Column(p, Centred(Sized(Cell(p, k, 46, 210, bolt: true), 50, 210)), 19)).ToArray();
                body = Glass(NGrid(cells, cells.Length <= 6 ? cells.Length : (cells.Length + 1) / 2, 4));
                break;
            }
            case NeoDesigns.Family.CellHorizontal:
            {
                var rows = parts.Select((p, k) =>
                {
                    var head = Ui.Columns("*,Auto", Caption(p.Caption, nLabel, 10.5), FitRight(Value(p.R, 20)));
                    var cell = Cell(p, k, 290, 32, lying: true); cell.Width = double.NaN; cell.Height = 32 * g;
                    return (Control)Stack(5, head, cell);
                }).ToArray();
                body = Glass(Stack(12, rows));
                break;
            }
            case NeoDesigns.Family.CellDual:
            {
                var big = heads.Count > 0 ? heads : parts.Take(1).ToList();
                var rest = parts.Where(p => !big.Contains(p)).ToList();
                var stack = Stack(12, NGrid(big.Select((p, k) => Column(p, Centred(Sized(Cell(p, k, 120, 180, segments: 12, bolt: Fam == NeoDesigns.Family.AioPower && p.Art == "cpu"), 120, 180)), 28)).ToArray(), Math.Max(1, big.Count), 10));
                if (rest.Count > 0)
                    stack.Children.Add(NGrid(rest.Select((p, k) =>
                    {
                        var head = Ui.Columns("Auto,*", Caption(p.Caption, nLabel, 10), FitLeft(Value(p.R, 12))); head.ColumnSpacing = 4;
                        return (Control)Stack(4, head, Cell(p, k + 2, 80, 26, lying: true, segments: 6));
                    }).ToArray(), Math.Min(3, rest.Count), 8));
                body = Glass(stack);
                break;
            }
            case NeoDesigns.Family.CellPack:
            {
                var title = NText("BATTERY PACK", 11, nLabel, true); title.LetterSpacing = 2;
                var rows = parts.Select((p, k) =>
                {
                    var pills = Cell(p, k, 200, 24, pills: true, segments: 12); pills.Width = double.NaN; pills.Height = 24 * g; pills.VerticalAlignment = VerticalAlignment.Center;
                    var name = Caption(p.Caption, p.Tint, 9.5); name.VerticalAlignment = VerticalAlignment.Center;
                    var value = FitRight(Value(p.R, 16)); value.VerticalAlignment = VerticalAlignment.Center;
                    var row = Ui.Columns("44,*,Auto", name, pills, value); row.ColumnSpacing = 8; return (Control)row;
                }).ToArray();
                body = Glass(new Border
                {
                    CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(1.4), BorderBrush = Palette.Brush(Color.Parse("#3A4250")), Padding = new Thickness(10, 8),
                    Child = Stack(12, new Control[] { title }.Concat(rows).ToArray())
                });
                break;
            }
            default: // CellRound
            {
                var cells = parts.Select((p, k) => Column(p, Centred(Sized(Cell(p, k, 46, 190, round: true), 50, 190)), 19)).ToArray();
                body = Glass(NGrid(cells, cells.Length <= 6 ? cells.Length : (cells.Length + 1) / 2, 4));
                break;
            }
        }
        content.Children.Add(new Border { Tag = "aio-section", Child = body });
    }
}
