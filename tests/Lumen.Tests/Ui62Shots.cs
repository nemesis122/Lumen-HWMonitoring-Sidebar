using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>Pictures on request (LUMEN_UI62 = folder): the new widget settings panel, every live background, an AIO design in 2 and 3 columns.</summary>
public class Ui62Shots
{
    [Fact]
    public void Draws_on_request() => UiHost.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("LUMEN_UI62") is not { Length: > 0 } folder) return true;
        Directory.CreateDirectory(folder);
        var (snap, h) = HardwareVariants.For("demo");
        // Settings: Widgets page with the processor opened.
        {
            var s = Settings.Starter(); DesignWidgetSelection.Apply(s, WidgetStyle.AioReactorTwinCore); Settings.Normalize(s);
            typeof(SettingsWindow).GetField("pageIndex", BindingFlags.NonPublic | BindingFlags.Static)!.SetValue(null, 0);
            var win = new SettingsWindow(s, Palette.For(true, false), () => { }, () => new[] { "Demo" }, new IntegratedGraphicsOptionTests.TestPlatform(), snapshot: () => snap);
            ((HashSet<WidgetKind>)typeof(SettingsWindow).GetField("expanded", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(win)!).Add(WidgetKind.Cpu);
            typeof(SettingsWindow).GetMethod("Build", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(win, null);
            win.Height = 1000; win.Show(); for (int i = 0; i < 4; i++) Dispatcher.UIThread.RunJobs();
            using (var f = win.CaptureRenderedFrame()) f?.Save(Path.Combine(folder, "settings-panel.png"));
            win.Close();
        }
        // Live backgrounds.
        foreach (var kind in Settings.LiveBackgrounds.Skip(1))
        {
            var s = Settings.Starter(); DesignWidgetSelection.Apply(s, WidgetStyle.AioLiquidGlass); s.LiveBackground = kind; s.Glass = true; s.Width = 340; Settings.Normalize(s);
            var view = new SidebarView(s, Palette.For(s, true, null));
            var window = new Window { Width = SidebarView.WindowWidth(s), Height = 900, Content = view };
            window.Show();
            for (int k = 0; k < 3; k++) { view.Update(snap, h); Dispatcher.UIThread.RunJobs(); }
            for (int k = 0; k < 40; k++) MotionClock.Step(1.0 / 30);
            Dispatcher.UIThread.RunJobs();
            using (var f = window.CaptureRenderedFrame()) f?.Save(Path.Combine(folder, $"live-{kind}.png"));
            window.Close();
        }
        // Essentials filling the height.
        foreach (var style in new[] { WidgetStyle.AioLavaLamp, WidgetStyle.AioReactorTwinCore, WidgetStyle.AioLiquidGlass, WidgetStyle.Standard })
        {
            var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style); s.Essentials = true; s.EssentialsLarge = true; s.Width = 340; Settings.Normalize(s);
            var view = new SidebarView(s, Palette.For(s, true, null));
            var window = new Window { Width = SidebarView.WindowWidth(s), Height = 1040, Content = view };
            window.Show();
            for (int k = 0; k < 3; k++) { view.Update(snap, h); Dispatcher.UIThread.RunJobs(); }
            
            using (var f = window.CaptureRenderedFrame()) f?.Save(Path.Combine(folder, $"ess-{style}.png"));
            window.Close();
        }
        // AIO in columns.
        foreach (int columns in new[] { 1, 2, 3 })
        {
            var s = Settings.Starter(); DesignWidgetSelection.Apply(s, WidgetStyle.AioReactorTwinCore); s.Columns = columns; s.Width = 340; Settings.Normalize(s);
            var view = new SidebarView(s, Palette.For(s, true, null));
            var window = new Window { Width = SidebarView.WindowWidth(s), Height = 1040, Content = view };
            window.Show();
            for (int k = 0; k < 3; k++) { view.Update(snap, h); Dispatcher.UIThread.RunJobs(); }
            using (var f = window.CaptureRenderedFrame()) f?.Save(Path.Combine(folder, $"aio-{columns}.png"));
            window.Close();
        }
        return true;
    }, 600);
}
