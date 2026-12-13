using Microsoft.Win32;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

namespace MaterialSettings.Core;

public static class DeviceFacts
{
    public static string? Value(string path, string key)
    {
        try { return Registry.GetValue(path,key,null)?.ToString()?.Trim(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException) { return null; }
    }

    public const string VersionKey = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion";
    public static string Edition
    {
        get
        {
            var name = Value(VersionKey,"ProductName") ?? "Windows";
            if (Environment.OSVersion.Version.Build >= 22000) name = name.Replace("Windows 10","Windows 11");
            return (name + "   " + Value(VersionKey,"DisplayVersion")).Trim();
        }
    }

    public static string Size(long bytes) => bytes >= 1L<<40 ? $"{bytes/(double)(1L<<40):0.##} TB" :
        bytes >= 1L<<30 ? $"{bytes/(double)(1L<<30):0.#} GB" : $"{bytes/(double)(1L<<20):0.#} MB";

    public static (long Used,long Total)? SystemDrive()
    {
        try
        {
            var drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
            return (drive.TotalSize-drive.AvailableFreeSpace,drive.TotalSize);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    public static NetworkInterface[] Interfaces()
    {
        try { return NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.NetworkInterfaceType is not
            (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)).ToArray(); }
        catch (NetworkInformationException) { return []; }
    }

    public static (string Kind,string State) Network(Func<string,string,string> t)
    {
        try
        {
            var active = Interfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up)
                .OrderByDescending(n=>n.GetIPProperties().GatewayAddresses.Count > 0).FirstOrDefault();
            return active == null ? (t("Network","網絡"),t("No active link","未連接")) :
                (active.NetworkInterfaceType switch
                {
                    NetworkInterfaceType.Wireless80211 => "Wi-Fi",
                    NetworkInterfaceType.Ethernet => t("Ethernet","乙太網絡"),
                    _ => t("Network","網絡")
                },t("Connected","已連接"));
        }
        catch (NetworkInformationException) { return (t("Network","網絡"),t("Unavailable","未能讀取")); }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PowerStatus
    {
        public byte Line, Flags, Percent, Saver;
        public uint Remaining, Total;
    }

    [DllImport("kernel32.dll")]
    private static extern bool GetSystemPowerStatus(out PowerStatus status);

    public static (string Level,string State)? Battery(Func<string,string,string> t)
    {
        if (!GetSystemPowerStatus(out var s) || s.Flags == 255 || (s.Flags & 128) != 0 || s.Percent > 100) return null;
        return ($"{s.Percent}%",s.Line switch { 1 => (s.Flags & 8)!=0 ? t("Charging","充電中") : t("Plugged in","已插電"),
            0 => t("On battery","使用電池"), _ => t("Battery","電池") });
    }
}
