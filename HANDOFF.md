# Engineering handoff

This is a new WPF project. The approved target is the Windows 11 Settings hierarchy with a Material Design 3 interface. The current implementation includes the navigation catalog, the native provider layer, display and personalization views, local preferences, search, first-run setup and the WPF shell. Native write tests use isolated providers. Live-device mutation, full interface coverage and distribution remain unverified.

Read [the control contract](docs/architecture/controls.md) before adding platform calls. Use the [checklist](ROADMAP.md) to distinguish work in progress from verified behavior.
