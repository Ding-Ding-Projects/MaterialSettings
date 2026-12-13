# Windows Settings catalog

Use Material Settings to find a Windows setting by task, including settings nested inside another page. For example, search for *refresh rate*, *per-app volume*, or *screen reader*. The results include a short explanation in English and Cantonese. When a result opens a containing page, its description tells you where to continue in Windows Settings.

## Sources and coverage

The catalog has 220 entries across the 11 Windows 11 Settings categories, including 97 with a catalog parent. 162 entries use their own documented URI suffix, and 58 specify a documented destination explicitly. Material Settings' Home and Preferences are owned by the app and are outside this inventory.

| Category | Entries |
| --- | ---: |
| System | 46 |
| Bluetooth & devices | 17 |
| Network & internet | 16 |
| Personalization | 17 |
| Apps | 10 |
| Accounts | 12 |
| Time & language | 22 |
| Gaming | 5 |
| Accessibility | 22 |
| Privacy & security | 41 |
| Windows Update | 12 |

- [Microsoft Support: Exploring Windows Settings](https://support.microsoft.com/en-us/windows/experience/exploring-windows-settings) provides the category layout and top-level entry points.
- [Microsoft Learn: Launch Windows Settings](https://learn.microsoft.com/en-us/windows/apps/develop/launch/launch-settings) provides documented routes, constraints, and deprecations.
- [Microsoft Learn: Segoe Fluent Icons](https://learn.microsoft.com/en-us/windows/apps/design/iconography/segoe-fluent-icons-font) provides the icon code points.

A documented route can still depend on the installed Windows version, edition, hardware, language pack, account type, or organizational settings. For example, hearing-device options require compatible hardware and a supported Windows version, and Windows Insider settings may be unavailable. The catalog describes possible destinations and does not report device capabilities or settings state.

## Navigation and exclusions

Each entry has a stable ID used by the catalog. A route override names the page Windows opens if an entry has no dedicated URI, or if a documented URI opens a different page on Windows 11. For example, Advanced display opens Display, from which you can select **Advanced display**. Background app permissions opens Installed apps because Windows 11 manages those choices in a supported app's Advanced options.

The catalog excludes retired pages such as tablet mode and the legacy background apps and backup URIs. It also excludes command-like URI variants that would initiate enrollment, update scans, external app launches, or provisioning. No route includes a query string or device identifier. Opening a result hands off navigation to Windows Settings. Any change is a separate action inside Windows Settings.
