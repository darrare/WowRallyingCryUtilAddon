# WoW Rallying Cry Util

Use this app with the WoW Rallying Cry Util addon to detect the configured buff and optionally close WoW when the addon plays its signal.

## Requirements

- Windows 10 or later
- .NET 10 Windows Desktop Runtime, unless included with your download
- WoW Forever with the included addon installed and enabled
- WoW audio routed through the Windows default playback device

## Install

1. Extract the downloaded ZIP to a folder. Keep the application files together and do not run the app from inside the ZIP.
2. Copy the `WowRallyingCryUtilAddon` folder into WoW Forever's `Interface\AddOns` folder. The addon folder should contain the `.toc`, `.lua`, and `.wav` files.
3. Enable **WoW Rallying Cry Util** in the game's AddOns list and reload the UI if WoW is already running.
4. Run `WowRallyingCryUtil.exe` and leave it open while playing.

## Use

The app monitors audio continuously. Click **Enable WoW closing** when you want it to close WoW after detecting the addon's full signal. Leave closing disabled to monitor without closing the game.

In WoW, `/wrc` displays the current target buff, `/wrcscan` checks whether it is active, `/wrcspell Exact Buff Name` changes the target for the current session, and `/wrctest` plays the signal for testing. Disable WoW closing before using `/wrctest` if you do not want the test to close the game.

## Important

When closing is enabled, the app first requests a normal WoW shutdown. If WoW does not exit within five seconds, the app terminates the detected WoW process tree. Save your work before enabling this feature.
