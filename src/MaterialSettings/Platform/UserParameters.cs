using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace MaterialSettings.Platform;

internal static class UserParameters
{
    private const uint PersistAndBroadcast = 0x0003; // SPIF_UPDATEINIFILE | SPIF_SENDCHANGE
    private const uint AccessibilityEnabled = 0x0001;
    private const uint AccessibilityAvailable = 0x0002;

    internal enum Parameter : uint
    {
        GetMouse = 0x0003,
        SetMouse = 0x0004,
        GetKeyboardSpeed = 0x000A,
        SetKeyboardSpeed = 0x000B,
        GetKeyboardDelay = 0x0016,
        SetKeyboardDelay = 0x0017,
        SetMouseButtonSwap = 0x0021,
        SetDragFullWindows = 0x0025,
        GetDragFullWindows = 0x0026,
        GetFilterKeys = 0x0032,
        SetFilterKeys = 0x0033,
        GetToggleKeys = 0x0034,
        SetToggleKeys = 0x0035,
        GetMouseKeys = 0x0036,
        SetMouseKeys = 0x0037,
        GetStickyKeys = 0x003A,
        SetStickyKeys = 0x003B,
        GetFontSmoothing = 0x004A,
        SetFontSmoothing = 0x004B,
        SetMouseTrails = 0x005D,
        GetMouseTrails = 0x005E,
        GetSnapToDefaultButton = 0x005F,
        SetSnapToDefaultButton = 0x0060,
        GetWheelScrollLines = 0x0068,
        SetWheelScrollLines = 0x0069,
        GetWheelScrollCharacters = 0x006C,
        SetWheelScrollCharacters = 0x006D,
        GetMouseSpeed = 0x0070,
        SetMouseSpeed = 0x0071,
        GetWindowArranging = 0x0082,
        SetWindowArranging = 0x0083,
        GetMenuAnimation = 0x1002,
        SetMenuAnimation = 0x1003,
        GetKeyboardCues = 0x100A,
        SetKeyboardCues = 0x100B,
        GetMenuFade = 0x1012,
        SetMenuFade = 0x1013,
        GetTooltipAnimation = 0x1016,
        SetTooltipAnimation = 0x1017,
        GetCursorShadow = 0x101A,
        SetCursorShadow = 0x101B,
        GetMouseSonar = 0x101C,
        SetMouseSonar = 0x101D,
        GetMouseClickLock = 0x101E,
        SetMouseClickLock = 0x101F,
        GetMouseVanish = 0x1020,
        SetMouseVanish = 0x1021,
        GetDropShadow = 0x1024,
        SetDropShadow = 0x1025,
        GetUiEffects = 0x103E,
        SetUiEffects = 0x103F,
        GetClientAreaAnimation = 0x1042,
        SetClientAreaAnimation = 0x1043,
        GetCaretWidth = 0x2006,
        SetCaretWidth = 0x2007,
        GetMessageDuration = 0x2016,
        SetMessageDuration = 0x2017
    }

    internal enum ValueArgument { UiParam, PvParam }

    internal static int ReadNumber(Parameter action)
    {
        Check(Query(action, 0, out uint value, 0), action);
        // WHEEL_PAGESCROLL is UINT_MAX, represented as -1 in the settings model.
        return unchecked((int)value);
    }

    internal static int ReadBoolean(Parameter action) => ReadNumber(action) == 0 ? 0 : 1;

    internal static int ReadMouseAcceleration()
    {
        uint mode = ReadMouseParameters()[2];
        if (mode > 2)
            throw new NotSupportedException("Windows returned an unsupported pointer acceleration mode.");

        return (int)mode;
    }

