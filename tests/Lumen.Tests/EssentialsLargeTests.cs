using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.2: Essentials Large lets the values grow until the sidebar is full; plain Essentials keeps its size.</summary>
public class EssentialsLargeTests
{
    private static double Grown(WidgetStyle style, bool large)
    {
        return UiHost.Run(() =>
        {
            L.Use("en");
            var (snap, h) = HardwareVariants.For("demo");
            var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); s.Essentials = true; s.EssentialsLarge = large; s.Width = 340;
            // Only the hardware on a tall screen: there is room left below, which Essentials Large fills.
            var hardware = new[] { WidgetKind.Cpu, WidgetKind.Gpu, WidgetKind.Memory, WidgetKind.Drives, WidgetKind.Network, WidgetKind.Cooling, WidgetKind.Overview };
            foreach (var w in s.Widgets) if (!hardware.Contains(w.Kind)) w.Visible = false;
            Settings.Normalize(s);
            var view = new SidebarView(s, Palette.For(s, true, null));
            var window = new Window { Width = SidebarView.WindowWidth(s), Height = 1400, Content = view };
            window.Show();
            for (int k = 0; k < 4; k++) { view.Update(snap, h); Dispatcher.UIThread.RunJobs(); window.CaptureRenderedFrame(); }
            double f = Lumen.Core.Essentials.Fill;
            window.Close();
            return f;
        });
    }

    [Theory]
    [InlineData(WidgetStyle.AioLavaLamp)]
    [InlineData(WidgetStyle.AioLiquidGlass)]
    [InlineData(WidgetStyle.Standard)]
    public void Large_values_fill_the_height(WidgetStyle style)
    {
        double grown = Grown(style, true);
        Assert.True(grown > 1.15, $"{style}: values did not grow ({grown:0.00})");
        Assert.Equal(1.0, Grown(style, false));
    }

    // Essentials Large shows exactly the values of Essentials, only larger: nothing comes back while the values grow.
    public static IEnumerable<object[]> Some() => Settings.Selectable.Where((s, i) => i % 7 == 0 && !(AioDesigns.Contains(s) && (AioDesigns.Desktop(s) || AioDesigns.Dashboard(s)))).Select(s => new object[] { s });

    [Theory]
    [MemberData(nameof(Some))]
    public void Large_shows_the_same_values(WidgetStyle style)
    {
        string[] Texts(bool large) => UiHost.Run(() =>
        {
            L.Use("en");
            var (snap, h) = HardwareVariants.For("demo");
            var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); s.Essentials = true; s.EssentialsLarge = large; s.Width = 340; Settings.Normalize(s);
            var view = new SidebarView(s, Palette.For(s, true, null));
            var window = new Window { Width = SidebarView.WindowWidth(s), Height = 1040, Content = view };
            window.Show();
            for (int k = 0; k < 8; k++) { view.Update(snap, h); Dispatcher.UIThread.RunJobs(); window.CaptureRenderedFrame(); }
            var texts = Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(view).OfType<TextBlock>()
                .Where(t => t.IsEffectivelyVisible && !string.IsNullOrWhiteSpace(t.Text) && !t.Text!.Any(char.IsDigit)).Select(t => t.Text!).Distinct().OrderBy(t => t).ToArray();
            window.Close();
            return texts;
        });
        var plain = Texts(false);
        var large = Texts(true);
        Assert.True(large.Except(plain).Count() == 0, $"{style}: Large shows more: {string.Join(", ", large.Except(plain))}");
    }

    [Fact]
    public void Setting_is_kept()
    {
        var s = new Settings { Essentials = true, EssentialsLarge = true };
        var back = System.Text.Json.JsonSerializer.Deserialize<Settings>(System.Text.Json.JsonSerializer.Serialize(s))!;
        Assert.True(back.EssentialsLarge);
    }
}
