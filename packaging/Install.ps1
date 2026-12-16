param([string]$Profile,[switch]$NoWizard,[switch]$Crisp,[switch]$CheckOnly)
$ErrorActionPreference='Stop'
if(-not [Environment]::Is64BitOperatingSystem){throw 'Pixel Deck requires64-bit Windows and64-bit Rainmeter.'}
$rain=Get-Process Rainmeter -ErrorAction SilentlyContinue | Sort-Object StartTime | Select-Object -First 1
if(-not $rain){throw 'Install64-bit Rainmeter from https://www.rainmeter.net/ and start it, then run Setup.cmd again.'}
$rainExe=$rain.Path
$binary=[IO.BinaryReader]::new([IO.File]::OpenRead($rainExe));try{$binary.BaseStream.Position=60;$header=$binary.ReadInt32();$binary.BaseStream.Position=$header;if($binary.ReadUInt32() -ne 17744 -or $binary.ReadUInt16() -ne 34404){throw 'Use the64-bit Rainmeter build with Pixel Deck.'}}finally{$binary.Dispose()}
$settings=Join-Path $env:APPDATA 'Rainmeter/Rainmeter.ini'
$portable=Join-Path (Split-Path $rainExe) 'Rainmeter.ini'
if(Test-Path -LiteralPath $portable){$settings=$portable}
$settingsRoot=Split-Path $settings
$skinRoot=Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Rainmeter/Skins'
if(Test-Path -LiteralPath $settings){$skinMatch=[regex]::Match([IO.File]::ReadAllText($settings),'(?mi)^SkinPath=(.+)$');if($skinMatch.Success){$skinRoot=[Environment]::ExpandEnvironmentVariables($skinMatch.Groups[1].Value.Trim())}}
$target=Join-Path $skinRoot 'PixelDeck'
$coreOptions=@{}
if($PSBoundParameters.ContainsKey('Crisp')){$coreOptions.Crisp=[bool]$Crisp}
$renderingPlan=if(-not $coreOptions.ContainsKey('Crisp')){'Enable by default and keep a saved opt-out'}elseif($Crisp){'Enable'}else{'Leave current mode'}
$plan=[pscustomobject]@{Rainmeter=$rainExe;SkinRoot=$skinRoot;InstallTo=$target;Companion=(Join-Path $env:LOCALAPPDATA 'PixelDeckSaver');KeepExistingPreferences=(Test-Path -LiteralPath (Join-Path $target '@Resources/Config.json'));Plugins=@('AppVolume.dll','WebNowPlaying.dll');CrispRendering=$renderingPlan;Profile=$Profile;OpenWizard=(-not $NoWizard)}
if($CheckOnly){$plan | ConvertTo-Json;exit 0}
if($Profile -and -not(Test-Path -LiteralPath $Profile)){throw 'The selected setup profile does not exist.'}
$pluginRoot=Join-Path $settingsRoot 'Plugins';New-Item -ItemType Directory -Path $pluginRoot -Force | Out-Null
foreach($name in $plan.Plugins){$source=Join-Path $PSScriptRoot ('Dependencies/'+$name);$dest=Join-Path $pluginRoot $name;if(-not(Test-Path -LiteralPath $dest)){Copy-Item -LiteralPath $source -Destination $dest}}
# Core installer uses the current Rainmeter SkinPath, including redirected Documents.
& (Join-Path $PSScriptRoot 'PixelDeck/Install.ps1') @coreOptions
$helper=Join-Path $target '@Resources/PixelDeck.exe'
$saver=Join-Path $env:LOCALAPPDATA 'PixelDeckSaver/PixelDeckSaver.exe'
if(-not(Test-Path -LiteralPath (Join-Path (Split-Path $saver) 'Settings.json'))){$p=Start-Process -FilePath $saver -ArgumentList 'size 100' -WindowStyle Hidden -Wait -PassThru;if($p.ExitCode -ne 0){throw 'Could not create first-run preferences.'}}
Start-Sleep -Milliseconds 1200
if($Profile){& $helper setup validate $Profile;if($LASTEXITCODE -ne 0){throw 'Profile validation failed. Existing preferences have not been replaced.'};& $helper setup apply $Profile;if($LASTEXITCODE -ne 0){throw 'Profile could not be applied.'}}
if(-not $NoWizard){& $helper setup}
Write-Output 'Pixel Deck installed. Open a dock gear > Personal setup to change your choices.'
