using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddAccessibilityGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("easeofaccess-display", new(
            "Make text bigger without changing display resolution",
            "放大文字而保留螢幕解像度",
            "Move the Text size slider while reading the preview, then use Apply when the size is comfortable.",
            "睇住預覽推文字大小滑桿，啱睇先套用。",
            "A program using its own text rendering may need its own setting.",
            "自己處理文字畫面嘅程式可能要另外設定。"));
        guides.Add("easeofaccess-visualeffects", new(
            "Reduce distracting motion",
            "減少分心嘅動畫",
            "Review Animation effects separately from Transparency effects and compare the behavior of a familiar interface.",
            "分開睇動畫效果同透明效果，再用熟悉嘅介面比較。",
            "A program may honor reduced motion differently from Windows surfaces.",
            "應用程式跟隨減低動態效果嘅方式可能同 Windows 唔同。"));
        guides.Add("accessibility-scrollbars", new(
            "Make scrollable areas recognizable",
            "令可捲動範圍容易認",
            "In Visual effects, look for Always show scrollbars and compare before and after in Settings.",
            "喺視覺效果搵一律顯示捲軸，再喺設定比較前後分別。",
            "Applications with custom scrollbars can behave differently.",
            "有自訂捲軸嘅程式個反應可能唔同。"));
        guides.Add("easeofaccess-mousepointer", new(
            "Keep track of the mouse against varied backgrounds",
            "唔同底色都容易搵滑鼠指標",
            "Compare pointer size and style previews against both light and dark content.",
            "用淺色同深色內容比較指標大小及款式。",
            "A larger pointer can cover small interface details.",
            "大指標可能會遮住細小介面資料。"));
        guides.Add("easeofaccess-cursor", new(
            "Find the insertion point while editing text",
            "改文字嗰陣搵插入點",
            "Preview text cursor thickness and whether the colored indicator makes it easier to locate.",
            "預覽游標粗幼，睇彩色指示係咪更容易搵到。",
            "The insertion point and the mouse pointer are separate settings.",
            "文字插入點同滑鼠指標係兩個設定。"));
        guides.Add("easeofaccess-magnifier", new(
            "Choose comfortable screen magnification",
            "揀睇得舒服嘅螢幕放大比例",
            "Start with a zoom level that leaves context visible, then compare tracking options while moving focus.",
            "先揀仲睇到上文下理嘅比例，再一邊移焦點一邊比較追蹤設定。",
            "A larger zoom level shows less surrounding content.",
            "放得愈大，周邊內容睇到愈少。"));
        guides.Add("accessibility-magnifier-view", new(
            "Compare a lens with whole-screen zoom",
            "比較放大鏡頭同全螢幕放大",
            "Open Magnifier's view selector and compare docked, lens and full-screen modes where available.",
            "開放大鏡檢視選單，比較可用嘅停駐、鏡頭同全螢幕模式。",
            "A docked view keeps a magnified area in a fixed part of the screen.",
            "停駐模式會喺螢幕固定位置保留放大區。"));
        guides.Add("easeofaccess-colorfilter", new(
            "Distinguish similar colors more easily",
            "更易分辨相近顏色",
            "Compare the available filters with the preview and test the scheme in the content you use.",
            "用預覽比較各款篩選，再喺平時睇嘅內容試效果。",
            "A filter changes display appearance, so disable it during exact color comparison if appropriate.",
            "篩選會改畫面色彩，要準確比色時可以暫停。"));
        guides.Add("easeofaccess-highcontrast", new(
            "Improve contrast for frequent tasks",
            "提升日常操作嘅對比度",
            "Compare the contrast theme previews and review how each treats links, text and selected items.",
            "比較對比主題預覽，睇各款點樣顯示連結、文字同已選項目。",
            "A custom application theme may interact differently with Windows contrast settings.",
            "應用程式自訂主題同 Windows 對比設定配合方式可能唔同。"));
        guides.Add("easeofaccess-narrator", new(
            "Review how Narrator starts and reads",
            "查朗讀程式點開同點讀",
            "Inspect startup options and the chosen voice before evaluating the settings in a familiar application.",
            "先睇啟動選項同揀咗嘅聲線，再喺熟悉程式試效果。",
            "Narrator and an independent screen reader can both speak if left active together.",
            "朗讀程式同獨立讀屏器一齊開，兩個都可能會講嘢。"));
        guides.Add("accessibility-narrator-voices", new(
            "Make Narrator speech easier to follow",
            "令朗讀程式更易聽得明",
            "Use the voice list and adjust speech rate gradually while listening to a familiar sentence.",
            "用聲線清單，一邊聽熟悉句子一邊小幅調語速。",
            "Available voices depend on installed voices and languages.",
            "可用聲線要睇裝咗咩聲線同語言。"));
        guides.Add("accessibility-narrator-reading", new(
            "Hear fewer or more details while navigating",
            "調校導航嗰陣讀幾多資料",
            "Expand Narrator's verbosity settings and compare a text reading with moving through controls.",
            "展開朗讀程式嘅詳細程度設定，比較讀文字同喺控制項之間移動。",
            "Less detail can also omit cues you depend on, so try an ordinary workflow first.",
            "讀少啲可能少咗你依賴嘅提示，先用平時流程試吓。"));
        guides.Add("easeofaccess-audio", new(
            "Hear both channels through one earpiece",
            "用一邊耳機聽齊左右聲道",
            "Find Mono audio and test its channel mix with known stereo content.",
            "搵單聲道音訊，再用熟悉嘅立體聲內容聽混音效果。",
            "Mono combines channels and can reduce spatial distinctions.",
            "單聲道會合併聲道，可能冇咁易分辨方向。"));
        guides.Add("easeofaccess-hearingaids", new(
            "Inspect the connection to hearing devices",
            "查助聽裝置連線",
            "Check whether Windows lists the hearing device and inspect the available controls for it.",
            "查 Windows 有冇列出助聽裝置，再睇嗰部裝置嘅可用控制。",
            "Support depends on the Windows version and hearing-device and PC hardware.",
            "要視乎 Windows 版本、助聽裝置同電腦硬件。"));
        guides.Add("easeofaccess-closedcaptioning", new(
            "Check whether captions are legible during playback",
            "查睇片嗰陣字幕清唔清楚",
            "Use the caption sample, then compare it with subtitles in the content you normally watch.",
            "先睇字幕示例，再同平時睇嘅內容字幕比較。",
            "Some players and websites use their own caption styles.",
            "有啲播放器同網站用自己嘅字幕款式。"));
        guides.Add("accessibility-caption-style", new(
            "Separate captions from busy backgrounds",
            "令字幕唔會撈埋複雜背景",
            "In Captions, inspect available text and background styling in the preview.",
            "喺字幕預覽比較可用嘅文字同背景樣式。",
            "A style that works on a dark scene may need a stronger background on a bright one.",
            "深色場景清楚嘅樣式，去到光亮場景可能要較實嘅背景。"));
        guides.Add("easeofaccess-speechrecognition", new(
            "Check which hands-free controls are available",
            "查有咩免手操作語音控制",
            "Under Speech, look for Voice access and read the shown microphone and language requirements.",
            "喺語音搵語音存取，再睇顯示嘅咪高峰同語言要求。",
            "Voice access and dictation have different purposes and may have different language support.",
            "語音存取同聽寫用途唔同，語言支援亦可能唔同。"));
        guides.Add("easeofaccess-keyboard", new(
            "Compare accessibility options for key input",
            "比較鍵盤輸入協助選項",
            "Distinguish settings for key combinations, repeated presses and the on-screen keyboard before selecting one.",
            "先分清組合鍵、重複按鍵同螢幕小鍵盤設定，再揀合用嗰款。",
            "Several options may affect the same physical keystroke in different ways.",
            "幾個選項可能用唔同方式影響同一次實體按鍵。"));
        guides.Add("accessibility-sticky-keys", new(
            "Use shortcuts one key at a time",
            "逐粒掣用組合捷徑",
            "Expand Sticky Keys and review the activation shortcut and notification choices before testing a simple combination.",
            "展開相黏鍵，先睇啟用捷徑同通知，再試簡單組合。",
            "An activation shortcut can turn the feature on or off unexpectedly if pressed in another task.",
            "做其他工作撳到啟用捷徑可能會意外轉開關。"));
        guides.Add("accessibility-filter-keys", new(
            "Reduce unwanted repeated keystrokes",
            "減少唔想要嘅重複按鍵",
            "Expand Filter Keys and inspect the timing choices for brief or repeated input.",
            "展開篩選鍵，睇短暫或重複輸入嘅時間選項。",
            "More aggressive filtering can also suppress intended fast presses.",
            "篩選太嚴亦可能吞咗本身想快速撳嘅掣。"));
        guides.Add("easeofaccess-mouse", new(
            "Check if the numeric keypad can move the pointer",
            "查數字鍵盤可唔可以移指標",
            "Find Mouse Keys and review its keypad behavior and speed controls where offered.",
            "搵滑鼠鍵，再睇數字鍵盤行為同可用嘅速度控制。",
            "A keyboard without a usable numeric keypad may need another pointer method.",
            "如果鍵盤冇可用數字鍵區，可能要用另一個指標操作方式。"));
        guides.Add("easeofaccess-eyecontrol", new(
            "Check readiness for gaze-based navigation",
            "查眼球導航有冇準備好",
            "Open Eye control and check whether Windows recognizes the eye tracker before reviewing the controls.",
            "開眼球控制，先查 Windows 認唔認得追蹤器，再睇相關控制。",
            "Compatible hardware may require its own calibration before accurate use.",
            "相容硬件可能要先做個別校準先準確。"));
    }
}
