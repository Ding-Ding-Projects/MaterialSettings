using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddPersonalizationGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("personalization-background", new(
            "Fit a photo without cutting off its subject",
            "令桌面相唔會遮住主角",
            "In Background, compare the fit options while looking at the desktop preview.",
            "喺背景睇桌面預覽，逐個比較圖片調整方式。",
            "Fill can crop an image with a different aspect ratio from the screen.",
            "圖片同螢幕比例唔同，填滿可能會裁走一部分。"));
        guides.Add("background-slideshow", new(
            "Rotate a chosen folder of desktop photos",
            "輪流顯示指定資料夾嘅桌面相",
            "Choose Slideshow, browse to the folder and inspect the interval and shuffle choices.",
            "揀投影片，瀏覽去目標資料夾，再睇間隔同隨機順序。",
            "Use a folder whose contents you would be comfortable showing during screen sharing.",
            "揀一個分享畫面嗰陣都方便畀人睇嘅資料夾。"));
        guides.Add("colors", new(
            "Compare separate Windows and application modes",
            "比較 Windows 同應用程式各自嘅模式",
            "If available, choose Custom to inspect the Windows and application light or dark selectors separately.",
            "有自訂選項嘅話，分開睇 Windows 同應用程式嘅淺色或深色選擇。",
            "Some applications use their own appearance setting instead.",
            "部分應用程式用自己嘅外觀設定。"));
        guides.Add("colors-accent", new(
            "Check where an accent color will appear",
            "查輔色會出現喺邊",
            "Select an accent swatch and review the separate accent options for supported Windows surfaces.",
            "揀一款輔色，再睇支援介面各自嘅輔色選項。",
            "Some surface switches depend on the chosen Windows appearance mode.",
            "有啲介面開關要視乎揀咗咩 Windows 外觀模式。"));
        guides.Add("themes", new(
            "Try a coordinated desktop look",
            "試一整套配搭好嘅桌面外觀",
            "Review theme thumbnails, then inspect the background, color and sound areas for the current theme.",
            "睇佈景主題縮圖，再查目前主題嘅背景、色彩同音效。",
            "Switching themes can change several appearance settings together.",
            "換主題可以一次過改幾項外觀設定。"));
        guides.Add("lockscreen", new(
            "Choose what shows before sign-in",
            "揀登入前顯示啲乜",
            "Review the lock screen's background and status controls separately.",
            "分開睇鎖定畫面嘅背景同狀態控制。",
            "Before enabling a status view, consider what people near the device can read.",
            "開狀態顯示前，諗下裝置旁邊嘅人會睇到啲乜。"));
        guides.Add("personalization-start", new(
            "Make pinned items easier to find",
            "令釘選項目更易搵",
            "Compare available Start layout choices, then review recommendation switches separately.",
            "比較可用嘅開始功能表版面，再分開睇各項建議開關。",
            "Organization settings can control which Start choices are available.",
            "機構設定可能會限制開始功能表嘅選項。"));
        guides.Add("personalization-start-places", new(
            "Put a frequent folder beside Power",
            "將常用資料夾擺喺電源隔籬",
            "Find the folder by name and set whether its shortcut should be shown.",
            "按名稱搵資料夾，再揀顯唔顯示捷徑。",
            "This only changes the Start shortcut, with the files staying in place.",
            "改嘅只係開始功能表捷徑，檔案留喺原地。"));
        guides.Add("taskbar", new(
            "Find where a taskbar control is configured",
            "搵工作列控制喺邊度設定",
            "Use the main Taskbar sections to distinguish built-in items, tray icons and layout behavior.",
            "用工作列各部分分清內置項目、系統匣圖示同版面行為。",
            "Pinned shortcuts are managed separately from some built-in taskbar items.",
            "釘選捷徑同部分內置工作列項目係分開管理嘅。"));
        guides.Add("taskbar-behaviors", new(
            "Align the taskbar to match a familiar layout",
            "將工作列對齊成慣用款式",
            "Expand Taskbar behaviors and inspect the alignment option and any multi-display controls.",
            "展開工作列行為，睇對齊同有冇多螢幕控制。",
            "Additional display choices depend on your monitor configuration.",
            "額外顯示選項視乎螢幕配置。"));
        guides.Add("taskbar-tray", new(
            "Keep a status icon beside the clock",
            "將狀態圖示留喺時鐘旁邊",
            "Expand the system tray or overflow section and look for the running application's icon.",
            "展開系統匣或者溢位部分，搵執行緊嘅應用程式圖示。",
            "Some icons only exist while their application is running.",
            "有啲圖示只會喺程式執行緊嗰陣存在。"));
        guides.Add("fonts", new(
            "Check whether a document's typeface is installed",
            "查文件用嘅字型裝咗未",
            "Search Available fonts by family name and open its entry to inspect individual faces.",
            "喺可用字型按系列名搜尋，再開嗰項睇各款字體。",
            "A document may substitute another font if it cannot find the exact face.",
            "搵唔到指定字體嗰陣，文件可能用另一款代替。"));
        guides.Add("personalization-textinput", new(
            "Preview a text input theme",
            "預覽文字輸入樣式",
            "Compare the available themes on the Text input page and use the preview where offered.",
            "喺文字輸入頁比較主題，有預覽嘅話就睇效果。",
            "Theme scope can vary across the touch keyboard and other input surfaces.",
            "主題有咩作用範圍，觸控鍵盤同其他輸入介面可能唔同。"));
        guides.Add("personalization-touchkeyboard", new(
            "Make the touch keyboard easier to see",
            "令觸控鍵盤睇得清楚啲",
            "Use the preview to compare size or theme options while the touch keyboard is displayed.",
            "顯示觸控鍵盤嗰陣用預覽比較大小同主題。",
            "The touch keyboard and the Accessibility on-screen keyboard use different controls.",
            "觸控鍵盤同協助工具嘅螢幕小鍵盤用唔同設定。"));
        guides.Add("personalization-textinput-copilot-hardwarekey", new(
            "Find available actions for the dedicated key",
            "查專用按鍵可以開啲乜",
            "Inspect the key assignment selector and the choices Windows actually offers.",
            "睇按鍵分配選單同 Windows 實際畀你揀啲乜。",
            "Available actions can depend on the hardware and installed applications.",
            "可用動作視乎硬件同已安裝程式。"));
        guides.Add("personalization-lighting", new(
            "Match lighting across compatible devices",
            "將相容裝置燈光調成一致",
            "Check which devices appear, then review color, brightness or effect settings for the intended device.",
            "睇列出嘅裝置，再查目標裝置嘅色彩、亮度或者效果。",
            "Another lighting controller may have priority for the device.",
            "另一個燈光控制程式可能優先管理裝置。"));
        guides.Add("deviceusage", new(
            "Review the interests behind Windows suggestions",
            "睇 Windows 建議根據咩興趣",
            "Read each current usage choice and identify the categories selected for recommendations.",
            "逐項睇目前用途選擇，找出建議用緊邊啲分類。",
            "These choices inform suggestions and do not install the suggested programs by themselves.",
            "呢啲選擇影響建議，唔會自行安裝推介嘅程式。"));
    }
}
