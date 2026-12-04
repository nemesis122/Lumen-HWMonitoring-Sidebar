using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// 6.1.0: twenty animated full-screen desktop designs and the full-screen Prism Gold design. Each puts the main value of
/// every part into a moving scene of its own; every other sensor follows in the panels of the desktop designs, each value
/// once, on every screen size. The drawings run on the shared motion clock (Appearance → Motion).
/// (Recovered from the compiled build with a decompiler on 2026-12-03 after the source file was deleted by mistake.)
/// </summary>
public sealed partial class AioTile
{
	private bool DeskSix => designStyle >= WidgetStyle.AioDesk6GlassWall && designStyle <= WidgetStyle.AioDeskPrismGold;

	private static bool DeskEvenLayout => true;

	private void DeskSixLook()
	{
		FontFamily fontFamily = Ui.DesignFont(Ui.Inter);
		(FontFamily, FontFamily, FontFamily) tuple;
		switch (designStyle)
		{
		case WidgetStyle.AioDesk6Mission:
			tuple = (F("roboto-mono"), F("roboto-mono"), F("roboto-mono"));
			break;
		case WidgetStyle.AioDesk6Cockpit:
		case WidgetStyle.AioDesk6Nixie:
		case WidgetStyle.AioDesk6RaceTower:
			tuple = (F("barlow-condensed"), F("barlow-condensed"), F("barlow-condensed"));
			break;
		case WidgetStyle.AioDesk6HoloArena:
		case WidgetStyle.AioDesk6ReactorHall:
		case WidgetStyle.AioDesk6Solar:
		case WidgetStyle.AioDesk6Crystal:
			tuple = (F("exo-2"), F("exo-2"), F("exo-2"));
			break;
		case WidgetStyle.AioDeskPrismGold:
			tuple = (F("oxanium"), F("oxanium"), F("oxanium"));
			break;
		case WidgetStyle.AioDesk6RedCommand:
			tuple = (Ui.DesignFont(Ui.Orbitron), Ui.DesignFont(Ui.Orbitron), Ui.DesignFont(Ui.Orbitron));
			break;
		default:
			tuple = (fontFamily, fontFamily, fontFamily);
			break;
		}
		(nFont, nValueFont, nBigFont) = tuple;
		DeskSkin deskSkin;
		switch (designStyle)
		{
		case WidgetStyle.AioDesk6GlassWall:
		case WidgetStyle.AioDesk6LabBench:
		case WidgetStyle.AioDesk6CylFactory:
		case WidgetStyle.AioDesk6Aquarium:
		case WidgetStyle.AioDesk6Synthwave:
			deskSkin = DeskSkin.Glass;
			break;
		case WidgetStyle.AioDesk6HoloArena:
		case WidgetStyle.AioDesk6Crystal:
			deskSkin = DeskSkin.Holo;
			break;
		case WidgetStyle.AioDesk6Cockpit:
		case WidgetStyle.AioDesk6NeonCity:
		case WidgetStyle.AioDesk6Mission:
		case WidgetStyle.AioDesk6Circuit:
		case WidgetStyle.AioDesk6RaceTower:
			deskSkin = DeskSkin.Square;
			break;
		case WidgetStyle.AioDesk6LavaLounge:
		case WidgetStyle.AioDesk6Nixie:
			deskSkin = DeskSkin.Lava;
			break;
		case WidgetStyle.AioDesk6ReactorHall:
		case WidgetStyle.AioDesk6Solar:
			deskSkin = DeskSkin.Space;
			break;
		case WidgetStyle.AioDesk6LedRack:
		case WidgetStyle.AioDesk6EnergyGrid:
			deskSkin = DeskSkin.Rack;
			break;
		case WidgetStyle.AioDesk6Chrome:
			deskSkin = DeskSkin.Metal;
			break;
		case WidgetStyle.AioDeskPrismGold:
			deskSkin = DeskSkin.Prism;
			break;
		default:
			deskSkin = DeskSkin.Default;
			break;
		}
		this.deskSkin = deskSkin;
		deskMetal = designStyle == WidgetStyle.AioDesk6Chrome;
		deskBackdrop = designStyle switch
		{
			WidgetStyle.AioDesk6NeonCity => new ArtNeonSkyline(), 
			WidgetStyle.AioDesk6Circuit => new ArtCircuitBackdrop(), 
			WidgetStyle.AioDesk6Synthwave => new ArtSynthwave(), 
			WidgetStyle.AioDeskPrismGold => new Border
			{
				Tag = "graphic",
				Background = new RadialGradientBrush
				{
					Center = new RelativePoint(0.3, 0.0, RelativeUnit.Relative),
					GradientOrigin = new RelativePoint(0.3, 0.0, RelativeUnit.Relative),
					RadiusX = new RelativeScalar(0.8, RelativeUnit.Relative),
					RadiusY = new RelativeScalar(0.8, RelativeUnit.Relative),
					GradientStops = 
					{
						new GradientStop(SeeThrough(Color.Parse("#3A2A08")), 0.0),
						new GradientStop(SeeThrough(nSurface), 1.0)
					}
				}
			}, 
			_ => null, 
		};
		static FontFamily F(string key)
		{
			return Ui.DesignFont(Ui.FamilyFor(key));
		}
	}

