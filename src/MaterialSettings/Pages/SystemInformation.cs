using System.Globalization;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Windows.Media;
using MaterialSettings.Platform;
using static MaterialSettings.Presentation.Elements;

namespace MaterialSettings;

public partial class MainWindow
{
    private FrameworkElement Fact(string title, string? value)
    {
        var label = Text(title,14,"Secondary");
        var info = Text(string.IsNullOrWhiteSpace(value)?T("Unavailable","未能讀取"):value,14,"Ink",true);
        info.TextWrapping = TextWrapping.Wrap;
        info.MaxWidth = _narrow?double.PositiveInfinity:360;
        return Pair(label,info,_narrow).Space(18,12,18,12);
    }

    private void AddData(string page)
    {
        switch (page)
        {
            case "about": AboutDevice();break;
            case "storagesense": case "disksandvolumes": case "savelocations": StorageList();break;
            case "network-status": case "network-advancedsettings":case "network-hardware-properties":
            case "network-ethernet":case "ethernet-addresses":case "wifi-properties":case "network-wifi": case "network-data-usage":
                NetworkDetails(page);break;
            case "yourinfo":AccountSummary();break;
            case "powersleep":case "batterysaver-usagedetails":BatteryFacts();break;
            case "regionformatting": ShowRegionFormats();break;
            case "dateandtime":case "date-time-zone":case "regionlanguage":ClockSummary();break;
            case "appsfeatures":InstalledApps(false);SoftwareInventory(false);break;
            case "installed-app-options":case "installed-app-background":SoftwareInventory(false);break;
            case "startupapps":InstalledApps(true);break;
            case "defaultapps":case "defaultapps-file-types":case "defaultapps-link-types":DefaultAssociations();break;
            case "windowsupdate":UpdateSummary();break;
            case "windowsupdate-history":SoftwareInventory(true);break;
            case "gaming-gamemode":case "gaming-gamedvr":GamingSummary();break;
            case "easeofaccess-display":Add(TextScalePreview());break;
            case "easeofaccess-visualeffects":Add(Fact(T("High contrast","高對比"),OnOff(SystemParameters.HighContrast)));break;
            case "privacy-webcam":case "privacy-microphone":case "privacy-location":case "privacy-contacts":
            case "privacy-notifications":case "privacy-accountinfo":case "privacy-calendar":case "privacy-phonecalls":
            case "privacy-documents":case "privacy-musiclibrary":case "privacy-videos":case "privacy-pictures":
            case "privacy-downloadsfolder":case "privacy-broadfilesystemaccess": PrivacySummary(page);break;
        }
    }

    private string OnOff(bool value) => value ? T("On","開啟") : T("Off","關閉");

