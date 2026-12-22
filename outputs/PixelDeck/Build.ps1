param([string]$Destination = $PSScriptRoot)
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) { throw 'The Windows .NET Framework C# compiler is required.' }
$resourceRoot = Join-Path $Destination '@Resources'
New-Item -ItemType Directory -Path $resourceRoot -Force | Out-Null
$sources=@(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' -File | Select-Object -ExpandProperty FullName)
$wpf=Join-Path (Split-Path $compiler) 'WPF'
$automationReferences=@('UIAutomationClient.dll','UIAutomationTypes.dll','WindowsBase.dll','PresentationCore.dll','PresentationFramework.dll') | ForEach-Object { '/reference:'+(Join-Path $wpf $_) }
& $compiler /nologo /optimize+ /target:exe /platform:x64 '/reference:System.Security.dll' '/reference:System.Xaml.dll' '/reference:System.Web.Extensions.dll' '/reference:System.ServiceProcess.dll' '/reference:System.Windows.Forms.dll' '/reference:System.Drawing.dll' $automationReferences ('/out:' + (Join-Path $resourceRoot 'PixelDeck.exe')) $sources
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
& $compiler /nologo /optimize+ /target:winexe /platform:x64 '/reference:System.Windows.Forms.dll' ('/out:' + (Join-Path $resourceRoot 'PixelDeck.Restart.exe')) (Join-Path $PSScriptRoot 'src\RestartWorker\Program.cs')
if ($LASTEXITCODE -ne 0) { throw 'Pixel rendering restart helper build failed.' }
& (Join-Path $resourceRoot 'PixelDeck.exe') 'export-text-ink' (Join-Path $resourceRoot 'TextInk.lua')
if ($LASTEXITCODE -ne 0) { throw 'Font metrics generation failed.' }
& (Join-Path $PSScriptRoot 'src\Generate-Skins.ps1')
& (Join-Path $PSScriptRoot 'src\Generate-Icons.ps1') -Resources $resourceRoot
