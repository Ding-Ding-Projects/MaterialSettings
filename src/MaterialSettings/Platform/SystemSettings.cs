using System;
using System.Collections.Generic;
using static MaterialSettings.Platform.EndpointAudio;
using static MaterialSettings.Platform.UserParameters;
using static MaterialSettings.Platform.UserParameters.Parameter;
using static MaterialSettings.Platform.UserParameters.ValueArgument;

namespace MaterialSettings.Platform;

public sealed record SystemSetting(
    string Id,
    string Page,
    string Title,
    string Cantonese,
    string Help,
    string HelpCantonese,
    int Minimum,
    int Maximum,
    int Step,
    string Unit,
    Func<int> Read,
    Action<int> Write,
    string[]? Choices = null,
    string[]? ChoicesCantonese = null,
    Func<BoundSetting>? Bind = null);

public sealed record BoundSetting(string Identity, Func<int> Read, Action<int> Write)
{
    // Target identities are for in-memory comparisons only.
    public override string ToString() => nameof(BoundSetting);
}

public static class SystemSettings
{
    private const string Sound = "sound";
    private const string Mouse = "mousetouchpad";
    private const string Keyboard = "typing";
    private const string AccessibleKeyboard = "easeofaccess-keyboard";
    private const string AccessiblePointer = "easeofaccess-mousepointer";
    private const string AccessibleMouse = "easeofaccess-mouse";
    private const string AccessibleCursor = "easeofaccess-cursor";
    private const string VisualEffects = "easeofaccess-visualeffects";
    private const string Multitasking = "multitasking";

