# Additional Windows controls and local system facts

Material Settings reads each preference through Win32. When you apply a change, it saves the supported Windows preference for the current user and sends the normal settings-change notification. Effects such as visual sound cues, keyboard navigation hints, submenus and drop-down animation apply only in applications that support those Windows preferences.

## Pointer, text and visual effects

The mouse controls adjust the Windows double-click time, the default pointer hover interval and submenu delay. The text cursor setting changes how long the cursor continues to blink. The separate read-only blink interval is how long Windows waits between cursor inversions. The ClearType contrast setting requires ClearType font smoothing. Windows can display visual hints and reduce overlapped content in applications that honor those preferences.

## Window snapping

The snapping controls cover docking windows at screen edges, restoring a maximized window by dragging its title bar, and maximizing window height at the monitor edge. The main Snap windows setting must be enabled to edit these options.

## Local system facts

Local system facts summarize Windows-reported monitors, pointing hardware, touch and pen capability, accessibility values, keyboard function keys, boot mode and session state where relevant. Physically installed memory comes from firmware data reported by Windows. Radio-discovery architecture reports compatibility between this process and Windows. Actual device discovery and permission are determined separately. An absent reading or an unsupported device is shown as unavailable or not reported. These lookups use only local system APIs and return no device names, identifiers or addresses.

[Windows system parameters](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-systemparametersinfow) · [System metrics](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getsystemmetrics) · [Caret blink interval](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getcaretblinktime) · [Installed memory](https://learn.microsoft.com/en-us/windows/win32/api/sysinfoapi/nf-sysinfoapi-getphysicallyinstalledsystemmemory)
