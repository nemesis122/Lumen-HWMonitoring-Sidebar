using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Prism Gold (6.1.0): every part in a glowing gold cell: caption, the value large and glowing, a bar that glides to the
/// reading, the gold illustration of the part on the right. Processor and graphics get a full cell with their load; the
/// other parts follow, two by two. The panels below wear the same gold frame. The full-screen design uses the same cells.
/// </summary>
public sealed partial class AioTile
{
    /// <summary>The gold frame with its glow, for cells and panels.</summary>
    private void PrismDress(Border card, Color tint)
    {
        card.CornerRadius = new CornerRadius(18); card.BorderThickness = new Thickness(1); card.BorderBrush = Palette.Brush(BlackDraw.A(tint, .85));
        card.Background = BlackDraw.D((SeeThrough(Palette.Mix(nSurface, tint, .13)), 0), (SeeThrough(Palette.Mix(nSurface, tint, .04)), 1));
        card.BoxShadow = new BoxShadows(new BoxShadow { Blur = 16, Color = BlackDraw.A(tint, .38) }, new[] { new BoxShadow { Blur = 22, Color = BlackDraw.A(tint, .16), IsInset = true } });
    }

    /// <summary>A value that glows in the cell's colour.</summary>
    private TextBlock PrismValue(AioReading r, double size, Color tint)
    {
        var t = GValue(r, size); t.FontWeight = FontWeight.Bold;
        t.Effect = new DropShadowEffect { BlurRadius = 14, OffsetX = 0, OffsetY = 0, Color = tint, Opacity = .9 };
        return t;
    }

    private ArtClearBar PrismBar(AioReading r, Color tint, int seed, double height, bool hot)
    {
        var bar = new ArtClearBar(tint, seed) { Height = height };
        void Read(AioReading? row) { bar.Set(row?.Fraction); bar.Activity = row?.Fraction ?? 0; if (hot) bar.Warn = Celsius(row) >= 90; }
        Read(r); watchers.Add((r.Key, Read));
        return bar;
    }

    private void PrismTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top)
    {
        if (items.Count == 0) return;
        double g = settings.ActiveWidget?.Graphics ?? 1;
        TextBlock Caption(string text, Color colour, double size = 11)
        {
            var t = NText(text.ToUpperInvariant(), size, colour, true); t.TextTrimming = TextTrimming.CharacterEllipsis; t.LetterSpacing = 2; return t;
        }
        Border Cell((AioReading R, string Caption, string Art, int Colour) i, int k, bool big)
        {
            var tint = NAcc(i.Colour); bool hot = i.Art is "cpu" or "gpu";
            var text = Stack(2, Caption(i.Caption, tint, big ? 11.5 : 10.5), FitLeft(PrismValue(i.R, big ? 54 : 34, tint)));
            var load = !big ? null : i.Art == "cpu" ? R("load") : R("load", "GPU", i.R.Device);
            if (load != null && top.Add(load.Key))
            {
                var row = Ui.Columns("Auto,*", Caption("Load", nLabel, 10), FitLeft(GValue(load, 15))); row.ColumnSpacing = 8;
                ((Control)row.Children[0]).VerticalAlignment = VerticalAlignment.Center; text.Children.Add(row);
            }
            text.VerticalAlignment = VerticalAlignment.Center;
            var picture = Part(i.Art, (big ? 124 : 58) * g, (big ? 96 : 46) * g);
            var head = Ui.Columns("*,Auto", text, picture); head.ColumnSpacing = 8;
            var cell = new Border { Padding = new Thickness(14, 10, 12, 12), Child = Stack(8, head, PrismBar(i.R, tint, k, (big ? 7 : 5) * g, hot)) };
            PrismDress(cell, tint);
            return cell;
        }
        var heads = items.Where(i => i.Art is "cpu" or "gpu").Take(2).ToList();
        var rest = items.Where(i => !heads.Contains(i)).ToList();
        var body = Stack(10);
        int n = 0;
        foreach (var i in heads) body.Children.Add(Cell(i, n++, true));
        // An odd part out gets the full width; the others stand two by two.
        if (rest.Count % 2 == 1) { body.Children.Add(Cell(rest[0], n++, false)); rest.RemoveAt(0); }
        for (int k = 0; k + 1 < rest.Count; k += 2)
        {
            var pair = Ui.Columns("*,*", Cell(rest[k], n++, false), Cell(rest[k + 1], n++, false)); pair.ColumnSpacing = 10;
            body.Children.Add(pair);
        }
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(4, 6), Child = body });
    }

    /// <summary>A part of the full-screen Prism design: the same gold cell, as large as its space.</summary>
    private Control PrismDeskCell(DeskItem it, int k, double size, bool big)
    {
        var caption = DeskCaption(it.Caption, it.Colour, big ? 15 : 12.5);
        var text = Stack(big ? 2 : 0, caption, FitLeft(PrismValue(it.R, size, it.Colour)));
        var under = DeskUnder(it);
        if (under != null) { under.TextTrimming = TextTrimming.CharacterEllipsis; text.Children.Add(under); }
        // Text on top, the gold part fills the rest of the cell, the bar along the bottom.
        var grid = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto"), RowSpacing = big ? 8 : 6 };
        grid.Children.Add(text);
        var picture = DeskStagePicture(it, DeskStage.Plain, big ? 110 : 56); Grid.SetRow(picture, 1); grid.Children.Add(picture);
        var bar = PrismBar(it.R, it.Colour, k, big ? 10 : 6, it.Kind is "cpu" or "gpu"); Grid.SetRow(bar, 2); grid.Children.Add(bar);
        return DeskCard(grid, big ? new Thickness(24, 16, 20, 18) : new Thickness(16, 10, 14, 12));
    }
}
