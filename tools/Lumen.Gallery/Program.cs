using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Lumen.App;
using Lumen.Core;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

string output=Path.GetFullPath(args.FirstOrDefault()??"docs/images/styles-3.0.0");
Directory.CreateDirectory(output);
AppBuilder.Configure<GalleryApp>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions{UseHeadlessDrawing=false}).WithInterFont().SetupWithoutStarting();
Motion.Enabled=false;L.Use("en");Ui.UseFont("inter");
using var source=new DemoSource();var history=new History();Snapshot snapshot=source.Read();
for(int i=0;i<160;i++){snapshot=source.Read();history.Record(snapshot);}
var styles=Settings.Selectable.ToArray();
string version=typeof(Settings).Assembly.GetName().Version!.ToString(3);
string Name(WidgetStyle style)=>style.ToString();
Control Card(WidgetStyle style,Palette palette) {
    var settings=new Settings{Language="en",Glass=false,ShowNames=true};
    var card=Cards.Create(WidgetKind.Cpu,style,0,palette,Metrics.For(Density.Fit),settings);
    ((IWidget)card).Update(snapshot,history);return card;
}
void Save(Control content,string name,double width,double? height=null,Palette? theme=null) {
    content.Measure(new Size(width,double.PositiveInfinity));
    double h=height??Math.Max(1,Math.Ceiling(content.DesiredSize.Height));
    var window=new Window{Content=content,Width=width,Height=h,Background=Palette.Brush((theme??Palette.For(true,false)).Surface)};
    window.Show();
    if(!height.HasValue) for(int pass=0;pass<3;pass++){Dispatcher.UIThread.RunJobs();window.CaptureRenderedFrame();content.InvalidateMeasure();content.Measure(new Size(width,double.PositiveInfinity));double measured=Math.Ceiling(content.DesiredSize.Height)+20;if(Math.Abs(window.Height-measured)<1)break;window.Height=measured;}
    for(int i=0;i<3;i++){Dispatcher.UIThread.RunJobs();window.CaptureRenderedFrame();}
    using var image=window.CaptureRenderedFrame()??throw new InvalidOperationException("No rendered frame: "+name);
    image.Save(Path.Combine(output,name+".png"));window.Close();
}
if(args.Contains("--settings-shots")) {
    // Every settings page as a picture; the Appearance page once per motion level, with the place of the Motion row.
    L.Use("en");Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;
    var flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    void Shot(Settings st,int page,string file,bool find){
        var win=new SettingsWindow(st,Palette.For(st,true,null),()=>Settings.Normalize(st),()=>new[]{"Demo"},new GalleryPlatform(),snapshot:()=>snapshot);
        typeof(SettingsWindow).GetField("pageIndex",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,page);
        win.Height=1500;win.Show();typeof(SettingsWindow).GetMethod("Build",flags)!.Invoke(win,null);
        for(int j=0;j<6;j++)Dispatcher.UIThread.RunJobs();
        using var frame=win.CaptureRenderedFrame()!;frame.Save(Path.Combine(output,file+".png"));
        if(find){var t=win.GetLogicalDescendants().OfType<TextBlock>().FirstOrDefault(x=>x.Text=="Motion");
            if(t!=null){var row=(Control)(t.Parent is Control pc?pc:t);var pt=row.TranslatePoint(new Point(0,0),win)??new Point();File.WriteAllText(Path.Combine(output,file+".txt"),$"{(int)pt.X} {(int)pt.Y} {(int)row.Bounds.Width} {(int)row.Bounds.Height}");}}
        Console.WriteLine(file+" "+win.Bounds.Width+"x"+win.Bounds.Height);win.Close();
    }
    if(Environment.GetEnvironmentVariable("LUMEN_PHONESHOTS")=="1"){
        // 6.2: the Extras page with the phone link on, and the picture a phone really gets from the server.
        SettingsWindow.PhoneAddressForPreview="http://192.168.1.23:8765";
        var st=Settings.Starter();st.PhoneEnabled=true;st.PhonePin="4827";st.FavouriteDesigns=new(){"AioLavaLamp","AioLiquidGlass"};st.PhoneDesign="AioLavaLamp";Shot(st,4,"phone-extras",false);
        st.FavouriteRotation="day";Shot(st,0,"fav-rotation",false);
        st.PhonePort=18765;var link=new PhoneLink(st,()=>{});link.Apply();link.Refresh(Palette.For(st,true,null),snapshot,history);
        for(int j=0;j<8;j++)Dispatcher.UIThread.RunJobs();
        File.WriteAllBytes(Path.Combine(output,"phone-own-design.png"),PhoneLink.Picture(link.PhoneView!)!);link.Dispose();
        var ds=Settings.Starter();var view=new SidebarView(ds,Palette.For(ds,true,null));
        var window=new Window{Content=view,Width=360,Height=1000};window.Show();view.Update(snapshot,history);
        for(int j=0;j<6;j++)Dispatcher.UIThread.RunJobs();
        var pic=PhoneLink.Picture(view);var server=new PhoneServer(()=>pic,()=>"4827",()=>false);server.Start(0);
        var cookies=new System.Net.CookieContainer();
        using(var http=new HttpClient(new HttpClientHandler{CookieContainer=cookies,UseProxy=false}){BaseAddress=new Uri($"http://127.0.0.1:{server.Port}")}){
            http.PostAsync("/pin",new FormUrlEncodedContent(new Dictionary<string,string>{["pin"]="4827"})).GetAwaiter().GetResult();
            File.WriteAllText(Path.Combine(output,"phone-page.html"),http.GetStringAsync("/").GetAwaiter().GetResult());
            File.WriteAllBytes(Path.Combine(output,"phone-frame.png"),http.GetByteArrayAsync("/frame").GetAwaiter().GetResult());}
        server.Dispose();window.Close();return;}
    if(Environment.GetEnvironmentVariable("LUMEN_FAVSHOTS")=="1"){
        // 6.2: the design list with favourites, then with a search.
        var st=Settings.Starter();st.FavouriteDesigns=new(){"AioLiquidGlass","AioGlassTubes","AioLavaLamp","AioHologramPads","AioIsometricCoreRed","AioPrismGold"};
        typeof(SettingsWindow).GetField("designQuery",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,"");Shot(st,0,"fav-list",false);
        typeof(SettingsWindow).GetField("designQuery",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,"glass");Shot(st,0,"fav-search",false);
        typeof(SettingsWindow).GetField("designQuery",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,"");return;}
    for(int pg=0;pg<6;pg++){var st=Settings.Starter();Shot(st,pg,$"page{pg}",false);}
    foreach(var level in new[]{"off","subtle","full"}){var st=Settings.Starter();st.MotionLevel=level;Shot(st,1,"motion-"+level,true);}
    return;
}
if(args.Contains("--tall-cards")) {
    // Each listed design as one sidebar card (all sensors), full height, for column mockups.
    L.Use("en");Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;Motion.Enabled=true;MotionClock.Animate=true;MotionClock.BatteryProbe=()=>false;
    var dark=Palette.For(true,false);int cw=int.Parse(Environment.GetEnvironmentVariable("LUMEN_W")??"340");
    foreach(var name in Environment.GetEnvironmentVariable("LUMEN_ANIM")!.Split(',')){
        var src=new DemoSource();var hist=new History();for(int i=0;i<120;i++)hist.Record(src.Read());
        var vs=new Settings{Language="en",Glass=false,ShowNames=true};
        var card=Cards.Create(WidgetKind.Overview,Enum.Parse<WidgetStyle>(name),0,dark,Metrics.For(Density.Fit),vs);((IWidget)card).Update(src.Read(),hist);
        var host=new Border{Width=cw,Background=Palette.Brush(dark.Surface),Child=card,VerticalAlignment=VerticalAlignment.Top};
        double sc=double.Parse(Environment.GetEnvironmentVariable("LUMEN_SCALE")??"1",System.Globalization.CultureInfo.InvariantCulture);
        var window=new Window{Content=new Border{Background=Palette.Brush(dark.Surface),Child=new LayoutTransformControl{LayoutTransform=new ScaleTransform(sc,sc),Child=host,VerticalAlignment=VerticalAlignment.Top,HorizontalAlignment=HorizontalAlignment.Left}},Width=cw*sc,Height=6000,SystemDecorations=SystemDecorations.None};window.Show();
        for(int j=0;j<20;j++){MotionClock.Step(1.0/30);Motion.Pump();Dispatcher.UIThread.RunJobs();}
        using var frame=window.CaptureRenderedFrame()!;frame.Save(Path.Combine(output,$"{name}.png"));
        File.WriteAllText(Path.Combine(output,$"{name}.h"),((int)host.Bounds.Height).ToString());
        window.Close();Console.WriteLine(name+" "+host.Bounds.Height);
    }
    return;
}
if(args.Contains("--desk-video")) {
    // Full-screen designs, one after another, 1920x1080 frames as the app draws them while the load climbs.
    L.Use("en");Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;Motion.Enabled=true;MotionClock.Animate=true;MotionClock.BatteryProbe=()=>false;
    var dark=Palette.For(true,false);int every=int.Parse(Environment.GetEnvironmentVariable("LUMEN_EVERY")??"10");int frames=int.Parse(Environment.GetEnvironmentVariable("LUMEN_FRAMES")??"150");
    Snapshot Hot(Snapshot b,double h,int i){
        var r=new Random(i*31+7);var cores=b.Cpu!.CoreLoads.Select((c,k)=>Math.Clamp(h*100*(0.75+0.5*r.NextDouble())+(k%5==0?8:0),1,100)).ToArray();
        var cpu=b.Cpu with{Temperature=40+52*h,Load=6+92*h,CoreLoads=cores,ClockMhz=3700+1100*h,PowerW=35+110*h,FanRpm=700+1500*h};
        var g=b.Gpus.ToArray();g[0]=g[0] with{Temperature=38+46*h,HotSpot=48+50*h,Load=5+93*h,PowerW=30+290*h,FanRpm=900+1900*h,ClockMhz=1500+500*h};
        var fans=b.Fans?.Select(f=>f with{Rpm=f.Rpm<=0?0:f.Rpm*(0.6+1.6*h)}).ToArray();
        return b with{Cpu=cpu,Gpus=g,Fans=fans!,Memory=b.Memory! with{UsedGb=9+19*h},Network=b.Network! with{DownloadBytesPerSecond=3e6+110e6*h*r.NextDouble()+20e6*h}};
    }
    foreach(var name in Environment.GetEnvironmentVariable("LUMEN_ANIM")!.Split(',')){
        var dir=Path.Combine(output,name);Directory.CreateDirectory(dir);
        var src=new DemoSource();var hist=new History();for(int i=0;i<120;i++)hist.Record(Hot(src.Read(),.3,i));
        var vs=new Settings{Language="en",Glass=false,ShowNames=true};
        var card=Cards.Create(WidgetKind.Overview,Enum.Parse<WidgetStyle>(name),0,dark,Metrics.For(Density.Fit),vs);((IWidget)card).Update(Hot(src.Read(),.3,0),hist);
        var window=new Window{Content=new Border{Background=Palette.Brush(dark.Surface),Child=card},Width=1920,Height=1080,SystemDecorations=SystemDecorations.None};window.Show();
        for(int j=0;j<frames;j++){
            double t=j/(double)frames,h=.3+.65*Math.Sin(Math.PI*t);
            if(j%every==0){var snap=Hot(src.Read(),h,j);hist.Record(snap);((IWidget)card).Update(snap,hist);}
            MotionClock.Step(1.0/30);Motion.Pump();Dispatcher.UIThread.RunJobs();
            using var frame=window.CaptureRenderedFrame()!;frame.Save(Path.Combine(dir,$"f{j:0000}.png"));
        }
        window.Close();Console.WriteLine(name);
    }
    return;
}
if(args.Contains("--sidebar-video")) {
    // 6.3 video: the whole sidebar as the app draws it while the load climbs and falls.
    // LUMEN_SV = name:style:essentials(0 off,1 on,2 large):columns:live background:frames:height, several separated by ';'.
    L.Use("en");Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;Motion.Enabled=true;MotionClock.Animate=true;MotionClock.BatteryProbe=()=>false;MotionClock.Covered=false;
    Snapshot Hot(Snapshot b,double h,int i){
        var r=new Random(i*31+7);var cores=b.Cpu!.CoreLoads.Select((c,k)=>Math.Clamp(h*100*(0.75+0.5*r.NextDouble())+(k%5==0?8:0),1,100)).ToArray();
        var cpu=b.Cpu with{Temperature=36+58*h,Load=4+94*h,CoreLoads=cores,ClockMhz=3700+1100*h,PowerW=35+110*h,FanRpm=700+1500*h};
        var g=b.Gpus.ToArray();g[0]=g[0] with{Temperature=36+50*h,HotSpot=46+58*h,Load=3+96*h,PowerW=30+290*h,FanRpm=h>0.15?900+1900*h:0,ClockMhz=1500+500*h};
        var fans=b.Fans?.Select(f=>f with{Rpm=f.Rpm<=0?0:f.Rpm*(0.6+1.6*h)}).ToArray();
        return b with{Cpu=cpu,Gpus=g,Fans=fans!,Memory=b.Memory! with{UsedGb=9+19*h},Network=b.Network! with{DownloadBytesPerSecond=3e6+110e6*h*r.NextDouble()+20e6*h}};
    }
    foreach(var spec in Environment.GetEnvironmentVariable("LUMEN_SV")!.Split(';',StringSplitOptions.RemoveEmptyEntries)){
        var f=spec.Split(':');string name=f[0];var style=Enum.Parse<WidgetStyle>(f[1]);int ess=int.Parse(f[2]),cols=int.Parse(f[3]);string live=f[4];int frames=int.Parse(f[5]);double height=double.Parse(f[6]);
        var dir=Path.Combine(output,name);Directory.CreateDirectory(dir);
        var s=Settings.Starter();s.Language="en";s.Glass=false;DesignWidgetSelection.Apply(s,style);s.Width=340;s.Columns=cols;s.Essentials=ess>0;s.EssentialsLarge=ess==2;s.LiveBackground=live;
        var hardware=new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Drives,WidgetKind.Network,WidgetKind.Cooling,WidgetKind.Overview};
        foreach(var w in s.Widgets) if(!hardware.Contains(w.Kind)) w.Visible=false;
        bool fs=f.Length>7&&f[7]=="fs";
        if(fs){s.HiddenValues.Clear();AioDesigns.ShowAllParts(s);foreach(var w in s.Widgets)w.HiddenSensors.Clear();foreach(var slot in s.Widgets.Where(w=>AioDesigns.Hardware(w.Kind)))slot.Style=style;s.FullScreen=true;s.Floating=false;s.Columns=1;}
        Settings.Normalize(s);
        var p=Palette.For(s,true,null);var src=new DemoSource();var hist=new History();for(int i=0;i<120;i++)hist.Record(Hot(src.Read(),.25,i));
        if(f.Length>8&&double.TryParse(f[8],out var wpx)) s.Width=wpx;
        if(Environment.GetEnvironmentVariable("LUMEN_DGROW") is string dg) Lumen.App.FitPanel.DashboardGrow=double.Parse(dg,System.Globalization.CultureInfo.InvariantCulture);
        var view=new SidebarView(s,p);
        var window=new Window{Content=view,Width=fs?1920:SidebarView.WindowWidth(s),Height=height,SystemDecorations=SystemDecorations.None,Background=Brushes.Black};window.Show();
        for(int k=0;k<4;k++){view.Update(Hot(src.Read(),.25,k),hist);Dispatcher.UIThread.RunJobs();}
        for(int j=0;j<frames;j++){
            double t=j/(f.Length>9&&int.TryParse(f[9],out var span)?span:(double)frames),h=.2+.75*Math.Sin(Math.PI*t);
            if(j%15==0){var snap=Hot(src.Read(),h,j);hist.Record(snap);view.Update(snap,hist);}
            MotionClock.Step(1.0/30);Motion.Pump();Dispatcher.UIThread.RunJobs();
            using var frame=window.CaptureRenderedFrame()!;frame.Save(Path.Combine(dir,$"f{j:0000}.png"));
        }
        window.Close();Console.WriteLine(name);
    }
    return;
}
if(args.Contains("--motion-video")) {
    // Frames of the animated designs as the app draws them: readings climb from idle to full load and back once per second,
    // every frame advances the motion clock by 1/30 s.
    L.Use("en");Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;Motion.Enabled=true;MotionClock.Animate=true;
    var dark=Palette.For(true,false);var list=Environment.GetEnvironmentVariable("LUMEN_ANIM")!.Split(',');int frames=int.Parse(Environment.GetEnvironmentVariable("LUMEN_FRAMES")??"360");
    Snapshot Heat(Snapshot b,double h,int i){
        var r=new Random(i*31+7);var cores=b.Cpu!.CoreLoads.Select((c,k)=>Math.Clamp(h*100*(0.75+0.5*r.NextDouble())+(k%5==0?8:0),1,100)).ToArray();
        var cpu=b.Cpu with{Temperature=34+61*h,Load=4+94*h,CoreLoads=cores,ClockMhz=3700+1100*h,PowerW=35+110*h,FanRpm=700+1500*h};
        var g=b.Gpus.ToArray();g[0]=g[0] with{Temperature=36+50*h,HotSpot=46+58*h,Load=3+96*h,PowerW=30+290*h,FanRpm=h>0.15?900+1900*h:0,ClockMhz=1500+500*h};
        var fans=b.Fans?.Select(f=>f with{Rpm=f.Rpm<=0?0:f.Rpm*(0.6+1.6*h)}).ToArray();
        return b with{Cpu=cpu,Gpus=g,Fans=fans!,Memory=b.Memory! with{UsedGb=9+19*h},Network=b.Network! with{DownloadBytesPerSecond=3e6+110e6*h*r.NextDouble()+20e6*h}};
    }
    double HeatAt(double t,int i){t-=i*0.3;if(t<1)return 0;if(t<6.5){var x=(t-1)/5.5;return x*x*(3-2*x);}if(t<9)return 1;var y=Math.Min((t-9)/3,1);return 1-0.8*y*y*(3-2*y);}
    var src=new DemoSource();var hist=new History();Snapshot cur=src.Read();for(int i=0;i<120;i++){cur=Heat(src.Read(),0,i);hist.Record(cur);}
    var row=new StackPanel{Orientation=Orientation.Horizontal,Spacing=20,Margin=new Thickness(20,0)};var cards=new List<Control>();
    if(Environment.GetEnvironmentVariable("LUMEN_ESS_FIT")=="1"&&list.Length==1){
        double Tall(bool ess){var s0=new Settings{Language="en",Glass=false,ShowNames=true,Essentials=ess};var c=Cards.Create(WidgetKind.Overview,Enum.Parse<WidgetStyle>(list[0]),0,dark,Metrics.For(Density.Fit),s0);((IWidget)c).Update(cur,hist);var b=new Border{Width=360,Padding=new Thickness(10),Child=c};b.Measure(new Size(360,double.PositiveInfinity));return b.DesiredSize.Height;}
        Lumen.Core.Essentials.Fill=1;double goal=Math.Min(Tall(false),990);double lo=1,hi=2.2;
        if(Tall(true)<goal-4){for(int it=0;it<14;it++){double m=(lo+hi)/2;Lumen.Core.Essentials.Fill=m;if(Tall(true)<=goal)lo=m;else hi=m;}Lumen.Core.Essentials.Fill=lo;}
        Console.WriteLine($"fill {Lumen.Core.Essentials.Fill:0.00} goal {goal:0} got {Tall(true):0}");
    }
    foreach(var name in list){var vs=new Settings{Language="en",Glass=false,ShowNames=true,Essentials=Environment.GetEnvironmentVariable("LUMEN_ESSENTIALS")=="1"};var card=Cards.Create(WidgetKind.Overview,Enum.Parse<WidgetStyle>(name),0,dark,Metrics.For(Density.Fit),vs);((IWidget)card).Update(cur,hist);
        cards.Add(card);row.Children.Add(new Border{Width=360,Padding=new Thickness(10),Background=Palette.Brush(dark.Surface),CornerRadius=new CornerRadius(16),Child=card,VerticalAlignment=VerticalAlignment.Top});}
    var window=new Window{Content=new Border{Background=Brushes.Black,Child=row},Width=list.Length*380+20,Height=1500};window.Show();
    for(int j=0;j<frames;j++){
        double t=j/30.0;
        if(j%15==0){for(int k=0;k<cards.Count;k++){var snap=Heat(src.Read(),HeatAt(t,k),j+k);hist.Record(snap);((IWidget)cards[k]).Update(snap,hist);}}
        MotionClock.BatteryProbe=()=>false;MotionClock.Step(1.0/30);
        Motion.Pump();Dispatcher.UIThread.RunJobs();
        using var frame=window.CaptureRenderedFrame()!;frame.Save(Path.Combine(output,$"f{j:0000}.png"));
    }
    window.Close();return;
}
if(args.Contains("--anim")) {
    L.Use("en");Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;
    var dark=Palette.For(true,false);var list=Environment.GetEnvironmentVariable("LUMEN_ANIM")!.Split(',');int states=int.Parse(Environment.GetEnvironmentVariable("LUMEN_STATES")??"8");
    Snapshot Heat(Snapshot b,double h,int i){
        var r=new Random(i*31+7);var cores=b.Cpu!.CoreLoads.Select((c,k)=>Math.Clamp(h*100*(0.75+0.5*r.NextDouble())+(k%5==0?8:0),1,100)).ToArray();
        var cpu=b.Cpu with{Temperature=34+61*h,Load=4+94*h,CoreLoads=cores,ClockMhz=3700+1100*h,PowerW=35+110*h,FanRpm=700+1500*h};
        var g=b.Gpus.ToArray();g[0]=g[0] with{Temperature=36+50*h,HotSpot=46+58*h,Load=3+96*h,PowerW=30+290*h,FanRpm=h>0.15?900+1900*h:0,ClockMhz=1500+500*h};
        var fans=b.Fans?.Select(f=>f with{Rpm=f.Rpm<=0?0:f.Rpm*(0.6+1.6*h)}).ToArray();
        return b with{Cpu=cpu,Gpus=g,Fans=fans!,Memory=b.Memory! with{UsedGb=9+19*h},Network=b.Network! with{DownloadBytesPerSecond=3e6+110e6*h*r.NextDouble()+20e6*h}};
    }
    foreach(var name in list){
        var style=Enum.Parse<WidgetStyle>(name);
        for(int st=0;st<states;st++){
            double h=st/(double)(states-1);var hist=new History();var src=new DemoSource();Snapshot cur=src.Read();
            for(int i=0;i<160;i++){cur=Heat(src.Read(),Math.Max(0,h-0.5+i/320.0)*1.0,i);hist.Record(cur);}
            cur=Heat(src.Read(),h,999);hist.Record(cur);
            var vs0=new Settings{Language="en",Glass=false,ShowNames=true,Essentials=Environment.GetEnvironmentVariable("LUMEN_ESSENTIALS")=="1"};
            var vs=vs0.ForSlot(new WidgetSlot{Kind=WidgetKind.Overview,Style=style});
            var card=Cards.Create(WidgetKind.Overview,style,0,dark,Metrics.For(Density.Fit),vs);((IWidget)card).Update(cur,hist);
            Save(new LayoutTransformControl{LayoutTransform=new ScaleTransform(2.5,2.5),Child=new Border{Padding=new Thickness(10),Child=card}},$"{name}_{st}",950,Environment.GetEnvironmentVariable("LUMEN_H") is string hs?double.Parse(hs):null,dark);
        }
        Console.WriteLine(name);
    }
    return;
}
if(args.Contains("--video-all")) {
    L.Use("en");Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;
    var dark=Palette.For(true,false);int n=0;var names=new List<string>();
    foreach(var style in Settings.Selectable) {
        n++;var vs=new Settings{Language="en",Glass=false,ShowNames=true};
        string file=$"{n:000}";
        try {
            if(AioDesigns.Contains(style)) {
                var card=Cards.Create(WidgetKind.Overview,style,0,dark,Metrics.For(Density.Fit),vs);((IWidget)card).Update(snapshot,history);
                if(AioDesigns.Desktop(style)) Save(new Border{Child=card},file,1920,1080,dark);
                else Save(new Border{Padding=new Thickness(10),Child=card},file,380,null,dark);
            } else {
                var stack=new StackPanel{Spacing=8};
                foreach(var kind in new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Drives,WidgetKind.Network,WidgetKind.Cooling,WidgetKind.Power}) {
                    var card=Cards.Create(kind,style,0,dark,Metrics.For(Density.Fit),vs);((IWidget)card).Update(snapshot,history);stack.Children.Add(card);
                }
                Save(new Border{Padding=new Thickness(10),Child=stack},file,380,null,dark);
            }
            names.Add($"{file}\t{style}");
        } catch(Exception e){Console.WriteLine($"{style}: {e.Message}");}
    }
    File.WriteAllLines(Path.Combine(output,"names.tsv"),names);
    Console.WriteLine($"Rendered {names.Count} designs.");return;
}
if(args.Contains("--horizontal-check")) {
    L.Use("de");Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;
    foreach(var style in FavoriteTile.Styles.Concat(PureLoadIndicator.Styles).Concat(new[]{WidgetStyle.PureWidgets,WidgetStyle.PureWidgetsRight})) {
        foreach(var dimensions in new[]{new Size(1280,240),new Size(1920,320),new Size(2560,376)}) {
            var config=Settings.Starter();config.Edge=Edge.Top;config.BarHeight=dimensions.Height;config.BarFullWidth=true;
            foreach(var slot in config.Widgets)if(Settings.HasStyles(slot.Kind))slot.Style=style;
            var view=new SidebarView(config,Palette.For(true,false));view.Update(snapshot,history);
            Save(view,$"horizontal-{style}-{dimensions.Width:0}x{dimensions.Height:0}",dimensions.Width,dimensions.Height);

        }
    }
    Console.WriteLine("Rendered eight designs at three horizontal sizes.");return;
}
if(args.Contains("--widgets-right")) {
    L.Use("de");
    foreach(bool dark in new[]{true,false}) {
        Application.Current!.RequestedThemeVariant=dark?Avalonia.Styling.ThemeVariant.Dark:Avalonia.Styling.ThemeVariant.Light;
        var rightPalette=Palette.For(dark,false);
        var rightSettings=new Settings{Language="de",Glass=false};
        var rightColumn=Ui.Stack(12,Ui.Text("lumen · Pure-Widgets rechts",22,rightPalette.Ink,FontWeight.Bold),Ui.Text("Native Vorschau · Demodaten",11,rightPalette.Soft));
        foreach(var kind in new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Drives,WidgetKind.Network}) {
            var card=Cards.Create(kind,WidgetStyle.PureWidgetsRight,0,rightPalette,Metrics.For(Density.Fit),rightSettings);
            ((IWidget)card).Update(snapshot,history);rightColumn.Children.Add(card);
        }
        Save(new Border{Padding=new Thickness(14),Child=rightColumn},"pure-widgets-right"+(dark?"-dark":"-light"),375,theme:rightPalette);
        var rightComparison=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*")};
        foreach(var style in new[]{WidgetStyle.PureWidgets,WidgetStyle.PureWidgetsRight}) {
            var col=Ui.Stack(12,Ui.Text(SettingsWindow.StyleName(style),19,rightPalette.Ink,FontWeight.Bold),Ui.Text("Native Vorschau · Demodaten",11,rightPalette.Soft));
            foreach(var kind in new[]{WidgetKind.Cpu,WidgetKind.Gpu}) {
                var card=Cards.Create(kind,style,0,rightPalette,Metrics.For(Density.Fit),new Settings{Language="de"});
                ((IWidget)card).Update(snapshot,history);col.Children.Add(card);
            }
            var frame=new Border{Padding=new Thickness(14),Child=col};
            Grid.SetColumn(frame,style==WidgetStyle.PureWidgets?0:1);rightComparison.Children.Add(frame);
        }
        Save(rightComparison,"pure-widgets-right-comparison"+(dark?"-dark":"-light"),750,theme:rightPalette);
    }
    Console.WriteLine("Rendered Pure Widgets Right and comparison with original.");return;
}
if(args.Contains("--integrated-option")) {
    L.Use("de");
    Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;
    var optionPalette=Palette.For(true,false);
    var optionSettings=Settings.Starter();optionSettings.Language="de";
    typeof(SettingsWindow).GetField("pageIndex",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,0);
    var optionWindow=new SettingsWindow(optionSettings,optionPalette,()=>{},()=>new[]{"Demo"},new GalleryPlatform(),snapshot:()=>snapshot);
    ((HashSet<WidgetKind>)typeof(SettingsWindow).GetField("expanded",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(optionWindow)!).Add(WidgetKind.Cpu);
    typeof(SettingsWindow).GetMethod("Build",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(optionWindow,null);
    var optionContent=(Control)typeof(SettingsWindow).GetField("content",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(optionWindow)!;
    var optionCheck=optionContent.GetLogicalDescendants().OfType<CheckBox>().Single(c=>c.Name=="sensor-integrated-graphics");
    var optionSensors=(StackPanel)optionCheck.Parent!;
    ((StackPanel)optionSensors.Parent!).Children.Remove(optionSensors);
    Save(new Border{Padding=new Thickness(20),Child=Ui.Stack(12,Ui.Text("Widgets → Prozessor → Anpassen",20,optionPalette.Ink,FontWeight.Bold),optionSensors)},"integrated-graphics-widget-option",560,theme:optionPalette);
    optionWindow.Close();Console.WriteLine("Rendered integrated graphics option in processor sensor values.");return;
}
if(args.Contains("--pure-alternatives")) {
    L.Use("de");
    var menuPalette=Palette.For(true,false);
    var menuConfig=Settings.Starter();menuConfig.Language="de";
    var menuWindow=new SettingsWindow(menuConfig,menuPalette,()=>{},()=>new[]{"Demo"},new GalleryPlatform(),snapshot:()=>snapshot);
    var menuParts=(Control[])typeof(SettingsWindow).GetMethod("WidgetsPage",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(menuWindow,null)!;
    Save(new Border{Padding=new Thickness(20),Child=Ui.Stack(14,Ui.Text("Einstellungen · Widgets",24,menuPalette.Ink,FontWeight.Bold),menuParts[0],menuParts[1])},"settings-pure-designs",660,theme:menuPalette);
    menuWindow.Close();
    foreach(bool dark in new[]{true,false}) {
        var p=Palette.For(dark,false);
        var pureLoadBoard=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*")};
        foreach(var style in PureLoadIndicator.Styles){
            var card=Cards.Create(WidgetKind.Cpu,style,0,p,Metrics.For(Density.Fit),new Settings{Language="de"});
            ((IWidget)card).Update(snapshot,history);
            var section=new Border{Padding=new Thickness(14),Child=Ui.Stack(12,Ui.Text(SettingsWindow.StyleName(style),18,p.Ink,FontWeight.Bold),card)};
            Grid.SetColumn(section,Array.IndexOf(PureLoadIndicator.Styles,style));pureLoadBoard.Children.Add(section);
        }
        Save(pureLoadBoard,"pure-load-comparison"+(dark?"-dark":"-light"),1125,theme:p);
        var board=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*")};
        foreach(var style in PureLoadIndicator.Styles) {
            var settings=new Settings{Language="de",Glass=false};
            var column=Ui.Stack(12,
                Ui.Columns("*,Auto",Ui.Text("lumen",26,p.Ink,FontWeight.Bold),Ui.Text("● LIVE",11,p.Calm)),
                Ui.Text(SettingsWindow.StyleName(style),16,p.Soft,FontWeight.SemiBold),
                Ui.Text("Native Vorschau · Demodaten",10,p.Faint));
            foreach(var kind in new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Drives,WidgetKind.Network}) {
                var card=Cards.Create(kind,style,0,p,Metrics.For(Density.Fit),settings);
                ((IWidget)card).Update(snapshot,history);column.Children.Add(card);
            }
            var panel=new Border{Padding=new Thickness(14),Background=Palette.Brush(p.Surface),Child=column};
            Save(panel,"pure-alternative-"+style+(dark?"-dark":"-light"),375,theme:p);
            // Save() attaches content to a window; detach before reusing it in the pureLoadBoard board.
            panel.Child=null;
            var copy=new Border{Padding=new Thickness(14),Background=Palette.Brush(p.Surface),Child=column};
            Grid.SetColumn(copy,Array.IndexOf(PureLoadIndicator.Styles,style));board.Children.Add(copy);
        }
        Save(board,"pure-alternatives"+(dark?"-dark":"-light"),1125,theme:p);
    }
    Console.WriteLine("Rendered all three native favorite designs in dark and light.");return;
}
if(args.Contains("--favorites")) {
    L.Use("de");
    foreach(bool dark in new[]{true,false}) {
        var p=Palette.For(dark,false);
        var board=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*")};
        foreach(var style in FavoriteTile.Styles) {
            var settings=new Settings{Language="de",Glass=false};
            var column=Ui.Stack(12,
                Ui.Columns("*,Auto",Ui.Text("lumen",26,p.Ink,FontWeight.Bold),Ui.Text("● LIVE",11,p.Calm)),
                Ui.Text(SettingsWindow.StyleName(style),16,p.Soft,FontWeight.SemiBold),
                Ui.Text("Native Vorschau · Demodaten",10,p.Faint));
            foreach(var kind in new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Drives,WidgetKind.Network}) {
                var card=Cards.Create(kind,style,0,p,Metrics.For(Density.Fit),settings);
                ((IWidget)card).Update(snapshot,history);column.Children.Add(card);
            }
            var panel=new Border{Padding=new Thickness(14),Background=Palette.Brush(p.Surface),Child=column};
            Save(panel,"favorite-"+style+(dark?"-dark":"-light"),375,theme:p);
            // Save() attaches content to a window; detach before reusing it in the comparison board.
            panel.Child=null;
            var copy=new Border{Padding=new Thickness(14),Background=Palette.Brush(p.Surface),Child=column};
            Grid.SetColumn(copy,Array.IndexOf(FavoriteTile.Styles,style));board.Children.Add(copy);
        }
        Save(board,"favorites"+(dark?"-dark":"-light"),1125,theme:p);
    }
    Console.WriteLine("Rendered all three native favorite designs in dark and light.");return;
}
if(args.Contains("--sidebar-ess")) {
    var p=Palette.For(true,false);
    foreach(var style in Environment.GetEnvironmentVariable("LUMEN_ANIM")!.Split(','))
    foreach(var e in new[]{false,true}){
        var config=Settings.Starter();config.Language="en";config.Glass=false;config.Density=Density.Fit;config.Essentials=e;
        DesignWidgetSelection.Apply(config,Enum.Parse<WidgetStyle>(style));AioDesigns.ShowAllParts(config);
        var view=new SidebarView(config,p);view.Update(snapshot,history);
        Save(view,$"{style}_{(e?1:0)}",340,1040,p);
    }
    return;
}
if(args.Contains("--autofit-verify")) {
    L.Use("de");var p=Palette.For(true,false);
    var demo=snapshot with{Gpus=snapshot.Gpus.Take(1).ToArray(),Disks=snapshot.Disks.Concat(new[]{snapshot.Disks[0] with{Id="third-demo",Letters="F:",Name="Demo SSD 4 TB"}}).ToArray()};
    foreach(var style in ComparisonTile.Styles.Concat(InsightTile.Styles)){
        var config=new Settings{Language="de",Glass=false,Density=Density.Fit,Columns=2,Widgets=new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Drives,WidgetKind.Network}.Select(k=>new WidgetSlot{Kind=k,Style=style}).ToList()};
        var view=new SidebarView(config,p);view.Update(demo,history);
        Save(view,"autofit-two-columns-"+style,630,1028,p);
    }
    Console.WriteLine("Eight native automatic two-column previews rendered with demo data.");return;
}
if(args.Contains("--insights-only") || args.Contains("--color-registers")) {
    L.Use("de");var p=Palette.For(true,false);var designs=args.Contains("--color-registers")?InsightTile.ColorStyles:new[]{WidgetStyle.Clarity,WidgetStyle.ControlDeck};
    var board=new Grid{ColumnDefinitions=new ColumnDefinitions(string.Join(",",designs.Select(_=>"*")))};
    foreach(var style in designs){
        var sc=new Settings{Language="de",Glass=false};
        var column=Ui.Stack(8,Ui.Text(L.T(style.ToString()),23,p.Ink,FontWeight.Bold),Ui.Text("Native Vorschau · Demodaten",10,p.Soft));
        foreach(var kind in new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Drives,WidgetKind.Network}){
            var card=Cards.Create(kind,style,0,p,Metrics.For(Density.Comfortable),sc);((IWidget)card).Update(snapshot,history);column.Children.Add(card);
        }
        var border=new Border{Padding=new Thickness(12),Child=column};Grid.SetColumn(border,Array.IndexOf(designs,style));board.Children.Add(border);
    }
    Save(board,args.Contains("--color-registers")?"klartext-farben-vorschau":"klartext-leitstand-vorschau",360*designs.Length,theme:p);
    foreach(var style in designs){
        var densities=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*")};int col=0;
        foreach(var density in new[]{Density.Fit,Density.Compact,Density.Comfortable}){
            var sc=new Settings{Language="de",Glass=false,Density=density,Widgets=new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Network}.Select(k=>new WidgetSlot{Kind=k,Style=style}).ToList()};
            var view=new SidebarView(sc,p);view.Update(snapshot,history);
            var column=Ui.Stack(8,Ui.Text(L.T(density.ToString()),14,p.Soft),view);view.Height=850;
            Grid.SetColumn(column,col++);densities.Children.Add(column);
        }
        Save(densities,"density-"+style,960,900,p);
        foreach(double scale in new[]{.5,2d}){
            var sc=new Settings{Language="de",Glass=false};var slot=sc.Widgets.Single(w=>w.Kind==WidgetKind.Network);slot.Style=style;slot.ValueScale=slot.LabelScale=slot.GraphicScale=scale;
            var card=Cards.Create(WidgetKind.Network,style,0,p,Metrics.For(Density.Comfortable),sc);((IWidget)card).Update(snapshot,history);
            Save(new Border{Padding=new Thickness(12),Child=Ui.Stack(5,Ui.Text(L.T(style.ToString())+" · "+scale*100+"% · Demo",12,p.Soft),card)},"scale-"+style+"-"+scale*100,320,theme:p);
        }
    }
    foreach(bool dark in new[]{true,false}){
        var paletteNew=Palette.For(dark,false);
        foreach(var style in designs)Save(new Border{Padding=new Thickness(12),Child=Card(style,paletteNew)},$"card-{style}-{(dark?"dark":"light")}",360,theme:paletteNew);
        for(int page=0;page<2;page++){
            var themes=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*,*")};
            for(int col=0;col<4;col++){
                var preset=ThemeFile.BuiltIn[page*4+col];var sc=new Settings{Language="de"};preset.Theme.ApplyTo(sc);Ui.UseFont(sc.Font);var themed=Palette.For(sc,dark,null);
                var column=Ui.Stack(8,Ui.Text(L.T(preset.Name)+" · Demo",20,themed.Ink,FontWeight.Bold));
                foreach(var style in designs){column.Children.Add(Ui.Text(L.T(style.ToString()),13,themed.Soft));foreach(var kind in new[]{WidgetKind.Cpu,WidgetKind.Network}){var card=Cards.Create(kind,style,0,themed,Metrics.For(Density.Compact),sc);((IWidget)card).Update(snapshot,history);column.Children.Add(card);}}
                var border=new Border{Padding=new Thickness(12),Background=Palette.Brush(themed.Surface),Child=column};Grid.SetColumn(border,col);themes.Children.Add(border);
            }
            Save(themes,$"insight-themes-{page+1}-{(dark?"dark":"light")}",1360,theme:paletteNew);
        }
    }
    var settingsCheck=new Settings{Language="de"};var settingsUi=new SettingsWindow(settingsCheck,p,()=>{},()=>new[]{"Demo"},new GalleryPlatform(),snapshot:()=>snapshot);
    var parts=(Control[])typeof(SettingsWindow).GetMethod("WidgetsPage",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(settingsUi,null)!;
    var picker=parts.SelectMany(c=>c.GetLogicalDescendants().Prepend(c)).OfType<Avalonia.Controls.Primitives.UniformGrid>().Single();
    if(picker.Children.Count!=styles.Length)throw new Exception("Design picker must offer every selectable style");
    foreach(var style in designs){var button=picker.Children.OfType<Button>().Single(b=>b.GetLogicalDescendants().OfType<TextBlock>().Any(t=>t.Text==L.T(style.ToString())));button.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));if(settingsCheck.Widgets.Where(w=>Settings.HasStyles(w.Kind)).Any(w=>w.Style!=style))throw new Exception("Global design choice failed");}
    settingsUi.Width=1000;settingsUi.Height=900;settingsUi.Show();for(int i=0;i<3;i++){Dispatcher.UIThread.RunJobs();settingsUi.CaptureRenderedFrame();}
    using(var frame=settingsUi.CaptureRenderedFrame()!)frame.Save(Path.Combine(output,"settings-design-library.png"));settingsUi.Close();
    var list=styles.Select(s=>new{Id=s.ToString(),Name=Name(s),Dark=$"card-{s}-dark.png",Light=$"card-{s}-light.png"}).ToArray();
    File.WriteAllText(Path.Combine(output,"manifest.json"),JsonSerializer.Serialize(new{Version=version,Count=list.Length,Styles=list},new JsonSerializerOptions{WriteIndented=true}));
    Console.WriteLine("Native insight previews rendered.");return;
}
if(args.Contains("--themes-only")) {
    L.Use("de");int checks=0;
    void Verify(bool ok,string message){if(!ok)throw new Exception(message);checks++;}
    double Lum(Color c){double Linear(double v)=>v<=.04045?v/12.92:Math.Pow((v+.055)/1.055,2.4);return .2126*Linear(c.R/255d)+.7152*Linear(c.G/255d)+.0722*Linear(c.B/255d);}
    double Contrast(Color a,Color b){double x=Lum(a),y=Lum(b);return (Math.Max(x,y)+.05)/(Math.Min(x,y)+.05);}
    var fresh=ThemeFile.BuiltIn.Skip(4).ToArray();Verify(ThemeFile.BuiltIn.Length==8&&fresh.Length==4,"Exactly four additional themes");
    foreach(var preset in ThemeFile.BuiltIn) {
        var sc=new Settings{TextScale=1.3,Notes="Keep notes"};var slot=sc.Widgets.Single(w=>w.Kind==WidgetKind.Cpu);slot.Style=WidgetStyle.Table;slot.ValueScale=1.4;slot.HiddenSensors.Add("cpu.power");
        preset.Theme.ApplyTo(sc);Verify(slot.Style==WidgetStyle.Table&&slot.ValueScale==1.4&&slot.HiddenSensors.Contains("cpu.power")&&sc.Notes=="Keep notes","Themes preserve widget choices and personal content");
        var saved=ThemeFile.Parse(ThemeFile.From(sc,preset.Name).ToJson());Verify(saved!=null,"Theme export parses");var restored=new Settings();saved!.ApplyTo(restored);Verify(restored.Background==sc.Background&&restored.Colors==sc.Colors&&restored.Font==sc.Font&&restored.Glass==sc.Glass,"Theme file roundtrip retains appearance");
    }
    foreach(bool dark in new[]{true,false}) {
        Application.Current!.RequestedThemeVariant=dark?Avalonia.Styling.ThemeVariant.Dark:Avalonia.Styling.ThemeVariant.Light;
        var board=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*,*")};
        for(int col=0;col<fresh.Length;col++) {
            var preset=fresh[col];var sc=new Settings{Language="de"};preset.Theme.ApplyTo(sc);var p=Palette.For(sc,dark,null);
            Verify(p.Dark==dark,"Both light and dark palettes supported");foreach(var ink in new[]{p.Ink,p.Soft,p.Faint}.Concat(p.Ramp))Verify(Contrast(ink,p.Card)>=4.5,preset.Name+" text contrast on card");
            var content=Ui.Stack(10,Ui.Text(L.T(preset.Name),23,p.Ink,FontWeight.Bold),Ui.Text("Native Vorschau · Demodaten",10,p.Soft));
            foreach(var kind in new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Network}){var card=Cards.Create(kind,WidgetStyle.Segments,0,p,Metrics.For(Density.Compact),sc);((IWidget)card).Update(snapshot,history);content.Children.Add(card);}
            var column=new Border{Padding=new Thickness(12),Background=Palette.Brush(p.Surface),Child=content};Grid.SetColumn(column,col);board.Children.Add(column);
        }
        Save(board,dark?"themes-new-dark":"themes-new-light",1360,theme:Palette.For(dark,false));
    }
    Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;
    var config=new Settings{Language="de",TextScale=1.35};var cpu=config.Widgets.Single(w=>w.Kind==WidgetKind.Cpu);cpu.Name="Keep CPU";cpu.Style=WidgetStyle.Table;cpu.LabelScale=1.2;
    var window=new SettingsWindow(config,Palette.For(true,false),()=>{},()=>new[]{"Demo"},new GalleryPlatform(),snapshot:()=>snapshot);
    var section=(Control)typeof(SettingsWindow).GetMethod("ThemeSection",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(window,null)!;
    var names=ThemeFile.BuiltIn.Select(t=>L.T(t.Name)).ToArray();var buttons=section.GetLogicalDescendants().OfType<Button>().Where(b=>b.Content is string text&&names.Contains(text)).ToArray();Verify(buttons.Length==8,"All eight theme choices appear in the requested menu");Verify(section.GetLogicalDescendants().OfType<Button>().Count()==8,"Theme section has only preset buttons, with no save or load actions");Verify(typeof(SettingsWindow).GetMethod("SaveTheme",BindingFlags.Instance|BindingFlags.NonPublic)==null&&typeof(SettingsWindow).GetMethod("LoadTheme",BindingFlags.Instance|BindingFlags.NonPublic)==null,"No theme file dialogs remain");
    foreach(var button in buttons){button.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));Verify(config.TextScale==1.35&&cpu.Name=="Keep CPU"&&cpu.Style==WidgetStyle.Table&&cpu.LabelScale==1.2,"Actual theme buttons preserve global size and per-widget choices");}
    Save(new Border{Padding=new Thickness(20),Background=Palette.Brush(Palette.For(true,false).Surface),Child=section},"themes-menu-eight",1000,theme:Palette.For(true,false));window.Close();
    Console.WriteLine($"THEMES: {checks} checks passed; 8 preset-only menu choices; no save/load; WCAG 4.5:1 text contrast in both modes.");return;
}
foreach(bool dark in new[]{true,false}) {
    Application.Current!.RequestedThemeVariant=dark?Avalonia.Styling.ThemeVariant.Dark:Avalonia.Styling.ThemeVariant.Light;
    var p=Palette.For(dark,false);
    for(int page=0;page<(styles.Length+5)/6;page++) {
        var grid=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*"),RowDefinitions=new RowDefinitions("Auto,Auto")};
        for(int i=0;i<6&&page*6+i<styles.Length;i++) {
            var style=styles[page*6+i];
            var stack=Ui.Stack(8,Ui.Text(Name(style),14,p.Soft,FontWeight.DemiBold),Card(style,p));
            stack.Margin=new Thickness(14,12);Grid.SetColumn(stack,i%3);Grid.SetRow(stack,i/3);grid.Children.Add(stack);
        }
        var sheet=Ui.Stack(4,new Border{Padding=new Thickness(14,14,14,0),Child=Ui.Stack(3,Ui.Text($"Lumen {version} · Style gallery {page+1}",21,p.Ink,FontWeight.Bold),Ui.Text("Demo readings · Choose a different design for each widget",12,p.Soft))},grid);
        Save(sheet,$"overview-{page+1:00}-{(dark?"dark":"light")}",1140,theme:p);
    }
    foreach(var style in styles) {
        var sheet=new Border{Padding=new Thickness(12),Child=Ui.Stack(8,Ui.Text(Name(style),14,p.Soft,FontWeight.DemiBold),Card(style,p))};
        Save(sheet,$"card-{style}-{(dark?"dark":"light")}",360,theme:p);
    }
}
// Check the largest supported size in the same native controls as the app.
foreach (double scale in new[] { 0.5, 2.0 })
{
    var p = Palette.For(true, false);
    for (int page = 0; page < (styles.Length + 5) / 6; page++)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*,*"), RowDefinitions = new RowDefinitions("Auto,Auto") };
        for (int i = 0; i < 6 && page * 6 + i < styles.Length; i++)
        {
            var style = styles[page * 6 + i];
            var settings = new Settings { Glass = false };
            var slot = settings.Widgets.Single(w => w.Kind == WidgetKind.Cpu);
            slot.Style = style; slot.GraphicScale = scale; slot.ValueScale = scale;
            var card = Cards.Create(WidgetKind.Cpu, style, 0, p, Metrics.For(Density.Fit), settings);
            ((IWidget)card).Update(snapshot, history);
            var stack = Ui.Stack(8, Ui.Text(Name(style) + $" · {scale * 100:0}%", 14, p.Soft), card);
            stack.Margin = new Thickness(14, 12); Grid.SetColumn(stack, i % 3); Grid.SetRow(stack, i / 3); grid.Children.Add(stack);
        }
        Save(grid, $"scale-{scale * 100:0}-{page + 1:00}", 1140, theme: p);
    }
}
Application.Current!.RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark;
var palette=Palette.For(true,false);
var mixed=new Settings{Language="en",Glass=false,ShowNames=true,Widgets=new(){
    new(){Kind=WidgetKind.Cpu,Style=WidgetStyle.Pill},new(){Kind=WidgetKind.Gpu,Style=WidgetStyle.TwinFocus},
    new(){Kind=WidgetKind.Memory,Style=WidgetStyle.FillBars},new(){Kind=WidgetKind.Network,Style=WidgetStyle.Segments}}};
