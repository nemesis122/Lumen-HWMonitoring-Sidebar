using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Light designs (6.0, animated): Edison Bulbs (a filament bulb per part, as bright as its reading), Neon Tubes (neon
/// names, tubes and numbers glowing in the dark) and RGB Strip (an LED strip per part, the other parts in a flowing
/// rainbow). The pump in cyan; above 90 °C processor and graphics turn red. The cores are bulbs, neon lines or LED stacks.
/// </summary>
public sealed partial class AioTile
{
    private Control? LightCores()
    {
        if (lastCoreLoads.Count < 2 || !AioReadings.Selected(settings, "aio.cpu.coreloads") || Rs("CPU").Length == 0) return null;
        string kind = Fam switch { NeoDesigns.Family.LightBulbs => "bulbs", NeoDesigns.Family.LightNeon => "neon", _ => "leds" };
        coreBars = new AioCoreBars(nInk, nLabel, nTrack) { Loads = lastCoreLoads, Tag = "graphic" }; // 6.3.1: bars, as in the other designs
        TextColours.Bind(coreBars, "aio.cpu.coreloads");
        var caption = NText(L.T("CPU cores").ToUpperInvariant(), 10.5, nLabel, true); caption.LetterSpacing = 1.6; TextFonts.Mark(caption, TextRole.Title);
        return Stack(8, caption, coreBars);
    }

    private void LightTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top)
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
        // Reads a part into a drawing: its level, its warning (processor and graphics above 90 °C) and how busy it is.
        void Bind(ArtMotion art, (AioReading R, string Caption, string Art, Color Tint) p, Action<bool> warn)
        {
            bool hot = p.Art is "cpu" or "gpu";
            void Read(AioReading? row) { art.Set(row?.Fraction); if (hot) warn(Celsius(row) >= 90); }
            Read(p.R); watchers.Add((p.R.Key, Read));
            if (hot) Busy((p.R, p.Caption, p.Art, 0), a => art.Activity = a);
        }
        Control body;
        switch (Fam)
        {
            case NeoDesigns.Family.LightBulbs:
            {
                var bulbs = parts.Select((p, k) =>
                {
                    var bulb = new ArtEdisonBulb(p.Tint, k) { Width = 52, Height = 200 };
                    Bind(bulb, p, w => bulb.Warn = w);
                    var dot = new Border { Width = 6, Height = 6, CornerRadius = new CornerRadius(3), Background = Palette.Brush(p.Tint), HorizontalAlignment = HorizontalAlignment.Center, Tag = "graphic" };
                    var art = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = 56 * g, Height = 200 * g, Child = bulb };
                    return (Control)Stack(6, art, dot, Centred(Fit(Value(p.R, 19))), Centred(Caption(p.Caption, nLabel, 9.5)));
                }).ToArray();
                body = NGrid(bulbs, bulbs.Length <= 6 ? bulbs.Length : (bulbs.Length + 1) / 2, 4);
                break;
            }
            case NeoDesigns.Family.LightNeon:
            {
                // Names and numbers in neon: the text in the tube's colour with a glow; the tube between them.
                Avalonia.Media.DropShadowEffect Glow(Color c) => new() { BlurRadius = 10, OffsetX = 0, OffsetY = 0, Color = c, Opacity = .9 };
                var rows = parts.Select((p, k) =>
                {
                    var name = NText(p.Caption.ToUpperInvariant(), 20, Palette.Mix(p.Tint, Colors.White, .35), false); name.Effect = Glow(p.Tint); name.VerticalAlignment = VerticalAlignment.Center;
                    name.TextTrimming = TextTrimming.CharacterEllipsis;
                    var value = Value(p.R, 22); value.Effect = Glow(p.Tint); value.VerticalAlignment = VerticalAlignment.Center;
                    if (settings.ValueColor == null) value.Foreground = Palette.Brush(Palette.Mix(p.Tint, Colors.White, .35));
                    var tube = new ArtNeonBar(p.Tint, k) { Height = 12 * g, VerticalAlignment = VerticalAlignment.Center };
                    Bind(tube, p, w => tube.Warn = w);
                    var row = Ui.Columns("70,*,Auto", name, tube, FitRight(value)); row.ColumnSpacing = 10; return (Control)row;
                }).ToArray();
                body = new Border { CornerRadius = new CornerRadius(10), Background = Palette.Brush(SeeThrough(Color.Parse("#040406"))), Padding = new Thickness(12, 14), Child = Stack(18, rows) };
                break;
            }
            default: // LightStrip
            {
                var rows = parts.Select((p, k) =>
                {
                    var strip = new ArtLedStrip(p.Tint, k) { Height = 16 * g, Rainbow = p.Art is not ("cpu" or "gpu"), Count = 24 };
                    Bind(strip, p, w => strip.Warn = w);
                    var head = Ui.Columns("*,Auto", Caption(p.Caption, nInk, 10.5), FitRight(Value(p.R, 20)));
                    return (Control)Stack(3, head, strip);
                }).ToArray();
                body = Stack(10, rows);
                break;
            }
        }
        content.Children.Add(new Border
        {
            Tag = "aio-section", CornerRadius = new CornerRadius(14), Padding = new Thickness(10), Child = body,
            Background = BlackDraw.V(SeeThrough(Color.Parse("#121722")), SeeThrough(Color.Parse("#080A0F"))), BorderBrush = Palette.Brush(Color.Parse("#232A35")), BorderThickness = new Thickness(1)
        });
    }
}
