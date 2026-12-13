using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private void OpenLayer(string id, double width, bool drawer = false)
    {
        if (_layer == null) _opener = Keyboard.FocusedElement;
        _layer = id;
        SheetContent.Children.Clear();
        SheetScroll.ScrollToHome();
        Layer.Visibility = Visibility.Visible;
        Sheet.HorizontalAlignment = drawer ? HorizontalAlignment.Left : HorizontalAlignment.Center;
        Sheet.VerticalAlignment = drawer ? VerticalAlignment.Stretch : VerticalAlignment.Top;
        Sheet.Width = width;
        Sheet.MaxHeight = Math.Max(120, ActualHeight - TitleStrip.ActualHeight - 32);
        Sheet.MaxWidth = Math.Max(260, ActualWidth - 30);
        PageFrame.IsEnabled = Rail.IsEnabled = false;
        if (id != "search") Animate(Sheet, "Sheet");
    }

    private void CloseLayer(bool restore = true)
    {
        if (_layer == null) return;
        var previous = _layer;
        _layer = null;
        Layer.Visibility = Visibility.Collapsed;
        SheetContent.Children.Clear();
        PageFrame.IsEnabled = Rail.IsEnabled = true;
        if (restore && _opener is UIElement e && e.IsVisible) e.Focus();
        _opener = null;
        if (previous == "search") ResetSearch();
    }

    private void FirstInSheet() =>
        Dispatcher.InvokeAsync(() => Sheet.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)), DispatcherPriority.Loaded);

    private Grid SheetHeader(string title)
    {
        var close = IconButton("\uE711", T("Close","關閉"), () => CloseLayer(), "CloseSheet");
        return Columns(Text(title,19,"Ink",true).Space(9), close).Space(0,0,0,7);
    }

    private void OpenTabs() => BrowseDestinations(false);
    private void PickPins() => BrowseDestinations(true);

    private void BrowseDestinations(bool pins)
    {
        OpenLayer(pins ? "pins" : "tabs", 630);
        SheetContent.Children.Add(SheetHeader(pins ? T("Pin settings to Home","釘選設定到首頁") : T("Open a tab","開啟分頁")));
        var list = new StackPanel();
        void Populate(Predicate<string> matches)
        {
            list.Children.Clear();
            if (!pins && _prefs.Tabs.Count > 0)
            {
                list.Children.Add(SectionLabel(T("Open tabs","已開啟嘅分頁")));
                foreach (var id in _prefs.Tabs.ToArray())
                {
                    var item = DirectoryIndex.Resolve(id);
                    string label = item.Name(_language);
                    var open = ActionRow(item.Glyph, label, "", () => Navigate(id));
                    var close = IconButton(_prefs.LockedTabs.Contains(id) ? "\uE72E" : "\uE711",
                        T("Close tab","關閉分頁") + " " + label, () => CloseTab(id));
                    list.Children.Add(Columns(open, close));
                }
            }
            list.Children.Add(SectionLabel(T("Destinations","目的地")));
            foreach (var row in _index.Where(x => x.Control == null && matches(x.Index)))
            {
                var item = row.Page;
                if (pins && item.Id == "home") continue;
                var entry = ActionRow(item.Glyph, row.Name, row.Context, () => { if (!pins) AddTab(item.Id); },
                    pins ? (_prefs.Pins.Contains(item.Id) ? "\uE73E" : "\uE710") : "\uE710");
                if (pins)
                {
                    entry.Click += (_, _) =>
                    {
                        double y = SheetScroll.VerticalOffset;
                        Pin(item.Id); Populate(matches); SheetScroll.ScrollToVerticalOffset(y);
                        if (list.Children.OfType<Button>().FirstOrDefault(b => (string?)b.Tag == item.Id) is { } next) next.Focus();
                    };
                }
                entry.Tag = item.Id;
                list.Children.Add(entry);
            }
        }
        var filter = LocalFilter(T("Filter destinations","篩選目的地"), Populate);
        SheetContent.Children.Add(filter);
        SheetContent.Children.Add(list);
        Populate(_ => true);
        FirstInSheet();
    }

    private void OpenCommands()
    {
        OpenLayer("commands", 560);
        SheetContent.Children.Add(SheetHeader(T("Commands","指令")));
        var commands = new (string Name,string Glyph,string Hint,Action Run)[]
        {
            (T("Find a setting","搵設定"),"\uE721","Ctrl+K",()=>SearchInput.Focus()),
            (T("Open a tab","開啟分頁"),"\uE710","Ctrl+T",OpenTabs),
            (T("Pin a setting","釘選設定"),"\uE718","",PickPins),
            (T("Preferences","程式偏好"),"\uE713","Ctrl+,",()=>Navigate("preferences")),
            (T("Switch light or dark theme","切換淺色或深色"),"\uE793","",()=>{_prefs.Theme=Theme.Dark?Appearance.Light:Appearance.Dark;Consumed(true);}),
            (T("Refresh","重新整理"),"\uE72C","F5",()=>Render(true)),
            (DirectoryIndex.Guide.Name(_language),"\uE897","F1",()=>Navigate("guide")),
            (T("Run setup again","再行一次設定精靈"),"\uE768","",StartWizard),
            (T("Load personal wording","載入個人詞語"),"\uE8E5","",PickWording)
        };
        var list = new StackPanel();
        void Populate(Predicate<string> matches)
        {
            list.Children.Clear();
            foreach (var cmd in commands.Where(c => matches(c.Name + " " + c.Hint)))
                list.Children.Add(ActionRow(cmd.Glyph,cmd.Name,cmd.Hint,()=>{ CloseLayer(false); cmd.Run(); }));
            foreach (var row in _index.Where(r => matches(r.Index)))
                list.Children.Add(ActionRow(row.Page.Glyph,row.Name,row.Context,()=>Navigate(row.Page.Id,row.Control)));
        }
        SheetContent.Children.Add(LocalFilter(T("Search commands","搜尋指令"),Populate));
        SheetContent.Children.Add(list); Populate(_=>true); FirstInSheet();
    }
}
