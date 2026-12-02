using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>
/// 6.0 "Essentials": only temperature and load of processor and graphics, RAM, drive temperatures, download/upload, cores
/// and fans stay on the card, drawn larger; set for every design in Appearance, or per widget.
/// </summary>
public class EssentialsTests
{
    [Theory]
    [InlineData("aio.cpu.clock")] [InlineData("aio.cpu.power")] [InlineData("aio.cpu.voltage")]
    [InlineData("aio.gpu.gpu0.hotspot")] [InlineData("aio.gpu.gpu0.vram")] [InlineData("aio.gpu.gpu0.power")]
    [InlineData("aio.drives.nvme0.read")] [InlineData("aio.drives.nvme0.used")] [InlineData("aio.network.link")]
    [InlineData("aio.rails.12v")] [InlineData("cpu.clock")] [InlineData("gpu.vram")] [InlineData("net.link")] [InlineData("cpu.history")]
    public void Details_are_hidden(string key) => Assert.True(Essentials.Detail(key), key);

    [Theory]
    [InlineData("aio.cpu.temp")] [InlineData("aio.cpu.load")] [InlineData("aio.gpu.gpu0.temp")] [InlineData("aio.gpu.gpu0.load")]
    [InlineData("aio.system.ram")] [InlineData("aio.system.disk.nvme0")] [InlineData("aio.network.down")] [InlineData("aio.network.up")]
    [InlineData("aio.cooling.merged:CPU")] [InlineData("aio.cpu.cores")] [InlineData("cpu.temp")] [InlineData("cpu.load")] [InlineData("gpu.temp")]
    public void Essentials_stay(string key) => Assert.False(Essentials.Detail(key), key);

    [Fact]
    public void Global_switch_and_per_widget_override()
    {
        var s = Settings.Starter(); s.HiddenValues.Clear();
        var slot = s.Widgets.First(); slot.Essentials = null;
        s.Essentials = false;
        var view = s.ForSlot(slot);
        Assert.True(view.Shows("cpu.clock")); Assert.Equal(1.0, slot.Boost);
        double values = slot.Values;

        s.Essentials = true; view = s.ForSlot(slot);
        Assert.False(view.Shows("cpu.clock")); Assert.True(view.Shows("cpu.temp"));
        Assert.Equal(Essentials.ValueBoost, slot.Boost); Assert.Equal(values * Essentials.ValueBoost, slot.Values, 6);
        Assert.False(slot.LargeText); // the boost does not switch designs to their large-text layout

        slot.Essentials = false; view = s.ForSlot(slot);
        Assert.True(view.Shows("cpu.clock")); Assert.Equal(1.0, slot.Boost);

        s.Essentials = false; slot.Essentials = true; view = s.ForSlot(slot);
        Assert.False(view.Shows("cpu.clock")); Assert.True(slot.Boost > 1);
    }

    public static IEnumerable<object[]> Cards() =>
        from style in new[] { WidgetStyle.AioGlassTubes, WidgetStyle.AioIsometricCoreRed, WidgetStyle.AioGlassSpheres, WidgetStyle.AioRigRedBank,
                              WidgetStyle.AioRigRedBay, WidgetStyle.AioLiquidGlass, WidgetStyle.AioCoolantLoop }
        from hardware in new[] { "demo", "big-rig", "minimal" }
        select new object[] { style, hardware };

    [Theory, MemberData(nameof(Cards))]
    public void Aio_cards_show_only_the_essentials(WidgetStyle style, string hardware) => UiHost.Run(() =>
    {
        var s = Settings.Starter(); s.HiddenValues.Clear(); DesignWidgetSelection.Apply(s, style); AioDesigns.ShowAllParts(s);
        foreach (var w in s.Widgets) w.HiddenSensors.Clear();
        s.Essentials = true;
        var slot = s.Widgets.Single(w => w.Kind == WidgetKind.Overview);
        var (snap, h) = HardwareVariants.For(hardware);
        var card = new AioTile(style, Palette.For(true, false), Metrics.For(Density.Fit), s.ForSlot(slot)); card.Own(slot, 0);
        card.Update(snap, h);
        var keys = AioSensorSelectionTests.Shown(card).Select(i => i.Key).Distinct().ToList();
        var details = keys.Where(Essentials.Detail).ToList();
        Assert.True(details.Count == 0, $"{style} on {hardware} still shows: {string.Join(", ", details)}");
        Assert.Contains(keys, k => k.StartsWith("aio.cpu.") && (k.EndsWith(".temp") || k.EndsWith(".load")));
        return true;
    });
}
