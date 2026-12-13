using System;
using System.Collections.Generic;

namespace MaterialSettings.Catalog;

public sealed record Category(string Id, string Title, string Cantonese, string Glyph, string Route);

// A null Route opens the URI built from Id. A non-null Route opens the documented
// parent when Windows does not provide a dedicated URI for this item.
public sealed record SettingPage(string Id, string CategoryId, string Title, string Cantonese,
    string Summary, string SummaryCantonese, string Keywords, string Glyph,
    string? ParentId = null, string? Route = null);

public static partial class SettingsCatalog
{
    public static IReadOnlyList<Category> Categories { get; } = Array.AsReadOnly<Category>(
    [
        new("system", "System", "系統", "\uE7F4", "system"),
        new("devices", "Bluetooth & devices", "藍牙與裝置", "\uE702", "devices"),
        new("network", "Network & internet", "網絡與互聯網", "\uE701", "network"),
        new("personalization", "Personalization", "個人化", "\uE790", "personalization"),
        new("apps", "Apps", "應用程式", "\uE7B8", "appsfeatures"),
        new("accounts", "Accounts", "帳戶", "\uE77B", "accounts"),
        new("time", "Time & language", "時間與語言", "\uE775", "dateandtime"),
        new("gaming", "Gaming", "遊戲", "\uE7FC", "gaming-gamebar"),
        new("accessibility", "Accessibility", "協助工具", "\uE794", "easeofaccess"),
        new("privacy", "Privacy & security", "私隱與保安", "\uE72E", "privacy"),
        new("update", "Windows Update", "Windows Update", "\uF0C5", "windowsupdate"),
    ]);

    public static IReadOnlyList<SettingPage> Pages { get; } = Array.AsReadOnly<SettingPage>(
    [
        ..SystemPages(),
        ..DevicesPages(),
        ..NetworkPages(),
        ..PersonalizationPages(),
        ..AppsPages(),
        ..AccountsPages(),
        ..TimeAndLanguagePages(),
        ..GamingPages(),
        ..AccessibilityPages(),
        ..PrivacyPages(),
        ..WindowsUpdatePages(),
    ]);
}
