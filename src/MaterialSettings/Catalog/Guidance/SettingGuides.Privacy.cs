using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddPrivacyGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("windowsdefender", new(
            "Find the protection area behind a security notice",
            "搵保安通知屬於邊個防護範圍",
            "Compare the protection area names, then use the matching link to view its details in Windows Security.",
            "比較各防護範圍名稱，再用對應連結去 Windows 安全性睇詳情。",
            "A separate security provider can change which controls Windows exposes.",
            "獨立保安供應程式可能影響 Windows 顯示咩控制。"));
        guides.Add("privacy-antivirus", new(
            "Review the current antivirus provider and alerts",
            "睇目前防毒供應程式同警示",
            "Follow Virus & threat protection and read the provider or current alert summary before choosing an action.",
            "跟病毒與威脅防護連結，先睇供應程式同目前警示摘要，再決定下一步。",
            "An organization may manage the remedy for alerts on a work device.",
            "工作裝置嘅警示可能要由機構處理。"));
        guides.Add("privacy-firewall", new(
            "Identify the firewall profile reported for the connection",
            "查連線報告用緊邊個防火牆設定檔",
            "Open the firewall protection area and inspect the active profile's reported state.",
            "開防火牆防護範圍，睇使用中設定檔嘅狀態。",
            "Profile names describe network classification, which is separate from internet reachability.",
            "設定檔名稱代表網絡分類，同上唔上到網係兩回事。"));
        guides.Add("findmydevice", new(
            "Check if a PC can be located after it goes missing",
            "查電腦失蹤時有冇機會搵返",
            "Read the Find my device status and any requirement shown on the page.",
            "睇尋找我的裝置狀態同頁面顯示嘅要求。",
            "Availability depends on device configuration and the Microsoft account in use.",
            "可用與否視乎裝置設定同使用中嘅 Microsoft 帳戶。"));
        guides.Add("deviceencryption", new(
            "Read the device encryption status before getting support",
            "求助前睇裝置加密狀態",
            "Record the encryption status and note any Windows eligibility or management message.",
            "記低加密狀態，再留意 Windows 合資格或管理訊息。",
            "Recovery information is sensitive. Keep it out of support images and ordinary messages.",
            "復原資料屬敏感內容，唔好放落求助圖片或者一般訊息。"));
        guides.Add("privacy-general", new(
            "Review which Windows personalization permissions are active",
            "查開咗邊啲 Windows 個人化權限",
            "Read current recommendation and general privacy switches individually so their separate effects are clear.",
            "逐項睇建議同一般私隱開關，分清各自影響。",
            "Microsoft account privacy and individual application choices can be managed elsewhere.",
            "Microsoft 帳戶私隱同個別程式選項可以喺其他地方管理。"));
        guides.Add("privacy-speech", new(
            "Check whether online recognition is in use",
            "查有冇用線上語音辨識",
            "Inspect the online speech setting and distinguish it from the microphone permission page.",
            "睇線上語音設定，分清同咪高峰權限頁唔同。",
            "Changing online recognition can affect features that depend on its service.",
            "變更線上辨識會影響依賴該服務嘅功能。"));
        guides.Add("privacy-speechtyping", new(
            "Review personalization that learns from writing",
            "查依靠輸入習慣作個人化嘅選項",
            "Read the inking and typing personalization choice and distinguish it from spell-check settings.",
            "睇筆跡與輸入個人化，再分清同拼字檢查設定。",
            "Applications and input methods can maintain separate dictionaries.",
            "程式同輸入法可以各自保留獨立字典。"));
        guides.Add("privacy-feedback", new(
            "Distinguish required diagnostics from optional sharing",
            "分清必要診斷同選擇性分享",
            "Expand the diagnostic data sections, check the optional data status and read the feedback frequency separately.",
            "展開診斷資料部分，查選擇性資料狀態，再分開睇意見反映頻率。",
            "A managed device can enforce some diagnostic choices.",
            "受管理裝置可以強制某啲診斷選擇。"));
        guides.Add("privacy-activityhistory", new(
            "See whether Windows is recording activity on this device",
            "查 Windows 有冇喺本機記錄活動",
            "Read the current device activity-history choice and any explanation Windows shows for it.",
            "睇目前裝置活動記錄設定同 Windows 提供嘅說明。",
            "Application history and browser history are managed separately.",
            "程式記錄同瀏覽器記錄係分開管理嘅。"));
        guides.Add("search-permissions", new(
            "Find why a search includes online account content",
            "查搜尋點解包括網上帳戶內容",
            "Compare the cloud content switches for personal and work or school accounts.",
            "比較個人帳戶同公司或學校帳戶嘅雲端內容開關。",
            "Disabling cloud content for one account does not remove the local file index.",
            "關閉一個帳戶嘅雲端內容唔會移除本機索引。"));
        guides.Add("search", new(
            "Diagnose missing file results",
            "查搜尋點解搵唔到某啲檔案",
            "Read the indexing status and scope in Searching Windows, then check whether the expected folder is included.",
            "喺搜尋 Windows 睇索引狀態同範圍，再查預期嘅資料夾包唔包括。",
            "An index may need time to catch up after its coverage changes.",
            "改咗索引範圍之後，可能要等一陣先更新齊。"));
        guides.Add("search-index-exclusions", new(
            "Check if excluding a folder explains a missing result",
            "查資料夾被排除會唔會係搵唔到嘅原因",
            "Compare the listed exclusions with the missing file's full folder path.",
            "拎搵唔到嘅檔案嘅完整資料夾路徑，同排除清單對一對。",
            "Excluded means omitted from indexing and does not delete any files.",
            "排除即係唔做索引，唔會刪除檔案。"));
        guides.Add("privacy-location", new(
            "Identify whether an app can request device location",
            "查程式可唔可以攞裝置位置",
            "Read the main location switch, then look for the named app and any recent location activity shown.",
            "先睇位置總開關，再搵指定程式同有顯示嘅近期位置使用。",
            "Desktop applications can be handled differently from apps with individual controls.",
            "桌面程式嘅處理方式可能同有獨立開關嘅程式唔同。"));
        guides.Add("privacy-webcam", new(
            "Trace why a meeting app cannot access the camera",
            "追查會議程式用唔到攝影機嘅原因",
            "Check device access and then application access before choosing a camera inside the meeting app.",
            "先查裝置存取同程式存取，再喺會議程式揀攝影機。",
            "A closed physical shutter blocks the picture independently of Windows settings.",
            "攝影機實體遮蓋閂咗就會擋畫面，唔關 Windows 設定。"));
        guides.Add("privacy-microphone", new(
            "Distinguish a permissions issue from a muted microphone",
            "分清存取權定咪高峰靜音",
            "Check the microphone access state and the applicable app section, then compare the physical mute indicator.",
            "查咪高峰存取狀態同相關程式部分，再同實體靜音指示對照。",
            "A browser can also require permission for a specific site.",
            "瀏覽器可能仲要為指定網站批權限。"));
        guides.Add("privacy-voiceactivation", new(
            "Check which apps may listen for a wake phrase",
            "查邊啲程式可以聽啟用詞",
            "Read the main voice activation option and the application entries shown underneath it.",
            "睇語音啟用總選項，再睇下面顯示嘅應用程式。",
            "A wake-phrase permission is separate from ordinary microphone access.",
            "啟用詞權限同一般咪高峰存取權係分開嘅。"));
        guides.Add("privacy-notifications", new(
            "Find an app that can read notification data",
            "查邊個程式可以讀通知資料",
            "Look for the relevant app in the notification access list and read its permission state.",
            "喺通知存取清單搵相關程式，再睇佢嘅權限。",
            "This permission is separate from the System setting for showing the app's own banners.",
            "呢個權限同系統控制程式自己彈橫額嘅設定唔同。"));
        guides.Add("privacy-accountinfo", new(
            "Check an app's access to account details",
            "查程式可唔可以讀帳戶資料",
            "Locate the named app in the account-information permission list if it appears.",
            "如果帳戶資料權限清單有列出指定程式，就睇返嗰項。",
            "This Windows choice does not control information already provided to an online service.",
            "呢個 Windows 選項控制唔到已經交畀網上服務嘅資料。"));
        guides.Add("privacy-contacts", new(
            "Check whether an app can read your address book",
            "查程式可唔可以讀通訊錄",
            "Compare the page-level permission with the specific application's contacts entry.",
            "對照頁面總權限同個別程式嘅聯絡人項目。",
            "Contacts stored by a web account can have separate sharing rules.",
            "網上帳戶儲存嘅聯絡人可以有獨立分享規則。"));
        guides.Add("privacy-calendar", new(
            "Identify an app with calendar access",
            "查邊個程式有日曆存取權",
            "Follow the Calendar access list to the relevant app and read its setting.",
            "喺日曆存取清單搵相關程式，再睇設定。",
            "A calendar provider's sync and sharing permissions are separate.",
            "日曆供應商嘅同步同分享權限係獨立嘅。"));
        guides.Add("privacy-phonecalls", new(
            "Check which applications can make calls",
            "查邊啲程式可以打電話",
            "Review the permission list and distinguish call access from call history access.",
            "睇權限清單，分開通話存取權同通話記錄存取權。",
            "An online calling tool can use its own account and service controls.",
            "網上通話工具可以用自己帳戶同服務嘅控制。"));
        guides.Add("privacy-callhistory", new(
            "Check who can access stored call records",
            "查邊啲程式可以睇已儲存嘅通話記錄",
            "Review the Call history app list before changing any app's individual permission.",
            "改任何程式權限前先睇通話記錄應用程式清單。",
            "Changing Windows access does not remove records stored by another service.",
            "改 Windows 存取權唔會移除其他服務儲存嘅記錄。"));
        guides.Add("privacy-email", new(
            "Check a program's Windows email permission",
            "查程式嘅 Windows 電郵權限",
            "Review the Email page and look for the installed application in the permission list.",
            "睇電郵私隱頁，再喺權限清單搵已安裝應用程式。",
            "Webmail and account-provider authorization can operate independently of this choice.",
            "網頁電郵同帳戶供應商授權可以獨立運作。"));
        guides.Add("privacy-tasks", new(
            "Check task access for a supported application",
            "查支援程式嘅工作存取權",
            "Look through the Tasks permission page for the app that manages your reminders.",
            "喺工作權限頁搵用嚟管理提醒嘅程式。",
            "Reminders managed entirely by a service can be subject to that service's permissions.",
            "全由網上服務管理嘅提醒可受嗰個服務嘅權限控制。"));
        guides.Add("privacy-messaging", new(
            "Review which apps may handle device messages",
            "查邊啲程式可以處理裝置訊息",
            "Read the Messaging permission and any per-app entries shown on the page.",
            "睇訊息權限同頁面顯示嘅各程式項目。",
            "An internet chat service does not necessarily use this Windows message interface.",
            "網上聊天服務未必用呢個 Windows 訊息介面。"));
        guides.Add("privacy-radios", new(
            "Find whether an application can control a radio",
            "查程式可唔可以控制無線電",
            "Inspect any per-app choices on the Radios access page and compare them with the affected app.",
            "睇無線電存取權頁有冇個別程式選項，再搵受影響嗰個。",
            "Permission to change a radio is separate from the radio's current on/off state.",
            "控制無線電嘅權限同無線電開關狀態係獨立嘅。"));
        guides.Add("privacy-customdevices", new(
            "Review access to devices outside ordinary pairing",
            "查一般配對以外嘅裝置存取",
            "Read the communication permissions shown for unpaired or supported external devices.",
            "睇系統為未配對或支援外置裝置顯示嘅通訊權限。",
            "This page is not a list of every item connected over Bluetooth.",
            "呢頁唔係所有藍牙連接裝置嘅清單。"));
        guides.Add("privacy-appdiagnostics", new(
            "Identify apps allowed to read other app diagnostics",
            "查邊啲程式可以讀其他程式嘅診斷資料",
            "Find the application in the diagnostics permission list and check the reported access state.",
            "喺診斷權限清單搵程式，再睇顯示嘅存取狀態。",
            "This permission is distinct from sending optional Windows diagnostic data to Microsoft.",
            "呢項權限同畀 Microsoft 選擇性 Windows 診斷資料唔同。"));
        guides.Add("privacy-automaticfiledownloads", new(
            "Identify what can trigger a cloud file download",
            "查咩會觸發雲端檔案下載",
            "Review whether Windows lists a blocked automatic file download and match it to the program involved.",
            "睇 Windows 有冇列出被阻止嘅自動檔案下載，再對返涉及嘅程式。",
            "Online-only files can use network data and local space when retrieved.",
            "只限線上嘅檔案下載嗰陣會用網絡數據同本機空間。"));
        guides.Add("privacy-documents", new(
            "Check an app that cannot see the Documents library",
            "查一個睇唔到文件庫嘅程式",
            "Compare Documents library access with the relevant app's entry where Windows lists it.",
            "對照文件庫存取權同 Windows 列出嘅相關程式項目。",
            "A file selected explicitly in a picker can be treated differently from broad library access.",
            "喺檔案選擇器逐個揀嘅檔案，同整個文件庫存取嘅待遇可能唔同。"));
        guides.Add("privacy-downloadsfolder", new(
            "Check whether a utility can read Downloads",
            "查工具讀唔讀到下載資料夾",
            "Look for the application in the Downloads folder permission view and read its current setting.",
            "喺下載資料夾權限頁搵應用程式，再睇目前設定。",
            "Downloads is separate from the Documents and Pictures libraries.",
            "下載資料夾同文件庫及圖片庫係分開嘅。"));
        guides.Add("privacy-musiclibrary", new(
            "Check access for a supported music player",
            "查支援音樂播放器嘅存取權",
            "Read the Music library switch and any listed access for the player.",
            "睇音樂媒體櫃總開關，同播放器如有列出嘅存取設定。",
            "A streamed library is managed by its service, separate from the local music library.",
            "串流音樂庫由供應服務管理，同本機音樂媒體櫃分開。"));
        guides.Add("privacy-pictures", new(
            "Check access for a photo-editor import",
            "查相片編輯器有冇權匯入圖片",
            "Read the Pictures access entry for the editor and compare it with its import view.",
            "睇相片編輯器嘅圖片存取權，再同程式匯入畫面比較。",
            "An external drive or cloud photo library can have different access rules.",
            "外置磁碟或者雲端相片庫可以有唔同存取規則。"));
        guides.Add("privacy-videos", new(
            "Find an app with access to the Videos library",
            "查邊個程式有影片庫存取權",
            "Check the Videos library list for the editor or player you want to inspect.",
            "喺影片庫清單搵想查嘅編輯器或者播放器。",
            "The setting does not describe permission to record new video through a camera.",
            "呢項設定唔代表有權用攝影機錄影。"));
        guides.Add("privacy-broadfilesystemaccess", new(
            "Recognize a request for wider file access",
            "辨認較廣泛嘅檔案存取要求",
            "Review the File system access list and identify whether a supported app has broad access enabled.",
            "睇檔案系統存取清單，查支援程式有冇開較廣泛嘅存取。",
            "Broad access can cover more folders than a library-specific permission.",
            "廣泛存取可以涵蓋多過指定媒體庫權限嘅資料夾。"));
        guides.Add("privacy-motion", new(
            "Check whether an app can use motion data",
            "查程式可唔可以用動作資料",
            "Read the Motion permission and note whether Windows reports any applicable app controls.",
            "睇動作資料權限，留意 Windows 有冇顯示適用嘅個別程式控制。",
            "Availability can depend on the sensors installed in the device.",
            "能唔能夠用要睇裝置裝咗咩感應器。"));
        guides.Add("privacy-eyetracker", new(
            "Check application permissions for an eye tracker",
            "查應用程式嘅眼球追蹤器權限",
            "When an eye tracker is recognized, inspect the shown access list for the affected application.",
            "Windows 認到追蹤器之後，喺顯示權限清單搵受影響程式。",
            "Permission will not substitute for device calibration or driver support.",
            "有權限都仍然要裝置校準同驅動支援。"));
        guides.Add("presence", new(
            "Check which apps can use presence sensing",
            "查邊啲程式可以用存在感應",
            "Review app access on the Presence sensing page when compatible sensors are available.",
            "有相容感應器嗰陣，喺存在感應頁睇應用程式存取。",
            "Presence sensing access and automatic screen or power behavior can have separate settings.",
            "存在感應存取同螢幕或電源自動行為可以有各自設定。"));
        guides.Add("privacy-graphicscaptureprogrammatic", new(
            "Check a supported app's screen access",
            "查支援程式嘅畫面存取權",
            "Review the capture access list for the screen recorder or sharing program.",
            "喺畫面擷取存取清單搵錄影或者分享程式。",
            "Some recording tools use other capture methods or their own agreement prompts.",
            "有啲錄影工具用其他擷取方法或者自己嘅同意提示。"));
        guides.Add("privacy-graphicscapturewithoutborder", new(
            "Understand when a capture indicator can be hidden",
            "了解畫面擷取提示幾時可以隱藏",
            "Review the borderless capture permission separately from the general screen capture permission.",
            "分開睇無邊框擷取權限同一般畫面擷取權限。",
            "A border can help you recognize shared content, so assess this permission per application.",
            "邊框可以幫你認出分享緊嘅內容，逐個程式衡量呢個權限。"));
    }
}
