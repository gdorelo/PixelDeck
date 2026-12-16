param([Parameter(Mandatory=$true)][string]$Resources)
$ErrorActionPreference='Stop'
$source=(Resolve-Path -LiteralPath $Resources).Path
$project=Split-Path $PSScriptRoot
$core=Join-Path $project 'outputs\PixelDeck\@Resources'
$assets=@('Fonts\5x5_rounded.ttf','Icons\broadcast.png','Icons\database.png','Icons\deafen.png','Icons\discord.png','Icons\game.png','Icons\microphone.png','Icons\monitor.png','Icons\network.png','Icons\plex.png','Icons\script.png','Icons\scripts.png','Icons\server.png','Icons\work.png')
foreach($asset in $assets){if(-not(Test-Path -LiteralPath (Join-Path $source $asset) -PathType Leaf)){throw ('Missing local asset: '+$asset)}}
foreach($asset in $assets){
    $from=Join-Path $source $asset
    $to=Join-Path $core $asset
    New-Item -ItemType Directory -Path (Split-Path $to) -Force | Out-Null
    if([IO.Path]::GetFullPath($from) -ne [IO.Path]::GetFullPath($to)){Copy-Item -LiteralPath $from -Destination $to}
}
$fontTarget=Join-Path $project 'outputs\PixelDeckSaver\rainmeter\@Resources\Fonts\5x5_rounded.ttf'
New-Item -ItemType Directory -Path (Split-Path $fontTarget) -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $source 'Fonts\5x5_rounded.ttf') -Destination $fontTarget
Write-Output 'Imported the named local assets only. They are excluded from Git. Review their rights before redistributing a complete build.'
