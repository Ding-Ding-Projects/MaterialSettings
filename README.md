# Material Settings

A Windows 11 settings workspace in **C# and WPF**, with a Material Design 3 interface. Search in English or Cantonese, pin the settings you use most and compare a setting with a proposed change before applying it.

[Download the latest build](https://github.com/Ding-Ding-Projects/MaterialSettings/releases/latest) · [Read the field guide](https://ding-ding-projects.github.io/MaterialSettings/) · [Cloudflare edition](https://materialsettings-ding-ding-projects.pages.dev/) · [Check native coverage](docs/platform/README.md) · [View the screenshot gallery](https://ding-ding-projects.github.io/MaterialSettings/#canvas)

![The main window in light mode with quick controls, theme choices and pinned settings](evidence/screens/home.png)

## Start here

[Portable x64 executable](https://github.com/Ding-Ding-Projects/MaterialSettings/releases/latest/download/MaterialSettings.exe) · [Windows installer](https://github.com/Ding-Ding-Projects/MaterialSettings/releases/latest/download/Setup.exe) · [Phone PDF](https://github.com/Ding-Ding-Projects/MaterialSettings/releases/latest/download/MaterialSettings-Guide.pdf)

The executables are unsigned. Compare the downloaded files with the checksums on the release page.

Choose **MaterialSettings.exe** for a self-contained x64 desktop build. Choose **Setup.exe** for the per-user installer. On first run, choose English, Hong Kong Cantonese or both, then choose a theme and pin settings. The desktop program runs locally.

To explore without changing Windows settings, open PowerShell in the download folder and run the following command.

```powershell
.\MaterialSettings.exe --read-only
```

Read-only mode masks personal information, suppresses selected device queries and prevents Windows actions. You can still change local workspace preferences.

## Try a workflow

| Task | Steps |
| --- | --- |
| Find an input setting | Press **Ctrl+K**, type **mouse wheel** or **滑鼠** and choose a result. |
| Review an adjustment | Open **System → Sound**, move the volume slider and compare the proposed and confirmed values. Choose **Apply** to submit. |
| Check data usage | Open **Network & internet → Advanced network settings → Data usage** and compare one, seven or thirty days. |
| Compare colors | Open **Personalization → Colors**, enter a six-digit hex color and compare text and background contrast. Previewing never applies a Windows theme. |
| Work across pages | Press **Ctrl+T** to choose a tab and **Ctrl+Tab** to switch. Use **Alt+Left** to go back or **F5** to refresh a reading. |
| Change the workspace | Press **Ctrl+,** for preferences or **F1** for help and keyboard shortcuts. |

## What works inside the workspace

Home and eleven categories lead to **220 internal detail pages**, including 97 nested destinations. Use **Home → All settings** to filter by page type. There are **33 pages with direct editors**, **85 with readings or previews** and **102 guided handoffs to Windows**. The shared setting service has **54 distinct definitions** on 15 primary pages, with six additional destinations sharing existing controls. Separate panels cover displays, desktop backgrounds, radio switches, audio sessions and printers. Other pages combine live observations, task guidance and explicit handoffs to Windows.

**Full Windows Settings parity is incomplete.** Activation, sign-in, enrollment, advanced recovery and many other operations still open the official Windows interface. Availability varies by device, Windows edition and management policy. Material Settings is independent of Microsoft and leaves the built-in Settings application and protocol handler in place.

## Screens from the desktop build

| Find editors | Try a warmer display preview |
| --- | --- |
| ![All settings filtered to directly editable pages](evidence/screens/workflows.png) | ![Two landscape previews let you compare warmth without changing the display](evidence/screens/nightlight.png) |

[View the color filter comparison](evidence/screens/filters.png)

| First run | System |
| --- | --- |
| ![First-run language selection](evidence/screens/welcome.png) | ![System category and device links](evidence/screens/system.png) |
| **Bilingual personalization** | **Help in Cantonese** |
| ![Personalization in dark mode](evidence/screens/personalization.png) | ![Keyboard help in Hong Kong Cantonese](evidence/screens/help.png) |

<details>
<summary>Home and navigation at 360 pixels</summary>

<img src="evidence/screens/narrow-home.png" alt="Single column Home" width="300"> <img src="evidence/screens/narrow-drawer.png" alt="Scroll the navigation drawer at narrow width" width="300">

</details>

Screens came from the running WPF assembly in a private read-only session. [Source, times, screen sizes and original hashes](evidence/provenance.json) document each image. [Earlier screenshots](evidence/archive/README.md) remain separate.

## Build on Windows

```powershell
.\build.bat --run
```

The script checks the .NET 10 SDK, offers Chocolatey setup if needed, restores packages and builds the solution. Windows may ask for consent to install missing tools. Silent mode stops if setup needs consent.

| Command | Result |
| --- | --- |
| `build.bat /s --test` | Build and run the local checks |
| `build.bat /s --portable` | Self-contained Windows x64 executable |
| `build.bat /s --docs` | Interactive field guide in `_site` |
| `build.bat /s --pdf --companions` | Phone PDF, offline Guide and source-carrying Builder |
| `build-installer.bat /s --package-only` | Create and validate the installer and feed locally |

Maintainers can run `build-installer.bat` without `--package-only` to publish a new version from the verified public main branch. The local release path requires the GitHub CLI and an unused tag. Regular contributors should use the local packaging option.

## Project records

[Current test report](evidence/validation/desktop.json) · [Verification](docs/workspace/verification.md) · [Control boundaries](docs/architecture/controls.md) · [Prepared wiki](docs/wiki/README.md) · [Delivery checklist](ROADMAP.md) · [Engineering handoff](HANDOFF.md)
