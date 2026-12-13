using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddSystemGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("display", new(
            "Make a monitor easier to read",
            "令螢幕睇得舒服啲",
            "Select the screen diagram first, then try the recommended scale and resolution under Scale & layout.",
            "先揀圖示上嗰部螢幕，再睇縮放與版面配置推介嘅縮放比例同解像度。",
            "Each connected screen can have different supported values.",
            "唔同螢幕支援嘅數值可能唔同。"));
        guides.Add("nightlight", new(
            "Warm the screen at dusk",
            "黃昏時令畫面冇咁冷",
            "Adjust Strength while previewing the tint, then set a schedule that matches your evening.",
            "一邊睇色調一邊調強度，再設定配合夜間習慣嘅時段。",
            "Switch off temporarily before evaluating color-sensitive work.",
            "校對顏色嗰陣可以暫停夜間燈光。"));
        guides.Add("display-advanced", new(
            "Find a monitor's actual refresh rate",
            "查螢幕實際更新率",
            "Open Advanced display, pick the monitor and check its current refresh rate in Display information.",
            "開進階顯示，揀螢幕，再喺顯示器資料查目前更新率。",
            "Cable, resolution and monitor support determine which rates appear.",
            "線材、解像度同螢幕規格會影響可揀更新率。"));
        guides.Add("display-scale", new(
            "Make the interface larger on one screen",
            "放大其中一部螢幕嘅介面",
            "Select that screen and choose a Scale value under Scale & layout.",
            "先揀嗰部螢幕，再喺縮放與版面配置揀縮放比例。",
            "Some older programs need reopening before they draw at the new scale.",
            "有啲舊程式要重新開啟先會跟新比例。"));
        guides.Add("display-multiple", new(
            "Make the pointer cross monitors naturally",
            "令指標可以順住跨螢幕移動",
            "Use Identify to match the screen numbers to your desk, then drag the diagrams into the same arrangement.",
            "用識別對返螢幕號碼，再拖圖示排成同枱面擺位一樣。",
            "Windows must detect both screens before their layout can be edited.",
            "Windows 偵測到兩部螢幕先可以改排列。"));
        guides.Add("display-hdr", new(
            "Check which screen supports HDR",
            "查邊部螢幕支援 HDR",
            "Select the connected display, then open HDR and review its capabilities before adjusting anything.",
            "先揀連接咗嘅螢幕，再開 HDR 睇支援資料，之後先考慮調整。",
            "The screen, cable and graphics stack all affect availability.",
            "螢幕、線材同圖形驅動都會影響能唔能夠用。"));
        guides.Add("display-advancedgraphics", new(
            "Choose a graphics preference for a demanding program",
            "為高負荷程式揀圖形偏好",
            "Find the program in Graphics, open Options and compare the available GPU choices.",
            "喺圖形搵到程式，開選項比較可用嘅圖像處理器。",
            "The available choices depend on the device, and a running program may need to be reopened.",
            "可用選項視乎硬件，開緊嘅程式可能要重新開。"));
        guides.Add("display-advancedgraphics-default", new(
            "Identify available system-wide graphics options",
            "查全系統支援咩圖形選項",
            "Open Default graphics settings and inspect the options shown for the installed driver before testing an individual change.",
            "開預設圖形設定，先睇驅動提供咩選項，再逐項測試。",
            "Some options only appear for supported graphics hardware and drivers.",
            "有啲選項只會喺支援嘅硬件同驅動出現。"));
        guides.Add("sound", new(
            "Find why sound is coming from the wrong place",
            "搵點解聲音播錯裝置",
            "Check the selected Output device, then compare it with the speakers or headset you expect to hear.",
            "查目前揀咗邊部輸出裝置，同想用嘅喇叭或耳機對一對。",
            "A connected HDMI display can appear as a separate output.",
            "用 HDMI 接駁嘅螢幕可能會列做獨立輸出。"));
        guides.Add("apps-volume", new(
            "Balance a meeting and a music player",
            "平衡開會同播歌音量",
            "Run both programs so they show under Apps, then check each slider and output selection in Volume mixer.",
            "開著兩個程式等佢哋出現喺應用程式清單，再逐個睇音量同輸出裝置。",
            "A program may only appear while it has an active audio session.",
            "程式可能要開緊音訊先會出現。"));
        guides.Add("sound-devices", new(
            "Identify whether Windows sees a headset",
            "查 Windows 有冇見到耳機",
            "Compare device names under Output and Input, then open the matching entry for properties.",
            "比較輸出同輸入嘅裝置名，再開啱嗰項睇內容。",
            "A USB headset may expose separate playback and recording devices.",
            "USB 耳機可能有分開嘅播放同錄音項目。"));
        guides.Add("sound-defaultinputproperties", new(
            "Check microphone signal before a call",
            "開會前查咪高峰訊號",
            "Use the microphone test on the properties page and speak at a normal level while watching the input reading.",
            "喺裝置內容用咪高峰測試，用平時聲量講嘢，再睇輸入讀數。",
            "A successful input test does not establish permission for every conferencing program.",
            "錄音測試有聲，唔代表每個視像會議程式都有權用咪。"));
        guides.Add("sound-defaultoutputproperties", new(
            "Compare speakers after changing audio hardware",
            "換音響後比較喇叭輸出",
            "Confirm the device name, then use the available test control at a comfortable volume.",
            "確認裝置名，再用舒服嘅音量試裝置測試。",
            "Available format and channel controls depend on the output driver.",
            "有咩格式同聲道控制要睇輸出驅動。"));
        guides.Add("notifications", new(
            "Quiet one noisy application",
            "收細某個程式嘅通知",
            "Find the sender under app notifications, then review its banner and notification-center options.",
            "喺應用程式通知搵發送者，再睇橫額同通知中心選項。",
            "Turning off banners can still leave notifications in the center if that option remains enabled.",
            "熄咗橫額之後，如果通知中心選項開住，仲可以喺入面睇。"));
        guides.Add("notifications-dnd", new(
            "Keep banners from interrupting presentations",
            "簡報嗰陣唔畀通知橫額打擾",
            "In Notifications, expand the automatic rules under Do not disturb and review the display-duplication rule.",
            "喺通知設定展開請勿打擾嘅自動規則，睇複製畫面嗰項。",
            "A priority exception can still produce an alert.",
            "有優先例外嘅話仍然可能會彈提示。"));
        guides.Add("notifications-priority", new(
            "Keep important reminders visible in quiet time",
            "靜音時段保留重要提醒",
            "From Notifications, open priority notifications and review the calls, reminders and apps in the allowed list.",
            "喺通知設定開優先通知，逐項睇准入嘅來電、提醒同程式。",
            "A broad allow list reduces how much Do not disturb filters.",
            "例外清單太闊，請勿打擾就會少咗過濾。"));
        guides.Add("focus-session", new(
            "Give a task an uninterrupted work block",
            "留一段時間專心做嘢",
            "In Notifications, follow the Focus link where shown and review session duration before starting.",
            "喺通知有專注連結嗰陣開入去，開始之前先睇時長。",
            "A focus session can also affect taskbar notifications while it is active.",
            "專注時段期間，工作列通知可能都會受影響。"));
        guides.Add("powersleep", new(
            "Check why a laptop sleeps too soon",
            "查手提電腦點解太快瞓著",
            "Compare the inactivity rows for battery and plugged-in use before changing a timeout.",
            "改逾時前先比較用電池同插住電嗰兩組閒置設定。",
            "A desktop generally has no battery-specific rows.",
            "座枱機通常冇電池專用項目。"));
        guides.Add("power-timeouts", new(
            "Distinguish screen-off from sleep",
            "分清楚熄畫面同睡眠",
            "Expand the screen and sleep timers, then identify which row describes the behavior you observed.",
            "展開螢幕同睡眠計時，睇邊行對應實際發生嘅行為。",
            "An unlit display can still leave the computer running.",
            "畫面熄咗，電腦未必已經瞓著。"));
        guides.Add("power-saver", new(
            "Plan for a longer stretch away from power",
            "安排長啲時間唔插電",
            "Expand Energy saver in the power page and inspect the trigger and screen-brightness options shown.",
            "喺電源頁展開節能模式，睇觸發條件同顯示咗嘅螢幕亮度選項。",
            "The name and available controls vary by Windows release and power capabilities.",
            "名稱同控制項會因 Windows 版本同電源硬件而變。"));
        guides.Add("batterysaver-usagedetails", new(
            "Find an application draining a battery",
            "搵邊個程式食電",
            "Compare usage intervals and distinguish foreground from background activity where the view shows both.",
            "比較唔同時段；畫面有分嘅話，留意前景同背景用量。",
            "A short interval can overemphasize one brief activity.",
            "時段太短可能放大一次短暫活動嘅影響。"));
        guides.Add("energyrecommendations", new(
            "Review one electricity-saving suggestion",
            "逐項睇慳電建議",
            "Read the proposed change and its current status, then evaluate the recommendation individually.",
            "睇建議改乜同目前狀態，逐項衡量啱唔啱用。",
            "Power-saving settings can shift brightness or suspend timing during work.",
            "慳電設定可能會改工作期間嘅亮度或睡眠時間。"));
        guides.Add("storagesense", new(
            "Diagnose what is filling the system drive",
            "查系統磁碟點解咁滿",
            "Wait for the category totals to settle, then open the largest relevant category for detail.",
            "等分類用量計完，再開最佔位而同你有關嗰類睇詳情。",
            "Reserved space and temporary data can make category totals change.",
            "保留空間同暫存資料會令分類數字變動。"));
        guides.Add("storagepolicies", new(
            "See what automatic disk maintenance would cover",
            "查自動磁碟維護會處理啲乜",
            "Review Storage Sense's schedule and retention rows and check whether Downloads is included.",
            "睇儲存空間感知嘅排程同保留設定，查埋下載資料夾有冇包括。",
            "Including Downloads can remove files you intended to keep.",
            "將下載資料夾納入之後，可能會移走想保留嘅檔案。"));
        guides.Add("storage-temporary-files", new(
            "Estimate potential savings before removing files",
            "刪檔案前估算慳到幾多空間",
            "From Storage, open Temporary files and inspect the categories, sizes and descriptions before selecting anything.",
            "喺儲存空間開暫存檔案，揀之前逐項睇分類、大小同描述。",
            "Downloads and previous installation files have different consequences from a cache.",
            "下載同之前嘅安裝檔，同一般快取係唔同嘢。"));
        guides.Add("storagerecommendations", new(
            "Review optional ways to recover disk space",
            "睇可選嘅騰空間方法",
            "Expand the recommendation groups and read the item names and estimated space before taking action.",
            "展開各組建議，先睇項目名同估算空間，再考慮行動。",
            "A recommendation is based on observed use and cannot judge personal importance.",
            "建議睇使用情況，唔知道個檔案對你有幾重要。"));
        guides.Add("disksandvolumes", new(
            "Match a drive letter to its physical disk",
            "將磁碟機代號對返實體磁碟",
            "Expand the disk and open the relevant volume's Properties to check its letter and capacity.",
            "展開磁碟，再開對應磁碟區嘅內容睇代號同容量。",
            "The displayed properties do not establish that a volume is safe to delete or reformat.",
            "見到磁碟區資料，唔代表可以安全刪除或者格式化。"));
        guides.Add("savelocations", new(
            "Find where new documents go by default",
            "查新文件預設儲存位置",
            "Locate the row for new documents and compare the selected drive with other content types.",
            "搵新文件嗰行，比較揀咗嘅磁碟機同其他內容類型。",
            "This Windows default does not move existing files or override every program's save setting.",
            "Windows 預設值唔會搬現有檔案，亦唔會蓋過所有程式嘅儲存設定。"));
        guides.Add("storage-pools", new(
            "Inventory existing Storage Spaces pools",
            "盤點現有嘅儲存空間集區",
            "From Storage, open Advanced storage settings, choose Storage Spaces and inspect any listed pool and drives.",
            "喺儲存空間開進階儲存設定，揀儲存空間集區，再睇列出嘅集區同磁碟機。",
            "Drive membership is useful for identification and does not decide whether removal is safe.",
            "成員資料有助認磁碟，唔代表移除係安全嘅。"));
        guides.Add("nearby-sharing", new(
            "Limit who can share files with this PC",
            "限制邊啲裝置可以同呢部電腦分享",
            "From System, choose Nearby sharing and compare the discovery choices and received-file folder.",
            "喺系統揀鄰近分享，比較裝置搜尋範圍同接收檔案資料夾。",
            "Everyone nearby makes discovery broader than My devices only.",
            "所有附近人士會比只限我嘅裝置睇到更大範圍。"));
        guides.Add("multitasking", new(
            "Make window switching more predictable",
            "令切換視窗更順手",
            "Compare the choices for Snap windows, desktop visibility and what the task switcher includes.",
            "比較貼齊視窗、桌面可見範圍同工作切換畫面內容。",
            "Changing switcher contents does not close the windows it hides.",
            "切換畫面唔顯示嗰啲視窗，唔代表視窗關咗。"));
        guides.Add("multitasking-snap", new(
            "Choose when Windows suggests window layouts",
            "揀 Windows 幾時建議視窗排列",
            "Expand Snap windows and inspect the suggestion options separately from the main switch.",
            "展開貼齊視窗，逐項睇建議選項，唔使郁總開關。",
            "Suggestions can depend on where you hover or drag a window.",
            "建議出唔出現可能視乎滑鼠停留位置或者拖視窗去邊。"));
        guides.Add("multitasking-desktops", new(
            "Keep taskbar contents tied to one workspace",
            "令工作列只顯示目前桌面內容",
            "Expand Desktops and look for the independent settings for taskbar and Alt+Tab windows.",
            "展開桌面，分開睇工作列同 Alt+Tab 視窗嘅選項。",
            "Showing one desktop at a time does not end programs on another desktop.",
            "只顯示目前桌面，唔會結束其他桌面嘅程式。"));
        guides.Add("clipboard", new(
            "See whether copied items are kept or synced",
            "查剪貼內容有冇保留或同步",
            "Compare the Clipboard history setting with the sync controls on the page and review which are active.",
            "喺頁面比較剪貼簿記錄同同步選項，睇目前開咗邊啲。",
            "Copied sensitive content can remain accessible beyond the original paste.",
            "敏感剪貼內容有可能喺貼上之後仍然可以存取。"));
        guides.Add("project", new(
            "Check whether this PC can receive a wireless display",
            "查呢部電腦可唔可以接收無線投影",
            "Read the projecting status and see whether Windows shows Wireless Display as a required optional feature.",
            "睇投影狀態，留意 Windows 有冇話要先裝無線顯示選用功能。",
            "The receiving feature and compatible hardware are separate requirements.",
            "接收功能同相容硬件係兩個獨立條件。"));
        guides.Add("remotedesktop", new(
            "Check whether a machine can host Remote Desktop",
            "查電腦可唔可以做遠端桌面主機",
            "Use the status page to review edition support and the displayed PC name if available.",
            "用狀態頁睇版本支援情況，同埋有顯示嘅話睇電腦名稱。",
            "A client can open remote sessions even on editions that cannot receive them.",
            "就算嗰個版本唔接受連入，仍然可以用客戶端連去其他電腦。"));
        guides.Add("activation", new(
            "Collect activation details for support",
            "整理啟用資料方便求助",
            "Read the edition and expand Activation state before recording the visible message.",
            "先睇 Windows 版本，展開啟用狀態，再記低畫面顯示嘅訊息。",
            "Share the status message without sharing a product key.",
            "可以分享狀態訊息，唔好分享產品金鑰。"));
        guides.Add("troubleshoot", new(
            "Find an appropriate diagnostic",
            "搵啱嘅診斷方式",
            "Read the recommendation state or choose Other troubleshooters to compare the available topics.",
            "睇建議狀態，或者揀其他疑難排解工具比較可用主題。",
            "A diagnostic can offer changes afterwards, so read what it proposes before applying.",
            "診斷完成可能會建議改動，套用前先睇清楚。"));
        guides.Add("troubleshoot-other", new(
            "Locate a diagnostic for one device",
            "搵某款裝置嘅疑難排解",
            "In Troubleshoot, choose Other troubleshooters and match the entry to the affected function, such as audio or printing.",
            "喺疑難排解揀其他疑難排解工具，再按出事嘅功能揀，例如音效或者列印。",
            "The available tools and whether they open Get Help depend on Windows version.",
            "工具同會唔會開取得說明，要睇 Windows 版本。"));
        guides.Add("recovery", new(
            "Compare the available ways to repair Windows",
            "比較可用嘅 Windows 修復方式",
            "Read the Recovery options and distinguish repair, return to an earlier build and startup tools.",
            "睇復原選項，分清修復、返上一個組建同啟動工具。",
            "Some recovery choices can replace files or settings. Review backup coverage before selecting one.",
            "部分復原方式會取代檔案或者設定，選擇之前先確認備份範圍。"));
        guides.Add("recovery-advanced-startup", new(
            "Prepare for an advanced startup session",
            "為進階啟動做準備",
            "Find Advanced startup under Recovery and check the explanation before leaving the current session.",
            "喺復原搵進階啟動，離開目前使用階段前先睇說明。",
            "Save work first and ensure you can reach the device's recovery information if necessary.",
            "先儲存工作，同埋確認有需要時攞得到裝置嘅復原資料。"));
        guides.Add("recovery-go-back", new(
            "Check whether a recent Windows upgrade can be reversed",
            "查最近一次 Windows 升級可唔可以復原",
            "Read the Go back row under Recovery and note its description and availability.",
            "喺復原睇返回上一個版本嗰行，留意描述同可唔可以用。",
            "Availability is limited after an upgrade, and applications added afterwards can be affected.",
            "升級後可用時間有限，後來新增嘅程式亦可能受影響。"));
        guides.Add("developers", new(
            "Read the current development configuration",
            "睇目前嘅開發設定",
            "Locate the relevant development option and read the current value and any management notice.",
            "搵相關嘅開發選項，睇目前設定值同有冇機構管理通知。",
            "Treat enabled development services as a managed change on a shared or work device.",
            "喺共用或者工作機開發服務涉及管理設定，要跟機構安排。"));
        guides.Add("optionalfeatures", new(
            "Check if an optional capability is already present",
            "查選用功能有冇裝好",
            "Search the installed Optional features list before using View features to see what is available.",
            "先喺已安裝選用功能清單搵，之後先用檢視功能睇仲有咩可用。",
            "Available items vary by Windows version, edition and organization policy.",
            "可用項目視乎 Windows 版本、版本類型同機構規定。"));
        guides.Add("optional-features-history", new(
            "Find when an optional feature changed",
            "查選用功能幾時有變",
            "From Optional features, open the history view and match the component name with the displayed date and outcome.",
            "喺選用功能開記錄，對返元件名，再睇顯示嘅日期同結果。",
            "Feature history is separate from installed Windows quality updates.",
            "選用功能記錄同 Windows 品質更新記錄係分開嘅。"));
        guides.Add("about", new(
            "Collect hardware and Windows specifications",
            "整理硬件同 Windows 規格",
            "Use Device specifications for processor and memory and Windows specifications for edition, version and build.",
            "喺裝置規格睇處理器同記憶體，喺 Windows 規格睇版本類型、版本號同組建。",
            "Review copied details before sharing because the page can include device identifiers.",
            "頁面可能有裝置識別資料，分享之前先睇清楚複製咗乜。"));
    }
}
