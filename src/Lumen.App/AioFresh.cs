using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// 5.9.0: seven designs from the X drafts: Liquid Metal (X-01), Power Flow (X-02), Holo Cards (X-05), Loadout (X-06),
/// Ambilight (X-07), Cover Story (X-08) and Lava Lamp (X-10). They build on the dashboard skeleton: a top of their own, the
/// part panels below in the design's dress. Every number is a value bound to its sensor; the drawings carry no numbers.
/// </summary>
public sealed partial class AioTile
{
    private bool Fresh => Fam >= NeoDesigns.Family.Metal && Fam <= NeoDesigns.Family.Prism;
    private bool Clear => Fam >= NeoDesigns.Family.ClearNumbers && Fam <= NeoDesigns.Family.ClearBars;
    private bool NewAio => Fam >= NeoDesigns.Family.AioRx && Fam <= NeoDesigns.Family.AioCoffee;
    private bool Cylinders => Fam >= NeoDesigns.Family.CylRack && Fam <= NeoDesigns.Family.CylCross;
    private bool Reactor => Fam >= NeoDesigns.Family.RxRings && Fam <= NeoDesigns.Family.RxColumn;
    private bool Cells => Fam >= NeoDesigns.Family.CellVertical && Fam <= NeoDesigns.Family.CellRound;
    /// <summary>6.0: the animated glass designs.</summary>
    private bool Moving => Fam >= NeoDesigns.Family.Spheres && Fam <= NeoDesigns.Family.GStairs;

    /// <summary>How busy a part is (0..1) for the speed of an animated drawing: the processor's or graphics card's load, else its reading.</summary>
    private double? Load((AioReading R, string Caption, string Art, int Colour) i) => i.Art switch
    {
        "cpu" => R("load")?.Fraction ?? i.R.Fraction,
        "gpu" => R("load", "GPU", i.R.Device)?.Fraction ?? i.R.Fraction,
        _ => i.R.Fraction
    };

    /// <summary>Keeps an animated drawing as busy as its part: set now and again with every new load reading.</summary>
    private void Busy((AioReading R, string Caption, string Art, int Colour) i, Action<double> set)
    {
        var load = i.Art switch { "cpu" => R("load"), "gpu" => R("load", "GPU", i.R.Device), _ => null };
        set(Load(i) ?? .5);
        if (load != null) watchers.Add((load.Key, row => set(row?.Fraction ?? .5)));
        else watchers.Add((i.R.Key, row => set(row?.Fraction ?? .5)));
    }

    private (FontFamily Label, FontFamily Value, FontFamily Big) FreshFonts()
    {
        FontFamily F(string key) => Ui.DesignFont(Ui.FamilyFor(key));
        return Fam switch
        {
            NeoDesigns.Family.Metal => (Ui.DesignFont(Ui.Orbitron), Ui.DesignFont(Ui.Orbitron), Ui.DesignFont(Ui.Orbitron)),
            NeoDesigns.Family.Flow or NeoDesigns.Family.Loadout => (F("rajdhani"), F("rajdhani"), F("rajdhani")),
            NeoDesigns.Family.Holo or NeoDesigns.Family.Lava or NeoDesigns.Family.Liquid => (F("exo-2"), F("exo-2"), F("exo-2")),
            NeoDesigns.Family.TachShift => (F("barlow-condensed"), F("barlow-condensed"), F("barlow-condensed")),
            NeoDesigns.Family.LightNeon => (F("share-tech-mono"), F("share-tech-mono"), F("share-tech-mono")),
            NeoDesigns.Family.LightBulbs or NeoDesigns.Family.LightStrip => (F("exo-2"), F("exo-2"), F("exo-2")),
            NeoDesigns.Family.AioNixie or NeoDesigns.Family.AioCockpit => (F("barlow-condensed"), F("barlow-condensed"), F("barlow-condensed")),
            NeoDesigns.Family.Prism => (F("oxanium"), F("oxanium"), F("oxanium")),
            _ when NewAio => (F("exo-2"), F("exo-2"), F("exo-2")),
            _ when Clear => (Ui.DesignFont(Ui.Inter), Ui.DesignFont(Ui.Inter), Ui.DesignFont(Ui.Inter)),
            _ when Moving || Cylinders || Reactor || Cells => (F("exo-2"), F("exo-2"), F("exo-2")),
            _ when RigRed => (Ui.DesignFont(Ui.Orbitron), Ui.DesignFont(Ui.Orbitron), Ui.DesignFont(Ui.Orbitron)),
            NeoDesigns.Family.Cover => (Ui.DesignFont(Ui.Inter), Ui.DesignFont(Ui.Inter), F("bebas-neue")),
            _ => (Ui.DesignFont(Ui.Inter), Ui.DesignFont(Ui.Inter), Ui.DesignFont(Ui.Inter))
        };
    }

