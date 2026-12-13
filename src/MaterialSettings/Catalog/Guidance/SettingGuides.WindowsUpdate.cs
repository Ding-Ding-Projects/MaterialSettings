using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddWindowsUpdateGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("windowsupdate", new(
            "Check the current update state before planning downtime",
            "安排停機前查目前更新狀態",
            "Read the status message, looking for a pending restart separately from available or installed items.",
            "睇狀態訊息，分開留意等緊重新啟動、可用同已安裝項目。",
            "An up-to-date message is specific to the device's update channel and available releases.",
            "已更新訊息只反映裝置使用嘅更新渠道同可用版本。"));
        guides.Add("windowsupdate-pause", new(
            "Review update pause limits before a deadline",
            "期限之前睇暫停更新限制",
            "In Windows Update, read the pause options and the date shown for resumption if already paused.",
            "喺 Windows Update 睇暫停選項；已暫停嘅話，再睇顯示嘅恢復日期。",
            "Pausing can defer security fixes and may be restricted by device management.",
            "暫停可以延遲保安修正，亦可能受裝置管理限制。"));
        guides.Add("windowsupdate-history", new(
            "Find the update installed before a change in behavior",
            "搵行為改變之前裝咗邊個更新",
            "Open the relevant update type in Update history and compare dates and KB identifiers.",
            "喺更新記錄開相關更新類型，再比較日期同 KB 編號。",
            "Timing can narrow a support investigation and does not establish the cause on its own.",
            "時間有助縮窄調查範圍，但單靠時間證明唔到因果。"));
        guides.Add("windowsupdate-uninstall", new(
            "Find which previously installed updates allow removal",
            "查邊啲已裝更新容許移除",
            "From Update history, open Uninstall updates and match the update's KB number against the listed items.",
            "喺更新記錄開解除安裝更新，再用 KB 編號對返列出嘅項目。",
            "Removing an update can affect protection, and some updates cannot be removed through this view.",
            "移除更新可能影響防護，有啲更新亦唔可以經呢度移除。"));
        guides.Add("windowsupdate-options", new(
            "Check how the device notifies you about updates",
            "查裝置點樣通知你有更新",
            "Read the restart notification and download preferences separately, then note any organization notice.",
            "分開睇重新啟動通知同下載偏好，再留意機構通知。",
            "Managed update behavior can differ from the settings available on a personal device.",
            "受管理嘅更新行為可能同個人裝置可用設定唔同。"));
        guides.Add("windowsupdate-activehours", new(
            "Keep update restarts away from normal working hours",
            "避免更新喺平時工作時間重新啟動",
            "Compare automatic and manual active hours and check the displayed start and end times.",
            "比較自動同手動使用時間，再查顯示嘅開始同結束時間。",
            "Active hours affect when automatic update restarts are scheduled. Downloads can continue.",
            "使用時間影響自動更新重新啟動嘅安排；下載仍然可以繼續。"));
        guides.Add("windowsupdate-optionalupdates", new(
            "Identify an optional driver before considering it",
            "考慮選用驅動程式前先識別清楚",
            "Expand the relevant optional update group and compare the publisher, component and version shown.",
            "展開相關選用更新分類，比較顯示嘅發行者、元件同版本。",
            "Only consider a driver that matches the affected device and its documented support needs.",
            "只考慮同受影響裝置及其支援文件相符嘅驅動程式。"));
        guides.Add("windowsupdate-restartoptions", new(
            "Find the options for an already pending restart",
            "查等緊重新啟動時可用嘅選項",
            "Read the pending-restart notice and inspect the schedule controls where Windows presents them.",
            "睇等候重新啟動嘅通知，再睇 Windows 提供嘅排程控制。",
            "Save open work before any scheduled restart and account for deadline rules on managed devices.",
            "排程重啟之前先儲存工作，亦要留意受管理裝置嘅限期。"));
        guides.Add("delivery-optimization", new(
            "Check whether downloads can use nearby PCs",
            "查下載可唔可以用附近電腦",
            "Read the sharing switch and the selected peer scope if sharing is enabled.",
            "睇分享開關，如已開啟就查揀咗咩對等裝置範圍。",
            "Peer scope affects where Windows can exchange update content.",
            "對等裝置範圍影響 Windows 可以同邊啲裝置交換更新內容。"));
        guides.Add("delivery-optimization-advanced", new(
            "Inspect update transfer limits on a slow connection",
            "網絡慢嗰陣查更新傳輸限制",
            "Compare download options with separate upload controls where Windows offers them.",
            "有相關選項嘅話，分開比較下載同上載控制。",
            "These limits apply to Delivery Optimization. Other downloads have their own limits.",
            "呢啲限制適用於傳遞最佳化，其他裝置流量唔會一併限速。"));
        guides.Add("delivery-optimization-activity", new(
            "See where update traffic came from",
            "睇更新流量來自邊度",
            "Compare the source groups and the upload and download totals reported in Activity monitor.",
            "喺活動監視器比較來源分類同報告嘅上下載總量。",
            "The view only accounts for traffic tracked by Delivery Optimization.",
            "畫面只計入傳遞最佳化記錄嘅流量。"));
        guides.Add("windowsinsider", new(
            "Check whether a device is already on a preview channel",
            "查裝置係咪已經用緊預覽渠道",
            "Read the displayed program and channel state without starting enrollment or switching channels.",
            "睇顯示嘅計劃同渠道狀態，唔使開始登記或切換渠道。",
            "Preview builds can change the available settings, and the page can be restricted by policy.",
            "預覽組建會改可用設定，機構規定亦可能限制呢頁。"));
    }
}
