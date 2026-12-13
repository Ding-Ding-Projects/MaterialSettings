using Windows.Networking.Connectivity;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings.Devices;

internal sealed class ProfileUsagePanel(Func<string,string,string> t, bool narrow, bool showUsage)
{
    private static readonly int[] Ranges = [1, 7, 30];
    private readonly StackPanel view = Stack();
    private readonly StackPanel details = Stack();
    private readonly TextBlock summary = Sub("");
    private CancellationTokenSource? active;
    private int days = 7;

    internal FrameworkElement Render()
    {
        var title = Text(t("Internet profile at refresh", "重新整理時嘅互聯網設定檔"), 19, "Ink", true);
        var refresh = Button(t("Refresh", "重新整理"), () => _ = Load(),
            id: showUsage ? "NetworkUsageRefresh" : "NetworkCostRefresh");
        refresh.MinHeight = 48;
        view.Children.Add(Pair(title, refresh, narrow));
        if (showUsage)
        {
            string label = t("Usage period", "用量時段");
            var range = Combo(label, [t("1 day", "1 日"), t("7 days", "7 日"), t("30 days", "30 日")], 1, index =>
            {
                days = Ranges[index];
                if (view.IsLoaded) _ = Load();
            });
            range.MinHeight = 48;
            range.MinWidth = 130;
            AutomationProperties.SetAutomationId(range, "NetworkUsageRange");
            view.Children.Add(Pair(Text(label), range, narrow).Space(t: 12));
        }

        AutomationProperties.SetAutomationId(summary, showUsage ? "NetworkUsageSummary" : "NetworkCostSummary");
        AutomationProperties.SetLiveSetting(summary, AutomationLiveSetting.Polite);
        view.Children.Add(summary.Space(t: 12));
        view.Children.Add(details);
        view.Loaded += (_, _) => _ = Load();
        view.Unloaded += (_, _) => active?.Cancel();
        return Card(view, narrow ? 12 : 18);
    }

    private async Task Load()
    {
        active?.Cancel();
        using var request = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        active = request;
        var token = request.Token;
        var started = DateTimeOffset.UtcNow;
        var window = UsageWindow.ForDays(started, days);
        details.Children.Clear();
        summary.Text = t("Checking the current connection…", "檢查緊目前連線…");
        bool haveProfile = false;
        try
        {
            var snapshot = await Task.Run(ProfileSnapshot.Current, token).WaitAsync(token);
            if (request != active || !view.IsLoaded) return;
            token.ThrowIfCancellationRequested();
            if (snapshot == null)
            {
                summary.Text = t("No current Internet profile. Reconnect and refresh.",
                    "目前冇互聯網設定檔。請重新連線再重新整理。");
                return;
            }

            haveProfile = true;
            details.Children.Add(Sub(t("Checked at ", "檢查時間 ") + LocalTime.Format(started, false)));
            ShowCost(snapshot.Cost);
            if (!showUsage)
            {
                summary.Text = t("Review connection costs here. Open Data usage for estimated totals.",
                    "喺呢度查看連線收費類別。要查看估算總額，請開啟數據用量。");
                return;
            }

            string start = LocalTime.Format(window.Start, false);
            string end = LocalTime.Format(window.End, false);
            details.Children.Add(Separator().Space(t: 14, b: 10));
            details.Children.Add(Text(t("Completed hours", "已過去嘅完整小時"), 15, "Ink", true));
            details.Children.Add(Sub(start + " → " + end));
            summary.Text = t("Reading local usage history…", "讀取緊本機用量記錄…");
            var usage = await Task.Run(() => ProfileUsage.ReadAsync(snapshot.Profile, window, token), token)
                .WaitAsync(token);
            if (request != active || !view.IsLoaded) return;
            token.ThrowIfCancellationRequested();
            if (usage == null)
            {
                summary.Text = t("No usable history for this period. Try another period or refresh later.",
                    "呢段時間冇可用記錄。請揀其他時段或稍後重新整理。");
                return;
            }
            ShowUsage(usage, window.Hours);
        }
        catch (Exception)
        {
            if (request != active || !view.IsLoaded) return;
            summary.Text = haveProfile
                ? t("Windows could not return usage history. Try another period or refresh later.",
                    "Windows 未能提供用量記錄。請揀其他時段或稍後重新整理。")
                : t("Connection details unavailable. Check your connection and refresh.",
                    "未能讀取連線資料。請檢查連線再重新整理。");
        }
        finally { if (request == active) active = null; }
    }

    private void ShowCost(ProfileCost? cost)
    {
        string name = cost?.Type switch
        {
            NetworkCostType.Unrestricted => t("Unmetered", "不限用量"),
            NetworkCostType.Fixed => t("Metered · fixed allowance", "按流量計費 · 固定用量"),
            NetworkCostType.Variable => t("Metered · pay per byte", "按流量計費 · 按實際用量收費"),
            _ => t("Metering unknown", "計費方式不詳")
        };
        details.Children.Add(Text(name, 17, "Accent", true).Space(t: 10));
        if (cost == null) return;
        if (cost.Roaming) details.Children.Add(Sub(t("Roaming", "漫遊中")));
        if (cost.OverLimit) details.Children.Add(Sub(t("Data limit exceeded", "已超出用量上限")));
        else if (cost.ApproachingLimit) details.Children.Add(Sub(t("Near the data limit", "接近用量上限")));
        if (cost.BackgroundRestricted)
            details.Children.Add(Sub(t("Background data restricted", "背景數據受限制")));
    }

    private void ShowUsage(ProfileUsage data, int expected)
    {
        summary.Text = data.HoursReturned < expected
            ? t($"Partial history · {data.HoursReturned} of {expected} hours returned",
                $"記錄不完整 · 共 {expected} 小時，只收到 {data.HoursReturned} 小時資料")
            : t($"Estimated usage · {expected} hourly records", $"估算用量 · 共 {expected} 項每小時記錄");

        void AddAmount(string label, decimal value)
        {
            var number = Text(FormatAmount(value), 16, "Ink", true);
            details.Children.Add(Pair(Text(label), number, narrow).Space(t: 10));
        }
        AddAmount(t("Received", "已接收"), data.Received);
        AddAmount(t("Sent", "已傳送"), data.Sent);
        AddAmount(t("Total", "總用量"), data.Received + data.Sent);
        details.Children.Add(Sub(t(
            "Only this profile is included. Recent usage can arrive late, and past records can be incomplete. Check your provider for billing.",
            "只計呢個設定檔。近期數據可能延遲，舊記錄亦可能唔完整。實際收費請向供應商查詢。")).Space(t: 12));
    }

    private static string FormatAmount(decimal value)
    {
        string[] units = ["B", "KiB", "MiB", "GiB", "TiB", "PiB", "EiB"];
        int unit = 0;
        while (value >= 1024 && unit < units.Length - 1) { value /= 1024; unit++; }
        return $"{value:N2} {units[unit]}";
    }
}
