namespace Lumen.Core;

/// <summary>
/// 6.2: the sidebar changes on its own to the next favourite design, every hour or every day. Only favourites that are
/// sidebar designs take part (the full-screen desktop designs would change the whole placement), and only while the
/// sidebar itself shows a sidebar design.
/// </summary>
public static class FavouriteRotation
{
    /// <summary>The favourites that take part, in the order of the design list.</summary>
    public static List<WidgetStyle> Designs(Settings s) =>
        Settings.Selectable.Where(st => (s.FavouriteDesigns ?? new()).Contains(st.ToString()) && !AioDesigns.Desktop(st)).ToList();

    /// <summary>The design the sidebar shows now (the first visible widget with designs).</summary>
    public static WidgetStyle? Current(Settings s) =>
        s.Widgets.Where(w => w.Visible && Settings.HasStyles(w.Kind)).Select(w => (WidgetStyle?)w.Style).FirstOrDefault();

    /// <summary>Changes to the next favourite when it is time; true when the design changed.</summary>
    public static bool Step(Settings s, DateTime now)
    {
        if (s.FavouriteRotation is not ("hour" or "day")) return false;
        var designs = Designs(s);
        var current = Current(s);
        if (designs.Count < 2 || current == null || AioDesigns.Desktop(current.Value)) return false;
        if (s.LastRotation == null || s.LastRotation > now) { s.LastRotation = now; return false; }
        var gap = s.FavouriteRotation == "hour" ? TimeSpan.FromHours(1) : TimeSpan.FromDays(1);
        if (now - s.LastRotation.Value < gap) return false;
        int at = designs.IndexOf(current.Value);
        var next = designs[(at + 1) % designs.Count];
        DesignWidgetSelection.Apply(s, next);
        s.LastRotation = now;
        return true;
    }
}
