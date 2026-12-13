using System.Management;

namespace MaterialSettings.Devices;

internal sealed record PrinterInfo(string Name, bool Default, string? ExpectedDefault)
{
    private const string Query = "SELECT Name, Default, DriverName, WorkOffline FROM Win32_Printer";

    internal static List<DeviceItem> Read(Func<string,string,string> t)
    {
        List<DeviceItem> items = [];
        var jobs = ReadJobs(t);
        using var search = new ManagementObjectSearcher(Query);
        using var results = search.Get();
        List<(string Name, bool Default, string Driver, bool Offline)> installed = [];
        foreach (ManagementObject printer in results)
        using (printer)
            if (printer["Name"] is string name)
                installed.Add((name, printer["Default"] is true, printer["DriverName"] as string ?? "", printer["WorkOffline"] is true));

        var current = installed.FirstOrDefault(p => p.Default).Name;
        foreach (var printer in installed.OrderByDescending(p => p.Default).ThenBy(p => p.Name))
        {
            var queue = jobs?.GetValueOrDefault(printer.Name);
            var state = jobs == null ? t("Queue unavailable", "未能讀取佇列")
                : t($"Jobs in queue: {queue?.Count ?? 0}", $"佇列工作數目：{queue?.Count ?? 0}");
            if (printer.Default) state = t("Default", "預設") + " · " + state;
            if (printer.Offline) state += " · " + t("Work offline", "離線使用");
            var details = new List<string> { t("Driver", "驅動程式") + " · " + printer.Driver };
            if (queue != null) details.AddRange(queue);
            items.Add(new(printer.Name, state, string.Join("\n", details),
                Printer: new(printer.Name, printer.Default, current)));
        }
        return items;
    }

    private static Dictionary<string,List<string>>? ReadJobs(Func<string,string,string> t)
    {
        try
        {
            Dictionary<string,List<string>> jobs = new(StringComparer.OrdinalIgnoreCase);
            using var search = new ManagementObjectSearcher("SELECT Name, JobId, PagesPrinted, TotalPages FROM Win32_PrintJob");
            using var results = search.Get();
            foreach (ManagementObject job in results)
            using (job)
            {
                if (job["Name"] is not string key) return null;
                int split = key.LastIndexOf(',');
                if (split <= 0)
                    return null;
                string printer = key[..split];
                if (!jobs.TryGetValue(printer, out var queue)) jobs[printer] = queue = [];
                string pages = job["TotalPages"] is uint total && total > 0 && job["PagesPrinted"] is uint printed
                    ? t($"{printed} of {total} pages", $"已列印 {printed} 頁，共 {total} 頁")
                    : t("Page count unavailable", "未有提供頁數");
                queue.Add(t($"Job {job["JobId"]}", $"工作 {job["JobId"]}") + " · " + pages);
            }
            return jobs;
        }
        catch (Exception) { return null; }
    }

    internal static bool SetDefault(PrinterInfo target)
    {
        if (target.Default) return false;
        using var search = new ManagementObjectSearcher(Query);
        using var results = search.Get();
        ManagementPath? path = null;
        string? current = null;
        foreach (ManagementObject printer in results)
        using (printer)
        {
            if (printer["Default"] is true) current = printer["Name"] as string;
            if (target.Name == printer["Name"] as string) path = printer.Path;
        }
        if (path == null || current != target.ExpectedDefault) return false;
        using var selected = new ManagementObject(path);
        if (selected.InvokeMethod("SetDefaultPrinter", Array.Empty<object>()) is not 0u) return false;
        using var verify = new ManagementObjectSearcher("SELECT Name FROM Win32_Printer WHERE Default = TRUE");
        using var defaults = verify.Get();
        foreach (ManagementObject printer in defaults)
        using (printer)
            if (target.Name == printer["Name"] as string) return true;
        return false;
    }
}
