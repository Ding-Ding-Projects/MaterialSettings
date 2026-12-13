# Native control coverage

Material Settings has 220 internal detail destinations. An internal page can provide editable controls, a live reading, a preview, a guided Windows handoff, or a combination. A page count is not a count of settings that the program can change.

## Find a page by what you can do

Open **Home → All settings**. Enter a page or control name in English or Cantonese, or open the adjacent pattern builder. Select a page type. Expand a matching category, then select a row to open it.

| Filter | Pages | What it means |
| --- | ---: | --- |
| Adjust here | 33 | At least one direct device or Windows preference editor. Other options on the same page can still require Windows. |
| Inspect or preview | 85 | Check device details, browse an inventory or try an example locally. Use Windows for the system change. |
| Continue in Windows | 102 | Read the task steps, then use the external arrow to continue in Windows. Some destinations open their parent page. |

The filters describe the available types of workflow. They do not assume that your driver, organization or current session allows an action. Read-only mode keeps device actions disabled.

## Native control groups

The shared setting service currently has 54 distinct definitions on 15 primary detail pages. Six additional detail pages share these same controls. Both default audio pages, Sticky Keys, Filter Keys, Notifications and Fonts now offer the relevant controls directly. Mouse scrolling also shares the wheel scroll counts. A hardware or policy restriction can make a particular value unavailable. Sliders and drop-downs show proposed values before Apply. Switches request the change on activation. If Windows reports an unexpected value the row reports that result and offers refresh.

| Page | Definitions |
| --- | ---: |
| Sound | 4 |
| Power and battery | 2 |
| Power timeouts | 2 |
| Multitasking | 2 |
| Snap windows | 3 |
| Mouse | 12 |
| Mouse scrolling | 1 |
| Typing | 2 |
| Text size | 1 |
| Visual effects | 12 |
| Mouse pointer and touch | 4 |
| Text cursor | 2 |
| Audio accessibility | 1 |
| Keyboard accessibility | 5 |
| Mouse accessibility | 1 |

For details, see the [native settings guide](native-settings.md), [additional input and visual options](additional.md) and [power and radio guide](power-radio.md).

## Other live panels

- [Regional formats](formats.md) let you preview short date, short time, first day of the week and measurement choices before applying them to the current profile.

- [Display and personalization](../display/README.md) cover monitor inspection, brightness on supported hardware, background choices, slideshow controls and contrast comparisons.
- [Device settings](../devices/README.md) include device inventory, application audio sessions, default printer selection and local network history. Device actions depend on availability.
- [Installed software and updates](installed.md) use local package and update records. They do not install updates.
- [Permission records](../devices/permissions.md) show recorded choices. Effective permission and consent stay with Windows.

## Tasks completed in Windows

**Open in Windows Settings** sends a documented destination to Windows. Activation, account enrollment, major recovery operations and other system-managed steps stay in the official interface. An accepted launch does not prove that the destination exists on every device or that a change succeeded. See [catalog boundaries](../catalog/README.md).

The verification runs read device values and used isolated controls for write behavior. Changing a real adapter, display, input device or power plan remains a separate hardware test.

This category provides local desktop controls. There is no project HTTP API or corresponding Postman collection.
