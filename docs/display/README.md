# Display and personalization

## Inspect connected displays

Open **Display**, then select a numbered desktop on the map or use the list below it. The map follows desktop coordinates. Mirrored monitors can share one rectangle. Numbers describe this list and can differ from Windows identification numbers. Refresh after docking or disconnecting a monitor.

## Check a resolution and refresh rate

1. On **Display** or **Advanced display**, select the desktop and choose a resolution. The refresh list contains progressive modes reported for this rotation and pixel depth. The API reports whole hertz. A driver default is not a precise reading.
2. Choose the refresh rate. Compare the shapes, reduced width-to-height ratios, pixel count difference and approximate interval between refreshes. Each illustration scales independently. For example, 1366 × 768 reduces to 683:384, close to but different from 16:9.
3. Select **Check compatibility**. The viewer rereads the active mode and enumerates the selected combination again. It submits that driver-supplied mode for [test-only validation](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-changedisplaysettingsexw) using only `CDS_TEST`. A combination the driver accepts still needs visual confirmation. This viewer never switches, saves or resets a mode.
4. If the result is inconclusive, refresh the displays and reselect the desktop. A disconnected output, incomplete driver information or a newly changed mode can invalidate your selection. Changing either selection clears its previous result. Use Windows Settings to select and confirm the actual mode.

## Compare warm tones and color filters

Open **Night light** for a warmth example or **Color filters** for grayscale, inversion and inverted grayscale. Move the strength slider with the pointer or arrow keys. At zero, both drawings have the same source colors. Compare the six swatches and the original and adjusted blue codes, then select **Reset preview** to return to the initial example.

The drawing is local sample artwork. Warmth reduces blue and green in the illustration. The other examples blend the original with a simple transformation. They do not measure or replicate an active Windows filter, color-temperature setting or accessibility profile. They leave the desktop, display and schedules unchanged. Use Windows Settings to turn an effect on or off.

## Adjust brightness

One active monitor must report brightness through WMI. Choose a supported level of at least 5% and select **Apply brightness**. The monitor is independent of the desktop selection. The tool checks the instance and current level again before writing and reports the next reading. Use **Read brightness** if the driver updates slowly. External monitors may require their hardware controls.

## Preview a desktop picture

Open **Background** and browse or drop one local JPEG, PNG or BMP on the preview. Choose placement and review the filename. The preview shows the picture and approximates fill, fit and stretch. Center, tile and span show the source image. Windows calculates final placement.

**Apply to all displays** replaces individual backgrounds and can end a slideshow. Reload discards the pending choice. The tool checks the file size and modification time before applying and reads the resulting path and placement. A missing shared picture or inaccessible file can prevent preview. If either change is unconfirmed, review both settings in Windows before trying again. No wallpaper history is stored here.

## Check appearance

**Colors** shows the Windows accent and lets you preview a desktop backing color. Apply it to change the space around an undersized picture. A full-screen picture can conceal the result. **Themes** shows saved light or dark preferences where readable, high contrast and the accent palette. Use Windows Settings to choose a theme or change system and application modes. Refresh after changing them.

Privacy mode suppresses picture access and all writes. It retains non-identifying desktop geometry, brightness and color information.

## Compare scale, layout and HDR

Select a desktop on **Scale and layout**. Compare sample sizes and the approximate logical workspace at each percentage without changing the monitor. The sample is relative to this window. **Multiple displays** lists the selected desktop’s pixel bounds. The second coordinate pair is the exclusive bottom-right corner.

**HDR** and **Advanced display** match the selected desktop to active output paths. Windows can report several outputs for one desktop. Where the newer advanced-color query is supported, compare HDR capability with the active signal mode. A capable display can still run in SDR. Earlier versions may provide channel depth alone. Neither depth nor wide gamut establishes HDR support.

## Run a desktop slideshow

Choose **Desktop slideshow** and browse for a local album, or drop a folder on the browse button. The first 2,000 top-level files must include a JPEG, PNG or BMP. Review the folder, time and shuffle option before applying. An album replaces existing desktop backgrounds on every display. Applying only timing and shuffle keeps an existing album. Check the refreshed values after applying. An active slideshow must provide one readable local directory. Multi-item and virtual albums cannot be compared safely. Use Windows Settings to edit them or replace their background.

Choose an output and select **Next picture** or **Previous picture** to ask Windows to advance a running slideshow. The wallpaper service numbers outputs separately from the desktop map. Reload after changing connections. To end a slideshow, apply a single picture under **Background**. High contrast disables desktop picture, slideshow and backing color changes here.

## When the desktop changes during an edit

