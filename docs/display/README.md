# Display and personalization

## Inspect connected displays

Open **Display**, then select a numbered desktop on the map or use the list below it. The map follows desktop coordinates. Mirrored monitors can share one rectangle. Numbers describe this list and can differ from Windows identification numbers. Refresh after docking or disconnecting a monitor.

Open **Advanced display** and choose a resolution to see progressive refresh rates reported for the current pixel depth and rotation. The driver reports whole hertz. A missing rate or driver default means no precise value was available. Use Windows Settings to apply a mode with its own confirmation and automatic recovery. This viewer never switches video modes.

## Adjust brightness

One active monitor must report brightness through WMI. Choose a supported level of at least 5% and select **Apply brightness**. The monitor is independent of the desktop selection. The tool checks the instance and current level again before writing and reports the next reading. Use **Read brightness** if the driver updates slowly. External monitors may require their hardware controls.

## Preview a desktop picture

Open **Background** and browse or drop one local JPEG, PNG or BMP on the preview. Choose placement and review the filename. The preview shows the picture and approximates fill, fit and stretch. Center, tile and span show the source image. Windows calculates final placement.

**Apply to all displays** replaces individual backgrounds and can end a slideshow. Reload discards the pending choice. The tool checks the file size and modification time before applying and reads the resulting path and placement. A missing shared picture or inaccessible file can prevent preview. If either change is unconfirmed, review both settings in Windows before trying again. No wallpaper history is stored here.

## Check appearance

**Colors** shows the Windows accent and lets you preview a desktop backing color. Apply it to change the space around an undersized picture. A full-screen picture can conceal the result. **Themes** shows saved light or dark preferences where readable, high contrast and the accent palette. Use Windows Settings to choose a theme or change system and application modes. Refresh after changing them.

Privacy mode suppresses picture access and all writes. It retains non-identifying desktop geometry, brightness and color information.

## Verification and references

Check keyboard selection, monitor changes, missing brightness support, invalid pictures, restricted profiles and narrow bilingual layouts. Verify writes only in an authorized interactive session, recording and restoring prior settings. These checks remain pending until performed on the built application.

- [Display mode enumeration](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-enumdisplaysettingsw)
- [Monitor brightness](https://learn.microsoft.com/windows/win32/wmicoreprov/wmisetbrightness-method-in-class-wmimonitorbrightnessmethods)
- [Desktop wallpaper controls](https://learn.microsoft.com/windows/win32/api/shobjidl_core/nn-shobjidl_core-idesktopwallpaper)
- [Windows color values](https://learn.microsoft.com/uwp/api/windows.ui.viewmanagement.uisettings.getcolorvalue)
