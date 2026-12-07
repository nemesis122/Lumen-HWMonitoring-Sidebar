using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Lumen.App;
using Lumen.Core;
using Xunit;

public class StyleSelectionTests
{
    [Fact]
    public void Open_settings_refresh_preview_palette_after_colour_change_and_reset()=>UiHost.Run(()=>
    {
        var settings=Settings.Starter();settings.Colors="mono";
        var window=new SettingsWindow(settings,Palette.For(settings,true,null),()=>{},()=>new[]{"Demo"},new TestPlatform());
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var paletteField=typeof(SettingsWindow).GetField("p",flags)!;
        void Check(string colors)
        {
            settings.Colors=colors;typeof(SettingsWindow).GetMethod("Build",flags)!.Invoke(window,null);
            var actual=(Palette)paletteField.GetValue(window)!;
            Assert.Equal(Palette.For(settings,actual.Dark,null).Cool,actual.Cool);
            var thumb=(Control)typeof(SettingsWindow).GetMethod("StyleThumb",flags)!.Invoke(window,new object[]{WidgetStyle.Terminal})!;
            // 5.0.1: the picker shows a real preview of the design (fixed demo picture); the palette still refreshes.
            Assert.IsType<Avalonia.Controls.Image>(((Border)thumb).Child);
        }
        try
        {
            Check("#EF4444");Check("mono");
            typeof(SettingsWindow).GetMethod("Reset",flags)!.Invoke(window,null);
            Assert.Equal("state",settings.Colors);Check(settings.Colors);
            var palette=(Palette)paletteField.GetValue(window)!;Assert.NotEqual(palette.Cool.R,palette.Cool.B);
        }
        finally{window.Close();}
        return true;
    });
    static readonly WidgetStyle[] Expected = new[]
    {
        WidgetStyle.Standard, WidgetStyle.Segments, WidgetStyle.Table,
        WidgetStyle.Pill, WidgetStyle.FillBars, WidgetStyle.Split, WidgetStyle.PillRow,
        WidgetStyle.KeyFigures, WidgetStyle.BadgeList, WidgetStyle.TwinFocus,
        WidgetStyle.Duplex, WidgetStyle.SignalRows, WidgetStyle.OpenPanel, WidgetStyle.Clarity, WidgetStyle.ControlDeck, WidgetStyle.ClarityColor, WidgetStyle.ClarityRows, WidgetStyle.ClarityTiles, WidgetStyle.Evolution, WidgetStyle.Dial, WidgetStyle.HistoryGraph, WidgetStyle.RingPair, WidgetStyle.LevelColumns, WidgetStyle.NeonHud, WidgetStyle.NeonTiles, WidgetStyle.Thermostat, WidgetStyle.SmartPanel, WidgetStyle.PurpleDash, WidgetStyle.SciFi, WidgetStyle.PurpleList, WidgetStyle.SegmentGraph, WidgetStyle.TableGraph, WidgetStyle.BadgeListGraph, WidgetStyle.NeonHudGraph, WidgetStyle.Pure,
        WidgetStyle.CleanDark,
        WidgetStyle.CompactPro,
        WidgetStyle.PerformanceView, WidgetStyle.PureBar, WidgetStyle.PureNumber, WidgetStyle.PureSegments,
        WidgetStyle.Meridian, WidgetStyle.Strata, WidgetStyle.Vector, WidgetStyle.Orbit, WidgetStyle.Lucent, WidgetStyle.Circuit,
        WidgetStyle.Panorama, WidgetStyle.Terminal, WidgetStyle.Thermal, WidgetStyle.MosaicPro, WidgetStyle.RibbonFlow, WidgetStyle.SplitLens,
        WidgetStyle.PixelDeck, WidgetStyle.HorizonSync,
        WidgetStyle.SplitFlap, WidgetStyle.MeasureTape, WidgetStyle.HardwareMap,
        WidgetStyle.CaseAmdEdition,WidgetStyle.CaseNvidiaEdition,WidgetStyle.CaseIntelEdition,WidgetStyle.CaseStudio,WidgetStyle.CaseCommandCenter,
        WidgetStyle.CaseCyanGlass, WidgetStyle.AioBoardCard, WidgetStyle.AioDoubleTable, WidgetStyle.AioQuadrants, WidgetStyle.AioNetworkCenter,
        WidgetStyle.AioTypeBlock, WidgetStyle.AioOrbitNetwork, WidgetStyle.AioThermalGrid, WidgetStyle.AioSignalRack, WidgetStyle.AioIsometricCore, WidgetStyle.AioPrecision, WidgetStyle.AioStudioLight, WidgetStyle.AioInstrument, WidgetStyle.AioAuroraFusion, WidgetStyle.AioCarbonPulse, WidgetStyle.AioIsometricAtlas, WidgetStyle.AioIsometricTiles, WidgetStyle.AioIsometricRig, WidgetStyle.AioIsometricPedestals, WidgetStyle.AioIsometricCompact, WidgetStyle.AioIsometricRings
        , WidgetStyle.AioMainboardMap, WidgetStyle.AioMainboardDesktop,
        WidgetStyle.AioMainboardCores,
        WidgetStyle.AioPanel, WidgetStyle.AioPanelRings, WidgetStyle.AioPanelHeader, WidgetStyle.AioPanelPlain, WidgetStyle.AioMainboardMapRed, WidgetStyle.AioMainboardCoresRed, WidgetStyle.AioTypeBlockRed, WidgetStyle.AioOrbitNetworkRed, WidgetStyle.AioThermalGridRed, WidgetStyle.AioSignalRackRed, WidgetStyle.AioIsometricCoreRed, WidgetStyle.AioPrecisionRed, WidgetStyle.AioStudioLightRed, WidgetStyle.AioInstrumentRed, WidgetStyle.AioAuroraFusionRed, WidgetStyle.AioCarbonPulseRed, WidgetStyle.AioIsometricAtlasRed, WidgetStyle.AioIsometricTilesRed, WidgetStyle.AioIsometricRigRed, WidgetStyle.AioIsometricPedestalsRed, WidgetStyle.AioIsometricCompactRed, WidgetStyle.AioIsometricRingsRed,
        WidgetStyle.AioTitaniumRack, WidgetStyle.AioNeonBackplate, WidgetStyle.AioAirflowMap,
        WidgetStyle.AioTitaniumRackOriginal,
        WidgetStyle.AioNeonBackplateOriginal,
        WidgetStyle.AioAirflowMapOriginal,
        WidgetStyle.AioTitaniumRackB,
        WidgetStyle.AioNeonBackplateB,
        WidgetStyle.AioAirflowMapB,
        WidgetStyle.AioTitaniumRackC,
        WidgetStyle.AioNeonBackplateC,
        WidgetStyle.AioAirflowMapC,
        WidgetStyle.AioTealInstruments, WidgetStyle.AioAmberInstruments
    }.Concat(NeoDesigns.All.Select(l => l.Style)).ToArray(); // Cyberpunk and Neumorph (5.1.0)
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public void RemovedStylesMigrateWithoutChangingWidgetPreferences()
    {
        var directory = Path.Combine(Path.GetTempPath(), "lumen-designs-" + Guid.NewGuid());
        Directory.CreateDirectory(directory);
        try
        {
            foreach (var style in Enum.GetValues<WidgetStyle>().Append((WidgetStyle)999))
            {
                var settings = new Settings { Pages = 3, Notes = "keep notes", Width = 350 };
                var cpu = settings.Widgets.Single(w => w.Kind == WidgetKind.Cpu);
                cpu.Style = style; cpu.Page = 3; cpu.Column = 2; cpu.Name = "My CPU"; cpu.Visible = false;
                var file = Path.Combine(directory, "settings.json");
                settings.Save(file);
                var loaded = Settings.Load(file);
                var restored = loaded.Widgets.Single(w => w.Kind == WidgetKind.Cpu);
                bool toCyan = Settings.RemovedLayouts.Contains(style) || style == WidgetStyle.AioMinMax;
                Assert.Equal(Expected.Contains(style) ? style : toCyan ? WidgetStyle.CaseCyanGlass : DarkAioDesigns.WasRemoved(style) ? WidgetStyle.AioTitaniumRack : WidgetStyle.Standard, restored.Style);
                Assert.Equal(3, restored.Page); Assert.Equal(2, restored.Column);
                Assert.Equal("My CPU", restored.Name); Assert.False(restored.Visible);
                Assert.Equal("keep notes", loaded.Notes); Assert.Equal(350, loaded.Width);
                loaded.Save(file);
                Assert.Equal(restored.Style, Settings.Load(file).Widgets.Single(w => w.Kind == WidgetKind.Cpu).Style);
            }
        }
        finally { Directory.Delete(directory, true); }
    }

