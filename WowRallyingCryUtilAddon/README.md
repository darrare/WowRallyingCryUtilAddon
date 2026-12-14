# WoW Rallying Cry Util

## Install the addon

Copy `WowRallyingCryUtilAddon` into WoW Forever's `Interface\AddOns` folder. The installed addon folder must contain the `.toc`, `.lua`, and `WowRallyingCryUtilSignal.wav` files. The addon TOC targets WoW Forever interface `16001`. Enable the addon at the character-selection screen and reload the UI after replacing its files.

The addon listens for `UNIT_AURA` updates on the player and compares added or refreshed auras against the exact configured buff name. It plays the distinctive signal whenever the target is applied or refreshed. The default target is `Rallying Cry of the Dragonslayer`.


## Use the listener

1. Run the Windows app and click **Enable WoW closing** only when you want the app to close the client after detecting the signal.
2. Keep WoW audio enabled on the Windows default playback device.
3. In WoW, use `/wrctest` to verify the sound bridge. If closing is enabled and WoW is running, the test signal closes the client.

## Test aura detection and slash commands

When the addon loads, it prints its name and available commands in chat. Check this first; if it does not appear, verify the installed folder name is `WowRallyingCryUtilAddon` and that the folder contains the matching TOC, Lua, and WAV files, then reload the UI with `/reload`.

- `/wrc` or `/wrcstatus` confirms the addon loaded and prints the current target.
- `/wrcscan` or `/wrccheck` checks whether the configured buff is currently active.
- `/wrcspell Blessing of Might` sets a test buff name to watch and immediately checks current auras. The default target is `/wrcspell Rallying Cry of the Dragonslayer`.
- `/wrctest` plays the signal without checking for a buff.

If a slash command is recognized, WoW consumes it and prints results or a diagnostic message in chat. A target change lasts until the addon is reloaded or the client restarts; the default Rallying Cry target is restored then.
