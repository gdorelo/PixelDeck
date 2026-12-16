# Pixel Deck

Pixel widgets for Windows: clock, world times, seven-day weather, media controls and visualizers, Discord, audio-device favorites, services/apps, scripts, monitor layouts and system usage.

Extract this whole ZIP to a local folder. Install and start **64-bit Rainmeter4.5 or later** from https://www.rainmeter.net/ . Run **Setup.cmd**. No administrator rights are needed for Pixel Deck setup. Windows may enforce a PowerShell execution policy; use Codex with the instructions below if it blocks the script rather than changing machine policy.

The Personal setup window walks through outputs, inputs, services/apps, weather cities, world clocks, scripts, storage drives, appearance and automatic screensaver choices. Favorites start empty. London is only a weather placeholder. Adding a service or script never runs it. Existing Pixel Deck preferences are preserved during installation.

You can return to **dock gear > Personal setup** at any time. Audio and services also have their own dots menus; Weather has hover arrows and an add-city control. Clock dots > Add / edit time zones accepts any Windows time zone, up to six secondary clocks. System dots selects storage drives. The palette icon offers eight themes; background icon > Solidity accepts0–100%. Aa controls75/100/125 sizing, monitor fitting, alignment and Crisp Pixel Rendering. Crisp rendering defaults to on. Setup restarts Rainmeter only when it needs to switch modes, and any saved opt-out is kept on update. The Aa toggle affects Rainmeter for the current Windows user, including other skins.

## Install with Codex or ChatGPT

Open this extracted folder in Codex, or attach AGENTS.md, this guide and setup-profile.example.json to your computer-capable ChatGPT session. Say:

```text
Install Pixel Deck on this computer. Read AGENTS.md and START-HERE.md, inventory my local devices/services/displays/time zones, then ask me which choices I want. Build and validate my setup profile before applying it. Keep existing settings, do not run services or scripts as setup tests, and ask before an actual screen-power or monitor-layout test.
```

Agents can run `Install.ps1 -CheckOnly` for the installation plan, then `Install.ps1 -NoWizard` to install. Use the installed helper's `setup inventory`, `setup validate <profile.json>` and `setup apply <profile.json>` commands. The example profile is intentionally empty; fill only choices the recipient requested. A `config` object replaces that recipient's favorite lists; omit it when preserving them. Set `automatic` explicitly only after choosing auto start. `minutes` configures the Windows saver and must be paired with the recipient's explicit `automatic` choice. The primary clock always follows the PC's own time zone.

## Music and optional integrations

The package includes the same verified64-bit AppVolume1.2.3 and WebNowPlaying2.0.7 DLLs used by this build. Existing installed DLLs are preserved. Unmodified upstream source archives, source URLs and license notices are in Dependencies. Rainmeter supplies the other plugins.

WebNowPlaying needs a browser extension or compatible Spotify desktop adapter to provide track data. Follow https://wnp.keifufu.dev/quickstart . Spotify volume/mute controls use its Windows audio session; a missing session displays `--`. No Spotify account token or adapter modification is included or installed automatically. Discord controls require Discord's accessible voice controls; Disconnect uses a one-time keybind configured from Personal setup.

## Screensaver and monitor controls

Auto start uses your chosen Windows saver delay plus a low-frequency Rainmeter fallback if Windows fails to launch it. Rainmeter must remain running for the fallback. Native input, a running saver or a locked desktop prevents an inappropriate launch. A secure Windows saver remains under Windows control; the fallback does not bypass its sign-in requirement. Manual Start is in Screen Modes. Automatic mode is opt-in on a fresh installation. No power plan, security or lock setting is changed by setup.

Main and All monitor-layout buttons save/restore this PC's own layout. Three separate Escape taps within ten seconds undo a change. Screens Off affects monitor power while background work continues. Main + Others Off coverage requires DDC/CI support. Don't test these actions during active remote work without choosing to do so.

## Your data and updates

Your favorites/layout live in the installed skin's @Resources/Config.json and Layout.inc. Weather/saver choices live in %LOCALAPPDATA%/PixelDeckSaver; clocks and rendering state live in %LOCALAPPDATA%/PixelDeck. None of the sender's devices, services, monitor identities, personal cities, accounts or cache files are in this package. Keep CrispRendering.json if it exists so Pixel Deck can restore the original Rainmeter DPI setting.

The package includes PixelDeck and PixelDeckSaver source and their Build.ps1 scripts for agent customization. Rebuild Saver first, then Core. Preserve your local configuration when updating. Windows-only; no macOS/Linux installer is supplied.
