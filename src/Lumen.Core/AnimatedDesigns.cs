namespace Lumen.Core;

/// <summary>6.3.1: the categories of the design picker's filter bar.</summary>
public enum DesignCategory { All, Animated, Glass, Isometric, Aio, FullScreen, Classic }

/// <summary>6.3.1: the designs whose drawings move strongly with Motion (liquids, lava, bubbles, light, flow), measured
/// by AnimatedDesignsTests (at least 200 pixels change in one second; LUMEN_ANIMATED_FRAMES writes the frames). Designs
/// with only a small light or pulse are not counted. The design picker's "Animated" filter shows these.</summary>
public static class AnimatedDesigns
{
    private static readonly HashSet<WidgetStyle> styles = new()
    {
        // 6.3.1: the six glass designs drawn for this version.
        WidgetStyle.AioHourglass, WidgetStyle.AioWaterCooling, WidgetStyle.AioGlassDrops, WidgetStyle.AioIceCubes, WidgetStyle.AioPorthole, WidgetStyle.AioWaterfall,
        // 6.3.1: the twelve "3D & modern" designs.
        WidgetStyle.AioOrbPodium, WidgetStyle.AioIndustrialTanks, WidgetStyle.AioGlassCards, WidgetStyle.AioLiquidChrome, WidgetStyle.AioNeonColumns,
        WidgetStyle.AioAquariumCube, WidgetStyle.AioLavaColumns, WidgetStyle.AioGlassRings, WidgetStyle.AioHoloGridBars, WidgetStyle.AioSoftClay,
        WidgetStyle.AioGlassBatteries, WidgetStyle.AioFloatingChip,
        // 6.3.1: the twenty-four designs from the drafts 145–168.
        WidgetStyle.AioGlassDomes, WidgetStyle.AioGlassPyramids, WidgetStyle.AioGlassBlocks, WidgetStyle.AioWideCapsules, WidgetStyle.AioGlassDonuts, WidgetStyle.AioGoblets, WidgetStyle.AioApothecary, WidgetStyle.AioGlassBulbs, WidgetStyle.AioDesignVases, WidgetStyle.AioDiamonds, WidgetStyle.AioGlassHearts, WidgetStyle.AioBeerMugs, WidgetStyle.AioLavaLampTrio, WidgetStyle.AioTubeBundle, WidgetStyle.AioSlantedTubes, WidgetStyle.AioTubeShelf, WidgetStyle.AioGiantTube, WidgetStyle.AioPortholeSpace, WidgetStyle.AioPortholeLava, WidgetStyle.AioPortholeReef, WidgetStyle.AioPortholeStorm, WidgetStyle.AioTubeFan, WidgetStyle.AioTubeArch, WidgetStyle.AioTubeStairs,
        // 6.3.1: the forty-two further designs.
        WidgetStyle.AioCrystalPrisms, WidgetStyle.AioInfinityPools, WidgetStyle.AioGlassSpiral, WidgetStyle.AioPlasmaGlobe, WidgetStyle.AioFloatingIslands, WidgetStyle.AioGlassSkyline, WidgetStyle.AioGyroscope, WidgetStyle.AioMarbleRun, WidgetStyle.AioGlassTurbine, WidgetStyle.AioNeonTesseract, WidgetStyle.AioHoneycomb, WidgetStyle.AioWaveTerrain, WidgetStyle.AioFlaskChain, WidgetStyle.AioOilWater, WidgetStyle.AioVortexTubes, WidgetStyle.AioGalileo, WidgetStyle.AioGlassCradle, WidgetStyle.AioWaterWheel, WidgetStyle.AioChampagneTower, WidgetStyle.AioCocktails, WidgetStyle.AioArchimedesScrew, WidgetStyle.AioRetroThermometers, WidgetStyle.AioBellJars, WidgetStyle.AioSoapBubbles, WidgetStyle.AioGlassFountain, WidgetStyle.AioGlowAmpoules, WidgetStyle.AioTubeEqualizer, WidgetStyle.AioRainCloud, WidgetStyle.AioGalaxyBottles, WidgetStyle.AioGlassGears, WidgetStyle.AioWaveTanks, WidgetStyle.AioPrismRainbow, WidgetStyle.AioWaterClock, WidgetStyle.AioPlasmaTubes, WidgetStyle.AioCentrifuge, WidgetStyle.AioPipetteDish, WidgetStyle.AioGlassStalactites, WidgetStyle.AioBubbleTea, WidgetStyle.AioHydroponics, WidgetStyle.AioMoonJars, WidgetStyle.AioCryoTubes, WidgetStyle.AioGlassRockets,
        // 6.3.1: the thirty glass-tube designs.
        WidgetStyle.AioAuroraTubes, WidgetStyle.AioTestTubeRack, WidgetStyle.AioPrismTubes, WidgetStyle.AioManometer, WidgetStyle.AioFlasks, WidgetStyle.AioCondenser, WidgetStyle.AioJellyTubes, WidgetStyle.AioLyingCapsules, WidgetStyle.AioGlassSyringes, WidgetStyle.AioGlassOrgan, WidgetStyle.AioCapillaries, WidgetStyle.AioFrostedGlow, WidgetStyle.AioTubeMaze, WidgetStyle.AioTubeLetters, WidgetStyle.AioHelixTubes, WidgetStyle.AioHeartTube, WidgetStyle.AioTubeAtom, WidgetStyle.AioGlassBamboo, WidgetStyle.AioTubeSun, WidgetStyle.AioHexTubes, WidgetStyle.AioTubePost, WidgetStyle.AioWindChimes, WidgetStyle.AioDripChambers, WidgetStyle.AioGlitterTubes, WidgetStyle.AioInfinityTube, WidgetStyle.AioPulseTubes, WidgetStyle.AioGlassBricks, WidgetStyle.AioGlassPipeline, WidgetStyle.AioDistillation, WidgetStyle.AioRingedPlanets,
        WidgetStyle.AioAmberOrbit, WidgetStyle.AioCellsDual, WidgetStyle.AioCellsHorizontal, WidgetStyle.AioCellsPack,
        WidgetStyle.AioCellsRound, WidgetStyle.AioCellsVertical, WidgetStyle.AioChromeBezels, WidgetStyle.AioClearBars,
        WidgetStyle.AioCoffee, WidgetStyle.AioCoolantLoop, WidgetStyle.AioCylindersCrossSection, WidgetStyle.AioCylindersDualWall,
        WidgetStyle.AioCylindersHorizontal, WidgetStyle.AioCylindersRack, WidgetStyle.AioCylindersStaggered, WidgetStyle.AioDesk6Aquarium,
        WidgetStyle.AioDesk6Chrome, WidgetStyle.AioDesk6Circuit, WidgetStyle.AioDesk6Cockpit, WidgetStyle.AioDesk6Crystal,
        WidgetStyle.AioDesk6CylFactory, WidgetStyle.AioDesk6EnergyGrid, WidgetStyle.AioDesk6GlassWall, WidgetStyle.AioDesk6HoloArena,
        WidgetStyle.AioDesk6LabBench, WidgetStyle.AioDesk6LavaLounge, WidgetStyle.AioDesk6Mission, WidgetStyle.AioDesk6NeonCity,
        WidgetStyle.AioDesk6Nixie, WidgetStyle.AioDesk6RaceTower, WidgetStyle.AioDesk6ReactorHall, WidgetStyle.AioDesk6Solar,
        WidgetStyle.AioDesk6Synthwave, WidgetStyle.AioDeskLavaShelf, WidgetStyle.AioEdisonBulbs, WidgetStyle.AioEnergyCans,
        WidgetStyle.AioForestOrbit, WidgetStyle.AioGlacierOrbit, WidgetStyle.AioGlassCubes, WidgetStyle.AioGlassCylindersDuo,
        WidgetStyle.AioGlassDial, WidgetStyle.AioGlassSpheres, WidgetStyle.AioGlassTubes, WidgetStyle.AioHologramPads,
        WidgetStyle.AioHologramTowers, WidgetStyle.AioIsoTower, WidgetStyle.AioIsometricCore, WidgetStyle.AioIsometricCoreRed,
        WidgetStyle.AioIsometricFlow, WidgetStyle.AioLavaLamp, WidgetStyle.AioLavaOrbit, WidgetStyle.AioLavaTower,
        WidgetStyle.AioLiquidGlass, WidgetStyle.AioMagentaOrbit, WidgetStyle.AioPotionBottles, WidgetStyle.AioPowerCells,
        WidgetStyle.AioRadar, WidgetStyle.AioReactorArcStack, WidgetStyle.AioRgbStrip, WidgetStyle.AioSakuraOrbit,
        WidgetStyle.AioSolarSystem, WidgetStyle.AioToxicOrbit, WidgetStyle.AioVioletOrbit
    };
    /// <summary>6.3.1: the thirty glass-tube designs, all in the Glass &amp; liquid category.</summary>
    private static readonly HashSet<WidgetStyle> tubes = new() { WidgetStyle.AioGlassDomes, WidgetStyle.AioGlassPyramids, WidgetStyle.AioGlassBlocks, WidgetStyle.AioWideCapsules, WidgetStyle.AioGlassDonuts, WidgetStyle.AioGoblets, WidgetStyle.AioApothecary, WidgetStyle.AioGlassBulbs, WidgetStyle.AioDesignVases, WidgetStyle.AioDiamonds, WidgetStyle.AioGlassHearts, WidgetStyle.AioBeerMugs, WidgetStyle.AioLavaLampTrio, WidgetStyle.AioTubeBundle, WidgetStyle.AioSlantedTubes, WidgetStyle.AioTubeShelf, WidgetStyle.AioGiantTube, WidgetStyle.AioPortholeSpace, WidgetStyle.AioPortholeLava, WidgetStyle.AioPortholeReef, WidgetStyle.AioPortholeStorm, WidgetStyle.AioTubeFan, WidgetStyle.AioTubeArch, WidgetStyle.AioTubeStairs, WidgetStyle.AioCrystalPrisms, WidgetStyle.AioInfinityPools, WidgetStyle.AioGlassSpiral, WidgetStyle.AioPlasmaGlobe, WidgetStyle.AioGlassTurbine, WidgetStyle.AioHoneycomb, WidgetStyle.AioFlaskChain, WidgetStyle.AioOilWater, WidgetStyle.AioVortexTubes, WidgetStyle.AioGalileo, WidgetStyle.AioGlassCradle, WidgetStyle.AioWaterWheel, WidgetStyle.AioChampagneTower, WidgetStyle.AioCocktails, WidgetStyle.AioArchimedesScrew, WidgetStyle.AioRetroThermometers, WidgetStyle.AioBellJars, WidgetStyle.AioSoapBubbles, WidgetStyle.AioGlassFountain, WidgetStyle.AioGlowAmpoules, WidgetStyle.AioTubeEqualizer, WidgetStyle.AioRainCloud, WidgetStyle.AioGalaxyBottles, WidgetStyle.AioGlassGears, WidgetStyle.AioWaveTanks, WidgetStyle.AioPrismRainbow, WidgetStyle.AioWaterClock, WidgetStyle.AioPlasmaTubes, WidgetStyle.AioCentrifuge, WidgetStyle.AioPipetteDish, WidgetStyle.AioGlassStalactites, WidgetStyle.AioBubbleTea, WidgetStyle.AioHydroponics, WidgetStyle.AioMoonJars, WidgetStyle.AioCryoTubes, WidgetStyle.AioGlassRockets, WidgetStyle.AioAuroraTubes, WidgetStyle.AioTestTubeRack, WidgetStyle.AioPrismTubes, WidgetStyle.AioManometer, WidgetStyle.AioFlasks, WidgetStyle.AioCondenser, WidgetStyle.AioJellyTubes, WidgetStyle.AioLyingCapsules, WidgetStyle.AioGlassSyringes, WidgetStyle.AioGlassOrgan, WidgetStyle.AioCapillaries, WidgetStyle.AioFrostedGlow, WidgetStyle.AioTubeMaze, WidgetStyle.AioTubeLetters, WidgetStyle.AioHelixTubes, WidgetStyle.AioHeartTube, WidgetStyle.AioTubeAtom, WidgetStyle.AioGlassBamboo, WidgetStyle.AioTubeSun, WidgetStyle.AioHexTubes, WidgetStyle.AioTubePost, WidgetStyle.AioWindChimes, WidgetStyle.AioDripChambers, WidgetStyle.AioGlitterTubes, WidgetStyle.AioInfinityTube, WidgetStyle.AioPulseTubes, WidgetStyle.AioGlassBricks, WidgetStyle.AioGlassPipeline, WidgetStyle.AioDistillation, WidgetStyle.AioRingedPlanets };
    /// <summary>6.3.1: the Glass Editions move too – their glass lower part flows with every design.</summary>
    public static bool Contains(WidgetStyle style) => styles.Contains(style) || NeoDesigns.GlassEdition(style);
    public static int Count => styles.Count + Enum.GetValues<WidgetStyle>().Count(NeoDesigns.GlassEdition);

