using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MaterialSettings.Catalog;
using MaterialSettings.Core;

namespace MaterialSettings.Tests;

// This host uses the actual desktop assembly, its XAML, providers, startup handler
// and window. Test code and output paths are absent from the distributed program.
internal sealed class WindowChecks(MainWindow window, string output)
{
    private readonly List<string> _actions = [];
    private readonly List<object> _geometry = [];
    private readonly FrameworkElement _root = (FrameworkElement)window.Content;
    private static string Hash(string file) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant();

    public static int Run(string[] args)
    {
        int at = Array.IndexOf(args,"--test-profile");
        if (at < 0 || at+1 >= args.Length || !Guid.TryParseExact(args[at+1],"N",out Guid id)) return 2;
        var options = StartOptions.Read(args);
        if (!options.ReadOnly || !options.Profile.EndsWith(id.ToString("N"),StringComparison.Ordinal)) return 2;
        string output = Path.Combine(options.Profile,"runs",Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        var store = new PreferenceStore(options.Profile);
        if (args.Contains("--matrix") || args.Contains("--inventory") || args.Contains("--gallery") || args.Contains("--scales"))
        {
            var prefs = new Preferences { SetupComplete=true, Motion=false, Sounds=false, Privacy=true,
                Theme=args.Contains("--dark")? Appearance.Dark : Appearance.Light,
                Language=args.Contains("--bilingual")? Language.Bilingual: args.Contains("--cantonese")? Language.Cantonese:Language.English };
            if (!store.Save(prefs)) return 3;
        }
        File.WriteAllText(Path.Combine(output,"start.json"),JsonSerializer.Serialize(new
        {
            process=Environment.ProcessId, start=Process.GetCurrentProcess().StartTime.ToUniversalTime(),
            assembly=Hash(typeof(App).Assembly.Location), host=Hash(Environment.ProcessPath!), created=DateTimeOffset.UtcNow
        }));
        var app = new App();
        app.InitializeComponent();
        int result = 1;
        app.Startup += (_,_) => app.Dispatcher.InvokeAsync(async () =>
        {
            try
            {
                var shell=(MainWindow)app.MainWindow;
                var test=new WindowChecks(shell,output);
                await test.Execute(args,store);
                File.WriteAllText(Path.Combine(output,"results.json"),JsonSerializer.Serialize(new
                {
                    status="passed", actions=test._actions, observations=test._geometry,
                    hwnd=new WindowInteropHelper(shell).Handle.ToInt64(), ended=DateTimeOffset.UtcNow
                }));
                result=0;
            }
            catch(Exception e) { File.WriteAllText(Path.Combine(output,"failed.txt"),e.ToString()); }
            finally { app.Shutdown(result); }
        },DispatcherPriority.ApplicationIdle);
        try { app.Run(); }
        catch(Exception e) { File.WriteAllText(Path.Combine(output,"failed.txt"),e.ToString()); return 1; }
        return result;
    }

    private async Task Execute(string[] args,PreferenceStore store)
    {
        await Settle(1100);
        if (args.Contains("--scales"))
        {
            foreach (var size in new[] { (w:1280, h:900), (w:360, h:440) })
            {
                window.Width=size.w;
                window.Height=size.h;
                await Settle(440);
                foreach (string target in new[]{"home", "system", "personalization", "preferences", "guide"})
                {
                    var entry=DirectoryIndex.Resolve(target);
                    await NavigateThroughSearch(target,entry.Title);
                    foreach(int density in new[]{96,120,144,192})
                        await Snapshot($"{target}-{size.w}x{size.h}-{density}dpi",density);
                }
            }
            return;
        }
        if (args.Contains("--inventory"))
        {
            foreach(var category in SettingsCatalog.Categories)
            {
                await Invoke("Nav."+category.Id,40);
                AssertId("Heading",args.Contains("--cantonese") ? category.Cantonese : category.Title);
                foreach (var page in SettingsCatalog.Pages.Where(x=>x.CategoryId==category.Id))
                {
                    await NavigateThroughSearch(page.Id,page.Title);
                    Observe(page.Id);
                }
            }
            return;
        }
        if (args.Contains("--gallery") || args.Contains("--matrix"))
        {
            window.Width = 1280; window.Height = 900;
            await Settle(400);
            await Snapshot("home");
            foreach(var category in SettingsCatalog.Categories)
            {
                await Invoke("Nav."+category.Id);
                await Snapshot(category.Id);
            }
            foreach(string id in new[]{"display","sound","mousetouchpad","power-timeouts","fonts","network-status","privacy-webcam","windowsupdate-history","preferences","guide"})
            {
                var entry=DirectoryIndex.Resolve(id);
                await NavigateThroughSearch(id,entry.Title);
                await Snapshot(id);
            }
            await NavigateThroughSearch("all",DirectoryIndex.All.Title);
            var byKind=Find<ComboBox>("WorkflowFilter");
            foreach(var kind in Enum.GetValues<WorkflowKind>())
            {
                byKind.SelectedIndex=(int)kind+1;
                await Settle(105);
                int expected=SettingsCatalog.Pages.Count(p=>SettingWorkflows.For(p.Id)==kind);
                Assert(Find<TextBlock>("AllSettingsCount").Text.Contains(expected.ToString()),
                    "All settings workflow filter "+kind);
            }
            byKind.SelectedIndex=1;
            await Settle(90);
            await Snapshot("all-editable");
            Find<Expander>("AllSection.accessibility").IsExpanded=true;
            await Settle(80);
            await Invoke("AllPage.accessibility-sticky-keys");
            await Settle(300);
            Assert(!Find<FrameworkElement>("Control.keyboard-sticky-keys").IsEnabled,"Read-only Sticky Keys detail editor");
            await NavigateThroughSearch("sound-defaultinputproperties",DirectoryIndex.Resolve("sound-defaultinputproperties").Title);
            await Settle(460);
            Assert(!Find<FrameworkElement>("Control.microphone-level").IsEnabled,"Read-only default input editor");
            await CheckDisplayAndFormats();
            await NavigateThroughSearch("colors",DirectoryIndex.Resolve("colors").Title);
            var color=Find<TextBox>("PreviewAccent");
            var status=Find<TextBlock>("PreviewStatus");
            color.Text="#GG0000";
            await Settle(90);
            Assert(status.Text.Contains("six hexadecimal")||status.Text.Contains("六位十六進制"),"Color rejected");
            color.Text="#176746";
            await Settle(100);
            Assert(status.Text.Contains('#')&&!status.Text.Contains("six hexadecimal")&&!status.Text.Contains("六位十六進制"),"Valid color rendered");
            await Snapshot("colors");
            await NavigateThroughSearch("network-data-usage",DirectoryIndex.Resolve("network-data-usage").Title);
            Assert(!Walk(window).OfType<FrameworkElement>().Any(el=>AutomationProperties.GetAutomationId(el)=="NetworkUsageRefresh"),
                "Private session omits usage query controls");
            await Invoke("Nav.home");
            if (args.Contains("--matrix"))
            {
                window.Width=360; window.Height=740; await Settle(440);
                await Snapshot("narrow-home");
                await Invoke("MenuButton");
                await Snapshot("narrow-drawer");
                await Invoke("Nav.system");
                await Snapshot("narrow-system");
                await Invoke("Page.display");
                await Snapshot("narrow-display");
                await Invoke("More");
                await Snapshot("narrow-more");
            }
            return;
        }
        if (args.Contains("--resume"))
        {
            AssertId("Heading","Home"); await Snapshot("resumed"); return;
        }
        await CheckAssistiveRange();
        await CheckPendingChoice();
        await Snapshot("welcome");
        await Invoke("Language.Bilingual");
        await Snapshot("language");
        Assert(store.Load().Language == Language.Bilingual,"Bilingual language persisted");
        await Invoke("Language.English");
        await Invoke("Next");
        await Snapshot("appearance");
        await Invoke("Theme.Dark"); await Snapshot("dark");
        Assert(store.Load().Theme==Appearance.Dark,"Dark theme persisted");
        await Invoke("Theme.Light");
        await Invoke("Next");
        await Snapshot("pins");
        await Invoke("Next");
        Assert(store.Load().SetupComplete,"Setup completed");
        await Snapshot("home");
        await Invoke("Nav.system");
        await Invoke("Page.sound");
        await Snapshot("sound");
        AssertId("Heading","Sound");
        await Invoke("BackButton"); AssertId("Heading","System");
        await Invoke("NextButton"); AssertId("Heading","Sound");
        var search = Find<TextBox>("Find");
        search.Text="mouse"; await Settle(340);
        await Snapshot("results");
        await Invoke("SearchResult.mousetouchpad");
        await Snapshot("mouse");
        await Invoke("PatternButton");
        var pattern=Find<TextBox>("PatternInput");
        pattern.Text="[";
        Assert(!Find<Button>("ApplyPattern").IsEnabled,"Invalid pattern refused");
        await Snapshot("pattern-error");
        pattern.Text="^Display$";
        await Invoke("ApplyPattern",420);
        await Invoke("SearchResult.display",450);
        AssertId("Heading","Display");
        await Snapshot("display");
        await Invoke("PinCurrent");
        Assert(!store.Load().Pins.Contains("display"),"Unpin persisted");
        await Invoke("PinCurrent");
        Assert(store.Load().Pins.Contains("display"),"Pin persisted");
        await Invoke("Nav.preferences");
        await Snapshot("preferences");
        await Invoke("Nav.home");
        await Snapshot("complete");
    }

    private async Task CheckDisplayAndFormats()
    {
        await NavigateThroughSearch("display-advanced",DirectoryIndex.Resolve("display-advanced").Title);
        var resolution=Walk(window).OfType<ComboBox>().FirstOrDefault(c=>AutomationProperties.GetAutomationId(c)=="DisplayResolutionPreview");
        if (resolution != null && resolution.Items.Count > 0)
        {
            resolution.SelectedIndex=(resolution.SelectedIndex+1)%resolution.Items.Count;
            await Settle(100);
            Assert(Find<ComboBox>("DisplayRatePreview").Items.Count>0,"Resolution change refreshes available rates");
            if (Find<Button>("CheckDisplayMode").IsEnabled)
            {
                await Invoke("CheckDisplayMode");
                Assert(Find<TextBlock>("DisplayModeVerdict").Text.Contains("Hz"),"Read the driver test response for the selected mode");
            }
            else
            {
                Assert(!string.IsNullOrEmpty(Find<TextBlock>("DisplayModeVerdict").Text),"Explain unavailable monitor identity");
                Find<Button>("CheckDisplayMode").BringIntoView();
            }
        }
        await Snapshot("mode-check");
        foreach(var id in new[]{"nightlight","easeofaccess-colorfilter"})
        {
            await NavigateThroughSearch(id,DirectoryIndex.Resolve(id).Title);
            var strength=Find<Slider>("FilterStrength");
            strength.Value=78;
            if(id!="nightlight") Find<ComboBox>("FilterType").SelectedIndex=2;
            await Settle(100);
            Assert(Walk(window).OfType<TextBlock>().Any(x=>x.Text.Contains("78%")),"Preview updated for "+id);
            await Snapshot(id);
        }
        await NavigateThroughSearch("regionformatting",DirectoryIndex.Resolve("regionformatting").Title);
        await Settle(490);
        foreach(var field in Enum.GetValues<Platform.RegionFormatField>())
        {
            var picker=Find<ComboBox>("Choice.Region."+field);
            Assert(!picker.IsEnabled && picker.Items.Count>0 && picker.SelectedIndex>=0,
                "Regional choices available and protected in read-only mode: "+field);
        }
        await Snapshot("regionformatting");
        await NavigateThroughSearch("sound-devices",DirectoryIndex.Resolve("sound-devices").Title);
        Assert(!Walk(window).OfType<FrameworkElement>().Any(el=>AutomationProperties.GetAutomationId(el).StartsWith("EndpointApply")),
            "Private mode hides device-specific audio editors");
    }

    private async Task CheckPendingChoice()
    {
        int writes=0, pending=0;
        var editor=Presentation.PendingChoice.Create("test-choice",0,"Routing",["Focus","Hybrid","Pointer"],
            "Apply",n=>pending=n,n=>{ writes++; return Task.CompletedTask; },true);
        var layer=(Grid)_root;
        layer.Children.Add(editor);
        try
        {
            await Settle(55);
            var picker=(ComboBox)editor.Children[0];
            var apply=(Button)editor.Children[1];
            picker.SelectedIndex=1;
            Assert(pending==1 && writes==0 && apply.IsEnabled,"Choosing an option only previews the setting");
            picker.SelectedIndex=0;
            Assert(pending==0 && writes==0 && !apply.IsEnabled,"Returning to the current setting cancels the proposal");
            picker.SelectedIndex=2;
            await Invoke("Apply.test-choice",80);
            Assert(writes==1 && pending==2,"Explicit Apply submits the selected choice exactly once");
        }
        finally { layer.Children.Remove(editor); }
    }

    private async Task CheckAssistiveRange()
    {
        int written=0, draft=0;
        var fake=new Platform.SystemSetting("fixture","sound","Level","音量","","",0,100,1,"%",()=>40,v=>written=v);
        var editor=Presentation.PendingRange.Create(fake,40,"Level","Apply",v=>draft=v,v=>{fake.Write(v);return Task.CompletedTask;},false);
        var layer=(Grid)_root;
        layer.Children.Add(editor);
        try
        {
            await Settle(55);
            var slider=(Slider)editor.Children[0];
            var range=(IRangeValueProvider)new SliderAutomationPeer(slider).GetPattern(PatternInterface.RangeValue)!;
            range.SetValue(62);
            await Settle(60);
            Assert(written==0 && draft==62 && ((Button)editor.Children[1]).IsEnabled,"UI Automation changes only the draft");
            await Invoke("Apply.fixture",80);
            Assert(written==62,"Explicit Apply commits an assistive slider draft");
        }
        finally { layer.Children.Remove(editor); }
    }

    private async Task NavigateThroughSearch(string id,string title)
    {
        var search=Find<TextBox>("Find");
        search.Text=id;await Settle(205);
        await Invoke("SearchResult."+id,55);
        if (!Find<TextBlock>("Heading").Text.Contains(title) && !Find<TextBlock>("Heading").Text.Contains(DirectoryIndex.Resolve(id).Cantonese))
            throw new InvalidOperationException("Unexpected destination "+id);
    }

    private void Assert(bool result,string title)
    {
        if (!result) throw new InvalidOperationException(title);
        _actions.Add(title);
    }
    private void AssertId(string id,string title) => Assert(Find<TextBlock>(id).Text.Contains(title),"Reached "+title);
    private T Find<T>(string id) where T : FrameworkElement
    {
        var items=Walk(window).OfType<T>().Where(x=>x.IsVisible &&
            (AutomationProperties.GetAutomationId(x)==id || x.Name==id)).ToArray();
        return items.LastOrDefault()??throw new InvalidOperationException("Missing visible control "+id);
    }

    private async Task Invoke(string id,int delay=220)
    {
        var button=Find<Button>(id);
        if (!button.IsEnabled) throw new InvalidOperationException("Disabled control "+id);
        button.BringIntoView();
        var peer = UIElementAutomationPeer.CreatePeerForElement(button) ?? new ButtonAutomationPeer(button);
        ((IInvokeProvider)peer.GetPattern(PatternInterface.Invoke)!).Invoke();
        _actions.Add("Invoke "+id);
        await Settle(delay);
    }

    private static IEnumerable<DependencyObject> Walk(DependencyObject item)
    {
        yield return item;
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(item);i++)
        foreach(var child in Walk(VisualTreeHelper.GetChild(item,i))) yield return child;
    }

