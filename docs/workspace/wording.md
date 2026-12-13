# Load your own wording

Open Preferences and use **Load JSON**, or drop a single JSON file on the window. The app validates UTF-8 JSON up to 256 KiB. The top level contains exactly `schemaVersion` with value 1 and an `entries` object that maps text to replacement strings.

Both keys and values must be meaningful text. Keys may contain at most 160 Unicode code points and values at most 1,000. Duplicate keys, reserved object properties, control characters and unknown fields are rejected. Case matters. A longer matching phrase wins and replacements do not recursively replace each other.

The app keeps the validated copy locally. Invalid files leave the previously loaded wording active. Use **Clear** to remove that copy and return to the original text. School mode suspends replacements.

Keep confidential information out of wording files. Do not share screenshots while personal wording or identifiable device details are visible.
