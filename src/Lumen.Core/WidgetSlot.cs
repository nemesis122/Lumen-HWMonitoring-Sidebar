namespace Lumen.Core;

public sealed class WidgetSlot
{
	public WidgetKind Kind { get; set; }

	public bool Visible { get; set; } = true;

	public WidgetStyle Style { get; set; } = WidgetStyle.Standard;
    public string DriveOrder { get; set; } = "system";

    public double GraphicScale { get; set; } = 1.0;

    public double ValueScale { get; set; } = 1.0;

    public double LabelScale { get; set; } = 1.0;

    /// <summary>Size of the big main value (the number in the ring or the large figure at the top).</summary>
    public double HeroScale { get; set; } = 1.0;

    /// <summary>Size of the whole widget: multiplies graphics, values and labels together.</summary>
    public double WidgetScale { get; set; } = 1.0;

    // The sizes in effect: each one times the size of the whole widget.
    /// <summary>6.0: Essentials for this widget: null follows Appearance, true or false sets it for this widget only.</summary>
    public bool? Essentials { get; set; }
    /// <summary>Runtime size boost while Essentials is on (set when the widget is drawn).</summary>
    [System.Text.Json.Serialization.JsonIgnore] public double Boost { get; set; } = 1.0;
    [System.Text.Json.Serialization.JsonIgnore] public double Graphics => GraphicScale * WidgetScale;
    /// <summary>Text chosen larger than 115 % by the user (the Essentials boost does not count: it must not switch layouts).</summary>
    [System.Text.Json.Serialization.JsonIgnore] public bool LargeText => Math.Max(LabelScale, Math.Max(HeroScale, ValueScale)) * WidgetScale > 1.15;

    [System.Text.Json.Serialization.JsonIgnore] public double Values => ValueScale * WidgetScale * Boost;

    [System.Text.Json.Serialization.JsonIgnore] public double Hero => HeroScale * WidgetScale * Boost;

    [System.Text.Json.Serialization.JsonIgnore] public double Labels => LabelScale * WidgetScale * (Boost > 1 ? Lumen.Core.Essentials.LabelBoost : 1);

    public List<string> HiddenSensors { get; set; } = new();
    public List<string> AioEnabledSensors { get; set; } = new();

	public int Column { get; set; }

	public int Page { get; set; } = 1;

	public string Name { get; set; } = "";

	public string HardwareName { get; set; } = "";

	public bool ShowTitle { get; set; } = true;

	public bool ShowHardware { get; set; } = true;

	// Accent colour as #RRGGBB; empty uses the colour of the widget kind.
	public string Accent { get; set; } = "";
    public WidgetColours Colours { get; set; } = new();
    public Dictionary<string, SensorColours> SensorColours { get; set; } = new();
}
