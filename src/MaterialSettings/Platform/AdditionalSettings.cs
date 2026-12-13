using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using static MaterialSettings.Platform.UserParameters;
using static MaterialSettings.Platform.UserParameters.ValueArgument;

namespace MaterialSettings.Platform;

public static class AdditionalSettings
{
    private const string Mouse = "mousetouchpad";
    private const string Effects = "easeofaccess-visualeffects";
    private const string Snap = "multitasking-snap";

    private enum SystemAction : uint
    {
        SetDoubleClickTime = 0x0020,
        GetShowSounds = 0x0038,
        SetShowSounds = 0x0039,
        GetKeyboardPref = 0x0044,
        SetKeyboardPref = 0x0045,
        GetMouseHoverTime = 0x0066,
        SetMouseHoverTime = 0x0067,
        GetMenuShowDelay = 0x006A,
        SetMenuShowDelay = 0x006B,
        GetDragFromMaximize = 0x008C,
        SetDragFromMaximize = 0x008D,
        GetSnapSizing = 0x008E,
        SetSnapSizing = 0x008F,
        GetDockMoving = 0x0090,
        SetDockMoving = 0x0091,
        GetComboBoxAnimation = 0x1004,
        SetComboBoxAnimation = 0x1005,
        GetListBoxSmoothScrolling = 0x1006,
        SetListBoxSmoothScrolling = 0x1007,
        GetTooltipFade = 0x1018,
        SetTooltipFade = 0x1019,
        GetDisableOverlappedContent = 0x1040,
        SetDisableOverlappedContent = 0x1041,
        GetMouseClickLockTime = 0x2008,
        SetMouseClickLockTime = 0x2009,
        GetFontSmoothingType = 0x200A,
        GetFontSmoothingContrast = 0x200C,
        SetFontSmoothingContrast = 0x200D,
        GetContactVisualization = 0x2018,
        SetContactVisualization = 0x2019,
        GetMouseWheelRouting = 0x201C,
        SetMouseWheelRouting = 0x201D,
        GetCaretTimeout = 0x2022,
        SetCaretTimeout = 0x2023
    }

