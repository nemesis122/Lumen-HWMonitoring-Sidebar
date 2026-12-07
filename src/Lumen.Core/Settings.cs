using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Lumen.Core;

public sealed class Settings
{
    public const double MinColumnWidth = 240;
    public const double MaxColumnWidth = 640;
	public const string StateColors = "state";

	public const string WindowsAccent = "windows";

	public const string MonoColors = "mono";

	public static readonly string[] Languages = new string[1] { "en" };

	public static readonly string[] Fonts = new[] { "inter", "segoe", "segoe-variable", "bahnschrift", "bahnschrift-narrow", "mono", "orbitron" }.Concat(FontCatalog.Bundled.Select(f => f.Key)).ToArray();

    public static readonly WidgetStyle[] RemovedLayouts =
    {
        WidgetStyle.CaseAmberTechnical, WidgetStyle.CaseWhiteMinimal, WidgetStyle.CaseGreenTerminal,
        WidgetStyle.CaseBlueModules, WidgetStyle.CaseRedPerformance, WidgetStyle.CaseVioletOrbit,
        WidgetStyle.CaseIndustrialSteel, WidgetStyle.CaseCompactSensors, WidgetStyle.CaseLargeValues,
        WidgetStyle.AioSensorTable, WidgetStyle.AioTwoHalves, WidgetStyle.AioSummaryDetails, WidgetStyle.AioCasePlan
    };

	// Legacy enum values remain readable so older settings migrate without losing other preferences.
	public static readonly WidgetStyle[] Retired = Enum.GetValues<WidgetStyle>().Except(Selectable).ToArray();

