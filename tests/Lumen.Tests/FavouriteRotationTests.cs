using Lumen.App;
using Lumen.Core;
using Xunit;

/// <summary>6.2: the sidebar changes on its own to the next favourite; the phone can show its own design.</summary>
public class FavouriteRotationTests
{
    private static Settings With(params WidgetStyle[] favourites)
    {
        var s = Settings.Starter();
        s.FavouriteDesigns = favourites.Select(f => f.ToString()).ToList();
        Settings.Normalize(s);
        DesignWidgetSelection.Apply(s, favourites[0]);
        return s;
    }

    [Fact]
    public void Off_never_changes_the_design()
    {
        var s = With(WidgetStyle.AioLiquidGlass, WidgetStyle.AioGlassTubes);
        var now = new DateTime(2026, 12, 5, 10, 0, 0);
        Assert.False(FavouriteRotation.Step(s, now));
        Assert.False(FavouriteRotation.Step(s, now.AddDays(3)));
        Assert.Equal(WidgetStyle.AioLiquidGlass, FavouriteRotation.Current(s));
    }

    [Fact]
    public void Every_hour_goes_round_the_favourites()
    {
        var s = With(WidgetStyle.AioLiquidGlass, WidgetStyle.AioGlassTubes, WidgetStyle.AioLavaLamp);
        s.FavouriteRotation = "hour";
        var t = new DateTime(2026, 12, 5, 10, 0, 0);
        Assert.False(FavouriteRotation.Step(s, t));                    // the first call only starts the clock
        Assert.False(FavouriteRotation.Step(s, t.AddMinutes(59)));
        var seen = new List<WidgetStyle?>();
        for (int i = 1; i <= 3; i++) { Assert.True(FavouriteRotation.Step(s, t.AddHours(i))); seen.Add(FavouriteRotation.Current(s)); }
        Assert.Equal(3, seen.Distinct().Count());
        Assert.Equal(WidgetStyle.AioLiquidGlass, seen[^1]);           // round and back to the start
        Assert.True(s.Widgets.Where(w => w.Visible && Settings.HasStyles(w.Kind)).All(w => w.Style == WidgetStyle.AioLiquidGlass));
    }

    [Fact]
    public void Every_day_waits_a_day_and_full_screen_designs_stay_out()
    {
        var desk = Settings.Selectable.First(AioDesigns.Desktop);
        var s = With(WidgetStyle.AioLiquidGlass, WidgetStyle.AioGlassTubes, desk);
        s.FavouriteRotation = "day";
        Assert.DoesNotContain(desk, FavouriteRotation.Designs(s));
        var t = new DateTime(2026, 12, 5, 10, 0, 0);
        FavouriteRotation.Step(s, t);
        Assert.False(FavouriteRotation.Step(s, t.AddHours(23)));
        Assert.True(FavouriteRotation.Step(s, t.AddDays(1)));
        Assert.Equal(WidgetStyle.AioGlassTubes, FavouriteRotation.Current(s));
        Assert.True(FavouriteRotation.Step(s, t.AddDays(2)));
        Assert.Equal(WidgetStyle.AioLiquidGlass, FavouriteRotation.Current(s));
    }

    [Fact]
    public void One_favourite_or_a_full_screen_sidebar_does_not_rotate()
    {
        var s = With(WidgetStyle.AioLiquidGlass); s.FavouriteRotation = "hour";
        var t = new DateTime(2026, 12, 5);
        FavouriteRotation.Step(s, t);
        Assert.False(FavouriteRotation.Step(s, t.AddHours(5)));
        var desk = Settings.Selectable.First(AioDesigns.Desktop);
        var d = With(desk, WidgetStyle.AioLiquidGlass, WidgetStyle.AioGlassTubes); d.FavouriteRotation = "hour";
        FavouriteRotation.Step(d, t);
        Assert.False(FavouriteRotation.Step(d, t.AddHours(5)));
    }

    [Fact]
    public void Unknown_values_are_reset()
    {
        var s = Settings.Starter(); s.FavouriteRotation = "weekly"; s.PhoneDesign = "Nonsense";
        Settings.Normalize(s);
        Assert.Equal("off", s.FavouriteRotation); Assert.Equal("", s.PhoneDesign);
        s.PhoneDesign = Settings.Selectable.First(AioDesigns.Desktop).ToString(); Settings.Normalize(s);
        Assert.Equal("", s.PhoneDesign);                                  // full-screen designs do not fit a phone column
        s.PhoneDesign = "AioLavaLamp"; Settings.Normalize(s);
        Assert.Equal("AioLavaLamp", s.PhoneDesign);
    }

    [Fact]
    public void The_phone_copy_has_its_design_in_one_column_and_leaves_the_sidebar_alone()
    {
        var s = Settings.Starter(); s.FullScreen = false; s.Edge = Edge.Right; s.Columns = 2;
        Assert.Null(PhoneLink.PhoneSettings(s));                           // same as sidebar
        var before = System.Text.Json.JsonSerializer.Serialize(s);
        s.PhoneDesign = "AioLavaLamp";
        var phone = PhoneLink.PhoneSettings(s)!;
        Assert.True(phone.Widgets.Where(w => Settings.HasStyles(w.Kind)).All(w => w.Style == WidgetStyle.AioLavaLamp));
        Assert.Equal(1, phone.Columns); Assert.Equal(Edge.Left, phone.Edge); Assert.False(phone.FullScreen);
        s.PhoneDesign = "";
        Assert.Equal(before, System.Text.Json.JsonSerializer.Serialize(s));
    }
}
