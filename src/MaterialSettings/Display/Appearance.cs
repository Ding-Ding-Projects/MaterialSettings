using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal static class Appearance
{
    public static FrameworkElement Create(PanelView ui, string pageId)
    {
        var page = new StackPanel();
        void Refresh(bool focus = false)
        {
            page.Children.Clear();
            if (pageId == "themes")
            {
                page.Children.Add(ui.Section(ui.T("Windows appearance", "Windows 外觀"),
                    Label(ui.T("Windows mode", "Windows 模式")), Note(Mode(ui, "SystemUsesLightTheme")),
                    Label(ui.T("Default app mode", "預設應用程式模式")), Note(Mode(ui, "AppsUseLightTheme")),
                    Label(ui.T("High contrast", "高對比")),
                    Note(SystemParameters.HighContrast ? ui.T("On", "開啟") : ui.T("Off", "關閉")),
                    Note(ui.T("Windows manages themes. Individual apps may use their own appearance.",
                        "主題由 Windows 管理。個別應用程式可以用自己嘅外觀。"))));
            }
            page.Children.Add(ColorPreview.Create(ui, pageId == "easeofaccess-highcontrast"));
            if (!ui.Private && pageId is ("colors" or "colors-accent"))
            {
                if (SystemParameters.HighContrast)
                    page.Children.Add(ui.Section(ui.T("Contrast theme", "高對比主題"),
                        Note(ui.T("Desktop color changes are disabled while high contrast is active.",
                            "使用高對比主題時唔可以更改桌面底色。"))));
                else page.Children.Add(DesktopColor(ui));
            }
            var reload = ActionButton(ui.T("Refresh appearance", "重新讀取外觀"));
            reload.Click += (_, _) => Refresh(true);
            page.Children.Add(reload);
            if (focus) reload.Dispatcher.InvokeAsync(() => { if (reload.IsLoaded) reload.Focus(); }, DispatcherPriority.Loaded);
        }
        Refresh();
        return page;
    }

    private static string Mode(PanelView ui, string name)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            if (key?.GetValue(name) is int value && value is 0 or 1)
                return value == 0 ? ui.T("Dark", "深色") : ui.T("Light", "淺色");
        }
        catch (Exception) { /* A restricted profile may have no readable preference. */ }
        return ui.T("Preference unavailable", "未能讀取偏好設定");
    }

    private static Border Swatch(Color color) => new()
    {
        Height = 54, Margin = new Thickness(2), CornerRadius = new CornerRadius(9),
        Background = new SolidColorBrush(color)
    };

    private static Border DesktopColor(PanelView ui)
    {
        string title = ui.T("Desktop backing color", "桌面底色");
        var palette = new[] { Color.FromRgb(22, 49, 43), Color.FromRgb(35, 69, 102),
            Color.FromRgb(78, 51, 83), Color.FromRgb(147, 80, 45), Color.FromRgb(222, 215, 196),
            Colors.Black, Colors.White };
        uint current;
        try { current = DesktopWallpaper.ReadColor(); }
        catch (Exception)
        {
            return ui.Section(title, Note(ui.T("Desktop color is unavailable.", "未能讀取桌面底色。")));
        }
        static Color Decode(uint value) => Color.FromRgb((byte)value, (byte)(value >> 8), (byte)(value >> 16));
        static uint Encode(Color c) => (uint)(c.R | c.G << 8 | c.B << 16);
        var sample = Swatch(Decode(current));
        var picker = Picker(title);
        var caption = ui.T("Custom color · #RRGGBB", "自訂顏色 · #RRGGBB");
        var input = Input(caption, 7);
        var validation = Note("");
        var apply = ActionButton(ui.T("Apply desktop color", "套用桌面底色"));
        apply.IsEnabled = false;
        var state = Note("");
        void Load()
        {
            var actual = Decode(current);
            state.Text = ui.T("Current color", "目前底色") + $"  ·  #{actual.R:X2}{actual.G:X2}{actual.B:X2}";
            picker.ItemsSource = new[] { actual }.Concat(palette).Distinct()
                .Select(c => $"#{c.R:X2}{c.G:X2}{c.B:X2}").ToArray();
            picker.SelectedIndex = 0;
        }
        Color selected = default;
        picker.SelectionChanged += (_, _) =>
        {
            if (picker.SelectedItem is string value) input.Text = value;
        };
        input.TextChanged += (_, _) =>
        {
            string value = input.Text.Trim();
            if (!ColorContrast.TryParse(value, out var parsed))
            {
                validation.Text = ui.T("Enter # and six hexadecimal digits.", "請輸入 # 加六位十六進制數字。");
                apply.IsEnabled = false;
                return;
            }
            validation.Text = "";
            selected = parsed;
            if (picker.SelectedItem is string chosen && !chosen.Equals(value, StringComparison.OrdinalIgnoreCase))
                picker.SelectedIndex = -1;
            sample.Background = new SolidColorBrush(selected);
            apply.IsEnabled = Encode(selected) != current;
        };
        apply.Click += (_, _) =>
        {
            var wanted = Encode(selected);
            bool confirmed = false, written = false;
            try
            {
                if (!SystemParameters.HighContrast && DesktopWallpaper.ReadColor() == current)
                {
                    DesktopWallpaper.SetColor(wanted);
                    written = true;
                }
            }
            catch (Exception) { /* Check the resulting color below. */ }
            try
            {
                current = DesktopWallpaper.ReadColor();
                confirmed = written && current == wanted;
                Load();
            }
            catch (Exception)
            {
                state.Text = ui.T("Current color unavailable. Refresh to retry.", "未能讀取底色，請重新整理。");
                input.IsEnabled = picker.IsEnabled = apply.IsEnabled = false;
            }
            ui.Report(confirmed ? ui.T("Desktop color confirmed.", "已確認桌面底色。")
                : ui.T("The selected color was not confirmed.", "未能確認所揀嘅顏色。"));
        };
        Load();
        return ui.Section(title, Note(ui.T("Visible around a picture that does not fill the screen, or when there is no picture.",
            "圖片未填滿螢幕或者冇圖片時，就會見到底色。")), state, sample, picker, Label(caption), input, validation, apply);
    }
}
