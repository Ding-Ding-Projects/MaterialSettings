using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal static class DisplayDetails
{
    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromPoint(PointXY point, uint flags);
    [StructLayout(LayoutKind.Sequential)]
    private struct PointXY { public int X, Y; }

    [DllImport("Shcore.dll")]
    private static extern int GetScaleFactorForMonitor(IntPtr monitor, out int percent);

    public static FrameworkElement Scale(PanelView ui, ScreenInfo screen)
    {
        var monitor = MonitorFromPoint(new PointXY
            { X = screen.X + screen.Width / 2, Y = screen.Y + screen.Height / 2 }, 0);
        int percent = 0;
        bool known = monitor != IntPtr.Zero && GetScaleFactorForMonitor(monitor, out percent) == 0 && percent > 0;
        var title = ui.T("Scale preview", "縮放預覽");
        var sizes = new SortedSet<int> { 100, 125, 150, 175, 200, 225, 250, 300 };
        if (known) sizes.Add(percent);
        var picker = Picker(title);
        picker.ItemsSource = sizes.Select(s => $"{s}%").ToArray();
        var note = Note("");
        var sample = Label(ui.T("Reading sample", "閱讀範例"));
        picker.SelectionChanged += (_, _) =>
        {
            if (picker.SelectedIndex < 0) return;
            int factor = sizes.ElementAt(picker.SelectedIndex);
            sample.FontSize = 15 * factor / 100d;
            var area = $"{screen.Width * 100 / factor} × {screen.Height * 100 / factor}";
            note.Text = ui.T($"Approximate workspace at this scale · {area} DIPs",
                $"呢個比例嘅工作空間約為 {area} DIPs");
        };
        picker.SelectedIndex = Array.IndexOf(sizes.ToArray(), known ? percent : 100);
        return ui.Section(title, Label(known ? ui.T($"Reported scale · {percent}%", $"目前縮放比例 · {percent}%")
                : ui.T("Current scale unavailable", "未能讀取目前縮放比例")),
            Note(ui.T("Compare relative text sizes here. Windows scaling stays unchanged.",
                "比較唔同比例嘅文字大小，唔會更改 Windows 縮放設定。")), picker, sample, note);
    }

    // SDK display configuration structures. Only the fields used by this read-only query are projected.
    [StructLayout(LayoutKind.Explicit, Size = 72)]
    private struct DisplayPath
    {
        [FieldOffset(0)] public uint SourceLow;
        [FieldOffset(4)] public uint SourceHigh;
        [FieldOffset(8)] public uint Source;
        [FieldOffset(20)] public uint TargetLow;
        [FieldOffset(24)] public uint TargetHigh;
        [FieldOffset(28)] public uint Target;
    }

    [StructLayout(LayoutKind.Sequential, Size = 64)]
    private struct DisplayMode { public uint Kind; }

    [StructLayout(LayoutKind.Sequential)]
    private struct Header { public uint Type, Size, Low, High, Id; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SourceInfo
    {
        public Header Header;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ColorInfo { public Header Header; public uint Flags, Encoding, Depth, ActiveMode; }

    [DllImport("user32.dll")]
    private static extern int GetDisplayConfigBufferSizes(uint flags, out uint paths, out uint modes);
    [DllImport("user32.dll")]
    private static extern int QueryDisplayConfig(uint flags, ref uint paths, [Out] DisplayPath[] pathInfo,
        ref uint modes, [Out] DisplayMode[] modeInfo, IntPtr topology);
    [DllImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo", ExactSpelling = true)]
    private static extern int GetSource(ref SourceInfo source);
    [DllImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo", ExactSpelling = true)]
    private static extern int GetColor(ref ColorInfo color);

    public static FrameworkElement Hdr(PanelView ui, ScreenInfo screen)
    {
        var entries = new List<UIElement>();
        const uint activeOnly = 2;
        if (GetDisplayConfigBufferSizes(activeOnly, out var paths, out var modes) == 0 &&
            paths is > 0 and <= 256 && modes is > 0 and <= 1024)
        {
            var data = new DisplayPath[paths];
            if (QueryDisplayConfig(activeOnly, ref paths, data, ref modes, new DisplayMode[modes], IntPtr.Zero) == 0)
            {
                int n = 0;
                for (int index = 0; index < paths; index++)
                {
                    var path = data[index];
                    var source = new SourceInfo { Header = new Header
                    {
                        Type = 1, Size = (uint)Marshal.SizeOf<SourceInfo>(), Low = path.SourceLow,
                        High = path.SourceHigh, Id = path.Source
                    }};
                    if (GetSource(ref source) != 0 || source.Name != screen.Source) continue;
                    n++;
                    entries.Add(Label(ui.T($"Output {n}", $"輸出 {n}")));
                    var color = new ColorInfo { Header = new Header
                    {
                        Type = 15, Size = (uint)Marshal.SizeOf<ColorInfo>(), Low = path.TargetLow,
                        High = path.TargetHigh, Id = path.Target
                    }};
                    if (GetColor(ref color) == 0)
                    {
                        string mode = color.ActiveMode switch { 0 => "SDR", 1 => "WCG", 2 => "HDR", _ => "?" };
                        entries.Add(Label((color.Flags & 16) != 0
                            ? ui.T("HDR supported", "支援 HDR") : ui.T("HDR not supported", "唔支援 HDR")));
                        entries.Add(Note(ui.T($"Active mode · {mode}   ·   {color.Depth} bits per channel",
                            $"使用中模式 · {mode}   ·   每個色彩通道 {color.Depth} 位元")));
                    }
                    else
                    {
                        color.Header.Type = 9;
                        color.Header.Size = 32;
                        entries.Add(Note(GetColor(ref color) == 0
                            ? ui.T($"HDR status unavailable · {color.Depth} bits per channel",
                                $"未能讀取 HDR 狀態 · 每個色彩通道 {color.Depth} 位元")
                            : ui.T("Color details unavailable.", "未能讀取色彩資料。")));
                    }
                }
            }
        }
        if (entries.Count == 0)
            entries.Add(Note(ui.T("No matching active output. Refresh after reconnecting the display.",
                "搵唔到相符嘅輸出，請重新連接顯示器再試。")));
        return ui.Section(ui.T("Signal color", "訊號色彩"), entries.ToArray());
    }
}
