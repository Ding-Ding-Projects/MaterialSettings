using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings.Devices;

internal sealed record DeviceItem(string Name, string Status, string Detail,
    AudioSession? Session = null, PrinterInfo? Printer = null, EndpointLevel? Endpoint = null);

public static class DevicePanels
{
    public static FrameworkElement? Create(string pageId, Func<string,string,string> text,
        Action<string> notify, bool narrow, bool privacyMode, bool readOnly)
    {
        if (PermissionModel.CapabilityFor(pageId) != null || pageId == "privacy-voiceactivation")
            return new PermissionPanel(pageId, text, narrow).Render(privacyMode || readOnly);

        string? title = pageId switch
        {
            "bluetooth" or "bluetooth-devices" => text("Paired accessories", "已配對嘅配件"),
            "printers" or "printers-default" or "printers-queue" => text("Installed printers", "已安裝嘅印表機"),
            "mobile-devices" => text("Portable devices", "可攜式裝置"),
            "usb" => text("USB devices and hubs", "USB 裝置同集線器"),
            "camera" => text("Video inputs", "視訊輸入"),
            "sound" or "sound-devices" => text("Audio inputs and outputs", "音訊輸入同輸出"),
            "sound-defaultinputproperties" => text("Current multimedia input", "目前多媒體輸入"),
            "sound-defaultoutputproperties" => text("Current multimedia output", "目前多媒體輸出"),
            "apps-volume" => text("Playback sessions", "播放工作階段"),
            "network-status" or "network-wifi" or "wifi-properties" or "network-ethernet" or
            "ethernet-addresses" or "network-advancedsettings" or "network-data-usage" or
            "network-hardware-properties" or "network-cellular" or "network-dialup" =>
                text("Interface details", "介面資料"),
            _ => null
        };
        if (title == null) return null;
        var heading = Text(title, 19, "Ink", true);
        if (privacyMode || readOnly)
            return Card(Stack(heading, Sub(text("Device details are hidden in privacy or read-only mode.",
                "私隱或唯讀模式會隱藏裝置資料。"))));

        var panel = new DeviceView(pageId, text, notify, readOnly);
        var inventory = panel.Render(heading, narrow);
        if (pageId is "network-status" or "network-data-usage")
        {
            var usage = new ProfileUsagePanel(text, narrow, pageId == "network-data-usage");
            return Stack(usage.Render(), inventory);
        }
        return inventory;
    }
}

internal sealed class DeviceView(string pageId, Func<string,string,string> t, Action<string> notify, bool readOnly)
{
    private readonly StackPanel rows = Stack();
    private readonly TextBlock status = Sub("");
    private readonly StackPanel content = Stack();
    private int generation;
    private int endpointIndex;
    private bool applying;

    internal FrameworkElement Render(TextBlock title, bool narrow)
    {
        var refresh = Button(t("Refresh", "重新整理"), () => _ = Refresh(), id: "DeviceRefresh");
        refresh.MinHeight = 48;
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        content.Children.Add(Pair(Stack(title, status), refresh, narrow));
        content.Children.Add(rows);
        content.Loaded += (_, _) => _ = Refresh();
        content.Unloaded += (_, _) => generation++;
        return Card(content, narrow ? 12 : 18);
    }

    private async Task Refresh()
    {
        if (applying) return;
        int ticket = ++generation;
        rows.Children.Clear();
        status.Text = t("Checking this PC…", "檢查緊呢部電腦…");
        try
        {
            var items = await Task.Run(() => DeviceInventory.Read(pageId, t)).WaitAsync(TimeSpan.FromSeconds(15));
            if (ticket != generation || !content.IsLoaded) return;
            endpointIndex = 0;
            status.Text = items.Count == 0
                ? t("Nothing reported. Check the connection, then refresh.", "搵唔到裝置。請檢查連線再重新整理。")
                : t($"Found {items.Count}. Select a row for details.", $"搵到 {items.Count} 項。揀一行睇詳細資料。");
            foreach (var item in items) AddRow(item);
        }
        catch (Exception)
        {
            if (ticket != generation) return;
            status.Text = t("Windows could not return the list. Check device availability and refresh.",
                "Windows 未能提供清單。請檢查裝置再重新整理。");
        }
    }

