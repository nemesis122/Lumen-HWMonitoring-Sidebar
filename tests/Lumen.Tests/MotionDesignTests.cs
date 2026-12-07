using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>
/// The animated glass designs of 6.0 (Glass Spheres, Potion Bottles, Coolant Loop, Hologram Towers, Isometric Flow) and the
/// one motion clock: every part gets its moving drawing filled to its reading, levels glide, drawings move between frames,
/// and nothing moves with motion off, in full-screen programs or on battery.
/// </summary>
public class MotionDesignTests
{
    public static readonly WidgetStyle[] Styles =
        { WidgetStyle.AioGlassSpheres, WidgetStyle.AioPotionBottles, WidgetStyle.AioCoolantLoop, WidgetStyle.AioHologramTowers, WidgetStyle.AioIsometricFlow,
          WidgetStyle.AioCylindersRack, WidgetStyle.AioCylindersStaggered, WidgetStyle.AioCylindersHorizontal, WidgetStyle.AioCylindersDualWall, WidgetStyle.AioCylindersCrossSection,
          WidgetStyle.AioReactorRings, WidgetStyle.AioReactorTwinCore, WidgetStyle.AioReactorArcStack, WidgetStyle.AioReactorSatellites, WidgetStyle.AioReactorColumn,
          WidgetStyle.AioCellsVertical, WidgetStyle.AioCellsHorizontal, WidgetStyle.AioCellsDual, WidgetStyle.AioCellsPack, WidgetStyle.AioCellsRound,
          WidgetStyle.AioTachShiftLights, WidgetStyle.AioEdisonBulbs, WidgetStyle.AioNeonTubes, WidgetStyle.AioRgbStrip,
          WidgetStyle.AioNewReactor, WidgetStyle.AioCockpit, WidgetStyle.AioPowerCells, WidgetStyle.AioGlassCylindersDuo, WidgetStyle.AioNixie,
          WidgetStyle.AioThermometer, WidgetStyle.AioLavaTower, WidgetStyle.AioSolarSystem, WidgetStyle.AioEnergyCans, WidgetStyle.AioCoffee,
          WidgetStyle.AioClearNumbers, WidgetStyle.AioClearTiles, WidgetStyle.AioClearDuo, WidgetStyle.AioClearArcs, WidgetStyle.AioClearBars };

    public static IEnumerable<object[]> Cases() =>
        from s in Styles from h in new[] { "demo", "big-rig", "apu-laptop", "intel-nvidia", "minimal" } select new object[] { s, h };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_part_gets_a_moving_drawing(WidgetStyle style, string hardware) => UiHost.Run(() =>
    {
        var (card, window) = NeoDesignTests.Show(style, hardware);
        try
        {
            var arts = card.GetLogicalDescendants().OfType<ArtMotion>().ToList();
            Assert.True(arts.Count >= (style is WidgetStyle.AioCoolantLoop or WidgetStyle.AioCylindersCrossSection or WidgetStyle.AioReactorRings or WidgetStyle.AioReactorArcStack or WidgetStyle.AioTachShiftLights or WidgetStyle.AioSolarSystem ? 1 : 2), $"{style} on {hardware}: only {arts.Count} moving drawings");
            Assert.All(arts, a => { Assert.InRange(a.Level, 0, 1); Assert.Equal(a.Target, a.Level, 3); Assert.InRange(a.Activity, 0, 1); });
            Assert.True(MotionClock.Count > 0, "the drawings joined the clock");
        }
        finally { window.Close(); }
        return true;
    });

    [Theory]
    [MemberData(nameof(Cases))]
    public void Values_are_numbers_not_drawn_into_the_picture(WidgetStyle style, string hardware) => UiHost.Run(() =>
    {
        var (card, window) = NeoDesignTests.Show(style, hardware);
        try
        {
            var texts = card.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
            Assert.Contains(texts, t => t.Contains('°'));
        }
        finally { window.Close(); }
        return true;
    });

    private static ArtMotion[] Samples() => new ArtMotion[]
    {
        new ArtGlassSphere(Colors.Orange, 1) { Width = 120, Height = 140 }, new ArtPotionBottle(Colors.Teal, 2, 1) { Width = 56, Height = 160 },
        new ArtHoloTower(Colors.Cyan, 3) { Width = 60, Height = 180 }, new ArtCoolantLoop(Colors.Cyan) { Width = 330, Height = 240 },
        new ArtFlowLine(Colors.Orange, 4) { Width = 120, Height = 18 }
    };

