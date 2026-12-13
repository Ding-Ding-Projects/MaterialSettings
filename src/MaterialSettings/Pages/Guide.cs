using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private void BuildGuide()
    {
        Heading(Core.DirectoryIndex.Guide.Name(_language),VersionLabel);
        Add(SectionLabel(T("Try a task","試下呢啲操作")));
        Add(Group([
            ActionRow("\uE767",T("Adjust sound","調校聲音"),T("Choose Output volume, move the slider, then choose Apply. The displayed value comes from the endpoint.",
                "移動輸出音量滑桿，然後揀套用。畫面顯示嘅數值會由音效裝置讀返。"),()=>Navigate("sound")),
            ActionRow("\uE7F4",T("Check your displays","檢查顯示器"),T("Select a screen to inspect the layout. Use Windows to apply a resolution with a recovery countdown.",
                "揀一個螢幕睇版面配置。用 Windows 變更解像度，倒數期間可以還原。"),()=>Navigate("display")),
            ActionRow("\uE718",T("Pin a setting","釘選設定"),T("Add your most-used pages to Home or remove a pin without changing the setting.","將常用頁面加到首頁，或者取消釘選，唔會影響設定本身。"),PickPins),
            ActionRow("\uE8A7",T("Understand system actions","了解系統操作"),T("The external arrow opens an approved Windows page. Check its result there. Available options depend on your edition, devices and organization.",
                "外部箭嘴會開啟 Windows 設定。請喺嗰邊確認結果。選項視乎版本、裝置同機構管理而定。"),()=>Navigate("all")),
            ActionRow("\uE713",T("Make it yours","個人化設定"),T("Choose language, motion, text size or personal wording. Preferences stay on this PC.",
                "揀語言、動畫、文字大小同個人詞語。偏好只會保留喺呢部電腦。"),()=>Navigate("preferences"))
        ]));
        Add(SectionLabel(T("Keyboard","鍵盤")));
        Add(Group(new[] {
            ("Ctrl+K",T("Find a setting","搵設定")),("Ctrl+P",T("Open commands","開啟指令")),
            ("Alt+← / →",T("Back or forward","上一頁或下一頁")),("Ctrl+T",T("Open a tab","開新分頁")),
            ("Ctrl+Tab",T("Switch tabs","切換分頁")),("Ctrl+W",T("Close a tab","關閉分頁")),
            ("Ctrl+,",T("Preferences","程式偏好")),("F5",T("Refresh","重新整理")),("Esc",T("Close a panel","關閉面板"))
        }.Select(x=>Columns(Text(x.Item2,15),Text(x.Item1,14,"Accent",true)).Space(18,14,18,14))));
        Add(Button(T("Run setup again","重新設定"),StartWizard,"Primary"));
    }
}