    internal static void WriteMouseAcceleration(int mode)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mode);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(mode, 2);

        // SPI_SETMOUSE takes both thresholds along with the mode. Keep the current threshold values.
        uint[] requested = ReadMouseParameters();
        if (requested[2] > 2)
            throw new NotSupportedException("Windows returned an unsupported pointer acceleration mode.");

        if (requested[2] == (uint)mode)
            return;

        uint firstThreshold = requested[0];
        uint secondThreshold = requested[1];
        requested[2] = (uint)mode;
        Check(AccessStructure(Parameter.SetMouse, 0, requested, PersistAndBroadcast), Parameter.SetMouse);
        uint[] actual = ReadMouseParameters();
        if (actual[0] != firstThreshold || actual[1] != secondThreshold || actual[2] != (uint)mode)
            throw new InvalidOperationException("Windows did not confirm the requested mode with the original thresholds.");
    }

    private static uint[] ReadMouseParameters()
    {
        // SPI_GETMOUSE returns exactly three 32-bit integers.
        var values = new uint[3];
        Check(AccessStructure(Parameter.GetMouse, 0, values, 0), Parameter.GetMouse);
        return values;
    }

    internal static void WritePointedNumber(Parameter read, Parameter write, int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        if (ReadNumber(read) == value)
            return;

        uint requested = (uint)value;
        Check(SetPointedValue(write, 0, in requested, PersistAndBroadcast), write);
        if (ReadNumber(read) != value)
            throw new InvalidOperationException($"Windows did not confirm the value for {write}.");
    }

    internal static int ReadPrimaryButton()
    {
        const int swapButton = 23; // SM_SWAPBUTTON
        return GetSystemMetrics(swapButton) == 0 ? 0 : 1;
    }

    internal static void WriteNumber(Parameter action, ValueArgument argument, int value)
    {
        if (argument == ValueArgument.UiParam)
            Check(SetValue(action, unchecked((uint)value), nint.Zero, PersistAndBroadcast), action);
        else
            Check(SetValue(action, 0, (nint)value, PersistAndBroadcast), action);
    }

    internal static int ReadAccessibilityFlag(Parameter action, int fieldCount)
    {
        uint[] settings = ReadAccessibility(action, fieldCount);
        return (settings[1] & AccessibilityEnabled) != 0 ? 1 : 0;
    }

    internal static void WriteAccessibilityFlag(Parameter read, Parameter write, int fieldCount, int value)
    {
        uint[] settings = ReadAccessibility(read, fieldCount);
        // Avoid reapplying an active setting, which can disturb temporarily latched keys.
        if ((settings[1] & AccessibilityEnabled) == (uint)value)
            return;

        settings[1] = (settings[1] & ~AccessibilityEnabled) | (uint)value;
        Check(AccessStructure(write, settings[0], settings, PersistAndBroadcast), write);
    }

    private static uint[] ReadAccessibility(Parameter action, int fieldCount)
    {
        // These native structures contain only 32-bit fields. The first two are cbSize and dwFlags.
        uint[] settings = new uint[fieldCount];
        settings[0] = (uint)(fieldCount * sizeof(uint));
        Check(AccessStructure(action, settings[0], settings, 0), action);
        if ((settings[1] & AccessibilityAvailable) == 0)
            throw new NotSupportedException($"{action} is unavailable on this system.");

        return settings;
    }

    private static void Check(bool success, Parameter action)
    {
        if (success)
            return;

        int error = Marshal.GetLastPInvokeError();
        string operation = $"SystemParametersInfoW ({action}, 0x{(uint)action:X4})";
        if (error == 0)
            throw new InvalidOperationException($"{operation} failed without a native error code.");

        throw new Win32Exception(error, $"{operation} failed: {new Win32Exception(error).Message}");
    }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool Query(Parameter action, uint uiParam, out uint value, uint flags);

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetValue(Parameter action, uint uiParam, nint value, uint flags);

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AccessStructure(Parameter action, uint uiParam, [In, Out] uint[] settings, uint flags);

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetPointedValue(Parameter action, uint uiParam, in uint value, uint flags);

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern int GetSystemMetrics(int index);
}
