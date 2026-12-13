# Verify the build

Run `build.bat /s --test` from the project folder. A passing run checks required pages, links, language fields, lookup, history, preferences and simulated setting changes. The tests reject invalid expressions and unexpected data, stale writes, failed writes and mismatched readbacks.

The window test host loads the actual application assembly, drives WPF automation peers and renders the running visual tree at 96 DPI. It uses a separate verification profile with writes to device controls blocked. Window tests require an isolated desktop. The normal build never launches one automatically.

An automated navigation result demonstrates the internal page, not activation of a separate Windows page. Live operating-system writes, other hardware, physical touchscreen use and fresh-install behavior need separate tests.
