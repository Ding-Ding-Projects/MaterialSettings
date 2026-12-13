# Inspect saved app permission choices

1. Open a permission page under **Privacy & security**, such as **Camera privacy** or **Microphone privacy**.
2. Read **Saved app choices**. When entries have different decisions, use **Filter by choice** to select one. Use **Show more** for longer lists.
3. Compare the rows with Windows Settings. Choose **Refresh** after changing a permission there. Refresh resets the filter.
4. On **Voice activation**, inspect the separately saved account preference for wake phrases. It cannot establish microphone access or individual voice assistant permission.

**Allow**, **Block** and **Ask first** describe stored choices. **No separate choice** means the entry has no explicit decision. An unrecognized value is **Unknown**. Windows can also apply device restrictions, group policy and other access rules. A saved decision cannot establish current use, effective access or even that a sensor is installed. Missing data is never treated as a block or a grant.

The panel reads only the current account’s consent entries for the selected capability. Windows versions can store these preferences differently. A missing record or an unreadable entry is reported separately. Desktop programs appear together, without inspecting individual executable paths. A removed package can leave an entry without a display name. No activity timestamps, files, messages, contacts, camera images or microphone samples are read. Privacy and read-only modes skip the query.

Supported views include location, camera, microphone, notification reading, account information, contacts, calendar, calls, call history, email, tasks, messaging, radios, unpaired devices, app diagnostics, documents, downloads, music, pictures, videos, file system, motion, eye tracking, presence sensing, screen recording and recording borders. Automatic cloud file downloads use a separate Windows mechanism and have no consent list here.

For a read-only check, compare an existing package choice with Windows Settings. Confirm that the page does not request permission, that a missing list gives no access verdict and that reopening in privacy mode hides the entire list.

[Microsoft capability declarations](https://learn.microsoft.com/windows/apps/package-and-deploy/app-capability-declarations) · [Current-user package lookup](https://learn.microsoft.com/en-us/uwp/api/windows.management.deployment.packagemanager.findpackagesforuser)
