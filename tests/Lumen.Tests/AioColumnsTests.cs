using Avalonia.Controls;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.2: with 2–6 columns an AIO sidebar design spreads its parts over the columns (one card per column).</summary>
public class AioColumnsTests
{
    private static Settings With(WidgetStyle style, int columns)
    {
        var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); AioDesigns.ShowAllParts(s);
        s.Columns = columns; s.FullScreen = false; Settings.Normalize(s);
        return s;
    }

    [Theory]
    [InlineData(2)] [InlineData(3)] [InlineData(4)] [InlineData(6)]
    public void The_parts_spread_over_the_columns_once_each(int columns)
    {
        var s = With(WidgetStyle.AioReactorTwinCore, columns);
        var layout = s.Layout(null, 1);
        var cards = layout.SelectMany(c => c).Where(w => w.Kind == WidgetKind.Overview).ToList();
        Assert.Equal(Math.Min(columns, cards.SelectMany(c => c.AioParts!).Count()), cards.Count);
        var parts = cards.SelectMany(c => c.AioParts!).ToList();
        Assert.Equal(parts.Distinct().Count(), parts.Count);                                  // no part twice
        Assert.Contains(WidgetKind.Cpu, parts); Assert.Contains(WidgetKind.Gpu, parts); Assert.Contains(WidgetKind.Drives, parts);
        for (int c = 0; c < layout.Count; c++) Assert.True(layout[c].Count(w => w.Kind == WidgetKind.Overview) <= 1, "one AIO card per column");
        Assert.Equal(new[] { WidgetKind.Cpu }, cards[0].AioParts!.Take(1));                   // the usual order: CPU first
    }

    [Fact]
    public void One_column_and_full_screen_designs_keep_one_card()
    {
        Assert.Null(With(WidgetStyle.AioReactorTwinCore, 1).Layout(null, 1).SelectMany(c => c).Single(w => w.Kind == WidgetKind.Overview).AioParts);
        var desk = Settings.Selectable.First(AioDesigns.Desktop);
        var s = With(desk, 2);
        Assert.All(s.Layout(null, 1).SelectMany(c => c).Where(w => w.Kind == WidgetKind.Overview), w => Assert.Null(w.AioParts));
    }

    [Fact]
    public void Each_card_shows_only_its_own_parts() => UiHost.Run(() =>
    {
        var (snap, h) = Render.Demo();
        var s = With(WidgetStyle.AioReactorTwinCore, 2);
        var cards = s.Layout(null, 1).SelectMany(c => c).Where(w => w.Kind == WidgetKind.Overview).ToList();
        foreach (var slot in cards)
        {
            var scoped = s.ForSlot(slot);
            var keys = AioReadings.For(snap, scoped).Where(r => AioReadings.Selected(scoped, r.Key)).Select(r => r.Key).ToList();
            Assert.NotEmpty(keys);
            Assert.All(keys, k => { var kind = AioDesigns.SwitchFor(k); if (kind != null) Assert.Contains(kind.Value, slot.AioParts!); });
        }
        return true;
    });
}