    private static readonly string[] glass = { "Glass", "Liquid", "Lava", "Cylind", "Tube", "Capsule", "Sphere", "Potion", "Coolant", "Aquarium", "Bottle", "Cans", "LabBench", "CylFactory", "Cells" };

    /// <summary>Whether a design belongs to a category of the filter bar.</summary>
    public static bool In(WidgetStyle style, DesignCategory category)
    {
        string name = style.ToString();
        bool aio = AioDesigns.Contains(style), desktop = AioDesigns.Desktop(style);
        return category switch
        {
            DesignCategory.Animated => Contains(style),
            DesignCategory.Glass => aio && name != "AioNeonTubes" && (glass.Any(name.Contains) || style is WidgetStyle.AioHourglass or WidgetStyle.AioWaterCooling or WidgetStyle.AioIceCubes or WidgetStyle.AioPorthole or WidgetStyle.AioWaterfall
                or WidgetStyle.AioOrbPodium or WidgetStyle.AioIndustrialTanks or WidgetStyle.AioAquariumCube or WidgetStyle.AioGlassBatteries || tubes.Contains(style)),
            DesignCategory.Isometric => name.StartsWith("AioIso"),
            DesignCategory.Aio => aio && !desktop,
            DesignCategory.FullScreen => desktop,
            DesignCategory.Classic => !aio && !desktop,
            _ => true
        };
    }
}
