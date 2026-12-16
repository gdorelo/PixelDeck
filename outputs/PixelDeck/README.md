# Pixel Deck Core

Version 0.18.1. See the repository README for build and asset requirements, and packaging/START-HERE.md for installation and personal setup.

This folder contains the C# helper, Rainmeter skins, Lua controllers, original pixel glyph generators and monitor/script launchers. Rebuild Saver before Core. The top-level Build.ps1 handles this order without installing anything.

Fresh device, service and script favorites are empty. Existing installations retain their own choices. Configure favorites and appearance from a dock gear > Personal setup. Imported legacy icon/font assets and compiled helpers are excluded from the public repository.

Routine controls include audio default switching, Discord accessibility actions, normal start/stop for favorite services/apps, explicit scripts, monitor layouts, weather, clocks and media controls. Main/All layouts use three Escape taps within ten seconds for a silent restore. Screens Off and Wallpaper Engine recovery are described in the repository README and Saver source.

Pixel rendering uses whole-pixel geometry and nearest-neighbor sprite cache assets. Setup enables native Rainmeter DPI rendering by default and retains an existing opt-out. The Aa menu switches modes even if Rainmeter started with its own native rendering setting. Text, borders, themes, sizing, separators, docking and hover chrome share suite controllers.

Changing crisp rendering uses a short-lived, windowless restart helper launched by Rainmeter directly. It survives the RunCommand job being closed and clears the inherited compatibility environment so the new Rainmeter process uses its saved rendering setting. Build and update both PixelDeck.exe and PixelDeck.Restart.exe together.
