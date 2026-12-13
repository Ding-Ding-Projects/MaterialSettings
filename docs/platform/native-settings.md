# Native system settings

Material Settings reads the live setting each time a provider is called. Applying a setting calls the documented Windows interface for that value. The Windows user-parameter providers save changes for the current user and broadcast the setting change to running applications. Some applications may apply a change at their next launch.

## Audio endpoints

Output volume and mute apply to the default multimedia playback endpoint. Microphone level and mute apply to the default multimedia recording endpoint. Each call resolves the current endpoint, so reconnecting a device or changing the default takes effect on the next refresh. The settings affect the device's master volume or mute state. The [device panels](../devices/README.md) include per-session volume and mute. Default audio endpoint selection and microphone privacy use Windows Settings. A missing endpoint or a driver rejection is reported as an unavailable or failed operation. Endpoint hardware can round a requested level to a supported volume step.

[Windows Core Audio endpoint volume](https://learn.microsoft.com/en-us/windows/win32/coreaudio/endpointvolume-api)

## Mouse and keyboard

The mouse controls expose pointer speed, primary button, vertical and horizontal wheel behavior, pointer trails, default-button positioning, pointer finding and shadow, pointer hiding while typing, ClickLock, and Mouse Keys. The vertical scroll value of -1 means one screen at a time. The keyboard controls cover repeat delay and rate, keyboard cues, Toggle Keys, Sticky Keys and Filter Keys. Accessibility switches preserve the current options, shortcuts and timings attached to their native setting.

[Windows system parameters](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-systemparametersinfow)

## Visual effects and window management

The visual controls expose animation preferences, window class drop shadows, font smoothing, notification duration and text cursor width. Individual programs decide which effects they honor. Window management exposes native window arrangement and the option to show content while dragging.

[Windows accessibility parameters](https://learn.microsoft.com/en-us/windows/win32/winauto/accessibility-parameters)