    private async Task Settle(int delay)
    {
        await Task.Delay(delay);
        await window.Dispatcher.InvokeAsync(window.UpdateLayout, DispatcherPriority.ContextIdle);
    }

    private void Observe(string id)
    {
        var items=Walk(_root).OfType<FrameworkElement>().Where(x=>x.IsVisible).ToArray();
        var bounds = items.OfType<TextBlock>().Where(x=>x.ActualWidth>0&&x.ActualHeight>0
            && x.TextTrimming==TextTrimming.None && x.TextWrapping!=TextWrapping.NoWrap
            && x.DesiredSize.Height>x.ActualHeight+x.Margin.Top+x.Margin.Bottom+2)
            .Select(x=>new { name=x.Name, x.ActualWidth,x.ActualHeight,requested=x.DesiredSize.Height }).ToArray();
        _geometry.Add(new{ id, width=_root.ActualWidth, height=_root.ActualHeight,
            dpi=VisualTreeHelper.GetDpi(_root).PixelsPerInchX, elements=items.Length, overflow=bounds });
    }

    private async Task Snapshot(string id, int density=96)
    {
        await Settle(210);
        Observe(id);
        var width=(int)Math.Ceiling(_root.ActualWidth*density/96);
        var height=(int)Math.Ceiling(_root.ActualHeight*density/96);
        if (width<=0||height<=0||width>4000||height>4000) throw new InvalidDataException("Unexpected client size");
        var bitmap=new RenderTargetBitmap(width,height,density,density,PixelFormats.Pbgra32);
        bitmap.Render(_root);
        var encoder=new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        string path=Path.Combine(output,id+".png");
        using(var stream=File.Create(path)) encoder.Save(stream);
        File.AppendAllText(Path.Combine(output,"frames.jsonl"),JsonSerializer.Serialize(new{
            id,width,height,hash=Hash(path),at=DateTimeOffset.UtcNow,
            method=$"WPF RenderTargetBitmap at {density} DPI",hwnd=new WindowInteropHelper(window).Handle.ToInt64()})+"\n");
    }
}
