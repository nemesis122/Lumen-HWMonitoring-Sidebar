namespace Lumen.Core;

/// <summary>6.3.1: the designs whose drawings move with Motion (liquids, bubbles, light, flow), measured by
/// AnimatedDesignsTests (LUMEN_ANIMATED_LIST writes the list again). The design picker can show only these.</summary>
public static class AnimatedDesigns
{
    private static readonly HashSet<WidgetStyle> styles = new()
    {
        WidgetStyle.AioAirflowMap, WidgetStyle.AioAirflowMapB, WidgetStyle.AioAirflowMapC, WidgetStyle.AioAirflowMapOriginal,
        WidgetStyle.AioAmberOrbit, WidgetStyle.AioAmbilight, WidgetStyle.AioBoardCard, WidgetStyle.AioCarbonPulse,
        WidgetStyle.AioCellsDual, WidgetStyle.AioCellsHorizontal, WidgetStyle.AioCellsPack, WidgetStyle.AioCellsRound,
        WidgetStyle.AioCellsVertical, WidgetStyle.AioChromeBezels, WidgetStyle.AioClearArcs, WidgetStyle.AioClearBars,
        WidgetStyle.AioClearDuo, WidgetStyle.AioClearNumbers, WidgetStyle.AioClearTiles, WidgetStyle.AioCockpit,
        WidgetStyle.AioCoffee, WidgetStyle.AioCoolantLoop, WidgetStyle.AioCoverStory, WidgetStyle.AioCyberAfterlife,
        WidgetStyle.AioCyberRedline, WidgetStyle.AioCylindersCrossSection, WidgetStyle.AioCylindersDualWall, WidgetStyle.AioCylindersHorizontal,
        WidgetStyle.AioCylindersRack, WidgetStyle.AioCylindersStaggered, WidgetStyle.AioDesk6Aquarium, WidgetStyle.AioDesk6Chrome,
        WidgetStyle.AioDesk6Circuit, WidgetStyle.AioDesk6Cockpit, WidgetStyle.AioDesk6Crystal, WidgetStyle.AioDesk6CylFactory,
        WidgetStyle.AioDesk6EnergyGrid, WidgetStyle.AioDesk6GlassWall, WidgetStyle.AioDesk6HoloArena, WidgetStyle.AioDesk6LabBench,
        WidgetStyle.AioDesk6LavaLounge, WidgetStyle.AioDesk6LedRack, WidgetStyle.AioDesk6Mission, WidgetStyle.AioDesk6NeonCity,
        WidgetStyle.AioDesk6Nixie, WidgetStyle.AioDesk6RaceTower, WidgetStyle.AioDesk6ReactorHall, WidgetStyle.AioDesk6RedCommand,
        WidgetStyle.AioDesk6Solar, WidgetStyle.AioDesk6Synthwave, WidgetStyle.AioDeskAmbilight, WidgetStyle.AioDeskBento,
        WidgetStyle.AioDeskBigType, WidgetStyle.AioDeskBoard, WidgetStyle.AioDeskBoardLeft, WidgetStyle.AioDeskBroadcast,
        WidgetStyle.AioDeskCards, WidgetStyle.AioDeskCase, WidgetStyle.AioDeskClock, WidgetStyle.AioDeskCommand,
        WidgetStyle.AioDeskConsole, WidgetStyle.AioDeskExploded, WidgetStyle.AioDeskFlow, WidgetStyle.AioDeskGlobe,
        WidgetStyle.AioDeskHalo, WidgetStyle.AioDeskHeatFrame, WidgetStyle.AioDeskHero, WidgetStyle.AioDeskHistory,
        WidgetStyle.AioDeskHoloDeck, WidgetStyle.AioDeskIsland, WidgetStyle.AioDeskKeynote, WidgetStyle.AioDeskLavaShelf,
        WidgetStyle.AioDeskList, WidgetStyle.AioDeskLoadout, WidgetStyle.AioDeskMagazine, WidgetStyle.AioDeskMetalHall,
        WidgetStyle.AioDeskOcean, WidgetStyle.AioDeskPitWall, WidgetStyle.AioDeskPodiums, WidgetStyle.AioDeskPowerGrid,
        WidgetStyle.AioDeskPrismGold, WidgetStyle.AioDeskRack, WidgetStyle.AioDeskShowcase, WidgetStyle.AioDeskShowroom,
        WidgetStyle.AioDeskSpotlight, WidgetStyle.AioDeskStation, WidgetStyle.AioDeskTelemetry, WidgetStyle.AioDeskThermal,
        WidgetStyle.AioDeskTower, WidgetStyle.AioDeskTrading, WidgetStyle.AioDeskVersus, WidgetStyle.AioDeskVitals,
        WidgetStyle.AioDoubleTable, WidgetStyle.AioEdisonBulbs, WidgetStyle.AioEnergyCans, WidgetStyle.AioExplodedStack,
        WidgetStyle.AioFloatingParts, WidgetStyle.AioFloatingPodiums, WidgetStyle.AioFloatingStrip, WidgetStyle.AioForestOrbit,
        WidgetStyle.AioGlacierOrbit, WidgetStyle.AioGlassCubes, WidgetStyle.AioGlassCylindersDuo, WidgetStyle.AioGlassDial,
        WidgetStyle.AioGlassSpheres, WidgetStyle.AioGlassTubes, WidgetStyle.AioHoloCards, WidgetStyle.AioHologramPads,
        WidgetStyle.AioHologramTowers, WidgetStyle.AioIsoTower, WidgetStyle.AioIsometricAtlas, WidgetStyle.AioIsometricAtlasRed,
        WidgetStyle.AioIsometricCompact, WidgetStyle.AioIsometricCompactRed, WidgetStyle.AioIsometricCore, WidgetStyle.AioIsometricCoreRed,
        WidgetStyle.AioIsometricFlow, WidgetStyle.AioIsometricPedestals, WidgetStyle.AioIsometricPedestalsRed, WidgetStyle.AioIsometricRig,
        WidgetStyle.AioIsometricRigRed, WidgetStyle.AioIsometricRings, WidgetStyle.AioIsometricRingsRed, WidgetStyle.AioIsometricTiles,
        WidgetStyle.AioIsometricTilesRed, WidgetStyle.AioLavaLamp, WidgetStyle.AioLavaOrbit, WidgetStyle.AioLavaTower,
        WidgetStyle.AioLiquidGlass, WidgetStyle.AioLiquidMetal, WidgetStyle.AioLoadout, WidgetStyle.AioMagentaOrbit,
        WidgetStyle.AioMainboardCores, WidgetStyle.AioMainboardCoresRed, WidgetStyle.AioMainboardDesktop, WidgetStyle.AioMainboardMap,
        WidgetStyle.AioMainboardMapRed, WidgetStyle.AioNeoParts, WidgetStyle.AioNeoRedParts, WidgetStyle.AioNeonBackplate,
        WidgetStyle.AioNeonBackplateC, WidgetStyle.AioNeonBackplateOriginal, WidgetStyle.AioNeonTubes, WidgetStyle.AioNetworkCenter,
        WidgetStyle.AioNewReactor, WidgetStyle.AioNixie, WidgetStyle.AioOrbitNetwork, WidgetStyle.AioPartCards,
        WidgetStyle.AioPartCardsHeat, WidgetStyle.AioPartList, WidgetStyle.AioPotionBottles, WidgetStyle.AioPowerCells,
        WidgetStyle.AioPowerFlow, WidgetStyle.AioPrecision, WidgetStyle.AioPrismGold, WidgetStyle.AioQuadrants,
        WidgetStyle.AioRadar, WidgetStyle.AioReactorArcStack, WidgetStyle.AioReactorColumn, WidgetStyle.AioReactorRings,
        WidgetStyle.AioReactorSatellites, WidgetStyle.AioReactorTwinCore, WidgetStyle.AioRgbStrip, WidgetStyle.AioRigRedBank,
        WidgetStyle.AioRigRedBay, WidgetStyle.AioRigRedBoard, WidgetStyle.AioRigRedOrbit, WidgetStyle.AioRigRedStack,
        WidgetStyle.AioSakuraOrbit, WidgetStyle.AioSignalRack, WidgetStyle.AioSmartHome, WidgetStyle.AioSolarSystem,
        WidgetStyle.AioStudioLight, WidgetStyle.AioTachShiftLights, WidgetStyle.AioThermalGrid, WidgetStyle.AioThermometer,
        WidgetStyle.AioTitaniumRack, WidgetStyle.AioTitaniumRackB, WidgetStyle.AioTitaniumRackC, WidgetStyle.AioTitaniumRackOriginal,
        WidgetStyle.AioToxicOrbit, WidgetStyle.AioVioletOrbit
    };
    public static bool Contains(WidgetStyle style) => styles.Contains(style);
    public static int Count => styles.Count;
}
