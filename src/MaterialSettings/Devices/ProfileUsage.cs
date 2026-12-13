using Windows.Networking.Connectivity;

namespace MaterialSettings.Devices;

internal sealed record ProfileCost(NetworkCostType Type, bool Roaming, bool ApproachingLimit,
    bool OverLimit, bool BackgroundRestricted);

internal sealed record UsageWindow(DateTimeOffset Start, DateTimeOffset End)
{
    public int Hours => (int)(End - Start).TotalHours;

    internal static UsageWindow ForDays(DateTimeOffset now, int days)
    {
        if (days is not (1 or 7 or 30)) throw new ArgumentOutOfRangeException(nameof(days));
        var utc = now.ToUniversalTime();
        var end = new DateTimeOffset(utc.Year, utc.Month, utc.Day, utc.Hour, 0, 0, TimeSpan.Zero);
        return new(end.AddDays(-days), end);
    }
}

internal sealed record ProfileUsage(int HoursReturned, decimal Received, decimal Sent)
{
    internal static async Task<ProfileUsage?> ReadAsync(ConnectionProfile profile, UsageWindow range,
        CancellationToken cancellation)
    {
        // Both default state filters are DoNotCare, including roaming and shared traffic.
        var records = await profile.GetNetworkUsageAsync(range.Start, range.End,
            DataUsageGranularity.PerHour, new NetworkUsageStates()).AsTask(cancellation);
        if (records.Count == 0 || records.Count > range.Hours) return null;
        decimal received = 0;
        decimal sent = 0;
        foreach (var record in records)
        {
            cancellation.ThrowIfCancellationRequested();
            received += record.BytesReceived;
            sent += record.BytesSent;
        }
        return new(records.Count, received, sent);
    }
}

internal sealed record ProfileSnapshot(ConnectionProfile Profile, ProfileCost? Cost)
{
    internal static ProfileSnapshot? Current()
    {
        var profile = NetworkInformation.GetInternetConnectionProfile();
        if (profile == null) return null;
        try
        {
            var cost = profile.GetConnectionCost();
            return new(profile, new ProfileCost(cost.NetworkCostType, cost.Roaming,
                cost.ApproachingDataLimit, cost.OverDataLimit, cost.BackgroundDataUsageRestricted));
        }
        catch (Exception)
        {
            // Cost information can be absent even when local usage history is readable.
            return new(profile, null);
        }
    }
}
