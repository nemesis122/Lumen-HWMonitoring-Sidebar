using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

/// <summary>
/// 6.3.1: the lower part of the new glass designs in glass (draft 33, the user's choice; on by default, "Lower part" in
/// Customise switches back to the standard panels): the cores as a bundle of tubes, every detail value with a lying tube,
/// the history in a glass tank, the memory as a lying cylinder, the drives as bottles and the network as two flowing pipes,
/// all in frosted panels with a glowing edge. The top of every design stays as it is.
/// </summary>
public sealed partial class AioTile
{
    /// <summary>6.3.1: size of the drawing at the top of the new 6.3.1 designs and the Glass Editions (times the widget's Graphics size).</summary>
    /// (6.3.1, the user's choice: 85 % in the new designs and the Glass Editions, so the larger values below get room.)
    private double TopG => (settings.ActiveWidget?.Graphics ?? 1) * (NeoDesigns.GlassEdition(neo.Style) ? .92 : NeoDesigns.GlassParts(neo.Style) ? .85 : 1);   // the Glass Editions keep the names in their drawings readable (at least 9 px)
    private bool GlassLower => (Moving && Fam >= NeoDesigns.Family.Hourglass || NeoDesigns.GlassEdition(neo.Style)) && settings.GlassParts;
    /// <summary>6.3.1: the Rig Red Glass Editions keep their red: the core tubes are tinted red.</summary>
    private Color? GlassCoreTint => GlassLower && RigRed ? Color.Parse("#FF2A2A") : null;
    /// <summary>6.3.1: cores as glass tubes in the designs with their own core bars (Glass Editions).</summary>
    private AioCoreBars GlassCores() => new(nInk, nLabel, nTrack) { Loads = lastCoreLoads, Tubes = true, Tint = GlassCoreTint, Tag = "graphic" };

    /// <summary>6.3.1: a label and a large value (the glass lower part shows its values bigger, the user's wish).</summary>
    private Control GKV(AioReading r, string? caption = null)
    {
        caption ??= Cyber ? PanelCaption(r) : RefLabel(r);
        var row = Ui.Columns("Auto,*", NText(Upper ? caption.ToUpperInvariant() : caption, 12.5, nLabel), FitRight(NV(r, 17))); row.ColumnSpacing = 8;
        return row;
    }

    /// <summary>A label and value with a thin lying tube below that fills to the reading.</summary>
    private Control GlassKV(AioReading r, string? caption = null)
    {
        var row = GKV(r, caption);
        if (r.Fraction is not double) return row;
        var tube = new ArtThinTube(GlassTint(r)) { Height = 7, Margin = new Thickness(0, 2, 0, 1) };
        tube.Set(r.Fraction); watchers.Add((r.Key, x => tube.Set(x?.Fraction)));
        return Stack(0, row, new Border { Child = tube, Tag = "graphic" });
    }

    private Color GlassTint(AioReading r) => NAcc(r.Group switch { "GPU" => 1, "System" => 2, "Drives" => 3, "Network" => 2, _ => 0 });

