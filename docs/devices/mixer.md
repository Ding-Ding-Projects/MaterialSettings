# Adjust one playback session

1. Start playback in the application. In **System → Sound**, review the default input and output and any separate defaults for calls.
2. Open **Volume mixer** and refresh. Expand the application and check its output name. One application can have several independent sessions.
3. Adjust the slider with the arrow keys or select **Mute**. These are drafts until you choose **Apply to this session**. To discard a draft, refresh.
4. Check the refreshed level and mute state. To undo a change, reapply the previous values to that same session while it exists.

The mixer uses Windows Core Audio on active playback endpoints. It checks the endpoint, session instance and previous percentage and mute state before applying. A changed or expired session requires a refresh. A driver can accept only part of a change. The panel checks both values again and reports an unverified result on mismatch. Device master volume and mute still apply. Default output routing stays in Windows.

For a read-only check, compare active and idle sessions with the Windows mixer. Protected sessions or unavailable audio services may limit the list. No audio data is recorded.

## Adjust one input or output device

1. Go to **System → Sound → All sound devices**. Choose the row by its name and direction. The list marks the multimedia and communications defaults separately. If several devices look alike, confirm the intended device in Windows Settings before making changes.
2. Expand a row with Enter or Space. Opening a row does not start playback, record audio, change levels or switch defaults. Unplugged, disabled, unnamed or unreadable devices have no editor.
3. Use Tab to reach **Input gain** or **Output volume**. Arrow keys adjust the draft by one percentage point. Use Space on **Mute** to change the draft mute state. The level is the endpoint's normalized master level. It is separate from any hardware boost control.
4. Choose **Apply to this device** to change the selected endpoint for all applications using it. Unmuting an input can affect an ongoing call. Refresh discards drafts for all rows. Applying also refreshes the whole list, so edit one device at a time.
5. Check the refreshed level and mute state. To restore a previous setting, select the same device and apply its previous values.

The editor reopens the [exact endpoint ID](https://learn.microsoft.com/en-us/windows/win32/api/mmdeviceapi/nf-mmdeviceapi-immdevice-getid) and checks its direction, active state, unrounded level and mute state. A changed default cannot redirect an edit. If the endpoint disappears or its previous values changed, refresh and review before retrying. Drivers can round to hardware steps or apply part of a change. The editor verifies the resulting percentage and mute state, and checks the level before unmuting. A mismatch leaves the change unverified. It does not attempt to undo another program's changes.

These controls use [Core Audio endpoint volume](https://learn.microsoft.com/en-us/windows/win32/api/endpointvolume/nn-endpointvolume-iaudioendpointvolume), without opening a recording or playback stream. Privacy and read-only modes skip enumeration and hide the editor. For a check without changing settings, expand a device, change only the draft, then refresh without applying.
