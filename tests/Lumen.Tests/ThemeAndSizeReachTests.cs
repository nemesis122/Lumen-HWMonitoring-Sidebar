using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.2: the light theme, "Graphic size" and the size sliders reach every design.</summary>
public class ThemeAndSizeReachTests
{
    private static double Luma(Color c) => (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;
    private static double Lin(Color c)
    {
        static double L(byte v) { double x = v / 255.0; return x <= 0.03928 ? x / 12.92 : Math.Pow((x + 0.055) / 1.055, 2.4); }
        return 0.2126 * L(c.R) + 0.7152 * L(c.G) + 0.0722 * L(c.B);
    }
    private static double Contrast(Color a, Color b) { double x = Lin(a), y = Lin(b); return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05); }

    public static IEnumerable<object[]> DarkCardDesigns => Settings.Selectable
        .Where(s => (AioDesigns.Panel(s) || AioDesigns.Red(s) || AioDesigns.Black(s) || CaseEditionDesigns.Contains(s)) && !AioDesigns.Desktop(s))
        .Select(s => new object[] { s });

    /// <summary>Panel, Red, Black and Case designs keep their dark cards in the light theme: the clock, calendar, weather and
    /// world clocks beside them must then be written light (they were dark on dark, 1.1 : 1).</summary>
    [Theory, MemberData(nameof(DarkCardDesigns))]
    public void Extras_on_a_dark_design_card_stay_readable_in_the_light_theme(WidgetStyle style) => UiHost.Run(() =>
    {
        var (snap, h) = Render.Demo();
        var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); s.Theme = ThemeMode.Light;
        foreach (var kind in new[] { WidgetKind.Clock, WidgetKind.Calendar, WidgetKind.Weather, WidgetKind.WorldClocks })
        {
            var slot = s.Widgets.First(w => w.Kind == kind);
            var card = Cards.Create(kind, AioCompanionTile.ResolveStyle(slot, s), 0, Palette.For(false, false), Metrics.For(Density.Fit), s);
            if (card is not AioCompanionTile companion || companion.Background is not ISolidColorBrush back) continue;
            ((IWidget)card).Update(snap, h);
            if (Luma(back.Color) > .35) continue;
            foreach (var text in card.GetLogicalDescendants().OfType<TextBlock>().Where(t => !string.IsNullOrWhiteSpace(t.Text) && t.Foreground is ISolidColorBrush))
            {
                var ink = ((ISolidColorBrush)text.Foreground!).Color;
                Assert.True(Contrast(ink, back.Color) >= 2.5, $"{style}/{kind}: '{text.Text}' ({ink}) is too dark on the dark card ({back.Color}), {Contrast(ink, back.Color):0.0} : 1");
            }
        }
        return true;
    });

    /// <summary>The pictures in the titles of the info widgets follow "Graphic size" (they were their only graphic).</summary>
    [Fact]
    public void Title_icons_follow_graphic_size() => UiHost.Run(() =>
    {
        double Icon(double scale)
        {
            var (snap, h) = Render.Demo();
            var s = Settings.Starter();
            var slot = s.Widgets.First(w => w.Kind == WidgetKind.Weather); slot.Style = WidgetStyle.PurpleList; slot.GraphicScale = scale;
            var card = Cards.Create(WidgetKind.Weather, slot.Style, 0, Palette.For(true, false), Metrics.For(Density.Fit), s.ForSlot(slot));
            if (card is Lumen.App.INamed named) named.Own(slot, 0);
            ((IWidget)card).Update(snap, h);
            return card.GetLogicalDescendants().OfType<Avalonia.Controls.Shapes.Path>().First().Width;
        }
        Assert.True(Icon(1.6) > Icon(1.0) * 1.5);
        return true;
    });

    /// <summary>The full-screen designs always fill the screen: they offer no "Graphic size", which could not change anything.</summary>
    [Fact]
    public void Full_screen_designs_offer_no_graphic_size() => UiHost.Run(() =>
    {
        var desk = Settings.Selectable.First(AioDesigns.Desktop);
        Assert.False(Offers(desk));
        Assert.True(Offers(WidgetStyle.AioLavaLamp));
        return true;
    });

    private static bool Offers(WidgetStyle style)
    {
        var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style);
        var slot = s.Widgets.First(w => w.Kind == WidgetKind.Overview);
        var win = new SettingsWindow(s, Palette.For(true, false), () => { }, () => new[] { "Demo" }, new IntegratedGraphicsOptionTests.TestPlatform());
        var field = typeof(SettingsWindow).GetField("expanded", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static)!;
        var open = (HashSet<WidgetKind>)field.GetValue(field.IsStatic ? null : win)!; open.Add(WidgetKind.Overview); open.Add(WidgetKind.Cpu);
        var rows = (Control)typeof(SettingsWindow).GetMethod("WidgetRow", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .Invoke(win, new object[] { new List<WidgetSlot> { slot }, 0, new StackPanel() })!;
        // The widget's settings open in the panel beside the list (6.2).
        typeof(SettingsWindow).GetMethod("Build", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(win, null);
        bool found = win.GetLogicalDescendants().OfType<TextBlock>().Any(t => t.Text == "Graphic size");
        win.Close();
        return found;
    }
}
