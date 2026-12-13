using System.Management;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;
using Windows.Media.Devices;

namespace MaterialSettings.Devices;

internal static class DeviceInventory
{
    internal static async Task<List<DeviceItem>> Read(string page, Func<string,string,string> t)
    {
        if (page.StartsWith("network-", StringComparison.Ordinal) || page is "ethernet-addresses" or "wifi-properties")
            return NetworkInventory.Read(page, t);
        if (page.StartsWith("printers", StringComparison.Ordinal)) return PrinterInfo.Read(t);
        if (page is "usb" or "mobile-devices") return PlugAndPlay(page == "usb", t);
        if (page == "apps-volume") return await AudioMixer.Read(t);
        if (page == "sound-devices") return AudioEndpoints.Read(t);
        List<DeviceItem> items = [];
        if (page is "bluetooth" or "bluetooth-devices")
        {
            const string connected = "System.Devices.Aep.IsConnected";
            foreach (bool lowEnergy in new[] { false, true })
            {
                var query = lowEnergy ? BluetoothLEDevice.GetDeviceSelectorFromPairingState(true)
                    : BluetoothDevice.GetDeviceSelectorFromPairingState(true);
                var devices = await DeviceInformation.FindAllAsync(query, new[] { connected },
                    DeviceInformationKind.AssociationEndpoint);
                foreach (var device in devices)
                {
                    device.Properties.TryGetValue(connected, out var state);
                    items.Add(new(Name(device, t), state switch
                    {
                        true => t("Connected", "已連線"),
                        false => t("Disconnected", "未連線"),
                        _ => t("Connection unknown", "連線狀態不詳")
                    }, lowEnergy ? t("Paired via Bluetooth Low Energy", "已透過低功耗藍牙配對")
                        : t("Paired via Bluetooth Classic", "已透過傳統藍牙配對")));
                }
            }
        }
        else if (page == "camera")
        {
            foreach (var device in await DeviceInformation.FindAllAsync(DeviceClass.VideoCapture))
                items.Add(new(Name(device, t), Enabled(device, t), device.EnclosureLocation is { } location
                    ? location.Panel switch
                    {
                        Windows.Devices.Enumeration.Panel.Front => t("Front camera", "前置攝影機"),
                        Windows.Devices.Enumeration.Panel.Back => t("Rear camera", "後置攝影機"),
                        _ => t("Video device", "視訊裝置")
                    } : t("Position not reported", "未有提供位置資料")));
        }
        else
        {
            foreach (bool input in new[] { false, true })
            {
                if (page == "sound-defaultinputproperties" && !input ||
                    page == "sound-defaultoutputproperties" && input) continue;
                var kind = input ? DeviceClass.AudioCapture : DeviceClass.AudioRender;
                string Default(AudioDeviceRole role) => input ? MediaDevice.GetDefaultAudioCaptureId(role)
                    : MediaDevice.GetDefaultAudioRenderId(role);
                var main = Default(AudioDeviceRole.Default);
                var calls = Default(AudioDeviceRole.Communications);
                foreach (var device in await DeviceInformation.FindAllAsync(kind))
                {
                    bool primary = device.Id.Equals(main, StringComparison.OrdinalIgnoreCase);
                    if (!primary && page.StartsWith("sound-default", StringComparison.Ordinal)) continue;
                    var tags = new List<string> { input ? t("Input", "輸入") : t("Output", "輸出") };
                    if (primary) tags.Add(t("Default", "預設"));
                    if (device.Id.Equals(calls, StringComparison.OrdinalIgnoreCase))
                        tags.Add(t("Default for calls", "通話預設"));
                    items.Add(new(Name(device, t), string.Join(" · ", tags), Enabled(device, t)));
                }
            }
        }
        return items;
    }

    private static string Name(DeviceInformation d, Func<string,string,string> t) =>
        string.IsNullOrWhiteSpace(d.Name) ? t("Unnamed device", "未命名裝置") : d.Name;

    private static string Enabled(DeviceInformation d, Func<string,string,string> t) =>
        d.IsEnabled ? t("Interface enabled", "介面已啟用") : t("Interface disabled", "介面已停用");

    private static List<DeviceItem> PlugAndPlay(bool usb, Func<string,string,string> t)
    {
        List<DeviceItem> items = [];
        string filter = usb ? @"DeviceID LIKE 'USB\\%'" : "PNPClass = 'WPD'";
        using var search = new ManagementObjectSearcher(
            $"SELECT Name, Manufacturer, PNPClass, ConfigManagerErrorCode, Service FROM Win32_PnPEntity WHERE Present = TRUE AND {filter}");
        using var results = search.Get();
        foreach (ManagementObject device in results)
        using (device)
        {
            string name = device["Name"] as string ?? t("Unnamed device", "未命名裝置");
            string state = device["ConfigManagerErrorCode"] switch
            {
                0u => t("Working normally", "運作正常"),
                uint code => t($"Device Manager code {code}", $"裝置管理員代碼 {code}"),
                _ => t("Status unavailable", "未能讀取狀態")
            };
            var detail = $"{device["Manufacturer"]} · {device["PNPClass"]}";
            if (!usb)
            {
                detail += "\n" + ((device["Service"] as string)?.ToUpperInvariant() switch
                {
                    "WUDFWPDMTP" => t("Media Transfer Protocol driver", "媒體傳輸通訊協定驅動程式"),
                    "WUDFWPDFS" => t("Portable file system driver", "可攜式檔案系統驅動程式"),
                    _ => t("Windows Portable Devices interface", "Windows 可攜式裝置介面")
                });
                detail += "\n" + t("This is a local connection. Check phone linking separately in Windows Settings.",
                    "呢個係本機連線。請另外喺 Windows 設定確認手機連結狀態。");
            }
            items.Add(new(name, state, detail));
        }
        return items;
    }
}
