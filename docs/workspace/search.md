# Find a setting by task

Press **Ctrl+K** and type a word such as **brightness**. The results show a name and a path. Arrow keys select a result. Enter opens it and Escape closes the list. Plain text is the default.

Choose the `.*` control beside the field to construct a .NET regular expression. Try `^(Display|Sound)$` in English. Turn case matching on or off and use the test area to see replacements before applying the pattern to the search. The replacement preview never rewrites any setting.

Patterns are limited to 384 characters. The desktop uses a 35 ms match timeout and a separate budget for the whole search. If the expression is invalid, simplify the groups before applying it again. Flags, test text and search results are local to the current session.

The builder is a focused .NET tool. Other engines, expression translation, full debugger traces and cross-file replacement are not available.
