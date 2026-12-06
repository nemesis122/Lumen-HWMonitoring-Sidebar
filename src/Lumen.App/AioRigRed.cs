using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// Isometric Rig Red (6.0): five scenes in the one red, each part as its isometric picture with a framed value tied to it by
/// a red line: Exploded Stack (processor, mainboard and graphics card pulled apart), Board Map (the parts on a red mainboard),
/// Hardware Bay (inside a red-lit case), Component Orbit (the parts around the mainboard) and Dual Bank (processor and
/// graphics as large banks). The pictures carry no numbers; every value is bound to its sensor. The panels below are the
/// usual ones. A colour chosen in Appearance replaces the red.
/// </summary>
public sealed partial class AioTile
{
    private static readonly Lazy<Bitmap> rigBoard = new(() => new Bitmap(AssetLoader.Open(new Uri("avares://Lumen/Assets/Aio/board_red.png"))));
    private static readonly Lazy<Bitmap> rigCase = new(() => new Bitmap(AssetLoader.Open(new Uri("avares://Lumen/Assets/Aio/case_red.png"))));

    private bool RigRed => Fam >= NeoDesigns.Family.RedStack && Fam <= NeoDesigns.Family.RedBank;

    /// <summary>A red isometric part (the plain picture once an own colour is chosen).</summary>
    private Image RigPart(string name, double w, double h)
    {
        bool own = Color.TryParse(slot?.Accent, out _) || skin != null && skin != RedSkin.Red;
        return Alive(new Image { Source = isometricParts[own ? name : name + "_red"].Value, Width = w, Height = h, Stretch = Stretch.Uniform, Tag = "graphic" }, name);
    }

    private void RigTop(List<(AioReading R, string Caption, string Art, int Colour)> items, HashSet<string> top)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        var red = NAcc(0);
        var cpu = items.FirstOrDefault(i => i.Art == "cpu"); var gpu = items.FirstOrDefault(i => i.Art == "gpu");
        var ram = items.FirstOrDefault(i => i.Art == "ram"); var ssd = items.FirstOrDefault(i => i.Art == "ssd");
        // Only the processor fan goes on top: picking "the first fan" would move another fan up when it is switched off.
        var fan = Rs("Cooling").FirstOrDefault(r => r.Label.Contains("CPU", StringComparison.OrdinalIgnoreCase));
        if (fan != null) top.Add(fan.Key);
        string fanName = fan == null ? "FAN" : fan.Label.Contains("fan", StringComparison.OrdinalIgnoreCase) ? fan.Label : fan.Label + " FAN";