    // "Style for all widgets" with a register chosen: only the widgets of that register get the design.
    [Fact]
    public void StyleGridCanTargetOneRegister() => UiHost.Run(() =>
    {
        L.Use("en");
        typeof(SettingsWindow).GetField("pageIndex", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, 0);
        var register = typeof(SettingsWindow).GetField("styleRegister", BindingFlags.Static | BindingFlags.NonPublic)!;
        var settings = Settings.Starter();
        var window = new SettingsWindow(settings, Palette.For(true, false), () => Settings.Normalize(settings), () => new[] { "Demo" }, new TestPlatform());
        try
        {
            register.SetValue(null, 2);
            var parts = (Control[])typeof(SettingsWindow).GetMethod("WidgetsPage", Private)!.Invoke(window, null)!;
            var buttons = parts.SelectMany(c => c.GetLogicalDescendants().Prepend(c)).OfType<UniformGrid>().SelectMany(g => g.Children.OfType<Button>()).Where(b => b.Tag is WidgetStyle).ToList();
            buttons[Array.IndexOf(Expected, WidgetStyle.SciFi)].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var info = settings.Widgets.Where(w => Settings.HasStyles(w.Kind) && settings.EffectivePage(w) == 2).ToList();
            var hw = settings.Widgets.Where(w => Settings.HasStyles(w.Kind) && settings.EffectivePage(w) == 1).ToList();
            Assert.NotEmpty(info);
            Assert.All(info, w => Assert.Equal(WidgetStyle.SciFi, w.Style));
            Assert.All(hw, w => Assert.NotEqual(WidgetStyle.SciFi, w.Style));
        }
        finally { register.SetValue(null, 0); window.Close(); }
        return true;
    });