The picture and slideshow panels remember connected displays, each picture path, placement, desktop color, mode and any active album with its options. Before applying a draft they compare a new reading with that snapshot. A replacement monitor, changed picture, different album or new placement can invalidate a draft. Reload and choose again. A slideshow can also rotate while a picture draft is open.

Playback uses the selected display’s identity even if Windows changes the output order. If the display disappears or the album changes, reload before advancing. A normal picture rotation within that same album is allowed during playback.

Windows provides separate calls to read and change pictures, placement, album and timing. There is no atomic transaction. A concurrent edit can still arrive between a check and a write. The panel checks the result of each step before continuing and verifies the requested picture on every connected output. If a later step cannot be confirmed, an earlier step may already have taken effect. Review Windows Settings before retrying. The panel avoids a blind rollback that might overwrite a newer choice. Snapshots stay in memory and compare paths, not the contents of every file.

## Try fonts, pictures and colors

**Fonts** filters installed families by name. Select a family, face and size, then edit the sample. Windows can use a fallback font for missing glyphs. This preview never installs or removes a font. **Lock screen** lets you try a local image in a centered crop. Use Windows to set the actual lock screen.

**Accent color** displays the current Windows shades. The separate desktop backing color picker accepts a preset or an exact six-digit hexadecimal value prefixed by #. Applying it affects the background around a picture. It does not recolor Windows controls.

## Compare an accent with text and backgrounds

Open **Colors**, **Accent color**, **Themes** or **Contrast themes**. The Windows accent readout stays separate from the example. Choose **Copy Windows accent** for the current system value. If Windows cannot supply its palette, the panel labels the example colors and omits the system copy option.

1. Select a swatch or type an opaque six-digit color such as `#176746` in **Preview accent**. A check mark identifies a matching swatch. Use **Copy preview accent** to reuse the chosen code. Privacy mode omits both copy buttons.
2. Switch between light, dark and high-contrast examples. **Windows colors** reads the current window text and background. **Custom** lets you enter both colors separately. Incorrect codes hide the sample until corrected.
3. Compare the body, underlined link and selected text with the ratios below the sample. Each row lists the foreground first. The link uses your accent. Selected text uses whichever of black or white contrasts more with that accent.
4. Use **Refresh appearance** to discard the preview and read Windows again. The comparison does not apply a theme or save your draft. Use Windows Settings to activate system-wide colors. The separate **Apply desktop color** action changes only the backing color described above.

The tool compares opaque sRGB colors using relative luminance. For regular text, [WCAG 2.2 AA](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html) requires 4.5:1 and [AAA](https://www.w3.org/WAI/WCAG22/Understanding/contrast-enhanced.html) requires 7:1. The displayed ratio truncates to two decimal places. The grade uses the full value. These results describe color pairs only and cannot certify a complete theme or application.

## Inspect shell preferences

**Start** and **Taskbar** read available saved preferences without changing the shell. On supported systems the taskbar page also reports the primary bar’s size, edge and auto-hide state. The saved values can be absent or superseded by Windows. **Text input** and **Touch keyboard** show touch and caret information and provide a transient typing field. Use Windows Settings for changes to these preferences.

Privacy mode also hides font names, typed samples and album paths. No account, recent-file history or lock screen image is read.

## Verification and references

Check keyboard selection, monitor changes, missing brightness support, invalid pictures, restricted profiles and narrow bilingual layouts. Verify writes only in an authorized interactive session, recording and restoring prior settings. These checks remain pending until performed on the built application.

- [Display mode enumeration](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-enumdisplaysettingsw)
- [Monitor brightness](https://learn.microsoft.com/windows/win32/wmicoreprov/wmisetbrightness-method-in-class-wmimonitorbrightnessmethods)
- [Desktop wallpaper controls](https://learn.microsoft.com/windows/win32/api/shobjidl_core/nn-shobjidl_core-idesktopwallpaper)
- [Windows color values](https://learn.microsoft.com/uwp/api/windows.ui.viewmanagement.uisettings.getcolorvalue)
- [Active display paths](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-querydisplayconfig)
- [Monitor scale](https://learn.microsoft.com/windows/win32/api/shellscalingapi/nf-shellscalingapi-getscalefactorformonitor)
- [Slideshow albums](https://learn.microsoft.com/windows/win32/api/shobjidl_core/nf-shobjidl_core-idesktopwallpaper-setslideshow)
- [Slideshow timing](https://learn.microsoft.com/windows/win32/api/shobjidl_core/nf-shobjidl_core-idesktopwallpaper-setslideshowoptions)
- [Taskbar information](https://learn.microsoft.com/windows/win32/api/shellapi/nf-shellapi-shappbarmessage)
