# Power timeouts and device radios

## Screen and sleep timeouts

Screen-off and sleep timeouts use seconds. Zero disables the selected idle timer, and plugged-in and battery values are edited independently. Each editor binds to the Windows power plan that was active when it loaded. Refresh after changing the active plan. Applying a value checks for policy restrictions, saves the corresponding AC or DC entry, reapplies the same plan and reads the saved value back. When an apply fails after saving, the provider attempts to restore the previous entry if it still contains the value just written. The Windows APIs do not combine the check, write and reapply into one atomic operation. An external plan change can occur between calls, including immediately before the reapply. The provider checks before and after each key operation and always writes the bound plan GUID.

The timeout provider edits idle preferences. Windows remains responsible for applying those preferences based on power source, hardware capabilities, policy and other requests.

[Windows power management functions](https://learn.microsoft.com/en-us/windows/win32/power/power-management-functions) · [Display idle timeout](https://learn.microsoft.com/en-us/windows-hardware/customize/power-settings/display-settings-display-idle-timeout) · [Sleep idle timeout](https://learn.microsoft.com/en-us/windows-hardware/customize/power-settings/sleep-settings-sleep-idle-timeout)

## Wi-Fi and Bluetooth

Reading the radio list does not ask for permission. Select a toggle only when you intend to change the corresponding radio. Windows decides whether to allow the request, and may display its own permission prompt. The toggle reports success only when the radio reaches the requested state.

An unpackaged desktop build, organizational policy or hardware may prevent radio changes. Radio enumeration requires a build matching the operating system's architecture. A kind-wide toggle is available only when a single matching radio can be identified. Open the corresponding Windows Settings page to manage radios when the built-in toggle is unavailable.

[Radio enumeration](https://learn.microsoft.com/en-us/uwp/api/windows.devices.radios.radio.getradiosasync?view=winrt-26100) · [Radio access](https://learn.microsoft.com/en-us/uwp/api/windows.devices.radios.radio.requestaccessasync?view=winrt-26100) · [Radio state changes](https://learn.microsoft.com/en-us/uwp/api/windows.devices.radios.radio.setstateasync?view=winrt-26100)
