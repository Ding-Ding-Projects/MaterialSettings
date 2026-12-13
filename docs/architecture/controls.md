# How a control changes a setting

A control must distinguish the value it read, the value the person requested and the value the operating system accepted. Read the value back after a write. Keep the previous display on cancellation, report errors in context and offer a refresh.

Device-specific settings may be unavailable. Use capability checks and useful explanations. Never fill a missing status with fictional data. A system-managed task opens the matching built-in Windows page only after the person chooses that action. Do not present an external action as an in-app toggle.

Only known, reviewed destinations belong in navigation. Search text, imported wording, saved state and command-line input must never turn into shell commands. Keep authentication, recovery, elevation and security decisions in the intended Windows surfaces.

Verification uses isolated application preferences and simulated device providers for write tests. Live-device verification must be read-only unless a person explicitly chooses a change.
