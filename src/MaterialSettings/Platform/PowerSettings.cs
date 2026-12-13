using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace MaterialSettings.Platform;

public static class PowerSettings
{
    private static readonly Guid DisplaySubgroup = new("7516b95f-f776-4464-8c53-06167f40cc99");
    private static readonly Guid DisplayIdleTimeout = new("3c0bc021-c8a8-4e07-a973-6b14cbcb2b7e");
    private static readonly Guid SleepSubgroup = new("238c9fa8-0aad-41ed-83f4-97be242c8f20");
    private static readonly Guid SleepIdleTimeout = new("29f6c1db-86da-48c5-9fdb-f2b67b1f44da");
    private static readonly object PlanLock = new();

    public static IReadOnlyList<SystemSetting> All { get; } = Array.AsReadOnly<SystemSetting>(
    [
        Timeout("display-timeout-ac", "power-timeouts", "Turn off screen when plugged in", "插電時關閉螢幕",
            "Seconds of inactivity before the display turns off on mains power. 0 keeps the display on.",
            "插電時，閒置幾多秒先關閉螢幕。0 代表保持螢幕開啟。",
            DisplaySubgroup, DisplayIdleTimeout, PowerSource.Ac),
        Timeout("display-timeout-dc", "power-timeouts", "Turn off screen on battery", "用電池時關閉螢幕",
            "Seconds of inactivity before the display turns off on battery. 0 keeps the display on.",
            "用電池時，閒置幾多秒先關閉螢幕。0 代表保持螢幕開啟。",
            DisplaySubgroup, DisplayIdleTimeout, PowerSource.Dc),
        Timeout("sleep-timeout-ac", "powersleep", "Sleep when plugged in", "插電時進入睡眠",
            "Seconds of inactivity before Windows can sleep on mains power. 0 disables this idle timer.",
            "插電時，Windows 閒置幾多秒後可以進入睡眠。0 代表關閉呢個閒置計時器。",
            SleepSubgroup, SleepIdleTimeout, PowerSource.Ac),
        Timeout("sleep-timeout-dc", "powersleep", "Sleep on battery", "用電池時進入睡眠",
            "Seconds of inactivity before Windows can sleep on battery. 0 disables this idle timer.",
            "用電池時，Windows 閒置幾多秒後可以進入睡眠。0 代表關閉呢個閒置計時器。",
            SleepSubgroup, SleepIdleTimeout, PowerSource.Dc)
    ]);

    private static SystemSetting Timeout(string id, string page, string title, string cantonese, string help,
        string helpCantonese, Guid subgroup, Guid setting, PowerSource source)
    {
        BoundSetting Bind()
        {
            Guid plan = GetActivePlan();
            return new BoundSetting(plan.ToString("D"),
                () => ReadTimeout(plan, subgroup, setting, source),
                value => SetTimeout(plan, subgroup, setting, source, value));
        }

        return new SystemSetting(id, page, title, cantonese, help, helpCantonese, 0, int.MaxValue, 1, "s",
            () => Bind().Read(), value => Bind().Write(value), Bind: Bind);
    }

    private static int ReadTimeout(Guid plan, Guid subgroup, Guid setting, PowerSource source)
    {
        lock (PlanLock)
        {
            EnsureActive(plan);
            uint value = ReadPlanValue(plan, subgroup, setting, source);
            EnsureActive(plan);
            if (value > int.MaxValue)
                throw new NotSupportedException("The active power plan's timeout exceeds the supported numeric range.");

            return (int)value;
        }
    }