    private bool FreshTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top)
    {
        string Cap(string c) => Upper ? c.ToUpperInvariant() : c;
        double g = settings.ActiveWidget?.Graphics ?? 1;
        var large = items.Where(i => i.Art is "cpu" or "gpu").Take(2).ToList();
        TextBlock Caption(string text, Color colour, double size = 10.5, double spacing = 1.6)
        {
            var t = NText(Cap(text), size, colour, true); t.TextTrimming = TextTrimming.CharacterEllipsis; t.LetterSpacing = spacing; return t;
        }
        Control Centred(Control c) { c.HorizontalAlignment = HorizontalAlignment.Center; return c; }
        void Heat(AioReading r, Action<double?> set) { set(Celsius(r)); watchers.Add((r.Key, row => set(Celsius(row)))); }

        switch (Fam)
        {
            case NeoDesigns.Family.Metal:
            {
                // Liquid metal: silver part, its reflection, the number in large; a mercury groove along the reading.
                var rows = items.Select(i =>
                {
                    bool big = large.Contains(i); double pw = (big ? 108 : 58) * g, ph = (big ? 80 : 42) * g;
                    var picture = Part(i.Art, pw, ph);
                    var mirror = Part(i.Art, pw, ph); mirror.RenderTransform = new ScaleTransform(1, -1); mirror.VerticalAlignment = VerticalAlignment.Top;
                    var reflection = new Border
                    {
                        Height = ph * .32, ClipToBounds = true, Opacity = .26, Tag = "graphic", Child = mirror,
                        OpacityMask = BlackDraw.V(Colors.Black, Color.FromArgb(0, 0, 0, 0))
                    };
                    var art = new StackPanel { Width = pw, Children = { new Border { Height = ph, Child = picture }, reflection }, VerticalAlignment = VerticalAlignment.Center, Tag = "graphic" };
                    var value = FitLeft(GValue(i.R, big ? 50 : 26));
                    var text = Stack(0, Caption(i.Caption, nLabel, big ? 11.5 : 10, 2.4), value); text.VerticalAlignment = VerticalAlignment.Center;
                    var head = Ui.Columns("Auto,*", art, text); head.ColumnSpacing = 14;
                    var groove = new ArtMetalTube { Height = big ? 12 : 9 }; groove.Set(i.R.Fraction); watchers.Add((i.R.Key, row => groove.Set(row?.Fraction)));
                    return (Control)Stack(6, head, groove);
                }).ToArray();
                content.Children.Add(new Border { Tag = "aio-section", Child = Stack(14, rows) });
                break;
            }
            case NeoDesigns.Family.Flow:
            {
                // Power flow: a band from the source to every part, as thick as the part's watts; parts without a power sensor get a fine line.
                var power = items.Select(i => i.Art switch
                {
                    "cpu" => R("power"),
                    "gpu" => R("power", "GPU", i.R.Device),
                    _ => null
                }).ToArray();
                double row = 62 * g;
                var flow = new ArtPowerFlow(items.Select(i => NAcc(i.Colour)).ToArray(), power.Select(p => p != null).ToArray()) { Height = row * items.Count };
                var nodes = items.Select((i, k) =>
                {
                    var picture = Part(i.Art, 50 * g, 40 * g);
                    var text = Stack(0, Caption(i.Caption, NAcc(i.Colour), 10, 1.4), FitLeft(GValue(i.R, 20)));
                    if (power[k] is { } p)
                    {
                        top.Add(p.Key);
                        flow.Set(k, p.Number); int at = k; watchers.Add((p.Key, r => flow.Set(at, r?.Number)));
                        text.Children.Add(FitLeft(GValue(p, 14)));
                    }
                    text.VerticalAlignment = VerticalAlignment.Center;
                    var node = Ui.Columns("Auto,*", new Border { Width = 50 * g, Child = picture }, text); node.ColumnSpacing = 6;
                    return (Control)new Border { Height = row, Child = node };
                }).ToArray();
                var source = Stack(4, Part("psu", 66 * g, 60 * g), Centred(Caption("POWER", nLabel, 10, 2)));
                source.VerticalAlignment = VerticalAlignment.Center;
                var layout = Ui.Columns("Auto,*,1.6*", source, flow, Stack(0, nodes)); layout.ColumnSpacing = 4;
                var title = Caption("POWER FLOW", nLabel, 11, 3); TextFonts.Mark(title, TextRole.Title);
                content.Children.Add(new Border { Tag = "aio-section", Child = Stack(8, title, layout) });
                break;
            }
            case NeoDesigns.Family.Holo:
            {
                // Holo cards: every part a collectible card in a rainbow foil frame; processor and graphics as wide cards.
                Control Card((AioReading R, string Caption, string Art, int Colour) i, bool wide)
                {
                    // The caption keeps its room; the value shrinks rather than push it out (Essentials values are larger, 6.2 audit).
                    var head = Ui.Columns("Auto,*", Caption(i.Caption, nInk, wide ? 12 : 10.5, 2), FitRight(new AioReferenceValue(GValue(i.R, wide ? 28 : 20)) { HorizontalAlignment = HorizontalAlignment.Right }));
                    head.ColumnSpacing = 6; ((Control)head.Children[0]).VerticalAlignment = VerticalAlignment.Center;
                    double ah = (wide ? 104 : 70) * g;
                    var art = new Border
                    {
                        Height = ah, CornerRadius = new CornerRadius(10), Tag = "graphic", Child = Part(i.Art, ah * 1.5, ah * .92),
                        Background = new RadialGradientBrush { GradientStops = { new(SeeThrough(Color.Parse("#1D2540")), 0), new(SeeThrough(Color.Parse("#0A0C14")), 1) } }
                    };
                    var bar = new ArtHoloBar(); bar.Set(i.R.Fraction); watchers.Add((i.R.Key, row => bar.Set(row?.Fraction)));
                    var inner = new Grid
                    {
                        Children =
                        {
                            new Border { CornerRadius = new CornerRadius(13), Background = BlackDraw.D((SeeThrough(Color.Parse("#141824")), 0), (SeeThrough(nSurface), .6)) },
                            new ArtHoloSheen(),
                            new Border { Padding = new Thickness(10, 8, 10, 10), Child = Stack(6, head, art, bar) }
                        }
                    };
                    return new Border { CornerRadius = new CornerRadius(15), Padding = new Thickness(2), Background = ArtHoloBar.Foil(), Child = inner,
                        BoxShadow = new BoxShadows(new BoxShadow { Blur = 18, Color = Color.FromArgb(40, 120, 180, 255) }) };
                }
                var body = Stack(10, large.Select(i => Card(i, true)).ToArray());
                var others = items.Where(i => !large.Contains(i)).Select(i => Card(i, false)).ToArray();
                if (others.Length > 0) body.Children.Add(NGrid(others, Math.Min(2, others.Length), 10));
                content.Children.Add(new Border { Tag = "aio-section", Child = body });
                break;
            }
            case NeoDesigns.Family.Loadout:
            {
                // Loadout: the first part equipped in a frame of its temperature colour, every other part in an inventory slot.
                var title = Caption("LOADOUT", nInk, 15, 4); TextFonts.Mark(title, TextRole.Title);
                var body = Stack(10, title);
                var lead = items[0];
                var frame = new ArtLoadoutFrame(); var stat = new ArtSegmentStat(HeatColour.Of(Celsius(lead.R)));
                var tag = Caption("EQUIPPED", HeatColour.Of(Celsius(lead.R)), 10, 2.4);
                Heat(lead.R, c => { frame.Set(c); stat.Set(lead.R.Fraction, HeatColour.Of(c)); tag.Foreground = Palette.Brush(HeatColour.Of(c)); });
                watchers.Add((lead.R.Key, row => stat.Set(row?.Fraction, HeatColour.Of(Celsius(row)))));
                var text = Stack(0, tag, Caption(lead.Caption, nInk, 22, 1), FitLeft(GValue(lead.R, 46))); text.VerticalAlignment = VerticalAlignment.Center;
                var featured = Ui.Columns("Auto,*", new Border { Width = 128 * g, Child = Part(lead.Art, 128 * g, 96 * g) }, text); featured.ColumnSpacing = 10;
                body.Children.Add(new Grid { Children = { frame, new Border { Padding = new Thickness(10), Child = Stack(10, featured, stat) } } });
                var slots = items.Skip(1).Select(i =>
                {
                    var slot = new Border
                    {
                        BorderThickness = new Thickness(1, 1, 1, 3), Padding = new Thickness(6, 8, 6, 6),
                        Background = BlackDraw.V(SeeThrough(Color.Parse("#0D1019")), SeeThrough(Color.Parse("#07080C"))),
                        Child = Stack(2, new Border { Height = 46 * g, Child = Part(i.Art, 64 * g, 46 * g), Tag = "graphic" }, Centred(Caption(i.Caption, nLabel, 10, 1.6)), Centred(Fit(GValue(i.R, 19))))
                    };
                    Heat(i.R, c => slot.BorderBrush = Palette.Brush(HeatColour.Of(c)));
                    return (Control)slot;
                }).ToArray();
                if (slots.Length > 0) body.Children.Add(NGrid(slots, Math.Min(3, slots.Length), 8));
                content.Children.Add(new Border { Tag = "aio-section", Child = body });
                break;
            }
            case NeoDesigns.Family.Ambi:
            {
                // Ambilight: every part a dark card lit from its left edge in the colour of its temperature.
                var cards = items.Select(i =>
                {
                    bool big = large.Contains(i);
                    var light = new ArtAmbilight(); Heat(i.R, light.Set);
                    var label = Caption(i.Caption, nLabel, 11, 2.2);
                    Heat(i.R, c => label.Foreground = Palette.Brush(HeatColour.Of(c)));
                    var text = Stack(0, label, FitLeft(GValue(i.R, big ? 50 : 34))); text.VerticalAlignment = VerticalAlignment.Center;
                    var picture = Part(i.Art, (big ? 120 : 84) * g, (big ? 84 : 52) * g);
                    var row = Ui.Columns("*,Auto", text, picture); row.ColumnSpacing = 8;
                    return (Control)new Border
                    {
                        CornerRadius = new CornerRadius(14), ClipToBounds = true, BorderThickness = new Thickness(1), BorderBrush = Palette.Brush(Color.Parse("#12161C")),
                        Background = Palette.Brush(SeeThrough(Color.Parse("#07090C"))),
                        Child = new Grid { Children = { light, new Border { Padding = new Thickness(22, 10, 12, 10), Child = row } } }
                    };
                }).ToArray();
                content.Children.Add(new Border { Tag = "aio-section", Child = Stack(10, cards) });
                break;
            }
            case NeoDesigns.Family.Cover:
            {
                // Cover story: a magazine cover; the first part's number set huge in a serif, its picture beside it, the second large
                // part as a cover line, every other part in the contents underneath.
                var red = NAcc(0);
                var masthead = NText("LUMEN", 72, red, false); masthead.FontFamily = Ui.DesignFont(Ui.FamilyFor("bebas-neue")); masthead.FontWeight = FontWeight.Normal; masthead.LineHeight = 70;
                TextFonts.Mark(masthead, TextRole.Title);
                var issue = Caption("LIVE · YOUR PC", nLabel, 9.5, 3);
                var lead = items[0];
                var huge = GValue(lead.R, 108); huge.FontFamily = Ui.DesignFont(Ui.Playfair); huge.FontWeight = FontWeight.Normal;
                var picture = Part(lead.Art, 190 * g, 150 * g); picture.HorizontalAlignment = HorizontalAlignment.Right; picture.VerticalAlignment = VerticalAlignment.Top; picture.Margin = new Thickness(0, 6, -6, 0);
                var number = FitLeft(huge); number.Margin = new Thickness(0, 24 * g, 90 * g, 0);
                var hero = new Grid { Children = { picture, number } };
                var kicker = Caption("COVER STORY", red, 10, 3);
                var headline = NText(lead.Caption, 28, nInk, false); headline.FontFamily = Ui.DesignFont(Ui.Playfair); headline.FontWeight = FontWeight.Normal; headline.TextTrimming = TextTrimming.CharacterEllipsis;
                var story = Stack(2, kicker, headline);
                var second = large.FirstOrDefault(i => !ReferenceEquals(i.R, lead.R));
                Control lower = story;
                if (second.R != null)
                {
                    var line = Stack(0, new AioReferenceValue(GValue(second.R, 34)) { HorizontalAlignment = HorizontalAlignment.Right }, Caption(second.Caption, nLabel, 10, 1.4));
                    ((Control)line.Children[1]).HorizontalAlignment = HorizontalAlignment.Right;
                    lower = Ui.Columns("*,Auto", story, line);
                }
                var cover = new Border
                {
                    Padding = new Thickness(12, 10, 12, 12), CornerRadius = new CornerRadius(4),
                    Background = new RadialGradientBrush { Center = new RelativePoint(.62, .5, RelativeUnit.Relative), GradientOrigin = new RelativePoint(.62, .5, RelativeUnit.Relative),
                        GradientStops = { new(SeeThrough(Color.Parse("#2A0B0E")), 0), new(SeeThrough(nSurface), 1) } },
                    Child = Stack(4, masthead, issue, hero, lower, new Border { HorizontalAlignment = HorizontalAlignment.Right, Background = Brushes.White, Padding = new Thickness(5, 4), Child = new ArtBarcode() })
                };
                var body = Stack(10, cover);
                var rest = items.Where(i => !ReferenceEquals(i.R, lead.R) && !ReferenceEquals(i.R, second.R)).ToList();
                if (rest.Count > 0)
                {
                    body.Children.Add(Caption("INSIDE THIS ISSUE", red, 10, 3));
                    foreach (var i in rest)
                    {
                        var name = NText(i.Caption, 15, nInk, true); name.TextTrimming = TextTrimming.CharacterEllipsis; name.VerticalAlignment = VerticalAlignment.Center;
                        var dash = new Border { Width = 12, Height = 3, Background = Palette.Brush(red), VerticalAlignment = VerticalAlignment.Center, Tag = "graphic" };
                        var entry = Ui.Columns("Auto,*,Auto", dash, name, new AioReferenceValue(GValue(i.R, 24)) { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center });
                        entry.ColumnSpacing = 10;
                        body.Children.Add(new Border { BorderThickness = new Thickness(0, 1, 0, 0), BorderBrush = Palette.Brush(Color.Parse("#222222")), Padding = new Thickness(0, 6, 0, 2), Child = entry });
                    }
                }
                content.Children.Add(new Border { Tag = "aio-section", Child = body });
                break;
            }
            case NeoDesigns.Family.Lava:
            {
                // Lava lamps: one lamp per part, the lava rising with the reading in the colour of the temperature.
                var lamps = items.Select((i, k) =>
                {
                    bool big = large.Contains(i);
                    var lamp = new ArtLavaLamp(k * 7 + 3) { Width = (big ? 54 : 46) * g, Height = (big ? 200 : 180) * g, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom };
                    lamp.Set(i.R.Fraction, Celsius(i.R)); watchers.Add((i.R.Key, row => lamp.Set(row?.Fraction, Celsius(row))));
                    var holder = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = 200 * g, VerticalAlignment = VerticalAlignment.Bottom, Child = lamp };
                    var value = Centred(Fit(GValue(i.R, big ? 20 : 17)));
                    return (Control)Stack(6, holder, value, Centred(Caption(i.Caption, nLabel, 10, 1.4)));
                }).ToArray();
                content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = NGrid(lamps, Balanced(lamps.Length), 6) });
                break;
            }
            case NeoDesigns.Family.Liquid:
            {
                // Liquid Glass (animated): a glass tube per part, filled up to the reading in the part's colour; the surface
                // waves and bubbles rise. Value above, part and name below.
                var tubes = items.Select((i, k) =>
                {
                    bool big = large.Contains(i); var colour = NAcc(i.Colour);
                    var tube = new ArtLiquidTube(colour, k) { Width = (big ? 44 : 40) * g, Height = (big ? 210 : 190) * g, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom };
                    tube.Set(i.R.Fraction); watchers.Add((i.R.Key, row => tube.Set(row?.Fraction)));
                    var holder = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = 210 * g, VerticalAlignment = VerticalAlignment.Bottom, Child = tube };
                    var value = Centred(Fit(GValue(i.R, big ? 20 : 17)));
                    var picture = Centred(Part(i.Art, 46 * g, 34 * g));
                    return (Control)Stack(5, value, holder, picture, Centred(Caption(i.Caption, colour, 10, 1.4)));
                }).ToArray();
                content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = NGrid(tubes, Balanced(tubes.Length), 6) });
                break;
            }
            case NeoDesigns.Family.RedStack or NeoDesigns.Family.RedBoard or NeoDesigns.Family.RedBay or NeoDesigns.Family.RedOrbit or NeoDesigns.Family.RedBank:
                RigTop(items, top);
                break;
            case NeoDesigns.Family.Hourglass or NeoDesigns.Family.Drops or NeoDesigns.Family.Porthole:
                GlassVessels(items, large, Caption, Centred);
                break;
            case NeoDesigns.Family.Ice:
                IceCubes(items, large, Caption, Centred);
                break;
            case NeoDesigns.Family.WaterCool:
                WaterCooling(items, large, top, Caption, Centred);
                break;
            case NeoDesigns.Family.Waterfall:
                Waterfall(items, top, Caption, Centred);
                break;
            case NeoDesigns.Family.Cards:
                GlassCards(items, large, Caption);
                break;
            case NeoDesigns.Family.Orbs or NeoDesigns.Family.Tanks or NeoDesigns.Family.ChromeBlob or NeoDesigns.Family.NeonCols or NeoDesigns.Family.AquaCube
                or NeoDesigns.Family.LavaCols or NeoDesigns.Family.GlassRing or NeoDesigns.Family.HoloGrid or NeoDesigns.Family.Clay or NeoDesigns.Family.Batteries
                or NeoDesigns.Family.Chip:
                DepthVessels(items, large, Caption, Centred);
                break;
            case NeoDesigns.Family.Aurora or NeoDesigns.Family.TubeRack or NeoDesigns.Family.PrismTube or NeoDesigns.Family.Manometer or NeoDesigns.Family.Flasks or NeoDesigns.Family.Condenser or NeoDesigns.Family.Jelly or NeoDesigns.Family.Lying or NeoDesigns.Family.Syringes or NeoDesigns.Family.Organ
                or NeoDesigns.Family.Capillary or NeoDesigns.Family.Frosted or NeoDesigns.Family.Maze or NeoDesigns.Family.Letters or NeoDesigns.Family.Helix or NeoDesigns.Family.Heart or NeoDesigns.Family.Atom or NeoDesigns.Family.Bamboo or NeoDesigns.Family.Sun or NeoDesigns.Family.HexTube
                or NeoDesigns.Family.TubePost or NeoDesigns.Family.Chimes or NeoDesigns.Family.Drip or NeoDesigns.Family.Glitter or NeoDesigns.Family.Infinity or NeoDesigns.Family.PulseLine or NeoDesigns.Family.Bricks or NeoDesigns.Family.Pipeline or NeoDesigns.Family.Distill or NeoDesigns.Family.Planet:
                TubeDesigns(items, large, Caption, Centred);
                break;
            case NeoDesigns.Family.CrystalP or NeoDesigns.Family.Pools or NeoDesigns.Family.Spiral or NeoDesigns.Family.Plasma or NeoDesigns.Family.Islands or NeoDesigns.Family.GlassCity or NeoDesigns.Family.Gyro or NeoDesigns.Family.Marbles
                or NeoDesigns.Family.Turbine or NeoDesigns.Family.Tesseract or NeoDesigns.Family.Honey or NeoDesigns.Family.Terrain or NeoDesigns.Family.FlaskChain or NeoDesigns.Family.OilWater or NeoDesigns.Family.Vortex or NeoDesigns.Family.Galileo
                or NeoDesigns.Family.Cradle or NeoDesigns.Family.WaterWheel or NeoDesigns.Family.Champagne or NeoDesigns.Family.Cocktail or NeoDesigns.Family.Archimedes or NeoDesigns.Family.RetroThermo or NeoDesigns.Family.BellJar or NeoDesigns.Family.Soap
                or NeoDesigns.Family.Fountain or NeoDesigns.Family.Ampoule or NeoDesigns.Family.EqTube or NeoDesigns.Family.RainCloud or NeoDesigns.Family.Galaxy or NeoDesigns.Family.Gears or NeoDesigns.Family.WaveTank or NeoDesigns.Family.Rainbow
                or NeoDesigns.Family.Clepsydra or NeoDesigns.Family.PlasmaTube or NeoDesigns.Family.Centrifuge or NeoDesigns.Family.Pipette or NeoDesigns.Family.Stalactite or NeoDesigns.Family.BubbleTea or NeoDesigns.Family.Hydro or NeoDesigns.Family.MoonJar
                or NeoDesigns.Family.Cryo or NeoDesigns.Family.Rocket:
                TubeDesigns(items, large, Caption, Centred);
                break;
            case NeoDesigns.Family.GDome or NeoDesigns.Family.GPyramid or NeoDesigns.Family.GBlock or NeoDesigns.Family.GCapsule or NeoDesigns.Family.GDonut or NeoDesigns.Family.GGoblet or NeoDesigns.Family.GBottle or NeoDesigns.Family.GBulb
                or NeoDesigns.Family.GVase or NeoDesigns.Family.GGem or NeoDesigns.Family.GHeart or NeoDesigns.Family.GMug or NeoDesigns.Family.GLava or NeoDesigns.Family.GBundle or NeoDesigns.Family.GSlant or NeoDesigns.Family.GShelf
                or NeoDesigns.Family.GGiant or NeoDesigns.Family.GPortSpace or NeoDesigns.Family.GPortLava or NeoDesigns.Family.GPortReef or NeoDesigns.Family.GPortStorm or NeoDesigns.Family.GFan or NeoDesigns.Family.GArch or NeoDesigns.Family.GStairs:
                ShapeDesigns(items, large, Caption);
                break;
            case NeoDesigns.Family.Spheres:
            {
                // Glass Spheres (6.0): processor and graphics in large glass balls, every other part in a small one beneath.
                Control Ball((AioReading R, string Caption, string Art, int Colour) i, int k, bool big)
                {
                    var colour = NAcc(i.Colour);
                    var ball = new ArtGlassSphere(colour, k) { Width = (big ? 138 : 84) * g, Height = (big ? 156 : 96) * g, HorizontalAlignment = HorizontalAlignment.Center };
                    ball.Set(i.R.Fraction); Busy(i, a => ball.Activity = a); watchers.Add((i.R.Key, row => ball.Set(row?.Fraction)));
                    var holder = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = (big ? 156 : 96) * g, Child = ball };
                    return Stack(3, holder, Centred(Fit(GValue(i.R, big ? 26 : 18))), Centred(Caption(i.Caption, colour, 10, 1.4)));
                }
                var body = Stack(10);
                if (large.Count > 0) body.Children.Add(NGrid(large.Select((i, k) => Ball(i, k, true)).ToArray(), large.Count, 8));
                var small = items.Where(i => !large.Contains(i)).Select((i, k) => Ball(i, k + 2, false)).ToArray();
                if (small.Length > 0) body.Children.Add(NGrid(small, Balanced(small.Length), 6));
                content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = body });
                break;
            }
            case NeoDesigns.Family.Bottles:
            {
                // Potion Bottles (6.0): one bottle per part, three shapes in turn; value above, name below.
                var bottles = items.Select((i, k) =>
                {
                    bool big = large.Contains(i); var colour = NAcc(i.Colour);
                    var bottle = new ArtPotionBottle(colour, k, k) { Width = (big ? 58 : 52) * g, Height = (big ? 170 : 156) * g, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom };
                    bottle.Set(i.R.Fraction); Busy(i, a => bottle.Activity = a); watchers.Add((i.R.Key, row => bottle.Set(row?.Fraction)));
                    var holder = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = 170 * g, VerticalAlignment = VerticalAlignment.Bottom, Child = bottle };
                    return (Control)Stack(5, Centred(Fit(GValue(i.R, big ? 20 : 17))), holder, Centred(Caption(i.Caption, colour, 10, 1.4)));
                }).ToArray();
                content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = NGrid(bottles, Balanced(bottles.Length), 6) });
                break;
            }
            case NeoDesigns.Family.Loop:
            {
                // Coolant Loop (6.0): the water loop on top, processor and graphics values in their blocks; every other part below.
                var cpu = items.FirstOrDefault(i => i.Art == "cpu"); var gpu = items.FirstOrDefault(i => i.Art == "gpu");
                var loop = new ArtCoolantLoop(NAcc(0)) { Width = ArtCoolantLoop.Space.Width, Height = ArtCoolantLoop.Space.Height };
                var pumpRow = Rs("Cooling").FirstOrDefault(r => r.Label.Contains("Pump", StringComparison.OrdinalIgnoreCase)) ?? Rs("Cooling").FirstOrDefault();
                void Pump(AioReading? row) => loop.Activity = row?.Number is double rpm && rpm > 0 ? Math.Clamp(rpm / 4000, .1, 1) : .35;
                Pump(pumpRow); if (pumpRow != null) watchers.Add((pumpRow.Key, Pump));
                void Coolant(double? c) => loop.Tint(c is double t && t >= 90 ? Color.Parse("#FF4D4D") : NAcc(0));
                if (cpu.R != null) { loop.Set(cpu.R.Fraction); Coolant(Celsius(cpu.R)); watchers.Add((cpu.R.Key, row => { loop.Set(row?.Fraction); Coolant(Celsius(row)); })); }
                var canvas = new Canvas { Width = ArtCoolantLoop.Space.Width, Height = ArtCoolantLoop.Space.Height, Children = { loop } };
                void Block(int at, (AioReading R, string Caption, string Art, int Colour) i)
                {
                    if (i.R == null) return;
                    var b = ArtCoolantLoop.Blocks[at];
                    var text = Stack(0, Centred(Fit(GValue(i.R, 30))), Centred(Caption(i.Caption + (at == 0 ? " BLOCK" : " BLOCK"), NAcc(i.Colour), 10.5, 1.6)));
                    text.VerticalAlignment = VerticalAlignment.Center;
                    var frame = new Border { Width = b.Width - 16, Height = b.Height - 12, Child = text };
                    Canvas.SetLeft(frame, b.X + 8); Canvas.SetTop(frame, b.Y + 6); canvas.Children.Add(frame);
                }
                Block(0, cpu); Block(1, gpu);
                var scene = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.Both, MaxHeight = 250 * g, Child = canvas, Tag = "graphic" };
                var body = Stack(8, scene);
                var rest = items.Where(i => !ReferenceEquals(i.R, cpu.R) && !ReferenceEquals(i.R, gpu.R)).Select(i =>
                    (Control)new Border
                    {
                        CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(1), BorderBrush = Palette.Brush(BlackDraw.A(NAcc(i.Colour), .45)),
                        Background = Palette.Brush(SeeThrough(Color.Parse("#0E1116"))), Padding = new Thickness(6, 6),
                        Child = Stack(0, Centred(Fit(GValue(i.R, 18))), Centred(Caption(i.Caption, NAcc(i.Colour), 10, 1.4)))
                    }).ToArray();
                if (rest.Length > 0) body.Children.Add(NGrid(rest, Balanced(rest.Length), 6));
                content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 4), Child = body });
                break;
            }
            case NeoDesigns.Family.Towers:
            {
                // Hologram Towers (6.0): a projector per part; the tower of light grows with the reading, value floating above.
                var towers = items.Select((i, k) =>
                {
                    bool big = large.Contains(i); var colour = NAcc(i.Colour);
                    var tower = new ArtHoloTower(colour, k) { Width = (big ? 62 : 56) * g, Height = 190 * g, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom };
                    tower.Set(i.R.Fraction); Busy(i, a => tower.Activity = a); watchers.Add((i.R.Key, row => tower.Set(row?.Fraction)));
                    var holder = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = 190 * g, VerticalAlignment = VerticalAlignment.Bottom, Child = tower };
                    return (Control)Stack(4, Centred(Fit(GValue(i.R, big ? 20 : 17))), holder, Centred(Caption(i.Caption, colour, 10, 1.4)));
                }).ToArray();
                content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = NGrid(towers, Balanced(towers.Length), 4) });
                break;
            }
            case NeoDesigns.Family.Rig:
            {
                // Isometric Flow (6.0): every part as its isometric picture, a line of light running to a framed value.
                var rows = items.Select((i, k) =>
                {
                    bool big = large.Contains(i); var colour = NAcc(i.Colour);
                    var picture = new Border { Width = (big ? 112 : 92) * g, Height = (big ? 78 : 60) * g, Child = Part(i.Art, (big ? 112 : 92) * g, (big ? 78 : 60) * g), Tag = "graphic" };
                    var line = new ArtFlowLine(colour, k) { Height = 18, VerticalAlignment = VerticalAlignment.Center, MinWidth = 18 };
                    line.Set(i.R.Fraction); Busy(i, a => line.Activity = a);
                    var box = new Border
                    {
                        Width = 116 * g, CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1.5), BorderBrush = Palette.Brush(colour),
                        Background = Palette.Brush(SeeThrough(Color.Parse("#0B0D10"))), Padding = new Thickness(10, 5, 10, 6), VerticalAlignment = VerticalAlignment.Center,
                        Child = Stack(0, Caption(i.Caption, nInk, 11, 1.4), FitRight(GValue(i.R, big ? 24 : 20)))
                    };
                    var row = Ui.Columns("Auto,*,Auto", picture, line, box); row.ColumnSpacing = 4;
                    return (Control)row;
                }).ToArray();
                content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 4), Child = Stack(10, rows) });
                break;
            }
            case NeoDesigns.Family.CylRack or NeoDesigns.Family.CylStaggered or NeoDesigns.Family.CylHorizontal or NeoDesigns.Family.CylDual or NeoDesigns.Family.CylCross:
                CylinderTop(items, top);
                if (CylinderCores() is { } cylinderCores) content.Children.Add(Shell(cylinderCores));
                return true;
            case NeoDesigns.Family.RxRings or NeoDesigns.Family.RxTwin or NeoDesigns.Family.RxArc or NeoDesigns.Family.RxSatellites or NeoDesigns.Family.RxColumn:
                ReactorTop(items, top);
                if (ReactorCores() is { } reactorCores) content.Children.Add(Shell(reactorCores));
                return true;
            case NeoDesigns.Family.CellVertical or NeoDesigns.Family.CellHorizontal or NeoDesigns.Family.CellDual or NeoDesigns.Family.CellPack or NeoDesigns.Family.CellRound:
                CellsTop(items, top);
                if (CellCores() is { } cellCores) content.Children.Add(Shell(cellCores));
                return true;
            case NeoDesigns.Family.TachShift:
                ShiftTop(items, top);
                if (NeedleCores() is { } needleCores) content.Children.Add(Shell(needleCores));
                return true;
            case NeoDesigns.Family.LightBulbs or NeoDesigns.Family.LightNeon or NeoDesigns.Family.LightStrip:
                LightTop(items, top);
                if (LightCores() is { } lightCores) content.Children.Add(Shell(lightCores));
                return true;
            case >= NeoDesigns.Family.ClearNumbers and <= NeoDesigns.Family.ClearBars:
                ClearTop(items, top);
                if (CyberCores() is { } clearCores) content.Children.Add(Shell(clearCores));
                return true;
            case NeoDesigns.Family.Prism:
                PrismTop(items, top);
                if (CyberCores() is { } prismCores) content.Children.Add(Shell(prismCores));
                return true;
            case >= NeoDesigns.Family.AioRx and <= NeoDesigns.Family.AioCoffee:
                NewAioTop(items, top);
                if (NewAioCores() is { } aioCores) content.Children.Add(Shell(aioCores));
                return true;
            default: return false;
        }
        if (CyberCores() is { } cores) content.Children.Add(Shell(cores));
        return true;
    }

    /// <summary>The part panels below the top, in the dress of the design.</summary>
    private void FreshPanel(Border panel, Color part)
    {
        if (Fam == NeoDesigns.Family.Prism) { PrismDress(panel, NAcc(0)); return; }
        if (GlassLower) { GlassPanel(panel, part); return; }   // 6.3.1
        if (NewAio || Clear)
        {
            // The new AIO designs: panels in a lighter shade of the design's own background.
            panel.CornerRadius = new CornerRadius(14); panel.Background = Palette.Brush(SeeThrough(Palette.Mix(nSurface, Colors.White, .045)));
            panel.BorderBrush = Palette.Brush(Palette.Mix(nSurface, Colors.White, .12));
            return;
        }
        switch (Fam)
        {
            case NeoDesigns.Family.Metal:
                panel.CornerRadius = new CornerRadius(14); panel.Background = BlackDraw.V(SeeThrough(Color.Parse("#111214")), SeeThrough(Color.Parse("#08090A")));
                panel.BorderBrush = Palette.Brush(Color.Parse("#2A2D32"));
                break;
            case NeoDesigns.Family.Flow:
                panel.CornerRadius = new CornerRadius(12); panel.Background = Palette.Brush(SeeThrough(Color.Parse("#0A0E13"))); panel.BorderBrush = Palette.Brush(Color.Parse("#1A1F26"));
                break;
            case NeoDesigns.Family.Holo:
                panel.CornerRadius = new CornerRadius(16); panel.BorderThickness = new Thickness(1.5); panel.BorderBrush = ArtHoloBar.Foil();
                panel.Background = BlackDraw.D((SeeThrough(Color.Parse("#141824")), 0), (SeeThrough(Color.Parse("#07080C")), .7));
                break;
            case NeoDesigns.Family.Loadout:
                panel.CornerRadius = new CornerRadius(0); panel.Background = BlackDraw.V(SeeThrough(Color.Parse("#0D1019")), SeeThrough(Color.Parse("#07080C")));
                panel.BorderBrush = Palette.Brush(Color.Parse("#232838")); panel.BorderThickness = new Thickness(1, 1, 1, 3);
                break;
            case NeoDesigns.Family.Ambi:
                panel.CornerRadius = new CornerRadius(14); panel.Background = Palette.Brush(SeeThrough(Color.Parse("#07090C")));
                panel.BorderBrush = Palette.Brush(BlackDraw.A(part, .7)); panel.BorderThickness = new Thickness(4, 1, 1, 1);
                break;
            case NeoDesigns.Family.Cover:
                panel.CornerRadius = new CornerRadius(0); panel.Background = Palette.Brush(SeeThrough(nSurface)); panel.BorderBrush = Palette.Brush(Color.Parse("#2A2A2A"));
                panel.BorderThickness = new Thickness(0, 1, 0, 0); panel.Padding = new Thickness(8, 10, 8, 6);
                break;
            case NeoDesigns.Family.Lava:
                panel.CornerRadius = new CornerRadius(16); panel.Background = Palette.Brush(SeeThrough(Color.Parse("#0A0B10"))); panel.BorderBrush = Palette.Brush(Color.Parse("#1C1E26"));
                break;
            case NeoDesigns.Family.RedStack or NeoDesigns.Family.RedBoard or NeoDesigns.Family.RedBay or NeoDesigns.Family.RedOrbit or NeoDesigns.Family.RedBank:
                // One red: dark panels with a red frame.
                panel.CornerRadius = new CornerRadius(10); panel.Background = Palette.Brush(SeeThrough(Color.Parse("#0B0506")));
                panel.BorderBrush = Palette.Brush(BlackDraw.A(part, .55)); panel.BorderThickness = new Thickness(1.2);
                break;
            case NeoDesigns.Family.Spheres or NeoDesigns.Family.Bottles or NeoDesigns.Family.Loop or NeoDesigns.Family.Towers or NeoDesigns.Family.Rig:
            case NeoDesigns.Family.Hourglass or NeoDesigns.Family.WaterCool or NeoDesigns.Family.Drops or NeoDesigns.Family.Ice or NeoDesigns.Family.Porthole or NeoDesigns.Family.Waterfall:
            case NeoDesigns.Family.Orbs or NeoDesigns.Family.Tanks or NeoDesigns.Family.Cards or NeoDesigns.Family.ChromeBlob or NeoDesigns.Family.NeonCols or NeoDesigns.Family.AquaCube:
            case NeoDesigns.Family.LavaCols or NeoDesigns.Family.GlassRing or NeoDesigns.Family.HoloGrid or NeoDesigns.Family.Clay or NeoDesigns.Family.Batteries or NeoDesigns.Family.Chip:
            case NeoDesigns.Family.Aurora or NeoDesigns.Family.TubeRack or NeoDesigns.Family.PrismTube or NeoDesigns.Family.Manometer or NeoDesigns.Family.Flasks or NeoDesigns.Family.Condenser:
            case NeoDesigns.Family.Jelly or NeoDesigns.Family.Lying or NeoDesigns.Family.Syringes or NeoDesigns.Family.Organ or NeoDesigns.Family.Capillary or NeoDesigns.Family.Frosted:
            case NeoDesigns.Family.Maze or NeoDesigns.Family.Letters or NeoDesigns.Family.Helix or NeoDesigns.Family.Heart or NeoDesigns.Family.Atom or NeoDesigns.Family.Bamboo:
            case NeoDesigns.Family.Sun or NeoDesigns.Family.HexTube or NeoDesigns.Family.TubePost or NeoDesigns.Family.Chimes or NeoDesigns.Family.Drip or NeoDesigns.Family.Glitter:
            case NeoDesigns.Family.Infinity or NeoDesigns.Family.PulseLine or NeoDesigns.Family.Bricks or NeoDesigns.Family.Pipeline or NeoDesigns.Family.Distill or NeoDesigns.Family.Planet:
            case NeoDesigns.Family.CrystalP or NeoDesigns.Family.Pools or NeoDesigns.Family.Spiral or NeoDesigns.Family.Plasma or NeoDesigns.Family.Islands or NeoDesigns.Family.GlassCity:
            case NeoDesigns.Family.Gyro or NeoDesigns.Family.Marbles or NeoDesigns.Family.Turbine or NeoDesigns.Family.Tesseract or NeoDesigns.Family.Honey or NeoDesigns.Family.Terrain:
            case NeoDesigns.Family.FlaskChain or NeoDesigns.Family.OilWater or NeoDesigns.Family.Vortex or NeoDesigns.Family.Galileo or NeoDesigns.Family.Cradle or NeoDesigns.Family.WaterWheel:
            case NeoDesigns.Family.Champagne or NeoDesigns.Family.Cocktail or NeoDesigns.Family.Archimedes or NeoDesigns.Family.RetroThermo or NeoDesigns.Family.BellJar or NeoDesigns.Family.Soap:
            case NeoDesigns.Family.Fountain or NeoDesigns.Family.Ampoule or NeoDesigns.Family.EqTube or NeoDesigns.Family.RainCloud or NeoDesigns.Family.Galaxy or NeoDesigns.Family.Gears:
            case NeoDesigns.Family.WaveTank or NeoDesigns.Family.Rainbow or NeoDesigns.Family.Clepsydra or NeoDesigns.Family.PlasmaTube or NeoDesigns.Family.Centrifuge or NeoDesigns.Family.Pipette:
            case NeoDesigns.Family.Stalactite or NeoDesigns.Family.BubbleTea or NeoDesigns.Family.Hydro or NeoDesigns.Family.MoonJar or NeoDesigns.Family.Cryo or NeoDesigns.Family.Rocket:
            case NeoDesigns.Family.CylRack or NeoDesigns.Family.CylStaggered or NeoDesigns.Family.CylHorizontal or NeoDesigns.Family.CylDual or NeoDesigns.Family.CylCross:
            case NeoDesigns.Family.RxRings or NeoDesigns.Family.RxTwin or NeoDesigns.Family.RxArc or NeoDesigns.Family.RxSatellites or NeoDesigns.Family.RxColumn:
            case NeoDesigns.Family.CellVertical or NeoDesigns.Family.CellHorizontal or NeoDesigns.Family.CellDual or NeoDesigns.Family.CellPack or NeoDesigns.Family.CellRound:
            case NeoDesigns.Family.TachShift:
            case NeoDesigns.Family.LightBulbs or NeoDesigns.Family.LightNeon or NeoDesigns.Family.LightStrip:
            case NeoDesigns.Family.Liquid:
            case NeoDesigns.Family.GDome or NeoDesigns.Family.GPyramid or NeoDesigns.Family.GBlock or NeoDesigns.Family.GCapsule or NeoDesigns.Family.GDonut or NeoDesigns.Family.GGoblet:
            case NeoDesigns.Family.GBottle or NeoDesigns.Family.GBulb or NeoDesigns.Family.GVase or NeoDesigns.Family.GGem or NeoDesigns.Family.GHeart or NeoDesigns.Family.GMug:
            case NeoDesigns.Family.GLava or NeoDesigns.Family.GBundle or NeoDesigns.Family.GSlant or NeoDesigns.Family.GShelf or NeoDesigns.Family.GGiant or NeoDesigns.Family.GPortSpace:
            case NeoDesigns.Family.GPortLava or NeoDesigns.Family.GPortReef or NeoDesigns.Family.GPortStorm or NeoDesigns.Family.GFan or NeoDesigns.Family.GArch or NeoDesigns.Family.GStairs:
                // Dark glass: a faint light along the top edge.
                panel.CornerRadius = new CornerRadius(18); panel.Background = BlackDraw.V(SeeThrough(Color.Parse("#0E1218")), SeeThrough(Color.Parse("#06080B")));
                panel.BorderBrush = Palette.Brush(Color.Parse("#232A33"));
                break;
        }
    }
}
