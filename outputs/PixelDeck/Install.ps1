param([Nullable[int]]$X,[Nullable[int]]$Y,[switch]$Crisp)
$ErrorActionPreference='Stop'
$rainmeterProcess=Get-Process -Name Rainmeter -ErrorAction Stop | Select-Object -First 1
$rainmeterExe=$rainmeterProcess.Path
$settingsFile=Join-Path $env:APPDATA 'Rainmeter\Rainmeter.ini'
$portableSettings=Join-Path (Split-Path $rainmeterExe) 'Rainmeter.ini'
if(Test-Path -LiteralPath $portableSettings){$settingsFile=$portableSettings}
$settings=Get-Content -LiteralPath $settingsFile -Raw
$skinsBase=Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Rainmeter\Skins'
$skinMatch=[regex]::Match($settings,'(?mi)^SkinPath=(.+)$');if($skinMatch.Success){$skinsBase=[Environment]::ExpandEnvironmentVariables($skinMatch.Groups[1].Value.Trim())}
$skinRoot=Join-Path $skinsBase 'PixelDeck'
$existed=Test-Path -LiteralPath $skinRoot
$oldSection=[regex]::Match($settings,'(?ms)^\[PixelDeck\]\r?\n(.*?)(?=^\[|\z)').Groups[1].Value
if (-not $PSBoundParameters.ContainsKey('X')) { $match=[regex]::Match($oldSection,'(?m)^WindowX=(-?\d+)'); $X=if($match.Success){[int]$match.Groups[1].Value}else{1000} }
if (-not $PSBoundParameters.ContainsKey('Y')) { $match=[regex]::Match($oldSection,'(?m)^WindowY=(-?\d+)'); $Y=if($match.Success){[int]$match.Groups[1].Value}else{80} }
$layoutFile=Join-Path $skinRoot '@Resources\Layout.inc'
if(Test-Path -LiteralPath $layoutFile){$layoutText=[IO.File]::ReadAllText($layoutFile)
    if(-not$PSBoundParameters.ContainsKey('X')){$stored=[regex]::Match($layoutText,'(?m)^DeckX=(-?\d+)');if($stored.Success){$X=[int]$stored.Groups[1].Value}}
    if(-not$PSBoundParameters.ContainsKey('Y')){$stored=[regex]::Match($layoutText,'(?m)^DeckY=(-?\d+)');if($stored.Success){$Y=[int]$stored.Groups[1].Value}}
}
Add-Type -AssemblyName System.Windows.Forms
$workArea=[Windows.Forms.Screen]::PrimaryScreen.WorkingArea
if(-not $existed -or $PSBoundParameters.ContainsKey('X')) { $X=[math]::Max($workArea.Left,[math]::Min([int]$X,$workArea.Right-1020)) }
if(-not $existed -or $PSBoundParameters.ContainsKey('Y')) { $Y=[math]::Max($workArea.Top,[math]::Min([int]$Y,$workArea.Bottom-766)) }
$moduleNames=@('Discord','Audio','Services','Actions','Clock','Weather','NowPlaying','System','TextFiles','Whisper')
$newSystem=-not(Test-Path -LiteralPath (Join-Path $skinRoot 'Modules\System'))
$newWhisper=-not(Test-Path -LiteralPath (Join-Path $skinRoot 'Modules\Whisper'))
$newTextFiles=-not(Test-Path -LiteralPath (Join-Path $skinRoot 'Modules\TextFiles'))
$newModules=-not (Test-Path -LiteralPath (Join-Path $skinRoot 'Modules'))
$newTooltip=-not (Test-Path -LiteralPath (Join-Path $skinRoot 'Tooltip'))
$newDocks=-not (Test-Path -LiteralPath (Join-Path $skinRoot 'Docks'))
if ($existed) {
    if(-not$newDocks){foreach($dockId in 2..4){$dockConfig='PixelDeck\Docks\Dock'+$dockId;$section=[regex]::Match($settings,'(?ms)^\['+[regex]::Escape($dockConfig)+'\]\r?\n(.*?)(?=^\[|\z)').Groups[1].Value;if($section -match '(?m)^Active=[1-9]'){& $rainmeterExe '!DeactivateConfig' $dockConfig}}}
    $saverSection=[regex]::Match($settings,'(?ms)^\[PixelDeckSaver\]\r?\n(.*?)(?=^\[|\z)').Groups[1].Value;if($saverSection -match '(?m)^Active=[1-9]'){& $rainmeterExe '!DeactivateConfig' 'PixelDeckSaver'}
    & $rainmeterExe '!DisableMeasure' 'Dashboard' 'PixelDeck'
    & $rainmeterExe '!DeactivateConfig' 'PixelDeck'
    if(-not $newTooltip) { & $rainmeterExe '!DeactivateConfig' 'PixelDeck\Tooltip' }
    if (-not $newModules) { foreach($name in $moduleNames) {
        $section=[regex]::Match($settings,'(?ms)^\['+[regex]::Escape('PixelDeck\Modules\'+$name)+'\]\r?\n(.*?)(?=^\[|\z)').Groups[1].Value
        if($section -match '(?m)^Active=[1-9]') { & $rainmeterExe '!DeactivateConfig' ('PixelDeck\Modules\'+$name) }
    } }
    Start-Sleep -Milliseconds 300
    $deadline=[DateTime]::UtcNow.AddSeconds(8)
    $helperPath=Join-Path $skinRoot '@Resources\PixelDeck.exe'
    do {
        $busy=@(Get-Process -Name PixelDeck -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $helperPath })
        if($busy.Count -eq 0) { break }
        Start-Sleep -Milliseconds 100
    } while([DateTime]::UtcNow -lt $deadline)
    if($busy.Count -gt 0) { throw 'Close the PixelDeck dialog before updating the suite.' }
}
New-Item -ItemType Directory -Path $skinRoot -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'PixelDeck.ini') -Destination (Join-Path $skinRoot 'PixelDeck.ini') -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'README.md') -Destination (Join-Path $skinRoot 'README.md') -Force
$targetResources=Join-Path $skinRoot '@Resources'
& (Join-Path $PSScriptRoot '@Resources\PixelDeck.exe') 'layout-policy'
if($LASTEXITCODE -ne 0){throw 'Suite movement policy could not be applied.'}
New-Item -ItemType Directory -Path $targetResources -Force | Out-Null
$sourceResources=Join-Path $PSScriptRoot '@Resources'
$existingConfig=Join-Path $targetResources 'Config.json'
if(Test-Path -LiteralPath $existingConfig) {
    $preferences=Get-Content -LiteralPath $existingConfig -Raw | ConvertFrom-Json
    if(-not $preferences.schemaVersion -or $preferences.schemaVersion -lt 3) {
        if(-not($preferences.PSObject.Properties.Name -contains 'switchInputCommunications')){$preferences | Add-Member -NotePropertyName switchInputCommunications -NotePropertyValue $true}
        $preferences | Add-Member -NotePropertyName schemaVersion -NotePropertyValue 3 -Force
        $preferences | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $existingConfig -Encoding UTF8
    }
}
foreach ($sourceItem in Get-ChildItem -LiteralPath $sourceResources -Recurse -File) {
    $relative=$sourceItem.FullName.Substring($sourceResources.Length+1)
    $targetItem=Join-Path $targetResources $relative
    if ($relative -in @('Config.json','Layout.inc') -and (Test-Path -LiteralPath $targetItem)) { continue }
    # Rainmeter can keep a font mapped after its skins unload.
    if ($sourceItem.Extension -in @('.ttf','.otf') -and (Test-Path -LiteralPath $targetItem)) {
        if ((Get-FileHash -LiteralPath $sourceItem.FullName).Hash -eq (Get-FileHash -LiteralPath $targetItem).Hash) { continue }
    }
    New-Item -ItemType Directory -Path (Split-Path $targetItem) -Force | Out-Null
    Copy-Item -LiteralPath $sourceItem.FullName -Destination $targetItem -Force
}
$targetModules=Join-Path $skinRoot 'Modules'
New-Item -ItemType Directory -Path $targetModules -Force | Out-Null
$sourceModules=Join-Path $PSScriptRoot 'Modules'
foreach($moduleFile in Get-ChildItem -LiteralPath $sourceModules -Recurse -File) {
    $targetFile=Join-Path $targetModules $moduleFile.FullName.Substring($sourceModules.Length+1)
    New-Item -ItemType Directory -Path (Split-Path $targetFile) -Force | Out-Null
    Copy-Item -LiteralPath $moduleFile.FullName -Destination $targetFile -Force
}
$tooltipRoot=Join-Path $skinRoot 'Tooltip'
$visualRoot=Join-Path $skinRoot 'Visualizer';New-Item -ItemType Directory -Path $visualRoot -Force|Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Visualizer\Visualizer.ini') -Destination (Join-Path $visualRoot 'Visualizer.ini') -Force
if($settings -match '(?ms)^\[PixelDeck\\Visualizer\]\r?\n(?:(?!^\[).)*?^Active=[1-9]'){& $rainmeterExe '!DeactivateConfig' 'PixelDeck\Visualizer'}
if($newSystem){$text=[IO.File]::ReadAllText($layoutFile);foreach($entry in @('SystemDocked=0','SystemDock=2','SystemHeight=328','SystemNeedsPlacement=1','SystemOrder=9')){if($text -notmatch ('(?m)^'+$entry.Split('=')[0]+'=')){$text+="`r`n$entry"}};[IO.File]::WriteAllText($layoutFile,$text)}
New-Item -ItemType Directory -Path $tooltipRoot -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Tooltip\Tooltip.ini') -Destination (Join-Path $tooltipRoot 'Tooltip.ini') -Force
$sourceDocks=Join-Path $PSScriptRoot 'Docks'
foreach($dockFile in Get-ChildItem -LiteralPath $sourceDocks -Recurse -File){$target=Join-Path (Join-Path $skinRoot 'Docks') $dockFile.FullName.Substring($sourceDocks.Length+1);New-Item -ItemType Directory -Path (Split-Path $target) -Force | Out-Null;Copy-Item -LiteralPath $dockFile.FullName -Destination $target -Force}
& (Join-Path $targetResources 'PixelDeck.exe') 'dock-setup'
if($LASTEXITCODE -ne 0){throw 'Dock layout migration failed.'}
$text=[IO.File]::ReadAllText($layoutFile)
$textDefaults=@()
if($text -notmatch '(?m)^TextFilesDock='){
    $dock=if($text -match '(?m)^Dock3Enabled=1\r?$'){3}elseif($text -match '(?m)^Dock2Enabled=1\r?$'){2}else{1}
    $textDefaults+="TextFilesDock=$dock"
}
if($text -notmatch '(?m)^TextFilesDocked='){$textDefaults+='TextFilesDocked=1'}
if($text -notmatch '(?m)^WhisperDock='){
    $targetDock=if($text -match '(?m)^Dock3Enabled=1\r?$'){3}elseif($text -match '(?m)^Dock2Enabled=1\r?$'){2}else{1}
    $textDefaults+="WhisperDock=$targetDock"
}
if($text -notmatch '(?m)^WhisperDocked='){$textDefaults+='WhisperDocked=1'}
if($textDefaults.Count){[IO.File]::AppendAllText($layoutFile,"`r`n"+($textDefaults -join "`r`n")+"`r`n")}
& (Join-Path $targetResources 'PixelDeck.exe') 'crisp' 'prepare'
if($LASTEXITCODE -ne 0){throw 'Pixel sprite preparation failed.'}
$newLayout=Get-Content -LiteralPath (Join-Path $targetResources 'Layout.inc') -Raw
if(-not$PSBoundParameters.ContainsKey('X')){$stored=[regex]::Match($newLayout,'(?m)^Dock1X=(-?\d+)');if($stored.Success){$X=[int]$stored.Groups[1].Value}}
if(-not$PSBoundParameters.ContainsKey('Y')){$stored=[regex]::Match($newLayout,'(?m)^Dock1Y=(-?\d+)');if($stored.Success){$Y=[int]$stored.Groups[1].Value}}
# Install the matching companion before loading its embedded controls in the deck.
$saverPackage=Join-Path $PSScriptRoot '..\PixelDeckSaver'
if(Test-Path -LiteralPath (Join-Path $saverPackage 'PixelDeckSaver.exe')) {
    $saverRuntime=Join-Path $env:LOCALAPPDATA 'PixelDeckSaver';New-Item -ItemType Directory -Path $saverRuntime -Force | Out-Null
    foreach($name in @('PixelDeckSaver.exe','PixelDeckSaver.scr')){
        $sourceImage=[IO.Path]::GetFullPath((Join-Path $saverPackage $name));$targetImage=[IO.Path]::GetFullPath((Join-Path $saverRuntime $name))
        try{[IO.File]::Copy($sourceImage,$targetImage,$true)}catch [IO.IOException]{
            if(($_.Exception.HResult -band 65535) -ne 32){throw}
            $retiredPids=@(Get-ChildItem -LiteralPath $saverRuntime -Filter 'PixelDeckSaver.retired.*' -File | ForEach-Object {if($_.Name -match '^PixelDeckSaver\.retired\.(\d+)\.') {[int]$Matches[1]}})
            $consumer=Get-Process -Name PixelDeckSaver -ErrorAction Stop | Where-Object {$_.Id -notin $retiredPids} | Select-Object -First 1
            if(-not$consumer){throw 'The active companion image could not be identified.'}
            $retired=[IO.Path]::GetFullPath((Join-Path $saverRuntime ('PixelDeckSaver.retired.'+$consumer.Id+'.'+[guid]::NewGuid().ToString('N')+[IO.Path]::GetExtension($name))))
            $allowed=[IO.Path]::GetFullPath($saverRuntime)+[IO.Path]::DirectorySeparatorChar
            if(-not$targetImage.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase) -or -not$retired.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase)){throw 'Companion update path escaped its folder.'}
            Move-Item -LiteralPath $targetImage -Destination $retired
            [IO.File]::Copy($sourceImage,$targetImage,$true)
        }
    }
    $saverSkin=Join-Path (Split-Path $skinRoot) 'PixelDeckSaver';New-Item -ItemType Directory -Path $saverSkin -Force | Out-Null
    Copy-Item -Path (Join-Path $saverPackage 'rainmeter\*') -Destination $saverSkin -Recurse -Force
}
if (-not $existed -or $newModules -or $newTooltip -or $newDocks -or $newSystem -or $newTextFiles -or $newWhisper) { & $rainmeterExe '!RefreshApp'; Start-Sleep -Milliseconds 1000 }
$workProfile=Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'PixelDeck\work-displays.json'
if (-not (Test-Path -LiteralPath $workProfile)) { & (Join-Path $targetResources 'PixelDeck.exe') 'display' 'save'; if ($LASTEXITCODE -ne 0) { Write-Warning 'Work layout was not saved. Enable your work monitors, then save from the widget menu.' } }
& $rainmeterExe '!ActivateConfig' 'PixelDeck' 'PixelDeck.ini'
Start-Sleep -Milliseconds 400
& $rainmeterExe '!Move' ([string]$X) ([string]$Y) 'PixelDeck'
if(-not $PSBoundParameters.ContainsKey('Crisp') -or $Crisp) {
    # Run from the installer so we can wait for the saved mode and the restored dock.
    $renderingAction=if($Crisp){'install-enable'}else{'default'}
    & (Join-Path $targetResources 'PixelDeck.exe') 'crisp' $renderingAction
    if($LASTEXITCODE -ne 0){Write-Warning 'Pixel Deck installed, but the rendering change could not finish. Check Aa > Crisp Pixel Rendering to retry.'}
}
Write-Output ('Installed PixelDeck at '+$skinRoot)
