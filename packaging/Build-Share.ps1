param([Parameter(Mandatory=$true)][string]$Stage,[Parameter(Mandatory=$true)][string]$Archive)
$ErrorActionPreference='Stop'
if(Test-Path -LiteralPath $Stage){throw 'Choose a new, empty task-owned staging path.'}
$project=Split-Path $PSScriptRoot
$coreResources=Join-Path $project 'outputs/PixelDeck/@Resources'
foreach($name in @('PixelDeck.exe','PixelDeck.Restart.exe')){
    if(-not(Test-Path -LiteralPath (Join-Path $coreResources $name) -PathType Leaf)){throw 'Build Pixel Deck Core before packaging its installer.'}
}
New-Item -ItemType Directory -Path $Stage | Out-Null
$stageRoot=(Resolve-Path -LiteralPath $Stage).Path
$root=Join-Path $stageRoot 'PixelDeck';New-Item -ItemType Directory -Path $root | Out-Null
foreach($product in @('PixelDeck','PixelDeckSaver')){Copy-Item -LiteralPath (Join-Path $project ('outputs/'+$product)) -Destination (Join-Path $root $product) -Recurse}
@('[Variables]','NoBackground=0','BackgroundOpacity=86','DocksVersion=0','NowPlayingMode=0','NowPlayingHeight=160','Separators=0') | Set-Content -LiteralPath (Join-Path $root 'PixelDeck/@Resources/Layout.inc') -Encoding UTF8
foreach($name in @('Install.ps1','Setup.cmd','START-HERE.md','AGENTS.md','setup-profile.example.json')){Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination (Join-Path $root $name)}
foreach($product in @('PixelDeck','PixelDeckSaver')){[IO.File]::WriteAllText((Join-Path $root ($product+'/README.md')),"# Pixel Deck`r`n`r`nSee ../START-HERE.md for installation, configuration and dependency information.`r`n")}
$deps=Join-Path $root 'Dependencies';New-Item -ItemType Directory -Path $deps | Out-Null
foreach($name in @('AppVolume.dll','WebNowPlaying.dll','AppVolume-source-1.2.3.zip','WebNowPlaying-source-2.0.7.zip','AppVolume-LICENSE.txt','WebNowPlaying-LICENSE.txt','SOURCES.md')){Copy-Item -LiteralPath (Join-Path $PSScriptRoot ('dependencies/'+$name)) -Destination $deps}
# Treat personal state and temporary QA as release failures, not ignore rules.
$bad=Get-ChildItem -LiteralPath $root -Recurse -File | Where-Object {$relative=$_.FullName.Substring($root.Length+1);$_.Name -match '^(Status\.cache|Settings\.json|Cities\.json|Weather\.json|Clock\.json|TextFiles\.json|UiScaleMap\.inc|CrispRendering\.json|work-displays\.json)$' -or $relative -match '(^|[\\/])(work|tests|qa|PixelCache)[\\/]'}
if($bad){throw ('Personal or QA material in package: '+($bad.Name -join ', '))}
$config=Get-Content -LiteralPath (Join-Path $root 'PixelDeck/@Resources/Config.json') -Raw | ConvertFrom-Json
if(@($config.outputs).Count -or @($config.inputs).Count -or @($config.services).Count -or @($config.scripts).Count -or $config.discordPath){throw 'Distribution favorites are not empty.'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
if(Test-Path -LiteralPath $Archive){throw 'Remove the previous task-owned archive after verifying its replacement inputs.'}
[IO.Compression.ZipFile]::CreateFromDirectory($stageRoot,[IO.Path]::GetFullPath($Archive),[IO.Compression.CompressionLevel]::Optimal,$false)
Get-Item -LiteralPath $Archive | Select-Object FullName,Length
