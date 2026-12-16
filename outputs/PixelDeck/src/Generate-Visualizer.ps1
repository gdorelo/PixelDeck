$visual=@'
[Rainmeter]
Update=50
DynamicWindowSize=1
OnRefreshAction=[!ClickThrough 1][!Draggable 0][!KeepOnScreen 0][!SnapEdges 0][!Hide]

[Metadata]
Name=PixelDeck Visualizer
Version=0.16.0
Information=One shared mixed-output analyzer. Loaded only for a visible expanded visualizer.

[Audio]
Measure=Plugin
Plugin=AudioLevel
Port=Output
FFTSize=1024
FFTOverlap=0
Bands=20
FreqMin=40
FreqMax=16000
FFTAttack=45
FFTDecay=220
RMSAttack=60
RMSDecay=240
RMSGain=2
Sensitivity=65

[Left]
Measure=Plugin
Plugin=AudioLevel
Parent=Audio
Type=RMS
Channel=L

[Right]
Measure=Plugin
Plugin=AudioLevel
Parent=Audio
Type=RMS
Channel=R

'@
for($i=0;$i -lt 20;$i++){$visual+="`n[Band$i]`nMeasure=Plugin`nPlugin=AudioLevel`nParent=Audio`nType=Band`nBandIdx=$i`n"}
$visual+="`n[Visual]`nMeasure=Script`nScriptFile=#@#Visualizer.lua`n`n[Canvas]`nMeter=Shape`nShape=Rectangle 0,0,1,1 | Fill Color 0,0,0,0 | StrokeWidth 0`n"
$visualPath=Join-Path $root 'Visualizer\Visualizer.ini';New-Item -ItemType Directory -Path (Split-Path $visualPath) -Force|Out-Null
[IO.File]::WriteAllText($visualPath,$visual,$utf8)
