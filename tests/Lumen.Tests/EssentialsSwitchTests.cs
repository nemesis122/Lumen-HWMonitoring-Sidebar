using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.3: switching back and forth. Essentials Large fills the height in every density, and after any round of
/// switches (Essentials, Large, design, columns, theme, live background) the sidebar shows exactly what it showed before.</summary>
public class EssentialsSwitchTests
{
    public static IEnumerable<object[]> Designs() => Settings.Selectable
        .Where(s => !(AioDesigns.Contains(s) && (AioDesigns.Desktop(s) || AioDesigns.Dashboard(s))))
        .Where((s, i) => i % 4 == 0).Select(s => new object[] { s });
    public static IEnumerable<object[]> AllDesigns() => Settings.Selectable
        .Where(s => !(AioDesigns.Contains(s) && (AioDesigns.Desktop(s) || AioDesigns.Dashboard(s)))).Select(s => new object[] { s });

    private static (SidebarView View, Window Window) Show(Settings s, Window? window = null, double height = 1040)
    {
        var (snap, h) = HardwareVariants.For("demo");
        var view = new SidebarView(s, Palette.For(s, true, null));
        window ??= new Window { Width = SidebarView.WindowWidth(s), Height = height };
        window.Width = SidebarView.WindowWidth(s); window.Content = view;
        window.Show();
        for (int k = 0; k < 5; k++) { view.Update(snap, h); Dispatcher.UIThread.RunJobs(); window.CaptureRenderedFrame(); }
        return (view, window);
    }

    private static double Bottom(SidebarView view) => view.GetVisualDescendants().OfType<Control>()
        .Where(c => c.IsEffectivelyVisible && (c is Card || c is SummaryTile || c is OverviewTile || c is AioTile))
        .Select(c => c.TranslatePoint(new Point(0, c.Bounds.Height), view)?.Y ?? 0).DefaultIfEmpty(0).Max();

    private static string[] Texts(SidebarView view) => view.GetVisualDescendants().OfType<TextBlock>()
        .Where(t => t.IsEffectivelyVisible && !string.IsNullOrWhiteSpace(t.Text) && !t.Text!.Any(char.IsDigit))
        .Select(t => t.Text!).OrderBy(t => t).ToArray();

    private static Settings Start(WidgetStyle style, Density density)
    {
        var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); s.Width = 340; s.Density = density;
        // Only the hardware, as on a typical desktop: then the Essentials leave room below.
        var hardware = new[] { WidgetKind.Cpu, WidgetKind.Gpu, WidgetKind.Memory, WidgetKind.Drives, WidgetKind.Network, WidgetKind.Cooling, WidgetKind.Overview };
        foreach (var w in s.Widgets) if (!hardware.Contains(w.Kind)) w.Visible = false;
        Settings.Normalize(s);
        return s;
    }

    [Theory]
    [MemberData(nameof(AllDesigns))]
    public void Large_fills_the_height_in_every_density(WidgetStyle style)
    {
        foreach (var density in new[] { Density.Fit, Density.Comfortable })
        {
            var (bottom, height, texts, plain) = UiHost.Run(() =>
            {
                L.Use("en");
                var s = Start(style, density); s.Essentials = true;
                var (v0, w0) = Show(s, null, 1400); var plainTexts = Texts(v0); w0.Close();
                s.EssentialsLarge = true;
                var (view, window) = Show(s, null, 1400); // a tall screen, where plain Essentials leave room below
                var result = (Bottom(view), view.Bounds.Height, Texts(view), plainTexts);
                window.Close();
                return result;
            });
            Assert.True(bottom >= height - 40, $"{style}/{density}: Essentials Large ends at {bottom:0} of {height:0}");
            Assert.True(texts.Distinct().Except(plain.Distinct()).Count() == 0, $"{style}/{density}: Large shows more: {string.Join(", ", texts.Distinct().Except(plain.Distinct()))}");
        }
    }

    [Theory]
    [MemberData(nameof(AllDesigns))]
    public void Every_switch_comes_back_to_the_same_sidebar(WidgetStyle style)
    {
        var problems = UiHost.Run(() =>
        {
            L.Use("en");
            var list = new List<string>();
            var s = Start(style, Density.Fit);
            var (view, window) = Show(s);
            var before = Texts(view);
            var other = style == WidgetStyle.Standard ? WidgetStyle.AioLavaLamp : WidgetStyle.Standard;
            var steps = new (string Name, Action<Settings> Do)[]
            {
                ("Essentials", x => x.Essentials = true),
                ("Essentials Large", x => x.EssentialsLarge = true),
                ("3 columns", x => x.Columns = 3),
                ("light theme", x => x.Theme = ThemeMode.Light),
                ("live background", x => x.LiveBackground = "aurora"),
                ("other design", x => DesignWidgetSelection.Apply(x, other)),
                ("design back", x => DesignWidgetSelection.Apply(x, style)),
                ("Essentials off", x => { x.Essentials = false; x.EssentialsLarge = false; }),
                ("1 column", x => x.Columns = 1),
                ("dark theme", x => x.Theme = ThemeMode.Dark),
                ("live background off", x => x.LiveBackground = "off"),
            };
            foreach (var (name, change) in steps)
            {
                try { change(s); Settings.Normalize(s); (view, window) = Show(s, window); }
                catch (Exception e) { list.Add($"{name}: {e.GetType().Name} {e.Message}"); }
            }
            var after = Texts(view);
            var gone = before.Except(after).ToList(); var added = after.Except(before).ToList();
            if (gone.Count > 0 || added.Count > 0) list.Add($"after all switches: missing [{string.Join(", ", gone)}] new [{string.Join(", ", added)}]");
            window.Close();
            return list;
        });
        Assert.True(problems.Count == 0, $"{style}: {string.Join(" | ", problems)}");
    }
}
