$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot 'src\Generate-Widget.ps1')
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$sources = @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' -File | Select-Object -ExpandProperty FullName)
$sources += (Join-Path $PSScriptRoot '..\PixelDeck\src\UiFades.cs')
$sources += (Join-Path $PSScriptRoot '..\PixelDeck\src\WorldClocks.cs')
$sources += (Join-Path $PSScriptRoot '..\PixelDeck\src\AutomaticIdle.cs')
& $compiler /nologo /optimize+ /target:winexe /platform:x64 /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll ('/out:' + (Join-Path $PSScriptRoot 'PixelDeckSaver.exe')) $sources
if ($LASTEXITCODE -ne 0) { throw 'Screensaver build failed.' }
$catalog = Join-Path $PSScriptRoot 'rainmeter\@Resources\Themes.lua'
$export = Start-Process -FilePath (Join-Path $PSScriptRoot 'PixelDeckSaver.exe') -ArgumentList @('export-themes',('"'+$catalog+'"')) -WindowStyle Hidden -Wait -PassThru
if ($export.ExitCode -ne 0) { throw 'Theme catalog generation failed.' }
$deckResources = Join-Path $PSScriptRoot '..\PixelDeck\@Resources'
if (Test-Path -LiteralPath $deckResources) {
    Copy-Item -LiteralPath $catalog -Destination (Join-Path $deckResources 'Palettes.lua') -Force
    Copy-Item -LiteralPath ([IO.Path]::ChangeExtension($catalog,'json')) -Destination (Join-Path $deckResources 'Palettes.json') -Force
    $icons=Start-Process -FilePath (Join-Path $PSScriptRoot 'PixelDeckSaver.exe') -ArgumentList @('export-weather-icons',('"'+(Join-Path $deckResources 'WeatherIcons')+'"')) -WindowStyle Hidden -Wait -PassThru
    if($icons.ExitCode -ne 0){throw 'Weather icon export failed.'}
}
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'PixelDeckSaver.exe') -Destination (Join-Path $PSScriptRoot 'PixelDeckSaver.scr') -Force
