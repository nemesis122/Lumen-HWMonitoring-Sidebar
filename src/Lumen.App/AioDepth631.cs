using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the twelve animated "3D &amp; modern" designs chosen from the drafts 31–42. Their top is built here; the part
/// panels below (cores, memory, drives, network …) come from the dashboard skeleton like in every glass design. Every
/// number is a value bound to its sensor.
/// </summary>
public sealed partial class AioTile
{
    /// <summary>The drawing of a 3D design for one part and its size (large for processor and graphics, small for the rest).</summary>
    private (ArtMotion Art, double W, double H) DepthArt(Color colour, int k, bool big) => Fam switch
    {
        NeoDesigns.Family.Orbs => (new ArtOrbPodium(colour, k), big ? 120 : 70, big ? 140 : 82),
        NeoDesigns.Family.Tanks => (new ArtIndustrialTank(colour, k), big ? 84 : 54, big ? 150 : 96),
        NeoDesigns.Family.ChromeBlob => (new ArtChromeBlob(colour, k), big ? 120 : 70, big ? 120 : 70),
        NeoDesigns.Family.NeonCols => (new ArtNeonColumn(colour, k), big ? 56 : 40, big ? 170 : 110),
        NeoDesigns.Family.AquaCube => (new ArtAquariumCube(colour, k), big ? 130 : 76, big ? 150 : 88),
        NeoDesigns.Family.LavaCols => (new ArtLavaColumn(colour, k), big ? 48 : 34, big ? 170 : 110),
        NeoDesigns.Family.GlassRing => (new ArtGlassTorus(colour, k), big ? 140 : 84, big ? 80 : 50),
        NeoDesigns.Family.HoloGrid => (new ArtHoloGridBar(colour, k), big ? 96 : 60, big ? 160 : 100),
        NeoDesigns.Family.Clay => (new ArtClayRing(colour, k), big ? 120 : 72, big ? 120 : 72),
        NeoDesigns.Family.Batteries => (new ArtGlassBattery(colour, k), big ? 96 : 60, big ? 150 : 94),
        _ => (new ArtFloatingChip(colour, k), big ? 140 : 84, big ? 110 : 66)
    };

    /// <summary>Orb Podium, Industrial Tanks, Liquid Chrome, Neon Columns, Aquarium Cube, Lava Columns, Glass Rings, Holo
    /// Grid Bars, Soft Clay, Glass Batteries and Floating Chip: processor and graphics in a large drawing, every other part
    /// in a small one; the value and the part's name below each.</summary>
    private void DepthVessels(List<(AioReading R, string Caption, string Art, int Colour)> items, List<(AioReading R, string Caption, string Art, int Colour)> large,
        Func<string, Color, double, double, TextBlock> caption, Func<Control, Control> centred)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        Control Vessel((AioReading R, string Caption, string Art, int Colour) i, int k, bool big)
        {
            var colour = NAcc(i.Colour);
            var (art, w, h) = DepthArt(colour, k, big);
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

    /// <summary>Glass Cards: frosted glass cards over slowly drifting colour blobs; each card holds the part's name, its
    /// value and a thin glowing bar.</summary>
    private void GlassCards(List<(AioReading R, string Caption, string Art, int Colour)> items, List<(AioReading R, string Caption, string Art, int Colour)> large,
        Func<string, Color, double, double, TextBlock> caption)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        var blobs = new ArtColourBlobs(new[] { NAcc(0), NAcc(1), NAcc(2), NAcc(3) }, 5);
        if (large.Count > 0) Busy(large[0], a => blobs.Activity = a);
        Control Card((AioReading R, string Caption, string Art, int Colour) i, int k, bool big)
        {
            var colour = NAcc(i.Colour);
            var bar = new ArtCardBar(colour, k) { Height = 5 * g };
            bar.Set(i.R.Fraction); Busy(i, a => bar.Activity = a); watchers.Add((i.R.Key, row => bar.Set(row?.Fraction)));
            var name = caption(i.Caption, Color.FromArgb(220, 255, 255, 255), big ? 10.5 : 9.5, 1.4); name.HorizontalAlignment = HorizontalAlignment.Left;
            return new Border
            {
                CornerRadius = new CornerRadius(16), BorderThickness = new Thickness(1),
                BorderBrush = Palette.Brush(Color.FromArgb(72, 255, 255, 255)), Background = Palette.Brush(Color.FromArgb(24, 255, 255, 255)),
                Padding = new Thickness(12, 8, 12, 10),
                Child = Stack(4, name, FitLeft(GValue(i.R, big ? 30 : 20)), bar)
            };
        }
        var cards = Stack(8);
        if (large.Count > 0) cards.Children.Add(NGrid(large.Select((i, k) => Card(i, k, true)).ToArray(), large.Count, 8));
        var small = items.Where(i => !large.Contains(i)).Select((i, k) => Card(i, k + 2, false)).ToArray();
        if (small.Length > 0) cards.Children.Add(NGrid(small, Math.Min(2, small.Length), 8));
        var scene = new Grid { ClipToBounds = true };
        scene.Children.Add(new Border { Child = blobs, Tag = "graphic" });
        scene.Children.Add(new Border { Padding = new Thickness(8), Child = cards });
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = new Border { CornerRadius = new CornerRadius(18), ClipToBounds = true, Child = scene } });
    }
}
