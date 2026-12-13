namespace MaterialSettings.Catalog;

public static partial class SettingsCatalog
{
    private static SettingPage[] AppsPages() =>
    [
        new("appsfeatures", "apps", "Installed apps", "已安裝嘅應用程式",
            "Find installed software and open available application-specific options.",
            "搵已安裝嘅軟件，再開可用嘅個別應用程式選項。", "applications programs uninstall manage", "\uE7B8"),
        new("installed-app-options", "apps", "Advanced app options", "應用程式進階選項",
            "From Installed apps, use a supported app's menu to view its advanced options.",
            "喺已安裝嘅應用程式用支援程式嘅選單開進階選項。", "repair permissions app settings", "\uE7B8", ParentId: "appsfeatures", Route: "appsfeatures"),
        new("installed-app-background", "apps", "Background app permissions", "背景應用程式權限",
            "From Installed apps, open a supported app's Advanced options to review its background access.",
            "喺已安裝嘅應用程式開支援程式嘅進階選項，睇背景存取權。", "background execution permission battery", "\uE7B8", ParentId: "installed-app-options", Route: "appsfeatures"),
        new("apps-install-source", "apps", "Choose where to get apps", "選擇應用程式來源",
            "From Installed apps, return to Apps and look for Advanced app settings to review installation sources.",
            "喺已安裝嘅應用程式返回應用程式，再搵進階應用程式設定，睇安裝來源。", "microsoft store install anywhere source", "\uE7B8", Route: "appsfeatures"),
        new("defaultapps", "apps", "Default apps", "預設應用程式",
            "Choose which program opens supported file types or link types.",
            "揀用邊個程式開支援嘅檔案類型或者連結。", "association browser pdf file protocol", "\uE7AC"),
        new("defaultapps-file-types", "apps", "Defaults by file type", "按檔案類型設定預設值",
            "From Default apps, search for a file extension to review its current handler.",
            "喺預設應用程式搵副檔名，睇目前由邊個程式開。", "extension association pdf jpg", "\uE7AC", ParentId: "defaultapps", Route: "defaultapps"),
        new("defaultapps-link-types", "apps", "Defaults by link type", "按連結類型設定預設值",
            "From Default apps, look up a protocol to review the application that handles it.",
            "喺預設應用程式搵通訊協定，睇由邊個應用程式處理。", "protocol handler https mailto", "\uE7AC", ParentId: "defaultapps", Route: "defaultapps"),
        new("appsforwebsites", "apps", "Apps for websites", "網站應用程式",
            "Review which supported web links Windows can open in an installed application.",
            "睇邊啲支援嘅網頁連結可以用已安裝應用程式開。", "website associations deep links", "\uE7AC"),
        new("startupapps", "apps", "Startup", "啟動",
            "Choose which installed applications can start after you sign in.",
            "揀邊啲已安裝應用程式可以喺登入後啟動。", "boot autostart startup impact", "\uE7E8"),
        new("videoplayback", "apps", "Video playback", "影片播放",
            "Review Windows video playback options for applications that honor them.",
            "睇採用 Windows 影片設定嘅應用程式可以用咩選項。", "streaming video playback optimization", "\uE768"),
    ];
}