    public static IReadOnlyList<SystemSetting> All { get; } = Array.AsReadOnly<SystemSetting>(
    [
        Setting("mouse-acceleration-mode", Mouse, "Pointer acceleration (Enhance pointer precision)", "指標加速（增強指標準確度）",
            "Change the Windows acceleration mode for relative mouse movement while keeping both thresholds.",
            "調校 Windows 嘅相對滑鼠移動加速模式，保留兩個原有門檻。",
            0, 2, "", ReadMouseAcceleration, WriteMouseAcceleration,
            choices: ["Off", "One threshold", "Two thresholds"],
            choicesCantonese: ["關閉", "一個門檻", "兩個門檻"]),
        Setting("mouse-wheel-routing", "mouse-scrolling", "Mouse wheel routing", "滑鼠滾輪輸入位置",
            "Choose whether wheel input goes to the focused app or the app under the pointer. Hybrid is a compatibility mode.",
            "揀滾輪輸入會送畀有焦點嘅應用程式，定係指標下面嘅應用程式。混合路由係相容模式。",
            0, 2, "", () => ReadNumber((Parameter)SystemAction.GetMouseWheelRouting),
            value => WritePointedNumber((Parameter)SystemAction.GetMouseWheelRouting,
                (Parameter)SystemAction.SetMouseWheelRouting, value),
            choices: ["Focused app", "Hybrid", "App under pointer"],
            choicesCantonese: ["有焦點嘅應用程式", "混合", "指標下面嘅應用程式"]),
        Setting("mouse-click-lock-delay", Mouse, "ClickLock hold time", "鎖定點擊撳住時間",
            "Choose how long to hold the primary mouse button to lock it. ClickLock uses this delay when enabled.",
            "揀主要滑鼠掣要撳住幾耐先鎖定。開啟鎖定點擊先會用呢個時間。",
            200, 2200, "ms", () => ReadNumber((Parameter)SystemAction.GetMouseClickLockTime),
            value => WritePointedNumber((Parameter)SystemAction.GetMouseClickLockTime,
                (Parameter)SystemAction.SetMouseClickLockTime, value)),
        Setting("touch-contact-visualization", "easeofaccess-mousepointer", "Touch indicator", "觸控指示",
            "Choose feedback for touch input. Turning it off also prevents Windows from enabling gesture visuals.",
            "揀觸控輸入嘅畫面提示。關閉後，Windows 亦唔可以啟用手勢提示。",
            0, 2, "", () => ReadNumber((Parameter)SystemAction.GetContactVisualization),
            value => WritePointedNumber((Parameter)SystemAction.GetContactVisualization,
                (Parameter)SystemAction.SetContactVisualization, value),
            choices: ["Off", "On", "Presentation mode"],
            choicesCantonese: ["關閉", "開啟", "簡報模式"]),
        Setting("mouse-double-click-time", Mouse, "Double-click time", "雙擊時間",
            "Maximum time between clicks for Windows to recognize a double-click.", "Windows 將兩次點擊當作雙擊嘅最長間隔。",
            1, 5000, "ms", () => (int)GetDoubleClickTime(),
            value => WriteNumber((Parameter)SystemAction.SetDoubleClickTime, UiParam, value)),
        Number("mouse-hover-delay", Mouse, "Pointer hover delay", "指標停留時間",
            "Wait time before Windows reports a hover to apps using the default hover interval.",
            "用預設停留時間嘅應用程式要等幾耐先收到 Windows 嘅指標停留通知。",
            SystemAction.GetMouseHoverTime, SystemAction.SetMouseHoverTime, UiParam, 10, 10000, "ms"),
        Number("mouse-submenu-delay", Mouse, "Submenu opening delay", "子選單開啟延遲",
            "Wait time before supported submenus open when you point at them.", "將指標停喺支援嘅子選單項目上面之後，要等幾耐先開啟。",
            SystemAction.GetMenuShowDelay, SystemAction.SetMenuShowDelay, UiParam, 0, 10000, "ms"),
        Toggle("audio-show-sounds", "easeofaccess-audio", "Request visual cues for sounds", "要求用畫面顯示聲音提示",
            "Ask apps that support ShowSounds to present audible information visually.",
            "要求支援 ShowSounds 嘅應用程式將聲音資訊用畫面顯示。",
            SystemAction.GetShowSounds, SystemAction.SetShowSounds, UiParam),
        Toggle("keyboard-preferred-navigation", "easeofaccess-keyboard", "Prefer keyboard navigation", "偏好用鍵盤導覽",
            "Ask apps that support this preference to show their keyboard controls.",
            "要求支援呢個偏好嘅應用程式顯示鍵盤控制項。",
            SystemAction.GetKeyboardPref, SystemAction.SetKeyboardPref, UiParam),
        Setting("text-caret-blink-timeout", "easeofaccess-cursor", "Stop cursor blinking after", "文字游標停止閃動時間",
            "Time until a supported text cursor stops blinking. 0 means it keeps blinking.",
            "支援嘅文字游標閃動幾耐先停止。0 代表一直閃動。",
            0, 600000, "ms", () => ReadNumber((Parameter)SystemAction.GetCaretTimeout),
            value => WritePointedNumber((Parameter)SystemAction.GetCaretTimeout, (Parameter)SystemAction.SetCaretTimeout, value)),
        Toggle("visual-combo-animation", Effects, "Animate drop-down lists", "播放下拉清單動畫",
            "Animate the opening of supported drop-down controls.", "支援嘅下拉控制項開啟時播放動畫。",
            SystemAction.GetComboBoxAnimation, SystemAction.SetComboBoxAnimation, PvParam),
        Toggle("visual-smooth-list-scroll", Effects, "Smooth list scrolling", "平滑捲動清單",
            "Use smooth scrolling in supported list boxes.", "喺支援嘅清單方塊使用平滑捲動。",
            SystemAction.GetListBoxSmoothScrolling, SystemAction.SetListBoxSmoothScrolling, PvParam),
        Toggle("visual-tooltip-fade", Effects, "Fade tooltips", "淡入工具提示",
            "Fade supported tooltips when tooltip animation is enabled.", "開啟工具提示動畫後，支援嘅工具提示會淡入。",
            SystemAction.GetTooltipFade, SystemAction.SetTooltipFade, PvParam),
        Toggle("visual-reduce-overlap", Effects, "Reduce background overlap", "減少背景重疊",
            "Ask supported apps to remove overlapped content such as watermarks and textured backgrounds.",
            "要求支援嘅應用程式移除水印同紋理背景等重疊內容。",
            SystemAction.GetDisableOverlappedContent, SystemAction.SetDisableOverlappedContent, PvParam),
        Number("text-cleartype-contrast", "easeofaccess-display", "ClearType contrast", "ClearType 對比度",
            "Adjust text contrast from 1000 to 2200. The effect requires ClearType font smoothing.",
            "將文字對比度調校至 1000 至 2200。要開啟 ClearType 字型平滑先有效。",
            SystemAction.GetFontSmoothingContrast, SystemAction.SetFontSmoothingContrast, PvParam, 1000, 2200, "",
            () => ReadBoolean(Parameter.GetFontSmoothing) != 0 &&
                ReadNumber((Parameter)SystemAction.GetFontSmoothingType) == 2
                ? null : "Enable ClearType font smoothing before changing this value."),
        Toggle("snap-dock-at-edges", Snap, "Dock windows at screen edges", "將視窗貼齊畫面邊沿",
            "Dock a window when it is dragged to a docking edge. Snap windows must be enabled.",
            "將視窗拖到支援嘅邊沿時貼齊視窗。要開啟貼齊視窗先有效。",
            SystemAction.GetDockMoving, SystemAction.SetDockMoving, PvParam, SnapRequired),
        Toggle("snap-restore-on-drag", Snap, "Restore maximized windows on drag", "拖曳最大化視窗時還原",
            "Restore a maximized window when you drag its title bar. Snap windows must be enabled.",
            "拖曳最大化視窗嘅標題列時還原視窗。要開啟貼齊視窗先有效。",
            SystemAction.GetDragFromMaximize, SystemAction.SetDragFromMaximize, PvParam, SnapRequired),
        Toggle("snap-vertical-maximize", Snap, "Maximize height when resizing to a screen edge", "調整至畫面邊沿時放大視窗高度",
            "Maximize the window height when its top or bottom edge is resized to the monitor edge. Snap windows must be enabled.",
            "將視窗上邊或下邊調整至螢幕邊沿時，放大視窗高度。要開啟貼齊視窗先有效。",
            SystemAction.GetSnapSizing, SystemAction.SetSnapSizing, PvParam, SnapRequired)
    ]);

