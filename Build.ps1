param([switch]$SourceOnly)
$ErrorActionPreference='Stop'
$resources=Join-Path $PSScriptRoot 'outputs\PixelDeck\@Resources'
New-Item -ItemType Directory -Path (Join-Path $resources 'Icons') -Force | Out-Null
if(-not $SourceOnly){
    $assets=@('Fonts\5x5_rounded.ttf','Icons\broadcast.png','Icons\database.png','Icons\deafen.png','Icons\discord.png','Icons\game.png','Icons\microphone.png','Icons\monitor.png','Icons\network.png','Icons\plex.png','Icons\script.png','Icons\scripts.png','Icons\server.png','Icons\work.png')
    $missing=@($assets | Where-Object {-not(Test-Path -LiteralPath (Join-Path $resources $_) -PathType Leaf)})
    if($missing.Count){throw 'A full visual build needs local assets. Read THIRD-PARTY-NOTICES.md and run tools\Import-LocalAssets.ps1, or use -SourceOnly for compilation.'}
}
& (Join-Path $PSScriptRoot 'outputs\PixelDeckSaver\Build.ps1')
& (Join-Path $PSScriptRoot 'outputs\PixelDeck\Build.ps1')
Write-Output $(if($SourceOnly){'Source-only build complete. No installation or live controls were run. Import the documented local assets before packaging.'}else{'Pixel Deck build complete. Use packaging\Build-Share.ps1 to create a local installer.'})