    private void AboutDevice()
    {
        const string key=DeviceFacts.VersionKey;
        var os=Environment.OSVersion.Version;
        var memory=new MemoryStatus { Length=(uint)Marshal.SizeOf<MemoryStatus>() };
        bool memoryAvailable=GlobalMemoryStatusEx(ref memory);
        Add(SectionLabel(T("Device specifications","裝置規格")));
        var facts=new List<FrameworkElement>();
        if(!Private)
        {
            facts.Add(Fact(T("Device name","裝置名稱"),Environment.MachineName));
            facts.Add(Fact(T("Processor","處理器"),DeviceFacts.Value(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0","ProcessorNameString")));
        }
        facts.Add(Fact(T("Logical processors","邏輯處理器"),Environment.ProcessorCount.ToString()));
        if(memoryAvailable) facts.Add(Fact(T("Usable memory","可用記憶體總量"),DeviceFacts.Size((long)memory.TotalPhysical)));
        facts.Add(Fact(T("System type","系統類型"),RuntimeInformation.OSArchitecture.ToString()));
        facts.Add(Fact(T("Pen and touch","手寫筆同觸控"),GetSystemMetrics(95) > 0 ? T("Touch supported","支援觸控") : T("No touch points reported","未有觸控點資料")));
        Add(Group(facts));
        Add(SectionLabel(T("Windows specifications","Windows 規格")));
        string build=os.Build + "." + (DeviceFacts.Value(key,"UBR")??os.Revision.ToString());
        Add(Group([Fact(T("Edition","版本"),DeviceFacts.Edition),Fact(T("OS build","作業系統組建"),build),
            Fact(T("Architecture","架構"), RuntimeInformation.OSArchitecture.ToString())]));
        var copy = Button(T("Copy specifications","複製規格"),()=>
        {
            try { Clipboard.SetText($"{DeviceFacts.Edition}\n{build}\n{RuntimeInformation.OSArchitecture}\n{Environment.ProcessorCount} logical processors");
                Notify(T("Copied without personal identifiers.","已複製，唔包括個人識別資料。")); }
            catch (COMException) { Notify(T("Clipboard unavailable. Try again.","剪貼簿暫時用唔到。請再試。")); }
        }).Space(0,0,0,12);
        copy.HorizontalAlignment=HorizontalAlignment.Left; Add(copy);
    }

    private void StorageList()
    {
        foreach(var drive in DriveInfo.GetDrives().Where(d=>d.DriveType==DriveType.Fixed))
        {
            try
            {
                if(!drive.IsReady)continue;
                long total=drive.TotalSize,free=drive.TotalFreeSpace;
                var name=Private?T("Fixed drive","固定磁碟"):drive.Name;
                Add(Card(Stack(Columns(Text(name,16,"Ink",true),Text(drive.DriveFormat,13,"Secondary")),
                    Meter(total-free,total).Space(0,13,0,6), Sub(T($"{DeviceFacts.Size(total-free)} used  ·  {DeviceFacts.Size(free)} free  ·  {DeviceFacts.Size(total)} total",
                        $"已用 {DeviceFacts.Size(total-free)}  ·  可用 {DeviceFacts.Size(free)}  ·  合共 {DeviceFacts.Size(total)}")))));
            }
            catch (Exception ex) when(ex is UnauthorizedAccessException or IOException) { Add(Card(Text(T("Could not read this volume.","讀取唔到呢個磁碟區。")))); }
        }
    }

    private void NetworkDetails(string page)
    {
        var interfaces=DeviceFacts.Interfaces().Where(n=>page switch{
            "network-wifi" or "wifi-properties" => n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211,
            "network-ethernet" or "ethernet-addresses" => n.NetworkInterfaceType == NetworkInterfaceType.Ethernet,
            _ => true }).OrderByDescending(n=>n.OperationalStatus==OperationalStatus.Up).ToArray();
        if(interfaces.Length==0) Add(Card(Text(T("No matching network adapter was reported.","未有相符嘅網絡介面卡。"))));
        foreach(var adapter in interfaces)
        {
            var rows=new List<FrameworkElement> {
                Fact(Private ? adapter.NetworkInterfaceType.ToString() : adapter.Name,
                adapter.OperationalStatus==OperationalStatus.Up?T("Connected","已連接"):T("Not connected","未連接")) };
            try
            {
                if(adapter.OperationalStatus==OperationalStatus.Up)
                {
                    if(adapter.Speed>0)rows.Add(Fact(T("Link speed","連線速度"),$"{adapter.Speed/1_000_000d:0.##} Mbps"));
                    var totals=adapter.GetIPStatistics();
                    rows.Add(Fact(T("Received / sent since adapter start","介面卡啟用後接收／傳送"),
                        DeviceFacts.Size(totals.BytesReceived)+" / "+DeviceFacts.Size(totals.BytesSent)));
                    if(!Private)
                    {
                        var ip=adapter.GetIPProperties();
                        rows.Add(Fact(T("Addresses","地址"),string.Join(", ",ip.UnicastAddresses.Select(a=>a.Address))));
                        rows.Add(Fact(T("Gateway","閘道"),string.Join(", ",ip.GatewayAddresses.Select(a=>a.Address))));
                        rows.Add(Fact("DNS",string.Join(", ",ip.DnsAddresses)));
                    }
                }
            }
            catch(NetworkInformationException){rows.Add(Fact(T("Details","詳細資料"),null));}
            Add(Group(rows));
        }
    }

    private void AccountSummary()
    {
        var who=Private?T("Current user","目前使用者"):Environment.UserName;
        Add(Card(ActionRow("\uE77B",who,T("Manage your profile picture and account information in Windows.",
            "喺 Windows 管理個人相片同帳戶資料。"),()=>{if(_page=="yourinfo")Handoff(Current);else Navigate("yourinfo");},
            _page=="yourinfo"?"\uE8A7":"\uE76C"),0));
    }

    private void ClockSummary()
    {
        var culture=CultureInfo.CurrentCulture;
        Add(Group([Fact(T("Eastern time","北美東岸時間"),LocalTime.Format(LocalTime.Now)),
            Fact(T("Windows time zone","Windows 時區"), TimeZoneInfo.Local.DisplayName),
            Fact(T("Regional format","地區格式"),culture.DisplayName),
            Fact(T("System UI language","系統介面語言"),CultureInfo.InstalledUICulture.DisplayName)]));
    }

    private void BatteryFacts()
    {
        if(DeviceFacts.Battery(T) is { } s) Add(Group([Fact(T("Battery","電池"),s.Level),Fact(T("Power source","電源"),s.State)]));
        else Add(Card(Text(T("No battery reading is available for this PC.","呢部電腦冇電池讀數。"))));
    }

    private void UpdateSummary()
    {
        Add(Card(ActionRow("\uE895", DeviceFacts.Edition, T("Installed build","已安裝嘅組建") + " " + Environment.OSVersion.Version.Build +
            "  ·  " + T("Check for updates in Windows","喺 Windows 檢查更新"),()=>Handoff(DirectoryIndex.Resolve("windowsupdate")),"\uE8A7"),0));
    }

    private void ApplicationsSummary() => Add(StoragePreview());

    private void GamingSummary()
    {
        string Read(string path,string name) => DeviceFacts.Value(path,name) switch
        {
            "1"=>OnOff(true), "0"=>OnOff(false), _=>T("System default","系統預設")
        };
        Add(Group([Fact(T("Game Mode preference","遊戲模式偏好"), Read(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar","AutoGameModeEnabled")),
            Fact(T("Game recording preference","遊戲錄影偏好"),Read(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\GameDVR","AppCaptureEnabled"))]));
    }

    private void PrivacySummary(string? page = null)
    {
        if(page==null)
        {
            Add(Card(ActionRow("\uE72E",T("Windows Security","Windows 安全性"),
                T("Review protection and security providers.","檢查防護同保安提供者。"),()=>Navigate("windowsdefender")),0));
            return;
        }
        var capability=page switch
        {
            "privacy-webcam"=>"webcam", "privacy-microphone"=>"microphone","privacy-location"=>"location",
            "privacy-contacts"=>"contacts","privacy-calendar"=>"appointments","privacy-accountinfo"=>"userAccountInformation",
            "privacy-photos" or "privacy-pictures"=>"picturesLibrary","privacy-videos"=>"videosLibrary","privacy-musiclibrary"=>"musicLibrary",
            "privacy-documents"=>"documentsLibrary","privacy-downloadsfolder"=>"downloadsFolder","privacy-broadfilesystemaccess"=>"broadFileSystemAccess",
            "privacy-phonecalls"=>"phoneCall","privacy-notifications"=>"userNotificationListener",_=>null
        };
        if(capability==null)return;
        const string path=@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\";
        var setting=DeviceFacts.Value(path+capability,"Value");
        var state=setting switch {"Allow"=>T("Allow","允許"),"Deny"=>T("Block","封鎖"),"Prompt"=>T("Ask first","先詢問"),_=>T("No explicit value","未有指定值")};
        Add(Card(Stack(Text(T("Saved user preference","已儲存嘅使用者偏好"),15,"Ink",true), Text(state,22,"Accent",true).Space(0,6),
            Sub(T("Actual access can also depend on device policy and individual app permissions.",
                "實際存取權限亦會受裝置原則同個別程式權限影響。")))));
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatus
    {
        public uint Length,Load;
        public ulong TotalPhysical,AvailablePhysical,TotalPageFile,AvailablePageFile,TotalVirtual,AvailableVirtual,AvailableExtendedVirtual;
    }
    [DllImport("kernel32.dll",SetLastError=true)] private static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
    [DllImport("user32.dll")] private static extern int GetSystemMetrics(int index);
}
