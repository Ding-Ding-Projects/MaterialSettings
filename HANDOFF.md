# Engineering handoff

## Current product

The [desktop source](src/MaterialSettings) targets Windows x64 and .NET 10. The [current reviewed WPF revision](https://github.com/Ding-Ding-Projects/MaterialSettings/commit/c0b9d388a93a801ad23faa62fabfa390bbd831ba) contains the workflow filter and regional, audio and display panels. The catalog has 220 unique detail destinations. Of these, 33 expose direct editors, 85 provide readings or previews and 102 guide the user to Windows. Those groups are defined in `Core/SettingWorkflows.cs` and shared with the guide compiler.

The 54 shared control definitions are reused across 21 pages. Additional editors use specialized providers. An actionable destination may still offer a Windows handoff for options it cannot edit. Never treat those links as evidence that a system change succeeded. See [native coverage](docs/platform/README.md) and [write boundaries](docs/architecture/controls.md).

## Verified behavior

- Run `build.bat /s --test` for the local assertions. The reviewed revision passed 1,375 assertions. The read-only device pass reached 1,437. The verification host completed 657 recorded actions and assertions across 672 observations in 15 processes. The wrapped-text geometry check reported no alerts. The driver reported a mode but did not identify a physical target, so the compatibility check correctly stayed unavailable.
- [Desktop evidence](evidence/provenance.json) records the assembly, screen sizes, timestamps and original hashes. The verification host uses the built WPF assembly and UI Automation peers. Renders at 96, 120, 144 and 192 DPI do not establish physical DPI switching. Physical desktop measurement was 144 DPI.
- The [first distribution trial](https://github.com/Ding-Ding-Projects/MaterialSettings/releases/tag/v0.1.0-build.1.1) confirmed eight downloaded file hashes, a byte-identical application inside the full installer package, and isolated launches of the portable desktop, offline Guide and Builder. [Build 12](https://github.com/Ding-Ding-Projects/MaterialSettings/releases/tag/v0.1.0-build.12.1) also passed the eight-file download check, the portable launch, and inspection of 296 PDF pages and 259 internal destinations.
- Both guide hosts previously passed a complete 257-route run, independent keyboard and progress checks and byte comparisons of all fourteen public files at revision `7274115`. At publication revision `6adbb6c` all 34 live file comparisons matched, with ten original desktop screenshots per host. The local and both deployed guides passed the 257 routes, direct download links, keyboard shortcuts, saved progress and single-line navigation counts.
- The [development record](https://github.com/Ding-Ding-Projects/MaterialSettings/discussions/1) and [verification issue](https://github.com/Ding-Ding-Projects/MaterialSettings/issues/2) track results.

## Release procedure

A branch update or manual workflow produces a unique normal release. Branch deletion events cannot publish an extra package. The Builder from build 12 verified its 183 bundled files and compiled without a separate checkout. A waiting build was cancelled without interrupting the active one. Only the latest main revision is eligible to become the default download. The package job builds the offline companions and PDF with `build.bat /s --pdf --companions` and the self-contained desktop and Squirrel files with `build-installer.bat /s --package-only`. Publication checks source identities, hashes and uploaded metadata. A maintainer can also publish a new unused project version from a clean, synchronized main checkout with `build-installer.bat`. The scripts never request publication from the bundled snapshot.

## Published build 14

[Version 0.1.0 build 14](https://github.com/Ding-Ding-Projects/MaterialSettings/releases/tag/v0.1.0-build.14.1) targets `a309c35ed1094aedd2ffb4857895b7b7b2cc4552`. The [release workflow](https://github.com/Ding-Ding-Projects/MaterialSettings/actions/runs/49098621610) and [publication review](https://github.com/Ding-Ding-Projects/MaterialSettings/actions/runs/49098621609) passed. The release was neither a draft nor a prerelease.

- All eight files were downloaded and matched their published sizes and SHA-256 values. The seven payloads also matched the downloadable checksums. The application inside the full installer package matched the portable executable byte for byte. The installer feed passed its size and SHA-1 checks.
- The downloaded WPF executable opened on a separate desktop and closed normally. All four 32-pixel shell icons matched the project artwork. The executables are unsigned.
- The downloaded offline Guide opened Home, Display, a full article and the wiki. The Builder verified 199 source files and built the workspace with no Git checkout in 24.9 seconds. A queued build was cancelled without interrupting the active build. The Builder produced a verified installer and feed in 71.4 seconds using local package-only mode. Both jobs returned exit code 0.
- The downloaded 360 × 640 point PDF has 296 pages, 1,019 link annotations and 259 distinct internal destinations. All 220 tasks and all 26 articles, including the four wiki pages, matched the source inventory.
- No matching installation or updater was present. A local package build does not prove installation, repair, upgrade, removal or rollback. The current physical monitor identity remained unavailable for mode validation.

## Next work

1. Verify a supported, explicitly approved device change and its restoration before reporting hardware mutation proof. Display compatibility uses only the test flag. A missing monitor identity must stay unavailable.
2. Continue the capability review. Grouped counts describe the best available path and do not certify complete feature parity.
3. Exercise the full installed lifecycle. No installation, login, elevation or power operation was part of the read-only desktop checks.
4. The wiki host has not initialized the separate Git repository. Preserve all prepared pages and publish when available. The two public guides, offline companion and phone edition include them already.