	public static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		WriteIndented = true,
		Converters = { (JsonConverter)new JsonStringEnumConverter() }
	};

	public Edge Edge { get; set; }

	public bool Horizontal
	{
		get
		{
			Edge edge = Edge;
			if ((uint)(edge - 2) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public double BarHeight { get; set; } = 300.0;

	public bool BarFullWidth { get; set; } = true;

	public int ColumnsInUse => Columns;

	public int Rows
	{
		get
		{
			if (!Horizontal)
			{
				return 1;
			}
			return Columns;
		}
	}

	public int Screen { get; set; }

	public double Width { get; set; } = 300.0;

	public Density Density { get; set; }

	public ThemeMode Theme { get; set; } = ThemeMode.Dark;

	public bool Glass { get; set; } = true;

	public bool HighContrast { get; set; } = true;

	public bool ShowNames { get; set; } = true;

	public bool SmoothTransitions { get; set; }

	/// <summary>6.0: "off" (nothing moves), "subtle" (numbers count, bars and levels glide) or "full" (also liquids, bubbles,
	/// light and flow in the animated designs). 6.3.1: "graphics" (the default): only the animated designs move, numbers
	/// and bars take each new reading at once, so designs without animated graphics look like "off".</summary>
	public string MotionLevel { get; set; } = "graphics";

	/// <summary>6.3.1: "full" was turned into the new default "graphics" once.</summary>
	public bool MotionGraphicsDefault { get; set; }

	/// <summary>6.0: only the essential values, drawn larger, in every design (a widget can override it).</summary>
	public bool Essentials { get; set; }

	/// <summary>6.2: Essentials Large: the Essentials values grow until the sidebar is full from top to bottom.</summary>
	public bool EssentialsLarge { get; set; }

	/// <summary>Whether Essentials applies to the widget being drawn.</summary>
	[JsonIgnore] public bool EssentialsNow => ActiveWidget?.Essentials ?? Essentials;

	private Settings Boosted() { if (ActiveWidget != null) ActiveWidget.Boost = EssentialsNow ? Lumen.Core.Essentials.ValuesNow : 1.0; return this; }

	/// <summary>The motion level, "graphics" when the stored value is unknown.</summary>
	public static string MotionOf(Settings s) => s.MotionLevel is "off" or "graphics" or "subtle" or "full" ? s.MotionLevel : "graphics";

	/// <summary>Animated background behind the cards: "off" or "ocean" (water level = CPU temperature, waves = load).</summary>
	public string LiveBackground { get; set; } = "off";
	/// <summary>6.2: every live background ("off" first).</summary>
	public static readonly string[] LiveBackgrounds = { "off", "ocean", "aurora", "stars", "rain", "lava", "particles", "matrix", "clouds", "sunset" };

	public bool Modern { get; set; } = true;

	public double Opacity { get; set; } = 0.55;

	public double TextScale { get; set; } = 1.0;

	public string Colors { get; set; } = "state";

	public string Background { get; set; } = "graphite";

	/// <summary>Colour of the values (numbers, amounts) in every design; "" keeps the design's own text colour.</summary>
	public string ValueColor { get; set; } = "";

	/// <summary>Colour of the names and captions (CPU, Load, Temp …) in every design; "" keeps the design's own colour.</summary>
	public string LabelColor { get; set; } = "";
    public string TitleColor { get; set; } = "";
    public string GraphColor { get; set; } = "";
    public bool AutomaticWarningColors { get; set; } = true;

	// English on the first start; the system language ("auto") and the others stay selectable.
	public string Language { get; set; } = "en";

	public string Font { get; set; } = "inter";
    // Empty means the base/design font, preserving existing profiles.
    public string TitleFont { get; set; } = "";
    public string LabelFont { get; set; } = "";
    public string ValueFont { get; set; } = "";
    public string GraphFont { get; set; } = "";

	public bool Topmost { get; set; }

	public bool ReserveSpace { get; set; }

	public bool Fahrenheit { get; set; }

	public int IntervalMs { get; set; } = 1000;

	public double TemperatureWarning { get; set; } = 85.0;

	public bool WarningPopup { get; set; } = true;

	public bool ShowIntegratedGpu { get; set; } = false;

	public SensorSource SensorSource { get; set; }

	public string WeatherPlace { get; set; } = "";

	public double? WeatherLatitude { get; set; }

	public double? WeatherLongitude { get; set; }

	public List<WidgetSlot> Widgets { get; set; } = DefaultWidgets();

	public List<string> HiddenValues { get; set; } = new List<string>();
    public int SensorSelectionVersion { get; set; }

    // Since 4.1.2 the hardware widget switches choose the parts of an AIO card. Earlier settings
    // could have those widgets hidden while their AIO parts were shown; keep what the user saw.
    public bool AioWidgetSwitches { get; set; }
    public Dictionary<WidgetStyle,Dictionary<WidgetKind,bool>> DesignWidgetChoices {get;set;}=new();
    /// <summary>6.3.1: the user's last tick or untick of each main widget in a sidebar design; a sidebar design not
    /// set yet starts with it.</summary>
    public Dictionary<WidgetKind,bool> LastWidgetChoices {get;set;}=new();
    /// <summary>6.3.1: the same for the full-screen designs, kept apart from the sidebar.</summary>
    public Dictionary<WidgetKind,bool> LastDesktopWidgetChoices {get;set;}=new();
    /// <summary>6.3.1: Cooling and Power were taken out of the saved sidebar choices once (new default: off).</summary>
    public bool CoolingPowerDefault631 {get;set;}
    // Panel designs: colour set and how the gauge block at the top is drawn.
    public string PanelTheme { get; set; } = "red";
    public string PanelGauges { get; set; } = "dots";
    /// <summary>6.3.1: the lower part of the new glass designs (cores, details, history, memory, drives, network) drawn in glass; off shows the standard panels.</summary>
    public bool GlassParts { get; set; } = true;

    // Fans that have turned at least once (sensor ids). Kept across restarts so an existing fan that is
    // stopped right now still shows with 0 rpm; empty fan headers (always 0 rpm) never get in here.
    public List<string> KnownFans { get; set; } = new();

	public int Columns { get; set; } = 1;

	public int Pages { get; set; } = 1;

	public List<string> PageNames { get; set; } = new List<string>();

	public bool HasPageNames => PageNames.Take(Pages).Any((string n) => n.Length > 0);

	public bool FullScreen { get; set; }

	// Floating: no continuous bar, the cards sit on a transparent window with a gap and a shadow.
	public bool Floating { get; set; }

	// Hide the sidebar while a game or video covers the whole monitor it is on.
	public bool HideInFullscreen { get; set; }

	// Positions of cards moved with Ctrl in the floating sidebar: "<screen>:<widget>#<index>" -> x, y.
	public Dictionary<string, double[]> FloatPositions { get; set; } = new Dictionary<string, double[]>();

	public double PricePerKwh { get; set; } = 0.3;

	public string Currency { get; set; } = "CHF";

	public double BaseWatts { get; set; } = 50.0;

	public string PingTarget { get; set; } = "1.1.1.1";

	public List<string> WorldClocks { get; set; } = new List<string> { "America/New_York", "Asia/Tokyo" };

	/// <summary>6.2: the designs marked with a star in the settings (shown first in the design list).</summary>
	public List<string> FavouriteDesigns { get; set; } = new List<string>();

	/// <summary>6.2: Lumen on a phone or tablet in the home network (off until switched on).</summary>
	public bool PhoneEnabled { get; set; }
	public int PhonePort { get; set; } = PhoneServer.DefaultPort;
	public string PhonePin { get; set; } = "";
	/// <summary>Several pictures a second on the phone, so animated designs move smoothly.</summary>
	public bool PhoneSmooth { get; set; }
	/// <summary>Keys of the devices that entered the PIN (cleared with a new PIN).</summary>
	public List<string> PhoneDevices { get; set; } = new List<string>();
	/// <summary>The design the phone shows ("" = the same as the sidebar).</summary>
	public string PhoneDesign { get; set; } = "";
	/// <summary>6.2: the sidebar changes on its own to the next favourite design: "off", "hour" or "day".</summary>
	public string FavouriteRotation { get; set; } = "off";
	/// <summary>When the favourite design last changed on its own.</summary>
	public DateTime? LastRotation { get; set; }

	public string Notes { get; set; } = "";

	public bool ClickThrough { get; set; }

	public Dictionary<string, string> Labels { get; set; } = new Dictionary<string, string>();

	public static IEnumerable<WidgetStyle> Selectable => new[]
    {
		WidgetStyle.Standard,
		WidgetStyle.Segments,
		WidgetStyle.Table,
		WidgetStyle.Pill,
		WidgetStyle.FillBars,
		WidgetStyle.Split,
		WidgetStyle.PillRow,
		WidgetStyle.KeyFigures,
		WidgetStyle.BadgeList,
		WidgetStyle.TwinFocus,
        WidgetStyle.Duplex,
        WidgetStyle.SignalRows,
        WidgetStyle.OpenPanel,
        WidgetStyle.Clarity,
        WidgetStyle.ControlDeck,
        WidgetStyle.ClarityColor,
        WidgetStyle.ClarityRows,
        WidgetStyle.ClarityTiles,
        WidgetStyle.Evolution,
        WidgetStyle.Dial,
        WidgetStyle.HistoryGraph,
        WidgetStyle.RingPair,
        WidgetStyle.LevelColumns,
        WidgetStyle.NeonHud,
        WidgetStyle.NeonTiles,
        WidgetStyle.Thermostat,
        WidgetStyle.SmartPanel,
        WidgetStyle.PurpleDash,
        WidgetStyle.SciFi,
        WidgetStyle.PurpleList,
        WidgetStyle.SegmentGraph,
        WidgetStyle.TableGraph,
        WidgetStyle.BadgeListGraph,
        WidgetStyle.NeonHudGraph,
        WidgetStyle.Pure,
        WidgetStyle.CleanDark,
        WidgetStyle.CompactPro,
        WidgetStyle.PerformanceView,
        WidgetStyle.PureBar,
        WidgetStyle.PureNumber,
        WidgetStyle.PureSegments,
        WidgetStyle.Meridian,
        WidgetStyle.Strata,
        WidgetStyle.Vector,
        WidgetStyle.Orbit,
        WidgetStyle.Lucent,
        WidgetStyle.Circuit,
        WidgetStyle.Panorama,
        WidgetStyle.Terminal,
        WidgetStyle.Thermal,
        WidgetStyle.MosaicPro,
        WidgetStyle.RibbonFlow,
        WidgetStyle.SplitLens,
        WidgetStyle.PixelDeck,
        WidgetStyle.HorizonSync,
        WidgetStyle.SplitFlap,
        WidgetStyle.MeasureTape,
        WidgetStyle.HardwareMap,
        WidgetStyle.CaseAmdEdition,WidgetStyle.CaseNvidiaEdition,WidgetStyle.CaseIntelEdition,WidgetStyle.CaseStudio,WidgetStyle.CaseCommandCenter,
        WidgetStyle.CaseCyanGlass, WidgetStyle.AioBoardCard, WidgetStyle.AioDoubleTable,
        WidgetStyle.AioQuadrants, WidgetStyle.AioNetworkCenter,
        WidgetStyle.AioTypeBlock, WidgetStyle.AioOrbitNetwork, WidgetStyle.AioThermalGrid,
        WidgetStyle.AioSignalRack, WidgetStyle.AioIsometricCore, WidgetStyle.AioPrecision,
        WidgetStyle.AioStudioLight, WidgetStyle.AioInstrument,
        WidgetStyle.AioAuroraFusion, WidgetStyle.AioCarbonPulse,
        WidgetStyle.AioIsometricAtlas, WidgetStyle.AioIsometricTiles, WidgetStyle.AioIsometricRig, WidgetStyle.AioIsometricPedestals, WidgetStyle.AioIsometricCompact, WidgetStyle.AioIsometricRings, WidgetStyle.AioMainboardMap, WidgetStyle.AioMainboardDesktop,
        WidgetStyle.AioMainboardCores,
        WidgetStyle.AioPanel, WidgetStyle.AioPanelRings, WidgetStyle.AioPanelHeader, WidgetStyle.AioPanelPlain,
        WidgetStyle.AioMainboardMapRed, WidgetStyle.AioMainboardCoresRed, WidgetStyle.AioTypeBlockRed, WidgetStyle.AioOrbitNetworkRed, WidgetStyle.AioThermalGridRed, WidgetStyle.AioSignalRackRed, WidgetStyle.AioIsometricCoreRed, WidgetStyle.AioPrecisionRed, WidgetStyle.AioStudioLightRed, WidgetStyle.AioInstrumentRed, WidgetStyle.AioAuroraFusionRed, WidgetStyle.AioCarbonPulseRed, WidgetStyle.AioIsometricAtlasRed, WidgetStyle.AioIsometricTilesRed, WidgetStyle.AioIsometricRigRed, WidgetStyle.AioIsometricPedestalsRed, WidgetStyle.AioIsometricCompactRed, WidgetStyle.AioIsometricRingsRed
	}.Concat(DarkAioDesigns.All.Select(item => item.Style)).Concat(new[] { WidgetStyle.AioTealInstruments, WidgetStyle.AioAmberInstruments })
        .Concat(NeoDesigns.All.Select(item => item.Style));

	public int ColumnCount
	{
		get
		{
			if (!Horizontal)
			{
				return Math.Max(1, Columns);
			}
			return Math.Max(1, Enumerable.Range(1, Pages).SelectMany((int pg) => Layout(null, pg)).Select(Units)
				.DefaultIfEmpty(1)
				.Max());
		}
	}

	public string PageName(int page)
	{
		if (page < 1 || page > PageNames.Count || PageNames[page - 1].Length <= 0)
		{
			return page.ToString();
		}
		return PageNames[page - 1];
	}

	public int EffectivePage(WidgetSlot slot) => Math.Clamp(slot.Page, 1, Pages);

	public IEnumerable<WidgetSlot> WidgetsOnPage(int page) =>
		Widgets.Where(w => w.Visible && EffectivePage(w) == page);

	public static bool VisibleByDefault(WidgetKind k)
	{
		switch (k)
		{
		case WidgetKind.Clock:
		case WidgetKind.Battery:
		case WidgetKind.Cpu:
		case WidgetKind.Gpu:
		case WidgetKind.Cooling:
		case WidgetKind.Memory:
		case WidgetKind.Drives:
		case WidgetKind.Network:
			return true;
		default:
			return false;
		}
	}

	public static bool HasStyles(WidgetKind k)
	{
		if ((uint)k <= 18u || k == WidgetKind.Overview || k == WidgetKind.DriveHealth)
		{
			return true;
		}
		return false;
	}

	public static WidgetStyle Successor(WidgetStyle style) =>
        style == WidgetStyle.AioMinMax || RemovedLayouts.Contains(style) ? WidgetStyle.CaseCyanGlass
            : DarkAioDesigns.WasRemoved(style) ? WidgetStyle.AioTitaniumRack
            : Selectable.Contains(style) ? style : WidgetStyle.Standard;

	public static List<WidgetSlot> DefaultWidgets()
	{
		return (from k in Enum.GetValues<WidgetKind>()
			select new WidgetSlot
			{
				Kind = k,

                HiddenSensors = SensorDefaults.For(k),
				Visible = VisibleByDefault(k)
			}).ToList();
	}

    /// <summary>Values the widget's own device never reports (for example the temperature of integrated
    /// graphics): they are left out like an unticked value instead of showing an empty "—" row.</summary>
    [JsonIgnore]
    public Func<string, bool>? Unreported { get; set; }

	public bool Shows(string value)
	{
        if (Unreported?.Invoke(value) == true) return false;
        if (EssentialsNow && Lumen.Core.Essentials.Detail(value)) return false;
        if (value.StartsWith("aio.") && ActiveWidget is WidgetSlot aio && AioDesigns.Contains(aio.Style)
            && !AioDesigns.SensorDefault(aio.DefaultsStyle,value) && !(aio.AioEnabledSensors?.Contains(value) ?? false)
            && !(value.StartsWith("aio.cpu.core.")&&(aio.AioEnabledSensors?.Contains("aio.cpu.cores")??false))
            // A board temperature ticked by hand (before 5.7.0) keeps the Mainboard part on.
            && !(value=="aio.board"&&(aio.AioEnabledSensors?.Any(k=>k.StartsWith("aio.board."))??false))) return false;
		return !HiddenValues.Contains(value) && !(ActiveWidget?.HiddenSensors.Contains(value) ?? false);
	}

    [JsonIgnore]
    public WidgetSlot? ActiveWidget { get; private set; }

    public Settings ForWidget(WidgetKind kind)
    {
        var scoped = (Settings)MemberwiseClone();
        scoped.ActiveWidget = Widgets.FirstOrDefault(w => w.Kind == kind);
        // Keep the two layers separate so an explicit per-widget change is effective immediately.
        scoped.HiddenValues = HiddenValues;
        return scoped.Boosted();
    }

    public Settings ForSlot(WidgetSlot slot)
    {
        var scoped = (Settings)MemberwiseClone(); scoped.ActiveWidget = slot; return scoped.Boosted();
    }

	public string? Label(string key)
	{
		if (!Labels.TryGetValue(key, out string value) || !(value != "-"))
		{
			return null;
		}
		return value;
	}

	public bool Hidden(string key)
	{
		if (Labels.TryGetValue(key, out string value))
		{
			return value == "-";
		}
		return false;
	}

	public static string DefaultPath()
	{
		string text = Path.Combine(Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory, "lumen-settings.json");
		try
		{
			using (File.Open(text, FileMode.OpenOrCreate, FileAccess.ReadWrite))
			{
			}
			if (new FileInfo(text).Length == 0L)
			{
				File.Delete(text);
			}
			return text;
		}
		catch
		{
			string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Lumen");
			Directory.CreateDirectory(text2);
			return Path.Combine(text2, "lumen-settings.json");
		}
	}

	/// <summary>
	/// What the sidebar shows on its first start: register 1 "HW" with processor, graphics card, memory,
	/// drives and network; register 2 "INFO" with clock and date, world clocks, calendar and weather.
	/// Everything else is hidden and can be ticked in the settings.
	/// </summary>
	public static Settings Starter()
	{
		var s = new Settings { Pages = 2, PageNames = new List<string> { "HW", "INFO" } };
		var hw = new[] { WidgetKind.Cpu, WidgetKind.Gpu, WidgetKind.Memory, WidgetKind.Drives, WidgetKind.Network };
		var info = new[] { WidgetKind.Clock, WidgetKind.WorldClocks, WidgetKind.Calendar, WidgetKind.Weather };
		foreach (WidgetSlot w in s.Widgets)
		{
			w.Visible = hw.Contains(w.Kind) || info.Contains(w.Kind);
			w.Page = info.Contains(w.Kind) ? 2 : 1;
		}
		return Normalize(s);
	}

	public static Settings Load(string path)
	{
		if (!File.Exists(path))
		{
			return Starter();
		}
		try
		{
			return Normalize(JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), Json) ?? new Settings());
		}
		catch (Exception e) when (e is JsonException || e is NotSupportedException || e is ArgumentException || e is InvalidOperationException)
		{
			// The file is damaged. Keep a copy before the defaults are saved over it, so the user's
			// widgets, registers and colours can still be recovered by hand.
			Preserve(path);
			return new Settings();
		}
		catch
		{
			// Unreadable for now (locked by another program, no access): defaults for this run only.
			return new Settings();
		}
	}

	private static void Preserve(string path)
	{
		try
		{
			string directory = Path.GetDirectoryName(path) ?? ".";
			string name = Path.GetFileNameWithoutExtension(path);
			string target = Path.Combine(directory, $"{name}.broken-{DateTime.Now:yyyyMMdd-HHmmss}.json");
			File.Copy(path, target, overwrite: false);
		}
		catch
		{
		}
	}

	public void Save(string path)
	{
		string text = path + ".tmp";
		File.WriteAllText(text, JsonSerializer.Serialize(this, Json));
		File.Move(text, path, overwrite: true);
	}

	public static Settings Normalize(Settings s)
	{
		// 6.3.1: numbers no longer count by default. "Full" (the old default) becomes "graphics" once: the animated designs
		// keep moving, every other design shows each reading at once. "Off" and "Subtle" stay as they were chosen.
		// 6.3.1: "Cooling and mainboard" and "Power and cost" start off in the sidebar designs. The choices saved so far
		// (also just by visiting a design, when they were on by default in AIO) are forgotten once, so every sidebar
		// design starts with the new default or the user's next choice; the full-screen designs keep theirs.
		if (!s.CoolingPowerDefault631)
		{
			foreach (var (design, choices) in s.DesignWidgetChoices ?? new())
				if (choices != null && !AioDesigns.Desktop(design)) { choices.Remove(WidgetKind.Cooling); choices.Remove(WidgetKind.Power); }
			s.CoolingPowerDefault631 = true;
		}
		if (!s.MotionGraphicsDefault)
		{
			if (MotionOf(s) == "full") s.MotionLevel = "graphics";
			s.MotionGraphicsDefault = true;
		}
		foreach (WidgetSlot item in s.Widgets ?? new List<WidgetSlot>())
		{
			if (item != null)
			{
				item.Style = Successor(item.Style);
				// 5.0.2: the one "aio.graphs" switch (shown under Processor) becomes one switch per part. Switched off
				// there, it meant the processor chart; switched on in a Panel design, it meant all charts.
				if (item.HiddenSensors?.Remove("aio.graphs") == true) item.HiddenSensors.Add("aio.cpu.history");
				if (item.AioEnabledSensors?.Remove("aio.graphs") == true)
					foreach (string g in new[] { "aio.cpu", "aio.gpu", "aio.cooling", "aio.system.ram", "aio.drives", "aio.network" }) item.AioEnabledSensors.Add(g + ".history");
				// "System" is no longer one switch: switched off, it meant RAM (the drive temperatures are switched under Drives);
				// the interim "System · History chart" is the RAM history.
				if (item.HiddenSensors?.Remove("aio.system") == true && !item.HiddenSensors.Contains("aio.system.ram")) item.HiddenSensors.Add("aio.system.ram");
				if (item.HiddenSensors?.Remove("aio.system.history") == true) item.HiddenSensors.Add("aio.system.ram.history");
				if (item.AioEnabledSensors?.Remove("aio.system.history") == true) item.AioEnabledSensors.Add("aio.system.ram.history");
				item.Accent = (item.Accent != null && IsHexColor(item.Accent.Trim())) ? item.Accent.Trim() : "";
			}
		}
		if (s.HiddenValues?.Remove("aio.graphs") == true) s.HiddenValues.Add("aio.cpu.history");
		s.Width = (double.IsFinite(s.Width) ? Math.Clamp(s.Width, MinColumnWidth, MaxColumnWidth) : 300.0);
		s.IntervalMs = Math.Clamp(s.IntervalMs, 500, 5000);
		s.TemperatureWarning = (double.IsFinite(s.TemperatureWarning) ? Math.Clamp(s.TemperatureWarning, 50.0, 110.0) : 85.0);
		s.Opacity = (double.IsFinite(s.Opacity) ? Math.Clamp(s.Opacity, 0.2, 1.0) : 0.55);
		s.LiveBackground = LiveBackgrounds.Contains(s.LiveBackground) ? s.LiveBackground : "off";
		s.TextScale = (double.IsFinite(s.TextScale) ? Math.Clamp(s.TextScale, 0.5, 2.0) : 1.0);
		s.Theme = ThemeMode.Dark;   // 6.3.1: Lumen is dark only (the user's choice) – a light theme set earlier goes back to dark
		s.Screen = Math.Max(0, s.Screen);
		s.FloatPositions = (s.FloatPositions ?? new Dictionary<string, double[]>()).Where((KeyValuePair<string, double[]> kv) => kv.Value != null && kv.Value.Length == 2 && kv.Value.All(double.IsFinite)).ToDictionary((KeyValuePair<string, double[]> kv) => kv.Key, (KeyValuePair<string, double[]> kv) => kv.Value);
		s.Colors = (string.IsNullOrWhiteSpace(s.Colors) ? "state" : s.Colors.Trim());
		s.Background = (string.IsNullOrWhiteSpace(s.Background) ? "graphite" : s.Background.Trim().ToLowerInvariant());
		bool flag;
		switch (s.Colors)
		{
		case "state":
		case "windows":
		case "mono":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag && !IsHexColor(s.Colors))
		{
			s.Colors = "state";
		}
		s.ValueColor = s.ValueColor?.Trim() is { } vc && IsHexColor(vc) ? vc.ToUpperInvariant() : "";
		s.LabelColor = s.LabelColor?.Trim() is { } lc && IsHexColor(lc) ? lc.ToUpperInvariant() : "";
		s.Language = "en";
		s.Font = (Fonts.Contains(s.Font?.Trim().ToLowerInvariant()) ? s.Font.Trim().ToLowerInvariant() : "inter");
		s.TitleFont = FontCatalog.Normalize(s.TitleFont);
        s.LabelFont = FontCatalog.Normalize(s.LabelFont);
        s.ValueFont = FontCatalog.Normalize(s.ValueFont);
        s.GraphFont = FontCatalog.Normalize(s.GraphFont);
        Settings settings = s;
		if (settings.WeatherPlace == null)
		{
			string text = (settings.WeatherPlace = "");
		}
		s.Columns = Math.Clamp(s.Columns, 1, 6);
		s.Pages = Math.Clamp(s.Pages, 1, 6);
		if (!Enum.IsDefined(s.Edge))
		{
			s.Edge = Edge.Right;
		}
		if (!Enum.IsDefined(s.SensorSource))
		{
			s.SensorSource = SensorSource.Builtin;
		}
		s.BarHeight = (double.IsFinite(s.BarHeight) ? Math.Clamp(s.BarHeight, 40.0, 700.0) : 300.0);
		s.PageNames = (from i in Enumerable.Range(0, 6)
			select (s.PageNames ?? new List<string>()).ElementAtOrDefault(i)?.Trim() ?? "" into n
			select (n.Length <= 16) ? n : n.Substring(0, 16)).ToList();
		s.PricePerKwh = (double.IsFinite(s.PricePerKwh) ? Math.Clamp(s.PricePerKwh, 0.0, 5.0) : 0.3);
		s.BaseWatts = (double.IsFinite(s.BaseWatts) ? Math.Clamp(s.BaseWatts, 0.0, 500.0) : 50.0);
		s.Currency = (string.IsNullOrWhiteSpace(s.Currency) ? "CHF" : s.Currency.Trim().Substring(0, Math.Min(5, s.Currency.Trim().Length)));
		s.PingTarget = (string.IsNullOrWhiteSpace(s.PingTarget) ? "1.1.1.1" : s.PingTarget.Trim());
		s.WorldClocks = (s.WorldClocks ?? new List<string>()).Where((string z) => !string.IsNullOrWhiteSpace(z)).Distinct().Take(4)
			.ToList();
		if (s.PhonePort < 1024 || s.PhonePort > 65535) s.PhonePort = PhoneServer.DefaultPort;
		if (s.PhonePin == null || s.PhonePin.Length != 4 || !s.PhonePin.All(char.IsDigit)) s.PhonePin = PhoneServer.NewPin();
		s.PhoneDevices = (s.PhoneDevices ?? new List<string>()).Where(d => d != null && d.Length == 32 && d.All(Uri.IsHexDigit)).Distinct().TakeLast(20).ToList();
		if (s.FavouriteRotation is not ("off" or "hour" or "day")) s.FavouriteRotation = "off";
		if (!string.IsNullOrEmpty(s.PhoneDesign) && !(Enum.TryParse<WidgetStyle>(s.PhoneDesign, out var phoneStyle) && Selectable.Contains(phoneStyle) && !AioDesigns.Desktop(phoneStyle))) s.PhoneDesign = "";
		s.PhoneDesign ??= "";
		s.FavouriteDesigns = (s.FavouriteDesigns ?? new List<string>()).Where(f => Enum.TryParse<WidgetStyle>(f, out var st) && Selectable.Contains(st)).Distinct().ToList();
		settings = s;
		if (settings.Notes == null)
		{
			string text = (settings.Notes = "");
		}
		s.Labels = new Dictionary<string, string>();
		s.HiddenValues = (from v in s.HiddenValues ?? new List<string>()
			where !string.IsNullOrWhiteSpace(v)
			select Regex.Replace(v, "^drive:.*?/(nvme|hdd|ssd|ata|storage|scsi|usb)[^/]*/(\\d+)$", "drive:/disk/$2")).Distinct().ToList();
		HashSet<WidgetKind> seen = new HashSet<WidgetKind>();
		s.Widgets = (s.Widgets ?? new List<WidgetSlot>()).Where((WidgetSlot w) => w != null && Enum.IsDefined(w.Kind) && seen.Add(w.Kind)).ToList();
		foreach (WidgetSlot widget in s.Widgets)
		{
            if (!DriveOrdering.Modes.Contains(widget.DriveOrder)) widget.DriveOrder = "system";
            widget.GraphicScale = double.IsFinite(widget.GraphicScale) ? Math.Clamp(widget.GraphicScale, 0.5, 2.0) : 1.0;
            widget.ValueScale = double.IsFinite(widget.ValueScale) ? Math.Clamp(widget.ValueScale, 0.5, 2.0) : 1.0;
            widget.LabelScale = double.IsFinite(widget.LabelScale) ? Math.Clamp(widget.LabelScale, 0.5, 2.0) : 1.0;
            widget.WidgetScale = double.IsFinite(widget.WidgetScale) ? Math.Clamp(widget.WidgetScale, 0.5, 2.0) : 1.0;
            widget.HeroScale = double.IsFinite(widget.HeroScale) ? Math.Clamp(widget.HeroScale, 0.5, 2.0) : 1.0;
            widget.HiddenSensors = (widget.HiddenSensors ?? new List<string>()).Where(k => !string.IsNullOrWhiteSpace(k)).Distinct().ToList();
            widget.AioEnabledSensors = (widget.AioEnabledSensors ?? new List<string>()).Where(k=>!string.IsNullOrWhiteSpace(k)&&k.StartsWith("aio.")).Distinct().ToList();
            // 6.2: the first AIO design sets the starting sensor selection once; later designs keep it.
            if (!(Enum.TryParse<WidgetStyle>(widget.AioDefaults, out var baseline) && AioDesigns.Contains(baseline)))
                widget.AioDefaults = AioDesigns.Contains(widget.Style) ? widget.Style.ToString() : "";
            widget.HiddenSensors.RemoveAll(k => k.StartsWith("cpu.core:", StringComparison.Ordinal));
            // Earlier versions treated every newly offered SMART statistic as selected. Apply the
            // requested compact drive selection once, independently of the chosen design.
            if (s.SensorSelectionVersion < SensorDefaults.SelectionVersion && widget.Kind == WidgetKind.Drives)
                foreach (string key in SensorDefaults.For(WidgetKind.Drives))
                    if (!widget.HiddenSensors.Contains(key)) widget.HiddenSensors.Add(key);
            // Version 3: the running-fans count ("Fans 2/2") is off by default; switched off once for existing settings.
            if (s.SensorSelectionVersion < 3 && widget.Kind == WidgetKind.Cooling && !widget.HiddenSensors.Contains("cooling.fancount"))
                widget.HiddenSensors.Add("cooling.fancount");
            if (s.SensorSelectionVersion < 1)
                foreach (var group in SensorDefaults.Groups)
                    if (widget.HiddenSensors.Contains(group.Key))
                        foreach (string key in group.Value)
                            if (!widget.HiddenSensors.Contains(key)) widget.HiddenSensors.Add(key);
			widget.Column = Math.Clamp(widget.Column, 0, 6);
			widget.Page = Math.Clamp(widget.Page, 1, 6);
			widget.Name = (widget.Name ?? "").Trim();
			widget.HardwareName = (widget.HardwareName ?? "").Trim();
			if (widget.Name.Length > 40)
			{
				widget.Name = widget.Name.Substring(0, 40);
			}
			if (widget.HardwareName.Length > 60)
			{
				widget.HardwareName = widget.HardwareName.Substring(0, 60);
			}
			if (!Enum.IsDefined(widget.Style) || !HasStyles(widget.Kind))
			{
				widget.Style = WidgetStyle.Standard;
			}
		}
		WidgetKind[] values = Enum.GetValues<WidgetKind>();
		foreach (WidgetKind widgetKind in values)
		{
			if (!seen.Add(widgetKind))
			{
				continue;
			}
			int index = 0;
			for (int num2 = 0; num2 < s.Widgets.Count; num2++)
			{
				if (s.Widgets[num2].Kind < widgetKind)
				{
					index = num2 + 1;
				}
			}
			s.Widgets.Insert(index, new WidgetSlot
			{
				Kind = widgetKind,

                HiddenSensors = SensorDefaults.For(widgetKind),
				Visible = VisibleByDefault(widgetKind)
			});
		}
        if (s.SensorSelectionVersion < 1)
            foreach (var group in SensorDefaults.Groups)
                if (s.HiddenValues.Contains(group.Key))
                    foreach (string key in group.Value)
                        if (!s.HiddenValues.Contains(key)) s.HiddenValues.Add(key);
        s.SensorSelectionVersion = SensorDefaults.SelectionVersion;
        if (!s.AioWidgetSwitches)
        {
            if (s.Widgets.Any(w => w.Kind == WidgetKind.Overview && AioDesigns.Contains(w.Style))) AioDesigns.ShowAllParts(s);
            s.AioWidgetSwitches = true;
        }
        ColourRules.Normalize(s);
		return s;
	}

	/// <summary>Order and rough height of the AIO parts, for spreading them over the columns.</summary>
	private static readonly (WidgetKind Kind, double Height)[] AioPartOrder =
		{ (WidgetKind.Cpu, 3), (WidgetKind.Gpu, 3), (WidgetKind.Memory, 1), (WidgetKind.Drives, 2), (WidgetKind.Network, 1.5), (WidgetKind.Cooling, 1.5), (WidgetKind.Power, 1) };

	/// <summary>
	/// 6.2: with 2–6 columns an AIO sidebar design is no longer one long card in one column: its parts are spread over the
	/// columns in their usual order (CPU, GPU, RAM | drives, network, fans …), each column a card of the same design, so
	/// every value has the room of a whole column. Full-screen and dashboard designs stay one piece.
	/// </summary>
	private List<WidgetSlot> SplitAio(List<WidgetSlot> visible, int n)
	{
		int at = visible.FindIndex(w => w.Kind == WidgetKind.Overview && AioDesigns.Contains(w.Style) && !AioDesigns.Desktop(w.Style) && !AioDesigns.Dashboard(w.Style) && w.AioParts == null);
		if (at < 0) return visible;
		var aio = visible[at];
		var parts = AioPartOrder.Where(p => !AioWidgetSwitches || Widgets.FirstOrDefault(w => w.Kind == p.Kind)?.Visible != false).ToList();
		int groups = Math.Min(n, parts.Count);
		if (groups < 2) return visible;
		// Contiguous groups of about equal height.
		double total = parts.Sum(p => p.Height), share = total / groups, sum = 0;
		var split = new List<List<WidgetKind>> { new() };
		for (int i = 0; i < parts.Count; i++)
		{
			int left = parts.Count - i, open = groups - split.Count;
			if (split[^1].Count > 0 && (sum + parts[i].Height / 2 > share * split.Count || left <= open) && split.Count < groups) split.Add(new());
			split[^1].Add(parts[i].Kind); sum += parts[i].Height;
		}
		var result = new List<WidgetSlot>(visible);
		result.RemoveAt(at);
		result.InsertRange(at, split.Select((g, i) => aio.PartOf(g, i + 1)));
		return result;
	}

	public static double Weight(WidgetSlot w)
	{
		double num2 = w.Style switch
		{
			WidgetStyle.Segments or WidgetStyle.FillBars or WidgetStyle.BadgeList => 0.55,
			WidgetStyle.Table => 0.6,
			WidgetStyle.Pill => 0.32,
			WidgetStyle.Split or WidgetStyle.PillRow => 0.45,
			WidgetStyle.KeyFigures => 0.5,
			_ => 1.0
		};
		double num3;
		switch (w.Kind)
		{
		case WidgetKind.Cpu:
		case WidgetKind.Gpu:
			num3 = 2.0;
			break;
		case WidgetKind.Calendar:
		case WidgetKind.Cooling:
		case WidgetKind.Network:
			num3 = 1.7;
			break;
		case WidgetKind.Weather:
		case WidgetKind.Processes:
			num3 = 1.4;
			break;
		case WidgetKind.Clock:
		case WidgetKind.Drives:
			num3 = 1.2;
			break;
		case WidgetKind.WorldClocks:
			num3 = 0.8;
			break;
		default:
			num3 = 1.05;
			break;
		}
		return num2 * num3;
	}

	public List<List<WidgetSlot>> Layout(Func<WidgetSlot, double>? weight = null, int page = 1, Func<WidgetSlot, int>? cards = null)
	{
		if (weight == null)
		{
			weight = Weight;
		}
		List<WidgetSlot> visible = AioDesigns.Group(WidgetsOnPage(page), Widgets.FirstOrDefault(w => w.Kind == WidgetKind.Overview));
		if (Horizontal)
		{
			return BarRows(visible, cards ?? ((Func<WidgetSlot, int>)((WidgetSlot _) => 1)));
		}
		int n = ColumnsInUse;
		if (n < 2)
		{
			return new List<List<WidgetSlot>> { visible };
		}
		visible = SplitAio(visible, n);
		double[] array = new double[n];
		foreach (WidgetSlot item in visible.Where((WidgetSlot w) => Pinned(w) >= 0))
		{
			array[Pinned(item)] += weight(item);
		}
		List<WidgetSlot> list = visible.Where((WidgetSlot w) => Pinned(w) < 0).ToList();
		Dictionary<WidgetSlot, int> dictionary = new Dictionary<WidgetSlot, int>();
		if (n == 2)
		{
			int count = list.Count;
			if (count > 0 && count <= 16)
			{
				int num = 0;
				double num2 = double.MaxValue;
				double[] array2 = list.Select(weight).ToArray();
				for (int num3 = 0; num3 < 1 << list.Count; num3++)
				{
					double num4 = array[0];
					double num5 = array[1];
					for (int num6 = 0; num6 < list.Count; num6++)
					{
						if ((num3 & (1 << num6)) == 0)
						{
							num4 += array2[num6];
						}
						else
						{
							num5 += array2[num6];
						}
					}
					double num7 = Math.Max(num4, num5);
					if (num7 < num2 - 0.5)
					{
						num2 = num7;
						num = num3;
					}
				}
				for (int num8 = 0; num8 < list.Count; num8++)
				{
					dictionary[list[num8]] = (((num & (1 << num8)) != 0) ? 1 : 0);
				}
				goto IL_02a1;
			}
		}
		foreach (WidgetSlot item2 in list.OrderByDescending(weight))
		{
			int num9 = (dictionary[item2] = Array.IndexOf(array, array.Min()));
			array[num9] += weight(item2);
		}
		goto IL_02a1;
		IL_02a1:
		List<List<WidgetSlot>> list2 = (from _ in Enumerable.Range(0, n)
			select new List<WidgetSlot>()).ToList();
		foreach (WidgetSlot item3 in visible)
		{
			list2[(Pinned(item3) >= 0) ? Pinned(item3) : dictionary[item3]].Add(item3);
		}
		if (!visible.Any((WidgetSlot w) => Pinned(w) >= 0))
		{
			list2 = list2.OrderBy((List<WidgetSlot> c) => (c.Count != 0) ? visible.IndexOf(c[0]) : int.MaxValue).ToList();
		}
		return list2;
		int Pinned(WidgetSlot w)
		{
			if (w.Column <= 0)
			{
				return -1;
			}
			return Math.Min(w.Column, n) - 1;
		}
	}

	// All remaining designs occupy a complete cell.
	public static bool IsHalf(WidgetSlot w) => false;

	public static int Units(List<WidgetSlot> row)
	{
		int num = 0;
		for (int i = 0; i < row.Count; i++)
		{
			num++;
			if (IsHalf(row[i]) && i + 1 < row.Count && IsHalf(row[i + 1]))
			{
				i++;
			}
		}
		return num;
	}

	private List<List<WidgetSlot>> BarRows(List<WidgetSlot> visible, Func<WidgetSlot, int> cards)
	{
		int n = Math.Max(1, Columns);
		List<List<WidgetSlot>> list = new List<List<WidgetSlot>>();
		for (int i = 0; i < visible.Count; i++)
		{
			if (IsHalf(visible[i]) && i + 1 < visible.Count && IsHalf(visible[i + 1]) && Pinned(visible[i]) == Pinned(visible[i + 1]))
			{
				list.Add(new List<WidgetSlot>
				{
					visible[i],
					visible[i + 1]
				});
				i++;
			}
			else
			{
				list.Add(new List<WidgetSlot> { visible[i] });
			}
		}
		List<List<List<WidgetSlot>>> list2 = (from _ in Enumerable.Range(0, n)
			select new List<List<WidgetSlot>>()).ToList();
		foreach (List<WidgetSlot> item in list.Where((List<WidgetSlot> u) => Pinned(u[0]) >= 0))
		{
			list2[Pinned(item[0])].Add(item);
		}
		int total = ((IEnumerable<List<WidgetSlot>>)list).Sum((Func<List<WidgetSlot>, int>)Size);
		int[] array = (from num2 in Enumerable.Range(0, n)
			select total / n + ((num2 < total % n) ? 1 : 0)).ToArray();
		int[] array2 = list2.Select((List<List<WidgetSlot>> row) => ((IEnumerable<List<WidgetSlot>>)row).Sum((Func<List<WidgetSlot>, int>)Size)).ToArray();
		int num = 0;
		foreach (List<WidgetSlot> item2 in list.Where((List<WidgetSlot> u) => Pinned(u[0]) < 0))
		{
			for (; num < n - 1 && array2[num] + Size(item2) > array[num] && array2[num] > 0; num++)
			{
			}
			list2[num].Add(item2);
			array2[num] += Size(item2);
		}
		return list2.Select((List<List<WidgetSlot>> row) => row.OrderBy((List<WidgetSlot> u) => visible.IndexOf(u[0])).SelectMany((List<WidgetSlot> u) => u).ToList()).ToList();
		int Pinned(WidgetSlot w)
		{
			if (w.Column <= 0)
			{
				return -1;
			}
			return Math.Min(w.Column, n) - 1;
		}
		int Size(List<WidgetSlot> u)
		{
			if (u.Count != 2)
			{
				return Math.Max(1, cards(u[0]));
			}
			return 1;
		}
	}

	public static bool IsHexColor(string v)
	{
		if (v.Length == 7 && v[0] == '#')
		{
			return v.Substring(1, v.Length - 1).All(Uri.IsHexDigit);
		}
		return false;
	}
}
