using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the thirty animated glass-tube designs chosen from the drafts 55–84. Their top is built here; the part panels
/// below (cores, memory, drives, network …) come from the dashboard skeleton like in every glass design. Every number is a
/// value bound to its sensor. Three arrangements: a row of tubes (one per part), lanes (name, lying drawing, value) and
/// vessels (processor and graphics large, the others small).
/// </summary>
public sealed partial class AioTile
{
    private bool TubeRow => MoreRow || Fam is NeoDesigns.Family.Aurora or NeoDesigns.Family.TubeRack or NeoDesigns.Family.PrismTube or NeoDesigns.Family.Jelly or NeoDesigns.Family.Syringes or NeoDesigns.Family.Organ or NeoDesigns.Family.Capillary or NeoDesigns.Family.Frosted or NeoDesigns.Family.Bamboo or NeoDesigns.Family.HexTube or NeoDesigns.Family.Chimes or NeoDesigns.Family.Glitter or NeoDesigns.Family.Bricks;
    private bool TubeLane => MoreLane || Fam is NeoDesigns.Family.Lying or NeoDesigns.Family.PulseLine or NeoDesigns.Family.Pipeline;

    /// <summary>The drawing of a glass-tube design for one part.</summary>
    private ArtMotion TubeArt(Color colour, int k, string caption) => MoreArt(colour, k) ?? Fam switch
    {
        NeoDesigns.Family.Aurora => new ArtAuroraTube(colour, k),
        NeoDesigns.Family.TubeRack => new ArtRackTube(colour, k),
        NeoDesigns.Family.PrismTube => new ArtPrismTube(colour, k),
        NeoDesigns.Family.Manometer => new ArtManometer(colour, k),
        NeoDesigns.Family.Flasks => new ArtFlask(colour, k),
        NeoDesigns.Family.Condenser => new ArtCondenser(colour, k),
        NeoDesigns.Family.Jelly => new ArtJellyTube(colour, k),
        NeoDesigns.Family.Lying => new ArtLyingCapsule(colour, k),
        NeoDesigns.Family.Syringes => new ArtSyringe(colour, k),
        NeoDesigns.Family.Organ => new ArtOrganPipe(colour, k),
        NeoDesigns.Family.Capillary => new ArtCapillary(colour, k),
        NeoDesigns.Family.Frosted => new ArtFrostedGlow(colour, k),
        NeoDesigns.Family.Maze => new ArtTubeMaze(colour, k),
        NeoDesigns.Family.Letters => new ArtTubeLetters(colour, k, caption),
        NeoDesigns.Family.Helix => new ArtHelixTubes(colour, k),
        NeoDesigns.Family.Heart => new ArtHeartTube(colour, k),
        NeoDesigns.Family.Atom => new ArtTubeAtom(colour, k),
        NeoDesigns.Family.Bamboo => new ArtGlassBamboo(colour, k),
        NeoDesigns.Family.Sun => new ArtTubeSun(colour, k),
        NeoDesigns.Family.HexTube => new ArtHexTube(colour, k),
        NeoDesigns.Family.TubePost => new ArtTubePost(colour, k),
        NeoDesigns.Family.Chimes => new ArtWindChime(colour, k),
        NeoDesigns.Family.Drip => new ArtDripChamber(colour, k),
        NeoDesigns.Family.Glitter => new ArtGlitterTube(colour, k),
        NeoDesigns.Family.Infinity => new ArtInfinityTube(colour, k),
        NeoDesigns.Family.PulseLine => new ArtPulseTube(colour, k),
        NeoDesigns.Family.Bricks => new ArtGlassBricks(colour, k),
        NeoDesigns.Family.Pipeline => new ArtGlassPipeline(colour, k),
        NeoDesigns.Family.Distill => new ArtDistillation(colour, k),
        NeoDesigns.Family.Planet => new ArtRingedPlanet(colour, k),
        _ => new ArtRingedPlanet(colour, k)
    };

    /// <summary>The size of a vessel drawing (large for processor and graphics).</summary>
    private (double W, double H) TubeSize(bool big) => MoreSize(big) ?? Fam switch
    {
        NeoDesigns.Family.Manometer => big ? (110, 150) : (66, 92),
        NeoDesigns.Family.Flasks => big ? (110, 140) : (66, 84),
        NeoDesigns.Family.Condenser => big ? (80, 160) : (50, 100),
        NeoDesigns.Family.Maze => big ? (150, 120) : (90, 72),
        NeoDesigns.Family.Letters => big ? (140, 70) : (84, 44),
        NeoDesigns.Family.Helix => big ? (80, 160) : (50, 100),
        NeoDesigns.Family.Heart => big ? (130, 120) : (76, 70),
        NeoDesigns.Family.Atom => big ? (130, 130) : (76, 76),
        NeoDesigns.Family.Sun => big ? (130, 130) : (76, 76),
        NeoDesigns.Family.TubePost => big ? (130, 110) : (76, 64),
        NeoDesigns.Family.Drip => big ? (80, 170) : (52, 110),
        NeoDesigns.Family.Infinity => big ? (150, 80) : (90, 48),
        NeoDesigns.Family.Distill => big ? (80, 170) : (52, 110),
        NeoDesigns.Family.Planet => big ? (150, 110) : (90, 66),
        NeoDesigns.Family.TubeRack => (46, 190),
        NeoDesigns.Family.Capillary => (30, 170),
        NeoDesigns.Family.Bricks => (52, 170),
        _ => (46, 170)
    };

