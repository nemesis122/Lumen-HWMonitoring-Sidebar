using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Lumen.Core;

namespace Lumen.App;

public sealed class SidebarView : Border
{
	private readonly Palette p;

	private readonly Settings settings;

	private readonly List<IWidget> widgets = new List<IWidget>();

	private readonly Border hint;

	private readonly TextBlock emptyNote;

	private readonly Ellipse statusDot;

	private readonly TextBlock statusText;

	private readonly List<StackPanel> lists = new List<StackPanel>();

	private readonly FitPanel fit;

	private readonly Grid barRows = new Grid();

	private FloatPanel? floating;

	private readonly LiveBackdrop? backdrop;

	private Border? floatHeader;

	// A card was moved in the floating sidebar; the new position should be saved.
	public event Action? LayoutChanged;

	public bool IsOverCard(Point point) => floating?.IsOverCard(point) ?? true;

	private int gpuCount = 1;

	private string unreported = "";

	private Metrics metrics;

	private bool compacted;

	private bool balanced;

	private int rebalanceTries;

	private Dictionary<WidgetKind, double>? measured;

	private readonly Dictionary<WidgetKind, List<Control>> builtCards = new Dictionary<WidgetKind, List<Control>>();

	private Snapshot? last;

	private History? lastHistory;

	private static int page = 1;

	private readonly WrapPanel tabs = new WrapPanel
	{
		Orientation = Orientation.Horizontal,
		Margin = new Thickness(12.0, 0.0, 0.0, 0.0),
		VerticalAlignment = VerticalAlignment.Center
	};

	public event Action? SettingsRequested;

	public event Action? ElevateRequested;