	private void DeskMove(ArtMotion art, DeskItem it, Action<bool>? warn = null)
	{
		string kind = it.Kind;
		bool flag = ((kind == "cpu" || kind == "gpu") ? true : false);
		bool hot = flag;
		Read(it.R);
		watchers.Add((it.R.Key, Read));
		void Read(AioReading? row)
		{
			art.Set(row?.Fraction);
			art.Activity = (row?.Fraction).GetValueOrDefault();
			if (hot)
			{
				warn?.Invoke(Celsius(row) >= 90.0);
			}
		}
	}

	private Control DeskDrawn(DeskItem it, Control art, double big, double min = 120.0)
	{
		Grid grid = new Grid
		{
			RowDefinitions = new RowDefinitions("*,Auto,Auto,Auto")
		};
		grid.Children.Add(new DeskElastic
		{
			Min = min,
			Child = new Viewbox
			{
				Stretch = Stretch.Uniform,
				Child = art
			}
		});
		Control control = Fit(GValue(it.R, big));
		control.HorizontalAlignment = HorizontalAlignment.Center;
		Grid.SetRow(control, 1);
		grid.Children.Add(control);
		TextBlock textBlock = DeskCaption(it.Caption, it.Colour);
		textBlock.HorizontalAlignment = HorizontalAlignment.Center;
		Grid.SetRow(textBlock, 2);
		grid.Children.Add(textBlock);
		TextBlock textBlock2 = DeskUnder(it);
		if (textBlock2 != null)
		{
			textBlock2.HorizontalAlignment = HorizontalAlignment.Center;
			textBlock2.TextTrimming = TextTrimming.CharacterEllipsis;
			Grid.SetRow(textBlock2, 3);
			grid.Children.Add(textBlock2);
		}
		return grid;
	}

	private TextBlock DeskGlowValue(DeskItem it, double size, Color colour, double blur = 18.0)
	{
		TextBlock textBlock = GValue(it.R, size);
		textBlock.Effect = new DropShadowEffect
		{
			BlurRadius = blur,
			OffsetX = 0.0,
			OffsetY = 0.0,
			Color = colour,
			Opacity = 0.95
		};
		if (settings.ValueColor == null)
		{
			textBlock.Foreground = Palette.Brush(Palette.Mix(colour, Colors.White, 0.35));
		}
		return textBlock;
	}

