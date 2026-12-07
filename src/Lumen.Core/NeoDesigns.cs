namespace Lumen.Core;

/// <summary>
/// The Cyberpunk and Neumorph designs (5.1.0, chosen by the user from the style drafts): one AIO card each, every value
/// bound to its sensor like in all AIO designs. Each design has a fixed look; a colour chosen in Appearance replaces the
/// accents.
/// </summary>
public static class NeoDesigns
{
    /// <summary>Cyber and Neumorph (5.1.0); the ten art families of 5.2.0: LED dot matrix, Tron grid, code rain, Tokyo neon,
    /// thermal camera, phone widgets, oscilloscope, stealth, black and gold, sumi-e ink.</summary>
    public enum Family { Cyber, Neumorph, Matrix, Tron, Rain, Neon, Thermal, Phone, Scope, Stealth, Gold, Ink, Gallery,
        Vfd, Synth, Radar, Hex, Pixel, Tubes, Mission, Swiss, Chalk, Equalizer,
        Skyline, Cubes, Tilted, Torus, Exploded, Chrome, Bars3D, Hologram, Cylinders, Tower,
        Race, Scada, GaugeWall, Mixer, Capsule, Floating, PartCards, Podiums, Strip, HeatBar, HeatList, Rings, Timing, Home, GlassTubes, GlassDial, ChromeBezel, GlossPills,
        /// <summary>5.9.0: Liquid Metal, Power Flow, Holo Cards, Loadout, Ambilight, Cover Story, Lava Lamp (drafts X-01, 02, 05, 06, 07, 08, 10).</summary>
        Metal, Flow, Holo, Loadout, Ambi, Cover, Lava,
        /// <summary>5.9.0: Liquid Glass, animated (draft A-02).</summary>
        Liquid,
        /// <summary>6.0: animated glass designs: Glass Spheres, Potion Bottles, Coolant Loop, Hologram Towers, Isometric Flow.</summary>
        Spheres, Bottles, Loop, Towers, Rig,
        /// <summary>6.3.1: animated glass designs: Hourglass, Water Cooling, Glass Drops, Ice Cubes, Porthole, Waterfall.</summary>
        Hourglass, WaterCool, Drops, Ice, Porthole, Waterfall,
        /// <summary>6.3.1: animated "3D &amp; modern" designs: Orb Podium, Industrial Tanks, Glass Cards, Liquid Chrome, Neon Columns,
        /// Aquarium Cube, Lava Columns, Glass Rings, Holo Grid Bars, Soft Clay, Glass Batteries, Floating Chip.</summary>
        Orbs, Tanks, Cards, ChromeBlob, NeonCols, AquaCube, LavaCols, GlassRing, HoloGrid, Clay, Batteries, Chip,
        /// <summary>6.3.1: thirty animated glass-tube designs (drafts 55–84).</summary>
        Aurora, TubeRack, PrismTube, Manometer, Flasks, Condenser, Jelly, Lying, Syringes, Organ, Capillary, Frosted, Maze, Letters, Helix, Heart, Atom, Bamboo, Sun, HexTube, TubePost, Chimes, Drip, Glitter, Infinity, PulseLine, Bricks, Pipeline, Distill, Planet,
        /// <summary>6.3.1: forty-two further animated designs (drafts 43–54 and 85–114).</summary>
        CrystalP, Pools, Spiral, Plasma, Islands, GlassCity, Gyro, Marbles, Turbine, Tesseract, Honey, Terrain, FlaskChain, OilWater, Vortex, Galileo, Cradle, WaterWheel, Champagne, Cocktail, Archimedes, RetroThermo, BellJar, Soap, Fountain, Ampoule, EqTube, RainCloud, Galaxy, Gears, WaveTank, Rainbow, Clepsydra, PlasmaTube, Centrifuge, Pipette, Stalactite, BubbleTea, Hydro, MoonJar, Cryo, Rocket,
        /// <summary>6.3.1: twenty-four designs from the drafts 145–168.</summary>
        GDome, GPyramid, GBlock, GCapsule, GDonut, GGoblet, GBottle, GBulb, GVase, GGem, GHeart, GMug, GLava, GBundle, GSlant, GShelf, GGiant, GPortSpace, GPortLava, GPortReef, GPortStorm, GFan, GArch, GStairs,
        /// <summary>6.0: Isometric Rig Red scenes: Exploded Stack, Board Map, Hardware Bay, Component Orbit, Dual Bank.</summary>
        RedStack, RedBoard, RedBay, RedOrbit, RedBank,
        /// <summary>6.0: Glass Cylinders (animated): Tall Rack, Staggered, Horizontal, Dual Wall, Cross Section.</summary>
        CylRack, CylStaggered, CylHorizontal, CylDual, CylCross,
        /// <summary>6.0: Reactor Core (animated): Rings, Twin Core, Arc Stack, Satellites, Column.</summary>
        RxRings, RxTwin, RxArc, RxSatellites, RxColumn,
        /// <summary>6.0: Energy Cells (animated): Vertical, Horizontal, Dual, Pack, Round.</summary>
        CellVertical, CellHorizontal, CellDual, CellPack, CellRound,
        /// <summary>6.0: Tachometer Shift Lights (animated).</summary>
        TachShift,
        /// <summary>6.0: light designs (animated): Edison Bulbs, Neon Tubes, RGB Strip.</summary>
        LightBulbs, LightNeon, LightStrip,
        /// <summary>6.0: New AIO designs (animated): Reactor, Cockpit, Power Cells, Glass Cylinders, Nixie, Thermometer, Lava Tower, Solar System, Energy Cans, Coffee.</summary>
        AioRx, AioCockpit, AioPower, AioCyl, AioNixie, AioThermo, AioLava, AioSolar, AioCans, AioCoffee,
        /// <summary>6.0: Clear designs (animated, very clear with large values): Numbers, Tiles, Duo, Arcs, Bars.</summary>
        ClearNumbers, ClearTiles, ClearDuo, ClearArcs, ClearBars,
        /// <summary>6.1.0: Prism Gold: glowing gold cells, gold parts, large values.</summary>
        Prism,
        /// <summary>5.8.0: full-screen desktop designs; every value in a scene that fills the screen (see AioDesigns.Desktop).</summary>
        Desk }
    /// <summary>Cyber: Stack (one panel per part) or Split (processor and graphics side by side).
    /// Neumorph: Dials (2 × 2 rings), Hero (one large processor ring) or Bars (one bar per part).</summary>
    public enum Arrangement { Stack, Split, Dials, Hero, Bars }
    /// <param name="Accents">Four accents (processor, graphics, memory, drive); Cyber designs use the first two.</param>
    /// <param name="Surface">Card colour; Neumorph also draws its light and dark shadows from it.</param>
    public sealed record Look(WidgetStyle Style, string Name, Family Kind, Arrangement Layout, string[] Accents, string Surface,
        bool Parts = false, bool RedParts = false, GalleryDesigns.Design? Gallery = null);

