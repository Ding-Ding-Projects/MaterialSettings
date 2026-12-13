namespace MaterialSettings.Catalog;

public static partial class SettingsCatalog
{
    private static SettingPage[] WindowsUpdatePages() =>
    [
        new("windowsupdate", "update", "Windows Update", "Windows Update",
            "Review the device's update status, available updates and related options.",
            "睇裝置嘅更新狀態、可用更新同相關選項。", "patch update security servicing", "\uE72C"),
        new("windowsupdate-pause", "update", "Pause updates", "暫停更新",
            "From Windows Update, review pause options available to this device.",
            "喺 Windows Update 睇裝置提供嘅暫停更新選項。", "defer pause patch updates", "\uE72C", ParentId: "windowsupdate", Route: "windowsupdate"),
        new("windowsupdate-history", "update", "Update history", "更新記錄",
            "Review previously installed updates and their classifications.",
            "睇以前安裝過嘅更新同佢哋嘅分類。", "installed patches kb update log", "\uE81C", ParentId: "windowsupdate"),
        new("windowsupdate-uninstall", "update", "Uninstall updates", "解除安裝更新",
            "From Update history, locate the list of updates that Windows allows you to remove.",
            "喺更新記錄搵 Windows 容許移除嘅更新清單。", "remove patch kb rollback", "\uE81C", ParentId: "windowsupdate-history", Route: "windowsupdate-history"),
        new("windowsupdate-options", "update", "Advanced options", "進階選項",
            "Review how Windows Update downloads updates and prompts for restarts.",
            "睇 Windows Update 點樣下載更新同提示重新啟動。", "download restart update preferences", "\uE713", ParentId: "windowsupdate"),
        new("windowsupdate-activehours", "update", "Active hours", "使用時間",
            "Review the time range Windows should consider before restarting for updates.",
            "睇 Windows 為更新重新啟動之前要避開邊段使用時間。", "restart schedule working hours", "\uE823", ParentId: "windowsupdate-options"),
        new("windowsupdate-optionalupdates", "update", "Optional updates", "選用更新",
            "Review optional driver and quality updates when Windows offers them.",
            "Windows 提供選用驅動程式或品質更新嗰陣可以喺呢度睇。", "drivers optional quality kb", "\uE72C", ParentId: "windowsupdate-options"),
        new("windowsupdate-restartoptions", "update", "Restart options", "重新啟動選項",
            "Review available scheduling controls when an update restart is pending.",
            "等緊重新啟動完成更新嗰陣，可以睇可用嘅排程控制。", "pending reboot schedule update", "\uE823", ParentId: "windowsupdate-options"),
        new("delivery-optimization", "update", "Delivery Optimization", "傳遞最佳化",
            "Review how Windows downloads updates and when it can exchange data with peers.",
            "睇 Windows 點樣下載更新，同幾時可以同其他電腦交換資料。", "peer sharing download updates", "\uE83A"),
        new("delivery-optimization-advanced", "update", "Delivery Optimization bandwidth", "傳遞最佳化頻寬",
            "Review bandwidth and upload limits for peer delivery.",
            "睇點對點傳遞嘅頻寬同上載上限。", "bandwidth limits download upload", "\uE7A5", ParentId: "delivery-optimization"),
        new("delivery-optimization-activity", "update", "Delivery Optimization activity", "傳遞最佳化活動",
            "Review transfer totals and download sources for Delivery Optimization.",
            "睇傳遞最佳化嘅傳輸總量同下載來源。", "activity monitor peer statistics", "\uE7A5", ParentId: "delivery-optimization"),
        new("windowsinsider", "update", "Windows Insider Program", "Windows 測試人員計劃",
            "Review the Insider page if it is available on this device.",
            "如果裝置有 Windows 測試人員計劃頁面，可以喺呢度睇。", "preview build windows insider channel", "\uE7C3"),
    ];
}
