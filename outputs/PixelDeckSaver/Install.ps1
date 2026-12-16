param([Nullable[int]]$IdleMinutes)
$ErrorActionPreference='Stop'
$appRoot=Join-Path $env:LOCALAPPDATA 'PixelDeckSaver'
$skinRoot=Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Rainmeter\Skins\PixelDeckSaver'
$rainmeter=Get-Process -Name Rainmeter -ErrorAction Stop | Select-Object -First 1
if (Get-Process -Name PixelDeckSaver -ErrorAction SilentlyContinue) { throw 'Close the PixelDeck cover before updating.' }
$existing=Test-Path -LiteralPath $skinRoot
if ($existing) { & $rainmeter.Path '!DeactivateConfig' 'PixelDeckSaver' }
New-Item -ItemType Directory -Path $appRoot -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'PixelDeckSaver.exe') -Destination $appRoot -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'PixelDeckSaver.scr') -Destination $appRoot -Force
New-Item -ItemType Directory -Path $skinRoot -Force | Out-Null
Copy-Item -Path (Join-Path $PSScriptRoot 'rainmeter\*') -Destination $skinRoot -Recurse -Force
if (-not $existing) { & $rainmeter.Path '!RefreshApp'; Start-Sleep -Milliseconds 500 }
$layoutPath=Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Rainmeter\Skins\PixelDeck\@Resources\Layout.inc'
$docked=(Test-Path -LiteralPath $layoutPath) -and ([IO.File]::ReadAllText($layoutPath) -match '(?m)^ScreenModesDocked=1\s*$')
if($docked){& $rainmeter.Path '!CommandMeasure' 'Dashboard' 'RefreshSuite()' 'PixelDeck'}else{& $rainmeter.Path '!ActivateConfig' 'PixelDeckSaver' 'Saver.ini'}
if (-not $existing) { & $rainmeter.Path '!Move' '60' '780' 'PixelDeckSaver' }
if (-not $existing -or $null -ne $IdleMinutes) {
    $delay=if ($null -ne $IdleMinutes) { $IdleMinutes } else { 15 }
    $configure=Start-Process -FilePath (Join-Path $appRoot 'PixelDeckSaver.exe') -ArgumentList @('idle',"$delay") -WindowStyle Hidden -Wait -PassThru
    if ($configure.ExitCode -ne 0) { throw 'The screensaver could not configure the Windows idle timer.' }
    $configure=Start-Process -FilePath (Join-Path $appRoot 'PixelDeckSaver.exe') -ArgumentList @('idle','on') -WindowStyle Hidden -Wait -PassThru
    if ($configure.ExitCode -ne 0) { throw 'The screensaver could not enable automatic start.' }
}
if(-not$docked){& $rainmeter.Path '!CommandMeasure' 'Widget' 'Read()' 'PixelDeckSaver'}
