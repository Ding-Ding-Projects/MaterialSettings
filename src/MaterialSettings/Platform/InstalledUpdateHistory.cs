using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MaterialSettings.Platform;

public static partial class InstalledInventory
{
    private const string UpdateSessionProgId = "Microsoft.Update.Session";
    private const int UpdateInvalidIndex = unchecked((int)0x80240007); // WU_E_INVALIDINDEX

    public static IReadOnlyList<InstalledUpdateInfo> Updates(int maximum)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maximum);
        if (maximum == 0)
            return [];

        object? session = null;
        object? searcher = null;
        object? history = null;
        try
        {
            Type? sessionType = Type.GetTypeFromProgID(UpdateSessionProgId);
            if (sessionType is null)
                throw new NotSupportedException("Windows Update Agent is unavailable.");

            session = Activator.CreateInstance(sessionType)
                ?? throw new InvalidOperationException("Windows Update Agent did not return a session.");
            searcher = ((dynamic)session).CreateUpdateSearcher();
            if (searcher is null)
                throw new InvalidOperationException("Windows Update Agent did not return a history reader.");

            history = QueryLocalHistory(searcher, maximum);
            if (history is null)
                return [];

            int count = Math.Min(maximum, (int)((dynamic)history).Count);
            var entries = new List<InstalledUpdateInfo>(count);

            for (int index = 0; index < count; index++)
            {
                object? entry = null;
                try
                {
                    entry = ((dynamic)history)[index];
                    if (entry is null)
                        throw new InvalidOperationException("Windows Update Agent returned an empty history entry.");

                    dynamic item = entry;
                    string? title = item.Title;
                    int result = (int)item.ResultCode;
                    int operation = (int)item.Operation;
                    entries.Add(new InstalledUpdateInfo(title ?? "", ReadUtcDate(entry), DisplayResult(result), operation));
                }
                finally
                {
                    ReleaseCom(entry);
                }
            }

            return entries.AsReadOnly();
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException(
                $"The local Windows Update history could not be read (0x{exception.HResult:X8}).");
        }
        finally
        {
            ReleaseCom(history);
            ReleaseCom(searcher);
            ReleaseCom(session);
        }
    }

    private static object? QueryLocalHistory(object searcher, int maximum)
    {
        dynamic reader = searcher;
        int count = Math.Min(maximum, (int)reader.GetTotalHistoryCount());
        if (count <= 0)
            return null;

        try
        {
            return reader.QueryHistory(0, count);
        }
        catch (COMException exception) when (exception.HResult == UpdateInvalidIndex)
        {
            // The history may have changed between the count and query calls.
            count = Math.Min(maximum, (int)reader.GetTotalHistoryCount());
            return count <= 0 ? null : reader.QueryHistory(0, count);
        }
    }

    private static DateTimeOffset? ReadUtcDate(object entry)
    {
        try
        {
            object? value = ((dynamic)entry).Date;
            if (value is DateTime date && date != DateTime.MinValue)
            {
                // MS-UAMG defines the WUA history DATE as UTC. COM DATE itself has no zone.
                return new DateTimeOffset(DateTime.SpecifyKind(date, DateTimeKind.Utc));
            }

            return null;
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    private static string DisplayResult(int result) => result switch
    {
        0 => "Not started",
        1 => "In progress",
        2 => "Succeeded",
        3 => "Succeeded with errors",
        4 => "Failed",
        5 => "Aborted",
        _ => "Unknown"
    };

    private static void ReleaseCom(object? instance)
    {
        if (instance is not null && Marshal.IsComObject(instance))
            Marshal.ReleaseComObject(instance);
    }
}
