using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>Draft pictures on request (LUMEN_DRAFT_COLS = folder): an AIO design on a 1080p screen in one column as today, and
/// its parts spread over two and three columns.</summary>
public class ColumnDraftShots
{
    [Fact]
    public void Draws_column_drafts_on_request() => UiHost.Run(() =>
    {
        if (Environment.GetEnvironmentVariable("LUMEN_DRAFT_COLS") is not { Length: > 0 } folder) return true;
        Directory.CreateDirectory(folder);
        var style = Enum.Parse<WidgetStyle>(Environment.GetEnvironmentVariable("LUMEN_DRAFT_STYLE") ?? "AioReactorTwinCore");
        var (snap, h) = HardwareVariants.For("demo");
        var parts = new[] { WidgetKind.Cpu, WidgetKind.Gpu, WidgetKind.Memory, WidgetKind.Drives, WidgetKind.Network, WidgetKind.Cooling };
        void Shot(string name, WidgetKind[][] columns)
        {
            int i = 0;
            foreach (var column in columns)
            {
                var s = Settings.Starter(); DesignWidgetSelection.Apply(s, style);
                s.Width = 340; s.FullScreen = false; s.Floating = false; s.Glass = false;
                foreach (var w in s.Widgets.Where(w => parts.Contains(w.Kind))) w.Visible = column.Contains(w.Kind);
                Settings.Normalize(s);
                var view = new SidebarView(s, Palette.For(s, true, null));
                var window = new Window { Width = SidebarView.WindowWidth(s), Height = 1040, Content = view };
                window.Show();
                for (int k = 0; k < 3; k++) { view.Update(snap, h); Dispatcher.UIThread.RunJobs(); }
                using var frame = window.CaptureRenderedFrame();
                frame?.Save(Path.Combine(folder, $"{name}-{i++}.png"));
                window.Close();
            }
        }
        Shot("one", new[] { parts });
        Shot("two", new[] { new[] { WidgetKind.Cpu, WidgetKind.Gpu, WidgetKind.Memory }, new[] { WidgetKind.Drives, WidgetKind.Network, WidgetKind.Cooling } });
        Shot("three", new[] { new[] { WidgetKind.Cpu, WidgetKind.Memory }, new[] { WidgetKind.Gpu, WidgetKind.Cooling }, new[] { WidgetKind.Drives, WidgetKind.Network } });
        return true;
    }, 600);
}