    private void AddRow(DeviceItem item)
    {
        var details = Stack(Sub(item.Detail));
        details.Visibility = Visibility.Collapsed;
        if (item.Session is { } session)
            AddLevelEditor(details, item.Name, session.Percent, session.Muted,
                t("Session volume", "工作階段音量"), t("Apply to this session", "套用至呢個工作階段"),
                (percent, mute) => AudioMixer.Change(session, percent, mute));
        int? editor = null;
        if (item.Endpoint is { } endpoint)
        {
            editor = endpointIndex++;
            string level = endpoint.Input ? t("Input gain", "輸入增益") : t("Output volume", "輸出音量");
            AddLevelEditor(details, item.Name, endpoint.Percent, endpoint.Muted, level,
                t("Apply to this device", "套用至呢部裝置"),
                (percent, mute) => AudioEndpoints.Change(endpoint, percent, mute), editor);
        }
        if (item.Printer is { } printer && !printer.Default && !readOnly && pageId != "printers-queue")
        {
            details.Children.Add(Sub(t("Changing the default may turn off automatic printer selection.",
                "更改預設印表機可能會關閉自動選擇印表機。")));
            details.Children.Add(Button(t("Set as default", "設為預設"), () => _ = Apply(() => PrinterInfo.SetDefault(printer)))
                .Space(t: 8));
        }
        var label = Text(item.Name, 15, "Ink", true);
        var icon = Icon("\uE70D", 14);
        var toggle = Button(item.Name, () => { }, "Ghost");
        if (editor != null) AutomationProperties.SetAutomationId(toggle, $"EndpointRow{editor}");
        toggle.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        toggle.MinHeight = 48;
        toggle.Content = Columns(Stack(label, Sub(item.Status)), icon.Space(l: 8));
        void Describe(bool open) => AutomationProperties.SetName(toggle,
            $"{item.Name}, {item.Status}, " + (open ? t("Hide details", "收起資料") : t("Show details", "顯示資料")));
        Describe(false);
        toggle.Click += (_, _) =>
        {
            bool open = details.Visibility != Visibility.Visible;
            details.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            icon.Text = open ? "\uE70E" : "\uE70D";
            Describe(open);
        };
        rows.Children.Add(Separator().Space(t: 10, b: 4));
        rows.Children.Add(toggle);
        rows.Children.Add(details.Space(l: 8, r: 8, b: 6));
    }

    private void AddLevelEditor(StackPanel details, string name, int percent, bool muted,
        string label, string action, Func<int, bool, bool> change, int? editor = null)
    {
        if (readOnly) return;
        var level = Sub("");
        var slider = new Slider
        {
            Minimum = 0, Maximum = 100, Value = percent, IsSnapToTickEnabled = true,
            TickFrequency = 1, SmallChange = 1, LargeChange = 5, MinHeight = 48
        }.Named(name + " " + label);
        var mute = new CheckBox { Content = Text(t("Mute", "靜音")), IsChecked = muted, MinHeight = 48 }
            .Named(name + " " + t("Mute", "靜音"));
        var save = Button(action,
            () =>
            {
                int requested = (int)slider.Value;
                bool requestedMute = mute.IsChecked == true;
                if (requested == percent && requestedMute == muted) return;
                _ = Apply(() => change(requested, requestedMute));
            });
        if (editor != null)
        {
            AutomationProperties.SetAutomationId(slider, $"EndpointLevel{editor}");
            AutomationProperties.SetAutomationId(mute, $"EndpointMute{editor}");
            AutomationProperties.SetAutomationId(save, $"EndpointApply{editor}");
            AutomationProperties.SetName(save, action + " · " + name);
        }
        save.MinHeight = 48;
        void Update()
        {
            level.Text = $"{label} · {slider.Value:0}%";
            save.IsEnabled = slider.Value != percent || mute.IsChecked != muted;
        }
        slider.ValueChanged += (_, _) => Update();
        mute.Click += (_, _) => Update();
        Update();
        details.Children.Add(Stack(level, slider, mute, save));
    }

    private async Task Apply(Func<bool> operation)
    {
        if (applying || readOnly || !content.IsLoaded) return;
        applying = true;
        content.IsEnabled = false;
        status.Text = t("Applying…", "套用緊…");
        bool verified = false;
        try { verified = await Task.Run(operation); }
        catch (Exception) { /* Re-read after a changed device or rejected update. */ }
        finally { applying = false; content.IsEnabled = true; }
        if (!content.IsLoaded) return;
        notify(verified ? t("Change verified.", "已核實更改。") :
            pageId == "sound-devices"
                ? t("The device changed or the driver could not confirm the full edit. Mute or volume may already have changed. Review both refreshed values.",
                    "裝置有變，或者驅動程式未能確認所有更改。靜音或音量可能已經改咗，請核對更新後嘅兩個數值。")
                : t("Could not verify the change. Check the refreshed values.", "未能核實更改。請查看更新後嘅數值。"));
        await Refresh();
    }
}