foreach(var edge in new[]{Edge.Right,Edge.Top}) {
    mixed.Edge=edge;mixed.BarHeight=240;
    var view=new SidebarView(mixed,palette);view.Update(snapshot,history);
    Save(view,edge==Edge.Top?"mixed-widgets-horizontal":"mixed-widgets-vertical",edge==Edge.Top?1600:360,edge==Edge.Top?280:1100);
}
// The existing per-widget Customise controls, shown with four independently assigned designs.
mixed.Edge=Edge.Right;
typeof(SettingsWindow).GetField("pageIndex",BindingFlags.Static|BindingFlags.NonPublic)!.SetValue(null,0);
var settingsWindow=new SettingsWindow(mixed,palette,()=>{},()=>new[]{"Demo display · 1920×1080"},new GalleryPlatform(),snapshot:()=>snapshot);
settingsWindow.Width=1000;settingsWindow.Height=900;settingsWindow.Show();
for(int i=0;i<3;i++){Dispatcher.UIThread.RunJobs();settingsWindow.CaptureRenderedFrame();}
using(var frame=settingsWindow.CaptureRenderedFrame()!){frame.Save(Path.Combine(output,"settings-design-library.png"));}
var widgetParts=(Control[])typeof(SettingsWindow).GetMethod("WidgetsPage",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(settingsWindow,null)!;
var independent=new Border{Padding=new Thickness(16),Child=Ui.Stack(10,Ui.Text("Each widget can use its own design",21,palette.Ink,FontWeight.Bold),Ui.Text("Settings → Widgets → Customise · An existing Lumen feature",12,palette.Soft),widgetParts[2])};
Save(independent,"per-widget-design-selection",880);
settingsWindow.Close();
L.Use("de");
var labelWindow = new SettingsWindow(mixed, palette, () => {}, () => new[] { "Demo" }, new GalleryPlatform(), snapshot: () => snapshot);
((HashSet<WidgetKind>)typeof(SettingsWindow).GetField("expanded", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(labelWindow)!).Add(WidgetKind.Cpu);
typeof(SettingsWindow).GetMethod("Build", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(labelWindow, null);
labelWindow.Width = 1120; labelWindow.Height = 1200; labelWindow.Show();
for (int i = 0; i < 3; i++) { Dispatcher.UIThread.RunJobs(); labelWindow.CaptureRenderedFrame(); }
using (var frame = labelWindow.CaptureRenderedFrame()!) frame.Save(Path.Combine(output, "settings-label-size.png"));
labelWindow.Close(); L.Use("en");
var standardPair = new StackPanel { Spacing = 12, Margin = new Thickness(12) };
foreach (var kind in new[] { WidgetKind.Cpu, WidgetKind.Gpu })
{
    var tile = Cards.Create(kind, WidgetStyle.Standard, 0, palette, Metrics.For(Density.Fit), new Settings());
    ((IWidget)tile).Update(snapshot, history); standardPair.Children.Add(tile);
}
Save(standardPair, "standard-temperature-load", 360, theme: palette);
var comparison = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*,*"), RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto,Auto,Auto") };
var comparisonKinds = new[] { WidgetKind.Cpu, WidgetKind.Gpu, WidgetKind.Memory, WidgetKind.Drives, WidgetKind.Network };
var comparisonStyles = new[] { WidgetStyle.Table, WidgetStyle.Segments, WidgetStyle.Pill };
for (int column = 0; column < comparisonStyles.Length; column++)
{
    var heading = Ui.Text(comparisonStyles[column].ToString(), 16, palette.Ink, FontWeight.Bold);
    heading.Margin = new Thickness(14); Grid.SetColumn(heading, column); comparison.Children.Add(heading);
    for (int row = 0; row < comparisonKinds.Length; row++)
    {
        var settings = new Settings();
        settings.Widgets.Single(w => w.Kind == comparisonKinds[row]).GraphicScale = .5;
        var tile = Cards.Create(comparisonKinds[row], comparisonStyles[column], 0, palette, Metrics.For(Density.Fit), settings);
        ((IWidget)tile).Update(snapshot with { Network = new NetworkInfo("Demo Ethernet", 4_000_000, 750_000, 100_000_000, "192.0.2.1") }, history);
        tile.Margin = new Thickness(10); Grid.SetColumn(tile, column); Grid.SetRow(tile, row + 1); comparison.Children.Add(tile);
    }
}
Save(comparison, "layout-update-preview", 1080, theme: palette);
var comparisonBoard = new Grid { ColumnDefinitions=new ColumnDefinitions("*,*,*"), RowDefinitions=new RowDefinitions("Auto,Auto,Auto,Auto,Auto,Auto") };
var trioKinds = new[] { WidgetKind.Cpu, WidgetKind.Gpu, WidgetKind.Memory, WidgetKind.Drives, WidgetKind.Network };
for(int column=0;column<ComparisonTile.Styles.Length;column++) {
    var style=ComparisonTile.Styles[column];
    string title=style==WidgetStyle.Duplex?"Doppelspur":style==WidgetStyle.SignalRows?"Signalzeilen":"Offenes Panel";
    var heading=Ui.Stack(4,Ui.Text(title,21,palette.Ink,FontWeight.Bold),Ui.Text("Native Vorschau · Demodaten · Alle gewählten Werte",10,palette.Soft));heading.Margin=new Thickness(10,16);Grid.SetColumn(heading,column);comparisonBoard.Children.Add(heading);
    for(int row=0;row<trioKinds.Length;row++) {
        var kind=trioKinds[row];var config=new Settings();
        var tile=Cards.Create(kind,style,0,palette,Metrics.For(Density.Fit),config);
        ((IWidget)tile).Update(snapshot with {Network=new NetworkInfo("Intel Ethernet X520-2",999_900_000,125_800_000,10_000_000_000,"192.168.0.119")},history);
        tile.Margin=new Thickness(10,0,10,14);tile.VerticalAlignment=VerticalAlignment.Top;
        Grid.SetColumn(tile,column);Grid.SetRow(tile,row+1);comparisonBoard.Children.Add(tile);
    }
}
Save(comparisonBoard,"trio-designs-overview",1020,theme:palette);
foreach(var design in ComparisonTile.Styles) {
    var densityBoard=new Grid{ColumnDefinitions=new ColumnDefinitions("320,320,320"),RowDefinitions=new RowDefinitions("Auto,Auto")};
    var densities=new[]{Density.Fit,Density.Compact,Density.Comfortable};
    for(int col=0;col<3;col++) {
        var label=Ui.Text(densities[col]==Density.Fit?"Automatisch":densities[col]==Density.Compact?"Kompakt":"Komfortabel",19,palette.Ink,FontWeight.Bold);label.Margin=new Thickness(12);Grid.SetColumn(label,col);densityBoard.Children.Add(label);
        var settings=new Settings{Density=densities[col],Edge=Edge.Right,Widgets=new[]{WidgetKind.Cpu,WidgetKind.Gpu,WidgetKind.Memory,WidgetKind.Drives,WidgetKind.Network}.Select(k=>new WidgetSlot{Kind=k,Style=design}).ToList()};
        var sidebar=new SidebarView(settings,palette);sidebar.Update(snapshot,history);sidebar.Height=760;sidebar.Width=320;
        Grid.SetColumn(sidebar,col);Grid.SetRow(sidebar,1);densityBoard.Children.Add(sidebar);
    }
    Save(densityBoard,"density-"+design,960,theme:palette);
}
var manifest=styles.Select(s=>new{Id=s.ToString(),Name=Name(s),Dark=$"card-{s}-dark.png",Light=$"card-{s}-light.png"}).ToArray();
File.WriteAllText(Path.Combine(output,"manifest.json"),JsonSerializer.Serialize(new{Version=version,Count=manifest.Length,Styles=manifest},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"Rendered {manifest.Length} selectable styles in dark/light themes, all overview pages and mixed-widget examples to {output}");

sealed class GalleryApp:Application { public override void Initialize()=>Styles.Add(new FluentTheme()); }
sealed class GalleryPlatform:Lumen.App.Platform {
    public override bool IsAdministrator=>false;
    public override bool AutostartEnabled=>false;
}