        TextBlock Cap(string text, double size = 10.5)
        {
            var t = NText(text.ToUpperInvariant(), size, nInk, true); t.TextTrimming = TextTrimming.CharacterEllipsis; t.LetterSpacing = 1; return t;
        }
        TextBlock Val(AioReading r, double size)
        {
            var t = GValue(r, size);
            if (r.Group == "Cooling") { formats[t] = row => row.Number.HasValue ? Format.Number(row.Number) + " RPM" : "—"; t.Text = formats[t](r); }
            if (settings.ValueColor == null) t.Foreground = Palette.Brush(red);
            return t;
        }
        // A framed value: caption over the number, red frame.
        Border Box(AioReading? r, string caption, double width, double size = 22)
        {
            var b = new Border
            {
                Width = width, CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1.6), BorderBrush = Palette.Brush(red),
                Background = Palette.Brush(SeeThrough(Color.Parse("#0B0506"))), Padding = new Thickness(8, 4, 8, 5),
                BoxShadow = new BoxShadows(new BoxShadow { Blur = 12, Color = BlackDraw.A(red, .35) })
            };
            b.Child = r == null ? Cap(caption) : Stack(0, Cap(caption), FitLeft(Val(r, size)));
            return b;
        }
        // A scene: pictures, lines and boxes on a fixed 330-wide canvas, scaled to the card.
        Control Scene(double height, Action<Canvas> fill)
        {
            var canvas = new Canvas { Width = 330, Height = height };
            fill(canvas);
            return new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.Both, MaxHeight = height * 1.4 * g, Child = canvas };
        }
        void At(Canvas c, Control child, double x, double y) { Canvas.SetLeft(child, x); Canvas.SetTop(child, y); c.Children.Add(child); }
        void Wire(Canvas c, bool dashed, params Point[] points)
        {
            var line = new Polyline { Points = points.ToList(), Stroke = Palette.Brush(red), StrokeThickness = 1.5, StrokeJoin = PenLineJoin.Round, Tag = "graphic" };
            if (dashed) line.StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 3, 3 };
            c.Children.Add(line);
            foreach (var p in new[] { points[0], points[^1] })
            {
                var dot = new Ellipse { Width = 6, Height = 6, Fill = Palette.Brush(red), Tag = "graphic" }; At(c, dot, p.X - 3, p.Y - 3);
            }
        }
        string Name((AioReading R, string Caption, string Art, int Colour) i, string fallback) => i.R == null ? fallback : i.Art == "ssd" ? "SSD" : i.Caption;
        Control Tile(AioReading? r, string art, string caption)
        {
            if (r == null) return new Border();
            var row = Ui.Columns("Auto,*", RigPart(art, 46 * g, 34 * g), Stack(0, Cap(caption, 11), FitLeft(Val(r, 22)))); row.ColumnSpacing = 8;
            ((Control)row.Children[0]).VerticalAlignment = VerticalAlignment.Center;
            return new Border
            {
                CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1.4), BorderBrush = Palette.Brush(BlackDraw.A(red, .8)),
                Background = Palette.Brush(SeeThrough(Color.Parse("#0B0506"))), Padding = new Thickness(8, 6), Child = row
            };
        }
        Control? SmallTiles(params (AioReading? R, string Art, string Caption)[] tiles)
        {
            var shown = tiles.Where(t => t.R != null).Select(t => Tile(t.R, t.Art, t.Caption)).ToArray();
            return shown.Length == 0 ? null : NGrid(shown, Math.Min(2, shown.Length), 8);
        }

        var body = Stack(10);
        switch (Fam)
        {
            case NeoDesigns.Family.RedStack:
                body.Children.Add(Scene(392, c =>
                {
                    At(c, RigPart("cpu", 130, 98), 96, 30);
                    var board = new Image { Source = rigBoard.Value, Width = 236, Height = 137, Stretch = Stretch.Uniform, Tag = "graphic" }; At(c, board, 48, 138);
                    At(c, RigPart("gpu", 170, 120), 86, 268);
                    Wire(c, true, new Point(161, 120), new Point(161, 160)); Wire(c, true, new Point(161, 262), new Point(161, 292));
                    foreach (var (label, y) in new[] { ("CPU", 70.0), ("MB", 198.0), ("GPU", 318.0) }) At(c, Cap(label, 12), 8, y);
                    if (cpu.R != null) { At(c, Box(cpu.R, "CPU", 92, 24), 236, 6); Wire(c, false, new Point(212, 62), new Point(236, 40)); }
                    if (gpu.R != null) { At(c, Box(gpu.R, Name(gpu, "GPU"), 92, 24), 236, 330); Wire(c, false, new Point(236, 352), new Point(214, 336)); }
                }));
                if (SmallTiles((ram.R, "ram", "RAM"), (ssd.R, "ssd", Name(ssd, "SSD"))) is { } t1) body.Children.Add(t1);
                if (fan != null) body.Children.Add(Tile(fan, "fan0", fanName));
                break;
            case NeoDesigns.Family.RedBoard:
                body.Children.Add(Scene(330, c =>
                {
                    var board = new Image { Source = rigBoard.Value, Width = 330, Height = 191, Stretch = Stretch.Uniform, Tag = "graphic" }; At(c, board, 0, 70);
                    if (cpu.R != null) { At(c, Box(cpu.R, "CPU", 84), 30, 0); Wire(c, false, new Point(72, 52), new Point(112, 139)); }
                    if (ram.R != null) { At(c, Box(ram.R, "RAM", 84), 236, 0); Wire(c, false, new Point(278, 52), new Point(170, 112)); }
                    if (gpu.R != null) { At(c, Box(gpu.R, Name(gpu, "GPU"), 92), 10, 270); Wire(c, false, new Point(56, 270), new Point(148, 196)); }
                    if (ssd.R != null) { At(c, Box(ssd.R, Name(ssd, "SSD"), 84), 240, 270); Wire(c, false, new Point(282, 270), new Point(236, 172)); }
                }));
                if (fan != null) body.Children.Add(Tile(fan, "fan0", fanName));
                break;
            case NeoDesigns.Family.RedBay:
                body.Children.Add(Scene(392, c =>
                {
                    var bay = new Image { Source = rigCase.Value, Width = 168, Height = 370, Stretch = Stretch.Uniform, Tag = "graphic" }; At(c, bay, 81, 12);
                    if (cpu.R != null) { At(c, Box(cpu.R, "CPU", 80), 0, 30); Wire(c, false, new Point(80, 62), new Point(172, 152)); }
                    if (ram.R != null) { At(c, Box(ram.R, "RAM", 80), 250, 30); Wire(c, false, new Point(250, 62), new Point(207, 150)); }
                    if (gpu.R != null) { At(c, Box(gpu.R, Name(gpu, "GPU"), 80), 0, 210); Wire(c, false, new Point(80, 240), new Point(170, 222)); }
                    if (fan != null) { At(c, Box(fan, fanName, 94, 16), 236, 210); Wire(c, false, new Point(250, 240), new Point(236, 120)); }
                    if (ssd.R != null) { At(c, Box(ssd.R, Name(ssd, "SSD"), 84), 123, 322); Wire(c, false, new Point(165, 322), new Point(190, 284)); }
                }));
                break;
            case NeoDesigns.Family.RedOrbit:
                body.Children.Add(Scene(350, c =>
                {
                    var board = new Image { Source = rigBoard.Value, Width = 150, Height = 87, Stretch = Stretch.Uniform, Tag = "graphic" }; At(c, board, 90, 150);
                    var hub = new Point(165, 193);
                    void Spoke(Point p) => Wire(c, false, hub, p);
                    if (cpu.R != null) { At(c, RigPart("cpu", 70, 52), 130, 58); Spoke(new Point(165, 108)); At(c, Box(cpu.R, "CPU", 76, 19), 127, 0); }
                    if (ram.R != null) { At(c, RigPart("ram", 70, 52), 10, 104); Spoke(new Point(70, 140)); At(c, Box(ram.R, "RAM", 76, 19), 8, 50); }
                    if (gpu.R != null) { At(c, RigPart("gpu", 76, 58), 246, 100); Spoke(new Point(256, 140)); At(c, Box(gpu.R, Name(gpu, "GPU"), 76, 19), 246, 46); }
                    if (ssd.R != null) { At(c, RigPart("ssd", 70, 46), 14, 240); Spoke(new Point(70, 250)); At(c, Box(ssd.R, Name(ssd, "SSD"), 76, 19), 8, 292); }
                    if (fan != null) { At(c, RigPart("fan0", 62, 56), 254, 232); Spoke(new Point(262, 250)); At(c, Box(fan, fanName, 88, 16), 238, 292); }
                }));
                break;
            default: // RedBank
            {
                Control Bank(string title, AioReading? r, string art, string caption)
                {
                    if (r == null) return new Border();
                    var stat = new ArtSegmentStat(red) { Height = 9 }; stat.Set(r.Fraction); watchers.Add((r.Key, row => stat.Set(row?.Fraction)));
                    var text = Stack(4, Cap(caption, 15), FitLeft(Val(r, 40)), stat); text.VerticalAlignment = VerticalAlignment.Center;
                    var row = Ui.Columns("Auto,*", RigPart(art, 128 * g, 96 * g), text); row.ColumnSpacing = 10;
                    var tab = new Border { Background = Palette.Brush(BlackDraw.A(red, .22)), CornerRadius = new CornerRadius(6, 6, 6, 0), Padding = new Thickness(10, 3), HorizontalAlignment = HorizontalAlignment.Left, Child = Cap(title, 12) };
                    return new Border
                    {
                        CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(1.6), BorderBrush = Palette.Brush(red),
                        Background = Palette.Brush(SeeThrough(Color.Parse("#0B0506"))), Padding = new Thickness(10, 0, 10, 12),
                        Child = Stack(8, tab, row)
                    };
                }
                Control Link() => new Border { Height = 12, Child = Ui.Columns("*,*", new Border { Width = 2, Background = Palette.Brush(red), HorizontalAlignment = HorizontalAlignment.Center }, new Border { Width = 2, Background = Palette.Brush(red), HorizontalAlignment = HorizontalAlignment.Center }), Tag = "graphic" };
                body.Spacing = 0;
                body.Children.Add(Bank("CPU BANK", cpu.R, "cpu", "CPU"));
                if (SmallTiles((ram.R, "ram", "RAM"), (ssd.R, "ssd", Name(ssd, "SSD"))) is { } t5) { body.Children.Add(Link()); body.Children.Add(t5); }
                body.Children.Add(Link());
                body.Children.Add(Bank("GPU BANK", gpu.R, "gpu", Name(gpu, "GPU")));
                if (fan != null) { body.Children.Add(new Border { Height = 10 }); body.Children.Add(Tile(fan, "fan0", fanName)); }
                break;
            }
        }
        // Further parts (a second graphics card, the integrated graphics, more drives) as small tiles below the scene.
        var main = new[] { cpu, gpu, ram, ssd }.Where(i => i.R != null).Select(i => i.R.Key).ToHashSet();
        var more = items.Where(i => !main.Contains(i.R.Key)).Select(i => ((AioReading?)i.R, i.Art, i.Caption)).ToArray();
        if (more.Length > 0 && SmallTiles(more) is { } extra) { body.Children.Add(new Border { Height = 8 }); body.Children.Add(extra); }
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 4), Child = body });
    }
}
