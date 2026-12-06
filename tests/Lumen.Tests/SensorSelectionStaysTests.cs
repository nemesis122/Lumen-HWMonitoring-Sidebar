using Lumen.Core;
using Xunit;

/// <summary>6.2: the first design sets the starting sensor selection once; after that the user's selection stays when the design changes.</summary>
public class SensorSelectionStaysTests
{
    private static readonly string[] Keys =
    {
        "aio.cpu.clock", "aio.cpu.power", "aio.cpu.cores", "aio.gpu.clock", "aio.gpu.vram", "aio.gpu.hotspot", "aio.board",
        "aio.cpu.history", "aio.network.link", "aio.system.ram.used"
    };

    private static Dictionary<string, bool> Shown(Settings s) => Keys.ToDictionary(k => k, k => s.ForWidget(WidgetKind.Overview).Shows(k));

    public static IEnumerable<object[]> Changes => new[]
    {
        new object[] { WidgetStyle.AioLavaLamp, WidgetStyle.AioThermalGrid },
        new object[] { WidgetStyle.AioLavaLamp, WidgetStyle.AioSignalRack },
        new object[] { WidgetStyle.AioSignalRack, WidgetStyle.AioPanel },
        new object[] { WidgetStyle.AioPanel, WidgetStyle.AioTealInstruments },
        new object[] { WidgetStyle.AioThermalGrid, WidgetStyle.AioLavaLamp },
    };

    [Theory, MemberData(nameof(Changes))]
    public void The_selection_stays_when_the_design_changes(WidgetStyle first, WidgetStyle next)
    {
        var s = Settings.Starter();
        DesignWidgetSelection.Apply(s, first); Settings.Normalize(s);
        var overview = s.Widgets.Single(w => w.Kind == WidgetKind.Overview);
        // The user unticks a value that was on and ticks one that was off.
        overview.HiddenSensors.Add("aio.cpu.clock");
        overview.AioEnabledSensors.Add("aio.board");
        Settings.Normalize(s);
        var before = Shown(s);
        Assert.False(before["aio.cpu.clock"]); Assert.True(before["aio.board"]);
        DesignWidgetSelection.Apply(s, next); Settings.Normalize(s);
        Assert.Equal(before, Shown(s));
        // Saved and loaded again, the same.
        var loaded = System.Text.Json.JsonSerializer.Deserialize<Settings>(System.Text.Json.JsonSerializer.Serialize(s))!;
        Settings.Normalize(loaded);
        Assert.Equal(before, Shown(loaded));
    }

    [Fact]
    public void The_first_design_sets_the_start_and_recommended_takes_the_current_design()
    {
        var s = Settings.Starter();
        DesignWidgetSelection.Apply(s, WidgetStyle.AioLavaLamp); Settings.Normalize(s);
        var overview = s.Widgets.Single(w => w.Kind == WidgetKind.Overview);
        Assert.Equal(nameof(WidgetStyle.AioLavaLamp), overview.AioDefaults);
        DesignWidgetSelection.Apply(s, WidgetStyle.AioThermalGrid); Settings.Normalize(s);
        Assert.Equal(nameof(WidgetStyle.AioLavaLamp), overview.AioDefaults);
        Assert.False(s.ForWidget(WidgetKind.Overview).Shows("aio.cpu.cores"));      // Lava Lamp's start: cores off
    }
}