    private static readonly Look[] Own =
    {
        new(WidgetStyle.AioCyberArasaka, "Cyber Arasaka", Family.Cyber, Arrangement.Split, new[] { "#FF2238", "#F2F2F2" }, "#070203"),
        new(WidgetStyle.AioCyberNetrunner, "Cyber Netrunner", Family.Cyber, Arrangement.Stack, new[] { "#FF2BD6", "#00F0FF" }, "#0D0612"),
        new(WidgetStyle.AioCyberMilitech, "Cyber Militech", Family.Cyber, Arrangement.Split, new[] { "#39FF14", "#C8FFB8" }, "#030803"),
        new(WidgetStyle.AioCyberAfterlife, "Cyber Afterlife", Family.Cyber, Arrangement.Stack, new[] { "#FCEE0A", "#00F0FF" }, "#0A0A0F", Parts: true),
        new(WidgetStyle.AioCyberRedline, "Cyber Redline", Family.Cyber, Arrangement.Split, new[] { "#FF2238", "#FFFFFF" }, "#080203", Parts: true, RedParts: true),
        new(WidgetStyle.AioCyberBlackIce, "Cyber Black Ice", Family.Cyber, Arrangement.Stack, new[] { "#5CE1FF", "#E6F7FF" }, "#04090D"),
        new(WidgetStyle.AioNeoBlackRed, "Neumorph Black Red", Family.Neumorph, Arrangement.Dials, new[] { "#FF2238", "#FF2238", "#FF2238", "#FF2238" }, "#121316"),
        new(WidgetStyle.AioNeoHero, "Neumorph Hero", Family.Neumorph, Arrangement.Hero, new[] { "#FF7A59", "#59A8FF", "#59FFB2", "#C08CFF" }, "#22252B"),
        new(WidgetStyle.AioNeoParts, "Neumorph Parts", Family.Neumorph, Arrangement.Bars, new[] { "#FF7A59", "#59A8FF", "#59FFB2", "#C08CFF" }, "#22252B", Parts: true),
        new(WidgetStyle.AioNeoRedParts, "Neumorph Red Parts", Family.Neumorph, Arrangement.Bars, new[] { "#FF2238", "#FF2238", "#FF2238", "#FF2238" }, "#1C1416", Parts: true, RedParts: true),
        new(WidgetStyle.AioNeoCyanHero, "Neumorph Cyan", Family.Neumorph, Arrangement.Hero, new[] { "#22D3EE", "#22D3EE", "#22D3EE", "#22D3EE" }, "#121316"),
        new(WidgetStyle.AioNeoMono, "Neumorph Mono", Family.Neumorph, Arrangement.Bars, new[] { "#F2F2F2", "#F2F2F2", "#F2F2F2", "#F2F2F2" }, "#121316"),
        // 5.2.0: ten designs from the art drafts, all on black.
        new(WidgetStyle.AioArtDotMatrix, "LED Dot Matrix", Family.Matrix, Arrangement.Bars, new[] { "#FFA31A", "#FFA31A", "#FFA31A", "#FF6A1A" }, "#050403"),
        new(WidgetStyle.AioArtTronGrid, "Tron Grid", Family.Tron, Arrangement.Dials, new[] { "#00E5FF", "#FF7A00", "#00E5FF", "#FF7A00" }, "#000000"),
        new(WidgetStyle.AioArtCodeRain, "Code Rain", Family.Rain, Arrangement.Stack, new[] { "#3BFF6A", "#A8FFBC", "#3BFF6A", "#3BFF6A" }, "#000000"),
        new(WidgetStyle.AioArtTokyoNeon, "Tokyo Neon", Family.Neon, Arrangement.Split, new[] { "#FF3DB8", "#29F0FF", "#FFE14D", "#29F0FF" }, "#030203"),
        new(WidgetStyle.AioArtThermal, "Thermal Camera", Family.Thermal, Arrangement.Dials, new[] { "#FF8A1A", "#FFD23C", "#B4329A", "#FF8A1A" }, "#050308"),
        new(WidgetStyle.AioArtPhone, "Phone Widgets", Family.Phone, Arrangement.Dials, new[] { "#30D158", "#FF9F0A", "#0A84FF", "#BF5AF2" }, "#000000"),
        new(WidgetStyle.AioArtScope, "Oscilloscope", Family.Scope, Arrangement.Stack, new[] { "#7CFFB2", "#FFD84D", "#4DD8FF", "#7CFFB2" }, "#0A0B0A"),
        new(WidgetStyle.AioArtStealth, "Stealth", Family.Stealth, Arrangement.Stack, new[] { "#FF2A2A", "#D8D8DC", "#FF2A2A", "#FF2A2A" }, "#0D0D0E"),
        new(WidgetStyle.AioArtBlackGold, "Black & Gold", Family.Gold, Arrangement.Dials, new[] { "#D4AF6A", "#D4AF6A", "#D4AF6A", "#D4AF6A" }, "#070604"),
        new(WidgetStyle.AioArtSumiInk, "Sumi-e Ink", Family.Ink, Arrangement.Hero, new[] { "#F2EFE8", "#F2EFE8", "#F2EFE8", "#C8102E" }, "#0B0B0A"),
    };
    /// <summary>5.4.0: ten designs from the drafts 11–20, each with a layout of its own; 5.5.0: ten 3D designs.</summary>
    private static readonly Look[] Studio =
    {
        new(WidgetStyle.AioVfdStereo, "VFD Stereo", Family.Vfd, Arrangement.Stack, new[] { "#38F2DC", "#FF9A3C", "#38F2DC", "#38F2DC" }, "#040706"),
        new(WidgetStyle.AioSynthwave, "Synthwave", Family.Synth, Arrangement.Dials, new[] { "#FF5FA2", "#FF9A5F", "#C084FC", "#FF5FA2" }, "#0B0412"),
        new(WidgetStyle.AioRadar, "Radar", Family.Radar, Arrangement.Dials, new[] { "#4BE36B", "#4BE36B", "#4BE36B", "#4BE36B" }, "#030803"),
        new(WidgetStyle.AioHexGrid, "Hex Grid", Family.Hex, Arrangement.Dials, new[] { "#3FA9F5", "#F5A623", "#3FA9F5", "#F5A623" }, "#05080D"),
        new(WidgetStyle.AioPixel8, "8-Bit Pixel", Family.Pixel, Arrangement.Bars, new[] { "#3DFF6E", "#FFA53D", "#C08CFF", "#4DB2FF" }, "#000000"),
        new(WidgetStyle.AioLabTubes, "Lab Tubes", Family.Tubes, Arrangement.Dials, new[] { "#FF7A59", "#FFB347", "#4DD0F5", "#B48CFF" }, "#08090B"),
        new(WidgetStyle.AioMissionControl, "Mission Control", Family.Mission, Arrangement.Stack, new[] { "#FF8A3D", "#FF8A3D", "#FF8A3D", "#FF8A3D" }, "#060606"),
        new(WidgetStyle.AioSwiss, "Swiss", Family.Swiss, Arrangement.Stack, new[] { "#FF3B30", "#FF3B30", "#FF3B30", "#FF3B30" }, "#0A0A0A"),
        new(WidgetStyle.AioChalkboard, "Chalkboard", Family.Chalk, Arrangement.Dials, new[] { "#F2D27A", "#8EC5FF", "#F2A3C7", "#A6E3A1" }, "#121916"),
        new(WidgetStyle.AioEqualizer, "Equalizer", Family.Equalizer, Arrangement.Bars, new[] { "#3DFF6E", "#3DFF6E", "#3DFF6E", "#3DFF6E" }, "#050605"),
        // 5.5.0: the 3D designs.
        new(WidgetStyle.AioIsoSkyline, "Iso Skyline", Family.Skyline, Arrangement.Dials, new[] { "#38E1FF", "#FF4FD8", "#7CFFB2", "#FFC34D" }, "#04070A"),
        new(WidgetStyle.AioGlassCubes, "Glass Cubes", Family.Cubes, Arrangement.Dials, new[] { "#4DD8FF", "#B07CFF", "#5CFFB0", "#FFB84D" }, "#030406"),
        new(WidgetStyle.AioPerspectiveHud, "Perspective HUD", Family.Tilted, Arrangement.Stack, new[] { "#29F0FF", "#FF5FD2", "#29F0FF", "#29F0FF" }, "#02080A"),
        new(WidgetStyle.AioTorusRings, "Torus Rings", Family.Torus, Arrangement.Dials, new[] { "#FF7A59", "#59A8FF", "#59FFB2", "#C08CFF" }, "#060607"),
        new(WidgetStyle.AioExplodedStack, "Exploded Stack", Family.Exploded, Arrangement.Dials, new[] { "#5CE1FF", "#5CE1FF", "#5CE1FF", "#FFB84D" }, "#03080B"),
        new(WidgetStyle.AioChromeNumbers, "Chrome Numbers", Family.Chrome, Arrangement.Stack, new[] { "#B91C1C", "#1D4ED8", "#6B7280", "#6B7280" }, "#050505"),
        new(WidgetStyle.AioBarChart3D, "3D Bar Chart", Family.Bars3D, Arrangement.Dials, new[] { "#3DFF6E", "#3DFF6E", "#3DFF6E", "#FFD84D" }, "#020703"),
        new(WidgetStyle.AioHologramPads, "Hologram Pads", Family.Hologram, Arrangement.Dials, new[] { "#3DE7FF", "#B57CFF", "#4DFFA8", "#FFB84D" }, "#03060B"),
        new(WidgetStyle.AioGlassCylinders, "Glass Cylinders", Family.Cylinders, Arrangement.Dials, new[] { "#FF7A59", "#59A8FF", "#59FFB2", "#FFC34D" }, "#060607"),
        new(WidgetStyle.AioIsoTower, "Iso Tower", Family.Tower, Arrangement.Dials, new[] { "#FF3B5C", "#59A8FF", "#59FFB2", "#FFC34D" }, "#070304"),
        // 5.6.0: dashboards (drafts D-06 … D-09) and Capsule Glass (N-01).
        new(WidgetStyle.AioRaceTelemetry, "Race Telemetry", Family.Race, Arrangement.Dials, new[] { "#3DFF8B", "#5AA9FF", "#FFD400", "#FF3B3B" }, "#0B0B0B"),
        new(WidgetStyle.AioControlRoom, "Control Room", Family.Scada, Arrangement.Dials, new[] { "#FF8A3D", "#3DA5FF", "#3DFF8B", "#C08CFF" }, "#06080A"),
        new(WidgetStyle.AioGaugeWall, "Gauge Wall", Family.GaugeWall, Arrangement.Dials, new[] { "#FF7A3D", "#3DB4FF", "#3DFF8B", "#B27CFF" }, "#000000"),
        new(WidgetStyle.AioStudioMixer, "Studio Mixer", Family.Mixer, Arrangement.Dials, new[] { "#E3D3A6", "#E3D3A6", "#3DFF8B", "#C8102E" }, "#0C0C0C"),
        new(WidgetStyle.AioCapsuleGlass, "Capsule Glass", Family.Capsule, Arrangement.Dials, new[] { "#FF8A5B", "#5BA8FF", "#5BFFB0", "#C38BFF" }, "#05060A"),
        // 5.6.0: Living PC (drafts L-07 and L-08): the parts glow in the colour of their temperature.
        new(WidgetStyle.AioFloatingParts, "Floating Parts", Family.Floating, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#FFAA3C" }, "#05070A"),
        new(WidgetStyle.AioPartCards, "Part Cards", Family.PartCards, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#FFAA3C" }, "#000000"),
        new(WidgetStyle.AioFloatingPodiums, "Floating Podiums", Family.Podiums, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#FFAA3C" }, "#05070A"),
        new(WidgetStyle.AioFloatingStrip, "Floating Strip", Family.Strip, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#FFAA3C" }, "#05070A"),
        new(WidgetStyle.AioPartCardsHeat, "Part Cards Heat", Family.HeatBar, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#FFAA3C" }, "#000000"),
        new(WidgetStyle.AioPartList, "Part List", Family.HeatList, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#FFAA3C" }, "#000000"),
        // 5.7.0: designs after well-known interfaces (drafts W-01, W-07, W-24).
        new(WidgetStyle.AioActivityRings, "Pulse Rings", Family.Rings, Arrangement.Dials, new[] { "#FF7A1A", "#9B7CFF", "#2EE6B8", "#FFD60A" }, "#000000"),
        new(WidgetStyle.AioLiveTiming, "Live Timing", Family.Timing, Arrangement.Dials, new[] { "#E10600", "#27F4D2", "#FF8000", "#3671C6" }, "#000000"),
        new(WidgetStyle.AioSmartHome, "Smart Home", Family.Home, Arrangement.Dials, new[] { "#FFD60A", "#0A84FF", "#30D158", "#BF5AF2" }, "#000000"),
        // 5.7.0: glass and glossy designs (drafts G-05, G-08, G-13, G-15).
        new(WidgetStyle.AioGlassTubes, "Glass Tubes", Family.GlassTubes, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DFFA8", "#FFC93D" }, "#05060A"),
        new(WidgetStyle.AioGlassDial, "Glass Dial", Family.GlassDial, Arrangement.Dials, new[] { "#7CF3FF", "#FF8AD8", "#B07CFF", "#5AA9FF" }, "#05060A"),
        new(WidgetStyle.AioChromeBezels, "Chrome Bezels", Family.ChromeBezel, Arrangement.Dials, new[] { "#FF4D4D", "#4DA6FF", "#3DFF8B", "#FFC34D" }, "#000000"),
        new(WidgetStyle.AioGlossyPills, "Glossy Pills", Family.GlossPills, Arrangement.Dials, new[] { "#FF3B5C", "#3B7BFF", "#2FD17A", "#FFAE2B" }, "#000000"),
        // 5.9.0: drafts X-01, X-02, X-05, X-06, X-07, X-08 and X-10. Accents: processor, graphics, memory, drives.
        new(WidgetStyle.AioLiquidMetal, "Liquid Metal", Family.Metal, Arrangement.Dials, new[] { "#E8EBEF", "#C9CED6", "#AEB4BC", "#9AA1AA" }, "#000000"),
        new(WidgetStyle.AioPowerFlow, "Power Flow", Family.Flow, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#FFAA3C", "#5AA9FF" }, "#05070A"),
        new(WidgetStyle.AioHoloCards, "Holo Cards", Family.Holo, Arrangement.Dials, new[] { "#4FC8FF", "#A64FFF", "#FF4FD8", "#FFD24F" }, "#07080C"),
        new(WidgetStyle.AioLoadout, "Loadout", Family.Loadout, Arrangement.Dials, new[] { "#FFD24F", "#B066FF", "#4FA3FF", "#FFA62B" }, "#05060A"),
        new(WidgetStyle.AioAmbilight, "Ambilight", Family.Ambi, Arrangement.Dials, new[] { "#40DCC8", "#5AA9FF", "#40DCC8", "#5AA9FF" }, "#000000"),
        new(WidgetStyle.AioCoverStory, "Cover Story", Family.Cover, Arrangement.Dials, new[] { "#FF3B3B", "#F2F2F2", "#FF3B3B", "#F2F2F2" }, "#000000"),
        new(WidgetStyle.AioLavaLamp, "Lava Lamp", Family.Lava, Arrangement.Dials, new[] { "#FF8A3C", "#FF4FD8", "#B57CFF", "#40DCC8" }, "#05050A"),
        new(WidgetStyle.AioLiquidGlass, "Liquid Glass", Family.Liquid, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#FFAA3C", "#5AA9FF" }, "#000000"),
        // 6.0: animated designs in the style of the glass designs. Accents: processor, graphics, memory, drives.
        new(WidgetStyle.AioGlassSpheres, "Glass Spheres", Family.Spheres, Arrangement.Dials, new[] { "#FF7A45", "#3DA5FF", "#3DDC97", "#FFC233" }, "#000000"),
        new(WidgetStyle.AioPotionBottles, "Potion Bottles", Family.Bottles, Arrangement.Dials, new[] { "#FF7A45", "#3DA5FF", "#3DDC97", "#FFC233" }, "#000000"),
        new(WidgetStyle.AioCoolantLoop, "Coolant Loop", Family.Loop, Arrangement.Dials, new[] { "#2FD6E0", "#3DA5FF", "#3DDC97", "#FFC233" }, "#000000"),
        new(WidgetStyle.AioHologramTowers, "Hologram Towers", Family.Towers, Arrangement.Dials, new[] { "#FF7A45", "#3DA5FF", "#3DDC97", "#FFC233" }, "#03060B"),
        new(WidgetStyle.AioIsometricFlow, "Isometric Flow", Family.Rig, Arrangement.Dials, new[] { "#FF7A45", "#3DA5FF", "#3DDC97", "#FFC233" }, "#05070A"),
        // 6.0: Isometric Rig Red, five scenes in the one red.
        new(WidgetStyle.AioRigRedStack, "Rig Red Exploded Stack", Family.RedStack, Arrangement.Dials, new[] { "#FF2238", "#FF2238", "#FF2238", "#FF2238" }, "#070203", RedParts: true),
        new(WidgetStyle.AioRigRedBoard, "Rig Red Board Map", Family.RedBoard, Arrangement.Dials, new[] { "#FF2238", "#FF2238", "#FF2238", "#FF2238" }, "#070203", RedParts: true),
        new(WidgetStyle.AioRigRedBay, "Rig Red Hardware Bay", Family.RedBay, Arrangement.Dials, new[] { "#FF2238", "#FF2238", "#FF2238", "#FF2238" }, "#070203", RedParts: true),
        new(WidgetStyle.AioRigRedOrbit, "Rig Red Component Orbit", Family.RedOrbit, Arrangement.Dials, new[] { "#FF2238", "#FF2238", "#FF2238", "#FF2238" }, "#070203", RedParts: true),
        new(WidgetStyle.AioRigRedBank, "Rig Red Dual Bank", Family.RedBank, Arrangement.Dials, new[] { "#FF2238", "#FF2238", "#FF2238", "#FF2238" }, "#070203", RedParts: true),
        new(WidgetStyle.AioCylindersRack, "Glass Cylinders Tall Rack", Family.CylRack, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioCylindersStaggered, "Glass Cylinders Staggered", Family.CylStaggered, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioCylindersHorizontal, "Glass Cylinders Horizontal", Family.CylHorizontal, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioCylindersDualWall, "Glass Cylinders Dual Wall", Family.CylDual, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioCylindersCrossSection, "Glass Cylinders Cross Section", Family.CylCross, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioReactorRings, "Reactor Rings", Family.RxRings, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioReactorTwinCore, "Reactor Twin Core", Family.RxTwin, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioReactorArcStack, "Reactor Arc Stack", Family.RxArc, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioReactorSatellites, "Reactor Satellites", Family.RxSatellites, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioReactorColumn, "Reactor Column", Family.RxColumn, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioCellsVertical, "Energy Cells Vertical", Family.CellVertical, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioCellsHorizontal, "Energy Cells Horizontal", Family.CellHorizontal, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioCellsDual, "Energy Cells Dual", Family.CellDual, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioCellsPack, "Energy Cells Pack", Family.CellPack, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioCellsRound, "Energy Cells Round", Family.CellRound, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#080A0F"),
        new(WidgetStyle.AioTachShiftLights, "Tachometer Shift Lights", Family.TachShift, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#07080B"),
        new(WidgetStyle.AioEdisonBulbs, "Edison Bulbs", Family.LightBulbs, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#08080A"),
        new(WidgetStyle.AioNeonTubes, "Neon Tubes", Family.LightNeon, Arrangement.Dials, new[] { "#FF4FA8", "#3DB8FF", "#3DFF9A", "#C27CFF" }, "#060609"),
        new(WidgetStyle.AioRgbStrip, "RGB Strip", Family.LightStrip, Arrangement.Dials, new[] { "#FF3B4B", "#FF3B4B", "#FF4FD8", "#FFB02E" }, "#07080B"),
        new(WidgetStyle.AioNewReactor, "AIO Reactor", Family.AioRx, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0A1220"),
        new(WidgetStyle.AioCockpit, "AIO Cockpit", Family.AioCockpit, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0B0C0F"),
        new(WidgetStyle.AioPowerCells, "AIO Power Cells", Family.AioPower, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0A0B0F"),
        new(WidgetStyle.AioGlassCylindersDuo, "AIO Glass Cylinders", Family.AioCyl, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0A0B0F"),
        new(WidgetStyle.AioNixie, "AIO Nixie", Family.AioNixie, Arrangement.Dials, new[] { "#FF8A2A", "#FF8A2A", "#FF8A2A", "#FF8A2A" }, "#120A05"),
        new(WidgetStyle.AioThermometer, "AIO Thermometer", Family.AioThermo, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0A0B10"),
        new(WidgetStyle.AioLavaTower, "AIO Lava Tower", Family.AioLava, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#140818"),
        new(WidgetStyle.AioSolarSystem, "AIO Solar System", Family.AioSolar, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#070A16"),
        new(WidgetStyle.AioEnergyCans, "AIO Energy Cans", Family.AioCans, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#07130E"),
        new(WidgetStyle.AioCoffee, "AIO Coffee", Family.AioCoffee, Arrangement.Dials, new[] { "#E04848", "#E04848", "#2FBF6B", "#9B6BE8" }, "#140D08"),
        new(WidgetStyle.AioClearNumbers, "Clear Numbers", Family.ClearNumbers, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0A0C10"),
        new(WidgetStyle.AioClearTiles, "Clear Tiles", Family.ClearTiles, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0A0C10"),
        new(WidgetStyle.AioClearDuo, "Clear Duo", Family.ClearDuo, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0A0C10"),
        new(WidgetStyle.AioClearArcs, "Clear Arcs", Family.ClearArcs, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0A0C10"),
        new(WidgetStyle.AioClearBars, "Clear Bars", Family.ClearBars, Arrangement.Dials, new[] { "#FF8A3D", "#3D8BFF", "#3DDC7A", "#B07CFF" }, "#0A0C10"),
        new(WidgetStyle.AioPrismGold, "Prism Gold", Family.Prism, Arrangement.Dials, new[] { "#FFC531", "#FFE08A", "#FF9A2E", "#FFF0C0" }, "#080603"),
        // 6.3.1: animated glass designs chosen from the drafts. Accents: processor, graphics, memory, drives.
        new(WidgetStyle.AioHourglass, "Hourglass", Family.Hourglass, Arrangement.Dials, new[] { "#FF8A45", "#4DA3FF", "#3EE08F", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioWaterCooling, "Water Cooling", Family.WaterCool, Arrangement.Dials, new[] { "#3FD0FF", "#4DA3FF", "#3EE08F", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioGlassDrops, "Glass Drops", Family.Drops, Arrangement.Dials, new[] { "#FF7A45", "#4DA3FF", "#3EE08F", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioIceCubes, "Ice Cubes", Family.Ice, Arrangement.Dials, new[] { "#7FE3FF", "#7FE3FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioPorthole, "Porthole", Family.Porthole, Arrangement.Dials, new[] { "#2AA7C9", "#3D8BFF", "#3EE08F", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioWaterfall, "Waterfall", Family.Waterfall, Arrangement.Dials, new[] { "#2A9AD0", "#4DA3FF", "#3EE08F", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioOrbPodium, "Orb Podium", Family.Orbs, Arrangement.Dials, new[] { "#FF8A45", "#4DA3FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioIndustrialTanks, "Industrial Tanks", Family.Tanks, Arrangement.Dials, new[] { "#FF9A3D", "#3FC8FF", "#5EE08F", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioGlassCards, "Glass Cards", Family.Cards, Arrangement.Dials, new[] { "#FF5A8A", "#3A7AFF", "#18C4A0", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioLiquidChrome, "Liquid Chrome", Family.ChromeBlob, Arrangement.Dials, new[] { "#FF7A45", "#4D8BFF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioNeonColumns, "Neon Columns", Family.NeonCols, Arrangement.Dials, new[] { "#FF3FD0", "#3FE0FF", "#7DFF5A", "#FFD23F" }, "#000000"),
        new(WidgetStyle.AioAquariumCube, "Aquarium Cube", Family.AquaCube, Arrangement.Dials, new[] { "#2AB8E0", "#3D8BFF", "#2AD0A0", "#5AA8FF" }, "#000000"),
        new(WidgetStyle.AioLavaColumns, "Lava Columns", Family.LavaCols, Arrangement.Dials, new[] { "#FF6A1A", "#FF3F5A", "#FFB01A", "#FF8A3D" }, "#000000"),
        new(WidgetStyle.AioGlassRings, "Glass Rings", Family.GlassRing, Arrangement.Dials, new[] { "#FF8A45", "#3F8CFF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioHoloGridBars, "Holo Grid Bars", Family.HoloGrid, Arrangement.Dials, new[] { "#3FF0FF", "#5A8CFF", "#3FFFB0", "#B07AFF" }, "#000000"),
        new(WidgetStyle.AioSoftClay, "Soft Clay", Family.Clay, Arrangement.Dials, new[] { "#FF8A6A", "#6AA8FF", "#5ED6A0", "#F0B85A" }, "#000000"),
        new(WidgetStyle.AioGlassBatteries, "Glass Batteries", Family.Batteries, Arrangement.Dials, new[] { "#FF8A45", "#3FA8FF", "#3EE08F", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioFloatingChip, "Floating Chip", Family.Chip, Arrangement.Dials, new[] { "#3FD0FF", "#5A8CFF", "#3EE08F", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioAuroraTubes, "Aurora Tubes", Family.Aurora, Arrangement.Dials, new[] { "#FF5A8A", "#3A7AFF", "#18C4A0", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioTestTubeRack, "Test Tube Rack", Family.TubeRack, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioPrismTubes, "Prism Tubes", Family.PrismTube, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioManometer, "U-Tube Manometer", Family.Manometer, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioFlasks, "Erlenmeyer Flasks", Family.Flasks, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioCondenser, "Condenser Tubes", Family.Condenser, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioJellyTubes, "Jelly Tubes", Family.Jelly, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioLyingCapsules, "Lying Capsules", Family.Lying, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioGlassSyringes, "Glass Syringes", Family.Syringes, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioGlassOrgan, "Glass Organ", Family.Organ, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioCapillaries, "Capillary Drops", Family.Capillary, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioFrostedGlow, "Frosted Glow Tubes", Family.Frosted, Arrangement.Dials, new[] { "#FFB07A", "#8AD8FF", "#9AFFC8", "#F0B0FF" }, "#000000"),
        new(WidgetStyle.AioTubeMaze, "Tube Maze", Family.Maze, Arrangement.Dials, new[] { "#FF7A2A", "#3AB0FF", "#18C47A", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioTubeLetters, "Tube Letters", Family.Letters, Arrangement.Dials, new[] { "#FFB07A", "#8AD8FF", "#7DFFB0", "#F0B0FF" }, "#000000"),
        new(WidgetStyle.AioHelixTubes, "Helix Tubes", Family.Helix, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioHeartTube, "Heart Tube", Family.Heart, Arrangement.Dials, new[] { "#FF4A6A", "#FF7AB0", "#FF9A5A", "#C04AFF" }, "#000000"),
        new(WidgetStyle.AioTubeAtom, "Tube Atom", Family.Atom, Arrangement.Dials, new[] { "#FF7A2A", "#3AB0FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioGlassBamboo, "Glass Bamboo", Family.Bamboo, Arrangement.Dials, new[] { "#7AD84A", "#2AD8A0", "#C8E04A", "#4AE07A" }, "#000000"),
        new(WidgetStyle.AioTubeSun, "Tube Sun", Family.Sun, Arrangement.Dials, new[] { "#FFB04A", "#3AB0FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioHexTubes, "Hex Crystal Tubes", Family.HexTube, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioTubePost, "Tube Post", Family.TubePost, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioWindChimes, "Wind Chimes", Family.Chimes, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioDripChambers, "Drip Chambers", Family.Drip, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioGlitterTubes, "Glitter Tubes", Family.Glitter, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioInfinityTube, "Infinity Tube", Family.Infinity, Arrangement.Dials, new[] { "#C04AFF", "#3AB0FF", "#3EE08F", "#FF7A2A" }, "#000000"),
        new(WidgetStyle.AioPulseTubes, "Pulse Line Tubes", Family.PulseLine, Arrangement.Dials, new[] { "#3AFFA0", "#3AB0FF", "#FFC247", "#FF5A8A" }, "#000000"),
        new(WidgetStyle.AioGlassBricks, "Glass Bricks", Family.Bricks, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioGlassPipeline, "Glass Pipeline", Family.Pipeline, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#FFC247" }, "#000000"),
        new(WidgetStyle.AioDistillation, "Distillation Column", Family.Distill, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioRingedPlanets, "Ringed Planets", Family.Planet, Arrangement.Dials, new[] { "#FF8A45", "#3AB0FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioCrystalPrisms, "Crystal Prisms", Family.CrystalP, Arrangement.Dials, new[] { "#7AB8FF", "#C07AFF", "#3EE08F", "#FFB04A" }, "#000000"),
        new(WidgetStyle.AioInfinityPools, "Infinity Pools", Family.Pools, Arrangement.Dials, new[] { "#3FD0FF", "#4D8BFF", "#2AD0A0", "#5AA8FF" }, "#000000"),
        new(WidgetStyle.AioGlassSpiral, "Glass Spiral", Family.Spiral, Arrangement.Dials, new[] { "#FF8A3D", "#3A8CFF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioPlasmaGlobe, "Plasma Globe", Family.Plasma, Arrangement.Dials, new[] { "#C04AFF", "#4AC8FF", "#FF4AD0", "#7DFF5A" }, "#000000"),
        new(WidgetStyle.AioFloatingIslands, "Floating Islands", Family.Islands, Arrangement.Dials, new[] { "#7AD8FF", "#7AD8FF", "#7AD8FF", "#7AD8FF" }, "#000000"),
        new(WidgetStyle.AioGlassSkyline, "Glass Skyline", Family.GlassCity, Arrangement.Dials, new[] { "#7AD8FF", "#5A8CFF", "#3EE0B0", "#B07AFF" }, "#000000"),
        new(WidgetStyle.AioGyroscope, "Gyroscope", Family.Gyro, Arrangement.Dials, new[] { "#FFC247", "#7AC8FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioMarbleRun, "Marble Run", Family.Marbles, Arrangement.Dials, new[] { "#FF7A2A", "#3AB0FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioGlassTurbine, "Glass Turbine", Family.Turbine, Arrangement.Dials, new[] { "#FF9A4A", "#4AA8FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioNeonTesseract, "Neon Tesseract", Family.Tesseract, Arrangement.Dials, new[] { "#FF4AD0", "#4AE0FF", "#7DFF5A", "#FFD23F" }, "#000000"),
        new(WidgetStyle.AioHoneycomb, "Honeycomb", Family.Honey, Arrangement.Dials, new[] { "#FFC23A", "#FFB01A", "#FFD24A", "#FFA81A" }, "#000000"),
        new(WidgetStyle.AioWaveTerrain, "Wave Terrain", Family.Terrain, Arrangement.Dials, new[] { "#FF4AD0", "#4AE0FF", "#7DFF5A", "#FFD23F" }, "#000000"),
        new(WidgetStyle.AioFlaskChain, "Flask Chain", Family.FlaskChain, Arrangement.Dials, new[] { "#FF7A2A", "#3A8CFF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioOilWater, "Oil and Water", Family.OilWater, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioVortexTubes, "Vortex Tubes", Family.Vortex, Arrangement.Dials, new[] { "#3AB0FF", "#FF7A2A", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioGalileo, "Galileo Thermometer", Family.Galileo, Arrangement.Dials, new[] { "#9AD8FF", "#9AD8FF", "#9AD8FF", "#9AD8FF" }, "#000000"),
        new(WidgetStyle.AioGlassCradle, "Glass Cradle", Family.Cradle, Arrangement.Dials, new[] { "#FF7A2A", "#3A8CFF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioWaterWheel, "Glass Water Wheel", Family.WaterWheel, Arrangement.Dials, new[] { "#3AB0FF", "#3A8CFF", "#3EE0B0", "#7AC8FF" }, "#000000"),
        new(WidgetStyle.AioChampagneTower, "Champagne Tower", Family.Champagne, Arrangement.Dials, new[] { "#FFD27A", "#FFC24A", "#FFE29A", "#FFB04A" }, "#000000"),
        new(WidgetStyle.AioCocktails, "Cocktail Glasses", Family.Cocktail, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#FF5A8A" }, "#000000"),
        new(WidgetStyle.AioArchimedesScrew, "Archimedes Screw", Family.Archimedes, Arrangement.Dials, new[] { "#3AB0FF", "#3A8CFF", "#3EE0B0", "#7AC8FF" }, "#000000"),
        new(WidgetStyle.AioRetroThermometers, "Retro Thermometers", Family.RetroThermo, Arrangement.Dials, new[] { "#E83A3A", "#E83A3A", "#E83A3A", "#E83A3A" }, "#000000"),
        new(WidgetStyle.AioBellJars, "Bell Jars", Family.BellJar, Arrangement.Dials, new[] { "#B04AFF", "#18C4A0", "#FF7A2A", "#3AB0FF" }, "#000000"),
        new(WidgetStyle.AioSoapBubbles, "Soap Bubbles", Family.Soap, Arrangement.Dials, new[] { "#FF9A4A", "#4AA8FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioGlassFountain, "Glass Fountain", Family.Fountain, Arrangement.Dials, new[] { "#3AB0FF", "#3A8CFF", "#3EE0B0", "#7AC8FF" }, "#000000"),
        new(WidgetStyle.AioGlowAmpoules, "Glowing Ampoules", Family.Ampoule, Arrangement.Dials, new[] { "#FFB07A", "#8AD8FF", "#9AFFC8", "#F0B0FF" }, "#000000"),
        new(WidgetStyle.AioTubeEqualizer, "Tube Equalizer", Family.EqTube, Arrangement.Dials, new[] { "#4AC8FF", "#7A6AFF", "#C04AFF", "#FF4A9A" }, "#000000"),
        new(WidgetStyle.AioRainCloud, "Rain Cloud", Family.RainCloud, Arrangement.Dials, new[] { "#3A8AFF", "#3AB0FF", "#3EE0B0", "#7AC8FF" }, "#000000"),
        new(WidgetStyle.AioGalaxyBottles, "Galaxy Bottles", Family.Galaxy, Arrangement.Dials, new[] { "#C07AFF", "#6A8AFF", "#FF7AD0", "#7AE0FF" }, "#000000"),
        new(WidgetStyle.AioGlassGears, "Glass Gears", Family.Gears, Arrangement.Dials, new[] { "#FFB04A", "#3AB0FF", "#18C47A", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioWaveTanks, "Wave Tanks", Family.WaveTank, Arrangement.Dials, new[] { "#3AB0FF", "#FF7A2A", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioPrismRainbow, "Prism Rainbow", Family.Rainbow, Arrangement.Dials, new[] { "#FF5A5A", "#3AB0FF", "#3AE07A", "#FFB03A" }, "#000000"),
        new(WidgetStyle.AioWaterClock, "Water Clock", Family.Clepsydra, Arrangement.Dials, new[] { "#3AB0FF", "#3A8CFF", "#3EE0B0", "#7AC8FF" }, "#000000"),
        new(WidgetStyle.AioPlasmaTubes, "Plasma Tubes", Family.PlasmaTube, Arrangement.Dials, new[] { "#FF6AFF", "#6AD8FF", "#AAFF6A", "#FFD26A" }, "#000000"),
        new(WidgetStyle.AioCentrifuge, "Centrifuge", Family.Centrifuge, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioPipetteDish, "Pipette and Dish", Family.Pipette, Arrangement.Dials, new[] { "#FF7A2A", "#3AB0FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioGlassStalactites, "Glass Stalactites", Family.Stalactite, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#B04AFF" }, "#000000"),
        new(WidgetStyle.AioBubbleTea, "Bubble Tea", Family.BubbleTea, Arrangement.Dials, new[] { "#C89A6A", "#E8A0C0", "#9AD8A0", "#E8C890" }, "#000000"),
        new(WidgetStyle.AioHydroponics, "Hydroponics", Family.Hydro, Arrangement.Dials, new[] { "#7AD8FF", "#7AD8FF", "#7AD8FF", "#7AD8FF" }, "#000000"),
        new(WidgetStyle.AioMoonJars, "Moon Jars", Family.MoonJar, Arrangement.Dials, new[] { "#FFF4C8", "#FFF4C8", "#FFF4C8", "#FFF4C8" }, "#000000"),
        new(WidgetStyle.AioCryoTubes, "Cryo Tubes", Family.Cryo, Arrangement.Dials, new[] { "#9AE8FF", "#9AE8FF", "#9AE8FF", "#9AE8FF" }, "#000000"),
        new(WidgetStyle.AioGlassRockets, "Glass Rockets", Family.Rocket, Arrangement.Dials, new[] { "#FF7A2A", "#3AB0FF", "#3EE08F", "#C58BFF" }, "#000000"),
        new(WidgetStyle.AioGlassDomes, "Glass Domes", Family.GDome, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioGlassPyramids, "Glass Pyramids", Family.GPyramid, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioGlassBlocks, "Glass Blocks 3D", Family.GBlock, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioWideCapsules, "Wide Capsules", Family.GCapsule, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioGlassDonuts, "Glass Donuts", Family.GDonut, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioGoblets, "Goblets", Family.GGoblet, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioApothecary, "Apothecary Bottles", Family.GBottle, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioGlassBulbs, "Glass Bulbs", Family.GBulb, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioDesignVases, "Design Vases", Family.GVase, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioDiamonds, "Glass Gems", Family.GGem, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioGlassHearts, "Glass Hearts", Family.GHeart, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioBeerMugs, "Beer Mugs", Family.GMug, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioLavaLampTrio, "Lava Lamp Trio", Family.GLava, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioTubeBundle, "Tube Bundle", Family.GBundle, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioSlantedTubes, "Slanted Tubes", Family.GSlant, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioTubeShelf, "Tube Shelf", Family.GShelf, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioGiantTube, "Giant Tube", Family.GGiant, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioPortholeSpace, "Porthole Space", Family.GPortSpace, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioPortholeLava, "Porthole Lava", Family.GPortLava, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioPortholeReef, "Porthole Reef", Family.GPortReef, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioPortholeStorm, "Porthole Storm", Family.GPortStorm, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioTubeFan, "Tube Fan", Family.GFan, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioTubeArch, "Tube Arch", Family.GArch, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        new(WidgetStyle.AioTubeStairs, "Tube Stairs", Family.GStairs, Arrangement.Dials, new[] { "#FF7A2A", "#2A7AFF", "#18C47A", "#9A4AFF" }, "#000000"),
        // 5.8.0: full-screen desktop designs. Accents: processor, graphics, memory, drives.
        new(WidgetStyle.AioDeskBoard, "Desktop Mainboard", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskBoardLeft, "Desktop Mainboard Left", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        // Living PC (drafts LP-01 … LP-10).
        new(WidgetStyle.AioDeskShowcase, "Desktop Showcase", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskPodiums, "Desktop Podium Hall", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskCards, "Desktop Part Cards", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskHero, "Desktop Hero", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskList, "Desktop Part List", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskIsland, "Desktop Floating Island", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskBento, "Desktop Bento", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskCase, "Desktop Inside the Case", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskHeatFrame, "Desktop Heat Frame", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskHistory, "Desktop History Wall", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#40DCC8", "#5AA9FF" }, "#05080B"),
        // Effects (drafts FX-01 … FX-10).
        new(WidgetStyle.AioDeskCommand, "Desktop Command Deck", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskExploded, "Desktop Exploded View", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskThermal, "Desktop Thermal Camera", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskHalo, "Desktop Halo Grid", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskSpotlight, "Desktop Spotlight", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskShowroom, "Desktop Glass Showroom", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskFlow, "Desktop Flow Map", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskTelemetry, "Desktop Telemetry", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskTower, "Desktop Tower Cutaway", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        new(WidgetStyle.AioDeskKeynote, "Desktop Keynote", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#40DCC8", "#5AA9FF" }, "#05080B"),
        // 5.9.0: twenty more desktop designs (drafts F-01 … F-20).
        new(WidgetStyle.AioDeskPowerGrid, "Desktop Power Grid", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#FFAA3C", "#5AA9FF" }, "#04060A"),
        new(WidgetStyle.AioDeskLoadout, "Desktop Loadout", Family.Desk, Arrangement.Dials, new[] { "#FFD24F", "#B066FF", "#4FA3FF", "#FFA62B" }, "#05060A"),
        new(WidgetStyle.AioDeskHoloDeck, "Desktop Holo Deck", Family.Desk, Arrangement.Dials, new[] { "#4FC8FF", "#A64FFF", "#FF4FD8", "#FFD24F" }, "#07080C"),
        new(WidgetStyle.AioDeskMetalHall, "Desktop Liquid Metal", Family.Desk, Arrangement.Dials, new[] { "#E8EBEF", "#C9CED6", "#AEB4BC", "#9AA1AA" }, "#000000"),
        new(WidgetStyle.AioDeskMagazine, "Desktop Magazine", Family.Desk, Arrangement.Dials, new[] { "#FF3B3B", "#F2F2F2", "#FF3B3B", "#F2F2F2" }, "#000000"),
        new(WidgetStyle.AioDeskLavaShelf, "Desktop Lava Shelf", Family.Desk, Arrangement.Dials, new[] { "#FF8A3C", "#FF4FD8", "#B57CFF", "#40DCC8" }, "#05050A"),
        new(WidgetStyle.AioDeskAmbilight, "Desktop Ambilight", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#5AA9FF", "#40DCC8", "#5AA9FF" }, "#000000"),
        new(WidgetStyle.AioDeskVersus, "Desktop Versus", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FF4F6A", "#B57CFF", "#5AA9FF" }, "#000000"),
        new(WidgetStyle.AioDeskBroadcast, "Desktop Esports", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FF8A3C", "#B57CFF", "#5AA9FF" }, "#05060C"),
        new(WidgetStyle.AioDeskVitals, "Desktop Vital Signs", Family.Desk, Arrangement.Dials, new[] { "#3DFF8B", "#FFD43D", "#40C8FF", "#FF6AD5" }, "#000000"),
        new(WidgetStyle.AioDeskGlobe, "Desktop Network Globe", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#FFAA3C", "#5AA9FF" }, "#020A0E"),
        new(WidgetStyle.AioDeskClock, "Desktop Ambient Clock", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FFAA3C", "#B57CFF", "#5AA9FF" }, "#000000"),
        new(WidgetStyle.AioDeskConsole, "Desktop EV Console", Family.Desk, Arrangement.Dials, new[] { "#3DFF8B", "#40DCC8", "#B57CFF", "#5AA9FF" }, "#05070A"),
        new(WidgetStyle.AioDeskRack, "Desktop Server Rack", Family.Desk, Arrangement.Dials, new[] { "#3DFF8B", "#40C8FF", "#FFC34D", "#FFC34D" }, "#0A0B0D"),
        new(WidgetStyle.AioDeskTurntable, "Desktop Turntable", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#FF4FD8", "#B57CFF", "#5AA9FF" }, "#08070B"),
        new(WidgetStyle.AioDeskOcean, "Desktop Ocean Live", Family.Desk, Arrangement.Dials, new[] { "#7CF3FF", "#CFE9FF", "#7CF3FF", "#CFE9FF" }, "#03101A"),
        new(WidgetStyle.AioDeskPitWall, "Desktop Pit Wall", Family.Desk, Arrangement.Dials, new[] { "#27F4D2", "#FF8000", "#B57CFF", "#3671C6" }, "#030305"),
        new(WidgetStyle.AioDeskTrading, "Desktop Trading Floor", Family.Desk, Arrangement.Dials, new[] { "#26D07C", "#5AA9FF", "#FFAA3C", "#B57CFF" }, "#06080B"),
        new(WidgetStyle.AioDeskBigType, "Desktop Big Type", Family.Desk, Arrangement.Dials, new[] { "#FFFFFF", "#FFFFFF", "#FFFFFF", "#FFFFFF" }, "#000000"),
        new(WidgetStyle.AioDeskStation, "Desktop Space Station", Family.Desk, Arrangement.Dials, new[] { "#40DCC8", "#B57CFF", "#FFAA3C", "#5AA9FF" }, "#02040A"),
        new(WidgetStyle.AioDesk6GlassWall, "Desktop Glass Tube Wall", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#05070A"),
        new(WidgetStyle.AioDesk6RedCommand, "Desktop Red Iso Command", Family.Desk, Arrangement.Dials, new[] { "#FF2238", "#FF2238", "#FF2238", "#FF2238" }, "#060203", Parts: false, RedParts: true),
        new(WidgetStyle.AioDesk6HoloArena, "Desktop Hologram Arena", Family.Desk, Arrangement.Dials, new[] { "#3DE7FF", "#B57CFF", "#4DFFA8", "#FFB84D" }, "#03060A"),
        new(WidgetStyle.AioDesk6ReactorHall, "Desktop Reactor Hall", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#05070A"),
        new(WidgetStyle.AioDesk6Cockpit, "Desktop Cockpit Pro", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#05070A"),
        new(WidgetStyle.AioDesk6LavaLounge, "Desktop Lava Lounge", Family.Desk, Arrangement.Dials, new[] { "#FF4A3A", "#FF4FD8", "#B57CFF", "#40DCC8" }, "#0A0508"),
        new(WidgetStyle.AioDesk6LabBench, "Desktop Lab Bench", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#05070A"),
        new(WidgetStyle.AioDesk6NeonCity, "Desktop Neon City", Family.Desk, Arrangement.Dials, new[] { "#FF4FA8", "#3DB8FF", "#3DFF9A", "#C27CFF" }, "#05030C"),
        new(WidgetStyle.AioDesk6Mission, "Desktop Mission Control", Family.Desk, Arrangement.Dials, new[] { "#4DFF88", "#4DD8FF", "#E8FF4D", "#7DFF6A" }, "#020A05"),
        new(WidgetStyle.AioDesk6LedRack, "Desktop LED Rack", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#05070A"),
        new(WidgetStyle.AioDesk6CylFactory, "Desktop Cylinder Factory", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#05070A"),
        new(WidgetStyle.AioDesk6EnergyGrid, "Desktop Energy Grid", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#05070A"),
        new(WidgetStyle.AioDesk6Circuit, "Desktop Circuit Board", Family.Desk, Arrangement.Dials, new[] { "#E8C46A", "#4DD8A0", "#FFD84D", "#C9A24A" }, "#04110C"),
        new(WidgetStyle.AioDesk6Aquarium, "Desktop Aquarium Wall", Family.Desk, Arrangement.Dials, new[] { "#FF7A5C", "#3DA5FF", "#3DD8C8", "#6AE0FF" }, "#03101A"),
        new(WidgetStyle.AioDesk6Synthwave, "Desktop Synthwave", Family.Desk, Arrangement.Dials, new[] { "#FF4FD8", "#3DE7FF", "#FFC233", "#B57CFF" }, "#0C0418"),
        new(WidgetStyle.AioDesk6Chrome, "Desktop Chrome Studio", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#05070A"),
        new(WidgetStyle.AioDesk6Nixie, "Desktop Nixie Lab", Family.Desk, Arrangement.Dials, new[] { "#FF8A2A", "#FF8A2A", "#FFB25A", "#FF8A2A" }, "#0A0502"),
        new(WidgetStyle.AioDesk6Solar, "Desktop Solar Orbit", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#03040C"),
        new(WidgetStyle.AioDesk6RaceTower, "Desktop Race Tower", Family.Desk, Arrangement.Dials, new[] { "#FF6A3D", "#3DA5FF", "#3DDC7A", "#B07CFF" }, "#05070A"),
        new(WidgetStyle.AioDesk6Crystal, "Desktop Crystal Cave", Family.Desk, Arrangement.Dials, new[] { "#FF6A9A", "#6A9AFF", "#B57CFF", "#4DFFD8" }, "#06040E"),
        new(WidgetStyle.AioDeskPrismGold, "Desktop Prism Gold", Family.Desk, Arrangement.Dials, new[] { "#FFC531", "#FFE08A", "#FF9A2E", "#FFF0C0" }, "#080603"),
    };
    /// <summary>All designs of this builder: the 22 own ones, the 100 gallery designs (5.3.0) and the ten studio designs (5.4.0).</summary>
    /// <summary>6.3.1: Glass Editions – earlier designs again, with the whole lower part in glass. They draw like their
    /// original (same family) and are listed right after the other new designs of 6.3.1.</summary>
    private static readonly (WidgetStyle Edition, WidgetStyle Original)[] GlassEditionPairs =
    {
        (WidgetStyle.AioGlassCylindersDuoGlassEdition, WidgetStyle.AioGlassCylindersDuo),
        (WidgetStyle.AioGlassCylindersGlassEdition, WidgetStyle.AioGlassCylinders),
        (WidgetStyle.AioCylindersRackGlassEdition, WidgetStyle.AioCylindersRack),
        (WidgetStyle.AioCylindersStaggeredGlassEdition, WidgetStyle.AioCylindersStaggered),
        (WidgetStyle.AioCylindersHorizontalGlassEdition, WidgetStyle.AioCylindersHorizontal),
        (WidgetStyle.AioCylindersDualWallGlassEdition, WidgetStyle.AioCylindersDualWall),
        (WidgetStyle.AioCylindersCrossSectionGlassEdition, WidgetStyle.AioCylindersCrossSection),
        (WidgetStyle.AioGlassSpheresGlassEdition, WidgetStyle.AioGlassSpheres),
        (WidgetStyle.AioPotionBottlesGlassEdition, WidgetStyle.AioPotionBottles),
        (WidgetStyle.AioGlassTubesGlassEdition, WidgetStyle.AioGlassTubes),
        (WidgetStyle.AioCapsuleGlassGlassEdition, WidgetStyle.AioCapsuleGlass),
        (WidgetStyle.AioLiquidGlassGlassEdition, WidgetStyle.AioLiquidGlass),
        (WidgetStyle.AioLavaLampGlassEdition, WidgetStyle.AioLavaLamp),
        (WidgetStyle.AioLavaTowerGlassEdition, WidgetStyle.AioLavaTower),
        (WidgetStyle.AioCoolantLoopGlassEdition, WidgetStyle.AioCoolantLoop),
        (WidgetStyle.AioLabTubesGlassEdition, WidgetStyle.AioLabTubes),
        (WidgetStyle.AioCellsVerticalGlassEdition, WidgetStyle.AioCellsVertical),
        (WidgetStyle.AioCellsHorizontalGlassEdition, WidgetStyle.AioCellsHorizontal),
        (WidgetStyle.AioCellsDualGlassEdition, WidgetStyle.AioCellsDual),
        (WidgetStyle.AioCellsPackGlassEdition, WidgetStyle.AioCellsPack),
        (WidgetStyle.AioCellsRoundGlassEdition, WidgetStyle.AioCellsRound),
        (WidgetStyle.AioPowerCellsGlassEdition, WidgetStyle.AioPowerCells),
        (WidgetStyle.AioEnergyCansGlassEdition, WidgetStyle.AioEnergyCans),
        (WidgetStyle.AioCoffeeGlassEdition, WidgetStyle.AioCoffee),
        (WidgetStyle.AioGlassDialGlassEdition, WidgetStyle.AioGlassDial),
        (WidgetStyle.AioThermometerGlassEdition, WidgetStyle.AioThermometer),
        (WidgetStyle.AioNewReactorGlassEdition, WidgetStyle.AioNewReactor),
        (WidgetStyle.AioRigRedStackGlassEdition, WidgetStyle.AioRigRedStack),
        (WidgetStyle.AioRigRedBoardGlassEdition, WidgetStyle.AioRigRedBoard),
        (WidgetStyle.AioRigRedBayGlassEdition, WidgetStyle.AioRigRedBay),
        (WidgetStyle.AioRigRedOrbitGlassEdition, WidgetStyle.AioRigRedOrbit),
        (WidgetStyle.AioRigRedBankGlassEdition, WidgetStyle.AioRigRedBank)
    };
    private static Look[] WithGlassEditions(Look[] own)
    {
        var list = own.ToList(); int at = list.FindIndex(l => l.Style == WidgetStyle.AioTubeStairs) + 1;
        list.InsertRange(at, GlassEditionPairs.Select(p => own.First(l => l.Style == p.Original) is var o
            ? o with { Style = p.Edition, Name = o.Name + " Glass Edition" } : null!));
        return list.ToArray();
    }
    private static readonly Dictionary<WidgetStyle, WidgetStyle> EditionOf = GlassEditionPairs.ToDictionary(p => p.Edition, p => p.Original);
    /// <summary>6.3.1: a Glass Edition (an earlier design with the glass lower part).</summary>
    public static bool GlassEdition(WidgetStyle style) => EditionOf.ContainsKey(style);
    /// <summary>6.3.1: the design a Glass Edition is based on (the style itself for every other design).</summary>
    public static WidgetStyle Original(WidgetStyle style) => EditionOf.TryGetValue(style, out var o) ? o : style;
    public static readonly Look[] All = WithGlassEditions(Own.Concat(GalleryDesigns.All.Select(d => new Look(d.Style, d.Name, Family.Gallery,
        d.Arrangement switch
        {
            GalleryDesigns.Layout.Split => Arrangement.Split, GalleryDesigns.Layout.Hero => Arrangement.Hero, GalleryDesigns.Layout.Bars => Arrangement.Bars,
            GalleryDesigns.Layout.Table or GalleryDesigns.Layout.BigNumbers or GalleryDesigns.Layout.Segments => Arrangement.Stack, _ => Arrangement.Dials
        },
        d.World.Accents.Append(d.World.Accents[0]).ToArray(), d.World.Background, Gallery: d))).Concat(Studio).ToArray());
    private static readonly Dictionary<WidgetStyle, Look> ByStyle = All.ToDictionary(l => l.Style);
    public static bool Contains(WidgetStyle style) => ByStyle.ContainsKey(style);
    public static Look For(WidgetStyle style) => ByStyle[style];
    /// <summary>6.3.1: the new animated designs of 6.3.1 (Hourglass … Tube Stairs), whose lower part can be drawn in glass.</summary>
    public static bool GlassParts(WidgetStyle style) => GlassEdition(style) || ByStyle.TryGetValue(style, out var look) && look.Kind >= Family.Hourglass && look.Kind <= Family.GStairs;
}
