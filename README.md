# Pixel Deck

A pixel-art Rainmeter control deck and multi-monitor screensaver for Windows. Core **0.18.1**, Saver **2.1.1**.

Pixel Deck puts everyday controls into compact widgets that can live in up to four resizable docks or float independently. Themes, sizing, alignment, panel opacity and hover controls follow the suite across modes.

- Local clock plus six configurable, DST-aware world clocks.
- Current weather, seven-day forecasts and saved cities through Open-Meteo.
- Now Playing with media controls, click-to-mute volume, optional artwork and three lightweight visualizers.
- Discord microphone, deafen and disconnect controls.
- Favorite audio inputs/outputs, Windows services, apps and scripts.
- Main/all monitor layouts, a screensaver or Screens Off, and configurable automatic idle startup.
- CPU, RAM, network and selected drive-space rows.
- Text Files remembers saved tabs and the selected file. Hover for Open, New, Edit, Refresh and text size. Open shows just the picker. Edit directly in the widget. Ctrl+S or Save writes the file. Ctrl+Shift+S saves a separate copy. Ctrl+Shift+R asks before discarding edits and reloading the disk version. Click or drag the scrollbar to navigate. A− and A+ adjust the reader from 5 to 16. The x closes a tab. Unsaved drafts are protected by Windows for the current user under %LOCALAPPDATA%/PixelDeck/TextDrafts and restored when you reopen the file. Saving clears the draft. It accepts UTF-8 and UTF-16 files up to 2 MB, with explicit Save and Save As.
- Whisper connects to an optional running Local Whisper companion. The bottom grip resizes both Whisper and Text Files. Dictate saves recognized text locally in `~/Whisper Transcripts/Dictations`. Use Open beside Copy to load the saved transcript in Text Files. Click its timestamp to locate the file or Copy to put its text on the clipboard. Ctrl+Alt+Space keeps direct typing. Call asks for a playback device, File opens a recording picker and History opens the local transcript folder. The widget shows Offline without the companion.
- Companion developers can copy `outputs/PixelDeck/src/whisper_bridge.py` into the Windows Python app with pywin32. Create one `DeckBridge` on startup. On each UI tick call `bridge.poll(mode, foreground_hwnd, toggle, record, choose)` and `bridge.publish(mode, elapsed_seconds, rms_levels)`. The modes are Ready, Dictating, Recording call and Transcribing. For a zero target, call `bridge.save_dictation(text)` at recognition completion instead of typing. The widget receives status, elapsed time, levels and a timestamp, never transcript content. The recognizer, model, recordings and transcripts are separate from this repository.
- Eight global themes, three size presets, transparent mode and 0–100% panel solidity.

## Build from source

Requires 64-bit Windows with the .NET Framework 4.x compiler. Installation additionally requires [64-bit Rainmeter 4.5 or later](https://www.rainmeter.net/). PowerShell builds use the compiler shipped with Windows; no account credentials or API keys are required.

```powershell
# Build helpers and generated skins without installing or controlling anything.
.\Build.ps1 -SourceOnly
```

This public repository excludes the legacy Windows icon files, Plex icon and reused 5x5 Rounded font because their redistribution terms were not verified. Source-only builds prove compilation and generation; they are not a complete visual installation. The original pixel glyphs, weather artwork and their generators are included. See [asset and dependency notes](THIRD-PARTY-NOTICES.md).

To make a complete local build, supply those assets from an existing Pixel Deck resource folder that you are entitled to use:

```powershell
.\tools\Import-LocalAssets.ps1 -Resources 'C:\path\to\PixelDeck\@Resources'
.\Build.ps1
```

The import reads only the named font/icon files. Personal settings, device IDs, services, cities, monitor layouts and caches are not imported. Imported assets and compiled executables remain excluded from Git.

## Install and personalize

After a complete local build, make an installer folder and ZIP:

```powershell
.\packaging\Build-Share.ps1 -Stage 'C:\PixelDeck-build\stage' -Archive 'C:\PixelDeck-build\PixelDeck.zip'
```

Use new paths for staging and the archive. Extract the ZIP, start Rainmeter and run **Setup.cmd**. The package's [START-HERE guide](packaging/START-HERE.md) and [agent setup instructions](packaging/AGENTS.md) walk through installation and configuration. The dock gear > **Personal setup** offers the same choices for ongoing edits. Crisp Pixel Rendering defaults to on. Updates keep a saved opt-out, and the Aa menu can change the setting later.

WebNowPlaying needs a compatible browser extension or Spotify adapter, configured separately. Discord Disconnect requires its one-time keybind setup. Services may require normal Windows administrator approval. Adding a favorite does not execute it.

Screens Off keeps background jobs running without locking Windows or disconnecting monitors. Use manual power, service, audio and display actions deliberately. Do not exercise those actions as unattended installation tests.

## Verification and current limits

The 0.18 build passed idle/configuration cases, profile transaction checks, native dialog value/layout checks, Lua generation, theme/opacity checks, archive privacy review and a preserving installer update on the development PC. Prior physical Screens Off and Wallpaper Engine recovery checks passed. The new idle fallback's natural ten-minute acceptance retest remains pending. A different PC still needs its own visible layout, audio, dependency and idle validation.

Fresh defaults contain empty device/service/script favorites and a London weather placeholder. Configure your own choices. Keep personal profiles, runtime state, screenshots and diagnostic output outside this repository.

## Source layout

`outputs/PixelDeck` contains the core helper, Rainmeter skins and generators. `outputs/PixelDeckSaver` contains the saver, shared weather rendering and screen-mode widget. `packaging` contains the installer workflow, clean defaults, media dependencies and their notices/source archives. `Build.ps1` builds Saver first and Core second without installing them.

No repository-wide open-source license has been selected yet. Third-party components retain their own licenses. This is an independent project; product names identify integrations and do not imply endorsement.
