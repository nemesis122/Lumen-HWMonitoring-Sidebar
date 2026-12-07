using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the twenty-four designs chosen from the drafts 145–168. Like AIO Glass Cylinders the value lies inside the
/// drawing: glass vessels of many shapes, lava lamps and portholes (processor and graphics large, the others small), and
/// arrangements of glass tubes (a bundle of the cores, slanted, on a shelf, one giant tube, a fan, an arch and stairs).
/// </summary>
public sealed partial class AioTile
{
    private ArtTubeBundle? tubeBundle;

    private void ShapeDesigns(List<(AioReading R, string Caption, string Art, int Colour)> items, List<(AioReading R, string Caption, string Art, int Colour)> large,
        Func<string, Color, double, double, TextBlock> caption)
    {
        double g = TopG;
        Control Centred(Control c) { c.HorizontalAlignment = HorizontalAlignment.Center; return c; }
        T Bind<T>((AioReading R, string Caption, string Art, int Colour) i, T art) where T : ArtMotion
        {
            art.Set(i.R.Fraction); Busy(i, a => art.Activity = a); watchers.Add((i.R.Key, row => art.Set(row?.Fraction)));
            return art;
        }
        // The drawing with the part's name and value lying inside it, at <paramref name="top"/> of its height.
        Control Inside((AioReading R, string Caption, string Art, int Colour) i, ArtMotion art, double w, double h, double text, double top, double least = 10, double gap = 0, bool named = true)
        {
            var name = caption(i.Caption, Colors.White, Math.Max(least / Math.Min(1, g), text * .38), 1.4);   // stays 9 px when the drawing is drawn smaller name.Effect = Shade();
            var value = GValue(i.R, text); value.Effect = Shade();
            var face = named ? Stack(gap, Centred(name), Centred(Fit(value))) : Stack(0, Centred(Fit(value)));
            face.VerticalAlignment = VerticalAlignment.Top; face.Margin = new Thickness(4, h * top, 4, 0);
            art.Width = w; art.Height = h;
            return Centred(new Viewbox
            {
                Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, MaxWidth = w * g, Height = h * g,
                Child = new Grid { Width = w, Height = h, Children = { new Border { Child = art, Tag = "graphic" }, face } }
            });
        }
        var small = items.Where(i => !large.Contains(i)).ToList();
        string kind = Fam switch
        {
            NeoDesigns.Family.GLava => "lava",
            NeoDesigns.Family.GBundle => "bundle",
            NeoDesigns.Family.GSlant => "slant",
            NeoDesigns.Family.GShelf => "shelf",
            NeoDesigns.Family.GGiant => "giant",
            NeoDesigns.Family.GPortSpace or NeoDesigns.Family.GPortLava or NeoDesigns.Family.GPortReef or NeoDesigns.Family.GPortStorm => "port",
            NeoDesigns.Family.GFan => "fan",
            NeoDesigns.Family.GArch => "arch",
            NeoDesigns.Family.GStairs => "stairs",
            _ => "shape"
        };
        // Rows, fans and arches of tubes already fill the width: they keep their full size, so the names inside stay readable.
        if (kind is "slant" or "stairs" or "fan" or "arch") g = settings.ActiveWidget?.Graphics ?? 1;
        GlassShape shape = Fam switch
        {
            NeoDesigns.Family.GDome => GlassShape.Dome, NeoDesigns.Family.GPyramid => GlassShape.Pyramid, NeoDesigns.Family.GBlock => GlassShape.Block,
            NeoDesigns.Family.GCapsule => GlassShape.Capsule, NeoDesigns.Family.GDonut => GlassShape.Donut, NeoDesigns.Family.GGoblet => GlassShape.Goblet,
            NeoDesigns.Family.GBottle => GlassShape.Bottle, NeoDesigns.Family.GBulb => GlassShape.Bulb, NeoDesigns.Family.GVase => GlassShape.Vase,
            NeoDesigns.Family.GGem => GlassShape.Gem, NeoDesigns.Family.GHeart => GlassShape.Heart, _ => GlassShape.Mug
        };
        PortholeScene scene = Fam switch { NeoDesigns.Family.GPortSpace => PortholeScene.Space, NeoDesigns.Family.GPortLava => PortholeScene.Lava, NeoDesigns.Family.GPortReef => PortholeScene.Reef, _ => PortholeScene.Storm };
        var body = Stack(10);
        switch (kind)
        {
            case "shape" or "lava" or "port":
            {
                (double W, double H) Size(bool big) => kind switch
                {
                    "lava" => big ? (120, 190) : (80, 124),
                    "port" => big ? (140, 140) : (92, 92),
                    _ => shape switch
                    {
                        GlassShape.Capsule => big ? (150, 90) : (96, 58),
                        GlassShape.Goblet or GlassShape.Bottle or GlassShape.Bulb => big ? (130, 170) : (86, 112),
                        GlassShape.Vase => big ? (130, 160) : (86, 104),
                        GlassShape.Dome => big ? (140, 150) : (92, 96),
                        GlassShape.Heart => big ? (140, 130) : (92, 86),
                        _ => big ? (140, 140) : (92, 92)
                    }
                };
                double faceTop = kind switch { "lava" => .3, "port" => .3, _ => ArtShapeVessel.FaceTop(shape) };
                Control One((AioReading R, string Caption, string Art, int Colour) i, int k, bool big)
                {
                    var (w, h) = Size(big); var colour = NAcc(i.Colour);
                    ArtMotion art = kind switch
                    {
                        "lava" => new ArtLavaLampValue(colour, k),
                        "port" => new ArtPortholeScene(colour, k, scene),
                        _ => new ArtShapeVessel(colour, k, shape)
                    };
                    return Inside(i, Bind(i, art), w, h, big ? 30 : 17, faceTop);
                }
                if (large.Count > 0) body.Children.Add(NGrid(large.Select((i, k) => One(i, k, true)).ToArray(), large.Count, 8));
                if (small.Count > 0) body.Children.Add(NGrid(small.Select((i, k) => One(i, k + 2, false)).ToArray(), Math.Min(3, small.Count), 8));
                break;
            }
            case "bundle":
            {
                // The cores as a bundle of thin tubes; below it every part as a tube with its value inside.
                // The bundle follows the "Core load" choice in Settings like the core bars of the other designs.
                if (lastCoreLoads.Count >= 2 && AioReadings.Selected(settings, "aio.cpu.coreloads"))
                {
                    var bundle = new ArtTubeBundle(NAcc(0), 3) { Height = 150 * g, Loads = lastCoreLoads }; tubeBundle = bundle;
                    TextColours.Bind(bundle, "aio.cpu.coreloads");
                    if (large.Count > 0) Busy(large[0], a => bundle.Activity = a);
                    var name = caption("CORES", nLabel, 10, 1.6); name.HorizontalAlignment = HorizontalAlignment.Left;
                    body.Children.Add(Stack(4, name, new Border { Child = bundle, Tag = "graphic" }));
                }
                else tubeBundle = null;
                body.Children.Add(NGrid(items.Select((i, k) => Inside(i, Bind(i, new ArtValueTube(NAcc(i.Colour), k)), 54, 130, large.Contains(i) ? 18 : 15, .14)).ToArray(), Math.Min(5, items.Count), 4));
                break;
            }
            case "slant" or "stairs":
            {
                // A row of tubes: slanted (they lean, the liquid stays level) or rising like stairs.
                int n = items.Count;
                var row = new Grid { Height = 230 * g };
                for (int k = 0; k < n; k++)
                {
                    var i = items[k];
                    double h = kind == "stairs" ? 120 + 100.0 * k / Math.Max(1, n - 1) : 190;
                    var tube = Inside(i, Bind(i, new ArtValueTube(NAcc(i.Colour), k)), 46, h, large.Contains(i) ? 19 : 16, .12, 11, 5);
                    tube.VerticalAlignment = VerticalAlignment.Bottom;
                    if (kind == "slant") { tube.RenderTransformOrigin = new RelativePoint(.5, 1, RelativeUnit.Relative); tube.RenderTransform = new RotateTransform(-10); }
                    row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star)); Grid.SetColumn(tube, k); row.Children.Add(tube);
                }
                if (kind == "slant") row.Margin = new Thickness(34 * g, 0, 0, 0);
                body.Children.Add(row);
                break;
            }
            case "fan" or "arch":
            {
                // Tubes fanned out from one point, or standing in an arch. The fan holds five tubes; further parts
                // (more drives, a second graphics card) stand below it as name and value, so nothing overlaps.
                var extra = kind == "fan" && items.Count > 5 ? items.Skip(5).ToList() : new();
                if (extra.Count > 0) items = items.Take(5).ToList();
                int n = items.Count; double sw = 300, sh = 230;
                var canvas = new Canvas { Width = sw, Height = sh };
                for (int k = 0; k < n; k++)
                {
                    var i = items[k]; double t = n == 1 ? .5 : (double)k / (n - 1);
                    if (kind == "fan")
                    {
                        var tube = Inside(i, Bind(i, new ArtValueTube(NAcc(i.Colour), k)), 46, 190, large.Contains(i) ? 19 : 15, .12, 12.6, 0, named: false);   // fanned out, the names sit in a row below
                        tube.RenderTransformOrigin = new RelativePoint(.5, 1, RelativeUnit.Relative); tube.RenderTransform = new RotateTransform(-44 + 88 * t);
                        Canvas.SetLeft(tube, sw / 2 - 23); Canvas.SetTop(tube, sh - 190); canvas.Children.Add(tube);
                    }
                    else
                    {
                        double a = Math.PI * (1 - t), x = sw / 2 + Math.Cos(a) * (sw / 2 - 28) - 24, y = sh - 110 - Math.Sin(a) * (sh - 130);
                        var tube = Inside(i, Bind(i, new ArtValueTube(NAcc(i.Colour), k)), 48, 104, large.Contains(i) ? 17 : 14, .12);
                        Canvas.SetLeft(tube, x); Canvas.SetTop(tube, y); canvas.Children.Add(tube);
                    }
                }
                body.Children.Add(Centred(new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = sh * g, Child = canvas }));
                if (kind == "fan")
                {
                    // The names in a row below the fan, each in its tube's colour (inside the leaning tubes they ran into the values).
                    var names = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0) };
                    foreach (var i in items) { var t = caption(i.Caption, NAcc(i.Colour), 10.5, 1.2); t.Margin = new Thickness(6, 0, 6, 0); names.Children.Add(t); }
                    body.Children.Add(names);
                    if (extra.Count > 0)
                        body.Children.Add(NGrid(extra.Select(i => (Control)Stack(1, Centred(caption(i.Caption, NAcc(i.Colour), 10.5, 1.2)), Centred(Fit(GValue(i.R, 17))))).ToArray(), Math.Min(4, extra.Count), 8));
                }
                break;
            }
            case "shelf":
            {
                // Lying tubes on shelves: the name on the left, the value on the right, both inside the glass.
                foreach (var (i, k) in items.Select((i, k) => (i, k)))
                {
                    var tube = Bind(i, new ArtLyingCapsule(NAcc(i.Colour), k)); double h = (large.Contains(i) ? 40 : 32) * g; tube.Height = h;
                    var name = caption(i.Caption, Colors.White, 10, 1.3); name.Effect = Shade(); name.VerticalAlignment = VerticalAlignment.Center; name.Margin = new Thickness(h * .5, 0, 0, h * .2);
                    var value = FitRight(GValue(i.R, large.Contains(i) ? 20 : 16)); value.Effect = Shade(); value.VerticalAlignment = VerticalAlignment.Center; value.Margin = new Thickness(0, 0, h * .5, h * .2);
                    var line = new Grid { Height = h, Children = { new Border { Child = tube, Tag = "graphic" }, name, value } };
                    name.HorizontalAlignment = HorizontalAlignment.Left; value.HorizontalAlignment = HorizontalAlignment.Right;
                    var shelf = new Border { Height = 4, CornerRadius = new CornerRadius(2), Background = BlackDraw.V(Color.Parse("#5A402A"), Color.Parse("#3A2A1A")), Tag = "graphic" };
                    body.Children.Add(Stack(0, line, shelf));
                }
                break;
            }
            default: // giant
            {
                // The processor (or the first part) as one giant tube; the others in a grid beside it.
                var main = large.Count > 0 ? large[0] : items[0];
                var others = items.Where(i => !ReferenceEquals(i.R, main.R)).ToList();
                var giant = Inside(main, Bind(main, new ArtValueTube(NAcc(main.Colour), 0)), 120, 240, 40, .16);
                var grid = NGrid(others.Select((i, k) => Inside(i, Bind(i, new ArtValueTube(NAcc(i.Colour), k + 1)), 58, others.Count > 4 ? 76 : 112, 15, .14)).ToArray(), 2, 6);
                grid.VerticalAlignment = VerticalAlignment.Center;
                var row = Ui.Columns("Auto,*", giant, grid); row.ColumnSpacing = 10;
                body.Children.Add(row);
                break;
            }
        }
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = body });
    }
}
