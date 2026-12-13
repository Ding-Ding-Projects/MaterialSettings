using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings.Devices;

internal sealed class PermissionPanel(string pageId, Func<string,string,string> t, bool narrow)
{
    private readonly TextBlock status = Sub("");
    private readonly StackPanel results = Stack();
    private CancellationTokenSource? query;

    internal FrameworkElement Render(bool hidden)
    {
        var heading = Text(pageId == "privacy-voiceactivation" ? t("Wake phrases", "語音啟用詞") :
            t("Saved app choices", "已儲存嘅程式選項"), 19, "Ink", true);
        if (hidden)
            return Card(Stack(heading, Sub(t("Permission details are hidden in privacy or read-only mode.",
                "私隱或唯讀模式會隱藏權限資料。"))));

        var refresh = Button(t("Refresh", "重新整理"), () => _ = Load(), id: "PermissionRefresh");
        refresh.MinHeight = 48;
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        var panel = Stack(Pair(heading, refresh, narrow), status, results,
            Sub(t("These saved choices can be overridden by device settings or policy. Check Windows Settings for current access.",
                "裝置設定或原則可能會取代已儲存嘅選項。請喺 Windows 設定確認實際存取權。")).Space(t: 12));
        panel.Loaded += (_, _) => _ = Load();
        panel.Unloaded += (_, _) =>
        {
            query?.Cancel();
            results.Children.Clear();
        };
        return Card(panel, narrow ? 12 : 18);
    }

    private async Task Load()
    {
        query?.Cancel();
        using var current = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        query = current;
        results.Children.Clear();
        status.Text = t("Reading this account’s choices…", "讀取緊呢個帳戶嘅選項…");
        try
        {
            var token = current.Token;
            var snapshot = await Task.Run(() => ConsentReader.Read(pageId, token), token).WaitAsync(token);
            if (current != query || !results.IsLoaded) return;
            token.ThrowIfCancellationRequested();
            if (!snapshot.Available)
            {
                status.Text = t("Windows has no readable record for this account. Review access in Windows Settings.",
                    "Windows 冇呢個帳戶可讀取嘅記錄。請喺 Windows 設定查看存取權。");
                return;
            }
            status.Text = snapshot.Partial
                ? t("Some entries could not be read. Only available choices are shown.", "部分記錄未能讀取。以下只列出可讀取嘅選項。")
                : snapshot.Entries.Count == 0
                    ? t("No individual choices were found. Windows may manage access elsewhere.",
                        "搵唔到個別選項。Windows 可能喺其他地方管理存取權。")
                    : Context();
            if (snapshot.Entries.Count > 0) ShowChoices(snapshot.Entries);
        }
        catch (Exception)
        {
            if (current == query && results.IsLoaded)
                status.Text = t("Could not read permissions. Refresh or review them in Windows Settings.",
                    "未能讀取權限。請重新整理或喺 Windows 設定查看。");
        }
        finally { if (query == current) query = null; }
    }

    private string Context() => pageId switch
    {
        "privacy-voiceactivation" => t("This account-wide choice concerns wake phrases. Check microphone access separately.",
            "呢個帳戶選項只適用於語音啟用詞。請另外檢查咪高峰存取權。"),
        "privacy-customdevices" => t("These entries cover communication with unpaired devices.",
            "以下記錄適用於同未配對裝置通訊。"),
        "presence" => t("A saved choice does not confirm that a presence sensor is installed.",
            "有已儲存嘅選項亦未必代表已安裝存在感應器。"),
        _ => t("Only entries saved for this account appear. A missing app may still have access.",
            "只列出呢個帳戶已儲存嘅記錄。冇列出嘅程式亦可能有存取權。")
    };

    private string Label(PermissionChoice value) => value switch
    {
        PermissionChoice.Allow => t("Allow", "允許"),
        PermissionChoice.Block => t("Block", "封鎖"),
        PermissionChoice.Prompt => t("Ask first", "先詢問"),
        PermissionChoice.Delegated => t("No separate choice", "未有個別選項"),
        _ => t("Unknown value", "未知數值")
    };

    private void ShowChoices(List<ConsentEntry> entries)
    {
        var list = Stack();
        var count = Sub("");
        AutomationProperties.SetLiveSetting(count, AutomationLiveSetting.Polite);
        var choices = entries.Select(e => e.Decision).Distinct().Order().ToList();
        int take = 12;
        PermissionChoice? selected = null;

        void Populate()
        {
            var matches = entries.Where(e => selected == null || e.Decision == selected).ToList();
            list.Children.Clear();
            int shown = Math.Min(take, matches.Count);
            count.Text = t($"Showing {shown} of {matches.Count}", $"顯示 {shown} 項，共 {matches.Count} 項");
            foreach (var entry in matches.Take(shown))
            {
                string name = entry.Scope switch
                {
                    ConsentScope.Voice => t("Voice activation for apps", "應用程式語音啟用"),
                    ConsentScope.Desktop => t("Desktop apps as a group", "所有桌面應用程式"),
                    _ => entry.Label ?? t("Package name unavailable", "未能讀取套件名稱")
                };
                list.Children.Add(Separator().Space(t: 8, b: 8));
                list.Children.Add(Pair(Text(name, 15, "Ink", true), Text(Label(entry.Decision), 14, "Accent"), narrow));
            }
            if (shown < matches.Count)
            {
                var more = Button(t("Show more", "顯示更多"), () => { take += 12; Populate(); });
                more.MinHeight = 48;
                list.Children.Add(more.Space(t: 10));
            }
        }

        if (choices.Count > 1)
        {
            var label = t("Filter by choice", "按選項篩選");
            var options = choices.Select(Label).Prepend(t("All choices", "全部選項")).ToList();
            var filter = Combo(label, options, 0, index =>
            {
                selected = index == 0 ? null : choices[index - 1];
                take = 12;
                Populate();
            });
            filter.MinHeight = 48;
            results.Children.Add(Pair(Text(label), filter, narrow).Space(t: 12));
        }
        if (entries.Count > 1) results.Children.Add(count);
        results.Children.Add(list);
        Populate();
    }
}
