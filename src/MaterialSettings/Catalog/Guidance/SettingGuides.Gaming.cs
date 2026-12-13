using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddGamingGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("gaming-gamebar", new(
            "Identify what opens the Game Bar overlay",
            "查咩動作會開 Game Bar 浮層",
            "Review the controller and shortcut choices shown for opening the overlay.",
            "睇用控制器同捷徑開浮層嘅選項。",
            "A controller can have a dedicated button in addition to keyboard access.",
            "除咗鍵盤操作，控制器可能有專用掣。"));
        guides.Add("gaming-gamedvr", new(
            "Check what a gameplay recording includes",
            "查遊戲錄影會包括啲乜",
            "Review recording length and audio choices, including background recording where offered.",
            "睇錄影長度同音訊選項，有背景錄影就一齊睇。",
            "Background recording uses storage and can capture more than the moment you intended.",
            "背景錄影會用空間，亦可能錄多過原本想留低嘅時段。"));
        guides.Add("captures-recording-quality", new(
            "Choose what to trade for a smaller recording",
            "決定用咩畫質換細啲錄影片段",
            "In Captures, compare frame rate and quality independently before recording a short sample.",
            "喺遊戲擷取分開比較影格率同畫質，再試錄一小段。",
            "Higher quality or frame rate can increase file size and recording load.",
            "畫質或者影格率愈高，檔案同錄影負荷可能愈大。"));
        guides.Add("gaming-gamemode", new(
            "Confirm the current gaming optimization state",
            "確認而家嘅遊戲最佳化狀態",
            "Read the Game Mode switch before comparing a game's behavior on your device.",
            "比較遊戲喺部機嘅表現前，睇清楚遊戲模式開定關。",
            "A single frame-rate sample can vary for reasons unrelated to this setting.",
            "一次影格率結果可能受其他因素影響。"));
        guides.Add("gaming-fullscreen", new(
            "Check whether Xbox mode is available",
            "查裝置用唔用到 Xbox 模式",
            "Read the full-screen experience option and the choices Windows offers on the device.",
            "睇全螢幕體驗選項，同 Windows 喺呢部機畀你揀啲乜。",
            "This experience depends on the Windows release and supported device configuration.",
            "能唔能夠用要睇 Windows 版本同支援嘅裝置配置。"));
    }
}
