# WoW Rallying Cry Util

This Windows desktop application listens for the signal sound played by the WoW Rallying Cry Util addon. When **Enable WoW closing** is turned on, it closes detected WoW clients after recognizing the complete signal sequence.

## Requirements

- Windows 10 or later
- .NET 10 Windows Desktop Runtime (unless the release was published as self-contained)
- The WoW Rallying Cry Util addon installed and enabled in WoW Forever
- WoW audio routed through the Windows default playback device

## Install and run

1. Extract the complete application download to a folder. Keep all files together; do not run the executable from inside the ZIP archive.
2. Install the `WowRallyingCryUtilAddon` folder separately into WoW Forever's `Interface\AddOns` folder. Ensure the addon folder contains its `.toc`, `.lua`, and `.wav` files, then enable it in-game.
3. Run `WowRallyingCryUtil.exe` and leave it open while playing.
4. Confirm the app reports that audio monitoring is active. Click **Enable WoW closing** only when you want the app to close WoW after the addon signal is detected.
5. In WoW, use `/wrctest` to test the audio bridge. Disable WoW closing before testing if you do not want the test to close the client.

## Important safety information

When enabled, the application first requests a normal WoW shutdown. If the client does not exit within five seconds, the app terminates the detected WoW process tree. Save your work and disable WoW closing whenever you do not want this behavior.

The app only detects the audio signal; the addon is responsible for identifying and responding to the configured buff. See the repository's `WowRallyingCryUtilAddon/README.md` for addon commands and troubleshooting.

## Publish for release

From the `WowRallyingCryUtil` project folder, run:

```powershell
dotnet publish WowRallyingCryUtil.csproj -c Release -r win-x64 --self-contained false
```

Package the complete contents of `bin\Release\net10.0-windows\win-x64\publish` together. This folder includes this README. Users must install the .NET 10 Windows Desktop Runtime to run a framework-dependent publish.
