# Material Settings • desktop interaction design

The intended experience is a personal control panel. Open Home to inspect this PC, change a frequent setting, or find an exact page. Nothing changes on launch. A separate original illustration helps identify each workspace. This handoff is a design specification, not runtime evidence.

## Shell

At 1280 × 800 effective pixels use a 56-unit title strip with back, forward, a stepped slider mark, the application name, centered Find a setting field and a separate pattern control. Retain caption buttons, resize borders, the system menu and snapping. A full-height left column around 244 units carries Home, System, Bluetooth & devices, Network & internet, Personalization, Apps, Accounts, Time & language, Gaming, Accessibility, Privacy & security and Windows Update. Place preferences separately. Use distinct legible line symbols and a colored selection pill. The reading column has roughly 32-unit gutters and a comfortable maximum width.

Below 960 units reduce the navigation to named icons. Below 720 use an accessible navigation sheet and move search below the caption. At 360 use 16-unit gutters, a single column, 48-unit touch targets, stacked labels and values, wrapping text and an independently scrolling page. No action disappears. Preserve scroll and restore keyboard focus on Back. Show selected state in more than color alone.

## Visual language

| Role | Light | Dark |
| --- | --- | --- |
| Canvas | #F7F8F4 | #121915 |
| Card | #FFFFFF | #1D2721 |
| Ink | #19231F | #E5EDE6 |
| Supporting text | #47564E | #B4C3B8 |
| Primary | #176746 | #91D6AE |
| Selected | #D5EFDF | #234733 |
| Outline | #78867D | #859689 |

Use Segoe UI Variable with traditional Chinese fallback, a strong 32-unit title, 19-unit section heads, 15-unit labels and 13-unit secondary text. Groups have rounded outer corners and fine internal separators. Keep independent controls clearly distinct. Limit ordinary motion to 120 to 180 ms and respect reduced motion, high contrast and keyboard focus. Reserve a gentle sheen for the primary action.

Draw a 24-unit original mark from three rounded adjustment strokes at y=5,12,19 with knobs at x=15,8,13. Illustrate the computer using a desktop display, stand, small tower, overlapping hillside shapes and amber sun. Keep decorative artwork separate from device data and accessible names. Use no system wallpaper, Microsoft logo or copied interface artwork.

## Interaction contract

- Setup offers language, appearance preview and first pins with Back, resume and optional skip. Finish opens Home. Completing setup writes application preferences only.
- Home shows a real device description and a link to About, compact controls, configurable pins and recent destinations. Empty states offer an action.
- Category groups contain named rows with an icon, summary and chevron. Detail pages expose useful values, a contextual explanation, native controls where supported and an explicit external icon for system-managed work. A missing reading gives a reason. A failed update reads back the last known value and offers recovery.
- Search indexes English, Cantonese, aliases and breadcrumb paths. Use Ctrl+K, arrows, Enter and Escape. Keep a separate pattern draft and flag controls, reject malformed expressions without replacing the current page. Alt+Left and Alt+Right navigate history.
- Preferences switch language, theme, accent, motion and accessibility immediately. Bilingual rows grow for the second line. Verify persistence on restart.
- Documentation starts with interactive task guides, keyboard-friendly navigation, examples labeled as demonstrations, searchable articles, provenance and links to release downloads.

## Review inventory

Check setup and resume, empty and populated Home, all standard categories, native read and write, failed write, unavailable device, external handoff, alternate navigation, search and invalid patterns, preferences and restart. Compare 360 and 1280 wide layouts, English, Cantonese and bilingual, light and dark, high contrast and 100%, 125%, 150% and 200% scale. A layout simulation does not establish physical monitor behavior.

## Review decisions

The first independent review accepted the shell direction with six conditions.

1. Begin each category with a concrete task. Use Display, Devices, Network status, Background, Installed apps, Your info, Date and time, Game Bar, Text size, Windows Security and Update history as reference paths.
2. A native change is pending until readback. Serialize writes for a control, reject stale results, show mismatches, and refresh on return. An unavailable reading never becomes a default zero.
3. Publish selection, expansion and control names to UI Automation. Focus the first destination in an opened drawer and restore the opener on Escape. Announce transient results without moving focus.
4. Measure client dimensions in WPF DIPs and request PerMonitorV2. Include a short-window pass and real-monitor verification separately.
5. Use stable identifiers for history and pins. Each search retains independent validation, flags and bounded execution. Search queries and pattern drafts stay in memory.
6. Keep machine names, profile details, device identifiers, paths, wallpaper and installed software out of public images and diagnostics. Preview screenshots use a privacy mode. Setup stores its step and confirmed application choices, and skipping accepts the current choices.
