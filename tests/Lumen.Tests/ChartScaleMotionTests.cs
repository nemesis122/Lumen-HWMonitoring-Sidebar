using System.Reflection;
using Avalonia.Media;
using Lumen.App;
using Xunit;

/// <summary>6.2: with Full motion a higher reading must not be drawn above the chart while its scale catches up.</summary>
public class ChartScaleMotionTests
{
    [Fact]
    public void A_higher_reading_takes_the_new_top_at_once_and_a_lower_one_glides() => UiHost.Run(() =>
    {
        bool was = Motion.Enabled; Motion.Enabled = true;
        try
        {
            var chart = new AreaChart();
            var shown = typeof(AreaChart).GetField("shownMax", BindingFlags.NonPublic | BindingFlags.Instance)!;
            chart.Set(new double[] { 10, 12, 11 }, Colors.Red);
            chart.Set(new double[] { 10, 12, 11, 60 }, Colors.Red);
            Assert.True((double)shown.GetValue(chart)! >= 60, "the top of the scale must reach the new peak at once");
            chart.Set(new double[] { 12, 11, 60, 9 }, Colors.Red);
            chart.Set(new double[] { 11, 60, 9, 8 }, Colors.Red);
            chart.Set(new double[] { 60, 9, 8, 7 }, Colors.Red);
            chart.Set(new double[] { 9, 8, 7, 6 }, Colors.Red);                   // the peak has left: the scale glides down
            Assert.True((double)shown.GetValue(chart)! > 9 * 1.15 + 1, "a lower top glides instead of jumping");
            return true;
        }
        finally { Motion.Enabled = was; }
    });
}
