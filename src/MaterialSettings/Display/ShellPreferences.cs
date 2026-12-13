using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal static class ShellPreferences
{
    [StructLayout(LayoutKind.Sequential)]
    private struct BarInfo
    {
        public uint Size;
        public IntPtr Handle;
        public uint Message, Edge;
        public int Left, Top, Right, Bottom;
        public IntPtr Parameter;
    }

    [DllImport("shell32.dll")]
    private static extern UIntPtr SHAppBarMessage(uint message, ref BarInfo data);

    public static FrameworkElement Create(PanelView ui, string pageId)
    {
        var page = new StackPanel();
        void Refresh()
        {
            page.Children.Clear();
            var rows = new StackPanel();
            string title;
            void Reading(string name, string value)
            {
                rows.Children.Add(Label(name));
                rows.Children.Add(Note(value));
            }
            string Switch(bool enabled) => enabled ? ui.T("On", "開啟") : ui.T("Off", "關閉");
            string Unavailable() => ui.T("Not reported", "未有資料");
            string Toggle(string key) => Read(key) is int value && value is 0 or 1 ? Switch(value == 1) : Unavailable();
            if (pageId == "personalization-start")
            {
                title = ui.T("Saved Start preferences", "已儲存嘅開始功能表偏好");
                Reading(ui.T("Recently opened items", "最近開啟嘅項目"), Toggle("Start_TrackDocs"));
                Reading(ui.T("Track app launches", "記錄應用程式啟動"), Toggle("Start_TrackProgs"));
                Reading(ui.T("Start layout", "開始功能表版面"), Read("Start_Layout") switch
                {
                    0 => ui.T("Default", "預設"), 1 => ui.T("More pins", "更多固定項目"),
                    2 => ui.T("More recommendations", "更多建議"), _ => Unavailable()
                });
            }
            else if (pageId is "taskbar" or "taskbar-behaviors")
            {
                title = ui.T("Taskbar and displays", "工作列同顯示器");
                var bar = new BarInfo { Size = (uint)Marshal.SizeOf<BarInfo>() };
                if (SHAppBarMessage(5, ref bar) != UIntPtr.Zero)
                {
                    var edge = bar.Edge switch
                    {
                        0 => ui.T("Left", "左邊"), 1 => ui.T("Top", "上方"), 2 => ui.T("Right", "右邊"),
                        3 => ui.T("Bottom", "下方"), _ => Unavailable()
                    };
                    Reading(ui.T("Main taskbar", "主要工作列"), $"{edge}  ·  {bar.Right - bar.Left} × {bar.Bottom - bar.Top} px");
                    Reading(ui.T("Auto-hide", "自動隱藏"), Switch((SHAppBarMessage(4, ref bar).ToUInt64() & 1) != 0));
                }
                else Reading(ui.T("Main taskbar", "主要工作列"), Unavailable());
                Reading(ui.T("Saved alignment", "已儲存嘅對齊設定"), Read("TaskbarAl") switch
                    { 0 => ui.T("Left", "靠左"), 1 => ui.T("Center", "置中"), _ => Unavailable() });
                Reading(ui.T("Badges", "徽章"), Toggle("TaskbarBadges"));
                Reading(ui.T("Show on all displays", "喺所有顯示器顯示"), Toggle("MMTaskbarEnabled"));
            }
            else
            {
                title = ui.T("Text entry preview", "文字輸入預覽");
                Reading(ui.T("Touch support", "觸控支援"), Switch(TouchPresent()));
                Reading(ui.T("Keyboard cues", "鍵盤提示"), Switch(SystemParameters.KeyboardCues));
                Reading(ui.T("Caret width", "游標闊度"), $"{SystemParameters.CaretWidth:0.##} DIP");
                if (!ui.Private)
                {
                    var field = Input(ui.T("Try typing", "試吓輸入"), 180);
                    rows.Children.Add(Note(ui.T("Try your active input method here. This panel does not save the text.",
                        "喺度試吓目前嘅輸入法。呢個面板唔會儲存輸入內容。")));
                    rows.Children.Add(field);
                }
            }
            var refresh = ActionButton(ui.T("Refresh", "重新讀取"));
            refresh.Click += (_, _) => Refresh();
            page.Children.Add(ui.Section(title, rows, Note(ui.T("Saved preferences may differ from the active Windows configuration.",
                "已儲存嘅偏好可能同 Windows 目前設定唔同。")), refresh));
        }
        Refresh();
        return page;
    }

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int index);

    private static bool TouchPresent() => GetSystemMetrics(95) > 0;

    private static int? Read(string name)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced");
            return key?.GetValue(name) as int?;
        }
        catch (Exception) { return null; }
    }
}
