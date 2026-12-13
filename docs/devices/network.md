# Identify an adapter and check IP properties

In **Network & internet**, choose **Wi-Fi** or **Ethernet** for a filtered view. Open **Hardware and connection properties** for all non-loopback interfaces. Expand an adapter to inspect the gateway, DNS servers, DHCP server, address prefixes and IPv4 MTU when available. Link state describes the interface and does not establish Internet access.

## Check whether the connection is metered

Open **Network status**. The **Internet profile at refresh** card reads the cost classification reported by Windows for its preferred connection. **Unmetered**, **Metered · fixed allowance** and **Metered · pay per byte** describe the Windows cost category. **Metering unknown** means no usable classification was returned. When Windows reports roaming, background restrictions or a data limit warning, the card shows those separately.

Choose **Refresh** on the card after changing connections. The time above the readings identifies the request that selected the profile. A connection switch does not silently transfer its usage to a newer connection. The card reads current state without changing the metered connection switch. Windows can choose a different profile when several adapters are active.

## Compare usage periods

1. Open **Advanced network settings → Data usage**. The default period is seven days.
2. Use **Usage period** to choose one, seven or thirty days. With a keyboard, open the list with Alt+Down, choose a period with the arrow keys and confirm with Enter. Changing the selection requests a fresh reading.
3. Check the displayed Eastern time range and compare **Received**, **Sent** and **Total** for that profile. The range ends at the last completed hour. It covers 24, 168 or 720 elapsed hours, including across daylight saving changes. Units use powers of 1024.
4. Choose **Refresh** to read the current profile again. Each reading replaces the previous result.

The totals cover only the recorded intervals returned by Windows. A shorter result is marked **Partial history**. Even when every interval is returned, accounting may lag or earlier records may be incomplete. An empty result is shown as unavailable, never converted to zero. If the computer is offline, reconnect and refresh. If the provider cannot supply history, try a shorter period. Check your provider for billing and Windows Settings for per-application usage.

The separate **Interface details** list shows cumulative counters for each adapter. They can reset, and virtual adapters can count overlapping traffic. They are independent of the period selector. Dial-up shows PPP and SLIP interfaces, including other connections using those protocols.

## Privacy and verification

Privacy mode and read-only mode skip the queries and hide the controls. The cost and history cards never request a network name, address, location or application identifier. They use local Windows records and send no probe traffic. No permission request or setting change is needed.

Refresh after reconnecting. Compare IP values with Windows connection properties. The panel does not transmit test traffic, change DNS, alter adapter state or access saved wireless passwords. Keep connection details out of shared images.

See the Windows documentation for the [current profile](https://learn.microsoft.com/en-us/uwp/api/windows.networking.connectivity.networkinformation.getinternetconnectionprofile), [connection cost types](https://learn.microsoft.com/en-us/uwp/api/windows.networking.connectivity.networkcosttype) and [estimated usage history](https://learn.microsoft.com/en-us/uwp/api/windows.networking.connectivity.connectionprofile.getnetworkusageasync).
