namespace Lumen.Core;

/// <summary>Only the eleven main widget switches have a saved selection per design.</summary>
public static class DesignWidgetSelection
{
    public static bool Main(WidgetKind kind)=>AioDesigns.Switches.Contains(kind)||
        kind is WidgetKind.Clock or WidgetKind.WorldClocks or WidgetKind.Calendar or WidgetKind.Weather;
    private static WidgetStyle Effective(Settings s,WidgetSlot widget)
    {
        if(AioDesigns.Switches.Contains(widget.Kind))
        {
            var overview=s.Widgets.FirstOrDefault(w=>w.Kind==WidgetKind.Overview&&w.Visible&&
                s.EffectivePage(w)==s.EffectivePage(widget)&&AioDesigns.Contains(w.Style));
            if(overview!=null)return overview.Style;
        }
        return widget.Style;
    }
    /// <param name="user">The user ticked or unticked it: designs not set yet follow this choice (6.3.1).</param>
    public static void Remember(Settings settings,WidgetSlot widget,bool user=true)
    {
        if(!Main(widget.Kind))return;
        settings.DesignWidgetChoices??=new();
        var design=Effective(settings,widget);
        if(user)Last(settings,design)[widget.Kind]=widget.Visible;
        if(!settings.DesignWidgetChoices.TryGetValue(design,out var choices)||choices==null)
            settings.DesignWidgetChoices[design]=choices=new();
        choices[widget.Kind]=widget.Visible;
    }
    /// <summary>The last choices for the sidebar designs or, apart from them, for the full-screen designs.</summary>
    private static Dictionary<WidgetKind,bool> Last(Settings settings,WidgetStyle design)=>AioDesigns.Desktop(design)
        ?settings.LastDesktopWidgetChoices??=new():settings.LastWidgetChoices??=new();
    public static void Apply(Settings settings,WidgetStyle design,int register=0,WidgetSlot? only=null)
    {
        var targets=settings.Widgets.Where(w=>only!=null?ReferenceEquals(w,only):
            Settings.HasStyles(w.Kind)&&(register==0||settings.EffectivePage(w)==register)).ToArray();
        var main=only?.Kind==WidgetKind.Overview
            ?settings.Widgets.Where(w=>AioDesigns.Switches.Contains(w.Kind)&&settings.EffectivePage(w)==settings.EffectivePage(only)).ToArray()
            :targets.Where(w=>Main(w.Kind)).ToArray();
        // Capture the active checks before changing styles. Clicking the same design
        // therefore preserves its current edits, and a restart keeps Visible as saved.
        foreach(var widget in main)Remember(settings,widget,user:false);
        foreach(var widget in targets)widget.Style=design;
        foreach(var widget in main)
        {
            var effective=Effective(settings,widget);
            // 6.3.1: "Cooling and mainboard" and "Power and cost" start switched off in the sidebar designs (AIO too) and
            // on in the full-screen designs, where the layout has room for them. A design the user has not set yet takes
            // the user's last choice of the same kind (sidebar or full screen), and only without one this default.
            bool defaultVisible=widget.Kind is not (WidgetKind.Cooling or WidgetKind.Power)||AioDesigns.Desktop(effective);
            if(Last(settings,effective).TryGetValue(widget.Kind,out var last))defaultVisible=last;
            widget.Visible=settings.DesignWidgetChoices.TryGetValue(effective,out var choices)&&choices!=null&&choices.TryGetValue(widget.Kind,out var visible)
                ?visible:defaultVisible;
        }
        settings.AioWidgetSwitches=true;
    }
}