    [Fact]
    public void Levels_glide_and_jump_when_motion_is_off() => UiHost.Run(() =>
    {
        bool motion = Motion.Enabled; Motion.Enabled = true;
        try
        {
            foreach (var art in Samples())
            {
                art.Set(.2); Assert.Equal(.2, art.Level, 3);
                art.Set(.8); Assert.Equal(.2, art.Level, 3);
                art.Advance(1.0 / MotionClock.FramesPerSecond, false); // subtle motion: the level still glides
                Assert.InRange(art.Level - .2, .001, .1);
                for (int i = 0; i < 300; i++) art.Advance(1.0 / MotionClock.FramesPerSecond, true);
                Assert.Equal(.8, art.Level, 2);
                Motion.Enabled = false; art.Set(.4); Assert.Equal(.4, art.Level, 3); Motion.Enabled = true;
            }
        }
        finally { Motion.Enabled = motion; }
        return true;
    });

    [Fact]
    public void Drawings_move_between_frames_only_with_full_motion() => UiHost.Run(() =>
    {
        foreach (var art in Samples())
        {
            art.Set(.6); art.Activity = .8;
            var window = new Window { Width = art.Width + 20, Height = art.Height + 20, Content = art };
            window.Show();
            try
            {
                byte[] Shot()
                {
                    using var bitmap = new RenderTargetBitmap(new PixelSize((int)art.Width, (int)art.Height));
                    bitmap.Render(art);
                    using var stream = new MemoryStream(); bitmap.Save(stream); return stream.ToArray();
                }
                var before = Shot();
                for (int i = 0; i < 6; i++) art.Advance(1.0 / MotionClock.FramesPerSecond, false);
                Assert.Equal(before, Shot()); // subtle: the level is reached, nothing else moves
                for (int i = 0; i < 6; i++) art.Advance(1.0 / MotionClock.FramesPerSecond, true);
                Assert.NotEqual(before, Shot());
            }
            finally { window.Close(); }
        }
        return true;
    });

    [Fact]
    public void The_clock_rests_in_full_screen_programs_on_battery_and_with_motion_off() => UiHost.Run(() =>
    {
        bool motion = Motion.Enabled, animate = MotionClock.Animate, covered = MotionClock.Covered; var probe = MotionClock.BatteryProbe;
        try
        {
            Motion.Enabled = true; MotionClock.Animate = true; MotionClock.Covered = false; MotionClock.BatteryProbe = () => false;
            Assert.True(MotionClock.Running);
            MotionClock.Covered = true; Assert.False(MotionClock.Moving); MotionClock.Covered = false;
            MotionClock.BatteryProbe = () => true; Assert.False(MotionClock.Moving); MotionClock.BatteryProbe = () => false;
            MotionClock.Animate = false; Assert.True(MotionClock.Moving); Assert.False(MotionClock.Running);
            Motion.Enabled = false; Assert.False(MotionClock.Moving);
        }
        finally { Motion.Enabled = motion; MotionClock.Animate = animate; MotionClock.Covered = covered; MotionClock.BatteryProbe = probe; }
        return true;
    });

    [Fact]
    public void The_clock_stops_when_no_drawing_is_on_screen() => UiHost.Run(() =>
    {
        var art = new ArtGlassSphere(Colors.Orange, 9) { Width = 100, Height = 110 };
        var window = new Window { Width = 140, Height = 150, Content = art };
        int before = MotionClock.Count;
        window.Show();
        Assert.Equal(before + 1, MotionClock.Count);
        Assert.True(MotionClock.Ticking);
        window.Close();
        Assert.Equal(before, MotionClock.Count);
        return true;
    });

    [Fact]
    public void Motion_level_defaults_to_graphics_only()
    {
        Assert.Equal("graphics", Settings.MotionOf(new Settings()));
        Assert.Equal("graphics", Settings.MotionOf(new Settings { MotionLevel = "nonsense" }));
        Assert.Equal("graphics", Settings.MotionOf(Settings.Starter()));
        Assert.Equal("subtle", Settings.MotionOf(new Settings { MotionLevel = "subtle" }));
        Assert.Equal("off", Settings.MotionOf(new Settings { MotionLevel = "off" }));
        Assert.Equal("full", Settings.MotionOf(new Settings { MotionLevel = "full" }));
    }

    /// <summary>6.3.1: "Full" from an older version becomes "Graphics only" once; "Off" and "Subtle" stay, and "Full" chosen
    /// again afterwards stays too.</summary>
    [Theory]
    [InlineData("full", "graphics")]
    [InlineData("subtle", "subtle")]
    [InlineData("off", "off")]
    [InlineData(null, "graphics")]
    public void Old_full_motion_becomes_graphics_only_once(string? stored, string expected)
    {
        string path = Path.Combine(Path.GetTempPath(), $"lumen-motion-{Guid.NewGuid():N}.json");
        try
        {
            string json = System.Text.Json.JsonSerializer.Serialize(new Settings());
            var node = System.Text.Json.Nodes.JsonNode.Parse(json)!.AsObject();
            node.Remove("MotionGraphicsDefault"); node.Remove("MotionLevel");
            if (stored != null) node["MotionLevel"] = stored;
            File.WriteAllText(path, node.ToJsonString());
            var loaded = Settings.Load(path);
            Assert.Equal(expected, Settings.MotionOf(loaded));
            loaded.MotionLevel = "full"; loaded.Save(path);
            Assert.Equal("full", Settings.MotionOf(Settings.Load(path)));
        }
        finally { File.Delete(path); }
    }

