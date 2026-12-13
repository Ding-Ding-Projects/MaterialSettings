using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddAppsGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("appsfeatures", new(
            "Identify an installed program by name and publisher",
            "用名稱同發行者識別已安裝程式",
            "Search the installed list and compare the publisher and version where Windows shows them.",
            "搜尋已安裝清單，有顯示嘅話就對發行者同版本。",
            "A component or another edition can have a similar name.",
            "元件或者另一個版本可能用好似嘅名。"));
        guides.Add("installed-app-options", new(
            "Check which management controls an app exposes",
            "查程式開放咩管理控制",
            "Use the app's More options menu and open Advanced options if the menu offers it.",
            "開程式嘅更多選項選單，有進階選項先揀入去。",
            "Available controls vary by package and publisher, and reset may affect local app data.",
            "可用控制視乎套件同發行者，重設可能影響程式本機資料。"));
        guides.Add("installed-app-background", new(
            "See whether an app can work out of view",
            "查程式離開畫面後仲可唔可以做嘢",
            "Open the app's Advanced options and inspect Background apps permissions if present.",
            "開程式嘅進階選項，有背景應用程式權限先入去睇。",
            "Restricting background work can postpone updates or notifications from that app.",
            "限制背景運作可能令程式嘅更新或者通知遲到。"));
        guides.Add("apps-install-source", new(
            "Identify the current app-source rule",
            "查目前程式來源規則",
            "Return to Apps, open Advanced app settings and read the selected source recommendation setting.",
            "返去應用程式，開進階應用程式設定，睇目前選用嘅來源規則。",
            "A device managed by an organization may enforce its own installation rules.",
            "機構管理嘅裝置可能有必須遵守嘅安裝規定。"));
        guides.Add("defaultapps", new(
            "Find what currently opens a file or link",
            "查目前邊個程式開檔或連結",
            "Look up the extension, protocol or program and read its listed associations.",
            "搵副檔名、通訊協定或者程式，再睇列出嘅關聯。",
            "Separate file types can have different handlers even within the same media category.",
            "就算同屬一種媒體，唔同副檔名都可以用唔同程式開。"));
        guides.Add("defaultapps-file-types", new(
            "Choose a handler for one file extension",
            "為一個副檔名揀開啟程式",
            "Type the exact extension including its dot, open the matching association and review available handlers.",
            "連埋句點輸入準確副檔名，開相符關聯，再睇可用程式。",
            "Changing one extension does not change related extensions automatically.",
            "改一個副檔名，其他相關副檔名唔會自動跟住改。"));
        guides.Add("defaultapps-link-types", new(
            "Identify the program that handles a link scheme",
            "查邊個程式處理某種連結",
            "Enter the link type such as mailto and inspect the current default.",
            "輸入連結類型，例如 mailto，再睇目前預設程式。",
            "A link can also be handled internally by the program where you click it.",
            "你喺某個程式撳連結，嗰個程式亦可能自己處理。"));
        guides.Add("appsforwebsites", new(
            "Check why a web link opens an installed app",
            "查網頁連結點解開咗已安裝程式",
            "Compare the listed website associations with the site address that triggered the behavior.",
            "比較列出嘅網站關聯同觸發行為嘅網址。",
            "Even when an association exists, browser or application handling can vary.",
            "即使有關聯，瀏覽器或者程式嘅處理方式都可能唔同。"));
        guides.Add("startupapps", new(
            "Identify optional apps starting at sign-in",
            "查登入時自動開邊啲選用程式",
            "Review each app's on/off state and startup impact where reported.",
            "逐個睇開關狀態，同埋有顯示嘅話睇啟動影響。",
            "This page does not list every system service or scheduled task.",
            "呢頁唔會列晒所有系統服務同排程工作。"));
        guides.Add("videoplayback", new(
            "Check battery-related video choices",
            "查同電池有關嘅播放選項",
            "Review the battery playback options and the selected preference on your device.",
            "睇裝置嘅電池播放選項同而家用緊嘅偏好。",
            "Only applications that use the relevant Windows playback controls honor these settings.",
            "採用相應 Windows 播放控制嘅程式先會跟設定。"));
    }
}