    /// <summary>A history chart inside a glass tank.</summary>
    private Control GlassTank(Control plot) => new Border
    {
        CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), BorderBrush = Palette.Brush(Color.FromArgb(80, 255, 255, 255)),
        Background = Palette.Brush(Color.FromArgb(10, 255, 255, 255)), Padding = new Thickness(3, 4, 3, 2), ClipToBounds = true, Child = plot, Margin = new Thickness(0, 3, 0, 0)
    };

    /// <summary>Frosted panel with a glowing edge in the part's colour.</summary>
    private void GlassPanel(Border panel, Color part)
    {
        panel.CornerRadius = new CornerRadius(16);
        panel.Background = BlackDraw.V(SeeThrough(Color.FromArgb(255, 22, 26, 34)), SeeThrough(Color.FromArgb(255, 12, 14, 19)));
        panel.BorderThickness = new Thickness(1.4);
        panel.BorderBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = { new(BlackDraw.A(part, .9), 0), new(Color.FromArgb(40, 255, 255, 255), .5), new(BlackDraw.A(part, .6), 1) }
        };
    }

    /// <summary>Memory: a large lying glass cylinder filled to the used share, the amount inside.</summary>
    private void GlassMemory(HashSet<string> top)
    {
        var ram = R("ram", "System");
        var more = Rs("System").Where(r => r.Key.StartsWith("aio.system.ram.") && !AioReadings.IsGraphKey(r.Key)).ToArray();
        if (ram == null && more.Length == 0) return;
        var body = Stack(6);
        if (ram != null)
        {
            double g = settings.ActiveWidget?.Graphics ?? 1;
            var cyl = new ArtGlassCylinder(NAcc(2), 4, lying: true) { Height = 50 * g };
            cyl.Set(ram.Fraction); watchers.Add((ram.Key, x => cyl.Set(x?.Fraction)));
            var amount = NText(Amount(ram), 15, Colors.White, false, true); formats[amount] = Amount; AddField(ram.Key, amount);
            amount.HorizontalAlignment = HorizontalAlignment.Center; amount.VerticalAlignment = VerticalAlignment.Center;
            amount.Effect = new Avalonia.Media.DropShadowEffect { BlurRadius = 5, OffsetY = 1, OffsetX = 0, Color = Color.FromArgb(230, 0, 0, 0) };
            body.Children.Add(new Grid { Children = { new Border { Child = cyl, Tag = "graphic" }, Fit(amount) } });
            if (NHistory(ram) is { } plot) body.Children.Add(plot);
        }
        foreach (var r in more) body.Children.Add(GlassKV(r));
        content.Children.Add(NPanel(T("MEM_ALLOC", "Memory"), body, null, 2));
    }

    /// <summary>Drives: a glass bottle per drive filled to the used share; bubbles rise faster while it reads and writes.</summary>
    private void GlassDrives(HashSet<string> top)
    {
        var drives = PartDrives();
        if (drives.Length == 0) return;
        double g = settings.ActiveWidget?.Graphics ?? 1;
        var blocks = new List<Control>();
        foreach (var d in drives)
        {
            var name = NText(AioReadings.DriveName(snapshot, d.Id), 13.5, nInk, true); name.TextTrimming = TextTrimming.CharacterEllipsis;
            var info = Stack(2, name);
            if (DriveModel(d.Id) is { Length: > 0 } m) { var model = NText(m, 9.5, nLabel); model.TextTrimming = TextTrimming.CharacterEllipsis; info.Children.Add(model); }
            if (d.Temp != null && !top.Contains(d.Temp.Key)) info.Children.Add(GKV(d.Temp));
            var rates = d.Rows.Where(r => !r.Key.EndsWith(".used")).ToArray();
            foreach (var r in rates) info.Children.Add(GKV(r));
            var used = d.Rows.FirstOrDefault(r => r.Key.EndsWith(".used"));
            if (used != null) info.Children.Add(FitLeft(NV(used, 17)));
            var bottle = new ArtShapeVessel(NAcc(3), blocks.Count, GlassShape.Bottle) { Width = 46 * g, Height = 64 * g, VerticalAlignment = VerticalAlignment.Top };
            if (used != null) { bottle.Set(used.Fraction); watchers.Add((used.Key, x => bottle.Set(x?.Fraction))); } else bottle.Set(.3);
            void Busy(AioReading? _) => bottle.Activity = Math.Clamp(rates.Sum(r => r.Number is double n && n > 0 ? Math.Log10(n + 1) / 8 : 0), .05, 1);
            Busy(null); foreach (var r in rates) watchers.Add((r.Key, Busy));
            if (settings.EssentialsNow && info.Children.Count == 1) continue;
            var row = Ui.Columns("Auto,*", new Border { Child = bottle, Tag = "graphic" }, info); row.ColumnSpacing = 10;
            blocks.Add(row);
        }
        if (blocks.Count == 0) return;
        content.Children.Add(NPanel(T("STORAGE_ARRAY", "Storage"), NGrid(blocks, 1, 12), null, 3));   // one drive a row: room for large values
    }

    /// <summary>Network: download and upload as glass pipes in which the liquid runs faster with the traffic.</summary>
    private void GlassNetwork(HashSet<string> top)
    {
        var net = Rs("Network").Where(r => !top.Contains(r.Key)).ToArray();
        if (net.Length == 0) return;
        var down = net.FirstOrDefault(r => r.Key.EndsWith(".down")); var up = net.FirstOrDefault(r => r.Key.EndsWith(".up"));
        var link = net.FirstOrDefault(r => r.Key.EndsWith(".link"));
        var body = Stack(6);
        foreach (var r in net.Where(r => r != link))
        {
            string caption = r == down ? (Upper ? "DL" : L.T("Download")) : r == up ? (Upper ? "UP" : L.T("Upload")) : RefLabel(r);
            var label = NText(Upper ? caption.ToUpperInvariant() : caption, 12.5, nLabel); label.Width = Upper ? 32 : 72; label.VerticalAlignment = VerticalAlignment.Center;
            var pipe = new ArtFlowPipe(r == up ? NAcc(2) : NAcc(1), body.Children.Count) { Height = 14, VerticalAlignment = VerticalAlignment.Center };
            void Rate(AioReading? x) { double f = Flow(x); pipe.Activity = f; pipe.Set(f); }
            Rate(r); watchers.Add((r.Key, Rate));
            var value = FitRight(NV(r, 17)); value.MaxWidth = 112; value.HorizontalAlignment = HorizontalAlignment.Right; value.VerticalAlignment = VerticalAlignment.Center;
            // The value shares the row with the pipe (and shrinks in a narrow sidebar) instead of a fixed width that could leave the card.
            var line = Ui.Columns("Auto,*,1.6*", label, new Border { Child = pipe, Tag = "graphic" }, value); line.ColumnSpacing = 8;
            body.Children.Add(line);
        }
        if (link != null) body.Children.Add(GKV(link, Upper ? "LINK" : L.T("Link")));
        var first = down ?? up;
        if (first != null && AioReadings.Graphs(settings, first.Key))
            body.Children.Add(GlassTank(HistoryPlot(first, 36, "area", NB, first == down ? up : null)));
        content.Children.Add(NPanel(T("NET_UPLINK", "Network"), body, null, 2));
    }
}

