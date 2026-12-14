# WoW Rallying Cry Util

A Windows desktop utility and WoW Forever addon that notify you when the configured player buff is applied or refreshed. When explicitly enabled, the desktop utility listens for the addon's audio signal and closes the WoW client.

## Quick start

1. Install the `WowRallyingCryUtilAddon` folder into WoW Forever's `Interface\AddOns` directory. See [the addon guide](WowRallyingCryUtilAddon/README.md) for installation details and slash commands.
2. Build the Windows app with the .NET 10 SDK using `dotnet build WowRallyingCryUtil.slnx`, then run it. The .NET 10 Windows Desktop Runtime is required to launch it.
3. Keep the app running with WoW audio routed through the Windows default playback device. Click **Enable WoW closing** only when you want the app to close WoW after detecting the addon signal.

## Important behavior

When closing is enabled, a detected signal makes the app request a normal WoW shutdown. If the client does not exit within five seconds, the app terminates the detected WoW process tree. `/wrctest` also plays the signal, so testing it while closing is enabled can close the client.
