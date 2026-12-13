using System.Collections.Concurrent;
using MaterialSettings.Platform;

namespace MaterialSettings.Core;

public enum ChangeState { Confirmed, Unavailable, ReadOnly, Conflict, Different, Failed, Invalid }
public record Reading(int? Value, ChangeState State, int? Code = null);

// Reads and writes share the same lock so a refresh cannot overtake a pending operation.
public sealed class SettingTransaction(bool readOnly)
{
    private readonly ConcurrentDictionary<string, object> _locks = new();
    public Task<Reading> ReadAsync(SystemSetting setting) => Task.Run(() =>
    {
        lock (_locks.GetOrAdd(setting.Id, _ => new object())) return ReadCore(setting);
    });

    private static Reading ReadCore(SystemSetting setting)
    {
        try
        {
            int value = setting.Read();
            return value < setting.Minimum || value > setting.Maximum
                ? new(null, ChangeState.Unavailable) : new(value, ChangeState.Confirmed);
        }
        catch (Exception e) { return new(null, ChangeState.Unavailable, e.HResult); }
    }

    public Task<Reading> ApplyAsync(SystemSetting setting, int expected, int requested) => Task.Run<Reading>(() =>
    {
        lock (_locks.GetOrAdd(setting.Id, _ => new object()))
        {
            if (readOnly) return new(expected, ChangeState.ReadOnly);
            if (requested < setting.Minimum || requested > setting.Maximum ||
                (requested - setting.Minimum) % setting.Step != 0) return new(expected, ChangeState.Invalid);
            var current = ReadCore(setting);
            if (current.Value is null) return current;
            if (current.Value != expected) return current with { State = ChangeState.Conflict };
            if (requested == expected) return current;
            try { setting.Write(requested); }
            catch (Exception e) { return new(ReadCore(setting).Value, ChangeState.Failed, e.HResult); }
            var actual = ReadCore(setting);
            if (actual.Value is null) return actual;
            return actual.Value == requested ? actual : actual with { State = ChangeState.Different };
        }
    });
}
