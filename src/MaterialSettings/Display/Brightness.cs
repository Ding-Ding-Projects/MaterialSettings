using System.Management;
using System.Windows;
using System.Windows.Controls;
using static MaterialSettings.Display.PanelView;

namespace MaterialSettings.Display;

internal static class Brightness
{
    private sealed record Reading(string Device, byte Current, byte[] Levels);

    public static FrameworkElement Create(PanelView ui)
    {
        var state = Label("");
        var options = Picker(ui.T("Brightness level", "亮度"));
        var apply = ActionButton(ui.T("Apply brightness", "套用亮度"));
        var refresh = ActionButton(ui.T("Read brightness", "讀取亮度"));
        var card = ui.Section(ui.T("Monitor brightness", "顯示器亮度"),
            Note(ui.T("Controls one adjustable monitor independently of the desktop selection.",
                "呢項設定控制唯一支援調光嘅顯示器，同上面揀嘅桌面無關。")), state, options, apply, refresh);
        Reading? reading = null;
        bool busy = false;
        void Update()
        {
            bool supported = reading != null && !ui.Private;
            options.Visibility = apply.Visibility = supported ? Visibility.Visible : Visibility.Collapsed;
            refresh.IsEnabled = options.IsEnabled = !busy;
            apply.IsEnabled = !busy && supported && options.SelectedIndex >= 0 &&
                reading!.Levels[options.SelectedIndex] != reading.Current;
        }

        async Task Load(bool change)
        {
            if (busy || (change && (ui.Private || reading == null || options.SelectedIndex < 0))) return;
            busy = true;
            Update();
            state.Text = ui.T("Reading monitor…", "讀取緊顯示器資料…");
            var before = reading;
            byte? requested = change ? before!.Levels[options.SelectedIndex] : null;
            bool accepted = false;
            if (requested is byte level)
                accepted = await Task.Run(() => TryWrite(before!, level));
            reading = await Task.Run(Read);
            options.Items.Clear();
            if (reading is { } current)
            {
                state.Text = ui.T($"Current brightness  ·  {current.Current}%", $"目前亮度  ·  {current.Current}%");
                foreach (var value in current.Levels) options.Items.Add($"{value}%");
                options.SelectedIndex = Array.IndexOf(current.Levels, current.Current);
            }
            else state.Text = ui.T("One active adjustable panel is required. For an external display, try its physical controls.",
                "需要一個支援調光嘅顯示器。如果係外置顯示器，請試吓機身按鈕。");
            busy = false;
            Update();
            if (change)
            {
                bool verified = accepted && reading?.Device == before!.Device && reading?.Current == requested;
                ui.Report(verified ? ui.T("Brightness confirmed.", "已確認亮度。")
                    : ui.T("Brightness could not be confirmed. Read it again.", "未能確認亮度，請再讀取。"));
            }
        }
        options.SelectionChanged += (_, _) => Update();
        card.Loaded += async (_, _) => await Load(false);
        refresh.Click += async (_, _) => await Load(false);
        apply.Click += async (_, _) => await Load(true);
        Update();
        return card;
    }

    private static Reading? Read()
    {
        try
        {
            using var query = new ManagementObjectSearcher(@"root\wmi",
                "SELECT * FROM WmiMonitorBrightness WHERE Active = TRUE");
            using var rows = query.Get();
            Reading? result = null;
            foreach (ManagementObject row in rows)
            {
                using (row)
                {
                    if (result != null || row["InstanceName"] is not string id ||
                        row["Level"] is not byte[] levels || row["CurrentBrightness"] is not byte current)
                        return null;
                    var safe = levels.Where(v => v is >= 5 and <= 100).Distinct().Order().ToArray();
                    if (safe.Length == 0) return null;
                    result = new(id, current, safe);
                }
            }
            return result;
        }
        catch (Exception) { return null; }
    }

    private static bool TryWrite(Reading before, byte value)
    {
        try
        {
            var latest = Read();
            if (latest == null || latest.Device != before.Device || latest.Current != before.Current ||
                !latest.Levels.Contains(value)) return false;
            using var query = new ManagementObjectSearcher(@"root\wmi",
                "SELECT * FROM WmiMonitorBrightnessMethods WHERE Active = TRUE");
            using var rows = query.Get();
            foreach (ManagementObject row in rows)
            {
                using (row)
                {
                    if (row["InstanceName"] as string != before.Device) continue;
                    using var args = row.GetMethodParameters("WmiSetBrightness");
                    args["Timeout"] = 0u;
                    args["Brightness"] = value;
                    using var result = row.InvokeMethod("WmiSetBrightness", args, null);
                    return result?["ReturnValue"] is uint status && status == 0;
                }
            }
        }
        catch (Exception) { return false; }
        return false;
    }
}