    /// <summary>6.3.1: with "Graphics only" an animated design keeps moving, while every new reading shows at once
    /// (no number counts), the same as in a freshly opened card.</summary>
    [Theory]
    [MemberData(nameof(BestDesigns))]
    public void Graphics_only_moves_the_drawing_but_not_the_numbers(WidgetStyle style) => UiHost.Run(() =>
    {
        bool enabled = Motion.Enabled, animate = MotionClock.Animate, only = MotionClock.GraphicsOnly; var probe = MotionClock.BatteryProbe;
        Motion.Enabled = false; MotionClock.GraphicsOnly = true; MotionClock.Animate = true; MotionClock.BatteryProbe = () => false; MotionClock.Covered = false;
        var (card, window) = NeoDesignTests.Show(style);
        var (fresh, freshWindow) = NeoDesignTests.Show(style);
        try
        {
            Assert.True(MotionClock.Moving);
            var (snap, h) = HardwareVariants.For("demo"); var other = MotionAuditTests.Shift(snap);
            card.Update(other, h); fresh.Update(other, h); Dispatcher.UIThread.RunJobs();
            var a = card.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
            var b = fresh.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
            Assert.Equal(b, a);
            byte[] Pixels() { using var bmp = new Avalonia.Media.Imaging.RenderTargetBitmap(new PixelSize((int)card.Bounds.Width, (int)Math.Clamp(card.Bounds.Height, 1, 1400))); bmp.Render(card); using var m = new MemoryStream(); bmp.Save(m); return m.ToArray(); }
            var still = Pixels();
            for (int i = 0; i < 30; i++) MotionClock.Step(1.0 / 30);
            Dispatcher.UIThread.RunJobs();
            Assert.False(still.SequenceEqual(Pixels()), $"{style} stood still with Graphics only");
        }
        finally { window.Close(); freshWindow.Close(); Motion.Enabled = enabled; MotionClock.GraphicsOnly = only; MotionClock.Animate = animate; MotionClock.BatteryProbe = probe; }
        return true;
    });

    public static IEnumerable<object[]> BestDesigns() => Best.Select(s => new object[] { s });

    /// <summary>6.0: the user's best designs move too (Glass Tubes … Mainboard Cores Red), on the same clock.</summary>
    public static readonly WidgetStyle[] Best =
    {
        WidgetStyle.AioGlassTubes, WidgetStyle.AioLavaLamp, WidgetStyle.AioHologramPads, WidgetStyle.AioGlassCubes, WidgetStyle.AioIsoTower,
        WidgetStyle.AioGlassDial, WidgetStyle.AioChromeBezels, WidgetStyle.AioIsometricCoreRed, WidgetStyle.AioMainboardCoresRed
    };

    public static IEnumerable<object[]> BestCases() => Best.Select(s => new object[] { s });

    [Theory]
    [MemberData(nameof(BestCases))]
    public void Best_designs_join_the_clock_and_move_only_with_full_motion(WidgetStyle style) => UiHost.Run(() =>
    {
        bool enabled = Motion.Enabled, animate = MotionClock.Animate; var probe = MotionClock.BatteryProbe;
        Motion.Enabled = true; MotionClock.Animate = true; MotionClock.BatteryProbe = () => false; MotionClock.Covered = false;
        var (card, window) = NeoDesignTests.Show(style);
        try
        {
            Assert.True(MotionClock.Count > 0, $"{style}: nothing on the motion clock");
            Bitmap Frame() { var b = new RenderTargetBitmap(new PixelSize((int)card.Bounds.Width, (int)Math.Min(1400, card.Bounds.Height))); b.Render(card); return b; }
            byte[] Pixels(Bitmap b) { using var m = new MemoryStream(); b.Save(m); return m.ToArray(); }
            var before = Pixels(Frame());
            for (int i = 0; i < 20; i++) MotionClock.Step(1.0 / 30);
            Dispatcher.UIThread.RunJobs();
            Assert.NotEqual(before, Pixels(Frame()));
            MotionClock.Animate = false;
            var still = Pixels(Frame());
            for (int i = 0; i < 20; i++) MotionClock.Step(1.0 / 30);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(still, Pixels(Frame()));
        }
        finally { window.Close(); Motion.Enabled = enabled; MotionClock.Animate = animate; MotionClock.BatteryProbe = probe; }
        return true;
    });
}
