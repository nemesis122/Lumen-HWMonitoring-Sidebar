using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>On request (LUMEN_CORE_CENSUS = file): which core display every design uses – bars, tiles, numbers or a
/// graphic of its own (rings, cells, cylinders, needles, lights, Panel cells, Mainboard grid).</summary>
public class CoreCensusShots
{
    [Fact]
    public void Lists_on_request() => UiHost.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("LUMEN_CORE_CENSUS") is not { Length: > 0 } file) return true;
        L.Use("en");
        var (snap, h) = HardwareVariants.For("demo");
        var lines = new List<string>();
        foreach (var style in Settings.Selectable.Where(AioDesigns.Contains))
        {
            string kind;
            try
            {
                var s = new Settings { Language = "en" };
                var card = Cards.Create(WidgetKind.Overview, style, 0, Palette.For(true, false), Metrics.For(Density.Fit), s);
                var window = new Window { Width = 380, Height = 2400, Content = card }; window.Show();
                for (int i = 0; i < 2; i++) { ((IWidget)card).Update(snap, h); Dispatcher.UIThread.RunJobs(); }
                var all = card.GetLogicalDescendants().ToList();
                var bars = all.OfType<AioCoreBars>().FirstOrDefault();
                kind = all.OfType<PanelCoreCells>().Any() ? "panel-cells"
                     : all.OfType<MainboardCoreGrid>().Any() ? "mainboard-grid"
                     : bars == null ? "none"
                     : bars.Heatmap ? "tiles"
                     : bars.NumbersOnly ? "numbers"
                     : bars.Rings ? "rings" : bars.Cells ? "cells" : bars.Cylinders ? "cylinders" : bars.Needles ? "needles"
                     : bars.LightStyle != null ? "lights-" + bars.LightStyle : bars.Iso ? "iso-bars" : "bars";
                if (AioDesigns.Desktop(style)) kind = "fullscreen-" + kind;
                window.Close();
            }
            catch (Exception e) { kind = "error " + e.GetType().Name; }
            lines.Add($"{style}\t{kind}");
        }
        File.WriteAllLines(file, lines);
        return true;
    });
}
