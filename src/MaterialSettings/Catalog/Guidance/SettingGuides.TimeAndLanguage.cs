using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddTimeAndLanguageGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("dateandtime", new(
            "Diagnose a clock showing the wrong local time",
            "查本地時鐘點解唔啱",
            "Compare the displayed time and time zone before examining automatic time settings.",
            "先比較顯示時間同時區，再睇自動時間設定。",
            "If only one application is wrong, it may use its own time zone.",
            "如果只係一個程式唔啱，佢可能有自己嘅時區。"));
        guides.Add("date-time-zone", new(
            "Check the time zone before travel",
            "出發前查時區",
            "Identify the selected zone and whether Windows is set to choose it automatically.",
            "查揀咗邊個時區，同埋 Windows 係咪設定自動選擇。",
            "Automatic time zone relies on available location information.",
            "自動揀時區要有可用嘅位置資料。"));
        guides.Add("date-time-sync", new(
            "Read the most recent clock synchronization",
            "查時鐘上次同步時間",
            "Look under Additional settings for the last successful sync and the time server if shown.",
            "喺其他設定搵上次成功同步，同埋有顯示嘅時間伺服器。",
            "A network or organization can determine which time server the device uses.",
            "網絡或者機構可以決定裝置用邊個時間伺服器。"));
        guides.Add("regionlanguage", new(
            "Distinguish display language from typing language",
            "分清顯示語言同輸入語言",
            "Read Windows display language separately from the Preferred languages list.",
            "分開睇 Windows 顯示語言同偏好語言清單。",
            "A display language change can require signing out, while switching an installed keyboard does not normally do so.",
            "改顯示語言可能要登出；切換已裝鍵盤通常唔使。"));
        guides.Add("regionformatting", new(
            "Check why dates use an unexpected order",
            "查日期點解用咗意外順序",
            "Read the Regional format choice and inspect the format examples before selecting a new region.",
            "睇地區格式選項同範例，之後先揀要唔要轉地區。",
            "Individual applications can use their own date and number formats.",
            "個別應用程式可以用自己嘅日期同數字格式。"));
        guides.Add("language-options", new(
            "Find keyboards belonging to an installed language",
            "搵已安裝語言配搭嘅鍵盤",
            "Open the installed language's menu, select Language options and read its Keyboards list.",
            "開已裝語言嘅選單，揀語言選項，再睇鍵盤清單。",
            "One language can have several layouts with different key positions.",
            "一種語言可以有幾款按鍵位置唔同嘅版面。"));
        guides.Add("keyboard-advanced", new(
            "Find the default input method",
            "查預設輸入法",
            "Review the override for the default input method and compare it with the currently active keyboard.",
            "睇預設輸入法覆寫選項，再同而家用緊嘅鍵盤比較。",
            "A per-window input preference can make two windows use different layouts.",
            "按視窗記輸入法嘅偏好可以令兩個視窗用唔同版面。"));
        guides.Add("regionlanguage-quickime", new(
            "Recognize Microsoft Quick among Chinese keyboards",
            "喺中文鍵盤入面認微軟速成",
            "Check that the open input method identifies itself as Microsoft Quick before adjusting its options.",
            "改設定前，睇清楚開咗嘅輸入法係微軟速成。",
            "Microsoft Quick and ChangJie are separate keyboards with independent settings.",
            "微軟速成同倉頡係兩種鍵盤，各自有設定。"));
        guides.Add("regionlanguage-cangjieime", new(
            "Inspect the active ChangJie choices",
            "查看微軟倉頡目前選項",
            "Confirm the ChangJie name, then review its available typing settings instead of changing another Traditional Chinese keyboard.",
            "確認係倉頡，再睇佢可用嘅輸入設定，避免郁到另一款繁體中文鍵盤。",
            "The device must have this input method installed.",
            "部機要裝咗呢個輸入法。"));
        guides.Add("regionlanguage-bpmfime", new(
            "Find the options for Zhuyin input",
            "搵注音輸入選項",
            "Verify that the page is for Microsoft Bopomofo and review the input choices it presents.",
            "確認係微軟注音頁，再睇佢提供嘅輸入選項。",
            "Different installed Chinese input methods do not share all preferences.",
            "唔同已安裝中文輸入法唔會共用所有偏好。"));
        guides.Add("regionlanguage-chsime-pinyin", new(
            "Find where Pinyin typing options live",
            "搵拼音輸入設定位置",
            "Review the sections for general options, keys and learning under Microsoft Pinyin.",
            "喺微軟拼音睇一般設定、按鍵同學習幾部分。",
            "A different keyboard in the input switcher will have its own settings.",
            "輸入切換器上另一款鍵盤有自己嘅設定。"));
        guides.Add("regionlanguage-chsime-pinyin-keyconfig", new(
            "Check a Pinyin key assignment",
            "查拼音某個按鍵嘅用途",
            "Read the available mode or candidate shortcuts and compare them with the key that produces unexpected behavior.",
            "睇可用嘅模式或候選字捷徑，同出現意外行為嗰粒掣比較。",
            "An application shortcut can also intercept the same key combination.",
            "應用程式捷徑亦可能先接收同一組按鍵。"));
        guides.Add("regionlanguage-chsime-pinyin-udp", new(
            "Inspect a saved custom Pinyin phrase",
            "查已儲存嘅拼音自訂詞組",
            "Find the phrase controls and compare the registered text and input code where displayed.",
            "搵詞組控制，有顯示嘅話對照登記文字同輸入碼。",
            "Custom phrases can make certain text easier to enter, so keep sensitive content out of the list.",
            "自訂詞組會令指定文字更容易打出，敏感內容唔應該放入清單。"));
        guides.Add("regionlanguage-chsime-pinyin-domainlexicon", new(
            "Check which specialist dictionaries Pinyin uses",
            "查拼音用緊邊啲專業詞庫",
            "Review the domain lexicon choices and distinguish specialist vocabulary from personal phrases.",
            "睇專業詞庫選項，分清行業詞彙同個人詞組。",
            "The available dictionaries can change with the installed input method version.",
            "可用詞庫可以隨已裝輸入法版本變。"));
        guides.Add("regionlanguage-chsime-wubi", new(
            "Confirm Wubi is the keyboard being configured",
            "確認改緊嗰款係五筆鍵盤",
            "Open Microsoft Wubi's options and review the controls shown for that installed keyboard.",
            "開微軟五筆選項，睇已裝鍵盤提供嘅控制。",
            "Pinyin and Wubi use separate candidate and phrase preferences.",
            "拼音同五筆有各自嘅候選字同詞組偏好。"));
        guides.Add("regionlanguage-chsime-wubi-udp", new(
            "Find a stored Wubi custom phrase",
            "搵已儲存嘅五筆自訂詞組",
            "Open the custom phrase view and inspect the Wubi input code alongside the associated phrase.",
            "開自訂詞組頁，一齊睇五筆輸入碼同對應詞組。",
            "A phrase entered here is specific to this input method.",
            "呢度輸入嘅詞組只適用於呢個輸入法。"));
        guides.Add("regionlanguage-jpnime", new(
            "Confirm which Japanese input settings are open",
            "確認開咗邊個日文輸入設定",
            "Check for the Microsoft Japanese IME heading before inspecting the available typing controls.",
            "先核對係微軟日文輸入法標題，再睇可用輸入控制。",
            "Japanese display language and Japanese text input are separate choices.",
            "日文顯示語言同日文文字輸入係分開選擇。"));
        guides.Add("regionlanguage-korime", new(
            "Check the Microsoft Korean keyboard options",
            "查微軟韓文鍵盤選項",
            "Verify that the active keyboard is Microsoft Korean and inspect the installed input method's controls.",
            "確認目前鍵盤係微軟韓文，再睇已裝輸入法嘅控制。",
            "A physical keyboard's key labels may differ from the active layout.",
            "實體鍵盤印嘅字可能同使用中版面唔同。"));
        guides.Add("speech", new(
            "Check whether an expected voice is installed",
            "查預期嘅聲線裝咗未",
            "Read the speech language and compare the listed installed voice packages.",
            "睇語音語言，同列出嘅已安裝聲線套件對一對。",
            "A voice listed here is not necessarily supported by every application.",
            "呢度列出嘅聲線未必每個程式都支援。"));
        guides.Add("typing", new(
            "Identify what is changing typed text",
            "查邊項設定改咗輸入文字",
            "Check spelling correction separately from suggestion settings, then compare behavior in the affected app.",
            "分開睇拼字更正同文字建議，再去受影響程式比較行為。",
            "An application's editor can implement its own spelling and suggestion features.",
            "程式嘅編輯器可以有自己嘅拼字同建議功能。"));
        guides.Add("devicestyping-hwkbtextsuggestions", new(
            "See why physical typing displays a suggestion bar",
            "查用實體鍵盤打字點解有建議列",
            "Check the physical keyboard suggestion option and separate it from the touch keyboard controls.",
            "睇實體鍵盤文字建議，唔好同觸控鍵盤控制撈亂。",
            "Suggestions can depend on the selected input language.",
            "建議功能可能視乎揀緊嘅輸入語言。"));
        guides.Add("typing-autocorrect", new(
            "Separate spelling highlights from automatic correction",
            "分清拼字提示同自動更正",
            "In Typing, check both the highlight and automatic correction switches before testing with a misspelling.",
            "喺輸入分開睇標示同自動更正開關，再用一個拼錯字試。",
            "Run the check in the application you actually use because it may handle spelling itself.",
            "用返平時嗰個程式試，因為程式可能自己處理拼字。"));
    }
}
