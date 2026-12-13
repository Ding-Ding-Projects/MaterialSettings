using System.Windows;
using System.Windows.Controls;

using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal static class Monitors
{
    public static FrameworkElement Create(PanelView ui, string pageId)
    {
        var page = new StackPanel();
        var picker = Picker(ui.T("Select a display", "選擇顯示器"));
        var diagram = new Canvas { Height = 146, ClipToBounds = true };
        var facts = new StackPanel();
        var refresh = ActionButton(ui.T("Refresh displays", "重新偵測顯示器"));
        var state = Note("");
        var section = ui.Section(ui.T("Desktop layout", "桌面排列"), diagram, state, picker, refresh);
        page.Children.Add(section);
        page.Children.Add(facts);
        if (pageId == "display") page.Children.Add(Brightness.Create(ui));
        List<ScreenInfo> screens = [];

        void Draw()
        {
            diagram.Children.Clear();
            if (screens.Count == 0 || diagram.ActualWidth <= 8) return;
            double x = screens.Min(s => s.X), y = screens.Min(s => s.Y);
            double width = screens.Max(s => (double)s.X + s.Width) - x;
            double height = screens.Max(s => (double)s.Y + s.Height) - y;
            double scale = Math.Min((diagram.ActualWidth - 8) / width, 134 / height);
            for (int i = 0; i < screens.Count; ++i)
            {
                var screen = screens[i];
                bool chosen = picker.SelectedIndex == i;
                var tile = new Button
                {
                    Content = (i + 1).ToString(), Padding = new Thickness(0),
                    FontSize = 21, FontWeight = FontWeights.SemiBold,
                    Width = Math.Max(1, screen.Width * scale - 4),
                    Height = Math.Max(1, screen.Height * scale - 4),
                    MinWidth = 0, MinHeight = 0, Margin = new Thickness(0),
                    BorderThickness = new Thickness(chosen ? 3 : 1),
                    ToolTip = picker.Items[i], Focusable = false
                };
                tile.SetResourceReference(Control.BackgroundProperty, chosen ? "AccentBrush" : "SubtleBrush");
                tile.SetResourceReference(Control.ForegroundProperty, chosen ? "OnAccentBrush" : "InkBrush");
                tile.SetResourceReference(Control.BorderBrushProperty, chosen ? "InkBrush" : "OutlineBrush");
                int index = i;
                tile.Click += (_, _) => picker.SelectedIndex = index;
                Canvas.SetLeft(tile, (diagram.ActualWidth - width * scale) / 2 + (screen.X - x) * scale + 2);
                Canvas.SetTop(tile, (146 - height * scale) / 2 + (screen.Y - y) * scale + 2);
                diagram.Children.Add(tile);
            }
        }

        void Reload()
        {
            picker.Items.Clear();
            screens = DisplayInventory.Read();
            state.Text = screens.Count == 0
                ? ui.T("No active desktop was reported. Reconnect the display and refresh.", "未能偵測到桌面。請重新連接顯示器再試。")
                : ui.T("Select a numbered desktop to see its settings. Mirrored screens can share one desktop.",
                    "揀一個有編號嘅桌面睇設定。鏡像顯示器可以共用同一個桌面。");
            picker.Visibility = diagram.Visibility = screens.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            for (int i = 0; i < screens.Count; ++i)
            {
                string name = ui.T($"Display {i + 1}", $"顯示器 {i + 1}");
                picker.Items.Add(screens[i].Primary ? ui.T($"Display {i + 1} · Main", $"顯示器 {i + 1} · 主要") : name);
            }
            if (screens.Count > 0) picker.SelectedIndex = Math.Max(0, screens.FindIndex(s => s.Primary));
            else diagram.Children.Clear();
        }

        picker.SelectionChanged += (_, _) =>
        {
            facts.Children.Clear();
            if (picker.SelectedIndex < 0) return;
            var screen = screens[picker.SelectedIndex];
            Draw();
            string rate = screen.Rate > 1 ? $"{screen.Rate} Hz" : ui.T("Driver default", "驅動程式預設值");
            var details = Label($"{screen.Resolution}    ·    {rate}", 18, "AccentBrush");
            facts.Children.Add(ui.Section(ui.T("Current desktop", "目前桌面"), details,
                Note(ui.T($"Desktop origin ({screen.X}, {screen.Y})  ·  Rotation {screen.Rotation * 90}°",
                    $"桌面原點 ({screen.X}, {screen.Y})  ·  旋轉 {screen.Rotation * 90}°")),
                Note(ui.T($"{screen.Bits} bits per pixel", $"每像素 {screen.Bits} 位元"))));
            if (pageId == "display-advanced") facts.Children.Add(ModeBrowser(ui, screen));
            if (pageId == "display-scale") facts.Children.Add(DisplayDetails.Scale(ui, screen));
            if (pageId is "display-hdr" or "display-advanced") facts.Children.Add(DisplayDetails.Hdr(ui, screen));
            if (pageId == "display-multiple")
                facts.Children.Add(ui.Section(ui.T("Desktop bounds", "桌面範圍"),
                    Label(ui.T($"Active desktops · {screens.Count}", $"使用中桌面 · {screens.Count}")),
                    Note(ui.T("Top left to bottom right in pixels", "由左上角至右下角，以像素計算")),
                    Label($"({screen.X}, {screen.Y})  →  ({screen.X + screen.Width}, {screen.Y + screen.Height})")));
        };
        diagram.SizeChanged += (_, _) => Draw();
        refresh.Click += (_, _) => Reload();
        Reload();
        return page;
    }

    private static FrameworkElement ModeBrowser(PanelView ui, ScreenInfo screen)
    {
        string title = ui.T("Supported modes", "支援嘅顯示模式");
        if (screen.Modes.Count == 0)
            return ui.Section(title, Note(ui.T("The driver did not list progressive modes for this orientation.",
                "驅動程式冇列出呢個方向嘅逐行掃描模式。")));
        var resolutions = Picker(ui.T("Explore resolutions", "查看解像度"));
        resolutions.ItemsSource = screen.Modes.Keys.OrderByDescending(key => int.Parse(key.Split(' ')[0])).ToList();
        var rates = Label("");
        resolutions.SelectionChanged += (_, _) =>
        {
            if (resolutions.SelectedItem is string key)
                rates.Text = string.Join("   ·   ", screen.Modes[key].Select(hz => $"{hz} Hz"));
        };
        if (screen.Modes.ContainsKey(screen.Resolution)) resolutions.SelectedItem = screen.Resolution;
        else resolutions.SelectedIndex = 0;
        return ui.Section(title, Note(ui.T("Choose a resolution to inspect refresh rates at the current rotation and pixel depth.",
                "揀一個解像度，查看目前方向同像素深度支援嘅更新率。")), resolutions, rates,
            Note(ui.T("This list is read-only. Use Windows Settings to change modes and confirm the picture.",
                "呢個清單只供查看。請喺 Windows 設定更改模式同確認畫面。")));
    }
}
