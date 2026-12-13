using System.Net.NetworkInformation;
using System.Net.Sockets;
using Kind = System.Net.NetworkInformation.NetworkInterfaceType;

namespace MaterialSettings.Devices;

internal static class NetworkInventory
{
    internal static List<DeviceItem> Read(string page, Func<string,string,string> t)
    {
        List<DeviceItem> items = [];
        foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => Matches(n.NetworkInterfaceType, page))
            .OrderByDescending(n => n.OperationalStatus == OperationalStatus.Up))
        {
            var state = adapter.OperationalStatus switch
            {
                OperationalStatus.Up => t("Link up", "連線中"),
                OperationalStatus.Down => t("Link down", "已斷線"),
                OperationalStatus.Dormant => t("Dormant", "休眠中"),
                OperationalStatus.NotPresent => t("Not present", "未連接"),
                OperationalStatus.Testing => t("Testing", "測試中"),
                OperationalStatus.LowerLayerDown => t("Lower layer down", "底層已斷線"),
                _ => t("Unknown", "不詳")
            };
            List<string> lines = [adapter.Description];
            try
            {
                var props = adapter.GetIPProperties();
                void Addresses(string label, IEnumerable<string> entries)
                {
                    var values = entries.Distinct().ToArray();
                    lines.Add(label + " · " + (values.Length > 0 ? string.Join(", ", values) : t("None reported", "未有資料")));
                }
                Addresses(t("Gateway", "閘道"), props.GatewayAddresses.Select(g => g.Address.ToString()));
                Addresses("DNS", props.DnsAddresses.Select(a => a.ToString()));
                if (props.DhcpServerAddresses.Count > 0)
                    Addresses("DHCP", props.DhcpServerAddresses.Select(a => a.ToString()));
                foreach (var ip in props.UnicastAddresses)
                {
                    var family = ip.Address.AddressFamily == AddressFamily.InterNetwork ? "IPv4" : "IPv6";
                    string source = ip.PrefixOrigin switch
                    {
                        PrefixOrigin.Manual => t("Manual", "手動"),
                        PrefixOrigin.Dhcp => "DHCP",
                        PrefixOrigin.RouterAdvertisement => t("Router advertisement", "路由器通告"),
                        _ => t("Other", "其他")
                    };
                    lines.Add($"{family} · {ip.Address}/{ip.PrefixLength} · {source}");
                }
                if (adapter.Supports(NetworkInterfaceComponent.IPv4) && props.GetIPv4Properties() is { } v4)
                    lines.Add($"IPv4 MTU · {v4.Mtu}");
            }
            catch (NetworkInformationException) { lines.Add(t("IP details unavailable", "未能讀取 IP 資料")); }

            try
            {
                var counters = adapter.GetIPStatistics();
                lines.Add(t($"Received {counters.BytesReceived:N0} bytes", $"已接收 {counters.BytesReceived:N0} 位元組"));
                lines.Add(t($"Sent {counters.BytesSent:N0} bytes", $"已傳送 {counters.BytesSent:N0} 位元組"));
                lines.Add(t("Interface totals can reset when the device restarts.",
                    "裝置重新啟動時，介面統計數字可能會重設。"));
            }
            catch (NetworkInformationException) { lines.Add(t("Counters unavailable", "未能讀取統計數字")); }
            items.Add(new(adapter.Name, state, string.Join("\n", lines)));
        }
        return items;
    }

    private static bool Matches(Kind type, string page) => page switch
    {
        "network-wifi" or "wifi-properties" => type == Kind.Wireless80211,
        "network-ethernet" or "ethernet-addresses" => type is Kind.Ethernet or Kind.GigabitEthernet or
            Kind.Ethernet3Megabit or Kind.FastEthernetFx or Kind.FastEthernetT,
        "network-cellular" => type is Kind.Wman or Kind.Wwanpp or Kind.Wwanpp2,
        "network-dialup" => type is Kind.Ppp or Kind.Slip,
        _ => type != Kind.Loopback
    };
}
