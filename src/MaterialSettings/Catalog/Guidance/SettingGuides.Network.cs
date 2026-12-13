using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddNetworkGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("network-status", new(
            "Identify which connection is in use",
            "查而家用緊邊個連線",
            "Read the connection card and follow its properties link to check the interface name.",
            "睇連線卡，再跟內容連結查介面名。",
            "A successful local connection can exist without internet access.",
            "連到本地網絡唔代表上到網。"));
        guides.Add("network-wifi", new(
            "Find the current wireless network name",
            "查目前無線網絡名稱",
            "Look for the connected network in Wi-Fi and compare it with the expected network name.",
            "喺 Wi-Fi 睇已連接嘅網絡，同預期名稱對一對。",
            "Networks can have similar names. Check the exact spelling before connecting.",
            "網絡名可以好似，連線前睇清楚串法。"));
        guides.Add("network-wifisettings", new(
            "Recognize an old wireless profile",
            "識別舊無線網絡設定檔",
            "Find the exact SSID in Manage known networks and distinguish it from the network you currently use.",
            "喺管理已知網絡搵準確嘅 SSID，分清同而家用嗰個有冇唔同。",
            "Forgetting a network also removes the saved connection details.",
            "忘記網絡會同時移走已儲存嘅連線資料。"));
        guides.Add("wifi-properties", new(
            "Read the Wi-Fi connection details",
            "睇 Wi-Fi 連線資料",
            "Open the current wireless connection's Properties and look for link speed, IP and DNS entries.",
            "開目前無線連線嘅內容，搵連線速度、IP 同 DNS 項目。",
            "Link speed describes the local wireless link, not the speed to an internet service.",
            "連線速度形容本地無線連線，唔等於上網服務速度。"));
        guides.Add("network-ethernet", new(
            "Compare two wired connections",
            "比較兩個有線連線",
            "Match the Ethernet entry to the adapter or network currently in use, then read its connection properties.",
            "將乙太網絡項目對返用緊嘅介面卡或網絡，再睇連線內容。",
            "An unplugged adapter may still be listed without an active connection.",
            "拔咗線嘅介面卡可能仍然列出，但冇有效連線。"));
        guides.Add("ethernet-addresses", new(
            "Collect wired IP and DNS information for support",
            "整理有線 IP 同 DNS 資料方便求助",
            "Open the relevant Ethernet properties and record the assignment methods separately from their reported addresses.",
            "開對應嘅乙太網絡內容，分開記分配方法同顯示位址。",
            "On managed networks, confirm the configuration with your network owner before editing.",
            "受管理網絡如需改設定，先同網絡負責人確認。"));
        guides.Add("network-vpn", new(
            "Identify a work VPN profile",
            "認出工作用 VPN 設定檔",
            "Compare the profile names and read the connection status for the one your organization provided.",
            "比較設定檔名，再睇機構提供嗰個嘅連線狀態。",
            "A provider's own client can manage profiles outside this list.",
            "供應商嘅客戶端可能獨立管理設定檔。"));
        guides.Add("network-mobilehotspot", new(
            "Check what connection a hotspot would share",
            "查流動熱點會分享邊個連線",
            "Review Share my internet connection from and the sharing method before turning on a hotspot.",
            "開熱點前先睇分享來源同使用嘅分享方式。",
            "Clients can consume data from the underlying metered connection.",
            "連上嚟嘅裝置可以用晒原本計量連線嘅數據。"));
        guides.Add("network-airplanemode", new(
            "Understand which radios are currently active",
            "了解仲有邊種無線電開住",
            "Compare the main Airplane mode state with the individual Wi-Fi and Bluetooth states visible on the page.",
            "比較飛航模式總狀態，同頁面顯示嘅 Wi-Fi 同藍牙狀態。",
            "Wi-Fi or Bluetooth can be turned on independently on supported devices.",
            "支援嘅裝置可以獨立開返 Wi-Fi 或者藍牙。"));
        guides.Add("network-proxy", new(
            "Identify whether traffic uses a configured proxy",
            "查流量有冇用設定好嘅代理伺服器",
            "Read the automatic script and manual proxy sections separately and note which entry is active.",
            "分開睇自動指令碼同手動代理部分，再睇邊項啟用咗。",
            "A work or school network can require an approved proxy to reach internal services.",
            "公司或學校網絡可能要用核准嘅代理先入到內部服務。"));
        guides.Add("network-cellular", new(
            "Check which SIM is used for data",
            "查用邊張 SIM 上網",
            "Review the mobile operator and active SIM shown under Cellular.",
            "喺流動網絡睇營辦商同用緊邊張 SIM。",
            "Roaming and metered-data behavior depend on carrier plan and location.",
            "漫遊同數據收費要睇營辦商計劃同所在地。"));
        guides.Add("network-dialup", new(
            "Identify an existing dial-up profile",
            "搵現有嘅撥號設定檔",
            "Look for the provider name in the dial-up list and read the available connection state.",
            "喺撥號清單搵供應商名，再睇有冇顯示連線狀態。",
            "A modem and a suitable provider are separate requirements.",
            "要同時有數據機同合適供應商先用到。"));
        guides.Add("network-advancedsettings", new(
            "Find which network adapter is active",
            "查邊張網絡介面卡用緊",
            "Expand the adapter entry and compare the displayed interface name with connection properties.",
            "展開介面卡項目，將介面名同連線內容對照。",
            "Virtual adapters can appear alongside physical Ethernet and Wi-Fi hardware.",
            "虛擬介面卡可能同實體乙太網絡同 Wi-Fi 硬件一齊顯示。"));
        guides.Add("network-data-usage", new(
            "Identify where a metered allowance went",
            "查計量連線嘅數據用咗喺邊",
            "Open Data usage, choose the relevant network and compare the application totals for the reported period.",
            "開數據用量，揀相關網絡，再比較指定時段各程式用量。",
            "Windows measurements and the operator's bill may cover different periods.",
            "Windows 統計同營辦商帳單嘅時段可能唔同。"));
        guides.Add("network-sharing", new(
            "Check the current local sharing profile",
            "查目前本地分享設定檔",
            "Open Advanced sharing settings and read which controls are under Private, Public or All networks.",
            "開進階分享設定，睇各控制屬於私人、公用定所有網絡。",
            "Keep discovery and sharing scoped to the networks you explicitly trust.",
            "只喺明確信任嘅網絡使用探索同分享。"));
        guides.Add("network-hardware-properties", new(
            "Find a network adapter's hardware address",
            "搵網絡介面卡硬件位址",
            "Open Hardware and connection properties, locate the interface name and read that entry's physical address.",
            "開硬件與連線內容，搵介面名，再睇嗰項嘅實體位址。",
            "Wi-Fi can use randomized addresses, so the reported value can depend on the network.",
            "Wi-Fi 可以用隨機位址，顯示值可能因網絡而異。"));
    }
}
