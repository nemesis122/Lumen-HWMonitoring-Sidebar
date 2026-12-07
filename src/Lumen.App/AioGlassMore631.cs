using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>6.3.1: the forty-two further animated designs (drafts 43–54 and 85–114) use the arrangements of the glass-tube
/// designs (AioTubes631.cs): a row of drawings, lanes or vessels.</summary>
public sealed partial class AioTile
{
    private bool MoreRow => Fam is NeoDesigns.Family.CrystalP or NeoDesigns.Family.GlassCity or NeoDesigns.Family.Honey or NeoDesigns.Family.OilWater or NeoDesigns.Family.RetroThermo or NeoDesigns.Family.Soap or NeoDesigns.Family.Ampoule or NeoDesigns.Family.EqTube or NeoDesigns.Family.PlasmaTube or NeoDesigns.Family.Stalactite or NeoDesigns.Family.Cryo;
    private bool MoreLane => Fam is NeoDesigns.Family.Marbles or NeoDesigns.Family.Terrain or NeoDesigns.Family.WaveTank or NeoDesigns.Family.Rainbow;

    private ArtMotion? MoreArt(Color colour, int k) => Fam switch
    {
        NeoDesigns.Family.CrystalP => new ArtCrystalPrism(colour, k),
        NeoDesigns.Family.Pools => new ArtInfinityPool(colour, k),
        NeoDesigns.Family.Spiral => new ArtGlassSpiral(colour, k),
        NeoDesigns.Family.Plasma => new ArtPlasmaGlobe(colour, k),
        NeoDesigns.Family.Islands => new ArtFloatingIsland(colour, k),
        NeoDesigns.Family.GlassCity => new ArtGlassTower(colour, k),
        NeoDesigns.Family.Gyro => new ArtGyroscope(colour, k),
        NeoDesigns.Family.Marbles => new ArtMarbleRun(colour, k),
        NeoDesigns.Family.Turbine => new ArtGlassTurbine(colour, k),
        NeoDesigns.Family.Tesseract => new ArtTesseract(colour, k),
        NeoDesigns.Family.Honey => new ArtHoneyCell(colour, k),
        NeoDesigns.Family.Terrain => new ArtWaveTerrain(colour, k),
        NeoDesigns.Family.FlaskChain => new ArtFlaskChain(colour, k),
        NeoDesigns.Family.OilWater => new ArtOilWater(colour, k),
        NeoDesigns.Family.Vortex => new ArtVortex(colour, k),
        NeoDesigns.Family.Galileo => new ArtGalileo(colour, k),
        NeoDesigns.Family.Cradle => new ArtGlassCradle(colour, k),
        NeoDesigns.Family.WaterWheel => new ArtWaterWheel(colour, k),
        NeoDesigns.Family.Champagne => new ArtChampagne(colour, k),
        NeoDesigns.Family.Cocktail => new ArtCocktail(colour, k),
        NeoDesigns.Family.Archimedes => new ArtArchimedes(colour, k),
        NeoDesigns.Family.RetroThermo => new ArtRetroThermo(colour, k),
        NeoDesigns.Family.BellJar => new ArtBellJar(colour, k),
        NeoDesigns.Family.Soap => new ArtSoapBubbles(colour, k),
        NeoDesigns.Family.Fountain => new ArtFountain(colour, k),
        NeoDesigns.Family.Ampoule => new ArtAmpoule(colour, k),
        NeoDesigns.Family.EqTube => new ArtEqTube(colour, k),
        NeoDesigns.Family.RainCloud => new ArtRainCloud(colour, k),
        NeoDesigns.Family.Galaxy => new ArtGalaxyBottle(colour, k),
        NeoDesigns.Family.Gears => new ArtGlassGears(colour, k),
        NeoDesigns.Family.WaveTank => new ArtWaveTank(colour, k),
        NeoDesigns.Family.Rainbow => new ArtPrismRainbow(colour, k),
        NeoDesigns.Family.Clepsydra => new ArtWaterClock(colour, k),
        NeoDesigns.Family.PlasmaTube => new ArtPlasmaTube(colour, k),
        NeoDesigns.Family.Centrifuge => new ArtCentrifuge(colour, k),
        NeoDesigns.Family.Pipette => new ArtPipette(colour, k),
        NeoDesigns.Family.Stalactite => new ArtStalactite(colour, k),
        NeoDesigns.Family.BubbleTea => new ArtBubbleTea(colour, k),
        NeoDesigns.Family.Hydro => new ArtHydroponic(colour, k),
        NeoDesigns.Family.MoonJar => new ArtMoonJar(colour, k),
        NeoDesigns.Family.Cryo => new ArtCryoTube(colour, k),
        NeoDesigns.Family.Rocket => new ArtGlassRocket(colour, k),
        _ => null
    };

