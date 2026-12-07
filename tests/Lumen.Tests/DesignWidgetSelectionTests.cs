using System.Text.Json;
using Lumen.Core;
using Xunit;

public class DesignWidgetSelectionTests
{
    static WidgetKind[] Selected(Settings settings)=>settings.Widgets.Where(w=>DesignWidgetSelection.Main(w.Kind)&&w.Visible).Select(w=>w.Kind).Order().ToArray();
    static readonly WidgetKind[] Normal={WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Drives,WidgetKind.Network,
        WidgetKind.Clock,WidgetKind.WorldClocks,WidgetKind.Calendar,WidgetKind.Weather};
    [Fact]
    public void Every_new_design_starts_with_the_correct_main_widgets()
    {
        var s=Settings.Starter();
        foreach(var design in new[]{WidgetStyle.MeasureTape,WidgetStyle.AioMainboardCores,WidgetStyle.Table,WidgetStyle.AioPrecision,WidgetStyle.AioMainboardDesktop,WidgetStyle.AioDeskShowcase})
        {
            DesignWidgetSelection.Apply(s,design);
            // 6.3.1: Cooling and Power start off in the sidebar designs (AIO too) and on in the full-screen designs.
            var expected=AioDesigns.Desktop(design)?Normal.Concat(new[]{WidgetKind.Cooling,WidgetKind.Power}):Normal;
            Assert.Equal(expected.Order(),Selected(s));
        }
    }
    [Fact]
    public void A_design_restores_its_own_checks_after_other_designs_and_a_restart()
    {
        var s=Settings.Starter();DesignWidgetSelection.Apply(s,WidgetStyle.AioMainboardCores);
        s.Widgets.Single(w=>w.Kind==WidgetKind.Cooling).Visible=false;
        s.Widgets.Single(w=>w.Kind==WidgetKind.Network).Visible=false;
        var coreChoice=Selected(s);
        DesignWidgetSelection.Apply(s,WidgetStyle.MeasureTape);Assert.Equal(Normal.Order(),Selected(s));
        s.Widgets.Single(w=>w.Kind==WidgetKind.Clock).Visible=false;var tapeChoice=Selected(s);
        s=Settings.Normalize(JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(s,Settings.Json),Settings.Json)!);
        Assert.Equal(tapeChoice,Selected(s));
        DesignWidgetSelection.Apply(s,WidgetStyle.AioMainboardCores);Assert.Equal(coreChoice,Selected(s));
        DesignWidgetSelection.Apply(s,WidgetStyle.Table);Assert.Equal(Normal.Order(),Selected(s));
        DesignWidgetSelection.Apply(s,WidgetStyle.MeasureTape);Assert.Equal(tapeChoice,Selected(s));
    }
    [Fact]
    public void Same_design_preserves_active_edits_and_extras_and_subsensors_are_not_reset()
    {
        var s=Settings.Starter();DesignWidgetSelection.Apply(s,WidgetStyle.AioMainboardCores);
        var cpu=s.Widgets.Single(w=>w.Kind==WidgetKind.Cpu);cpu.Visible=false;cpu.HiddenSensors.Add("cpu.clock");
        var fps=s.Widgets.Single(w=>w.Kind==WidgetKind.Fps);fps.Visible=true;
        DesignWidgetSelection.Apply(s,WidgetStyle.AioMainboardCores);Assert.False(cpu.Visible);
        DesignWidgetSelection.Apply(s,WidgetStyle.Table);Assert.True(cpu.Visible);Assert.True(fps.Visible);Assert.Contains("cpu.clock",cpu.HiddenSensors);
        Assert.All(s.DesignWidgetChoices.Values,choices=>Assert.All(choices.Keys,k=>Assert.True(DesignWidgetSelection.Main(k))));
    }
    [Fact]
    public void Register_only_selection_keeps_the_other_register_and_widget_order()
    {
        var s=Settings.Starter();var before=s.Widgets.Where(w=>w.Page==2).Select(w=>(w.Kind,w.Visible,w.Style)).ToArray();
        var order=s.Widgets.Select(w=>w.Kind).ToArray();
        DesignWidgetSelection.Apply(s,WidgetStyle.AioMainboardCores,1);
        Assert.Equal(5,s.Widgets.Count(w=>w.Page==1&&w.Visible));
        Assert.Equal(before,s.Widgets.Where(w=>w.Page==2).Select(w=>(w.Kind,w.Visible,w.Style)));
        Assert.Equal(order,s.Widgets.Select(w=>w.Kind));
    }
    [Fact]
    public void Explicit_overview_design_remembers_the_hardware_it_controls()
    {
        var s=Settings.Starter();var overview=s.Widgets.Single(w=>w.Kind==WidgetKind.Overview);overview.Visible=true;
        DesignWidgetSelection.Apply(s,WidgetStyle.AioMainboardCores,only:overview);
        Assert.All(s.Widgets.Where(w=>AioDesigns.Switches.Contains(w.Kind)),w=>Assert.Equal(w.Kind is not (WidgetKind.Cooling or WidgetKind.Power),w.Visible));
        var cooling=s.Widgets.Single(w=>w.Kind==WidgetKind.Cooling);cooling.Visible=false;DesignWidgetSelection.Remember(s,cooling);
        DesignWidgetSelection.Apply(s,WidgetStyle.Table,only:overview);
        DesignWidgetSelection.Apply(s,WidgetStyle.AioMainboardCores,only:overview);Assert.False(cooling.Visible);
    }
    /// <summary>6.3.1: a choice carries over to the designs not set yet: switched on in one sidebar design, Cooling and
    /// Power are on in the next sidebar design; switched off again, off. The full-screen designs keep their own (on by
    /// default), a design set before keeps its own, and all of it survives a restart.</summary>
    [Fact]
    public void A_choice_carries_over_to_the_next_design_of_the_same_kind()
    {
        bool On(Settings x,WidgetKind k)=>x.Widgets.Single(w=>w.Kind==k).Visible;
        void Set(Settings x,WidgetKind k,bool v){var w=x.Widgets.Single(y=>y.Kind==k);w.Visible=v;DesignWidgetSelection.Remember(x,w);}
        var s=Settings.Starter();DesignWidgetSelection.Apply(s,WidgetStyle.AioMainboardCores);
        Assert.False(On(s,WidgetKind.Cooling));Assert.False(On(s,WidgetKind.Power));
        DesignWidgetSelection.Apply(s,WidgetStyle.AioPrecision);var precision=Selected(s);   // visited: keeps this
        DesignWidgetSelection.Apply(s,WidgetStyle.AioMainboardCores);
        Set(s,WidgetKind.Cooling,true);Set(s,WidgetKind.Power,true);
        foreach(var design in new[]{WidgetStyle.CaseAmdEdition,WidgetStyle.AioGlassTubes,WidgetStyle.Table})
        {
            DesignWidgetSelection.Apply(s,design);
            Assert.True(On(s,WidgetKind.Cooling),design.ToString());Assert.True(On(s,WidgetKind.Power),design.ToString());
        }
        DesignWidgetSelection.Apply(s,WidgetStyle.AioPrecision);Assert.Equal(precision,Selected(s));
        Set(s,WidgetKind.Cooling,false);Set(s,WidgetKind.Power,false);
        // Full screen: its own default (on), not the sidebar's choice; and the other way round.
        DesignWidgetSelection.Apply(s,WidgetStyle.AioDeskShowcase);
        Assert.True(On(s,WidgetKind.Cooling));Set(s,WidgetKind.Power,false);
        DesignWidgetSelection.Apply(s,WidgetStyle.AioDeskTower);Assert.True(On(s,WidgetKind.Cooling));Assert.False(On(s,WidgetKind.Power));
        s=Settings.Normalize(JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(s,Settings.Json),Settings.Json)!);
        DesignWidgetSelection.Apply(s,WidgetStyle.AioLavaLamp);
        Assert.False(On(s,WidgetKind.Cooling));Assert.False(On(s,WidgetKind.Power));
        DesignWidgetSelection.Apply(s,WidgetStyle.AioDeskHero);Assert.True(On(s,WidgetKind.Cooling));Assert.False(On(s,WidgetKind.Power));
    }
    /// <summary>6.3.1: Cooling and Power saved as on in sidebar designs by an older version are forgotten once; the
    /// full-screen designs and the other widgets keep their saved choices.</summary>
    [Fact]
    public void Older_cooling_and_power_choices_of_sidebar_designs_are_forgotten_once()
    {
        var s=Settings.Starter();
        s.DesignWidgetChoices[WidgetStyle.AioPrecision]=new(){[WidgetKind.Cooling]=true,[WidgetKind.Power]=true,[WidgetKind.Network]=false};
        s.DesignWidgetChoices[WidgetStyle.AioDeskShowcase]=new(){[WidgetKind.Cooling]=false};
        var json=System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(s,Settings.Json))!.AsObject();json.Remove("CoolingPowerDefault631");
        s=Settings.Normalize(JsonSerializer.Deserialize<Settings>(json.ToJsonString(),Settings.Json)!);
        DesignWidgetSelection.Apply(s,WidgetStyle.AioPrecision);
        Assert.False(s.Widgets.Single(w=>w.Kind==WidgetKind.Cooling).Visible);Assert.False(s.Widgets.Single(w=>w.Kind==WidgetKind.Power).Visible);
        Assert.False(s.Widgets.Single(w=>w.Kind==WidgetKind.Network).Visible);
        DesignWidgetSelection.Apply(s,WidgetStyle.AioDeskShowcase);Assert.False(s.Widgets.Single(w=>w.Kind==WidgetKind.Cooling).Visible);
        // Once only: a choice made afterwards stays after the next start.
        DesignWidgetSelection.Apply(s,WidgetStyle.AioPrecision);var c=s.Widgets.Single(w=>w.Kind==WidgetKind.Cooling);c.Visible=true;DesignWidgetSelection.Remember(s,c);
        s=Settings.Normalize(JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(s,Settings.Json),Settings.Json)!);
        DesignWidgetSelection.Apply(s,WidgetStyle.Table);DesignWidgetSelection.Apply(s,WidgetStyle.AioPrecision);
        Assert.True(s.Widgets.Single(w=>w.Kind==WidgetKind.Cooling).Visible);
    }
}
