# Installed apps and update history

## Current-user packaged apps

The inventory uses Windows Package Manager to enumerate main MSIX and AppX packages registered for the current user. It shows one row per package family, using the newest registered main package version when a family has multiple versions. When localized package text is unavailable, the app uses the package name and leaves the publisher blank. Classic desktop installers are outside this package inventory. Windows may restrict package metadata access.

Opening an app's settings validates the package family name and confirms current-user registration again immediately before launching the app-specific Windows Settings URI. The system owns the destination and decides whether the management page is available. A launched URI does not confirm that Windows opened the requested view.

[Current-user package inventory](https://learn.microsoft.com/en-us/uwp/api/windows.management.deployment.packagemanager.findpackagesforuserwithpackagetypes?view=winrt-26100) · [Package identity](https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/package-identity-overview) · [Windows Settings URIs](https://learn.microsoft.com/en-us/windows/apps/develop/launch/launch-settings)

## Recent Windows Update events

The app reads the local Windows Update Agent event history from newest to oldest, up to the requested row count. It does not scan for available updates and does not download, install or uninstall anything. History includes attempts and removals, so it does not establish current patch inventory or compliance. Windows Update Agent result codes distinguish success, success with errors, failure and cancellation. Operation 1 is installation and 2 is uninstallation. History dates are preserved as UTC instants for timezone-aware display. A missing or unreadable date remains unavailable.

[History query](https://learn.microsoft.com/en-us/windows/win32/api/wuapi/nf-wuapi-iupdatesearcher-queryhistory) · [Timestamp semantics](https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-uamg/81f33109-ff5f-4c51-8a1c-412f49c47bab) · [Result codes](https://learn.microsoft.com/en-us/windows/win32/api/wuapi/ne-wuapi-operationresultcode) · [Operations](https://learn.microsoft.com/en-us/windows/win32/api/wuapi/ne-wuapi-updateoperation)
