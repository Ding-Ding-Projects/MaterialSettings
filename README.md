# Material Settings

An independent Windows 11 settings workspace built with C#, .NET 10 and WPF. The project follows the organization of Windows Settings and uses a Material Design 3 visual language.

**In development.** Home and the eleven Windows 11 categories share a searchable, bilingual index. The desktop includes native controls, read-only diagnostics and explicit links to Windows-managed tasks. Full Windows Settings parity is still being evaluated.

## Build and run on Windows

Open PowerShell at the repository root and run this command.

```powershell
.\build.bat --run
```

The script checks for the .NET 10 SDK, offers Chocolatey setup if required, restores packages, builds the solution and opens the app after a successful build. An interactive bootstrap may ask for Windows elevation. Use `build.bat /s` for a build without launching the window or asking for installation consent.

Use the first-run guide to choose your app language, theme and shortcuts. Press **Ctrl+K** to find a setting or **Ctrl+P** to search commands. Open **Preferences** to change these choices. For a session that prevents Windows changes and hides personal data, use the executable with `--read-only`.

## Project notes

- [Delivery checklist](ROADMAP.md)
- [Engineering handoff](HANDOFF.md)
- [Privacy and control boundaries](docs/architecture/controls.md)

Material Settings is independent of Microsoft. It does not replace the built-in Settings application, register itself as its protocol handler, or collect sign-in details.