	private (DeskGrid[] Wide, DeskGrid[] Tall) DeskSixDesigns(HashSet<string> top, List<DeskItem> items)
	{
		List<DeskItem> list = items.Where(delegate(DeskItem i)
		{
			string kind2 = i.Kind;
			return (kind2 == "cpu" || kind2 == "gpu") ? true : false;
		}).ToList();
		List<DeskItem> list2 = items.Where(delegate(DeskItem i)
		{
			string kind2 = i.Kind;
			bool flag2 = ((kind2 == "cpu" || kind2 == "gpu") ? true : false);
			return !flag2;
		}).ToList();
		// 6.1.0: every value in one size, the drawing of each part in its card (AioDeskEven.cs). The scenes below are the
		// layout before that, kept until the designs are tidied up.
		if (DeskEvenLayout) return DeskEven(top, items);
		DeskGrid[] item = new DeskGrid[2]
		{
			G("1 1 1 1", "2.7 .75 .55 0", new string[4] { "scene scene scene scene", "details details cores net", "ram storage fans psu", "more more more more" }),
			G("1 1 1", "1.8 .8 .7 .6 0", new string[5] { "scene scene scene", "details details cores", "net ram storage", "fans psu psu", "more more more" })
		};
		DeskGrid[] item2 = new DeskGrid[2]
		{
			G("1 1 1 1", "1.35 .75 .55 0", new string[4] { "scene scene small small", "details details cores net", "ram storage fans psu", "more more more more" }),
			G("1 1 1", "1.2 .9 .8 .6 0", new string[5] { "scene scene scene", "small small details", "cores net storage", "ram fans psu", "more more more" })
		};
		DeskGrid[] item3 = new DeskGrid[2]
		{
			G("1.7 1 1", "1 .9 .7 .6 0", new string[5] { "scene details details", "scene cores net", "scene storage fans", "scene ram psu", "more more more" }),
			G("1.4 1 1", "1 .8 .7 0", new string[4] { "scene details details", "scene cores net", "storage ram fans", "psu more more" })
		};
		DeskGrid[] item4 = new DeskGrid[2]
		{
			G("1 1.5 1", "1 1 .7 .55 0", new string[5] { "small scene details", "small scene cores", "storage scene fans", "ram psu net", "more more more" }),
			G("1 1.3 1", "1 1 .7 0", new string[4] { "small scene details", "small scene cores", "storage ram fans", "net psu more" })
		};
		DeskGrid[] item5 = new DeskGrid[1] { G("1 1", "1.5 .8 .9 .7 .6 .5 0", new string[7] { "scene scene", "small small", "details details", "cores ram", "storage net", "fans psu", "more more" }) };
		AioReading aioReading = R("load");
		switch (designStyle)
		{
		case WidgetStyle.AioDesk6GlassWall:
			if (items.Count > 0)
			{
				deskParts["scene"] = Row(delegate(DeskItem i, int seed)
				{
					ArtGlassTube art = new ArtGlassTube(i.Colour, seed)
					{
						Width = 60.0,
						Height = 300.0
					};
					DeskMove(art, i);
					return DeskDrawn(i, art, 56.0, 150.0);
				});
			}
			Panels();
			return (Wide: item, Tall: item5);
		case WidgetStyle.AioDeskPrismGold:
			if (list.Count > 0)
			{
				deskParts["scene"] = DeskRow(list.Select((DeskItem i, int k2) => PrismDeskCell(i, k2, 104.0, big: true)), 200.0, 16.0);
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i, int num) => PrismDeskCell(i, num + 2, 50.0, big: false)), 130.0, 12.0);
			}
			Panels();
			return (Wide: item2, Tall: item5);
		case WidgetStyle.AioDesk6RedCommand:
			if (list.Count > 0)
			{
				deskParts["scene"] = DeskRow(list.Select((DeskItem i) => DeskFigure(i, 64.0, DeskStage.Glow, 120.0)), 240.0, 16.0);
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i) => DeskTile(i, 40.0)), 220.0, 12.0);
			}
			Panels();
			return (Wide: item2, Tall: item5);
		case WidgetStyle.AioDesk6HoloArena:
			if (list.Count > 0)
			{
				deskParts["scene"] = DeskRow(list.Select((DeskItem i, int k2) => Holo(i, k2, 110.0)), 240.0, 16.0);
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i, int num) => Holo(i, num + 2, 56.0)), 150.0, 12.0);
			}
			Panels();
			return (Wide: item2, Tall: item5);
		case WidgetStyle.AioDesk6ReactorHall:
		{
			ArtReactor reactor = new ArtReactor(NAcc(0), 2)
			{
				Width = 400.0,
				Height = 400.0,
				Thickness = 0.06,
				Spacing = 0.035,
				Core = items.FirstOrDefault()?.Colour,
				CoreSize = 0.14
			};
			foreach (DeskItem item7 in items.Take(9))
			{
				int ring = reactor.Add(item7.Colour);
				string kind = item7.Kind;
				bool flag = ((kind == "cpu" || kind == "gpu") ? true : false);
				bool hot = flag;
				Read(item7.R);
				watchers.Add((item7.R.Key, Read));
				void Read(AioReading? row)
				{
					reactor.Set(ring, row?.Fraction);
					if (hot)
					{
						reactor.Warn(ring, Celsius(row) >= 90.0);
					}
				}
			}
			if (aioReading != null)
			{
				reactor.Activity = aioReading.Fraction.GetValueOrDefault();
				watchers.Add((aioReading.Key, delegate(AioReading? row)
				{
					reactor.Activity = (row?.Fraction).GetValueOrDefault();
				}));
			}
			if (items.Count > 0)
			{
				deskParts["scene"] = new DeskElastic
				{
					Min = 220.0,
					Child = new Viewbox
					{
						Stretch = Stretch.Uniform,
						Child = reactor
					}
				};
				deskParts["small"] = DeskRow(items.Select((DeskItem i) => DeskTile(i, 44.0, card: false)), 0.0, 8.0, vertical: true);
			}
			Panels();
			return (Wide: item4, Tall: item5);
		}
		case WidgetStyle.AioDesk6Cockpit:
		{
			Grid grid = new Grid
			{
				RowDefinitions = new RowDefinitions("Auto,*"),
				RowSpacing = 10.0
			};
			if (aioReading != null)
			{
				ArtShiftRow lights = new ArtShiftRow
				{
					Height = 30.0
				};
				lights.Set(aioReading.Fraction);
				watchers.Add((aioReading.Key, delegate(AioReading? row)
				{
					lights.Set(row?.Fraction);
					lights.Activity = (row?.Fraction).GetValueOrDefault();
				}));
				grid.Children.Add(lights);
			}
			DeskFlow deskFlow = DeskRow(list.Select(Gauge), 220.0, 16.0);
			Grid.SetRow(deskFlow, 1);
			grid.Children.Add(deskFlow);
			if (list.Count > 0)
			{
				deskParts["scene"] = grid;
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i, int num) => Gauge(i, num + 2)), 150.0, 12.0);
			}
			Panels();
			return (Wide: item2, Tall: item5);
		}
		case WidgetStyle.AioDesk6LavaLounge:
			if (list.Count > 0)
			{
				deskParts["scene"] = DeskRow(list.Select((DeskItem i, int k2) => DeskLava(i, k2)), 200.0, 16.0);
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i, int num) => DeskLava(i, num + 2)), 120.0, 10.0);
			}
			Panels();
			return (Wide: item2, Tall: item5);
		case WidgetStyle.AioDesk6LabBench:
			if (items.Count > 0)
			{
				deskParts["scene"] = Row(delegate(DeskItem i, int seed)
				{
					ArtPotionBottle art = new ArtPotionBottle(i.Colour, seed, seed)
					{
						Width = 120.0,
						Height = 220.0
					};
					DeskMove(art, i);
					return DeskDrawn(i, art, 52.0, 140.0);
				}, 140.0);
			}
			Panels();
			return (Wide: item, Tall: item5);
		case WidgetStyle.AioDesk6NeonCity:
		{
			if (list.Count > 0)
			{
				deskParts["scene"] = DeskRow(list.Select((DeskItem i, int k2) => Sign(i, k2, 120.0)), 260.0, 30.0);
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i, int num) => Sign(i, num + 2, 60.0)), 170.0, 20.0);
			}
			Control control = deskBackdrop;
			ArtMotion city = control as ArtMotion;
			if (city != null && aioReading != null)
			{
				city.Activity = aioReading.Fraction.GetValueOrDefault();
				watchers.Add((aioReading.Key, delegate(AioReading? row)
				{
					city.Activity = (row?.Fraction).GetValueOrDefault();
				}));
			}
			Panels();
			return (Wide: item2, Tall: item5);
		}
		case WidgetStyle.AioDesk6Mission:
		{
			if (items.Count > 0)
			{
				deskParts["scene"] = DeskRow(items.Select((DeskItem i) => DeskTile(i, 48.0)), 200.0, 10.0);
			}
			Control control2 = DeskTelemetryScreen(list);
			if (control2 != null)
			{
				deskParts["small"] = control2;
			}
			Panels();
			return (Wide: new DeskGrid[2]
			{
				G("1 1 1", ".6 1.2 .7 .55 0", new string[5] { "scene scene scene", "small small details", "cores net storage", "fans ram psu", "more more more" }),
				G("1 1 1", ".6 1 .7 .6 0", new string[5] { "scene scene scene", "small small details", "cores net storage", "fans ram psu", "more more more" })
			}, Tall: item5);
		}
		case WidgetStyle.AioDesk6LedRack:
			if (items.Count > 0)
			{
				deskParts["scene"] = DeskRow(items.Select(Unit), 0.0, 8.0, vertical: true);
			}
			Panels();
			return (Wide: item3, Tall: item5);
		case WidgetStyle.AioDesk6CylFactory:
			if (items.Count > 0)
			{
				deskParts["scene"] = Row(delegate(DeskItem i, int seed)
				{
					ArtGlassCylinder a = new ArtGlassCylinder(i.Colour, seed)
					{
						Width = 100.0,
						Height = 280.0,
						Marks = true
					};
					DeskMove(a, i, delegate(bool w)
					{
						a.Warn = w;
					});
					return DeskDrawn(i, a, 52.0, 150.0);
				});
			}
			Panels();
			return (Wide: item, Tall: item5);
		case WidgetStyle.AioDesk6EnergyGrid:
			if (items.Count > 0)
			{
				deskParts["scene"] = Row(delegate(DeskItem i, int seed)
				{
					ArtBattery a = new ArtBattery(i.Colour, seed)
					{
						Width = 90.0,
						Height = 250.0,
						Bolt = (i.Kind == "cpu")
					};
					DeskMove(a, i, delegate(bool w)
					{
						a.Warn = w;
					});
					return DeskDrawn(i, a, 52.0, 150.0);
				});
			}
			Panels();
			return (Wide: item, Tall: item5);
		case WidgetStyle.AioDesk6Circuit:
		{
			Control control = deskBackdrop;
			ArtMotion board = control as ArtMotion;
			if (board != null && aioReading != null)
			{
				board.Activity = aioReading.Fraction.GetValueOrDefault();
				watchers.Add((aioReading.Key, delegate(AioReading? row)
				{
					board.Activity = (row?.Fraction).GetValueOrDefault();
				}));
			}
			if (list.Count > 0)
			{
				deskParts["scene"] = DeskRow(list.Select((DeskItem i) => DeskCard(DeskFigure(i, 64.0, DeskStage.Glow, 110.0))), 240.0, 16.0);
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i) => DeskTile(i, 40.0)), 220.0, 12.0);
			}
			Panels();
			return (Wide: item2, Tall: item5);
		}
		case WidgetStyle.AioDesk6Aquarium:
			if (items.Count > 0)
			{
				deskParts["scene"] = Row(delegate(DeskItem i, int seed)
				{
					ArtAquariumTank a = new ArtAquariumTank(i.Colour, seed)
					{
						Width = 120.0,
						Height = 300.0
					};
					DeskMove(a, i, delegate(bool w)
					{
						a.Warn = w;
					});
					return DeskDrawn(i, a, 52.0, 150.0);
				});
			}
			Panels();
			return (Wide: item, Tall: item5);
		case WidgetStyle.AioDesk6Synthwave:
			if (list.Count > 0)
			{
				deskParts["scene"] = DeskRow(list.Select((DeskItem i) => Retro(i, 140.0)), 280.0, 40.0);
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i) => Retro(i, 64.0)), 170.0, 20.0);
			}
			Panels();
			return (Wide: item2, Tall: item5);
		case WidgetStyle.AioDesk6Chrome:
			if (list.Count > 0)
			{
				deskParts["scene"] = DeskRow(list.Select((DeskItem i, int k2) => Bezel(i, k2, 60.0)), 240.0, 16.0);
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i, int num) => Bezel(i, num + 2, 40.0)), 150.0, 12.0);
			}
			Panels();
			return (Wide: item2, Tall: item5);
		case WidgetStyle.AioDesk6Nixie:
			if (list.Count > 0)
			{
				deskParts["scene"] = DeskRow(list.Select((DeskItem i, int k2) => Tube(i, k2, 120.0)), 280.0, 18.0);
			}
			if (list2.Count > 0)
			{
				deskParts["small"] = DeskRow(list2.Select((DeskItem i, int num) => Tube(i, num + 2, 56.0)), 170.0, 12.0);
			}
			Panels();
			return (Wide: item2, Tall: item5);
		case WidgetStyle.AioDesk6Solar:
		{
			ArtSolar sun = new ArtSolar(Color.Parse("#FFC233"))
			{
				Width = 520.0,
				Height = 360.0
			};
			foreach (DeskItem item8 in items.Take(8))
			{
				int k = sun.Add(item8.Colour);
				sun.Set(k, item8.R.Fraction);
				watchers.Add((item8.R.Key, delegate(AioReading? row)
				{
					sun.Set(k, row?.Fraction);
				}));
			}
			if (aioReading != null)
			{
				sun.Activity = aioReading.Fraction.GetValueOrDefault();
				watchers.Add((aioReading.Key, delegate(AioReading? row)
				{
					sun.Activity = (row?.Fraction).GetValueOrDefault();
				}));
			}
			if (items.Count > 0)
			{
				deskParts["scene"] = new DeskElastic
				{
					Min = 200.0,
					Child = new Viewbox
					{
						Stretch = Stretch.Uniform,
						Child = sun
					}
				};
				deskParts["small"] = DeskRow(items.Select((DeskItem i) => DeskTile(i, 44.0, card: false)), 0.0, 8.0, vertical: true);
			}
			Panels();
			return (Wide: item4, Tall: item5);
		}
		case WidgetStyle.AioDesk6RaceTower:
			if (items.Count > 0)
			{
				deskParts["scene"] = DeskRow(items.Select(Lap), 0.0, 8.0, vertical: true);
			}
			Panels();
			return (Wide: item3, Tall: item5);
		default:
			if (items.Count > 0)
			{
				deskParts["scene"] = Row(delegate(DeskItem i, int seed)
				{
					ArtCrystal a = new ArtCrystal(i.Colour, seed)
					{
						Width = 100.0,
						Height = 300.0
					};
					DeskMove(a, i, delegate(bool w)
					{
						a.Warn = w;
					});
					return DeskDrawn(i, a, 52.0, 150.0);
				});
			}
			Panels();
			return (Wide: item, Tall: item5);
		}
		Control Bezel(DeskItem i, int num, double size)
		{
			ArtChromeBezel art = new ArtChromeBezel(i.Colour, num + 1)
			{
				Width = 260.0,
				Height = 260.0
			};
			DeskMove(art, i);
			return DeskDrawn(i, art, size);
		}
		static DeskGrid G(string columns, string rows, string[] areas)
		{
			return DeskGrid.Of(columns, rows, areas);
		}
		Control Gauge(DeskItem i, int seed)
		{
			ArtCockpitGauge art = new ArtCockpitGauge(Color.Parse("#FF3B3B"), seed)
			{
				Width = 300.0,
				Height = 300.0
			};
			DeskMove(art, i);
			return DeskDrawn(i, art, 52.0, 140.0);
		}
		Control Holo(DeskItem i, int seed, double size)
		{
			ArtHoloPad artHoloPad = new ArtHoloPad(i.Colour, seed)
			{
				Width = 160.0,
				Height = 200.0
			};
			DeskMove(artHoloPad, i);
			Grid obj = new Grid
			{
				RowDefinitions = new RowDefinitions("Auto,*,Auto")
			};
			Control control3 = Fit(DeskGlowValue(i, size, i.Colour));
			control3.HorizontalAlignment = HorizontalAlignment.Center;
			obj.Children.Add(control3);
			DeskElastic deskElastic = new DeskElastic
			{
				Min = 80.0,
				Child = new Viewbox
				{
					Stretch = Stretch.Uniform,
					Child = artHoloPad
				}
			};
			Grid.SetRow(deskElastic, 1);
			obj.Children.Add(deskElastic);
			TextBlock textBlock = DeskCaption(i.Caption, i.Colour);
			textBlock.HorizontalAlignment = HorizontalAlignment.Center;
			Grid.SetRow(textBlock, 2);
			obj.Children.Add(textBlock);
			return obj;
		}
		Control Lap(DeskItem i, int num)
		{
			ArtClearBar bar = new ArtClearBar(i.Colour, num)
			{
				Height = 14.0,
				VerticalAlignment = VerticalAlignment.Center
			};
			DeskMove(bar, i, delegate(bool w)
			{
				bar.Warn = w;
			});
			TextBlock textBlock = NText((num + 1).ToString(), 40.0, nInk, bold: true);
			textBlock.FontStyle = FontStyle.Italic;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			textBlock.Width = 44.0;
			TextBlock textBlock2 = DeskCaption(i.Caption, i.Colour, 15.0);
			textBlock2.VerticalAlignment = VerticalAlignment.Center;
			TextBlock textBlock3 = GValue(i.R, 56.0);
			textBlock3.FontStyle = FontStyle.Italic;
			// The value shrinks to its column, so it stays inside the card on a narrow sidebar.
			Control aioReferenceValue = FitRight(textBlock3);
			aioReferenceValue.VerticalAlignment = VerticalAlignment.Center;
			textBlock.Width = 30.0; textBlock.FontSize = 30.0;
			Grid grid2 = Ui.Columns("Auto,Auto,1.2*,1*", textBlock, textBlock2, bar, aioReferenceValue);
			grid2.ColumnSpacing = 10.0;
			grid2.ColumnDefinitions[1].MinWidth = DeskNatural(textBlock2);
			return new Border
			{
				BorderBrush = Palette.Brush(i.Colour),
				BorderThickness = new Thickness(8.0, 0.0, 0.0, 0.0),
				Background = BlackDraw.H(SeeThrough(Color.Parse("#1A1C22")), SeeThrough(Color.Parse("#0E0F13"))),
				Padding = new Thickness(14.0, 8.0, 18.0, 8.0),
				Child = grid2
			};
		}
		void Panels()
		{
			DeskPanels(top);
		}
		Control Retro(DeskItem i, double size)
		{
			TextBlock textBlock = DeskGlowValue(i, size, i.Colour, 24.0);
			textBlock.FontStyle = FontStyle.Italic;
			textBlock.FontWeight = FontWeight.Black;
			TextBlock textBlock2 = DeskCaption(i.Caption, i.Colour, 15.0);
			return Stack(2.0, textBlock2, FitLeft(textBlock));
		}
		Control Row(Func<DeskItem, int, Control> make, double minItem = 120.0)
		{
			return DeskRow(items.Select((DeskItem i, int arg) => make(i, arg)), minItem, 12.0);
		}
		Control Sign(DeskItem i, int seed, double size)
		{
			ArtNeonBar tube = new ArtNeonBar(i.Colour, seed)
			{
				Height = 14.0
			};
			DeskMove(tube, i, delegate(bool w)
			{
				tube.Warn = w;
			});
			TextBlock textBlock = DeskCaption(i.Caption, i.Colour, 15.0);
			textBlock.Effect = new DropShadowEffect
			{
				BlurRadius = 10.0,
				OffsetX = 0.0,
				OffsetY = 0.0,
				Color = i.Colour,
				Opacity = 0.9
			};
			return Stack(6.0, textBlock, FitLeft(DeskGlowValue(i, size, i.Colour, 22.0)), tube);
		}
		Control Tube(DeskItem i, int seed, double size)
		{
			TextBlock textBlock = GValue(i.R, size);
			textBlock.HorizontalAlignment = HorizontalAlignment.Center;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			textBlock.Effect = new DropShadowEffect
			{
				BlurRadius = 14.0,
				OffsetX = 0.0,
				OffsetY = 0.0,
				Color = Color.Parse("#FF6A00"),
				Opacity = 0.95
			};
			if (settings.ValueColor == null)
			{
				textBlock.Foreground = Palette.Brush(Color.Parse("#FFB25A"));
			}
			ArtNixieGlass item6 = new ArtNixieGlass(seed)
			{
				Tubes = 3
			};
			Grid child = new Grid
			{
				Children = 
				{
					(Control)item6,
					(Control)new Border
					{
						Padding = new Thickness(10.0, 6.0),
						Child = new AioReferenceValue(textBlock)
					}
				}
			};
			TextBlock textBlock2 = DeskCaption(i.Caption, Color.Parse("#FFB25A"));
			textBlock2.HorizontalAlignment = HorizontalAlignment.Center;
			Grid obj = new Grid
			{
				RowDefinitions = new RowDefinitions("*,Auto"),
				RowSpacing = 6.0,
				Children = { (Control)new DeskElastic
				{
					Min = size * 1.3,
					Child = child
				} }
			};
			Grid.SetRow(textBlock2, 1);
			obj.Children.Add(textBlock2);
			return obj;
		}
		Control Unit(DeskItem i, int seed)
		{
			ArtLedStrip strip = new ArtLedStrip(i.Colour, seed)
			{
				Height = 26.0,
				Count = 30,
				Rainbow = false
			};
			DeskMove(strip, i, delegate(bool w)
			{
				strip.Warn = w;
			});
			strip.VerticalAlignment = VerticalAlignment.Center;
			TextBlock textBlock = DeskCaption(i.Caption, i.Colour, 14.0);
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			// The value shrinks to its column, so it stays inside the card on a narrow sidebar.
			Control aioReferenceValue = FitRight(GValue(i.R, 48.0));
			aioReferenceValue.VerticalAlignment = VerticalAlignment.Center;
			Grid grid2 = Ui.Columns("Auto,1.6*,1*", textBlock, strip, aioReferenceValue);
			grid2.ColumnSpacing = 12.0;
			grid2.ColumnDefinitions[0].MinWidth = DeskNatural(textBlock);
			return DeskCard(grid2, new Thickness(18.0, 10.0, 18.0, 10.0));
		}
	}
}
