using System;
using System.Collections.Generic;
using System.Globalization;

namespace MaterialSettings.Platform;

public enum RegionFormatField { ShortDate, ShortTime, FirstDayOfWeek, MeasurementSystem }

public sealed record RegionFormatChoice(string Value, string Label, string Cantonese, string Preview);

public sealed record RegionFormatSnapshot(string LocaleName, RegionFormatField Field, string Value,
    IReadOnlyList<RegionFormatChoice> Choices, bool BroadcastAccepted = true, string? Calendar = null);

public interface IRegionFormatBackend
{
    string GetLocaleName();
    string GetCalendar(string localeName);
    string Read(string localeName, RegionFormatField field);
    IReadOnlyList<string> Enumerate(string localeName, RegionFormatField field);
    string Preview(string localeName, RegionFormatField field, string value);
    void Write(string localeName, RegionFormatField field, string value);
    bool Notify();
}

public sealed class RegionFormats
{
    private static readonly string[] Weekdays =
        ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
    private static readonly string[] WeekdaysCantonese =
        ["星期一", "星期二", "星期三", "星期四", "星期五", "星期六", "星期日"];
    private readonly IRegionFormatBackend _backend;
    private readonly object _operations = new();

    public static RegionFormats Current { get; } = new(new WindowsRegionFormatBackend());

    public RegionFormats(IRegionFormatBackend backend)
    {
        ArgumentNullException.ThrowIfNull(backend);
        _backend = backend;
    }

    public RegionFormatSnapshot Read(RegionFormatField field)
    {
        ValidateField(field);
        lock (_operations)
            return ReadSnapshot(_backend.GetLocaleName(), field);
    }

    public RegionFormatSnapshot Apply(RegionFormatSnapshot expected, string requested)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(requested);
        ValidateField(expected.Field);
        lock (_operations)
        {
            RegionFormatSnapshot current = ReadSnapshot(expected.LocaleName, expected.Field);
            if (current.Calendar != expected.Calendar || !string.Equals(current.Value, expected.Value, StringComparison.Ordinal))
                throw new InvalidOperationException("This regional format changed in Windows. Refresh before applying.");

            if (string.Equals(current.Value, requested, StringComparison.Ordinal))
                return current;

            bool offered = false;
            foreach (RegionFormatChoice choice in current.Choices)
            {
                if (string.Equals(choice.Value, requested, StringComparison.Ordinal))
                {
                    offered = true;
                    break;
                }
            }

            if (!offered)
                throw new ArgumentException("The selected format is unavailable for the current region.", nameof(requested));

            EnsureUnchanged(expected.LocaleName, expected.Field, expected.Value);
            EnsureCalendar(expected.LocaleName, expected.Field, expected.Calendar);
            _backend.Write(expected.LocaleName, expected.Field, requested);
            bool notified = _backend.Notify();

            RegionFormatSnapshot confirmed = ReadSnapshot(expected.LocaleName, expected.Field);
            if (confirmed.Calendar != expected.Calendar || !string.Equals(confirmed.Value, requested, StringComparison.Ordinal))
                throw new InvalidOperationException("Windows did not confirm the selected regional format.");

            return confirmed with { BroadcastAccepted = notified };
        }
    }

    private RegionFormatSnapshot ReadSnapshot(string localeName, RegionFormatField field)
    {
        EnsureLocale(localeName);
        string? calendar = field == RegionFormatField.ShortDate ? _backend.GetCalendar(localeName) : null;
        string value = _backend.Read(localeName, field);
        IReadOnlyList<RegionFormatChoice> choices = field switch
        {
            RegionFormatField.ShortDate or RegionFormatField.ShortTime => Patterns(localeName, field, value),
            RegionFormatField.FirstDayOfWeek => FirstDays(localeName),
            RegionFormatField.MeasurementSystem =>
            [
                new("0", "Metric", "公制", "1 km"),
                new("1", "U.S. customary", "美制", "1 mi")
            ],
            _ => throw new ArgumentOutOfRangeException(nameof(field))
        };
        EnsureUnchanged(localeName, field, value);
        EnsureCalendar(localeName, field, calendar);
        return new RegionFormatSnapshot(localeName, field, value, choices, Calendar:calendar);
    }

    private IReadOnlyList<RegionFormatChoice> Patterns(string localeName, RegionFormatField field, string current)
    {
        var choices = new List<RegionFormatChoice>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        // Keep an existing custom override visible, even when the locale enumeration omits it.
        Add(current);
        foreach (string pattern in _backend.Enumerate(localeName, field))
            Add(pattern);

        return choices.AsReadOnly();

        void Add(string pattern)
        {
            if (!string.IsNullOrEmpty(pattern) && seen.Add(pattern))
                choices.Add(new RegionFormatChoice(pattern, pattern, pattern, _backend.Preview(localeName, field, pattern)));
        }
    }

    private IReadOnlyList<RegionFormatChoice> FirstDays(string localeName)
    {
        var choices = new List<RegionFormatChoice>(Weekdays.Length);
        for (int index = 0; index < Weekdays.Length; index++)
        {
            string value = index.ToString(CultureInfo.InvariantCulture);
            choices.Add(new RegionFormatChoice(value, Weekdays[index], WeekdaysCantonese[index],
                _backend.Preview(localeName, RegionFormatField.FirstDayOfWeek, value)));
        }

        return choices.AsReadOnly();
    }

    private void EnsureUnchanged(string localeName, RegionFormatField field, string expected)
    {
        EnsureLocale(localeName);
        string actual = _backend.Read(localeName, field);
        EnsureLocale(localeName);
        if (!string.Equals(actual, expected, StringComparison.Ordinal))
            throw new InvalidOperationException("This regional format changed in Windows. Refresh before applying.");
    }

    private void EnsureCalendar(string localeName, RegionFormatField field, string? calendar)
    {
        if (field == RegionFormatField.ShortDate && _backend.GetCalendar(localeName) != calendar)
            throw new InvalidOperationException("Calendar changed. Refresh the date options.");
    }

    private void EnsureLocale(string expected)
    {
        if (!string.Equals(_backend.GetLocaleName(), expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The Windows regional locale changed. Refresh before applying.");
    }

    private static void ValidateField(RegionFormatField field)
    {
        if (!Enum.IsDefined(field))
            throw new ArgumentOutOfRangeException(nameof(field));
    }
}
