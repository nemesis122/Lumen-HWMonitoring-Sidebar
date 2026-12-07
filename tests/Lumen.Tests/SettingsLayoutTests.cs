using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.3.1: the Widgets page shows the widgets and the designs side by side in a larger window; each column
/// scrolls on its own, "▶ Animated" filters the animated designs. LUMEN_SETTINGS_SHOTS=folder saves pictures.</summary>
public class SettingsLayoutTests
{
    private static SettingsWindow Open(Settings s, Snapshot snap, Action<SettingsWindow>? before = null, double width = 1600, double height = 1000)
    {
        typeof(SettingsWindow).GetField("pageIndex", BindingFlags.NonPublic | BindingFlags.Static)!.SetValue(null, 0);
        var win = new SettingsWindow(s, Palette.For(true, false), () => { }, () => new[] { "Demo" }, new IntegratedGraphicsOptionTests.TestPlatform(), snapshot: () => snap);
        before?.Invoke(win);
        typeof(SettingsWindow).GetMethod("Build", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(win, null);
        win.Width = width; win.Height = height; win.Show(); for (int i = 0; i < 4; i++) Dispatcher.UIThread.RunJobs();
        return win;
    }

    private static void Save(Window win, string name)
    {
        if (Environment.GetEnvironmentVariable("LUMEN_SETTINGS_SHOTS") is not { Length: > 0 } folder) return;
        Directory.CreateDirectory(folder);
        using var f = win.CaptureRenderedFrame(); f?.Save(Path.Combine(folder, name));
    }

    [Theory]
    [InlineData(1600, 1000)]
    [InlineData(1100, 760)]
    public void Widgets_and_designs_stand_side_by_side(double width, double height) => UiHost.Run(() =>
    {
        var s = Settings.Starter(); Settings.Normalize(s);
        var (snap, _) = HardwareVariants.For("demo");
        var win = Open(s, snap, null, width, height);
        try
        {
            Save(win, $"settings-{width}.png");
            var widgets = win.GetVisualDescendants().OfType<ScrollViewer>().Single(v => v.Tag as string == "widgets-scroll");
            var designs = win.GetVisualDescendants().OfType<ScrollViewer>().Single(v => v.Tag as string == "designs-scroll");
            var a = widgets.TranslatePoint(default, win)!.Value; var b = designs.TranslatePoint(default, win)!.Value;
            Assert.True(b.X >= a.X + widgets.Bounds.Width, "the designs stand right of the widgets");
            Assert.True(Math.Abs(a.Y - b.Y) < 1, "both columns start at the same height");
            Assert.True(a.Y + widgets.Bounds.Height <= win.Bounds.Height, "the columns end inside the window");
            // The widget rows are all visible without scrolling at the normal size (one register, Starter).
            if (width >= 1600)
                foreach (var group in widgets.GetVisualDescendants().OfType<Control>().Where(c => c.Tag as string == "widget-group"))
                {
                    var g = group.TranslatePoint(default, widgets)!.Value;
                    Assert.True(g.Y + group.Bounds.Height <= widgets.Bounds.Height + 1, "every register is visible without scrolling");
                }
            var search = win.GetVisualDescendants().OfType<TextBox>().Single(t => t.Tag as string == "design-search");
            foreach (var t in win.GetVisualDescendants().OfType<ToggleButton>().Where(t => t.Tag as string is "animated-only" or "favourites-only"))
            {
                var r = new Rect(t.TranslatePoint(default, win)!.Value, t.Bounds.Size); var f = new Rect(search.TranslatePoint(default, win)!.Value, search.Bounds.Size);
                Assert.False(r.Intersects(f), $"{t.Tag} covers the search field");
            }
            Assert.True(designs.Extent.Height > designs.Viewport.Height, "the designs scroll on their own");
            Assert.True(win.GetVisualDescendants().OfType<Button>().Count(x => x.Tag is WidgetStyle) == Settings.Selectable.Count());
        }
        finally { win.Close(); }
        return true;
    });

    [Fact]
    public void Animated_filter_shows_only_moving_designs() => UiHost.Run(() =>
    {
        var s = Settings.Starter(); Settings.Normalize(s);
        var (snap, _) = HardwareVariants.For("demo");
        var win = Open(s, snap);
        try
        {
            var toggle = win.GetVisualDescendants().OfType<ToggleButton>().Single(t => t.Tag as string == "animated-only");
            toggle.IsChecked = true; Dispatcher.UIThread.RunJobs();
            Save(win, "settings-animated.png");
            var shown = win.GetVisualDescendants().OfType<Button>().Where(x => x.Tag is WidgetStyle && x.IsVisible).Select(x => (WidgetStyle)x.Tag!).ToList();
            Assert.NotEmpty(shown);
            Assert.All(shown, st => Assert.True(AnimatedDesigns.Contains(st), st.ToString()));
            Assert.Equal(Settings.Selectable.Count(AnimatedDesigns.Contains), shown.Distinct().Count());
            toggle.IsChecked = false; Dispatcher.UIThread.RunJobs();
            Assert.Equal(Settings.Selectable.Count(), win.GetVisualDescendants().OfType<Button>().Count(x => x.Tag is WidgetStyle && x.IsVisible));
            // Every animated design carries the ▶ mark, no other one.
            var marks = win.GetVisualDescendants().OfType<Border>().Count(b => b.Tag as string == "animated-mark");
            Assert.Equal(Settings.Selectable.Count(AnimatedDesigns.Contains), marks);
        }
        finally { win.Close(); }
        return true;
    });

    [Fact]
    public void Customise_opens_the_widget_where_the_designs_are() => UiHost.Run(() =>
    {
        var s = Settings.Starter(); Settings.Normalize(s);
        var (snap, _) = HardwareVariants.For("demo");
        var win = Open(s, snap, w => ((HashSet<WidgetKind>)typeof(SettingsWindow).GetField("expanded", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(w)!).Add(WidgetKind.Cpu));
        try
        {
            Save(win, "settings-customise.png");
            var designs = win.GetVisualDescendants().OfType<ScrollViewer>().Single(v => v.Tag as string == "designs-scroll");
            Assert.Contains(designs.GetVisualDescendants(), c => c is Button b && b.Tag as string == "detail-close");
            Assert.DoesNotContain(win.GetVisualDescendants(), c => c is Button b && b.Tag is WidgetStyle && b.IsEffectivelyVisible);
            // Built again while open (a tick, a size): the panel moves to the new page without an error, twice.
            for (int i = 0; i < 2; i++) { typeof(SettingsWindow).GetMethod("Build", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(win, null); Dispatcher.UIThread.RunJobs(); }
            designs = win.GetVisualDescendants().OfType<ScrollViewer>().Single(v => v.Tag as string == "designs-scroll");
            Assert.Contains(designs.GetVisualDescendants(), c => c is Button b && b.Tag as string == "detail-close");
            // Closing it brings the designs back.
            win.GetVisualDescendants().OfType<Button>().Single(b => b.Tag as string == "detail-close").RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            Assert.Contains(win.GetVisualDescendants(), c => c is Button b && b.Tag is WidgetStyle && b.IsEffectivelyVisible);
        }
        finally { win.Close(); }
        return true;
    });

    /// <summary>6.3.1: a tick builds the page again; both columns stay where they were scrolled.</summary>
    [Fact]
    public void A_tick_keeps_both_columns_where_they_were() => UiHost.Run(() =>
    {
        var s = Settings.Starter(); Settings.Normalize(s);
        var (snap, _) = HardwareVariants.For("demo");
        var win = Open(s, snap, null, 1100, 700);
        try
        {
            ScrollViewer Col(string tag) => win.GetVisualDescendants().OfType<ScrollViewer>().Single(v => v.Tag as string == tag);
            Col("designs-scroll").Offset = new Vector(0, 900); Col("widgets-scroll").Offset = new Vector(0, 120);
            Dispatcher.UIThread.RunJobs();
            var box = win.GetVisualDescendants().OfType<CheckBox>().First(c => c.Name?.StartsWith("widget-") == true && c.IsChecked == true);
            box.IsChecked = false;
            for (int i = 0; i < 4; i++) Dispatcher.UIThread.RunJobs();
            Assert.Equal(900, Col("designs-scroll").Offset.Y, 1);
            Assert.Equal(120, Col("widgets-scroll").Offset.Y, 1);
        }
        finally { win.Close(); }
        return true;
    });
}
