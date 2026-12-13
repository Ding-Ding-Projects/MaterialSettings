# Delivery checklist

## Desktop workspace

- [x] Build an independent C# WPF workspace with a [reviewed interaction specification](design/HANDOFF.md), Material Design 3 styling and English, Cantonese and bilingual text.
- [x] Reach Home, all eleven Windows 11 categories and 220 detail pages in a read-only navigation run.
- [x] Check setup, retained preferences and pins after restart, accessible Apply actions, tabs, search and the command palette.
- [x] Distinguish direct editing, inspection or preview, and Windows-managed tasks in All settings.
- [x] Read all 54 shared control definitions, audio device levels, regional choices, local application inventory and update history on the test host.
- [x] Reject stale simulated device, wallpaper, regional and calendar edits. Test failure and mismatch paths without changing the host.
- [ ] Verify hardware writes and recovery with supported devices and explicit consent. A read result does not prove a successful write.
- [ ] Replace the remaining 102 guided handoffs and expand the 85 inspection or preview pages where supported APIs allow it. Preserve system-controlled consent and recovery.
- [ ] Verify edition-specific pages, high-contrast behavior, physical touch and physical monitor DPI transitions.
- [ ] Verify additional editor workflows in the [capability review](evidence/feature-review.json). The current release is not full Windows Settings parity.

## Verification and distribution

- [x] Build with the root commands and verify a Squirrel.Windows package, feed and portable payload.
- [x] Inspect [real desktop screenshots](evidence/provenance.json) and preserve earlier originals.
- [x] Publish the [guide](https://ding-ding-projects.github.io/MaterialSettings/) and [Cloudflare edition](https://materialsettings-ding-ding-projects.pages.dev/). Check category, task and article routes, keyboard access, progress retention, navigation counts and public file contents.
- [x] Publish a normal release containing the desktop build, installer, update feed, two companions, phone PDF and checksums. Confirm the downloaded files and launch the portable desktop and both companions.
- [ ] Exercise first installation, PATH, repair, update, rollback and uninstall in a supported Windows environment.
- [ ] Complete independent hosted design boards, design parity checks and comprehensive cross-feature verification.
- [ ] Publish the [prepared wiki pages](docs/wiki/README.md) to the dedicated wiki when its remote becomes available.
