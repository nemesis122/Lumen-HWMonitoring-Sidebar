using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.2: the design list of the settings has favourites (a star per design) and a search field.</summary>
public class DesignSearchTests
{
    private static readonly BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Static;
    private static (SettingsWindow Window, Settings Settings) Open(Settings s)
    {
        typeof(SettingsWindow).GetField("pageIndex", Hidden)!.SetValue(null, 0);
        var win = new SettingsWindow(s, Palette.For(true, false), () => { }, () => new[] { "Demo" }, new IntegratedGraphicsOptionTests.TestPlatform());
        typeof(SettingsWindow).GetMethod("Build", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(win, null);
        Dispatcher.UIThread.RunJobs();
        return (win, s);
    }
    private static List<Button> Designs(SettingsWindow win) => win.GetLogicalDescendants().OfType<Button>().Where(b => b.Tag is WidgetStyle).ToList();
    private static void Reset() { typeof(SettingsWindow).GetField("designQuery", Hidden)!.SetValue(null, ""); typeof(SettingsWindow).GetField("onlyFavourites", Hidden)!.SetValue(null, false); }

    [Fact]
    public void Every_design_is_listed_once_with_a_star() => UiHost.Run(() =>
    {
        Reset(); var (win, _) = Open(Settings.Starter());
        try
        {
            var designs = Designs(win);
            Assert.Equal(Settings.Selectable.Count(), designs.Count);
            Assert.Equal(designs.Count, designs.Select(b => b.Tag).Distinct().Count());
            Assert.Equal(designs.Count, win.GetLogicalDescendants().OfType<Button>().Count(b => (b.Tag as string) == "favourite"));
        }
        finally { win.Close(); }
        return true;
    });

    [Fact]
    public void A_star_makes_a_favourite_that_comes_first_and_survives_saving() => UiHost.Run(() =>
    {
        Reset(); var (win, s) = Open(Settings.Starter());
        try
        {
            var tile = Designs(win).Single(b => (WidgetStyle)b.Tag! == WidgetStyle.AioLiquidGlass);
            var star = tile.GetLogicalDescendants().OfType<Button>().Single(b => (b.Tag as string) == "favourite");
            var styleBefore = s.Widgets.Select(w => w.Style).ToList();
            star.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(new[] { "AioLiquidGlass" }, s.FavouriteDesigns);
            Assert.Equal(styleBefore, s.Widgets.Select(w => w.Style).ToList());   // the star does not pick the design
            Assert.Equal(WidgetStyle.AioLiquidGlass, (WidgetStyle)Designs(win)[0].Tag!);
            var json = System.Text.Json.JsonSerializer.Serialize(s); var back = System.Text.Json.JsonSerializer.Deserialize<Settings>(json)!; Settings.Normalize(back);
            Assert.Equal(new[] { "AioLiquidGlass" }, back.FavouriteDesigns);
        }
        finally { win.Close(); }
        return true;
    });

    [Fact]
    public void Saved_favourites_drop_unknown_and_retired_designs() => UiHost.Run(() =>
    {
        var s = Settings.Starter(); s.FavouriteDesigns = new() { "AioLiquidGlass", "NoSuchDesign", "AioLiquidGlass", Settings.Retired.First().ToString() };
        Settings.Normalize(s);
        Assert.Equal(new[] { "AioLiquidGlass" }, s.FavouriteDesigns);
        return true;
    });

    [Fact]
    public void The_search_shows_only_matching_designs_and_counts_them() => UiHost.Run(() =>
    {
        Reset(); var (win, _) = Open(Settings.Starter());
        try
        {
            var field = win.GetLogicalDescendants().OfType<TextBox>().Single(t => (t.Tag as string) == "design-search");
            field.Text = "glass"; Dispatcher.UIThread.RunJobs();
            var shown = Designs(win).Where(b => b.IsVisible).ToList();
            Assert.NotEmpty(shown);
            Assert.All(shown, b => Assert.Contains("glass", ((ToolTip.GetTip(b) as string ?? "") + " " + b.Tag).ToLowerInvariant()));   // "Case · Cyan Glas" is found by its id
            Assert.Contains(win.GetLogicalDescendants().OfType<TextBlock>(), t => t.Text == $"{shown.Count} of {Settings.Selectable.Count()} designs");
            field.Text = "full screen"; Dispatcher.UIThread.RunJobs();
            Assert.All(Designs(win).Where(b => b.IsVisible), b => Assert.True(AioDesigns.Desktop((WidgetStyle)b.Tag!)));
            field.Text = ""; Dispatcher.UIThread.RunJobs();
            Assert.All(Designs(win), b => Assert.True(b.IsVisible));
        }
        finally { win.Close(); Reset(); }
        return true;
    });

    [Fact]
    public void The_favourites_button_shows_only_the_favourites() => UiHost.Run(() =>
    {
        Reset(); var s = Settings.Starter(); s.FavouriteDesigns = new() { "AioGlassTubes", "AioPrismGold" };
        var (win, _) = Open(s);
        try
        {
            var only = win.GetLogicalDescendants().OfType<ToggleButton>().Single(t => (t.Tag as string) == "favourites-only");
            only.IsChecked = true; Dispatcher.UIThread.RunJobs();
            Assert.Equal(new[] { WidgetStyle.AioGlassTubes, WidgetStyle.AioPrismGold }.OrderBy(x => x), Designs(win).Where(b => b.IsVisible).Select(b => (WidgetStyle)b.Tag!).OrderBy(x => x));
        }
        finally { win.Close(); Reset(); }
        return true;
    });
}
