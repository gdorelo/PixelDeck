# Pixel Deck Saver

Version2.1.0. See the repository README for build/asset requirements and packaging/START-HERE.md for installation and personal setup.

The saver renders a clock, date, current weather and seven-day forecast. Coverage is All Screens or Main + Others Off. The latter uses per-monitor DDC/CI standby without disconnecting displays. Screens Off uses Windows standby while background jobs continue. Startup input has a two-second grace period. A new installation leaves automatic startup opt-in; the delay and selected mode are configurable in Personal setup.

The bounded exit recovery restores missing Wallpaper Engine web renderers, or recovers a Windows-confirmed crash matching the captured engine. It preserves wallpaper choices, skips unexplained closes/replacements and does not restart Explorer or services. Existing physical standby/wake recovery passed; the new automatic idle fallback still needs its natural ten-minute acceptance retest.

Weather and city search use Open-Meteo with on-screen attribution. A new user starts with a London placeholder and can add/select their own cities. Saved selections and caches stay under the user's local application data and are excluded from Git. The clock uses local Windows time independently of the selected weather city's timezone.

Build.ps1 compiles the saver and exports theme palettes and original weather icons for Core. Use the root build/package workflow for a coordinated installation. The saver-only installer registers the selected screen saver for the current user; run it deliberately rather than as a compilation test.
