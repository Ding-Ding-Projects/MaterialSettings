using MaterialSettings.Display;
using MaterialSettings.Platform;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private void Add(UIElement item) => PageContent.Children.Add(item);
    private TextBlock SectionLabel(string title) => Text(title,18,"Ink",true).Space(2,13,0,12);
    private void Heading(string title, string? summary = null)
    {
        var name = Text(title,_narrow ? 27 : 32,"Ink",true).Space(0,0,0,string.IsNullOrWhiteSpace(summary) ? 17 : 4);
        name.Focusable = true; KeyboardNavigation.SetIsTabStop(name,false);
        AutomationProperties.SetHeadingLevel(name,AutomationHeadingLevel.Level1);
        _focusTargets["heading"] = name;
        Add(name.Named(title,"Heading"));
        if (!string.IsNullOrWhiteSpace(summary)) Add(Text(summary,14,"Secondary").Space(0,1,0,20));
    }

    private Button ActionRow(string glyph, string title, string summary, Action action, string tail = "\uE76C")
    {
        var b = Button(title, action, "Ghost");
        b.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        b.MinHeight = _prefs.Compact && !_drawer ? 48 : 60;
        b.Padding = new Thickness(_narrow ? 12 : 19, _prefs.Compact ? 8 : 13, _narrow ? 12 : 20, _prefs.Compact ? 8 : 13);
        var words = Stack(Text(title,15,"Ink",true));
        if (!string.IsNullOrWhiteSpace(summary)) words.Children.Add(Sub(summary));
        var icon = Icon(glyph,20).Space(0,0,_narrow ? 13 : 18);
        icon.Width = 23;
        var left = Columns(icon,words,false);
        b.Content = string.IsNullOrEmpty(tail) ? left : Columns(left, Icon(tail,13,"Secondary").Space(10));
        AutomationProperties.SetHelpText(b,summary);
        return b;
    }

    private Button DestinationRow(Destination page, bool compact = false)
    {
        var b = ActionRow(page.Glyph, page.Name(_language), compact ? "" : page.Description(_language),
            () => Navigate(page.Id)).Named(page.Name(_language), "Page." + page.Id);
        AttachDestinationMenu(b,page);
        _focusTargets.TryAdd(page.Id,b);
        return b;
    }

    private Border Group(IEnumerable<FrameworkElement> items)
    {
        var rows = new StackPanel();
        foreach (var row in items)
        {
            if (rows.Children.Count > 0) rows.Children.Add(Separator());
            rows.Children.Add(row);
        }
        return Card(rows, 0);
    }

    private void ListDestinations(IEnumerable<Destination> nodes, string? title = null)
    {
        var pages = nodes.ToArray();
        if (pages.Length == 0) return;
        if (title != null) Add(SectionLabel(title));
        Add(Group(pages.Select(p => DestinationRow(p))));
    }

    private void BuildSection(Destination section)
    {
        Heading(section.Name(_language));
        var children = DirectoryIndex.Children(section.Id).ToList();
        if (section.Id == "system") DeviceBanner();
        if (section.Id is "devices" or "network") Add(RadioPanel(section.Id == "devices" ? "Bluetooth" : "WiFi"));
        if (section.Id == "update") UpdateSummary();
        if (section.Id == "accounts") AccountSummary();
        if (section.Id == "time") ClockSummary();
        if (section.Id == "personalization") AppearanceSummary();
        if (section.Id == "apps") ApplicationsSummary();
        if (section.Id == "gaming") GamingSummary();
        if (section.Id == "accessibility") Add(TextScalePreview());
        if (section.Id == "privacy") PrivacySummary();
        if (section.Id == "privacy")
        {
            int start = children.FindIndex(d => d.Id == "privacy-location");
            if (start > 0)
            {
                ListDestinations(children.Take(start), T("Security and Windows permissions","保安同 Windows 權限"));
                ListDestinations(children.Skip(start), T("App permissions","應用程式權限"));
            }
            else ListDestinations(children);
        }
        else if (section.Id == "accessibility")
        {
            var hearing = children.FindIndex(p=>p.Id=="easeofaccess-audio");
            var input = children.FindIndex(p=>p.Id=="easeofaccess-speechrecognition");
            ListDestinations(children.Take(hearing),T("Vision","視覺"));
            ListDestinations(children.Skip(hearing).Take(input-hearing),T("Hearing","聽覺"));
            ListDestinations(children.Skip(input),T("Interaction","互動"));
        }
        else ListDestinations(children);
        Add(WindowsButton(section));
    }

    private void BuildDetail(Destination page)
    {
        Heading(page.Name(_language),page.Description(_language));
        var display = DisplayPanels.Create(page.Id,T,Notify,_narrow,Private);
        if (display != null) Add(display);
        if (page.Id == "network-wifi") Add(RadioPanel("WiFi"));
        if (page.Id == "bluetooth") Add(RadioPanel("Bluetooth"));
        AddData(page.Id);
        var readings = PlatformInsights.Read(page.Id);
        if (readings.Count != 0)
        {
            var items = readings.Select(r => Fact(T(r.Label,r.Cantonese), T(r.Value,r.ValueCantonese)));
            Add(Group(items));
        }
        var settings = DeviceControls.All.Where(c => c.Page == page.Id).ToList();
        if (settings.Count > 0)
        {
            Add(Group(settings.Select(c=>SettingRow(c))));
        }
        var devices = Devices.DevicePanels.Create(page.Id, T, Notify, _narrow, Private, _start.ReadOnly);
        if (devices != null) Add(devices);
        var children = DirectoryIndex.Children(page.Id).ToArray();
        ListDestinations(children,T("Options","選項"));
        if (Catalog.SettingGuides.All.TryGetValue(page.Id, out var guide))
        {
            var task = Text(T(guide.Task,guide.TaskCantonese),16,"Ink",true);
            var steps = Text(T(guide.Steps,guide.StepsCantonese),14,"Ink").Space(0,8);
            var note = Text(T(guide.Caveat,guide.CaveatCantonese),13,"Secondary").Space(0,8);
            var explanation = Stack(Text(T("In Windows Settings","喺 Windows 設定入面"),13,"Accent",true).Space(0,0,0,7),task,steps,note);
            var guided = Columns(Icon("\uE897",20).Space(0,1,14,0),explanation,false);
            Add(Card(guided,18));
        }
        Add(WindowsButton(page));
        var related = DirectoryIndex.Children(page.Parent!).Where(x=>x.Id!=page.Id).Take(4).ToArray();
        if (related.Length > 0)
        {
            Add(SectionLabel(T("Related settings","相關設定")));
            Add(Group(related.Select(p=>DestinationRow(p,true))));
        }
    }

    private FrameworkElement WindowsButton(Destination target)
    {
        var landing = DirectoryIndex.Routes.Values.FirstOrDefault(d=>d.Id == target.Target);
        string name = landing?.Name(_language) ?? target.Name(_language);
        var b = ActionRow("\uE8A7",T("Open in Windows Settings","喺 Windows 設定開啟"),
            target.Id != target.Target && !target.Section ?
                T("Continue in the corresponding Windows page.","請喺相應嘅 Windows 頁面繼續。") + "  " + name :
                T("Windows manages the remaining options and permissions.","其餘選項同權限由 Windows 管理。"),
            () => Handoff(target), "\uE89F");
        b.Named(T("Open in Windows Settings","喺 Windows 設定開啟") + " · " + name,"Windows." + target.Id);
        b.ToolTip = DirectoryIndex.SafeLink(target.Id)?.OriginalString;
        return Card(b, 0, "Subtle");
    }

    private void Handoff(Destination target)
    {
        if (_start.ReadOnly) { Notify(T("External actions are off in read-only mode.","唯讀模式唔會開啟外部設定。")); return; }
        bool started = DirectoryIndex.RequestWindows(target.Id);
        Notify(started ? T("Sent to Windows Settings. Availability varies by edition and device.",
            "已送交 Windows 設定。可用選項視乎版本同裝置。") :
            T("Windows could not open this page. Press Win+I to open Settings.","Windows 開唔到呢一頁。請按 Win+I 開啟設定。"));
    }

    private void BuildAll()
    {
        Heading(T("All settings","所有設定"),T("Browse by category, or pin a page to Home.","按分類瀏覽，或者將頁面釘選到首頁。"));
        foreach (var section in DirectoryIndex.Sections.Skip(1))
        {
            var items = DirectoryIndex.Routes.Values.Where(d=>d.Category == section.Id && !d.Section).ToList();
            var group = new Expander { Header = section.Name(_language) + "  (" + items.Count + ")", FontSize = 16 }
                .Paint(Control.ForegroundProperty,"Ink").Named(section.Name(_language));
            group.Expanded += (_,_) => group.Content ??= Stack(items.Select(p=>DestinationRow(p,true)).ToArray());
            Add(Card(group,15));
        }
    }
}