    [Fact]
    public void GlobalAndPerWidgetPickersOfferExactlyTheRetainedStyles() => UiHost.Run(() =>
    {
        L.Use("en");
        typeof(SettingsWindow).GetField("pageIndex", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, 0);
        var settings = new Settings();
        var window = new SettingsWindow(settings, Palette.For(true, false), () => Settings.Normalize(settings), () => new[] { "Demo" }, new TestPlatform());
        try
        {
            Assert.Equal(Expected, Settings.Selectable);
            var parts = (Control[])typeof(SettingsWindow).GetMethod("WidgetsPage", Private)!.Invoke(window, null)!;
            // One grid lists every design once, in order, without groups or preview.
            var buttons = parts.SelectMany(c => c.GetLogicalDescendants().Prepend(c)).OfType<UniformGrid>().SelectMany(g => g.Children.OfType<Button>()).Where(b => b.Tag is WidgetStyle).ToList();
            string Name(Button button) => button.GetLogicalDescendants().OfType<TextBlock>().Single(t => t.Text is not ("★" or "☆" or "▶")).Text!;   // 6.2: a star sits on every design
            Assert.Equal(Expected.Select(SettingsWindow.StyleName), buttons.Select(Name));
            var mainboard=buttons.TakeLast(414).Single(b=>Name(b)=="Mainboard Map");
            mainboard.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.All(settings.Widgets.Where(w=>Settings.HasStyles(w.Kind)),w=>Assert.Equal(WidgetStyle.AioMainboardMap,w.Style));
            buttons.Single(b=>Name(b)=="Mainboard Map Desktop").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(settings.FullScreen);Assert.Equal(1,settings.Columns);Assert.False(settings.Floating);
            Assert.All(settings.Widgets.Where(w=>Settings.HasStyles(w.Kind)),w=>Assert.Equal(WidgetStyle.AioMainboardDesktop,w.Style));
            mainboard.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Assert.False(settings.FullScreen);
            buttons.Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.All(settings.Widgets.Where(w => Settings.HasStyles(w.Kind)), w => Assert.Equal(Expected.Last(), w.Style));
            // The last design is a full-screen desktop design (5.8.0): choosing it switches to full screen, another design back.
            Assert.True(settings.FullScreen); Assert.Equal(1, settings.Columns); Assert.False(settings.Floating);
            mainboard.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Assert.False(settings.FullScreen);
            buttons.Last().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            ((HashSet<WidgetKind>)typeof(SettingsWindow).GetField("expanded", Private)!.GetValue(window)!).Add(WidgetKind.Cpu);
            typeof(SettingsWindow).GetMethod("Build", Private)!.Invoke(window, null);
            var content = (Control)((ScrollViewer)typeof(SettingsWindow).GetField("scroller", Private)!.GetValue(window)!).Content!;
            var separate = Expected.Where(style=>!AioDesigns.Contains(style)).ToArray();
            var choices = content.GetLogicalDescendants().OfType<WrapPanel>()
                .Single(p => p.Children.Count == separate.Length && p.Children.All(c => c is Button));
            Assert.Equal(separate.Select(SettingsWindow.StyleName), choices.Children.OfType<Button>().Select(Name));
            choices.Children.OfType<Button>().Single(b => Name(b) == "Capsule").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(WidgetStyle.Pill, settings.Widgets.Single(w => w.Kind == WidgetKind.Cpu).Style);
            Assert.Equal(Expected.Last(), settings.Widgets.Single(w => w.Kind == WidgetKind.Gpu).Style);
        }
        finally { window.Close(); }
        return true;
    });

    [Fact]
    public void Retired_renderers_use_their_migration_target() => UiHost.Run(() =>
    {
        var settings = new Settings();
        var palette = Palette.For(true, false);
        foreach (var style in Settings.Retired)
        {
            var control = Cards.Create(WidgetKind.Cpu, style, 0, palette, Metrics.For(Density.Fit), settings);
            if (Settings.RemovedLayouts.Contains(style) || style == WidgetStyle.AioMinMax || DarkAioDesigns.WasRemoved(style)) Assert.IsType<AioCompanionTile>(control);
            else Assert.IsType<CpuCard>(control);
        }
        return true;
    });

    sealed class TestPlatform : Lumen.App.Platform
    {
        public override bool IsAdministrator => false;
        public override bool AutostartEnabled => false;
    }
}
