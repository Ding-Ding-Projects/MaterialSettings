using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public static partial class SettingGuides
{
    private static void AddAccountsGuides(Dictionary<string, PageGuide> guides)
    {
        guides.Add("yourinfo", new(
            "Identify what kind of account is signed in",
            "查目前登入嘅帳戶類型",
            "Read the account label and profile controls displayed under Your info.",
            "喺你的資料睇帳戶標籤同個人檔案控制。",
            "Avoid including your address or display name when sharing diagnostic images.",
            "分享診斷圖片時避免顯示電郵地址或顯示名。"));
        guides.Add("account-picture", new(
            "Find the photo used for the signed-in account",
            "搵目前帳戶用緊嘅頭像",
            "In Your info, find the account picture and review the offered browse or camera options.",
            "喺你的資料搵帳戶圖片，再睇可用嘅瀏覽或攝影機選項。",
            "An organization can control its users' display pictures separately.",
            "機構可以獨立管理用戶顯示圖片。"));
        guides.Add("emailandaccounts", new(
            "List identities offered to installed apps",
            "盤點畀已安裝程式用嘅帳戶",
            "Compare the entries for email, calendar and contacts with accounts used by other applications.",
            "比較電郵、日曆同聯絡人嘅項目，同其他程式用嘅帳戶。",
            "Seeing an account here does not reveal which data an individual app has synced.",
            "見到呢度有帳戶，唔代表知道某個程式同步咗啲乜。"));
        guides.Add("signinoptions", new(
            "Inventory available sign-in methods",
            "盤點可用嘅登入方式",
            "Read each method's status and availability text for your current device and account.",
            "讀取各登入方式喺目前裝置同帳戶嘅狀態及可用提示。",
            "Work devices can enforce sign-in requirements independent of your preferences.",
            "工作裝置可以有強制登入規定，唔一定跟個人偏好。"));
        guides.Add("signin-hello", new(
            "Check whether face or fingerprint sign-in is supported",
            "查支援面容定指紋登入",
            "Expand each Hello method to read readiness and any hardware requirement without starting setup.",
            "逐項展開 Hello 方式，睇準備狀態同硬件要求，唔使開始設定。",
            "A regular webcam does not necessarily support Windows Hello face recognition.",
            "普通攝影機未必支援 Windows Hello 臉部辨識。"));
        guides.Add("signinoptions-dynamiclock", new(
            "Check why automatic locking is unavailable",
            "查自動鎖定點解用唔到",
            "Read the Dynamic lock section and confirm whether it recognizes an eligible paired device.",
            "睇動態鎖定部分，確認認唔認得合資格嘅配對裝置。",
            "Use the manual lock when leaving a device unattended, since proximity detection takes time.",
            "離開無人看管嘅裝置時用手動鎖定，因為距離偵測要時間。"));
        guides.Add("signin-return", new(
            "Check the device's current return-to-session requirement",
            "查裝置重新開始使用時嘅登入要求",
            "In Sign-in options, read the current inactivity or wake setting and any organization notice.",
            "喺登入選項睇目前閒置或喚醒設定，同埋有冇機構通知。",
            "Device type and organizational restrictions can change which values appear.",
            "裝置類型同機構限制會影響有咩選項。"));
        guides.Add("otherusers", new(
            "Identify user profiles before account maintenance",
            "處理帳戶前識別各使用者",
            "Read the Other users list and compare account names and types before selecting an action.",
            "先睇其他使用者清單嘅帳戶名稱同類型，再揀要唔要操作。",
            "Account removal can affect that user's local files.",
            "移除帳戶可能影響使用者本機檔案。"));
        guides.Add("assignedaccess", new(
            "Check which dedicated-session setup is available",
            "查有咩專用使用階段設定",
            "Open Kiosk and review any assigned app and account information already shown.",
            "開 Kiosk，睇已顯示嘅指派程式同帳戶資料。",
            "Changing a kiosk can interrupt the people using its dedicated workflow.",
            "改 Kiosk 可能會中斷使用緊專用流程嘅人。"));
        guides.Add("family-group", new(
            "Identify which accounts use family features",
            "查邊啲帳戶用緊家庭功能",
            "Review the displayed family accounts and distinguish local information from organizer links.",
            "睇列出嘅家庭帳戶，分清本機資料同管理員連結。",
            "An organizer account may be needed for changes outside this Settings page.",
            "呢個設定頁以外嘅改動，可能要家庭組織者權限。"));
        guides.Add("workplace", new(
            "Identify the organization connected to this PC",
            "查電腦連接咗邊間機構",
            "Read the connected account entries and expand the relevant one to see its reported connection information.",
            "睇已連接帳戶，再展開對應項查連線資料。",
            "Disconnecting an organization can affect managed access and services.",
            "中斷機構連線可能影響受管理存取權同服務。"));
        guides.Add("account-backup", new(
            "Check which preferences Windows is set to remember",
            "查 Windows 設定咗記住邊啲偏好",
            "In Accounts, open Windows backup and expand Remember my preferences to inspect categories if shown.",
            "喺帳戶開 Windows 備份，有記住我嘅偏好就展開睇分類。",
            "Preferences, application lists and file backups are separate controls.",
            "偏好、應用程式清單同檔案備份係分開控制。"));
    }
}
