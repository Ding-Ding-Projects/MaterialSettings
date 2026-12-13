using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace MaterialSettings.Platform;

public static class PlatformInsights
{
    private const int ConfigurationMode = 67; // SM_CLEANBOOT
    private const int MouseButtonCount = 43; // SM_CMOUSEBUTTONS
    private const int VerticalWheelPresent = 75; // SM_MOUSEWHEELPRESENT
    private const int HorizontalWheelPresent = 91; // SM_MOUSEHORIZONTALWHEELPRESENT
    private const int DisplayCount = 80; // SM_CMONITORS
    private const int InputMethodSupport = 82; // SM_IMMENABLED
    private const int DigitizerFlags = 94; // SM_DIGITIZER
    private const int CombinedTouchCount = 95; // SM_MAXIMUMTOUCHES
    private const int RemoteSession = 0x1000; // SM_REMOTESESSION
    private const int DigitizerReady = 0x0080; // NID_READY
    private const int IntegratedDigitizerPen = 0x0004; // NID_INTEGRATED_PEN
    private const int ExternalDigitizerPen = 0x0008; // NID_EXTERNAL_PEN

    public static IReadOnlyList<(string Label, string Cantonese, string Value, string ValueCantonese)> Read(string pageId) =>
        pageId switch
        {
            "display-multiple" or "project" =>
            [
                Count("Desktop monitors reported by Windows", "Windows 回報嘅桌面螢幕數目", GetSystemMetrics(DisplayCount))
            ],
            "mousetouchpad" or "mouse-scrolling" =>
            [
                Count("Mouse buttons reported by Windows", "Windows 回報嘅滑鼠按鈕數目", GetSystemMetrics(MouseButtonCount)),
                Present("Vertical wheel", "垂直滾輪", GetSystemMetrics(VerticalWheelPresent) != 0),
                Present("Horizontal wheel", "橫向滾輪", GetSystemMetrics(HorizontalWheelPresent) != 0)
            ],
            "devices-touch" or "easeofaccess-mousepointer" =>
            [
                Count("Maximum reported simultaneous touch points", "回報嘅最高同時觸控點數目", GetSystemMetrics(CombinedTouchCount)),
                Present("Ready digitizer reported", "回報有就緒嘅數碼感應器", (GetSystemMetrics(DigitizerFlags) & DigitizerReady) != 0)
            ],
            "pen" or "pen-button" => PenInsights(),
            "easeofaccess-cursor" => [CaretInterval()],
            "easeofaccess-keyboard" => [KeyboardFunctionKeys()],
            "typing" or "keyboard-advanced" or "language-options" =>
            [
                KeyboardFunctionKeys(),
                Present("Windows input method support", "Windows 輸入法支援", GetSystemMetrics(InputMethodSupport) != 0)
            ],
            "bluetooth" or "bluetooth-devices" or "network-wifi" or "network-airplanemode" or "privacy-radios" =>
            [
                Present("App architecture matches Windows for radio discovery",
                    "應用程式架構同 Windows 配合，可以偵測無線電",
                    RuntimeInformation.ProcessArchitecture == RuntimeInformation.OSArchitecture)
            ],
            "remotedesktop" =>
            [
                Present("Terminal Services client session flag", "遠端桌面服務用戶端工作階段標記",
                    GetSystemMetrics(RemoteSession) != 0)
            ],
            "recovery" or "troubleshoot" => [BootMode()],
            "about" => InstalledMemory(),
            _ => []
        };

    private static IReadOnlyList<(string, string, string, string)> PenInsights()
    {
        int flags = GetSystemMetrics(DigitizerFlags);
        return
        [
            Present("Integrated pen digitizer", "內置手寫筆感應器", (flags & IntegratedDigitizerPen) != 0),
            Present("External pen digitizer", "外置手寫筆感應器", (flags & ExternalDigitizerPen) != 0)
        ];
    }

    private static (string, string, string, string) BootMode()
    {
        (string english, string cantonese) = GetSystemMetrics(ConfigurationMode) switch
        {
            0 => ("Normal", "正常模式"),
            1 => ("Safe Mode", "安全模式"),
            2 => ("Safe Mode with Networking", "安全模式（連網）"),
            _ => ("Unavailable", "未能讀取")
        };
        return ("Current boot mode", "目前啟動模式", english, cantonese);
    }

    private static (string, string, string, string) CaretInterval()
    {
        uint interval = GetCaretBlinkTime();
        (string english, string cantonese) = interval switch
        {
            0 => ("Unavailable", "未能讀取"),
            uint.MaxValue => ("Blinking off", "停止閃動"),
            _ => ($"{interval} ms", $"{interval} 毫秒")
        };
        return ("Text cursor blink interval", "文字游標閃動間隔", english, cantonese);
    }

    private static (string, string, string, string) KeyboardFunctionKeys()
    {
        const int functionKeyCount = 2;
        int count = GetKeyboardType(functionKeyCount);
        return count > 0
            ? Count("Reported keyboard function keys", "回報嘅鍵盤功能鍵數目", count)
            : ("Reported keyboard function keys", "回報嘅鍵盤功能鍵數目", "Unavailable", "未能讀取");
    }

    private static IReadOnlyList<(string, string, string, string)> InstalledMemory()
    {
        if (!GetPhysicallyInstalledSystemMemory(out ulong kibibytes) || kibibytes == 0)
            return [];

        string value = (kibibytes / (1024d * 1024d)).ToString("0.##", CultureInfo.CurrentCulture) + " GiB";
        return [("Physically installed memory", "實際安裝嘅記憶體", value, value)];
    }

    private static (string, string, string, string) Count(string label, string cantonese, int count)
    {
        string number = count.ToString(CultureInfo.CurrentCulture);
        return (label, cantonese, number, number);
    }

    private static (string, string, string, string) Present(string label, string cantonese, bool reported) =>
        reported ? (label, cantonese, "Reported", "有回報") : (label, cantonese, "Not reported", "未有回報");

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern int GetSystemMetrics(int index);

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern uint GetCaretBlinkTime();

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern int GetKeyboardType(int typeFlag);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetPhysicallyInstalledSystemMemory(out ulong kibibytes);
}
