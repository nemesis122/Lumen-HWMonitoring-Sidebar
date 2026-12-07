using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the six animated glass designs chosen from the drafts (Hourglass, Water Cooling, Glass Drops, Ice Cubes, Porthole,
/// Waterfall). Their top is built here; the part panels below (cores, memory, drives, network …) come from the dashboard
/// skeleton like in every glass design. Every number is a value bound to its sensor.
/// </summary>
public sealed partial class AioTile
{
    /// <summary>Hourglass, Glass Drops and Porthole: processor and graphics in a large vessel, every other part in a small one.</summary>
    private void GlassVessels(List<(AioReading R, string Caption, string Art, int Colour)> items, List<(AioReading R, string Caption, string Art, int Colour)> large,
        Func<string, Color, double, double, TextBlock> caption, Func<Control, Control> centred)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        Control Vessel((AioReading R, string Caption, string Art, int Colour) i, int k, bool big)
        {
            var colour = NAcc(i.Colour);
            double w, h;
            ArtMotion art;
            switch (Fam)
            {
                case NeoDesigns.Family.Hourglass: (w, h) = big ? (96, 160) : (58, 98); art = new ArtHourglass(colour, k); break;
                case NeoDesigns.Family.Porthole: (w, h) = big ? (132, 132) : (78, 78); art = new ArtPorthole(colour, k); break;
                default: (w, h) = big ? (104, 140) : (62, 84); art = new ArtGlassDrop(colour, k); break;
            }
            art.Width = w * g; art.Height = h * g; art.HorizontalAlignment = HorizontalAlignment.Center;
            art.Set(i.R.Fraction); Busy(i, a => art.Activity = a); watchers.Add((i.R.Key, row => art.Set(row?.Fraction)));
            var holder = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = h * g, Child = art, Tag = "graphic" };
            return Stack(3, holder, centred(Fit(GValue(i.R, big ? 26 : 18))), centred(caption(i.Caption, colour, 10, 1.4)));
        }
        var body = Stack(10);
        if (large.Count > 0) body.Children.Add(NGrid(large.Select((i, k) => Vessel(i, k, true)).ToArray(), large.Count, 8));
        var small = items.Where(i => !large.Contains(i)).Select((i, k) => Vessel(i, k + 2, false)).ToArray();
        if (small.Length > 0) body.Children.Add(NGrid(small, Balanced(small.Length), 6));
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = body });
    }

    /// <summary>The colour of a temperature: icy below 45 °C, amber below 70 °C, red above; other readings keep their colour.</summary>
    private static Color IceColour(double? celsius, Color other) => celsius switch
    {
        null => other,
        < 45 => Color.Parse("#7FE3FF"),
        < 70 => Color.Parse("#FFC247"),
        _ => Color.Parse("#FF6A45")
    };

    /// <summary>Ice Cubes: one cube per part; the warmer, the more it melts; the value takes the colour of the temperature.</summary>
    private void IceCubes(List<(AioReading R, string Caption, string Art, int Colour)> items, List<(AioReading R, string Caption, string Art, int Colour)> large,
        Func<string, Color, double, double, TextBlock> caption, Func<Control, Control> centred)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        Control Cube((AioReading R, string Caption, string Art, int Colour) i, int k, bool big)
        {
            var accent = NAcc(i.Colour);
            var cube = new ArtIceCube(accent, k) { Width = (big ? 110 : 70) * g, Height = (big ? 104 : 66) * g, HorizontalAlignment = HorizontalAlignment.Center };
            cube.Set(i.R.Fraction); Busy(i, a => cube.Activity = a); watchers.Add((i.R.Key, row => cube.Set(row?.Fraction)));
            var holder = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = (big ? 104 : 66) * g, Child = cube, Tag = "graphic" };
            var value = GValue(i.R, big ? 26 : 18);
            void Tint(AioReading? row) => value.Foreground = Palette.Brush(IceColour(Celsius(row), nInk));
            Tint(i.R); watchers.Add((i.R.Key, Tint));
            return Stack(3, holder, centred(Fit(value)), centred(caption(i.Caption, accent, 10, 1.4)));
        }
        var body = Stack(10);
        if (large.Count > 0) body.Children.Add(NGrid(large.Select((i, k) => Cube(i, k, true)).ToArray(), large.Count, 8));
        var small = items.Where(i => !large.Contains(i)).Select((i, k) => Cube(i, k + 2, false)).ToArray();
        if (small.Length > 0) body.Children.Add(NGrid(small, Balanced(small.Length), 6));
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = body });
    }

    /// <summary>Water Cooling: the reservoir with its pump on the left, a hose with running coolant, the processor and
    /// graphics blocks with their values on the right and the pump's speed below them; every other part in a small box below.</summary>
    private void WaterCooling(List<(AioReading R, string Caption, string Art, int Colour)> items, List<(AioReading R, string Caption, string Art, int Colour)> large,
        HashSet<string> top, Func<string, Color, double, double, TextBlock> caption, Func<Control, Control> centred)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1, height = 190 * g;
        var coolant = NAcc(0);
        var reservoir = new ArtReservoir(coolant, 1) { Width = 62 * g, Height = height };
        var hose = new ArtFlowHose(coolant, 2) { Width = 14 * g, Height = height };
        var pumpRow = Rs("Cooling").FirstOrDefault(r => r.Label.Contains("Pump", StringComparison.OrdinalIgnoreCase));
        void Pump(AioReading? row)
        {
            double a = row?.Number is double rpm && rpm > 0 ? Math.Clamp(rpm / 4000, .15, 1) : .45;
            reservoir.Activity = a; hose.Activity = a;
        }
        Pump(pumpRow); if (pumpRow != null) watchers.Add((pumpRow.Key, Pump));
        var level = large.Select(i => i.R).FirstOrDefault() ?? items.Select(i => i.R).FirstOrDefault();
        if (level != null) { reservoir.Set(level.Fraction); watchers.Add((level.Key, row => reservoir.Set(row?.Fraction))); }
        Control Block((AioReading R, string Caption, string Art, int Colour) i)
        {
            var colour = NAcc(i.Colour);
            return new Border
            {
                CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(1.2), BorderBrush = Palette.Brush(BlackDraw.A(coolant, .7)),
                Background = Palette.Brush(SeeThrough(Color.Parse("#0F1A22"))), Padding = new Thickness(8, 6),
                Child = Stack(0, centred(Fit(GValue(i.R, 28))), centred(caption(i.Caption + " BLOCK", colour, 9.5, 1.4)))
            };
        }
        var blocks = Stack(10);
        foreach (var i in large) blocks.Children.Add(Block(i));
        if (pumpRow != null)
        {
            top.Add(pumpRow.Key);
            blocks.Children.Add(Stack(0, centred(Fit(GValue(pumpRow, 18))), centred(caption("PUMP", nLabel, 9.5, 1.6))));
        }
        blocks.VerticalAlignment = VerticalAlignment.Center;
        var scene = Ui.Columns("Auto,Auto,*", new Border { Child = reservoir, Tag = "graphic" }, new Border { Child = hose, Tag = "graphic" }, blocks);
        scene.ColumnSpacing = 10;
        var body = Stack(10, scene);
        var rest = items.Where(i => !large.Contains(i)).Select((i, k) =>
        {
            var colour = NAcc(i.Colour);
            var tube = new ArtFlowHose(colour, k + 3) { Width = 10 * g, Height = 34 * g }; tube.Activity = .3 + .6 * (i.R.Fraction ?? .3);
            watchers.Add((i.R.Key, row => tube.Activity = .3 + .6 * (row?.Fraction ?? .3)));
            var text = Stack(0, FitLeft(GValue(i.R, 17)), caption(i.Caption, colour, 9.5, 1.3)); text.VerticalAlignment = VerticalAlignment.Center;
            var row = Ui.Columns("Auto,*", new Border { Child = tube, Tag = "graphic" }, text); row.ColumnSpacing = 8;
            return (Control)new Border
            {
                CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(1), BorderBrush = Palette.Brush(BlackDraw.A(colour, .45)),
                Background = Palette.Brush(SeeThrough(Color.Parse("#0E1116"))), Padding = new Thickness(8, 6), Child = row
            };
        }).ToArray();
        if (rest.Length > 0) body.Children.Add(NGrid(rest, Math.Min(2, rest.Length), 6));
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = body });
    }

    /// <summary>How much a network rate moves the waterfall (0..1): 1 kB/s gives little, 100 MB/s a full fall.</summary>
    private static double Flow(AioReading? row) => row?.Number is double n && n > 0 ? Math.Clamp((Math.Log10(n) - 2) / 6, .08, 1) : .08;

    /// <summary>Waterfall: download and upload above the ledges, the water falls into the pool (harder with more traffic);
    /// every other part in a lying glass tube below.</summary>
    private void Waterfall(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top,
        Func<string, Color, double, double, TextBlock> caption, Func<Control, Control> centred)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        var net = Rs("Network");
        var down = net.FirstOrDefault(r => r.Key.EndsWith(".down")); var up = net.FirstOrDefault(r => r.Key.EndsWith(".up"));
        var fall = new ArtWaterfall(NAcc(0), 3) { Height = 140 * g, Tag = "graphic" };
        void Rate(AioReading? row) { double f = Flow(row); fall.Activity = f; fall.Set(f); }
        Rate(down); if (down != null) watchers.Add((down.Key, Rate));
        // Download and upload stand above the fall, at the two ledges, so no number lies over the water.
        var rates = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*"), ColumnSpacing = 12 };
        Control Side(AioReading r, string text, bool left)
        {
            top.Add(r.Key);
            var value = GValue(r, 20);
            var label = caption(text, nLabel, 9.5, 1.6); label.HorizontalAlignment = left ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            return Stack(0, left ? FitLeft(value) : FitRight(value), label);
        }
        if (down != null) rates.Children.Add(Side(down, "↓ DL", true));
        if (up != null) { var u = Side(up, "↑ UP", false); Grid.SetColumn(u, 1); rates.Children.Add(u); }
        var body = Stack(10, Stack(2, rates, fall));
        var tubes = items.Select((i, k) =>
        {
            var colour = NAcc(i.Colour);
            var tube = new ArtWaveTube(colour, k) { Height = 22 * g, VerticalAlignment = VerticalAlignment.Center, Tag = "graphic" };
            tube.Set(i.R.Fraction); Busy(i, a => tube.Activity = a); watchers.Add((i.R.Key, row => tube.Set(row?.Fraction)));
            var label = caption(i.Caption, colour, 9.5, 1.3); label.VerticalAlignment = VerticalAlignment.Center; label.Width = 44;
            var value = FitRight(GValue(i.R, 17)); value.VerticalAlignment = VerticalAlignment.Center; value.Width = 74;
            var row = Ui.Columns("Auto,*,Auto", label, tube, value); row.ColumnSpacing = 8;
            return (Control)row;
        }).ToArray();
        body.Children.Add(Stack(8, tubes));
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = body });
    }
}
