using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// 6.1.0: the layout of the full-screen designs of 6.1.0 (the twenty animated ones and Prism Gold): every value the same
/// size. Each part is one card with the design's own drawing beside its values (the tube, the bottle, the gauge), every
/// value under its caption in one size; no value is large while others are tiny. History charts are left out for it.
/// </summary>
public sealed partial class AioTile
{
    /// <summary>The size of every value of these designs (enlarged with the scene on a large screen).</summary>
    private const double EvenSize = 30;

    private Control EvenCell(AioReading r, string? caption = null, TextBlock? value = null)
    {
        var label = NText((caption ?? RefLabel(r)).ToUpperInvariant(), 12, nLabel); label.LetterSpacing = 1.2; label.TextTrimming = TextTrimming.CharacterEllipsis;
        var text = value ?? GValue(r, EvenSize); text.TextWrapping = TextWrapping.NoWrap;
        return Stack(0, label, FitLeft(text));
    }

    /// <summary>The design's drawing for one part and where it sits: beside the values (a width) or as a bar under the title (width 0).</summary>
    private (Control? Art, double Width) EvenArt(DeskItem it, int k)
    {
        ArtMotion Move(ArtMotion art, Action<bool>? warn = null) { DeskMove(art, it, warn); return art; }
        switch (designStyle)
        {
            case WidgetStyle.AioDesk6GlassWall: return (Move(new ArtGlassTube(it.Colour, k) { Width = 60, Height = 300 }), 46);
            case WidgetStyle.AioDesk6LabBench: return (Move(new ArtPotionBottle(it.Colour, k, k) { Width = 120, Height = 220 }), 78);
            case WidgetStyle.AioDesk6CylFactory: { var a = new ArtGlassCylinder(it.Colour, k) { Width = 130, Height = 300 }; return (Move(a), 66); }
            case WidgetStyle.AioDesk6EnergyGrid: { var a = new ArtBattery(it.Colour, k) { Width = 120, Height = 300 }; return (Move(a), 62); }
            case WidgetStyle.AioDesk6Aquarium: { var a = new ArtAquariumTank(it.Colour, k) { Width = 150, Height = 300 }; return (Move(a), 72); }
            case WidgetStyle.AioDesk6Crystal: { var a = new ArtCrystal(it.Colour, k) { Width = 150, Height = 300 }; return (Move(a, w => a.Warn = w), 70); }
            case WidgetStyle.AioDesk6HoloArena: return (Move(new ArtHoloPad(it.Colour, k) { Width = 160, Height = 200 }), 84);
            case WidgetStyle.AioDesk6Cockpit: return (Move(new ArtCockpitGauge(Color.Parse("#FF3B3B"), k) { Width = 300, Height = 300 }), 88);
            case WidgetStyle.AioDesk6Chrome: return (Move(new ArtChromeBezel(it.Colour, k + 1) { Width = 260, Height = 260 }), 88);
            case WidgetStyle.AioDesk6LavaLounge:
            {
                var lamp = new ArtLavaLamp(k * 7 + 3) { Width = 60, Height = 220 };
                lamp.Set(it.R.Fraction, Celsius(it.R)); watchers.Add((it.R.Key, row => lamp.Set(row?.Fraction, Celsius(row))));
                return (lamp, 50);
            }
            case WidgetStyle.AioDesk6NeonCity: { var a = new ArtNeonBar(it.Colour, k) { Height = 12 }; return (Move(a, w => a.Warn = w), 0); }
            case WidgetStyle.AioDesk6LedRack: { var a = new ArtLedStrip(it.Colour, k) { Height = 20, Count = 30, Rainbow = false }; return (Move(a, w => a.Warn = w), 0); }
            case WidgetStyle.AioDesk6RaceTower:
            case WidgetStyle.AioDesk6Mission:
            case WidgetStyle.AioDesk6Synthwave:
            case WidgetStyle.AioDesk6Nixie:
            case WidgetStyle.AioDesk6ReactorHall:
            case WidgetStyle.AioDesk6Solar: { var a = new ArtClearBar(it.Colour, k) { Height = 12 }; return (Move(a, w => a.Warn = w), 0); }
            default: return (DeskArt(it.Art), 88);   // Prism Gold, Red Command, Circuit: the picture of the part
        }
    }

    /// <summary>One part: the drawing, the title with the model, and every value of the part in one size.</summary>
    private Control EvenCard(string title, Color colour, string model, DeskItem? item, int k, IEnumerable<Control> cells, int columns = 2, double least = 150)
    {
        var name = DeskTitle(title, colour);
        Control head = name;
        if (DeskModel(model) is { } m)
        {
            // The model under the title, on two lines when it is long (a long model beside the title was cut, 6.1.0 audit).
            m.MaxLines = 2; m.TextWrapping = TextWrapping.Wrap; head = Stack(0, name, m);
        }
        var values = DeskCols(columns, least, cells); values.VerticalAlignment = VerticalAlignment.Center;
        var body = new Grid { RowDefinitions = new RowDefinitions("Auto,Auto,*"), RowSpacing = 8 };
        body.Children.Add(head);
        Grid.SetRow(values, 2); body.Children.Add(values);
        Control inside = body;
        if (item != null)
        {
            var (art, width) = EvenArt(item, k);
            if (art != null && width <= 0) { Grid.SetRow(art, 1); body.Children.Add(art); }
            else if (art != null)
            {
                var holder = new Border { Width = width, Child = new DeskElastic { Min = 60, Child = new Viewbox { Stretch = Stretch.Uniform, Child = art } } };
                var row = Ui.Columns("Auto,*", holder, body); row.ColumnSpacing = 16; inside = row;
            }
        }
        return DeskCard(inside, new Thickness(18, 12, 18, 12));
    }

