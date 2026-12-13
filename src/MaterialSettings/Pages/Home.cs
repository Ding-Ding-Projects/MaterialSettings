using MaterialSettings.Platform;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private void BuildHome()
    {
        Heading(T("Home","首頁"));
        DeviceBanner();
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        if (!_narrow)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            grid.ColumnDefinitions.Add(new ColumnDefinition());
        }
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var quick = Stack(SectionLabel(T("Quick controls","常用控制")));
        var output = SystemSettings.All.First(x=>x.Id=="output-volume");
        var mute = SystemSettings.All.First(x=>x.Id=="output-mute");
        var controlStack = Stack(SettingRow(output, true), Separator(), SettingRow(mute,true), Separator(),
            RadioRow("Bluetooth"),Separator(), RadioRow("WiFi"));
        quick.Children.Add(Card(controlStack,0));
        var personal = Stack(SectionLabel(T("Personalize your space","個人化外觀")));
        personal.Children.Add(AppearancePreview());
        personal.Children.Add(StoragePreview());
        Grid.SetColumn(personal, _narrow ? 0 : 2); Grid.SetRow(personal,_narrow ? 1 : 0);
        grid.Children.Add(quick); grid.Children.Add(personal);
        Add(grid);

        var pin = Button(T("Manage pins","管理釘選"),PickPins,"Ghost","ManagePins");
        pin.Paint(Control.ForegroundProperty,"Accent");
        Add(Columns(SectionLabel(T("Pinned settings","已釘選設定")),pin));
        var pages = _prefs.Pins.Where(x=>x!="home").Select(DirectoryIndex.Resolve).ToArray();
        if (pages.Length == 0)
            Add(Card(ActionRow("\uE718",T("Pin a setting","釘選設定"),T("Choose the pages you use most.","揀出你最常用嘅頁面。"), PickPins),0));
        else
        {
            var pins = new Grid();
            int columns = _narrow ? 1 : 2;
            for (int i = 0; i < columns; i++) pins.ColumnDefinitions.Add(new());
            for (int i = 0; i < pages.Length; i++)
            {
                if (i % columns == 0) pins.RowDefinitions.Add(new() { Height = GridLength.Auto });
                var tile = Card(DestinationRow(pages[i],true),0, "Surface",16)
                    .Space(i % columns == 1 ? 6 : 0, 0, columns == 2 && i % 2 == 0 ? 6 : 0, 9);
                Grid.SetRow(tile,i/columns); Grid.SetColumn(tile,i%columns); pins.Children.Add(tile);
            }
            Add(pins);
        }
        if (_prefs.RememberHistory && !Private && _prefs.Recent.Count > 0)
        {
            Add(Columns(SectionLabel(T("Recently opened","最近開啟")),
                Button(T("Clear history","清除記錄"),()=>{_prefs.Recent.Clear(); Save(); Render(true);},"Ghost")));
            Add(Group(_prefs.Recent.Take(5).Select(id=>DestinationRow(DirectoryIndex.Resolve(id),true))));
        }
        Add(Card(ActionRow("\uE8A9",T("All settings","所有設定"),
            T($"Browse {DirectoryIndex.Routes.Count-15} pages across 11 categories.","瀏覽 11 個分類入面嘅設定。"),()=>Navigate("all")),0));
        Add(Text(VersionLabel,12,"Secondary").Space(3,8));
    }

    private void DeviceBanner()
    {
        var image = new Image { Source = (ImageSource)FindResource("DeviceArt"), Width = _narrow ? 85 : 135, Stretch = Stretch.Uniform };
        AutomationProperties.SetName(image, string.Empty);
        var identity = Stack(Text(Private ? T("This PC","呢部電腦") : Environment.MachineName,_narrow ? 18 : 22,"Ink",true),
            Sub(Private ? T("Device details hidden","裝置資料已隱藏") : DeviceFacts.Edition));
        var details = Button(T("View device details","睇裝置資料"),()=>Navigate("about"),"Ghost","DeviceDetails");
        details.Padding = new Thickness(0,4,0,4); details.HorizontalAlignment = HorizontalAlignment.Left;
        details.MinHeight = 30;
        details.Paint(Control.ForegroundProperty,"Accent");
        identity.Children.Add(details);
        identity.VerticalAlignment = VerticalAlignment.Center;
        var left = Columns(image.Space(0,0,_narrow ? 14 : 24),identity,false);
        var status = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        Button Status(string id, string glyph, string name, string detail)
        {
            var button = Button(name,()=>Navigate(id),"Ghost","Status." + id);
            button.Content = Stack(Icon(glyph,22),Text(name,13,"Ink",true).Space(0,5),Sub(detail));
            button.MaxWidth = 142;
            button.ToolTip = detail; return button;
        }
        var (connection,link) = Private ? (T("Network","網絡"),T("View status","檢視狀態")) : DeviceFacts.Network(T);
        status.Children.Add(Status("network-status", "\uE701", connection,link));
        var energy = Private ? null : DeviceFacts.Battery(T);
        if (energy != null) status.Children.Add(Status("powersleep","\uE83F",energy.Value.Level,energy.Value.State));
        else status.Children.Add(Status("windowsupdate","\uE895",T("Updates","更新"),T("Review options","檢視選項")));
        FrameworkElement hero = _narrow || _prefs.Language == Core.Language.Bilingual ? Stack(left,status.Space(0,8)) : Columns(left,status.Space(14));
        Add(Card(hero,_narrow ? 14 : 21,"Surface",22));
    }

    private Border AppearancePreview()
    {
        var grid = new Grid();
        foreach (var mode in new[] { Appearance.Light, Appearance.Dark, Appearance.System })
        {
            int position = grid.ColumnDefinitions.Count;
            grid.ColumnDefinitions.Add(new());
            string name = AppearanceName(mode);
            var b = Button(name, () => { _prefs.Theme = mode; Consumed(true); }, "Ghost","Theme." + mode);
            b.Padding = new Thickness(4,1,4,5); b.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            var mock = new Grid { Height = 55, ClipToBounds = true };
            var dark = mode == Appearance.Dark;
            var paper = (Brush)new SolidColorBrush(dark ? Color.FromRgb(34,49,44) : Color.FromRgb(237,246,241));
            var line = (Brush)new SolidColorBrush(dark ? Color.FromRgb(117,150,136) : Color.FromRgb(175,204,186));
            mock.Children.Add(new Border { CornerRadius = new CornerRadius(8), Background = paper });
            if (mode == Appearance.System)
            {
                var half = new Grid();
                half.ColumnDefinitions.Add(new()); half.ColumnDefinitions.Add(new());
                var side = new Border { CornerRadius = new CornerRadius(0,8,8,0), Background = new SolidColorBrush(Color.FromRgb(39,59,48)) };
                Grid.SetColumn(side,1); half.Children.Add(side); mock.Children.Add(half);
            }
            var rows = Stack(new Border { Height = 5, Width = 20, HorizontalAlignment = HorizontalAlignment.Left, CornerRadius = new CornerRadius(3) }.Paint(Border.BackgroundProperty,"Accent"),
                new Border { Height = 7, Background = line, CornerRadius = new CornerRadius(3) }.Space(0,6,0,5),
                new Border { Height = 7, Background = line, CornerRadius = new CornerRadius(3) });
            rows.Margin = new Thickness(10); rows.VerticalAlignment = VerticalAlignment.Center; mock.Children.Add(rows);
            var frame = new Border { Child = mock, BorderThickness = new Thickness(2), CornerRadius = new CornerRadius(12), Padding = new Thickness(2) };
            bool selected = _prefs.Theme == mode;
            frame.BorderBrush = selected ? (Brush)FindResource("AccentBrush") : Brushes.Transparent;
            var title = Text(name,13,selected ? "Accent" : "Secondary",selected).Space(0,3); title.TextAlignment = TextAlignment.Center;
            b.Content = Stack(frame,title);
            AutomationProperties.SetItemStatus(b,selected?T("Selected","已選擇"):"");
            Grid.SetColumn(b,position); grid.Children.Add(b);
        }
        return Card(Stack(Text(T("App theme","程式主題"),15,"Ink",true).Space(6,0,0,9), grid),13);
    }

    private void AppearanceSummary() => Add(AppearancePreview());

    private Border StoragePreview()
    {
        var data = Private ? null : DeviceFacts.SystemDrive();
        var title = Text(T("Storage","儲存空間"),15,"Ink",true);
        var heading = Columns(title, Icon("\uE76C",13,"Secondary"));
        var stack = Stack(heading);
        if (data is { } d)
        {
            var track = Meter(d.Used,d.Total);
            stack.Children.Add(track.Space(0,12,0,7));
            stack.Children.Add(Sub(T($"{DeviceFacts.Size(d.Total-d.Used)} free of {DeviceFacts.Size(d.Total)}",
                $"共 {DeviceFacts.Size(d.Total)}，可用 {DeviceFacts.Size(d.Total-d.Used)}")));
        }
        else stack.Children.Add(Sub(T("Check available space and review storage recommendations.","檢查可用空間同儲存建議。")));
        var open = Button(T("Storage","儲存空間"),()=>Navigate("storagesense"),"Ghost","StoragePreview");
        open.Content = stack; open.Padding = new Thickness(19,18,19,18);
        open.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        return Card(open,0);
    }

    private static Grid Meter(long used, long total)
    {
        var bar = new Grid { Height = 8 };
        var fill = new Grid();
        double f = total <= 0 ? 0 : Math.Clamp((double)used/total,0,1);
        fill.ColumnDefinitions.Add(new() { Width=new GridLength(f,GridUnitType.Star) });
        fill.ColumnDefinitions.Add(new() { Width=new GridLength(1-f,GridUnitType.Star) });
        bar.Children.Add(new Border { CornerRadius=new CornerRadius(5) }.Paint(Border.BackgroundProperty,"Track"));
        fill.Children.Add(new Border { CornerRadius=new CornerRadius(5) }.Paint(Border.BackgroundProperty,"Accent"));
        bar.Children.Add(fill); return bar;
    }
}
