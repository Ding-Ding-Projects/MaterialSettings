namespace MaterialSettings.Catalog;

public static partial class SettingsCatalog
{
    private static SettingPage[] GamingPages() =>
    [
        new("gaming-gamebar", "gaming", "Game Bar", "Game Bar",
            "Review supported shortcuts and controller options for opening the Game Bar overlay.",
            "睇開啟 Game Bar 浮層嘅支援捷徑同控制器選項。", "xbox overlay controller shortcut", "\uE7FC"),
        new("gaming-gamedvr", "gaming", "Captures", "遊戲擷取",
            "Review background recording, capture duration and recording quality.",
            "睇背景錄影、擷取長度同錄影畫質。", "record gameplay dvr screenshots clips", "\uE7C8"),
        new("captures-recording-quality", "gaming", "Recording quality", "錄影品質",
            "From Captures, review video frame rate, quality and audio choices.",
            "喺遊戲擷取睇影片影格率、畫質同音效選項。", "fps quality microphone audio", "\uE7C8", ParentId: "gaming-gamedvr", Route: "gaming-gamedvr"),
        new("gaming-gamemode", "gaming", "Game Mode", "遊戲模式",
            "Review whether Windows enables its gaming optimization mode.",
            "睇 Windows 有冇開啟遊戲最佳化模式。", "gaming performance optimization", "\uE7FC"),
        new("gaming-fullscreen", "gaming", "Xbox mode", "Xbox 模式",
            "Review the full-screen gaming interface on supported devices and editions.",
            "喺支援嘅裝置同版本睇全螢幕遊戲介面。", "xbox full screen experience handheld", "\uE7FC"),
    ];
}