	public SidebarView(Settings settings, Palette palette, bool growValues = true)
	{
		SidebarView sidebarView = this;
		p = palette;
		this.growValues = growValues;
		this.settings = settings;
		this.metrics = Metrics.For(settings.Density);
		Ui.Modern = settings.Modern;
		Metrics metrics = this.metrics;
		base.Background = settings.Floating ? Brushes.Transparent : Palette.Brush(p.Surface);
		base.BorderBrush = Palette.Brush(p.Stroke);
		Edge edge = settings.Edge;
		base.BorderThickness = (((settings.FullScreen && !settings.Horizontal) || settings.Floating) ? new Thickness(0.0) : (edge switch
		{
			Edge.Right => new Thickness(1.0, 0.0, 0.0, 0.0), 
			Edge.Top => new Thickness(0.0, 0.0, 0.0, 1.0), 
			Edge.Bottom => new Thickness(0.0, 1.0, 0.0, 0.0), 
			_ => new Thickness(0.0, 0.0, 1.0, 0.0), 
		}));
		Image logo = Ui.NemesisLogo(settings.Horizontal ? 26.0 : 36.0);
		statusDot = new Ellipse
		{
			Width = 6.0,
			Height = 6.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		statusText = Ui.Text("", 10.5, p.Soft, FontWeight.DemiBold);
		Border border = new Border
		{
			Background = Palette.Brush(p.Track),
			CornerRadius = new CornerRadius(9.0),
			Padding = new Thickness(7.0, 2.0, 8.0, 2.0),
			Margin = new Thickness(10.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			Child = Ui.Row(5.0, statusDot, statusText)
		};
		Button button = new Button
		{
			Content = Ui.Glyph("M8,5.5 A2.5,2.5 0 1 1 7.99,5.5 Z M8,1 V3 M8,13 V15 M1,8 H3 M13,8 H15 M3.05,3.05 L4.46,4.46 M11.54,11.54 L12.95,12.95 M3.05,12.95 L4.46,11.54 M11.54,4.46 L12.95,3.05", p.Soft),
			Background = Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Padding = new Thickness(6.0),
			CornerRadius = new CornerRadius(8.0),
			Cursor = new Cursor(StandardCursorType.Hand),
			VerticalAlignment = VerticalAlignment.Center
		};
		ToolTip.SetTip(button, L.T("Settings"));
		button.Click += delegate
		{
			sidebarView.SettingsRequested?.Invoke();
		};
		bool flag = settings.Pages > 1 && settings.HasPageNames;
		Grid grid = Ui.Columns("Auto,Auto,*,Auto", logo, border, flag ? new Control() : tabs, button);
		if (flag)
		{
			tabs.Margin = new Thickness(2.0, 0.0, 0.0, 0.0);
		}
		page = Math.Clamp(page, 1, settings.Pages);
		grid.PointerWheelChanged += delegate(object? _, PointerWheelEventArgs e)
		{
			if (settings.Pages >= 2)
			{
				sidebarView.Show(page + ((e.Delta.Y < 0.0) ? 1 : (-1)));
				e.Handled = true;
			}
		};
		TextBlock textBlock2 = Ui.Text(L.T("Temperatures need administrator rights and the PawnIO driver."), 11.5, p.Ink);
		textBlock2.TextWrapping = TextWrapping.Wrap;
		textBlock2.TextTrimming = TextTrimming.None;
		Button button2 = new Button
		{
			Content = L.T("Restart as administrator"),
			FontSize = 11.5,
			FontWeight = FontWeight.DemiBold,
			Padding = new Thickness(10.0, 4.0),
			CornerRadius = new CornerRadius(7.0),
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0),
			Background = Palette.Brush(Palette.Alpha(p.Ramp[2], 0.28)),
			Foreground = Palette.Brush(p.Ink)
		};
		button2.Click += delegate
		{
			sidebarView.ElevateRequested?.Invoke();
		};
		Control control = Ui.Glyph("M8,1.5 L13.5,3.5 V7.5 C13.5,11 11,13.5 8,14.5 C5,13.5 2.5,11 2.5,7.5 V3.5 Z M8,5 V8.5 M8,10.5 V11", p.Ramp[2], 16.0);
		control.VerticalAlignment = VerticalAlignment.Top;
		StackPanel stackPanel = Ui.Stack(0.0, textBlock2, button2);
		stackPanel.Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
		emptyNote = Ui.Text(L.T("Nothing on this register yet – choose its widgets in the settings under Widgets → Customise → Register."), 12.5, p.Soft);
		emptyNote.TextWrapping = TextWrapping.Wrap;
		emptyNote.TextTrimming = TextTrimming.None;
		emptyNote.Margin = new Thickness(6.0, 4.0, 6.0, 0.0);
		hint = new Border
		{
			Background = Palette.Brush(Palette.Alpha(p.Ramp[2], p.Dark ? 0.14 : 0.16)),
			BorderBrush = Palette.Brush(Palette.Alpha(p.Ramp[2], 0.35)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(metrics.Radius - 4.0),
			Padding = new Thickness(12.0, 10.0),
			IsVisible = false,
			Child = Ui.Columns("Auto,*", control, stackPanel)
		};
		for (int num = 0; num < settings.ColumnCount; num++)
		{
			lists.Add(new StackPanel());
		}
		// A desktop design (5.8.0) fills the screen itself; should its parts need more than the screen (a big PC at 125 %),
		// the sidebar scrolls instead of shrinking every text below 9 px.
		bool desktop = settings.FullScreen && !settings.Horizontal && settings.Widgets.Any(w => w.Visible && NeoDesigns.Contains(w.Style) && NeoDesigns.For(w.Style).Kind == NeoDesigns.Family.Desk);
		// Essentials Large (6.3): the values grow until the sidebar is full, so it fills the height in every density.
		bool large = growValues && settings.EssentialsLarge && !settings.Horizontal && !settings.Floating && !desktop
			&& (settings.Essentials || settings.Widgets.Any(w => w.Visible && w.Essentials == true));
		bool flag2 = (settings.Density == Density.Fit || settings.Horizontal || large) && !desktop;
		fit = new FitPanel(lists, settings.TextScale, flag2, metrics.Gap);
		essentialsFill = large;
		essentialsScale = essentialsFill ? rememberedScale : 1.0;
		BuildCards();
		Control item = (settings.Horizontal ? barRows : (flag2 ? ((Control)fit) : ((Control)new ScrollViewer
		{
			Content = fit,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			VerticalScrollBarVisibility = ScrollBarVisibility.Hidden
		})));
		DockPanel dockPanel = new DockPanel
		{
			Margin = new Thickness(metrics.Gap, metrics.Gap + 2.0, metrics.Gap, metrics.Gap)
		};
		DockPanel.SetDock(grid, Dock.Top);
		grid.Margin = new Thickness(6.0, 0.0, 0.0, metrics.Gap + 2.0);
		if (settings.Floating)
		{
			// Floating: no bar behind the cards; the header becomes a small card of its own that can be
			// moved like the others.
			grid.Margin = new Thickness(0.0);
			if (flag)
			{
				tabs.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
			}
			floatHeader = Float(new Border
			{
				Background = Palette.Brush(Solid(p.Card)),
				BorderBrush = Palette.Brush(p.Stroke),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(metrics.Radius),
				Padding = new Thickness(10.0, 7.0, 6.0, 7.0),
				Child = flag ? Ui.Stack(0.0, grid, tabs) : grid
			});
			floating!.Children.Insert(0, floatHeader);
			floating.Register(floatHeader, "header");
			base.Child = floating;
			return;
		}
		dockPanel.Children.Add(grid);
		if (flag)
		{
			DockPanel.SetDock(tabs, Dock.Top);
			tabs.Margin = new Thickness(4.0, (0.0 - metrics.Gap) * 0.5, 0.0, metrics.Gap + 2.0);
			tabs.PointerWheelChanged += delegate(object? _, PointerWheelEventArgs e)
			{
				sidebarView.Show(page + ((e.Delta.Y < 0.0) ? 1 : (-1)));
				e.Handled = true;
			};
			dockPanel.Children.Add(tabs);
		}
		dockPanel.Children.Add(item);
		if (settings.LiveBackground != "off")
		{
			// The living background lies under the cards and fills the whole sidebar.
			backdrop = new LiveBackdrop(settings.LiveBackground);
			base.Child = new Panel { Children = { backdrop, dockPanel } };
		}
		else
		{
			base.Child = dockPanel;
		}
		if (flag2)
		{
			fit.Fitted += Squeezed;
		}
	}

	// Height and scale at the moment the sidebar switched to compact cards, to know when there is
	// room again for the normal cards.
	private double squeezedHeight;

	private double squeezedScale;

	private double FillHeight()
	{
		if (settings.Horizontal)
		{
			return barRows.Children.OfType<FitPanel>().Select((FitPanel f) => f.LastHeight).DefaultIfEmpty(0.0).Max();
		}
		return fit.LastHeight;
	}

	private void Squeezed(double scale)
	{
		if (!compacted)
		{
			if (scale >= 0.8)
			{
				return;
			}
			compacted = true;
			squeezedHeight = FillHeight();
			squeezedScale = scale;
			Rebuild(Metrics.For(Density.Compact));
			return;
		}
		// Compact cards are only a fallback for too little room. Once the sidebar is clearly taller again
		// (other monitor, bar made higher, a resolution change during start), the normal cards return.
		// The normal cards would roughly scale with the height; 0.9 stays well above the 0.8 that
		// triggers compacting, so the two never take turns.
		double height = FillHeight();
		if (squeezedHeight > 0.0 && height > 0.0 && squeezedScale * height / squeezedHeight >= 0.9)
		{
			compacted = false;
			Rebuild(Metrics.For(settings.Density));
		}
	}

	private void Rebuild(Metrics next)
	{
		Dispatcher.UIThread.Post(delegate
		{
			metrics = next;
			fillSteps = 0;
			BuildCards();
			if (last != null)
			{
				Update(last, lastHistory);
			}
		});
	}

	public static double WindowWidth(Settings s, double maximumWidth = double.PositiveInfinity)
	{
		int columnCount = s.ColumnCount;
		double num = Math.Max(1.0, s.TextScale);
		return Math.Min(maximumWidth, (s.Width * (double)columnCount + (double)(columnCount - 1) * Metrics.For(s.Density).Gap) * num);
	}

	// The grown Essentials values: the widgets read them while they are built and on every update.
	private double essentialsScale = 1.0;
	private static double rememberedScale = 1.0;

	private void BuildCards()
	{
		// Only the sidebar itself grows them (the phone picture shares the setting).
		if (essentialsFill) Lumen.Core.Essentials.Fill = essentialsScale;
		else if (growValues) Lumen.Core.Essentials.Fill = 1.0;
		BuildCardsNow();
	}

	private void BuildCardsNow()
	{
		Diagnostics.SetLayout(settings, page, $"build widgets; compacted={compacted}");
		widgets.Clear();
		builtCards.Clear();
		BuildTabs();
		if (settings.Floating)
		{
			BuildFloating();
			return;
		}
		if (settings.Horizontal)
		{
			BuildBar();
			return;
		}
		double value;
		List<List<WidgetSlot>> list = ((measured == null) ? settings.Layout(null, page) : settings.Layout((WidgetSlot w) => (!measured.TryGetValue(w.Kind, out value)) ? (Settings.Weight(w) * 150.0) : value, page));
        // A dashboard owns the configured sidebar width, including both columns. Companions
        // remain below it instead of reducing the hardware dashboard to a single narrow column.
        if (list.SelectMany(c => c).Any(w => w.Kind == WidgetKind.Overview && AioDesigns.Dashboard(w.Style)))
            list = new List<List<WidgetSlot>> { list.SelectMany(c => c).ToList() };
		for (int num = 0; num < lists.Count; num++)
		{
			StackPanel stackPanel = lists[num];
			stackPanel.Children.Clear();
			stackPanel.Spacing = metrics.Gap;
			if (num == 0)
			{
				stackPanel.Children.Add(hint);
				(emptyNote.Parent as Panel)?.Children.Remove(emptyNote);
				stackPanel.Children.Add(emptyNote);
				emptyNote.IsVisible = list.All((List<WidgetSlot> col) => col.Count == 0);
			}
			List<(WidgetSlot, int)> list2 = new List<(WidgetSlot, int)>();
			foreach (WidgetSlot item3 in (num < list.Count) ? list[num] : new List<WidgetSlot>())
			{
				for (int num2 = 0; num2 < ((item3.Kind != WidgetKind.Gpu) ? 1 : gpuCount); num2++)
				{
					list2.Add((item3, num2));
				}
			}
			for (int num3 = 0; num3 < list2.Count; num3++)
			{
				(WidgetSlot, int) tuple = list2[num3];
				WidgetSlot item = tuple.Item1;
				int item2 = tuple.Item2;
				Control control = Make(item, item2);
				widgets.Add((IWidget)control);
				Remember(item.Kind, control);
				stackPanel.Children.Add(control);
			}
		}
		fit?.Reset();
		fit?.SetGap(metrics.Gap);
	}

	private void BuildFloating()
	{
		if (floating == null)
		{
			floating = new FloatPanel(settings, metrics.Gap);
			floating.PositionsChanged += () => LayoutChanged?.Invoke();
		}
		floating.CardWidth = settings.Width * Math.Max(1.0, settings.TextScale);
		floating.ClearCards(floatHeader == null ? Array.Empty<Control>() : new Control[] { floatHeader });
		(hint.Parent as Panel)?.Children.Remove(hint);
		(emptyNote.Parent as Panel)?.Children.Remove(emptyNote);
		if (emptyNote.Parent is Decorator holder)
		{
			holder.Child = null;
		}
		List<WidgetSlot> slots = settings.Layout(null, page).SelectMany((List<WidgetSlot> c) => c).ToList();
		emptyNote.IsVisible = slots.Count == 0;
		floating.Add(hint, "hint");
		Border note = Float(new Border { Background = Palette.Brush(Solid(p.Card)), CornerRadius = new CornerRadius(metrics.Radius), Padding = new Thickness(10.0), Child = emptyNote, IsVisible = slots.Count == 0 });
		floating.Add(note, "empty");
		foreach (WidgetSlot slot in slots)
		{
			for (int i = 0; i < ((slot.Kind != WidgetKind.Gpu) ? 1 : gpuCount); i++)
			{
				Control control = Make(slot, i);
				widgets.Add((IWidget)control);
				Remember(slot.Kind, control);
				Control shown = control;
				if (settings.TextScale > 1.0)
				{
					shown = new LayoutTransformControl { LayoutTransform = new ScaleTransform(settings.TextScale, settings.TextScale), Child = control };
				}
				floating.Add(shown, slot.Kind + "#" + i);
			}
		}
	}

	private void BuildBar()
	{
		foreach (FitPanel item4 in barRows.Children.OfType<FitPanel>())
		{
			item4.Fitted -= Squeezed;
		}
		barRows.Children.Clear();
		barRows.RowDefinitions.Clear();
		List<List<WidgetSlot>> list = settings.Layout(null, page, (WidgetSlot w) => (w.Kind != WidgetKind.Gpu) ? 1 : Math.Max(1, gpuCount));
		List<List<StackPanel>> list2 = new List<List<StackPanel>>();
		for (int num = 0; num < list.Count; num++)
		{
			List<(WidgetSlot, int)> list3 = new List<(WidgetSlot, int)>();
			foreach (WidgetSlot item5 in list[num])
			{
				for (int num2 = 0; num2 < ((item5.Kind != WidgetKind.Gpu) ? 1 : gpuCount); num2++)
				{
					list3.Add((item5, num2));
				}
			}
			List<StackPanel> list4 = new List<StackPanel>();
			if (num == 0)
			{
				(hint.Parent as Panel)?.Children.Remove(hint);
				(emptyNote.Parent as Panel)?.Children.Remove(emptyNote);
				emptyNote.IsVisible = list.All((List<WidgetSlot> row) => row.Count == 0);
				list4.Add(new StackPanel
				{
					Children = 
					{
						(Control)hint,
						(Control)emptyNote
					}
				});
			}
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				(WidgetSlot, int) tuple = list3[num3];
				WidgetSlot item = tuple.Item1;
				int item2 = tuple.Item2;
				Control control = Make(item, item2);
				widgets.Add((IWidget)control);
				Remember(item.Kind, control);
				Control item3 = control;

				list4.Add(new StackPanel
				{
					Spacing = metrics.Gap,
					Children = { item3 }
				});
			}
			list2.Add(list4);
		}
		int num4 = list2.Select(Filled).DefaultIfEmpty(1).Max();
		list2 = list2.Where((List<StackPanel> c, int i) => i == 0 || Filled(c) > 0).ToList();
		for (int num5 = 0; num5 < list2.Count; num5++)
		{
			List<StackPanel> list5 = list2[num5];
			for (int num6 = Filled(list5); num6 < num4; num6++)
			{
				list5.Add(new StackPanel
				{
					Children = { (Control)new Border
					{
						Height = 1.0,
						Opacity = 0.0
					} }
				});
			}
			if (num5 > 0)
			{
				barRows.RowDefinitions.Add(new RowDefinition(metrics.Gap, GridUnitType.Pixel));
			}
			barRows.RowDefinitions.Add(new RowDefinition(1.0, GridUnitType.Star));
			FitPanel fitPanel = new FitPanel(list5, settings.TextScale, fill: true, metrics.Gap, stretchContent: false);
			fitPanel.Fitted += Squeezed;
			Grid.SetRow(fitPanel, num5 * 2);
			barRows.Children.Add(fitPanel);
		}
		int Filled(List<StackPanel> cells)
		{
			return cells.Count((StackPanel c) => c.Children.Any((Control x) => x != hint && x != emptyNote));
		}
	}

	private Control Make(WidgetSlot slot, int index)
	{
		Control control = Cards.Create(slot.Kind, AioCompanionTile.ResolveStyle(slot,settings), index, p, metrics, settings);
        TextColours.Own(control, slot, p.Dark, index);
		if (control is AioTile aio) aio.SettingsRequested += () => SettingsRequested?.Invoke();
		TextColours.Apply(control, settings);
		if (settings.Floating && control is Border card)
		{
			card.Background = Palette.Brush(Solid(p.Card));
			Float(card);
		}
		INamed obj = control as INamed;
		if (obj != null)
		{
			obj.Own(slot, index);
			return control;
		}
		return control;
	}

	// Cards that float over the desktop need an almost opaque background and a soft shadow to stay readable.
	private static Color Solid(Color c) => Color.FromArgb(Math.Max(c.A, (byte)238), c.R, c.G, c.B);

	private static Border Float(Border b)
	{
		b.BoxShadow = new BoxShadows(new BoxShadow
		{
			OffsetY = 6.0,
			Blur = 18.0,
			Color = Color.FromArgb(90, 0, 0, 0)
		});
		return b;
	}

	private void BuildTabs()
	{
		tabs.Children.Clear();
		if (settings.Pages < 2)
		{
			return;
		}
		for (int i = 1; i <= settings.Pages; i++)
		{
			int n = i;
			bool flag = n == page;
			Button obj = new Button
			{
				Content = Ui.Text(settings.PageName(n), 11.5, flag ? p.Ink : p.Soft, flag ? FontWeight.Bold : FontWeight.Medium),
				Margin = new Thickness(0.0, 0.0, 2.0, 2.0)
			};
			IBrush background;
			if (!flag)
			{
				IBrush transparent = Brushes.Transparent;
				background = transparent;
			}
			else
			{
				background = Palette.Brush(p.Track);
			}
			obj.Background = background;
			obj.BorderThickness = new Thickness(0.0);
			obj.Padding = new Thickness(settings.HasPageNames ? 10 : 8, settings.HasPageNames ? 3 : 2);
			obj.MinWidth = 24.0;
			obj.CornerRadius = new CornerRadius(8.0);
			obj.Cursor = new Cursor(StandardCursorType.Hand);
			obj.HorizontalContentAlignment = HorizontalAlignment.Center;
			Button button = obj;
			button.Click += delegate
			{
				Show(n);
			};
			tabs.Children.Add(button);
		}
	}

	private void Show(int target)
	{
		target = Math.Clamp(target, 1, settings.Pages);
		if (target == page)
		{
			return;
		}
		page = target;
		balanced = false;
		rebalanceTries = 0;
		try
		{
			BuildCards();
			if (last != null)
			{
				Update(last, lastHistory);
			}
		}
		catch (Exception e)
		{
			CrashLog.Write(e, $"register {target}, {(settings.Horizontal ? "bar" : "side")}");
		}
	}

	private void Remember(WidgetKind kind, Control card)
	{
		if (!builtCards.TryGetValue(kind, out List<Control> value))
		{
			value = (builtCards[kind] = new List<Control>());
		}
		value.Add(card);
	}

	private void Rebalance()
	{
		Dictionary<WidgetKind, double> heights = builtCards.ToDictionary<KeyValuePair<WidgetKind, List<Control>>, WidgetKind, double>((KeyValuePair<WidgetKind, List<Control>> kv) => kv.Key, (KeyValuePair<WidgetKind, List<Control>> kv) => kv.Value.Sum((Control c) => fit.NaturalHeight(c) + metrics.Gap));
		if (heights.Values.Any((double v) => v <= metrics.Gap))
		{
			if (++rebalanceTries < 20)
			{
				Dispatcher.UIThread.Post(Rebalance, DispatcherPriority.Background);
			}
			return;
		}
		if (measured != null)
		{
			foreach (KeyValuePair<WidgetKind, double> item in measured)
			{
				heights.TryAdd(item.Key, item.Value);
			}
		}
		List<string> list = (from c in settings.Layout((measured == null) ? null : ((Func<WidgetSlot, double>)((WidgetSlot w) => measured.GetValueOrDefault(w.Kind, 150.0))), page)
			select string.Join(",", c.Select((WidgetSlot x) => x.Kind))).ToList();
		List<string> list2 = (from c in settings.Layout((WidgetSlot w) => heights.GetValueOrDefault(w.Kind, 150.0), page)
			select string.Join(",", c.Select((WidgetSlot x) => x.Kind))).ToList();
		if (Environment.GetEnvironmentVariable("LUMEN_DEBUG") == "1")
		{
			Console.WriteLine("rebalance " + string.Join(" ", heights.Select((KeyValuePair<WidgetKind, double> kv) => $"{kv.Key}={kv.Value:0}")) + " | " + string.Join(" / ", list) + " -> " + string.Join(" / ", list2));
		}
		measured = heights;
		if (list.SequenceEqual(list2))
		{
			return;
		}
		BuildCards();
		if (!(last != null))
		{
			return;
		}
		foreach (IWidget widget in widgets)
		{
			widget.Update(last, lastHistory);
			if (widget is Control card) TextColours.Apply(card, settings);
		}
	}

	private bool essentialsFill;
	private readonly bool growValues;
	private int fillSteps;
	private double fillHeight;

	// Essentials Large: the values take the room the design leaves. They grow while the whole sidebar still fits at about
	// its own size (up to about a tenth smaller), and step back once it would have to shrink more than that.
	private bool GrowEssentials()
	{
		if (!essentialsFill || fit == null || last == null) return false;
		// A new sidebar height starts the search again; otherwise a few steps settle it and the values stay put.
		if (Math.Abs(fit.Bounds.Height - fillHeight) > 2) { fillHeight = fit.Bounds.Height; fillSteps = 0; }
		if (fillSteps >= 12) return false;
		double f = essentialsScale, next = f;
		if (fit.LastScale < 0.90) next = Math.Max(1.0, f * Math.Max(0.85, fit.LastScale + 0.05));
		else if (fit.LastScale > 0.94 || fit.LastSpare > 0.02) next = Math.Min(2.2, f * (1.0 + Math.Max(0.0, fit.LastScale - 0.92) * 2.5 + fit.LastSpare));
		if (Math.Abs(next - f) < 0.01) { fillSteps = 12; return false; }
		fillSteps++;
		essentialsScale = rememberedScale = next;
		return true;
	}

	public void Update(Snapshot s, History h)
	{
		// Several steps at once (each one built and laid out), so the values settle within a second or two.
		for (int k = 0; k < 4 && GrowEssentials(); k++)
		{
			BuildCards();
			foreach (IWidget widget in widgets) widget.Update(last!, lastHistory);
			UpdateLayout();
		}
		last = s;
		lastHistory = h;
		backdrop?.Feed(s);
		var (c, text) = s.Access switch
		{
			SensorAccess.Full => (p.Calm, L.T("LIVE")), 
			SensorAccess.Limited => (p.Ramp[2], L.T("LIMITED")), 
			_ => (p.Cool, L.T("DEMO")), 
		};
		statusDot.Fill = Palette.Brush(c);
		statusText.Text = text;
		hint.IsVisible = s.Access == SensorAccess.Limited;
		int num = Math.Max(1, GpuGroup.Visible(s, settings).Count);
		// Values a processor or graphics card does not have are left out of every design: rebuild once they are known.
		string missing = Unreported.Signature(s, settings);
		if (num != gpuCount || missing != unreported)
		{
			gpuCount = num;
			unreported = missing;
			BuildCards();
		}
		bool texts = TextColours.Active(settings);
		foreach (IWidget widget in widgets)
		{
			widget.Update(s, h);
            if (widget is Control coloured) TextColours.Snapshot(coloured, s);
			if (texts && widget is Control card) TextColours.Apply(card, settings);
		}
		if (settings.ColumnsInUse >= 2 && !settings.Horizontal && !settings.Floating && !balanced)
		{
			balanced = true;
			Dispatcher.UIThread.Post(Rebalance, DispatcherPriority.Background);
		}
	}
}


