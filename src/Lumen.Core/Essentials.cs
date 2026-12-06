using System.Text.RegularExpressions;

namespace Lumen.Core;

/// <summary>
/// 6.0 "Essentials": only the values that matter at a glance and drawn larger. Kept: processor and graphics temperature and
/// load, the core heatmap, RAM in per cent, drive temperatures, download and upload, fans and pump. Hidden: clocks, power,
/// voltages, hotspot, VRAM, history charts, read/write rates, used space, link speed, drive health, mainboard and rails.
/// On for every design in Appearance; a widget can follow that or switch it on or off for itself.
/// </summary>
public static class Essentials
{
    /// <summary>Values get this much larger, labels a little.</summary>
    public const double ValueBoost = 1.25, LabelBoost = 1.1;

    /// <summary>Extra enlargement of the Essentials values for Essentials Large (1 = ordinary Essentials); the sidebar raises it
    /// while room is left below the last widget, and the gallery tool sets it for videos.</summary>
    public static double Fill { get; set; } = 1.0;
    public static double ValuesNow => ValueBoost * Fill;
    public static double LabelsNow => LabelBoost * (1 + (Fill - 1) * 0.6);

    private static readonly Regex AioDetail = new(
        @"^aio\.(rails(\..*)?|board(\..*)?|performance\..*|cpu\.(clock|voltage|power)|gpu\.[^.]+\.(hotspot|junction|voltage|power|clock|vram)" +
        @"|system\.ram\.(used|free|total|history)|drives\.[^.]+\.(read|write|used|life|hours|activity)|drives\.history|network\.(link|ping|jitter|loss|history)" +
        @"|(cpu|gpu|cooling)\.history)$", RegexOptions.Compiled);

    private static readonly HashSet<string> WidgetDetail = new()
    {
        "cpu.clock", "cpu.power", "cpu.voltage", "gpu.clock", "gpu.power", "gpu.hotspot", "gpu.junction", "gpu.vram", "gpu.vram.used", "gpu.vram.total",
        "mem.used", "mem.free", "mem.total", "mem.peak", "drives.used", "drives.total", "drives.model", "drives.life", "drives.hours", "drives.powercount",
        "drives.readactivity", "drives.writeactivity", "drives.totalactivity", "health.temp", "health.hours", "health.count", "health.life",
        "net.link", "net.quality", "net.address", "net.external", "net.chart", "cooling.board", "cooling.fancount", "volumes.detail"
    };

    /// <summary>True for a value Essentials hides.</summary>
    public static bool Detail(string key) => key.StartsWith("aio.") ? AioDetail.IsMatch(key)
        : WidgetDetail.Contains(key) || key.EndsWith(".history");
}
