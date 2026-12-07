using Avalonia;
using Avalonia.VisualTree;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.3.1: a number whose unit sits in a text of its own counts only while the unit stays. When the network rate
/// fell from 4.5 KB/s to 961 B/s the unit changed at once while the number counted from 4.5 up to 961 – the values ran
/// up and down with Motion on.</summary>
public class MotionUnitTests
{
    [Fact]
    public void A_new_unit_shows_the_new_number_at_once() => UiHost.Run(() =>
    {
        bool enabled = Motion.Enabled;
        try
        {
            Motion.Enabled = true;
            var number = new TextBlock { Text = "4.5" }; var unit = new TextBlock { Text = "KB/s" };
            Motion.Text(number, "961", unit, "B/s");
            Assert.Equal("961", number.Text); Assert.Equal("B/s", unit.Text);
            return true;
        }
        finally { Motion.Enabled = enabled; }
    });

    [Fact]
    public void Network_pill_never_shows_a_number_under_the_wrong_unit() => UiHost.Run(() =>
    {
        bool enabled = Motion.Enabled;
        try
        {
            Motion.Enabled = true;
            var (snap, h) = HardwareVariants.For("demo");
            var s = new Settings { Language = "en" };
            var card = Cards.Create(WidgetKind.Network, WidgetStyle.Pill, 0, Palette.For(true, false), Metrics.For(Density.Fit), s);
            var window = new Window { Width = 340, Height = 400, Content = card }; window.Show();
            var fast = snap with { Network = snap.Network! with { DownloadBytesPerSecond = 4600, UploadBytesPerSecond = 4600 } };
            var slow = snap with { Network = snap.Network! with { DownloadBytesPerSecond = 961, UploadBytesPerSecond = 961 } };
            ((IWidget)card).Update(fast, h); for (int i = 0; i < 90; i++) { MotionClock.Step(1.0 / 30); Motion.Pump(); } Dispatcher.UIThread.RunJobs();
            ((IWidget)card).Update(slow, h); Dispatcher.UIThread.RunJobs();
            var texts = card.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
            Assert.Contains("961", texts);
            // Download and upload both read 961 under B/s, not the old 4.5 (KB/s) counting under the new unit.
            Assert.Equal(2, texts.Count(t => t == "961"));
            Assert.DoesNotContain(texts, t => t is "4" or "4.5");
            window.Close();
            return true;
        }
        finally { Motion.Enabled = enabled; }
    });
}

/// <summary>6.3.1: in the network card the upload label stays at the right edge while the number changes its width.</summary>
public class NetworkLabelsStayTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Upload_label_does_not_move(bool essentials) => UiHost.Run(() =>
    {
        bool enabled = Motion.Enabled;
        try
        {
            Motion.Enabled = false;
            L.Use("en");
            var (snap, h) = HardwareVariants.For("demo");
            var s = new Settings { Language = "en", Essentials = essentials };
            var card = Cards.Create(WidgetKind.Network, WidgetStyle.Standard, 0, Palette.For(true, false), Metrics.For(Density.Fit), s);
            var window = new Window { Width = 340, Height = 600, Content = card }; window.Show();
            double? Edge(Snapshot x)
            {
                ((IWidget)card).Update(x, h); Dispatcher.UIThread.RunJobs(); window.CaptureRenderedFrame();
                var label = card.GetLogicalDescendants().OfType<TextBlock>().FirstOrDefault(t => t.IsEffectivelyVisible && (t.Text == "Upload" || t.Text == "UP" || t.Text == "Up"));
                return label == null ? null : label.TranslatePoint(new Point(label.Bounds.Width, 0), card)?.X;
            }
            var a = Edge(snap with { Network = snap.Network! with { UploadBytesPerSecond = 6 } });
            var b = Edge(snap with { Network = snap.Network! with { UploadBytesPerSecond = 442 } });
            var c = Edge(snap with { Network = snap.Network! with { UploadBytesPerSecond = 125_000_000 } });
            Assert.NotNull(a);
            Assert.Equal(a!.Value, b!.Value, 1); Assert.Equal(a.Value, c!.Value, 1);
            window.Close();
            return true;
        }
        finally { Motion.Enabled = enabled; }
    });
}
