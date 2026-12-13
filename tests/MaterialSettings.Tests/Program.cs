using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using MaterialSettings.Catalog;
using MaterialSettings.Core;
using MaterialSettings.Platform;

namespace MaterialSettings.Tests;

internal static class Program
{
    private static int _count;
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Contains("--ui")) return WindowChecks.Run(args);
        try
        {
            CheckCatalog();
            var workflows=SettingsCatalog.Pages.GroupBy(p=>SettingWorkflows.For(p.Id)).ToDictionary(g=>g.Key,g=>g.Count());
            Console.WriteLine("Workflows " + string.Join(", ",workflows.Select(x=>x.Key+" "+x.Value)));
            Check(workflows.Count==3 && workflows.Values.Sum()==220,"all workflow groups represented");
            Check(workflows[WorkflowKind.Edit]==33 && workflows[WorkflowKind.Inspect]==85 &&
                  workflows[WorkflowKind.Windows]==102,"reviewed workflow inventory");
            Check(DeviceControls.ForPage("sound-defaultinputproperties").Select(c=>c.Id).SequenceEqual(
                  ["microphone-level","microphone-mute"]),"input page uses recording controls only");
            Check(DeviceControls.ForPage("accessibility-filter-keys").Single().Id=="keyboard-filter-keys",
                  "filter keys has its own direct editor");
            Check(DeviceControls.ForPage("mouse-scrolling").Select(c=>c.Id).Distinct().Count()==3,
                  "wheel routing and two scroll counts are available together");
            Check(DeviceControls.All.All(c=>SettingWorkflows.For(c.Page)==WorkflowKind.Edit),"all editable controls categorized");
            Check(SettingWorkflows.For("regionformatting")==WorkflowKind.Edit && SettingWorkflows.For("apps-volume")==WorkflowKind.Edit,
                "additional platform and mixer editors classified");
            Check(SettingWorkflows.For("privacy-webcam")==WorkflowKind.Inspect &&
                SettingWorkflows.For("nightlight")==WorkflowKind.Inspect && SettingWorkflows.For("signinoptions")==WorkflowKind.Windows,
                "preview, privacy and sign-in distinctions");
            CheckWallpaper();
            CheckPermissions();
            CheckEndpointIdentity();
            CheckUsageAndContrast();
            RegionFormatChecks.Run(Check);
            CheckSearch();
            CheckPreferences();
            CheckWords();
            CheckTransactions().GetAwaiter().GetResult();
            if(args.Contains("--read-device")) LiveReads().GetAwaiter().GetResult();
            Console.WriteLine($"PASS {_count} assertions, {SettingsCatalog.Categories.Count} categories, {SettingsCatalog.Pages.Count} destinations, {DeviceControls.All.Count} control definitions.");
            return 0;
        }
        catch(Exception e) { Console.Error.WriteLine(e); return 1; }
    }

    private static void Check(bool yes,string description)
    {
        if(!yes) throw new InvalidOperationException("FAILED: " + description);
        _count++;
    }

    private static void CheckUsageAndContrast()
    {
        var change=new DateTimeOffset(2026,11,1,1,37,0,TimeSpan.FromHours(-5));
        foreach (var days in new[]{1,7,30})
        {
            var range=Devices.UsageWindow.ForDays(change,days);
            Check(range.Hours==days*24 && range.End.Offset==TimeSpan.Zero && range.End.Minute==0 &&
                range.End.Hour==6 && range.End<=change,"whole elapsed hours including a daylight change");
        }
        bool invalid=false;
        try { Devices.UsageWindow.ForDays(change,2); }
        catch(ArgumentOutOfRangeException) { invalid=true; }
        Check(invalid,"only supported usage periods");
        var hd=new Display.PixelSize(1920,1080);
        Check(hd.Aspect=="16:9" && hd.Pixels==2073600 && hd.SameAspect(new(1280,720)),"HD mode dimensions");
        Check(new Display.PixelSize(1366,768).Aspect=="683:384" && !hd.SameAspect(new(1366,768)),"exact aspect ratios");
        var black=System.Windows.Media.Colors.Black;
        var white=System.Windows.Media.Colors.White;
        Check(Display.FilterPreview.Transform(white,Display.FilterPreview.Effect.Invert,1)==black,"invert white");
        Check(Display.FilterPreview.Transform(white,Display.FilterPreview.Effect.Warm,0)==white,"zero strength");
        Check(Math.Abs(Display.ColorContrast.Ratio(black,white)-21)<.0001,"black and white contrast");
        Check(Display.ColorContrast.Ratio(white,white)==1,"identical color contrast");
        Check(Display.ColorContrast.On(white)==black && Display.ColorContrast.On(black)==white,
            "legible selected text");
        Check(Display.ColorContrast.TryParse("#176746",out var color) && Display.ColorContrast.Hex(color)=="#176746",
            "opaque accent round trip");
        foreach(var input in new[]{"","fff","#fff","#abcde0FF","#FG0123"," 123456","1234567"})
            Check(!Display.ColorContrast.TryParse(input,out _),"invalid color rejected");
        foreach(string id in new[]{"mouse-wheel-routing","touch-contact-visualization","mouse-acceleration-mode"})
            Check(DeviceControls.All.Single(c=>c.Id==id) is { Minimum:0, Maximum:2, Choices.Length:3 },
                "preserve all three choices for "+id);
    }

    private static void CheckCatalog()
    {
        string[] expected=["system","devices","network","personalization","apps","accounts","time","gaming","accessibility","privacy","update"];
        Check(SettingsCatalog.Categories.Select(c=>c.Id).SequenceEqual(expected),"standard section order");
        string[] required=["about","display","sound","apps-volume","powersleep","nightlight","network-wifi","network-status",
            "network-ethernet","network-vpn","bluetooth","printers","mousetouchpad","devices-touchpad","privacy-webcam",
            "privacy-microphone","colors","themes","personalization-background","taskbar","fonts","yourinfo","signinoptions",
            "family-group","appsfeatures","startupapps","defaultapps","gaming-gamemode","gaming-gamebar","typing","dateandtime",
            "regionlanguage","easeofaccess-keyboard","easeofaccess-audio","easeofaccess-magnifier","windowsupdate","windowsupdate-history"];
        bool Covered(IEnumerable<string> ids) => !required.Except(ids).Any();
        Check(Covered(DirectoryIndex.Routes.Keys),"required destinations");
        Check(!Covered(DirectoryIndex.Routes.Keys.Where(id=>id!="sound")),"removing a required page is detected");
        Check(SettingGuides.All.Count==SettingsCatalog.Pages.Count,"one walkthrough for each setting");
        foreach(var page in SettingsCatalog.Pages)
        {
            Check(SettingGuides.All.TryGetValue(page.Id,out var guide) &&
                new[]{guide.Task,guide.TaskCantonese,guide.Steps,guide.StepsCantonese,guide.Caveat,guide.CaveatCantonese}
                  .All(v=>!string.IsNullOrWhiteSpace(v)),"guide fields "+page.Id);
            var resolved=DirectoryIndex.Resolve(page.Id);
            Check(resolved.Id==page.Id && !resolved.Section,"resolvable "+page.Id);
            Check(!string.IsNullOrWhiteSpace(page.Cantonese)&&!string.IsNullOrWhiteSpace(page.SummaryCantonese),"localized "+page.Id);
            var parents=DirectoryIndex.Trail(resolved).ToArray();
            Check(parents.Length is >0 and <12 && parents[0].Id==page.CategoryId && parents.All(n=>n.Category==page.CategoryId),
                "acyclic hierarchy "+page.Id);
            Check(DirectoryIndex.SafeLink(page.Id) is { Scheme:"ms-settings" } uri && uri.OriginalString=="ms-settings:"+(page.Route??page.Id),
                "reviewed destination "+page.Id);
        }
        foreach(var bad in new[]{"", "https://example.org","ms-settings:display","display?x=1","display\n","windowsupdate-action","file:///C:","../about"})
            Check(DirectoryIndex.SafeLink(bad)==null,"untrusted routes refused");
        Check(DeviceControls.All.Select(x=>x.Id).Distinct().Count()==DeviceControls.All.Count,"unique native controls");
        foreach(var c in DeviceControls.All)
        {
            Check(DirectoryIndex.Routes.ContainsKey(c.Page),"control page "+c.Page);
            Check(c.Maximum>c.Minimum&&c.Step>0,"bounds "+c.Id);
            Check(c.Choices==null||c.Choices.Length==c.Maximum+1&&c.ChoicesCantonese?.Length==c.Choices.Length,"choices "+c.Id);
        }
        var history=new PageHistory();
        foreach(string id in new[]{"home","devices","bluetooth","bluetooth"})history.Visit(id);
        Check(history.Back()=="devices" && history.Forward()=="bluetooth","back and forward, no duplicate visits");
        history.Back();history.Visit("sound");Check(!history.CanForward&&history.Back()=="devices","new route discards only forward history");
    }

    private static void CheckSearch()
    {
        var index=FindSettings.Build(new LanguageService(new(),new PersonalWording(Path.GetTempPath())));
        foreach(var (term,id) in new[]{("Display","display"),("音量","sound"),("Mouse pointer speed","mousetouchpad"),("Wi-Fi","network-wifi")})
            Check(FindSettings.Search(index,term,new()).Any(r=>r.Page.Id==id),"plain search "+term);
        Check(FindSettings.Search(index,"^sound$",new(true)).First().Page.Id=="sound","anchored regex");
        Check(!FindSettings.Search(index,"^sound$",new(true,true)).Any(),"case-sensitive regex");
        bool rejected=false;
        try { FindSettings.Search(index,"[",new(true)); } catch(RegexParseException) { rejected=true; }
        Check(rejected,"invalid regex rejected");
        Check(FindSettings.Search(index,"[",new()).Count==0,"literal bracket in plain search");
    }

    private static void CheckEndpointIdentity()
    {
        var state=new Devices.EndpointLevel("speaker",false,.353f,false);
        Check(state.Matches(state,35,false),"endpoint level and mute baseline");
        Check(!(state with {Id="other"}).Matches(state,35,false),"device switch with identical level");
        Check(!(state with {Input=true}).Matches(state,35,false),"input and output identities are distinct");
        Check(!(state with {Scalar=.354f}).Matches(state,35,false),"rounded levels never hide a changed reading");
        Check(!state.Matches(state,35,true),"mute mismatch");
        Check((state with {Scalar=.53f,Muted=true}).Matches(state,53,true),"requested gain and mute verified together");
    }

    private static void CheckPermissions()
    {
        Check(Devices.PermissionModel.CapabilityFor("privacy-webcam")=="webcam","camera device permission");
        Check(Devices.PermissionModel.CapabilityFor("presence")=="humanPresence","presence capability");
        Check(Devices.PermissionModel.CapabilityFor("privacy-voiceactivation")==null,"voice activation is separate");
        Check(Devices.PermissionModel.CapabilityFor("privacy-antivirus")==null,"security provider is not a package capability");
        Check(Devices.PermissionModel.Parse("Deny")==Devices.PermissionChoice.Block,"permission blocked");
        Check(Devices.PermissionModel.Parse(null)==Devices.PermissionChoice.Delegated,"permission inherited");
        Check(InstalledInventory.Updates(0).Count==0,"empty history request");
        Check(!InstalledInventory.OpenAppSettings(new("","","","unexpected?query")),"invalid package identifier is blocked");
    }

    private static void CheckWallpaper()
    {
        var album = new Display.DesktopWallpaper.Album(1,0,false,null);
        var a = new Display.DesktopWallpaper.Output("screen-a","a.png");
        var b = new Display.DesktopWallpaper.Output("screen-b","b.png");
        var state = new Display.DesktopWallpaper.DesktopState(3,0,album,[a,b]);
        Check(state.MatchesDraft(state with { Outputs=[b,a] }), "display order is not identity");
        Check(!state.MatchesDraft(state with { Outputs=[a,b with {Picture="other.png"}] }),"same-fit external change");
        Check(!state.MatchesDraft(state with { Outputs=[a] }),"unplugged output");
        Check(state.ConfirmsPicture(state with { Outputs=[a,b with {Picture="a.png"}] },"a.png",3),"all intended monitors match");
        Check(!state.ConfirmsPicture(state,"a.png",3),"different monitor picture detected");
        var active = state with { Album = new(3,60000,true,"album") };
        Check(active.CanAdvance(active with { Outputs=[b,a] },"screen-a"),"reorder preserves selected slideshow output");
        Check(!active.CanAdvance(active with { Outputs=[b] },"screen-a"),"removed monitor is not replaced");
        var ambiguous = active with { Album = new(3,60000,true,null) };
        Check(!ambiguous.MatchesDraft(ambiguous) && !ambiguous.CanAdvance(ambiguous,"screen-a"),"ambiguous album is read-only");
    }

    private static void CheckPreferences()
    {
        string root=Directory.CreateTempSubdirectory("material-prefs-").FullName;
        try
        {
            var store=new PreferenceStore(root);
            var p=store.Load();
            Check(!p.SetupComplete&&p.EnglishTone==5&&p.CantoneseTone==5&&p.Emojis,"fresh preferences");
            p.Theme=Appearance.Dark;p.Language=Language.Bilingual;p.WizardStep=2;p.Accent="#233945";p.Pins.Add("invalid/path");
            p.Remember("sound");p.Remember("display");p.Remember("sound");p.TextPercent=900;
            Check(store.Save(p),"persist preferences");
            var q=store.Load();
            Check(q.Theme==Appearance.Dark&&q.Language==Language.Bilingual&&q.WizardStep==2&&q.Recent.SequenceEqual(["sound","display"]),"resume setup");
            Check(q.TextPercent==150&&!q.Pins.Contains("invalid/path"),"preference bounds");
            q.School=true;Check(store.Save(q)&&store.Load().Recent.Count==0,"school mode clears recent destinations");
            File.WriteAllText(Path.Combine(root,"preferences.json"),"{");
            Check(store.Load().Language==Language.Bilingual&&store.Warning=="backup","recover last valid preferences");
        }
        finally { Directory.Delete(root,true); }
    }

    private static void CheckWords()
    {
        string root=Directory.CreateTempSubdirectory("material-words-").FullName;
        try
        {
            string src=Path.Combine(root,"source.json");
            var words=new PersonalWording(root);
            File.WriteAllText(src,"""{"schemaVersion":1,"entries":{"Open":"Show","open":"show","Open file":"Browse","file":"item","Show":"Reveal"}}""");
            Check(words.Import(src)&&words.Apply("Open file now")=="Browse now","longest match");
            Check(words.Apply("Open")=="Show"&&words.Apply("open")=="show"&&words.Apply("reopen")=="reopen","case and word boundaries");
            var reload=new PersonalWording(root);
            Check(reload.Restore()&&reload.Apply("Open")=="Show","wording persistence");
            foreach(var invalid in new[]{"{}","{","""{"schemaVersion":2,"entries":{}}""",
                """{"schemaVersion":1,"entries":{"a":"b","a":"c"}}""","""{"schemaVersion":1,"entries":{"__proto__":"v"}}""",
                """{"schemaVersion":1,"entries":{"ok":3}}""","""{"schemaVersion":1,"entries":{},"extra":1}""",
                new string('z',PersonalWording.MaxBytes+1)})
            {
                File.WriteAllText(src,invalid);
                Check(!reload.Import(src)&&reload.Apply("Open")=="Show","reject invalid update without modifying active wording");
            }
            Check(reload.Clear()&&reload.Apply("Open")=="Open"&&!File.Exists(Path.Combine(root,"wording.json")),"clear and restore");
        }
        finally { Directory.Delete(root,true); }
    }

    private static async Task CheckTransactions()
    {
        int reads=0,writes=0,stored=40;
        var c=new SystemSetting("test","sound","Level","音量","Test","測試",0,100,1,"%",()=>{reads++;return stored;},v=>{writes++;stored=v;});
        var service=new SettingTransaction(false);
        Check((await new SettingTransaction(true).ApplyAsync(c,40,80)).State==ChangeState.ReadOnly&&writes==0,"read-only mode");
        Check((await service.ApplyAsync(c,40,200)).State==ChangeState.Invalid&&writes==0,"refuse out-of-bounds writes");
        Check((await service.ApplyAsync(c,39,50)).State==ChangeState.Conflict&&writes==0,"reject stale state");
        Check(await service.ApplyAsync(c,40,50)==new Reading(50,ChangeState.Confirmed)&&writes==1&&reads==3,"write and confirm");
        Check((await service.ApplyAsync(c with { Write=_=>{} },50,80)).State==ChangeState.Different,"readback mismatch");
        Check((await service.ApplyAsync(c with { Write=_=>throw new UnauthorizedAccessException() },50,55)) is
            { State: ChangeState.Failed, Value:50 },"failed writes retain confirmed state");
        Check((await service.ReadAsync(c with {Read=()=>throw new NotSupportedException()})).Value==null,"missing device");
        string selected = "A";
        int targetWrites = 0;
        var keyed = c with { Bind=()=>
        {
            string original = selected;
            return new BoundSetting(original,()=>50,v=>{ if (original!=selected) throw new InvalidOperationException();targetWrites++; });
        }};
        Reading baseline = await service.ReadAsync(keyed);
        selected="B";
        Check((await service.ApplyAsync(keyed,baseline,51)).State==ChangeState.Conflict && targetWrites==0,
            "matching values from another target do not authorize an update");
        Check((await service.ApplyAsync(keyed,50,51)).State==ChangeState.Conflict && targetWrites==0,
            "numeric-only callers cannot write a bound control");
        var pair=await Task.WhenAll(service.ApplyAsync(c,50,57),service.ApplyAsync(c,50,58));
        Check(pair.Count(r=>r.State==ChangeState.Confirmed)==1 && pair.Count(r=>r.State==ChangeState.Conflict)==1,"serialize competing writes");
    }

    private static async Task LiveReads()
    {
        RegionFormatChecks.LiveReads(Check);
        var endpoints=await Task.Run(()=>Devices.AudioEndpoints.Read((en,_)=>en)).WaitAsync(TimeSpan.FromSeconds(15));
        var active=endpoints.Where(row=>row.Endpoint!=null).Select(row=>row.Endpoint!).ToList();
        Check(active.All(endpoint=>endpoint.Scalar is >=0 and <=1 && !string.IsNullOrWhiteSpace(endpoint.Id)) &&
              active.Select(endpoint=>endpoint.Id).Distinct().Count()==active.Count,"read individual audio levels without recording");
        Console.WriteLine($"Audio levels readable: {active.Count}");
        var displays=Display.DisplayInventory.Read();
        foreach (var screen in displays)
        {
            if (!screen.Modes.TryGetValue(screen.Resolution,out var rates) || !rates.Contains(screen.Rate)) continue;
            int? test=Display.DisplayInventory.CheckMode(screen,screen.Resolution,screen.Rate);
            Console.WriteLine(test is null?"Driver validation unavailable.":"Driver test returned "+test);
        }
        var service=new SettingTransaction(true);
        foreach(var setting in DeviceControls.All)
        {
            var reading=await service.ReadAsync(setting).WaitAsync(TimeSpan.FromSeconds(5));
            Console.WriteLine($"{setting.Id}: {reading.State}");
            Check(reading.State is ChangeState.Confirmed or ChangeState.Unavailable,"device query safety");
        }
        var packages=await Task.Run(InstalledInventory.Apps).WaitAsync(TimeSpan.FromSeconds(25));
        Check(packages.Select(p=>p.FamilyName).Distinct(StringComparer.OrdinalIgnoreCase).Count()==packages.Count,
            "current-user package families are unique");
        var updates=await Task.Run(()=>InstalledInventory.Updates(20)).WaitAsync(TimeSpan.FromSeconds(20));
        Check(updates.Count <= 20 && updates.All(row=>row.Date==null || row.Date.Value.Offset==TimeSpan.Zero),"bounded update history");
        Console.WriteLine("Read local packages and update history without exporting records.");
        var network=await Task.Run(Devices.ProfileSnapshot.Current).WaitAsync(TimeSpan.FromSeconds(15));
        if (network!=null)
        {
            using var limit=new CancellationTokenSource(TimeSpan.FromSeconds(16));
            var usage=await Devices.ProfileUsage.ReadAsync(network.Profile,
                Devices.UsageWindow.ForDays(DateTimeOffset.UtcNow,1),limit.Token).WaitAsync(limit.Token);
            Console.WriteLine(usage==null?"Usage history unavailable.":"Read local usage totals without exporting network data.");
            if (usage!=null) Check(usage.HoursReturned is >0 and <=24 && usage.Sent>=0 && usage.Received>=0,
                "bounded usage records");
        }
        var radios=await DeviceRadios.ReadAsync().WaitAsync(TimeSpan.FromSeconds(5));
        Console.WriteLine($"Radio readings available: {radios.Count(x=>x.Enabled.HasValue)}");
    }
}
