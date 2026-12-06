using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Tachometer Shift Lights (6.0, animated): a racing display. A row of shift lights lit up to the processor's load, a black
/// display with the processor temperature in large digits and its load, and a tile with value and bar for every other part
/// (the pump in cyan). At the red line the lights flash; above 90 °C the temperature turns red. The cores are small dials.
/// </summary>
public sealed partial class AioTile
{
    private Control? NeedleCores()
    {
        if (lastCoreLoads.Count < 2 || !AioReadings.Selected(settings, "aio.cpu.coreloads") || Rs("CPU").Length == 0) return null;
        coreBars = new AioCoreBars(nInk, nLabel, nTrack) { Loads = lastCoreLoads, Tag = "graphic" }; // 6.3.1: bars, as in the other designs
        TextColours.Bind(coreBars, "aio.cpu.coreloads");
        var caption = NText(L.T("CPU cores").ToUpperInvariant(), 10.5, nLabel, true); caption.LetterSpacing = 1.6; TextFonts.Mark(caption, TextRole.Title);
        return Stack(8, caption, coreBars);
    }

    private void ShiftTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        var parts = items.Select(i => (i.R, i.Caption, i.Art, Tint: NAcc(i.Colour))).ToList();
        if (Rs("Cooling").FirstOrDefault(r => r.Label.Contains("Pump", StringComparison.OrdinalIgnoreCase)) is { } pump)
        { parts.Add((pump, "Pump", "pump", PumpColour)); top.Add(pump.Key); }
        if (parts.Count == 0) return;
        TextBlock Caption(string text, Color colour, double size = 10.5)
        {
            var t = NText(text.ToUpperInvariant(), size, colour, true); t.TextTrimming = TextTrimming.CharacterEllipsis; t.LetterSpacing = 1.6; return t;
        }
        Control Centred(Control c) { c.HorizontalAlignment = HorizontalAlignment.Center; return c; }
        TextBlock Value(AioReading r, double size)
        {
            var t = GValue(r, size);
            if (r.Group == "Cooling") { formats[t] = row => row.Number.HasValue ? Format.Number(row.Number) : "—"; t.Text = formats[t](r); }
            return t;
        }

        var cpu = parts.FirstOrDefault(p => p.Art == "cpu");
        var load = R("load");
        var body = Stack(12);
        // The shift lights follow the processor's load (or its temperature without a load reading).
        var lights = new ArtShiftRow { Height = 26 * g };
        var driver = load ?? cpu.R;
        if (driver != null)
        {
            lights.Set(driver.Fraction); watchers.Add((driver.Key, row => lights.Set(row?.Fraction)));
            Busy((driver, "CPU", "cpu", 0), a => lights.Activity = a);
            body.Children.Add(lights);
        }
        if (cpu.R != null)
        {
            var big = Value(cpu.R, 64); big.HorizontalAlignment = HorizontalAlignment.Right;
            void Heat(AioReading? row) { if (settings.ValueColor == null) big.Foreground = Palette.Brush(Celsius(row) >= 90 ? ArtShiftRow.LightColour(12, 13) : Color.Parse("#F2F4F6")); }
            Heat(cpu.R); watchers.Add((cpu.R.Key, Heat));
            Control left = Caption(cpu.Art == "cpu" && cpu.R.Key.EndsWith(".temp") ? "CPU temp" : cpu.Caption, nLabel, 11);
            var display = new Grid { RowDefinitions = new RowDefinitions("Auto,*"), ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            Grid.SetColumnSpan(left, 2); display.Children.Add(left);
            if (load != null && load.Key != cpu.R.Key)
            {
                top.Add(load.Key);
                var percent = Value(load, 30); percent.VerticalAlignment = VerticalAlignment.Bottom; percent.Margin = new Thickness(0, 0, 0, 8);
                if (settings.ValueColor == null) percent.Foreground = Palette.Brush(Color.Parse("#FF8A3D"));
                Grid.SetRow(percent, 1); display.Children.Add(percent);
            }
            var bigFit = FitRight(big); Grid.SetRow(bigFit, 1); Grid.SetColumn(bigFit, 1); display.Children.Add(bigFit);
            body.Children.Add(new Border { CornerRadius = new CornerRadius(12), Background = Palette.Brush(SeeThrough(Color.Parse("#020203"))), Padding = new Thickness(14, 10), Child = display });
        }
        var tiles = parts.Where(p => cpu.R == null || !ReferenceEquals(p.R, cpu.R)).Select(p =>
        {
            var meter = new AioMeter(p.Tint, nTrack, 0) { Height = 5 }; meters.Add((p.R.Key, meter));
            return (Control)new Border
            {
                CornerRadius = new CornerRadius(10), Padding = new Thickness(6, 8), BorderThickness = new Thickness(1), BorderBrush = Palette.Brush(BlackDraw.A(p.Tint, .35)),
                Child = Stack(4, Centred(Caption(p.Caption, nLabel, 9.5)), Centred(Fit(Value(p.R, 24))), meter)
            };
        }).ToArray();
        if (tiles.Length > 0) body.Children.Add(NGrid(tiles, Math.Min(4, tiles.Length), 6));
        content.Children.Add(new Border
        {
            Tag = "aio-section", CornerRadius = new CornerRadius(14), Padding = new Thickness(10), Child = body,
            Background = BlackDraw.V(SeeThrough(Color.Parse("#121722")), SeeThrough(Color.Parse("#080A0F"))), BorderBrush = Palette.Brush(Color.Parse("#232A35")), BorderThickness = new Thickness(1)
        });
    }
}
