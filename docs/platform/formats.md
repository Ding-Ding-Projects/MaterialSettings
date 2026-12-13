# Regional formats

Open Language & region, then Regional format, to view the current Windows region format settings. The short date and short time selectors show the choices Windows reports for the current user locale. Date choices use the current calendar. An existing custom value stays visible. The examples use a fixed sample date and time. First day of week and measurement show the weekday and unit choices supported by Windows.

Apply updates the chosen setting in the current user's Windows locale overrides. The app checks that the locale and the value displayed when the editor loaded are still current and confirms the saved value. If Windows changed them meanwhile, refresh before trying again. The Windows locale API may update date components linked to the short date pattern. Other settings, including the machine's clock, time zone and display language, are outside this feature. Apps that cache locale settings may need to refresh them.

The app broadcasts the standard Windows regional change notification after saving. If Windows does not confirm notification, a verified saved value can still be shown with a notification warning. The Windows API does not provide an atomic compare-and-write call, so simultaneous changes in another app can race between operations.

[Windows locale information](https://learn.microsoft.com/en-us/windows/win32/intl/retrieving-and-setting-locale-information) · [Short date choices](https://learn.microsoft.com/en-us/windows/win32/api/winnls/nf-winnls-enumdateformatsexex) · [Short time choices](https://learn.microsoft.com/en-us/windows/win32/api/winnls/nf-winnls-enumtimeformatsex) · [Setting change notification](https://learn.microsoft.com/en-us/windows/win32/winmsg/wm-settingchange)
