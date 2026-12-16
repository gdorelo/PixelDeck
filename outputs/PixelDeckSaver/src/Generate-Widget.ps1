$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
. (Join-Path $PSScriptRoot '..\..\PixelDeck\src\HoverTargets.ps1')
$ini=@'
[Rainmeter]
Update=1000
AccurateText=1
ToolTipHidden=1
DynamicWindowSize=1
OnRefreshAction=[!CommandMeasure Scale "Apply()"][!CommandMeasure Widget "Ready()"][!CommandMeasure Module "Ready()"]
MouseOverAction=[!CommandMeasure Module "Chrome(1)"]
MouseLeaveAction=[!CommandMeasure Module "Chrome(0)"]
LeftMouseDownAction=[!CommandMeasure Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure Module "PointerUp()"]
RightMouseUpAction=[!SkinCustomMenu]
ContextTitle=Start / stop selected mode
ContextAction=[!CommandMeasure Widget "Run('launch')"]
ContextTitle2=Enable automatic start
ContextAction2=[!CommandMeasure Widget "Run('idle on')"]
ContextTitle3=Disable automatic start
ContextAction3=[!CommandMeasure Widget "Run('idle off')"]
ContextTitle4=Preview cover for 8 seconds
ContextAction4=[!CommandMeasure Widget "Run('preview')"]

[Metadata]
Name=PixelDeck Screen Modes
Author=Gianluca
Version=2.1.0
Information=Choose a mode, start it manually, or configure automatic idle start.

[Variables]
Font=5x5 Rounded
ModuleName=ScreenModes

[Scale]
Measure=Script
ScriptFile=#SKINSPATH#PixelDeck\@Resources\ScaleController.lua

[FX]
Measure=Script
ScriptFile=#SKINSPATH#PixelDeck\@Resources\Fade.lua
UpdateDivider=-1

[FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure FX "Step()"]
Drain=[!Delay 1][!CommandMeasure FX "Finished()"]
UpdateDivider=-1

[Module]
Measure=Script
ScriptFile=#SKINSPATH#PixelDeck\@Resources\ScreenModesHost.lua

[Widget]
Measure=Script
ScriptFile=#@#Widget.lua

[PendingTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Pulse,100,120
Pulse=[!CommandMeasure Widget "Pulse()"]
UpdateDivider=-1

[Action]
Measure=Plugin
Plugin=RunCommand
Program=%LOCALAPPDATA%\PixelDeckSaver\PixelDeckSaver.exe
Parameter=idle-status
State=Hide
OutputType=UTF8
Timeout=4000
UpdateDivider=-1
FinishAction=[!CommandMeasure Widget "Finished()"]

[Status]
Measure=Plugin
Plugin=RunCommand
Program=%LOCALAPPDATA%\PixelDeckSaver\PixelDeckSaver.exe
Parameter=idle-status
State=Hide
OutputType=UTF8
Timeout=4000
UpdateDivider=30
FinishAction=[!CommandMeasure Widget "Status()"]

[Panel]
Meter=Shape
Shape=Rectangle 0,0,324,198 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
MouseOverAction=[!CommandMeasure Module "Chrome(1)"]
MouseLeaveAction=[!CommandMeasure Module "Chrome(0)"]

[Separator]
Meter=Image
ImageName=#SKINSPATH#PixelDeck\@Resources\Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=197
W=300
H=1
Hidden=1

[Title]
Meter=String
SuiteAlign=heading
SuiteBaseX=12
SuiteHeaderRight=240
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=SCREEN MODES
Hidden=1

'@
function Text([string]$id,[string]$label,[int]$x,[int]$y,[int]$w,[double]$size=7,[string]$align='Center',[string]$extra='') {
    return "`n[$id]`nMeter=String`nFontFace=5x5 Rounded`nFontSize=$size`nFontColor=235,243,249,255`nAntiAlias=0`nStringAlign=$align`nX=$x`nY=$y`nW=$w`nH=$([math]::Ceiling($size*34/9))`nClipString=1`nText=$label`n$extra`n"
}
function Surface([string]$id,[int]$x,[int]$y,[int]$w,[int]$h) {
    return "`n[$id]`nMeter=Shape`nX=$x`nY=$y`nShape=Rectangle 0,0,$w,$h | Fill Color 0,0,0,1 | StrokeWidth 0`n"
}
function Hit([string]$id,[int]$x,[int]$y,[int]$w,[int]$h,[string]$call,[string]$tip) {
    return "`n[$($id)Hit]`nMeter=Shape`nX=$x`nY=$y`nShape=Rectangle 0,0,$w,$h | Fill Color 0,0,0,1 | StrokeWidth 0`nLeftMouseDownAction=[!UpdateMeter $($id)Hit]`nLeftMouseUpAction=[!CommandMeasure Widget `"$call`"]`nMouseOverAction=[!CommandMeasure Widget `"Hover('$id',1)`"]`nMouseLeaveAction=[!CommandMeasure Widget `"Hover('$id',0)`"]`nMouseActionCursor=1`nToolTipText=$tip`nToolTipHidden=1`n"
}
foreach($choice in @(@{Id='ModeCover';X=12;Icon='cover';Label='SCREENSAVER'},@{Id='ModeOff';X=166;Icon='screens-off';Label='SCREENS OFF'})) {
    $id=$choice.Id;$x=$choice.X
    $ini+=Surface $id $x 34 146 76
    $ini+="`n[$($id)Icon]`nMeter=Image`nImageName=#SKINSPATH#PixelDeck\@Resources\Icons\$($choice.Icon).png`nImageTint=139,159,171,255`nX=$($x+61)`nY=38`nW=24`nH=24`n"
    $ini+=Text ($id+'Label') $choice.Label ($x+73) 61 140 6.5
}
$ini+=Surface 'Start' 12 120 146 30
$ini+="`n[StartIcon]`nMeter=Image`nImageName=#SKINSPATH#PixelDeck\@Resources\Icons\play.png`nImageTint=142,239,194,255`nX=50`nY=129`nW=12`nH=12`n"
$ini+=Text 'StartLabel' 'START' 96 120 100 7
$ini+=Surface 'Auto' 166 120 146 30
$ini+=Text 'AutoLabel' 'AUTO' 178 121 64 6.5 'Left'
$ini+=Text 'AutoState' 'ON' 300 121 50 6.5 'Right'
$ini+=Text 'DelayLabel' 'AFTER' 12 154 132 6.5 'Left' "SuiteAlign=flex`nSuiteBaseX=12`nFontColor=139,159,171,255"
$ini+=Surface 'Minus' 166 152 28 32
$ini+=Surface 'Plus' 284 152 28 32
$ini+=Text 'MinusLabel' '-' 180 153 24 7
$ini+=Text 'PlusLabel' '+' 298 153 24 7
$ini+=Text 'Delay' '15 MIN' 239 154 82 6.5
$ini+=Text 'Hint' '' 162 180 300 5.5 'Center' "Hidden=1`nFontColor=240,138,138,255"
$ini+=Text 'CoverageLabel' 'ALL SCREENS' 85 84 132 5.25 'Center' 'FontColor=139,159,171,255'
$coverageHit="`n[CoverageHit]`nMeter=Shape`nX=20`nY=90`nShape=Rectangle 0,0,130,18 | Fill Color 0,0,0,1 | StrokeWidth 0`nLeftMouseDownAction=[!UpdateMeter CoverageHit]`nLeftMouseUpAction=[!CommandMeasure Widget `"Coverage()`"]`nMouseOverAction=[!CommandMeasure Widget `"Hover('CoverageHit',1)`"]`nMouseLeaveAction=[!CommandMeasure Widget `"Hover('CoverageHit',0)`"]`nToolTipText=Screensaver coverage: all displays, or main display with the others off`nToolTipHidden=1`nMouseActionCursor=1`n"
$ini+=Hit 'ModeCover' 12 34 146 76 "Select('cover')" 'Clock and seven-day weather on the selected displays. Click the caption to choose coverage.'
$ini+=Hit 'ModeOff' 166 34 146 76 "Select('off')" 'Put the screens into standby. Background work continues; startup mouse movement is ignored for two seconds.'
$ini+=Hit 'Start' 12 120 146 30 "Run('launch')" 'Start or stop the selected mode now. Screensaver exit: Ctrl+Alt+Shift+S.'
$ini+=Hit 'Auto' 166 120 146 30 'Toggle()' 'Enable or disable automatic start after the idle delay below.'
$ini+=Hit 'Minus' 166 152 28 32 'Change(-1)' 'Shorter idle delay'
$ini+=Hit 'Plus' 284 152 28 32 'Change(1)' 'Longer idle delay'
$ini+="`n[PendingSpinner]`nMeter=Shape`nX=50`nY=129`nShape=Rectangle 0,0,0,0 | StrokeWidth 0`nHidden=1`n"
$ini+=$coverageHit
$ini+="`n[HintHit]`nMeter=Shape`nX=12`nY=182`nShape=Rectangle 0,0,300,16 | Fill Color 0,0,0,1 | StrokeWidth 0`nHidden=1`nLeftMouseDownAction=[!UpdateMeter HintHit]`nMouseOverAction=[!CommandMeasure Widget `"Hover('HintHit',1)`"]`nMouseLeaveAction=[!CommandMeasure Widget `"Hover('HintHit',0)`"]`nToolTipText=`nToolTipHidden=1`n"
$ini+="`n[CoverageMenu]`nMeasure=Plugin`nPlugin=RunCommand`nProgram=#SKINSPATH#PixelDeck\@Resources\PixelDeck.exe`nParameter=deck-menu coverage 20 90 130 18 324 198 ScreenModes`nState=Hide`nOutputType=UTF8`nTimeout=-1`nUpdateDivider=-1`n"
$ini+=@'

[PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=142,239,194,255
X=292
Y=9
W=24
H=22
Text=[<]
Hidden=1

[PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
LeftMouseDownAction=[!UpdateMeter PopHit]
LeftMouseUpAction=[!CommandMeasure Module "Toggle()"]
MouseOverAction=[!CommandMeasure Widget "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure Widget "Hover('PopHit',0)"]
ToolTipText=Float or dock Screen Modes. Right-click to choose a dock.
ToolTipHidden=1
MouseActionCursor=1
RightMouseUpAction=[!CommandMeasure Module "DockMenu()"]

[WidgetMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=142,239,194,255
X=256
Y=9
W=24
H=22
Text=...
Hidden=1

[WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
LeftMouseDownAction=[!UpdateMeter WidgetMenuHit]
LeftMouseUpAction=[!CommandMeasure Module "DockMenu()"]
MouseOverAction=[!CommandMeasure Widget "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure Widget "Hover('WidgetMenuHit',0)"]
ToolTipText=Choose a dock, float this widget, or change its order
ToolTipHidden=1
MouseActionCursor=1

[SuiteTheme]
Measure=Script
ScriptFile=#SKINSPATH#PixelDeck\@Resources\ThemeController.lua
UpdateDivider=1

[Gesture]
Measure=Plugin
Plugin=RunCommand
Program=#SKINSPATH#PixelDeck\@Resources\PixelDeck.exe
Parameter=gesture ScreenModes
State=Hide
OutputType=UTF8
Timeout=65000
UpdateDivider=-1

[SelectionClick]
Measure=Plugin
Plugin=RunCommand
Program=#SKINSPATH#PixelDeck\@Resources\PixelDeck.exe
Parameter=select-click ScreenModes
State=Hide
OutputType=UTF8
Timeout=4000
UpdateDivider=-1

[Placement]
Measure=Plugin
Plugin=RunCommand
Program=#SKINSPATH#PixelDeck\@Resources\PixelDeck.exe
Parameter=place ScreenModes
State=Hide
OutputType=UTF8
Timeout=20000
UpdateDivider=-1
FinishAction=[!CommandMeasure Module "Placed()"]

[DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#SKINSPATH#PixelDeck\@Resources\PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 198 ScreenModes ScreenModes
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
'@
$ini=Set-HoverTargets $ini
$ini=[regex]::Replace($ini,'(?ms)^\[(Minus|Plus)Hit\]\r?\n(.*?)(?=^\[|\z)',{param($m)'['+$m.Groups[1].Value+'Hit]'+"`n"+$m.Groups[2].Value.TrimEnd()+"`nHoverBox=5,8,18,18`n`n"})
[IO.File]::WriteAllText((Join-Path $root 'rainmeter\Saver.ini'),$ini,[Text.UTF8Encoding]::new($false))