    public static IReadOnlyList<SystemSetting> All { get; } = Array.AsReadOnly<SystemSetting>(
    [
        Audio("output-volume", Sound, "Output volume", "輸出音量",
            "Adjust the master level of the default multimedia output device.", "調校預設多媒體輸出裝置嘅主要音量。",
            100, "%", () => BindLevel(DataFlow.Render)),
        Audio("output-mute", Sound, "Mute output", "將輸出靜音",
            "Mute or unmute the default multimedia output device.", "將預設多媒體輸出裝置靜音或者解除靜音。",
            1, "", () => BindMute(DataFlow.Render)),
        Audio("microphone-level", Sound, "Microphone input level", "咪高峰輸入音量",
            "Adjust the input level of the default multimedia recording device.", "調校預設多媒體錄音裝置嘅輸入音量。",
            100, "%", () => BindLevel(DataFlow.Capture)),
        Audio("microphone-mute", Sound, "Mute microphone", "將咪高峰靜音",
            "Mute or unmute the default multimedia recording device. This controls the device mute state.",
            "將預設多媒體錄音裝置靜音或者解除靜音。呢個掣控制裝置嘅靜音狀態。",
            1, "", () => BindMute(DataFlow.Capture)),

        Number("mouse-speed", Mouse, "Mouse pointer speed", "滑鼠指標速度",
            "Set pointer speed from 1 (slowest) to 20 (fastest).", "由 1（最慢）至 20（最快）設定指標速度。",
            GetMouseSpeed, SetMouseSpeed, PvParam, 1, 20),
        Create("mouse-swap-buttons", Mouse, "Primary mouse button", "滑鼠主要按鈕",
            "Choose which mouse button performs the primary click.", "選擇用滑鼠左鍵定右鍵做主要點擊。",
            0, 1, "", ReadPrimaryButton, value => WriteNumber(SetMouseButtonSwap, UiParam, value),
            ["Left", "Right"], ["左鍵", "右鍵"]),
        Number("mouse-wheel-lines", Mouse, "Vertical wheel scroll", "垂直滾輪捲動",
            "Set how many lines each wheel notch scrolls. 0 disables scrolling and -1 scrolls one screen at a time.",
            "設定滾輪每格捲動幾多行。0 代表停止捲動，-1 代表每次捲動一個畫面。",
            GetWheelScrollLines, SetWheelScrollLines, UiParam, -1, 100, "lines"),
        Number("mouse-wheel-characters", Mouse, "Horizontal wheel scroll", "橫向滾輪捲動",
            "Set how many characters each horizontal wheel notch scrolls. 0 disables scrolling.",
            "設定橫向滾輪每格捲動幾多個字元。0 代表停止捲動。",
            GetWheelScrollCharacters, SetWheelScrollCharacters, UiParam, 0, 100, "characters"),
        Create("mouse-trails", AccessiblePointer, "Pointer trails", "指標軌跡",
            "Make the pointer easier to follow. 0 turns off trails and 1 through 6 set increasing trail lengths.",
            "令指標更容易追蹤。0 代表關閉軌跡，1 至 6 代表由短至長嘅軌跡。",
            0, 6, "", () => Math.Max(0, ReadNumber(GetMouseTrails) - 1),
            value => WriteNumber(SetMouseTrails, UiParam, value == 0 ? 0 : value + 1)),
        Toggle("mouse-snap-to-default", Mouse, "Move pointer to the default button", "指標自動移到預設按鈕",
            "Move the pointer to the default button when supported dialogs open.",
            "支援嘅對話方塊開啟時，將指標移到預設按鈕。",
            GetSnapToDefaultButton, SetSnapToDefaultButton, UiParam),
        Toggle("mouse-find-pointer", AccessiblePointer, "Find pointer with Ctrl", "用 Ctrl 尋找指標",
            "Show rings around the pointer when you press and release Ctrl.", "撳完再放開 Ctrl，就會喺指標周圍顯示圓圈。",
            GetMouseSonar, SetMouseSonar, PvParam),
        Toggle("mouse-pointer-shadow", AccessiblePointer, "Pointer shadow", "指標陰影",
            "Display a shadow under the mouse pointer.", "喺滑鼠指標下方顯示陰影。",
            GetCursorShadow, SetCursorShadow, PvParam),
        Toggle("mouse-hide-while-typing", Mouse, "Hide pointer while typing", "打字時隱藏指標",
            "Hide the pointer during typing until you move the mouse.", "打字時隱藏指標，郁滑鼠就會再顯示。",
            GetMouseVanish, SetMouseVanish, PvParam),
        Toggle("mouse-click-lock", Mouse, "ClickLock", "鎖定點擊",
            "Keep the primary button held for dragging after a long press. Click again to release it.",
            "長撳主要按鈕後就可以放手繼續拖曳，再撳一下就會解鎖。",
            GetMouseClickLock, SetMouseClickLock, PvParam),
        AccessibilityToggle("mouse-keys", AccessibleMouse, "Mouse Keys", "滑鼠鍵",
            "Use the numeric keypad to move the pointer and click.", "用數字鍵盤郁動指標同點擊。",
            GetMouseKeys, SetMouseKeys, fieldCount: 7),

        Create("keyboard-repeat-delay", Keyboard, "Keyboard repeat delay", "鍵盤重複延遲",
            "Choose how long a held key waits before repeating. Exact timing depends on the keyboard.",
            "選擇撳住個鍵幾耐先開始重複。實際時間視乎鍵盤。",
            0, 3, "", () => ReadNumber(GetKeyboardDelay), value => WriteNumber(SetKeyboardDelay, UiParam, value),
            ["About 250 ms", "About 500 ms", "About 750 ms", "About 1 second"],
            ["大約 250 毫秒", "大約 500 毫秒", "大約 750 毫秒", "大約 1 秒"]),
        Number("keyboard-repeat-rate", Keyboard, "Keyboard repeat speed", "鍵盤重複速度",
            "Set how quickly held keys repeat, from 0 (slowest) to 31 (fastest).",
            "由 0（最慢）至 31（最快）設定撳住個鍵時嘅重複速度。",
            GetKeyboardSpeed, SetKeyboardSpeed, UiParam, 0, 31),
        Toggle("keyboard-cues", AccessibleKeyboard, "Always underline keyboard access keys", "永遠為鍵盤便捷鍵加上底線",
            "Keep the shortcut letters underlined in supported menus.", "喺支援嘅選單入面，持續顯示有底線嘅鍵盤捷徑字母。",
            GetKeyboardCues, SetKeyboardCues, PvParam),
        AccessibilityToggle("keyboard-toggle-keys", AccessibleKeyboard, "Toggle Keys", "切換鍵",
            "Play a tone when Caps Lock, Num Lock or Scroll Lock changes.", "切換 Caps Lock、Num Lock 或 Scroll Lock 時播提示聲。",
            GetToggleKeys, SetToggleKeys, fieldCount: 2),
        AccessibilityToggle("keyboard-sticky-keys", AccessibleKeyboard, "Sticky Keys", "相黏鍵",
            "Enter a keyboard shortcut one key at a time.", "逐個鍵撳都可以輸入鍵盤捷徑。",
            GetStickyKeys, SetStickyKeys, fieldCount: 2),
        AccessibilityToggle("keyboard-filter-keys", AccessibleKeyboard, "Filter Keys", "篩選鍵",
            "Filter brief or repeated key presses using your Windows Filter Keys timing.",
            "用 Windows 嘅篩選鍵時間設定，篩走過短或者重複嘅按鍵。",
            GetFilterKeys, SetFilterKeys, fieldCount: 6),
        Number("text-cursor-width", AccessibleCursor, "Text cursor width", "文字游標闊度",
            "Adjust the insertion cursor width in supported controls.", "調校支援嘅輸入欄位入面嘅文字游標闊度。",
            GetCaretWidth, SetCaretWidth, PvParam, 1, 20, "px"),

        Toggle("visual-ui-effects", VisualEffects, "System interface effects", "系統介面效果",
            "Enable visual effects in supported Windows controls.", "開啟支援嘅 Windows 控制項嘅視覺效果。",
            GetUiEffects, SetUiEffects, PvParam),
        Toggle("visual-client-area-animation", VisualEffects, "Animations inside windows", "視窗內容動畫",
            "Allow supported apps to animate content inside their windows.", "容許支援嘅應用程式喺視窗入面播放動畫。",
            GetClientAreaAnimation, SetClientAreaAnimation, PvParam),
        Toggle("visual-menu-animation", VisualEffects, "Menu animation", "選單動畫",
            "Animate supported system menus when they open.", "支援嘅系統選單開啟時會播放動畫。",
            GetMenuAnimation, SetMenuAnimation, PvParam),
        Toggle("visual-menu-fade", VisualEffects, "Fade menus", "淡入選單",
            "Fade supported menus instead of sliding them. Menu animation must be enabled for this effect.",
            "支援嘅選單會淡入，唔會滑入。要開啟選單動畫先有效。",
            GetMenuFade, SetMenuFade, PvParam),
        Toggle("visual-tooltip-animation", VisualEffects, "Tooltip animation", "工具提示動畫",
            "Animate supported tooltips when they appear.", "支援嘅工具提示出現時會播放動畫。",
            GetTooltipAnimation, SetTooltipAnimation, PvParam),
        Toggle("visual-drop-shadow", VisualEffects, "Window class drop shadows", "視窗類別陰影",
            "Allow shadows on windows whose class requests the drop shadow effect.",
            "容許有要求使用陰影效果嘅視窗類別顯示陰影。",
            GetDropShadow, SetDropShadow, PvParam),
        Toggle("visual-font-smoothing", VisualEffects, "Font smoothing", "平滑字型邊緣",
            "Smooth font edges in supported text rendering.", "喺支援嘅文字顯示方式入面平滑字型邊緣。",
            GetFontSmoothing, SetFontSmoothing, UiParam),
        Number("visual-notification-duration", VisualEffects, "Notification display time", "通知顯示時間",
            "Set how long supported Windows notifications stay on screen.", "設定支援嘅 Windows 通知喺畫面停留幾耐。",
            GetMessageDuration, SetMessageDuration, PvParam, 5, 300, "s"),

        Toggle("multitasking-window-arrangement", Multitasking, "Snap windows", "貼齊視窗",
            "Allow Windows to arrange windows when they are dragged or resized near screen edges.",
            "容許 Windows 喺視窗拖曳或者調整大小去到畫面邊沿時自動排列視窗。",
            GetWindowArranging, SetWindowArranging, PvParam),
        Toggle("multitasking-drag-window-content", Multitasking, "Show window contents while dragging",
            "拖曳時顯示視窗內容", "Show the whole window as it moves.", "拖曳視窗時顯示成個視窗嘅內容。",
            GetDragFullWindows, SetDragFullWindows, UiParam)
    ]);