/// <summary>A thin lying glass tube that fills from the left to the reading; a light runs along it.</summary>
public sealed class ArtThinTube : ArtMotion
{
    public ArtThinTube(Color colour) : base(colour, 1, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 10 || h < 3) return;
        var tube = new RectangleGeometry(new Rect(0, 0, w, h), h / 2, h / 2);
        c.DrawGeometry(Palette.Brush(Color.FromArgb(18, 255, 255, 255)), null, tube);
        double f = w * Math.Clamp(Level, 0, 1);
        if (f > 1)
            using (c.PushGeometryClip(tube))
            {
                c.DrawRectangle(BlackDraw.V(Iso3D.Lighter(Color, .35), Iso3D.Darker(Color, .3)), null, new Rect(0, 0, f, h));
                double x = f * ((Phase * .12) % 1);
                c.DrawEllipse(Iso3D.Glow(Colors.White, .7), null, new Point(x, h / 2), h * 1.6, h * .5);
            }
        c.DrawGeometry(null, new Pen(Palette.Brush(Color.FromArgb(95, 255, 255, 255)), 1), tube);
    }
}

/// <summary>A lying glass pipe: liquid segments run through it, faster with the traffic (Activity).</summary>
public sealed class ArtFlowPipe : ArtMotion
{
    public ArtFlowPipe(Color colour, int seed) : base(colour, seed, 0) { }
    public override void Render(DrawingContext c)
    {
        double w = Bounds.Width, h = Bounds.Height; if (w < 20 || h < 6) return;
        var pipe = new RectangleGeometry(new Rect(0, 0, w, h), h / 2, h / 2);
        c.DrawGeometry(Palette.Brush(Color.FromArgb(16, 255, 255, 255)), null, pipe);
        using (c.PushGeometryClip(pipe))
        {
            double seg = h * 1.6, gap = h * .7, step = seg + gap, off = (Run(.15, 1.2) * h) % step;   // calm: slow at low traffic, faster under load
            var fill = BlackDraw.V(Iso3D.Lighter(Color, .3), Iso3D.Darker(Color, .25));
            for (double x = -step + off; x < w; x += step) c.DrawRectangle(fill, null, new Rect(x, 2, seg, h - 4), (h - 4) / 2, (h - 4) / 2);
            c.DrawRectangle(Palette.Brush(Color.FromArgb(40, 255, 255, 255)), null, new Rect(0, 1, w, h * .3));
        }
        c.DrawGeometry(null, new Pen(Palette.Brush(Color.FromArgb(110, 255, 255, 255)), 1), pipe);
    }
}