    private static void SetTimeout(Guid plan, Guid subgroup, Guid setting, PowerSource source, int seconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(seconds);
        lock (PlanLock)
        {
            EnsureActive(plan);
            uint previous = ReadPlanValue(plan, subgroup, setting, source);
            uint requested = (uint)seconds;
            if (previous == requested)
            {
                EnsureActive(plan);
                return;
            }

            Check(PowerSettingAccessCheck(source, in setting), "Check permission to change the power setting");
            EnsureActive(plan);
            WritePlanValue(plan, subgroup, setting, source, requested);

            try
            {
                EnsureActive(plan);
                Check(PowerSetActiveScheme(nint.Zero, in plan), "Apply the current power plan");
                EnsureActive(plan);
                if (ReadPlanValue(plan, subgroup, setting, source) != requested)
                    throw new InvalidOperationException("Windows did not retain the requested timeout.");

                EnsureActive(plan);
            }
            catch (Exception failure) when (failure is Win32Exception or InvalidOperationException)
            {
                try
                {
                    // Revert our stored value without overwriting a newer value or selecting a different plan.
                    if (ReadPlanValue(plan, subgroup, setting, source) == requested)
                    {
                        WritePlanValue(plan, subgroup, setting, source, previous);
                        if (GetActivePlan() == plan)
                            Check(PowerSetActiveScheme(nint.Zero, in plan), "Restore the previous timeout");
                        if (ReadPlanValue(plan, subgroup, setting, source) != previous)
                            throw new InvalidOperationException("Windows did not retain the previous timeout.");
                    }
                }
                catch (Exception recoveryFailure) when (recoveryFailure is Win32Exception or InvalidOperationException)
                {
                    throw new AggregateException("Applying the timeout failed and recovery could not be confirmed.",
                        failure, recoveryFailure);
                }

                throw;
            }
        }
    }

    private static Guid GetActivePlan()
    {
        uint result = PowerGetActiveScheme(nint.Zero, out nint pointer);
        try
        {
            Check(result, "Read the active power plan");
            if (pointer == nint.Zero)
                throw new InvalidOperationException("Windows did not return an active power plan identifier.");

            return Marshal.PtrToStructure<Guid>(pointer);
        }
        finally
        {
            if (pointer != nint.Zero)
                _ = LocalFree(pointer);
        }
    }

    private static void EnsureActive(Guid plan)
    {
        if (GetActivePlan() != plan)
            throw new InvalidOperationException("The active power plan changed. Refresh the settings and try again.");
    }

    private static uint ReadPlanValue(Guid plan, Guid subgroup, Guid setting, PowerSource source)
    {
        uint value;
        uint result = source == PowerSource.Ac
            ? PowerReadACValueIndex(nint.Zero, in plan, in subgroup, in setting, out value)
            : PowerReadDCValueIndex(nint.Zero, in plan, in subgroup, in setting, out value);
        Check(result, "Read the power setting");
        return value;
    }

    private static void WritePlanValue(Guid plan, Guid subgroup, Guid setting, PowerSource source, uint value)
    {
        uint result = source == PowerSource.Ac
            ? PowerWriteACValueIndex(nint.Zero, in plan, in subgroup, in setting, value)
            : PowerWriteDCValueIndex(nint.Zero, in plan, in subgroup, in setting, value);
        Check(result, "Write the power setting");
    }

    private static void Check(uint result, string operation)
    {
        if (result != 0)
        {
            int error = unchecked((int)result);
            throw new Win32Exception(error, $"{operation} failed: {new Win32Exception(error).Message}");
        }
    }

    // POWER_DATA_ACCESSOR values for PowerSettingAccessCheck.
    private enum PowerSource { Ac = 0, Dc = 1 }

    [DllImport("powrprof.dll", ExactSpelling = true)]
    private static extern uint PowerGetActiveScheme(nint rootPowerKey, out nint activePlan);

    [DllImport("powrprof.dll", ExactSpelling = true)]
    private static extern uint PowerSetActiveScheme(nint rootPowerKey, in Guid plan);

    [DllImport("powrprof.dll", ExactSpelling = true)]
    private static extern uint PowerSettingAccessCheck(PowerSource access, in Guid setting);

    [DllImport("powrprof.dll", ExactSpelling = true)]
    private static extern uint PowerReadACValueIndex(nint rootPowerKey, in Guid plan, in Guid subgroup,
        in Guid setting, out uint value);

    [DllImport("powrprof.dll", ExactSpelling = true)]
    private static extern uint PowerReadDCValueIndex(nint rootPowerKey, in Guid plan, in Guid subgroup,
        in Guid setting, out uint value);

    [DllImport("powrprof.dll", ExactSpelling = true)]
    private static extern uint PowerWriteACValueIndex(nint rootPowerKey, in Guid plan, in Guid subgroup,
        in Guid setting, uint value);

    [DllImport("powrprof.dll", ExactSpelling = true)]
    private static extern uint PowerWriteDCValueIndex(nint rootPowerKey, in Guid plan, in Guid subgroup,
        in Guid setting, uint value);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern nint LocalFree(nint memory);
}
