namespace MaterialSettings.Catalog;

public static partial class SettingsCatalog
{
    private static SettingPage[] AccountsPages() =>
    [
        new("yourinfo", "accounts", "Your info", "你的資料",
            "Review your account type and find profile picture options.",
            "睇帳戶類型，同埋搵個人頭像選項。", "profile avatar local microsoft account", "\uE77B"),
        new("account-picture", "accounts", "Account picture", "帳戶圖片",
            "From Your info, find the controls for choosing a new profile image.",
            "喺你的資料搵更改個人頭像嘅控制。", "avatar profile photo", "\uE7AA", ParentId: "yourinfo", Route: "yourinfo"),
        new("emailandaccounts", "accounts", "Email & accounts", "電郵與帳戶",
            "Review accounts available to mail and other applications.",
            "睇電郵同其他應用程式可用嘅帳戶。", "mail account identity credentials", "\uE715"),
        new("signinoptions", "accounts", "Sign-in options", "登入選項",
            "Review available sign-in methods and security preferences.",
            "睇可用嘅登入方式同保安偏好。", "windows hello pin fingerprint password", "\uE72E"),
        new("signin-hello", "accounts", "Windows Hello", "Windows Hello",
            "From Sign-in options, review compatible face, fingerprint and PIN methods.",
            "喺登入選項睇相容嘅人臉、指紋同 PIN 方式。", "biometrics face fingerprint pin", "\uE72E", ParentId: "signinoptions", Route: "signinoptions"),
        new("signinoptions-dynamiclock", "accounts", "Dynamic lock", "動態鎖定",
            "Review automatic locking options based on a paired device's proximity.",
            "睇可唔可以按已配對裝置嘅距離自動鎖定電腦。", "automatic lock bluetooth proximity", "\uE72E", ParentId: "signinoptions"),
        new("signin-return", "accounts", "Sign-in after waking", "喚醒後登入",
            "From Sign-in options, review when Windows asks for sign-in after inactivity.",
            "喺登入選項睇 Windows 幾時會喺閒置後要求重新登入。", "wake password inactivity security", "\uE72E", ParentId: "signinoptions", Route: "signinoptions"),
        new("otherusers", "accounts", "Other users", "其他使用者",
            "Review locally available accounts and account-management options.",
            "睇本機可用帳戶同帳戶管理選項。", "users guest local account", "\uE7EE"),
        new("assignedaccess", "accounts", "Kiosk", "Kiosk 模式",
            "Review the assigned-access settings on supported editions.",
            "喺支援嘅版本睇指派存取設定。", "assigned access single app kiosk", "\uE7EE", ParentId: "otherusers"),
        new("family-group", "accounts", "Family", "家庭",
            "Review Windows family settings and links to organizer controls.",
            "睇 Windows 家庭設定同家長管理連結。", "family safety child family organizer", "\uE7EE"),
        new("workplace", "accounts", "Access work or school", "存取公司或學校資源",
            "Review organization accounts connected to this device.",
            "睇已連接呢部裝置嘅機構帳戶。", "work school organization enrollment", "\uE821"),
        new("account-backup", "accounts", "Windows backup", "Windows 備份",
            "From Accounts, choose Windows backup to review supported options.",
            "喺帳戶設定揀 Windows 備份，睇支援嘅選項。", "onedrive preferences sync restore", "\uE838", Route: "accounts"),
    ];
}
