using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace MaterialSettings.Platform;

internal sealed class WindowsRegionFormatBackend : IRegionFormatBackend
{
    private const uint UserDefaultLocale = 0x0400; // LOCALE_USER_DEFAULT
    private const int MaximumLocaleName = 85; // LOCALE_NAME_MAX_LENGTH
    private const uint ShortDate = 0x001F; // LOCALE_SSHORTDATE
    private const uint ShortTime = 0x0079; // LOCALE_SSHORTTIME
    private const uint FirstDayOfWeek = 0x100C; // LOCALE_IFIRSTDAYOFWEEK
    private const uint MeasurementSystem = 0x000D; // LOCALE_IMEASURE
    private const uint CalendarType = 0x1009; // LOCALE_ICALENDARTYPE
    private const uint FirstWeekdayName = 0x002A; // LOCALE_SDAYNAME1
    private const uint ShortDateEnumeration = 0x0001; // DATE_SHORTDATE
    private const uint ShortTimeEnumeration = 0x0002; // TIME_NOSECONDS

    public string GetLocaleName()
    {
        var name = new StringBuilder(MaximumLocaleName);
        if (GetUserDefaultLocaleName(name, name.Capacity) == 0)
            throw NativeFailure("Read the current user locale");

        return name.ToString();
    }

    public string GetCalendar(string localeName) => ReadLocaleString(localeName, CalendarType);

    public string Read(string localeName, RegionFormatField field) => ReadLocaleString(localeName, SettingType(field));

    public IReadOnlyList<string> Enumerate(string localeName, RegionFormatField field)
    {
        var patterns = new List<string>();
        if (field == RegionFormatField.ShortDate)
        {
            string configured = ReadLocaleString(localeName, CalendarType);
            if (!uint.TryParse(configured, NumberStyles.None, CultureInfo.InvariantCulture, out uint activeCalendar))
                throw new InvalidOperationException("Windows returned an unavailable locale calendar.");

            bool Collect(string pattern, uint calendar, nint context)
            {
                if (calendar == activeCalendar)
                    patterns.Add(pattern);

                return true;
            }

            if (!EnumDateFormatsExEx(Collect, localeName, ShortDateEnumeration, nint.Zero))
                throw NativeFailure("List short date formats");
        }
        else if (field == RegionFormatField.ShortTime)
        {
            bool Collect(string pattern, nint context)
            {
                patterns.Add(pattern);
                return true;
            }

            if (!EnumTimeFormatsEx(Collect, localeName, ShortTimeEnumeration, nint.Zero))
                throw NativeFailure("List short time formats");
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(field));
        }

        return patterns.AsReadOnly();
    }

    public string Preview(string localeName, RegionFormatField field, string value)
    {
        if (field == RegionFormatField.FirstDayOfWeek)
        {
            if (!uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out uint day) || day > 6)
                throw new ArgumentOutOfRangeException(nameof(value));

            return ReadLocaleString(localeName, FirstWeekdayName + day);
        }

        var sample = new SystemTime
        {
            Year = 2026, Month = 11, Day = 17, DayOfWeek = 2, Hour = 16, Minute = 45, Second = 0, Milliseconds = 0
        };

        string pattern = PreferredPattern(value);
        int Format(StringBuilder? output, int capacity) => field switch
        {
            RegionFormatField.ShortDate => GetDateFormatEx(localeName, 0, in sample, pattern, output, capacity, nint.Zero),
            RegionFormatField.ShortTime => GetTimeFormatEx(localeName, 0, in sample, pattern, output, capacity),
            _ => throw new ArgumentOutOfRangeException(nameof(field))
        };

        int length = Format(null, 0);
        if (length == 0)
            throw NativeFailure("Preview the regional format");

        var text = new StringBuilder(length);
        if (Format(text, text.Capacity) == 0)
            throw NativeFailure("Preview the regional format");

        return text.ToString();
    }

    public void Write(string localeName, RegionFormatField field, string value)
    {
        uint type = SettingType(field);
        if (!string.Equals(GetLocaleName(), localeName, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The Windows regional locale changed. Refresh before applying.");

        // The Unicode API writes only the current user's override and ignores its LCID argument.
        if (!SetLocaleInfoW(UserDefaultLocale, type, value))
            throw NativeFailure("Save the current user's regional format");
    }

    public bool Notify()
    {
        const uint settingChange = 0x001A; // WM_SETTINGCHANGE
        const uint abortIfHung = 0x0002; // SMTO_ABORTIFHUNG
        return SendMessageTimeoutW((nint)0xFFFF, settingChange, 0, "intl", abortIfHung, 100, out _) != nint.Zero;
    }

    private static uint SettingType(RegionFormatField field) => field switch
    {
        RegionFormatField.ShortDate => ShortDate,
        RegionFormatField.ShortTime => ShortTime,
        RegionFormatField.FirstDayOfWeek => FirstDayOfWeek,
        RegionFormatField.MeasurementSystem => MeasurementSystem,
        _ => throw new ArgumentOutOfRangeException(nameof(field))
    };

    private static string ReadLocaleString(string localeName, uint type)
    {
        int length = GetLocaleInfoEx(localeName, type, null, 0);
        if (length == 0)
            throw NativeFailure("Read regional format information");

        var text = new StringBuilder(length);
        if (GetLocaleInfoEx(localeName, type, text, text.Capacity) == 0)
            throw NativeFailure("Read regional format information");

        return text.ToString();
    }

    private static string PreferredPattern(string value)
    {
        // A locale can report multiple patterns separated by semicolons. Quoted separators are literals.
        bool quoted = false;
        for (int index = 0; index < value.Length; index++)
        {
            if (value[index] == '\'')
                quoted = !quoted;
            else if (value[index] == ';' && !quoted)
                return value[..index];
        }

        return value;
    }

    private static Exception NativeFailure(string operation)
    {
        int error = Marshal.GetLastPInvokeError();
        return error == 0
            ? new InvalidOperationException($"{operation} failed without a Windows error code.")
            : new Win32Exception(error, $"{operation} failed: {new Win32Exception(error).Message}");
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SystemTime
    {
        internal ushort Year, Month, DayOfWeek, Day, Hour, Minute, Second, Milliseconds;
    }

    [UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private delegate bool DateFormatCallback([MarshalAs(UnmanagedType.LPWStr)] string pattern, uint calendar, nint context);

    [UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private delegate bool TimeFormatCallback([MarshalAs(UnmanagedType.LPWStr)] string pattern, nint context);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetUserDefaultLocaleName([Out] StringBuilder name, int count);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetLocaleInfoEx(string locale, uint type, [Out] StringBuilder? output, int count);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetLocaleInfoW(uint locale, uint type, string value);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumDateFormatsExEx(DateFormatCallback callback, string locale, uint flags, nint context);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumTimeFormatsEx(TimeFormatCallback callback, string locale, uint flags, nint context);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetDateFormatEx(string locale, uint flags, in SystemTime date, string pattern,
        [Out] StringBuilder? output, int count, nint reserved);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetTimeFormatEx(string locale, uint flags, in SystemTime time, string pattern,
        [Out] StringBuilder? output, int count);

    [DllImport("user32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    private static extern nint SendMessageTimeoutW(nint window, uint message, nuint wParam, string lParam,
        uint flags, uint timeout, out nuint result);
}