    private static SystemSetting Audio(string id, string page, string title, string cantonese, string help,
        string helpCantonese, int maximum, string unit, Func<BoundSetting> bind) =>
        Create(id, page, title, cantonese, help, helpCantonese, 0, maximum, unit,
            () => bind().Read(), value => bind().Write(value)) with { Bind = bind };

    private static SystemSetting Number(string id, string page, string title, string cantonese, string help,
        string helpCantonese, Parameter read, Parameter write, ValueArgument argument, int minimum, int maximum,
        string unit = "") =>
        Create(id, page, title, cantonese, help, helpCantonese, minimum, maximum, unit,
            () => ReadNumber(read), value => WriteNumber(write, argument, value));

    private static SystemSetting Toggle(string id, string page, string title, string cantonese, string help,
        string helpCantonese, Parameter read, Parameter write, ValueArgument argument) =>
        Create(id, page, title, cantonese, help, helpCantonese, 0, 1, "",
            () => ReadBoolean(read), value => WriteNumber(write, argument, value));

    private static SystemSetting AccessibilityToggle(string id, string page, string title, string cantonese,
        string help, string helpCantonese, Parameter read, Parameter write, int fieldCount) =>
        Create(id, page, title, cantonese, help, helpCantonese, 0, 1, "",
            () => ReadAccessibilityFlag(read, fieldCount),
            value => WriteAccessibilityFlag(read, write, fieldCount, value));

    private static SystemSetting Create(string id, string page, string title, string cantonese, string help,
        string helpCantonese, int minimum, int maximum, string unit, Func<int> read, Action<int> write,
        string[]? choices = null, string[]? choicesCantonese = null) =>
        new(id, page, title, cantonese, help, helpCantonese, minimum, maximum, 1, unit,
            () => CheckReportedValue(id, read(), minimum, maximum),
            value =>
            {
                if (value < minimum || value > maximum)
                    throw new ArgumentOutOfRangeException(nameof(value), value, $"Expected {minimum} through {maximum}.");

                write(value);
            },
            choices, choicesCantonese);

    private static int CheckReportedValue(string id, int value, int minimum, int maximum)
    {
        if (value < minimum || value > maximum)
            throw new NotSupportedException($"The system reported {value} for {id}, outside the supported range.");

        return value;
    }
}
