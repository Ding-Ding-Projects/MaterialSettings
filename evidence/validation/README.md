# Initial route verification

The first full navigation run used the source subsequently published as commit 38fda16, before later additions. The test host loaded the WPF assembly, activated each category and used search results to open 220 distinct pages. All 242 actions and assertions completed. [The recorded count](first-route-overflow-count.txt) is the number of observed pages whose measured wrapping text requested more height than it received.

This check cannot prove every control fits on every screen. The use of the visual tree also does not establish external Windows page activation or successful live setting changes.
