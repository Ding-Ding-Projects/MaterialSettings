# Adjust one playback session

1. Start playback in the application. In **System → Sound**, review the default input and output and any separate defaults for calls.
2. Open **Volume mixer** and refresh. Expand the application and check its output name. One application can have several independent sessions.
3. Adjust the slider with the arrow keys or select **Mute**. These are drafts until you choose **Apply to this session**. To discard a draft, refresh.
4. Check the refreshed level and mute state. To undo a change, reapply the previous values to that same session while it exists.

The mixer uses Windows Core Audio on active playback endpoints. It checks the endpoint, session instance and previous percentage and mute state before applying. A changed or expired session requires a refresh. A driver can accept only part of a change. The panel checks both values again and reports an unverified result on mismatch. Device master volume and mute still apply. Default output routing stays in Windows.

For a read-only check, compare active and idle sessions with the Windows mixer. Protected sessions or unavailable audio services may limit the list. No audio data is recorded.
