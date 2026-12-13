using System.Collections.Concurrent;
using MaterialSettings.Platform;

namespace MaterialSettings.Core;

public enum ChangeState { Confirmed, Unavailable, ReadOnly, Conflict, Different, Failed, Invalid }
public record Reading(int? Value, ChangeState State, int? Code = null)
{
    // Local-only opaque binding. It is never serialized, displayed, exported or logged.
    internal BoundSetting? Target { get; init; }
    public override string ToString() => State.ToString();
}

// Reads and writes share the same lock so a refresh cannot overtake a pending operation.
public sealed class SettingTransaction(bool readOnly)
{
    private readonly ConcurrentDictionary<string, object> _locks = new();
    public Task<Reading> ReadAsync(SystemSetting setting) => Task.Run(() =>
    {
        lock (_locks.GetOrAdd(setting.Id, _ => new object())) return ReadCore(setting);
    });

    private static Reading ReadCore(SystemSetting setting, BoundSetting? bound = null)
    {
        try
        {
            bound ??= setting.Bind?.Invoke();
            int value = (bound?.Read ?? setting.Read)();
            return value < setting.Minimum || value > setting.Maximum
                ? new(null, ChangeState.Unavailable) : new(value, ChangeState.Confirmed) { Target = bound };
        }
        catch (Exception e) { return new(null, ChangeState.Unavailable, e.HResult); }
    }

    public Task<Reading> ApplyAsync(SystemSetting setting, int expected, int requested) =>
        ApplyAsync(setting, new Reading(expected, ChangeState.Confirmed), requested);

    public Task<Reading> ApplyAsync(SystemSetting setting, Reading observed, int requested) => Task.Run<Reading>(() =>
    {
        lock (_locks.GetOrAdd(setting.Id, _ => new object()))
        {
            if (readOnly) return observed with { State = ChangeState.ReadOnly };
            if (observed.Value is not int expected) return new(null, ChangeState.Unavailable);
            if (requested < setting.Minimum || requested > setting.Maximum ||
                (requested - setting.Minimum) % setting.Step != 0) return new(expected, ChangeState.Invalid);
            var current = ReadCore(setting);
            if (current.Value is null) return current;
            if (current.Value != expected || current.Target?.Identity != observed.Target?.Identity)
                return current with { State = ChangeState.Conflict };
            if (requested == expected) return current;
            try { (observed.Target?.Write ?? setting.Write)(requested); }
            catch (Exception e)
            {
                var refreshed = ReadCore(setting);
                return refreshed with { State = refreshed.Target?.Identity != observed.Target?.Identity
                    ? ChangeState.Conflict : ChangeState.Failed, Code = e.HResult };
            }
            var actual = ReadCore(setting, observed.Target);
            if (actual.Value is null) return actual;
            return actual.Value == requested ? actual : actual with { State = ChangeState.Different };
        }
    });
}