    private (DeskGrid[] Wide, DeskGrid[] Tall) DeskEven(HashSet<string> top, List<DeskItem> items)
    {
        int seed = 0;
        void Use(IEnumerable<AioReading> rows) { foreach (var r in rows) top.Add(r.Key); }
        DeskItem? ItemOf(AioReading? main) => main == null ? null : items.FirstOrDefault(i => i.R == main);

        // Processor
        var cpu = Rs("CPU");
        if (cpu.Length > 0)
        {
            var main = R("temp") ?? R("load") ?? cpu[0];
            var rows = new[] { main }.Concat(Ordered(cpu.Where(r => r != main))).ToList(); Use(rows);
            deskParts["cpu"] = EvenCard("CPU", NAcc(0), PartModel(WidgetKind.Cpu, 0, snapshot.Cpu?.Name ?? ""), ItemOf(main), seed++, rows.Select(r => EvenCell(r)));
        }
        // Graphics cards
        var cards = new List<Control>(); int index = 0;
        foreach (var gpu in Rs("GPU").GroupBy(r => r.Device))
        {
            var all = gpu.ToArray();
            var main = all.FirstOrDefault(r => r.Key.EndsWith(".temp")) ?? all.FirstOrDefault(r => r.Key.EndsWith(".load")) ?? all[0];
            var rows = new[] { main }.Concat(Ordered(all.Where(r => r != main))).ToList(); Use(rows);
            var info = snapshot.Gpus.FirstOrDefault(g => g.Id == gpu.Key);
            cards.Add(EvenCard(GpuTitle(gpu.Key, index, true), NAcc(1), PartModel(WidgetKind.Gpu, index, info?.Name ?? ""), ItemOf(main), seed++, rows.Select(r => EvenCell(r))));
            index++;
        }
        if (cards.Count == 1) deskParts["gpu"] = cards[0];
        else if (cards.Count > 1) { var flow = new DeskFlow { Vertical = true, Gap = 12 }; flow.Children.AddRange(cards); deskParts["gpu"] = flow; }

        DeskCores(top);

        // Memory
        var ram = R("ram", "System");
        var more = Rs("System").Where(r => r.Key.StartsWith("aio.system.ram.") && !AioReadings.IsGraphKey(r.Key)).ToArray();
        if (ram != null || more.Length > 0)
        {
            var cells = new List<Control>();
            if (ram != null)
            {
                top.Add(ram.Key);
                cells.Add(EvenCell(ram, L.T("Used")));
                string InUse(AioReading row) { var text = Amount(row); int cut = text.IndexOf(" / "); return cut < 0 ? text : text[..cut] + " GB"; }
                var amount = NText(InUse(ram), EvenSize, nInk, true, true); amount.FontFamily = nBigFont; formats[amount] = InUse; AddField(ram.Key, amount);
                cells.Add(EvenCell(ram, L.T("Memory"), amount));
            }
            Use(more); cells.AddRange(more.Select(r => EvenCell(r)));
            deskParts["ram"] = EvenCard("RAM", NAcc(2), "", ItemOf(ram), seed++, cells, 2, 110);
        }

        // Drives, one card each
        var drives = PartDrives();
        if (drives.Length > 0)
        {
            var flow = new DeskFlow { MinItem = 300, Gap = 14 };
            foreach (var d in drives)
            {
                var used = d.Rows.FirstOrDefault(r => r.Key.EndsWith(".used"));
                var rows = new List<AioReading>();
                if (d.Temp != null) rows.Add(d.Temp);
                if (used != null) rows.Add(used);
                rows.AddRange(d.Rows.Where(r => !rows.Contains(r)));
                if (rows.Count == 0) continue;
                Use(rows);
                var item = ItemOf(d.Temp) ?? new DeskItem(rows[0], AioReadings.DriveName(snapshot, d.Id), "ssd", NAcc(3), DriveModel(d.Id), "drive");
                flow.Children.Add(EvenCard(AioReadings.DriveName(snapshot, d.Id), NAcc(3), DriveModel(d.Id), item, seed++, rows.Select(r => EvenCell(r, r == d.Temp ? L.T("Temp") : null)), 2, 110));
            }
            if (flow.Children.Count > 0) deskParts["drives"] = flow;
        }

        // Network
        var net = Rs("Network");
        if (net.Length > 0)
        {
            var down = net.FirstOrDefault(r => r.Key.EndsWith(".down")); var up = net.FirstOrDefault(r => r.Key.EndsWith(".up")); var link = net.FirstOrDefault(r => r.Key.EndsWith(".link"));
            var cells = new List<Control>();
            if (down != null) cells.Add(EvenCell(down, "↓ DL"));
            if (up != null) cells.Add(EvenCell(up, "↑ UP"));
            if (link != null) cells.Add(EvenCell(link, "LINK"));
            cells.AddRange(net.Where(r => r != down && r != up && r != link).Select(r => EvenCell(r)));
            Use(net);
            var first = down ?? up ?? net[0];
            deskParts["net"] = EvenCard(L.T("Network"), NAcc(0), "", new DeskItem(first, "NET", "router", NAcc(0), "", "net"), seed++, cells);
        }

        // Fans
        var fans = Rs("Cooling");
        if (fans.Length > 0)
        {
            var cells = fans.Select(f =>
            {
                var value = GValue(f, EvenSize); formats[value] = row => row.Number.HasValue ? Format.Number(row.Number) : "—"; value.Text = formats[value](f);
                return EvenCell(f, Naming.Short(Translate(L.T(f.Label))), value);
            }).ToList();
            Use(fans);
            deskParts["fans"] = EvenCard(L.T("Fans") + " · rpm", nInk, "", null, 0, cells, 6, 120);
        }

        // Power supply
        var rails = Rs("Rails");
        if (rails.Length > 0) { Use(rails); deskParts["psu"] = EvenCard(L.T("PSU"), NAcc(1), "", null, 0, rails.Select(r => EvenCell(r)), 2, 120); }

        // The designs with one scene for all parts keep it beside the cards.
        bool scene = false; var load = R("load");
        if (designStyle == WidgetStyle.AioDesk6ReactorHall && items.Count > 0)
        {
            var reactor = new ArtReactor(NAcc(0), 2) { Width = 400, Height = 400, Thickness = .06, Spacing = .035, Core = items[0].Colour, CoreSize = .14 };
            foreach (var it in items.Take(9))
            {
                int ring = reactor.Add(it.Colour); bool hot = it.Kind is "cpu" or "gpu";
                void Read(AioReading? row) { reactor.Set(ring, row?.Fraction); if (hot) reactor.Warn(ring, Celsius(row) >= 90); }
                Read(it.R); watchers.Add((it.R.Key, Read));
            }
            if (load != null) { reactor.Activity = load.Fraction.GetValueOrDefault(); watchers.Add((load.Key, row => reactor.Activity = (row?.Fraction).GetValueOrDefault())); }
            deskParts["scene"] = new DeskElastic { Min = 160, Child = new Viewbox { Stretch = Stretch.Uniform, Child = reactor } }; scene = true;
        }
        if (designStyle == WidgetStyle.AioDesk6Solar && items.Count > 0)
        {
            var sun = new ArtSolar(Color.Parse("#FFC233")) { Width = 520, Height = 360 };
            foreach (var it in items.Take(8))
            {
                int k = sun.Add(it.Colour); sun.Set(k, it.R.Fraction);
                watchers.Add((it.R.Key, row => sun.Set(k, row?.Fraction)));
            }
            if (load != null) { sun.Activity = load.Fraction.GetValueOrDefault(); watchers.Add((load.Key, row => sun.Activity = (row?.Fraction).GetValueOrDefault())); }
            deskParts["scene"] = new DeskElastic { Min = 160, Child = new Viewbox { Stretch = Stretch.Uniform, Child = sun } }; scene = true;
        }
        // A moving backdrop (the skyline, the circuit board) follows the processor load.
        if (deskBackdrop is ArtMotion back && load != null)
        {
            back.Activity = load.Fraction.GetValueOrDefault();
            watchers.Add((load.Key, row => back.Activity = (row?.Fraction).GetValueOrDefault()));
        }

        const string twelve = "1 1 1 1 1 1 1 1 1 1 1 1";
        string Span(params (string Area, int Columns)[] parts) => string.Join(" ", parts.SelectMany(p => Enumerable.Repeat(p.Area, p.Columns)));
        string firstRow = scene ? Span(("scene", 3), ("cpu", 3), ("gpu", 3), ("cores", 3)) : Span(("cpu", 4), ("gpu", 5), ("cores", 3));
        var wide = new[]
        {
            DeskGrid.Of(twelve, "1.5 1 1 0", firstRow, Span(("drives", 8), ("ram", 4)), Span(("net", 4), ("fans", 5), ("psu", 3)), Span(("more", 12))),
            DeskGrid.Of(twelve, "1.3 .9 .9 .7 0", firstRow, Span(("ram", 4), ("net", 8)), Span(("drives", 12)), Span(("fans", 8), ("psu", 4)), Span(("more", 12))),
        };
        var tall = new[]
        {
            scene ? DeskGrid.Of("1 1", "1 1.2 1 .8 1 .7 .6 0", "scene scene", "cpu gpu", "cores cores", "ram net", "drives drives", "fans fans", "psu psu", "more more")
                  : DeskGrid.Of("1 1", "1.2 1 .8 1 .7 .6 0", "cpu gpu", "cores cores", "ram net", "drives drives", "fans fans", "psu psu", "more more")
        };
        return (wide, tall);
    }
}