    private void TubeDesigns(List<(AioReading R, string Caption, string Art, int Colour)> items, List<(AioReading R, string Caption, string Art, int Colour)> large,
        Func<string, Color, double, double, TextBlock> caption, Func<Control, Control> centred)
    {
        double g = settings.ActiveWidget?.Graphics ?? 1;
        ArtMotion Bind((AioReading R, string Caption, string Art, int Colour) i, int k)
        {
            var art = TubeArt(NAcc(i.Colour), k, i.Caption);
            art.Set(i.R.Fraction); Busy(i, a => art.Activity = a); watchers.Add((i.R.Key, row => art.Set(row?.Fraction)));
            return art;
        }
        Control body;
        if (TubeLane)
        {
            // Lanes: the part's name, the lying drawing and the value in one line per part.
            body = Stack(8, items.Select((i, k) =>
            {
                bool big = large.Contains(i);
                var art = Bind(i, k); art.Height = (big ? 34 : 26) * g; art.VerticalAlignment = VerticalAlignment.Center;
                var label = caption(i.Caption, NAcc(i.Colour), 9.5, 1.3); label.VerticalAlignment = VerticalAlignment.Center; label.Width = 44;
                var value = FitRight(GValue(i.R, big ? 20 : 17)); value.VerticalAlignment = VerticalAlignment.Center; value.Width = 74;
                var line = Ui.Columns("Auto,*,Auto", label, new Border { Child = art, Tag = "graphic" }, value); line.ColumnSpacing = 8;
                return (Control)line;
            }).ToArray());
        }
        else if (TubeRow)
        {
            // A row of tubes: one per part, the value and the name below each.
            var (w, h) = TubeSize(false);
            var tubes = items.Select((i, k) =>
            {
                var art = Bind(i, k); art.Width = w * g; art.Height = h * g; art.HorizontalAlignment = HorizontalAlignment.Center;
                var holder = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = h * g, Child = art, Tag = "graphic" };
                return (Control)Stack(3, holder, centred(Fit(GValue(i.R, large.Contains(i) ? 19 : 16))), centred(caption(i.Caption, NAcc(i.Colour), 9.5, 1.3)));
            }).ToArray();
            Control grid = NGrid(tubes, tubes.Length <= 6 ? Math.Max(1, tubes.Length) : Balanced(tubes.Length), 4);
            if (Fam == NeoDesigns.Family.Aurora)
            {
                // Aurora: colour blobs drift behind the tubes.
                var blobs = new ArtColourBlobs(new[] { NAcc(0), NAcc(1), NAcc(2), NAcc(3) }, 9);
                if (large.Count > 0) Busy(large[0], a => blobs.Activity = a);
                var scene = new Grid { ClipToBounds = true };
                scene.Children.Add(new Border { Child = blobs, Tag = "graphic", Opacity = .8 });
                scene.Children.Add(new Border { Padding = new Thickness(4, 8), Child = grid });
                grid = new Border { CornerRadius = new CornerRadius(18), ClipToBounds = true, Child = scene };
            }
            body = grid;
        }
        else
        {
            Control Vessel((AioReading R, string Caption, string Art, int Colour) i, int k, bool big)
            {
                var (w, h) = TubeSize(big);
                var art = Bind(i, k); art.Width = w * g; art.Height = h * g; art.HorizontalAlignment = HorizontalAlignment.Center;
                var holder = new Viewbox { Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Height = h * g, Child = art, Tag = "graphic" };
                return Stack(3, holder, centred(Fit(GValue(i.R, big ? 26 : 18))), centred(caption(i.Caption, NAcc(i.Colour), 10, 1.4)));
            }
            var stack = Stack(10);
            if (large.Count > 0) stack.Children.Add(NGrid(large.Select((i, k) => Vessel(i, k, true)).ToArray(), large.Count, 8));
            var small = items.Where(i => !large.Contains(i)).Select((i, k) => Vessel(i, k + 2, false)).ToArray();
            if (small.Length > 0) stack.Children.Add(NGrid(small, Balanced(small.Length), 6));
            body = stack;
        }
        content.Children.Add(new Border { Tag = "aio-section", Padding = new Thickness(0, 6), Child = body });
    }
}