    private static SystemSetting Toggle(string id, string page, string title, string cantonese, string help,
        string helpCantonese, SystemAction read, SystemAction write, ValueArgument argument,
        Func<string?>? checkWrite = null) =>
        Setting(id, page, title, cantonese, help, helpCantonese, 0, 1, "",
            () => ReadBoolean((Parameter)read), value => WriteNumber((Parameter)write, argument, value), checkWrite);

    private static SystemSetting Number(string id, string page, string title, string cantonese, string help,
        string helpCantonese, SystemAction read, SystemAction write, ValueArgument argument, int minimum, int maximum,
        string unit, Func<string?>? checkWrite = null) =>
        Setting(id, page, title, cantonese, help, helpCantonese, minimum, maximum, unit,
            () => ReadNumber((Parameter)read), value => WriteNumber((Parameter)write, argument, value), checkWrite);

    private static SystemSetting Setting(string id, string page, string title, string cantonese, string help,
        string helpCantonese, int minimum, int maximum, string unit, Func<int> read, Action<int> write,
        Func<string?>? checkWrite = null, string[]? choices = null, string[]? choicesCantonese = null) =>
        new(id, page, title, cantonese, help, helpCantonese, minimum, maximum, 1, unit,
            () =>
            {
                int value = read();
                if (value < minimum || value > maximum)
                    throw new NotSupportedException($"The system value for {id} is outside the supported range.");

                return value;
            },
            value =>
            {
                if (value < minimum || value > maximum)
                    throw new ArgumentOutOfRangeException(nameof(value));

                string? unavailable = checkWrite?.Invoke();
                if (unavailable is not null)
                    throw new InvalidOperationException(unavailable);

                write(value);
            }, choices, choicesCantonese);

    private static string? SnapRequired() => ReadBoolean(Parameter.GetWindowArranging) != 0
        ? null : "Enable Snap windows before changing this value.";

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern uint GetDoubleClickTime();
}