    private (double W, double H)? MoreSize(bool big) => Fam switch
    {
        NeoDesigns.Family.Pools => big ? (130, 110) : (78, 66),
        NeoDesigns.Family.Spiral => big ? (90, 160) : (56, 100),
        NeoDesigns.Family.Plasma => big ? (120, 150) : (72, 90),
        NeoDesigns.Family.Islands => big ? (110, 160) : (66, 100),
        NeoDesigns.Family.Gyro => big ? (120, 150) : (72, 90),
        NeoDesigns.Family.Turbine => big ? (130, 130) : (76, 76),
        NeoDesigns.Family.Tesseract => big ? (130, 130) : (76, 76),
        NeoDesigns.Family.FlaskChain => big ? (140, 110) : (84, 66),
        NeoDesigns.Family.Vortex => big ? (70, 170) : (44, 110),
        NeoDesigns.Family.Galileo => big ? (64, 180) : (44, 120),
        NeoDesigns.Family.Cradle => big ? (150, 110) : (90, 66),
        NeoDesigns.Family.WaterWheel => big ? (130, 130) : (76, 76),
        NeoDesigns.Family.Champagne => big ? (140, 120) : (84, 72),
        NeoDesigns.Family.Cocktail => big ? (90, 130) : (56, 80),
        NeoDesigns.Family.Archimedes => big ? (150, 100) : (90, 60),
        NeoDesigns.Family.BellJar => big ? (110, 130) : (66, 80),
        NeoDesigns.Family.Fountain => big ? (140, 120) : (84, 72),
        NeoDesigns.Family.RainCloud => big ? (110, 150) : (66, 90),
        NeoDesigns.Family.Galaxy => big ? (100, 160) : (60, 96),
        NeoDesigns.Family.Gears => big ? (150, 110) : (90, 66),
        NeoDesigns.Family.Clepsydra => big ? (110, 140) : (66, 84),
        NeoDesigns.Family.Centrifuge => big ? (130, 130) : (76, 76),
        NeoDesigns.Family.Pipette => big ? (110, 160) : (66, 96),
        NeoDesigns.Family.BubbleTea => big ? (90, 130) : (56, 80),
        NeoDesigns.Family.Hydro => big ? (90, 150) : (56, 90),
        NeoDesigns.Family.MoonJar => big ? (120, 130) : (72, 78),
        NeoDesigns.Family.Rocket => big ? (100, 170) : (60, 104),
        NeoDesigns.Family.CrystalP => (40, 170),
        NeoDesigns.Family.GlassCity => (52, 170),
        NeoDesigns.Family.Honey => (52, 70),
        NeoDesigns.Family.OilWater => (44, 170),
        NeoDesigns.Family.RetroThermo => (40, 170),
        NeoDesigns.Family.Soap => (44, 170),
        NeoDesigns.Family.Ampoule => (34, 170),
        NeoDesigns.Family.EqTube => (30, 170),
        NeoDesigns.Family.PlasmaTube => (36, 170),
        NeoDesigns.Family.Stalactite => (40, 170),
        NeoDesigns.Family.Cryo => (44, 170),
        _ => null
    };
}
