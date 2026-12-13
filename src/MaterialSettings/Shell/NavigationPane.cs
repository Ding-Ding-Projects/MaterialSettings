using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private readonly Dictionary<string, Button> _railButtons = [];
    private void BuildRail()
    {
        _railButtons.Clear(); Navigation.Children.Clear(); RailBottom.Children.Clear();
        Profile.Content = _compactRail || _drawer ? null : ProfileButton();
        foreach (var item in DirectoryIndex.Sections)
        {
            var b = NavButton(item, _compactRail);
            Navigation.Children.Add(b);
            _railButtons.Add(item.Id, b);
        }
        RailBottom.Children.Add(Separator().Space(10,7,10,6));
        foreach (var item in new[] { DirectoryIndex.Options, DirectoryIndex.Guide })
        {
            var b = NavButton(item, _compactRail);
            RailBottom.Children.Add(b); _railButtons.Add(item.Id, b);
        }
        if (!_compactRail)
        {
            var v = Text(VersionLabel, 11, "Secondary").Space(14,6,0,0);
            v.ToolTip = T("Application version and source update time","程式版本同原始碼更新時間");
            RailBottom.Children.Add(v);
        }
    }

    private FrameworkElement ProfileButton()
    {
        var card = Button(T("Your info","你嘅資料"), () => Navigate("yourinfo"), "Ghost","UserProfile");
        var avatar = new Border
        {
            Width = 40, Height = 40, CornerRadius = new CornerRadius(20),
            Child = Icon("\uE77B", 19, "OnTint")
        }.Paint(Border.BackgroundProperty, "Tint").Space(0,0,11);
        string user = Private ? T("This PC","呢部電腦") : Environment.UserName;
        var name = Text(user, 15, strong:true);
        name.TextTrimming = TextTrimming.CharacterEllipsis; name.MaxHeight = 48;
        card.Content = Columns(avatar, Stack(name, Sub(T("Account settings","帳戶設定"))), false);
        card.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        card.Padding = new Thickness(12,8,12,8); card.Margin = new Thickness(0,0,0,10);
        return card;
    }

    private Button NavButton(Destination d, bool compact)
    {
        string label = d.Name(_language);
        var b = Button(label, () => Navigate(d.Id), "Ghost", "Nav." + d.Id);
        b.Margin = new Thickness(0,1,0,1);
        b.MinHeight = _drawer || !_prefs.Compact ? 48 : 40;
        b.Padding = compact ? new Thickness(0) : new Thickness(15,7,12,7);
        b.HorizontalContentAlignment = compact ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
        var icon = Icon(d.Glyph, 19, "Secondary");
        if (compact) { b.Content = icon; b.ToolTip = label; }
        else
        {
            var name = Text(label, 14);
            b.Content = Columns(icon.Space(0,0,14), name, false);
        }
        b.Tag = d.Id;
        AttachDestinationMenu(b,d);
        return b;
    }

    private void SelectRail()
    {
        foreach (var (id,b) in _railButtons)
        {
            bool selected = Current.Category == id;
            b.Background = selected ? (Brush)FindResource("TintBrush") : Brushes.Transparent;
            AutomationProperties.SetItemStatus(b, selected ? T("Selected","已選擇") : "");
            if (b.Content is Grid g)
            {
                ((TextBlock)g.Children[0]).Paint(TextBlock.ForegroundProperty, selected ? "OnTint" : "Secondary");
                var t = (TextBlock)g.Children[1];
                t.FontWeight = selected ? FontWeights.SemiBold : FontWeights.Normal;
                t.Paint(TextBlock.ForegroundProperty, selected ? "OnTint" : "Ink");
            }
            else if (b.Content is TextBlock icon) icon.Paint(TextBlock.ForegroundProperty, selected ? "OnTint" : "Secondary");
        }
    }

    private void ShowNavigation()
    {
        OpenLayer("drawer", 340, true);
        SheetContent.Children.Add(ProfileButton());
        foreach (var item in DirectoryIndex.Sections.Concat([DirectoryIndex.Options, DirectoryIndex.Guide, DirectoryIndex.All]))
        {
            var b = NavButton(item, false);
            if (Current.Category == item.Id) b.Paint(Control.BackgroundProperty, "Tint");
            SheetContent.Children.Add(b);
        }
        SheetContent.Children.Add(Text(VersionLabel,12,"Secondary").Space(12,10));
        FirstInSheet();
    }

    private void BuildTabs()
    {
        Tabs.Children.Clear();
        PageTools.Children.Clear();
        if (_prefs.Tabs.Count > 1 && !_drawer)
        {
            foreach (string id in _prefs.Tabs)
            {
                var d = DirectoryIndex.Resolve(id);
                var open = Button(d.Name(_language), () => Navigate(id), "Ghost", "Tab." + id);
                open.Content = Text(d.Name(_language),13, id == _page ? "OnTint" : "Ink", id == _page);
                open.MaxWidth = 190;
                open.Padding = new Thickness(12,4,12,4);
                if (id == _page) open.Paint(Control.BackgroundProperty, "Tint");
                AttachDestinationMenu(open,d);
                Tabs.Children.Add(open);
                var close = IconButton(_prefs.LockedTabs.Contains(id) ? "\uE72E" : "\uE711",
                    T("Close tab","關閉分頁") + " " + d.Name(_language), () => CloseTab(id));
                close.MinWidth = 30; close.Padding = new Thickness(4);
                Tabs.Children.Add(close);
            }
        }
        else
        {
            var crumb = Current.Section ? DirectoryIndex.Home : DirectoryIndex.Resolve(Current.Parent);
            if (_page != "home")
            {
                var b = Button(crumb.Name(_language), () => Navigate(crumb.Id), "Ghost");
                b.Content = Columns(Icon("\uE76B",12).Space(0,0,8), Text(crumb.Name(_language),13,"Secondary"), false);
                b.MaxWidth = _drawer ? Math.Max(74, ActualWidth - 218) : 280;
                Tabs.Children.Add(b);
            }
            else if (_drawer && ActualWidth < 500)
                Tabs.Children.Add(IconButton("\uE72A", T("Forward","下一頁"), () => Travel(true)));
            else if (ActualWidth >= 570 && _start.ReadOnly)
                Tabs.Children.Add(Text(T("Read-only session","唯讀模式"),12,"Secondary").Space(12,0));
        }
        TabBar.Margin = new Thickness(_drawer ? 8 : 20, 8, _drawer ? 8 : 22, 0);
        if (!_drawer && !Current.Section)
            PageTools.Children.Add(IconButton(_prefs.Pins.Contains(_page) ? "\uE77A" : "\uE718",
                _prefs.Pins.Contains(_page) ? T("Unpin from Home","喺首頁取消釘選") : T("Pin to Home","釘選到首頁"), () => Pin(_page), "PinCurrent"));
        PageTools.Children.Add(IconButton("\uE72C", T("Refresh (F5)","重新整理 (F5)"), () => Render(true),"Refresh"));
        PageTools.Children.Add(IconButton("\uE710",T("Open a tab (Ctrl+T)","開啟分頁 (Ctrl+T)"),OpenTabs,"NewTab"));
        PageTools.Children.Add(IconButton("\uE712",T("More actions","更多操作"), ShowActions,"More"));
    }

    private void AttachDestinationMenu(Button button, Destination target)
    {
        var menu = new ContextMenu();
        button.ContextMenuOpening += (_, _) =>
        {
            menu.Items.Clear();
            void Add(string label, Action handler, string? shortcut = null)
            {
                var item = new MenuItem { Header = label, InputGestureText = shortcut };
                item.Click += (_, _) => handler(); menu.Items.Add(item);
            }
            Add(T("Open","開啟"), () => Navigate(target.Id), "Enter");
            Add(T("Open in a tab","用分頁開啟"), () => AddTab(target.Id));
            if (target.Id != "home") Add(_prefs.Pins.Contains(target.Id) ? T("Unpin from Home","喺首頁取消釘選") :
                T("Pin to Home","釘選到首頁"), () => Pin(target.Id));
            if (_prefs.Tabs.Contains(target.Id))
            {
                Add(_prefs.LockedTabs.Contains(target.Id) ? T("Unlock tab","解除分頁鎖定") : T("Lock tab","鎖定分頁"), () => LockTab(target.Id));
                Add(T("Close tab","關閉分頁"), () => CloseTab(target.Id));
            }
        };
        button.ContextMenu = menu;
    }

    private void Pin(string id)
    {
        if (id == "home" || !DirectoryIndex.Routes.ContainsKey(id)) return;
        bool added = !_prefs.Pins.Remove(id);
        if (added) _prefs.Pins.Add(id);
        if (Save()) Notify(added ? T("Pinned to Home","已經釘選到首頁") : T("Removed from Home","已經喺首頁移除"));
        if (_layer != "pins") { CloseLayer(false); Render(true); }
    }

    private void AddTab(string id)
    {
        if (!_prefs.Tabs.Contains(id)) _prefs.Tabs.Add(id);
        Save(); Navigate(id);
        if (Tabs.Children.Count > 0) Dispatcher.InvokeAsync(() => TabsScroll.ScrollToRightEnd(), DispatcherPriority.Loaded);
    }

    private void LockTab(string id)
    {
        if (!_prefs.Tabs.Contains(id)) _prefs.Tabs.Add(id);
        if (!_prefs.LockedTabs.Remove(id)) _prefs.LockedTabs.Add(id);
        Save(); CloseLayer(false); BuildTabs();
    }

    private void CloseTab(string id)
    {
        if (_prefs.LockedTabs.Contains(id)) { Notify(T("Unlock this tab before closing it.","請先解除分頁鎖定。")); return; }
        int index = _prefs.Tabs.IndexOf(id);
        if (index < 0) { Navigate("home"); return; }
        _prefs.Tabs.RemoveAt(index);
        if (_prefs.Tabs.Count == 0) _prefs.Tabs.Add("home");
        Save();
        Navigate(_page == id ? _prefs.Tabs[Math.Min(index, _prefs.Tabs.Count - 1)] : _page);
    }

    private void ShowActions()
    {
        OpenLayer("actions", 390);
        Sheet.HorizontalAlignment = HorizontalAlignment.Right;
        SheetContent.Children.Add(SheetHeader(T("Page actions","頁面操作")));
        void Add(string glyph, string title, Action use) => SheetContent.Children.Add(ActionRow(glyph,title,"",use));
        if (_page != "home") Add("\uE718", _prefs.Pins.Contains(_page) ? T("Unpin from Home","取消首頁釘選") : T("Pin to Home","釘選到首頁"), () => Pin(_page));
        Add("\uE8AB",T("Keep open in a tab","保留喺分頁"), () => AddTab(_page));
        Add("\uE72E",_prefs.LockedTabs.Contains(_page) ? T("Unlock tab","解除分頁鎖定") : T("Lock tab","鎖定分頁"), () => LockTab(_page));
        if (_prefs.Tabs.Contains(_page)) Add("\uE711",T("Close tab","關閉分頁"), () => CloseTab(_page));
        Add("\uE8A9",T("All settings","所有設定"), () => Navigate("all"));
        Add("\uE713",T("Preferences","程式偏好"), () => Navigate("preferences"));
        Add("\uE897",DirectoryIndex.Guide.Name(_language), () => Navigate("guide"));
        if (_page != "home" && Current.Target != null)
            Add("\uE8A7",T("Open in Windows Settings","喺 Windows 設定開啟"), () => { CloseLayer(); Handoff(Current); });
        FirstInSheet();
    }

    private void OnShortcut(object sender, KeyEventArgs e)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key == Key.Escape)
        {
            if (Toast.IsVisible) HideNotice();
            else if (_layer != null) CloseLayer();
            else if (SearchInput.Text.Length > 0) ResetSearch();
            else return;
            e.Handled = true; return;
        }
        if (_setup) return;
        bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
        if (ctrl && key is Key.K or Key.F or Key.L) { CloseLayer(false); SearchInput.Focus(); SearchInput.SelectAll(); }
        else if (ctrl && key == Key.T) OpenTabs();
        else if (ctrl && key == Key.W) CloseTab(_page);
        else if (ctrl && key == Key.P) OpenCommands();
        else if (ctrl && key == Key.OemComma) Navigate("preferences");
        else if (ctrl && key == Key.Tab)
        {
            var step = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? -1 : 1;
            int at = _prefs.Tabs.IndexOf(_page), count = _prefs.Tabs.Count;
            Navigate(_prefs.Tabs[(at + count + step) % count]);
        }
        else if (key == Key.F5) Render(true);
        else if (key == Key.F1) Navigate("guide");
        else if (Keyboard.Modifiers == ModifierKeys.Alt && key is Key.Left or Key.Right) Travel(key == Key.Right);
        else return;
        e.Handled = true;
    }
}
