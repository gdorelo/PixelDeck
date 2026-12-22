$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$resources=Join-Path $root '@Resources'
. (Join-Path $PSScriptRoot 'HoverTargets.ps1')
$utf8=[Text.UTF8Encoding]::new($false)
function Save-Skin([string]$path,[string]$text) {
    if($path.EndsWith('.ini')) {
        $text=[regex]::Replace($text,'(?m)^Skin(?:Width|Height)=.*\r?\n','')
        $text=[regex]::Replace($text,'(?m)^DynamicWindowSize=.*$','DynamicWindowSize=1')
        if($text -notmatch '(?m)^DynamicWindowSize='){$text=$text.Replace('[Rainmeter]',"[Rainmeter]`nDynamicWindowSize=1")}
        $text=[regex]::Replace($text,'(?ms)^\[([^\]]+)\]\r?\n(.*?)(?=^\[|\z)',{param($m)
            $body=$m.Groups[2].Value;$id=$m.Groups[1].Value
            if($body -match '(?m)^Meter=String\r?$' -and $id -notmatch '^(Forecast|FileTab|PreviewLine)' -and $id -ne 'WeatherUnit') {
                $policy=if($id -in @('ModuleTitle','InputHeading')){'heading'}elseif($id -in @('MeterTitle','MeterArtist')){'center'}elseif($body -match '(?m)^StringAlign=Left\r?$'){'flex'}else{''}
                $x=[regex]::Match($body,'(?m)^X=(-?\d+(?:\.\d+)?)\r?$').Groups[1].Value
                if($policy -and $x -ne '') {return $m.Value.TrimEnd()+"`nSuiteAlign=$policy`nSuiteBaseX=$x`n`n"}
            }
            return $m.Value
        })
        $controller=if($text -match '(?m)^\[Dashboard\]'){'Dashboard'}else{'Module'}
        # Button presses consume mouse-down so only non-button surfaces start
        # the skin's native drag. Existing resize/volume gestures stay intact.
        $text=[regex]::Replace($text,'(?ms)^\[([^\]]+)\]\r?\n(.*?)(?=^\[|\z)',{param($m)
            if($m.Groups[2].Value -match '(?m)^Meter=' -and $m.Groups[2].Value -match '(?m)^LeftMouse(?:Up|DoubleClick)Action=' -and $m.Groups[2].Value -notmatch '(?m)^LeftMouseDownAction=') {
                return $m.Value.TrimEnd()+"`nLeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]`n`n"
            }
            return $m.Value
        })
        $text=[regex]::Replace($text,'(?ms)^\[([^\]]+)\]\r?\n(.*?)(?=^\[|\z)',{param($m)
            $shape=$m.Groups[2].Value -match '(?m)^Meter=Shape\r?$'
            $interactive=$shape -and $m.Groups[2].Value -match '(?m)^(?:Left|Right|Middle|MouseScroll)[^=\r\n]*Action='
            if($m.Groups[1].Value -ne 'HeaderDragHit' -and ($interactive -or $m.Groups[2].Value -match '(?m)^ToolTipText=') -and $m.Groups[2].Value -notmatch '(?m)^MouseOverAction=') {
                $extra=if($shape){"`nShape2=Rectangle 0,0,0,0 | StrokeWidth 0"}else{"`nMouseActionCursor=0"}
                return $m.Value.TrimEnd()+$extra+"`nToolTipHidden=1`nMouseOverAction=[!CommandMeasure $controller `"Hover('$($m.Groups[1].Value)',1)`"]`nMouseLeaveAction=[!CommandMeasure $controller `"Hover('$($m.Groups[1].Value)',0)`"]`n`n"
            }
            return $m.Value
        })
    }
    if($path.EndsWith('.ini')) {
        $text=[regex]::Replace($text,'(?m)^LeftMouseDownAction=\[!CommandMeasure (Module|Dashboard) "BeginDrag\(\)"\].*$',{param($m) 'LeftMouseDownAction=[!CommandMeasure '+$m.Groups[1].Value+' "PointerDown()"]'})
        if($text -match '(?m)^ModuleName=(\w+)' -and $Matches[1] -ne 'Tooltip'){$gestureName=$Matches[1]}elseif($text -match '(?m)^\[Dashboard\]'){$gestureName='Deck'}else{$gestureName=''}
        if($gestureName){$text+="`n[Gesture]`nMeasure=Plugin`nPlugin=RunCommand`nProgram=#@#PixelDeck.exe`nParameter=gesture $gestureName`nState=Hide`nOutputType=UTF8`nTimeout=65000`nUpdateDivider=-1`n"}
        if($gestureName){
            $pointerController=if($text -match '(?m)^\[Dashboard\]'){'Dashboard'}else{'Module'}
            $text=[regex]::Replace($text,'(?m)^(LeftMouseDownAction=\[!CommandMeasure '+$pointerController+' "PointerDown\(\)"\])\r?$','$1'+"`nLeftMouseUpAction=[!CommandMeasure $pointerController `"PointerUp()`"]")
            $text+="`n[SelectionClick]`nMeasure=Plugin`nPlugin=RunCommand`nProgram=#@#PixelDeck.exe`nParameter=select-click $gestureName`nState=Hide`nOutputType=UTF8`nTimeout=4000`nUpdateDivider=-1`n"
        }
        $text+="`n[SuiteTheme]`nMeasure=Script`nScriptFile=#@#ThemeController.lua`nUpdateDivider="+$(if($text -match '(?m)^Update=50\r?$'){20}elseif($text -match '(?m)^Update=250\r?$'){4}else{1})+"`n"
        if($gestureName -or $text -match '(?m)^\[Tip\]'){
            $text+="`n[Scale]`nMeasure=Script`nScriptFile=#@#ScaleController.lua`nUpdateDivider=1`n`n[FX]`nMeasure=Script`nScriptFile=#@#Fade.lua`nUpdateDivider=-1`n`n[FXTimer]`nMeasure=Plugin`nPlugin=ActionTimer`nActionList1=Repeat Frame,16,12 | Wait 1 | Drain`nFrame=[!CommandMeasure FX `"Step()`"]`nDrain=[!Delay 1][!CommandMeasure FX `"Finished()`"]`nUpdateDivider=-1`n"
            $text=[regex]::Replace($text,'(?m)^OnRefreshAction=','OnRefreshAction=[!CommandMeasure Scale "Apply()"]')
        }
        # Module initialization applies its frame/chrome immediately. Initialize
        # the receiving scripts before any controller can send them a command.
        $initializers=''
        foreach($early in @('Scale','Motion','FX','FXTimer')) {
            $pattern='(?ms)^\['+$early+'\]\r?\n.*?(?=^\[|\z)'
            $section=[regex]::Match($text,$pattern)
            if($section.Success){$initializers+=$section.Value.TrimEnd()+"`n`n";$text=[regex]::Replace($text,$pattern,'')}
        }
        $controllerSection=[regex]::Match($text,'(?m)^\[(?:Module|Dashboard|Tip)\]')
        if($controllerSection.Success){$text=$text.Insert($controllerSection.Index,$initializers)}
        $text=[regex]::Replace($text,'(?ms)^\[ModuleBackground\]\r?\n(.*?)(?=^\[|\z)',{param($m)
            return '[ModuleBackground]'+"`n"+$m.Groups[1].Value.TrimEnd()+"`nMouseOverAction=[!CommandMeasure Module `"BodyHover(1)`"]`nMouseLeaveAction=[!CommandMeasure Module `"BodyHover(0)`"]`n`n"
        })
        $text=[regex]::Replace($text,'(?ms)^\[(ModuleTitle|InputHeading)\]\r?\n(.*?)(?=^\[|\z)',{param($m)
            $body=[regex]::Replace($m.Groups[2].Value,'(?m)^FontColor=.*$','FontColor=132,137,144,255');return '['+$m.Groups[1].Value+"]`n"+$body.TrimEnd()+"`nHidden=1`n`n"
        })
        $text=$text.Replace('Version=0.8.0','Version=0.18.1')
        if($text -match '(?m)^ModuleName=(Discord|Audio|Services|Actions|Clock|Weather|NowPlaying|System|TextFiles|Whisper)\r?$'){
            $text=[regex]::Replace($text,'(?ms)^\[WidgetMenuHit\]\r?\n(.*?)(?=^\[|\z)',{param($m) '[WidgetMenuHit]'+"`n"+[regex]::Replace($m.Groups[1].Value,'(?m)^LeftMouseUpAction=.*$','LeftMouseUpAction=[!CommandMeasure Module "DockMenu()"]')})
            $text=[regex]::Replace($text,'(?ms)^\[PopHit\]\r?\n(.*?)(?=^\[|\z)',{param($m) '[PopHit]'+"`n"+$m.Groups[1].Value.TrimEnd()+"`nRightMouseUpAction=[!CommandMeasure Module `"DockMenu()`"]`n`n"})
            $text+="`n[DockMenu]`nMeasure=Plugin`nPlugin=RunCommand`nProgram=#@#PixelDeck.exe`nParameter=deck-menu widget 0 0 32 32 324 144 Clock Clock`nState=Hide`nOutputType=UTF8`nTimeout=-1`nUpdateDivider=-1`n"
        }
    }
    New-Item -ItemType Directory -Path (Split-Path $path) -Force | Out-Null
    if($path.EndsWith('.ini')){$text=Set-HoverTargets $text}
    # Rainmeter keeps the first duplicate option. Helper overrides must become
    # the single saved value, including muted text, wrapping and visibility.
    $text=[regex]::Replace($text,'(?ms)^\[([^\]]+)\]\r?\n(.*?)(?=^\[|\z)',{param($section)
        $lines=$section.Groups[2].Value -split '\r?\n';$last=@{};for($i=0;$i -lt $lines.Count;$i++){if($lines[$i] -match '^([A-Za-z][\w]*)='){$last[$Matches[1]]=$i}}
        $kept=for($i=0;$i -lt $lines.Count;$i++){if($lines[$i] -notmatch '^([A-Za-z][\w]*)=' -or $last[$Matches[1]] -eq $i){$lines[$i]}}
        '['+$section.Groups[1].Value+"]`n"+($kept -join "`n")
    })
    [IO.File]::WriteAllText($path,$text.TrimEnd()+"`n",$utf8)
}
function Text-Meter([string]$id,[string]$text,[int]$x,[int]$y,[int]$w,[int]$h,[double]$size=8,[string]$font='5x5 Rounded',[string]$align='Left',[string]$extra='') {
    if($font -eq '5x5 Rounded'){$h=[math]::Max($h,[math]::Ceiling($size*34/9))}
    if($font -eq 'Consolas' -and $text -in @('...','[>]','[<]')){$w=[math]::Max($w,24)}
    if($id -eq 'Feedback') { $extra+="`nToolTipText=$text`nLeftMouseUpAction=[!CommandMeasure UI `"Dismiss()`"]" }
    $aa=0
    return "`n[$id]`nMeter=String`nFontFace=$font`nFontSize=$size`nFontColor=235,243,249,255`nStringAlign=$align`nAntiAlias=$aa`nX=$x`nY=$y`nW=$w`nH=$h`nClipString=1`nText=$text`n$extra`n"
}
function Card([string]$id,[string]$label,[string]$icon,[int]$x,[int]$y,[int]$width,[string]$command,[bool]$double,[string]$sub,[string]$tip) {
    $center=$x+$width/2
    $click=if($double) { "LeftMouseUpAction=[!CommandMeasure UI `"Inspect('$id')`"]`nLeftMouseDoubleClickAction=[!CommandMeasure UI `"Action('$command')`"]" } else { "LeftMouseUpAction=[!CommandMeasure UI `"Action('$command')`"]" }
    $right=''
    if($id -match '^(out|in)(\d)$') { $target=if($Matches[1] -eq 'out'){'outputs'}else{'inputs'};$right="RightMouseUpAction=[!CommandMeasure UI `"Action('manage $target')`"]" }
    $hidden=if($id -match '^(out|in|svc)\d+$'){'Hidden=1'}else{''}
    $result=@"

[Tile$id]
Meter=Shape
$hidden
X=$x
Y=$y
Shape=Rectangle 0,0,$width,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175

[Icon$id]
Meter=Image
$hidden
ImageName=#@#Icons\$icon.png
X=$($center-16)
Y=$($y+6)
W=32
H=32
ImageTint=125,140,150,180
"@
    $result+=Text-Meter ('Label'+$id) $label $center ($y+32) ($width+4) 28 7 '5x5 Rounded' 'Center' $hidden
    $result+=Text-Meter ('Sub'+$id) $sub $center ($y+47) $width 28 7 '5x5 Rounded' 'Center' ("FontColor=139,159,171,255`n"+$hidden)
    $result+=@"

[Hit$id]
Meter=Shape
$hidden
X=$x
Y=$y
Shape=Rectangle 0,0,$width,78 | Fill Color 0,0,0,1 | StrokeWidth 0
$click
$right
ToolTipText=$tip
MouseActionCursor=1
"@
    return $result
}
function Module-Header([string]$name,[string]$title,[int]$height,[bool]$controls=$false,[int]$update=1000,[string]$hint='') {
    $extraVariables=''
    $heightOption=if($name -in @('Audio','Services','NowPlaying','TextFiles','Whisper')){''}else{"SkinHeight=$height"}
    $dynamic=if($name -in @('Audio','Services','NowPlaying','TextFiles','Whisper')){1}else{0}
    $start=@"
[Rainmeter]
Update=$update
AccurateText=1
ToolTipHidden=1
OnRefreshAction=[!CommandMeasure Module "Ready()"]
MouseOverAction=[!CommandMeasure Module "Chrome(1)"]
MouseLeaveAction=[!CommandMeasure Module "Chrome(0)"]
LeftMouseDownAction=[!CommandMeasure Module "BeginDrag()"][!SetOption WindowDrag WindowMessage "274 61458 0"][!UpdateMeasure WindowDrag][!SetOption WindowDrag WindowMessage "0 0 0"][!CommandMeasure Module "EndDrag()"]
DynamicWindowSize=$dynamic
SkinWidth=324
$heightOption
RightMouseUpAction=[!SkinCustomMenu]
ContextTitle=Dock / pop out widget
ContextAction=[!CommandMeasure Module "Toggle()"]
ContextTitle2=Refresh widget
ContextAction2=[!CommandMeasure Module "Refresh()"]
ContextTitle3=Open full Control Deck
ContextAction3=[!ActivateConfig "PixelDeck" "PixelDeck.ini"]
ContextTitle4=Toggle backgrounds for suite
ContextAction4=[!CommandMeasure Module "ToggleBackground()"]

[Metadata]
Name=PixelDeck $name
Author=Gianluca
Version=0.8.0
Information=Dockable PixelDeck widget. Use [>] to pop out and [<] to dock.

[Variables]
ModuleName=$name
Font=5x5 Rounded
Hint=$hint
$extraVariables

[Module]
Measure=Script
ScriptFile=#@#Module.lua

[Motion]
Measure=Script
ScriptFile=#@#Motion.lua
UpdateDivider=-1

[WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1

[Placement]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=place $name
State=Hide
OutputType=UTF8
Timeout=20000
UpdateDivider=-1
FinishAction=[!CommandMeasure Module "Placed()"]

[ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,$height | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190

[Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=$($height-1)
W=300
H=1
Hidden=1

[HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Module "BeginDrag()"][!SetOption WindowDrag WindowMessage "274 61458 0"][!UpdateMeasure WindowDrag][!SetOption WindowDrag WindowMessage "0 0 0"][!CommandMeasure Module "EndDrag()"]
MouseActionCursor=0
"@
    $titleRight=if($name -in @('Discord','NowPlaying')){198}else{240}
    $start+=Text-Meter 'ModuleTitle' $title 12 2 300 28 7.2 '5x5 Rounded' 'Left' "SuiteHeaderRight=$titleRight"
    $start+=Text-Meter 'PopToggle' '[>]' 292 9 24 22 7.5 'Consolas' 'Left' 'FontColor=142,239,194,255'
    $start+=@'

[PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
'@
    if($name -notin @('Audio','Services')) {
        $start+=Text-Meter 'WidgetMenu' '...' 256 6 24 24 7.5 'Consolas'
        $start+=@'

[WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!SkinCustomMenu]
ToolTipText=Widget options
'@
    }
    if($controls) {
        $start+=@'

[UI]
Measure=Script
ScriptFile=#@#Widget.lua

[Status]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=status
State=Hide
OutputType=UTF8
Timeout=8000
UpdateDivider=-1
FinishAction=[!CommandMeasure UI "ReadStatus()"]

[Action]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=validate
State=Hide
OutputType=UTF8
Timeout=120000
DynamicVariables=1
UpdateDivider=-1
FinishAction=[!CommandMeasure UI "ActionComplete()"]
'@
    }
    return $start
}
function Save-Module([string]$name,[string]$text) { Save-Skin (Join-Path $root ('Modules\'+$name+'\'+$name+'.ini')) $text }

$main=@'
[Rainmeter]
Update=33
DefaultUpdateDivider=-1
AccurateText=1
ToolTipHidden=1
OnRefreshAction=[!CommandMeasure Dashboard "Ready()"]
MouseOverAction=[!CommandMeasure Dashboard "HeaderHover(1)"]
MouseLeaveAction=[!CommandMeasure Dashboard "HeaderHover(0)"]
LeftMouseDownAction=[!CommandMeasure Dashboard "BeginDrag()"][!SetOption WindowDrag WindowMessage "274 61458 0"][!UpdateMeasure WindowDrag][!SetOption WindowDrag WindowMessage "0 0 0"][!CommandMeasure Dashboard "EndDrag()"]
MouseScrollUpAction=[!CommandMeasure Dashboard "Page(-1)"]
MouseScrollDownAction=[!CommandMeasure Dashboard "Page(1)"]
DynamicWindowSize=1
AlwaysOnTop=-1
RightMouseUpAction=[!SkinCustomMenu]
ContextTitle=Dock all widgets
ContextAction=[!CommandMeasure Dashboard "DockAll()"]
ContextTitle2=Pop out all widgets
ContextAction2=[!CommandMeasure Dashboard "FloatAll()"]
ContextTitle3=Refresh suite
ContextAction3=[!CommandMeasure Dashboard "RefreshSuite()"]
ContextTitle4=Edit devices / services / scripts
ContextAction4=["notepad.exe" "#@#Config.json"]
ContextTitle5=Save current work monitor layout
ContextAction5=[!CommandMeasure UI "Action('display save')" "PixelDeck\Modules\Actions"]
ContextTitle6=Restore original separate widgets
ContextAction6=[!CommandMeasure Dashboard "RestoreOriginal()"]
ContextTitle7=Unload suite
ContextAction7=[!CommandMeasure Dashboard "UnloadSuite()"]
ContextTitle8=Compact / 2 columns
ContextAction8=[!CommandMeasure Dashboard "SetSize(684,64,true)"]
ContextTitle9=Standard / 3 columns
ContextAction9=[!CommandMeasure Dashboard "SetSize(1020,64,true)"]
ContextTitle10=Wide / 4 columns
ContextAction10=[!CommandMeasure Dashboard "SetSize(1356,64,true)"]
ContextTitle11=Toggle backgrounds
ContextAction11=[!CommandMeasure Dashboard "ToggleBackground()"]
ContextTitle12=Single column
ContextAction12=[!CommandMeasure Dashboard "SetSize(348,64,true)"]

[Metadata]
Name=PixelDeck Modular Suite
Author=Gianluca
Version=0.8.0
Information=Drag this header to move docked widgets. Each section can pop out independently.

[Dashboard]
Measure=Script
ScriptFile=#@#Dashboard.lua
UpdateDivider=1

[Motion]
Measure=Script
ScriptFile=#@#Motion.lua
UpdateDivider=-1

[WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1

[SharedStatus]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=status-idle
State=Hide
OutputType=UTF8
Timeout=8000
UpdateDivider=-1
FinishAction=[!CommandMeasure Dashboard "StatusReady()"]

[Resize]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=resize 1020 766
State=Hide
OutputType=UTF8
UpdateDivider=-1
DynamicVariables=1
Timeout=25000
FinishAction=[!CommandMeasure Dashboard "ResizeFinished()"]

[Background]
Meter=Shape
Shape=Rectangle 0,0,1020,766 | Fill Color 9,14,20,225 | StrokeWidth 1 | Stroke Color 65,84,98,210
Shape2=Rectangle 0,0,1020,3 | Fill Color 142,239,194,255 | StrokeWidth 0

[HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,924,44 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Dashboard "BeginDrag()"][!SetOption WindowDrag WindowMessage "274 61458 0"][!UpdateMeasure WindowDrag][!SetOption WindowDrag WindowMessage "0 0 0"][!CommandMeasure Dashboard "EndDrag()"]
MouseActionCursor=0
'@
$main+=Text-Meter 'Title' 'CONTROL DECK' 14 8 300 40 13
$main+=Text-Meter 'Help' 'DRAG HEADER / [>] TO POP OUT' 348 18 280 20 8 'Segoe UI' 'Left' 'FontColor=139,159,171,255'
$main+=Text-Meter 'Settings' '...' 984 8 28 40 13
$main+=Text-Meter 'BackgroundToggle' 'BG' 938 12 44 28 7 '5x5 Rounded' 'Left' 'FontColor=142,239,194,255'
$main+=Text-Meter 'LayoutHint' 'Drag the corner to resize' 12 742 700 24 6 '5x5 Rounded' 'Left' 'FontColor=139,159,171,255'
$main+=Text-Meter 'ResizeGrip' '//' 992 740 25 25 9 'Consolas' 'Left' "FontColor=142,239,194,255`nHidden=1"
$main+=@'

[SettingsHit]
Meter=Shape
X=978
Y=5
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!SkinCustomMenu]
ToolTipText=Control Deck settings

[BackgroundToggleHit]
Meter=Shape
X=934
Y=10
Shape=Rectangle 0,0,44,28 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Dashboard "ToggleBackground()"]
ToolTipText=Toggle backgrounds for the deck and all widgets

[ResizeHit]
Meter=Shape
X=984
Y=736
Shape=Rectangle 0,0,34,28 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Dashboard "StartResize()"]
MouseActionCursor=1
MouseActionCursorName=SIZE_NWSE
ToolTipText=Drag to resize into 1, 2, 3 or 4 columns.
'@
foreach($item in @(@{Id='PagePrev';Text='<';Delta=-1},@{Id='PageNext';Text='>';Delta=1})) {
    $main+=Text-Meter $item.Id $item.Text 0 0 28 28 7 '5x5 Rounded' 'Left' 'Hidden=1'
    $main+="`n[$($item.Id)Hit]`nMeter=Shape`nX=0`nY=0`nShape=Rectangle 0,0,28,24 | Fill Color 0,0,0,1 | StrokeWidth 0`nHidden=1`nLeftMouseUpAction=[!CommandMeasure Dashboard `"Page($($item.Delta))`"]`nToolTipText=Show the next or previous page of widgets`n"
}
Save-Skin (Join-Path $root 'PixelDeck.ini') $main

$ini=Module-Header 'Discord' 'DISCORD' 124 $true 1000 'Open Discord to use mute / deafen'
$ini+=Card 'discordmic' 'MIC' 'microphone' 12 36 96 'discord mute' $false 'TOGGLE' 'Activate Discord microphone control without changing focus.'
$ini+=Card 'discordaudio' 'AUDIO' 'deafen' 114 36 96 'discord deafen' $false 'TOGGLE' 'Activate Discord deafen control without changing focus.'
$ini+=Card 'discordleave' 'LEAVE' 'exit' 216 36 96 'discord disconnect' $false 'DISCONNECT' 'Disconnect from your Discord voice channel.'
$ini+=Text-Meter 'DiscordOpen' 'OPEN' 204 5 44 24 6 '5x5 Rounded' 'Left' 'LeftMouseUpAction=[!CommandMeasure UI "Action(''discord open'')"]'
$ini+=Text-Meter 'Feedback' '' 12 134 300 56 6.5 '5x5 Rounded' 'Left' "ClipString=2`nHidden=1"
Save-Module 'Discord' $ini

$ini=Module-Header 'Audio' 'AUDIO / OUTPUT' 236 $true 1000 'Click to switch / right-click to choose a device'
for($i=0;$i -lt 6;$i++) { $ini+=Card ('out'+$i) 'OUTPUT' 'headset' 0 0 96 ('audio out '+$i) $false 'CHECKING' 'Click to select an output / ... to manage favorites' }
$ini+=Text-Meter 'InputHeading' 'INPUT' 12 134 300 26 6.4 '5x5 Rounded' 'Left' 'SuiteHeaderRight=272'
for($i=0;$i -lt 6;$i++) { $ini+=Card ('in'+$i) 'INPUT' 'microphone' 0 0 96 ('audio in '+$i) $false 'CHECKING' 'Click to select an input / ... to manage favorites' }
$ini+=Text-Meter 'OutputMenu' '...' 256 6 24 24 7.5 'Consolas' 'Left'
$ini+=Text-Meter 'InputMenu' '...' 286 132 24 24 7.5 'Consolas' 'Left'
$ini+=@'

[OutputMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure UI "Action('manage outputs')"]
ToolTipText=Add, remove, rename or reorder output favorites

[InputMenuHit]
Meter=Shape
X=278
Y=132
Shape=Rectangle 0,0,36,28 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure UI "Action('manage inputs')"]
ToolTipText=Add, remove, rename or reorder input favorites
'@
$ini+=Text-Meter 'Feedback' '' 12 258 300 56 6.5 '5x5 Rounded' 'Left' "ClipString=2`nHidden=1"
Save-Module 'Audio' $ini

$ini=Module-Header 'Services' 'LOCAL SERVICES' 208 $true 1000 'Click for state / double-click to start or stop'
for($i=0;$i -lt 9;$i++) { $ini+=Card ('svc'+$i) 'SERVICE' 'server' 0 0 96 ('service '+$i) $true 'CHECKING' 'Double-click to start or stop this favorite' }
$ini+=Text-Meter 'ServicesMenu' '...' 256 6 24 24 7.5 'Consolas' 'Left'
$ini+=@'

[ServicesMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure UI "Action('manage services')"]
ToolTipText=Add, remove, rename or reorder favorite services and apps
'@
$ini+=Text-Meter 'Feedback' '' 12 228 300 56 6.5 '5x5 Rounded' 'Left' "ClipString=2`nHidden=1"
Save-Module 'Services' $ini

$ini=Module-Header 'Actions' 'MONITORS + SCRIPTS' 148 $true 1000 'Double-click layouts / click Scripts to open the list'
$ini+=Card 'game' 'GAME' 'game' 12 36 96 'display game' $true 'MAIN' 'Double-click: main monitor only. Press Escape three times within 10 seconds to undo.'
$ini+=Card 'work' 'WORK' 'work' 114 36 96 'display work' $true 'ALL' 'Double-click: restore saved work layout. Press Escape three times within 10 seconds to undo.'
$ini+=Card 'scripts' 'SCRIPTS' 'scripts' 216 36 96 'scripts' $false 'OPEN LIST' 'Launch a saved script or add one'
$ini+=Text-Meter 'DisplayState' 'Checking monitors...' 12 113 300 25 6.5 '5x5 Rounded' 'Left' 'FontColor=139,159,171,255'
$ini+=Text-Meter 'Feedback' '' 12 158 300 56 6.5 '5x5 Rounded' 'Left' "ClipString=2`nHidden=1"
Save-Module 'Actions' $ini

$ini=Module-Header 'Clock' 'CLOCK' 212
$ini+=@'

[MeasureHours]
Measure=Time
Format=%R

[MeasureDate]
Measure=Time
Format=%a, %B %#d
'@
$ini+=Text-Meter 'ClockTime' '%1' 162 -28 300 152 40 '5x5 Rounded' 'Center' 'MeasureName=MeasureHours'
$ini+=Text-Meter 'ClockDate' '%1' 162 88 300 32 8 '5x5 Rounded' 'Center' "MeasureName=MeasureDate`nFontColor=139,159,171,255"
$ini+="`n[ClockFetch]`nMeasure=Plugin`nPlugin=RunCommand`nProgram=#@#PixelDeck.exe`nParameter=clock`nState=Hide`nOutputType=UTF8`nTimeout=4000`nUpdateDivider=-1`nFinishAction=[!CommandMeasure Module `"ClockReady()`"]`n"
for($i=0;$i -lt 6;$i++) {
    $x=12+162*[math]::Floor($i/3);$y=130+24*($i%3)
    $ini+=Text-Meter ('ZoneLabel'+$i) '' $x $y 68 24 6 '5x5 Rounded' 'Left' 'FontColor=139,159,171,255'
    $ini+=Text-Meter ('ZoneTime'+$i) '' ($x+138) ($y-1) 86 26 6.5 '5x5 Rounded' 'Right'
    $ini+="`n[ZoneHit$i]`nMeter=Shape`nX=$x`nY=$y`nShape=Rectangle 0,0,138,22 | Fill Color 0,0,0,1 | StrokeWidth 0`nHoverBorder=0`nToolTipText=`nToolTipHidden=1`nMouseOverAction=[!CommandMeasure Module `"Hover('ZoneHit$i',1)`"]`nMouseLeaveAction=[!CommandMeasure Module `"Hover('ZoneHit$i',0)`"]`n"
}
Save-Module 'Clock' $ini

$ini=Module-Header 'Weather' 'WEATHER' 436
$ini+=Text-Meter 'WeatherLocation' 'CORDOBA' 42 36 214 28 7 '5x5 Rounded' 'Left' 'Group=WeatherText'
$ini+=Text-Meter 'WeatherTemp' '--' 190 47 178 56 21 '5x5 Rounded' 'Right' 'Group=WeatherText'
$ini+=Text-Meter 'WeatherUnit' 'C' 208 67 28 30 9 '5x5 Rounded' 'Left' 'Group=WeatherText'
$ini+="`n[WeatherDegree]`nMeter=Shape`nX=198`nY=79`nShape=Rectangle 0,0,4,4 | Fill Color 0,0,0,0 | StrokeWidth 1 | Stroke Color 235,243,249,255`nGroup=WeatherText`n"
$ini+=Text-Meter 'WeatherCondition' 'LOADING WEATHER' 84 128 144 26 6 '5x5 Rounded' 'Center' 'Group=WeatherText'
$ini+=Text-Meter 'WeatherFeels' 'FEELS --[\176]C' 240 128 144 26 6 '5x5 Rounded' 'Center' "Group=WeatherText`nFontColor=139,159,171,255"
$ini+=Text-Meter 'ForecastHighLabel' 'HI' 248 156 40 20 5 '5x5 Rounded' 'Center' "Group=WeatherText`nFontColor=139,159,171,255"
$ini+=Text-Meter 'ForecastLowLabel' 'LO' 294 156 36 20 5 '5x5 Rounded' 'Center' "Group=WeatherText`nFontColor=139,159,171,255"
$ini+=@'

[WeatherFetch]
Measure=Plugin
Plugin=RunCommand
Program=%LOCALAPPDATA%\PixelDeckSaver\PixelDeckSaver.exe
Parameter=weather
State=Hide
OutputType=UTF8
Timeout=40000
UpdateDivider=-1
FinishAction=[!CommandMeasure Module "WeatherReady()"]

[WeatherEdit]
Measure=Plugin
Plugin=RunCommand
Program=%LOCALAPPDATA%\PixelDeckSaver\PixelDeckSaver.exe
Parameter=cities manage
State=Show
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
FinishAction=[!CommandMeasure Module "WeatherEdited()"]

[WeatherIcon]
Meter=Image
ImageName=#@#WeatherIcons\space-moss\3-d-48.png
X=258
Y=68
W=48
H=48
Group=WeatherText
'@
for($i=1;$i -le 7;$i++) {
    $y=180+32*($i-1)
    $ini+=Text-Meter ('ForecastDay'+$i) '--' 12 $y 58 28 6 '5x5 Rounded' 'Left' 'Group=WeatherText'
    $ini+=Text-Meter ('ForecastDesc'+$i) '' 104 $y 112 28 6 '5x5 Rounded' 'Left' "Group=WeatherText`nFontColor=139,159,171,255"
    $ini+=Text-Meter ('ForecastHigh'+$i) '--[\176]' 268 $y 44 28 6 '5x5 Rounded' 'Right' 'Group=WeatherText'
    $ini+=Text-Meter ('ForecastLow'+$i) '--[\176]' 312 $y 40 28 6 '5x5 Rounded' 'Right' "Group=WeatherText`nFontColor=139,159,171,255"
    $ini+="`n[ForecastIcon$i]`nMeter=Image`nImageName=#@#WeatherIcons\space-moss\3-d-24.png`nX=74`nY=$y`nW=24`nH=24`nGroup=WeatherText`n"
}
$ini+=Text-Meter 'WeatherFooter' 'OPEN-METEO' 162 410 300 18 4.5 '5x5 Rounded' 'Center' "Group=WeatherText`nFontColor=139,159,171,255"
foreach($cityControl in @(@{Id='CityPrev';Icon='arrow-left';X=12;Command="WeatherCity('prev')";Tip='Previous saved city'},@{Id='CityAdd';Icon='plus';X=260;Command='WeatherManage()';Tip='Add or manage weather cities'},@{Id='CityNext';Icon='arrow-right';X=288;Command="WeatherCity('next')";Tip='Next saved city'})){
    $id=$cityControl.Id;$x=$cityControl.X;$icon=$cityControl.Icon;$command=$cityControl.Command;$tip=$cityControl.Tip
    $ini+="`n[$id]`nMeter=Image`nImageName=#@#Icons\$icon.png`nImageTint=142,239,194,255`nX=$($x+4)`nY=44`nW=16`nH=16`nHidden=1`n`n[$($id)Hit]`nMeter=Shape`nX=$x`nY=40`nShape=Rectangle 0,0,24,24 | Fill Color 0,0,0,1 | StrokeWidth 0`nHidden=1`nLeftMouseUpAction=[!CommandMeasure Module `"$command`"]`nToolTipText=$tip`n"
}
Save-Module 'Weather' $ini

$ini=Module-Header 'NowPlaying' 'NOW PLAYING' 160 $false 250
$ini+=@'

[MeasurePlayer]
Measure=Plugin
Plugin=WebNowPlaying
PlayerType=Title
Substitute="":"NOTHING PLAYING"

[MeasureArtist]
Measure=Plugin
Plugin=WebNowPlaying
PlayerType=Artist

[MeasureState]
Measure=Plugin
Plugin=WebNowPlaying
PlayerType=State
Substitute="1":"||","2":">","0":">"

[MeasureCover]
Measure=Plugin
Plugin=WebNowPlaying
PlayerType=Cover
Disabled=1
UpdateDivider=4

[MeasureAppVolumeParent]
Measure=Plugin
Plugin=AppVolume
IgnoreSystemSound=1

[MeasureVolume]
Measure=Plugin
Plugin=AppVolume
Disabled=1
Parent=MeasureAppVolumeParent
AppName=Spotify.exe
NumberType=Volume

[MeasureVolumeCalc]
Measure=Calc
Formula=MeasureVolume
MinValue=0
MaxValue=1
'@
$ini+=Text-Meter 'PlayerMode' '+' 46 7 20 24 7 '5x5 Rounded' 'Center' 'FontColor=142,239,194,255'
$ini+="`n[SpotifyIcon]`nMeter=Image`nImageName=#@#Icons\spotify.png`nX=15`nY=11`nW=16`nH=16`nImageTint=142,239,194,255`nHidden=1`n`n[SpotifyHit]`nMeter=Shape`nX=8`nY=4`nShape=Rectangle 0,0,30,32 | Fill Color 0,0,0,1 | StrokeWidth 0`nHidden=1`nLeftMouseUpAction=[!CommandMeasure SpotifyLaunch Run]`nToolTipText=Open or focus Spotify`n`n[SpotifyLaunch]`nMeasure=Plugin`nPlugin=RunCommand`nProgram=#@#PixelDeck.exe`nParameter=spotify`nState=Hide`nUpdateDivider=-1`n"
$ini+=@'

[PlayerModeHit]
Meter=Shape
X=36
Y=4
Shape=Rectangle 0,0,28,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Module "TogglePlayerMode()"]
MouseActionCursor=1
ToolTipText=Expand or collapse Now Playing

[CoverFrame]
Meter=Shape
X=12
Y=38
Shape=Rectangle 0,0,300,96 | Fill Color 23,35,44,45 | StrokeWidth 0
Hidden=1
'@
$ini+=Text-Meter 'CoverFallback' 'MUSIC' 162 70 280 24 7 '5x5 Rounded' 'Center' 'Hidden=1'
$ini+=@'

[CoverArt]
Meter=Image
X=114
Y=38
W=96
H=96
PreserveAspectRatio=2
Hidden=1
'@
$ini+=Text-Meter 'MeterTitle' '%1' 12 38 300 28 9 '5x5 Rounded' 'Left' "MeasureName=MeasurePlayer`nToolTipText=%1"
$ini+=Text-Meter 'MeterArtist' '%1' 12 66 300 29 6.5 '5x5 Rounded' 'Left' "MeasureName=MeasureArtist`nFontColor=139,159,171,255"
$ini+="`n[VisualCanvas]`nMeter=Shape`nX=12`nY=38`nShape=Rectangle 0,0,300,96 | Fill Color 0,0,0,1 | StrokeWidth 0`nHidden=1`n"
foreach($control in @(@{Id='VisualPrev';Text='<';X=14;Delta=-1},@{Id='VisualNext';Text='>';X=292;Delta=1})) {
    $ini+=Text-Meter $control.Id $control.Text ($control.X+8) 74 20 26 7 '5x5 Rounded' 'Center' "Hidden=1`nFontColor=142,239,194,255"
    $ini+="`n[$($control.Id)Hit]`nMeter=Shape`nX=$($control.X-6)`nY=64`nShape=Rectangle 0,0,28,44 | Fill Color 0,0,0,1 | StrokeWidth 0`nLeftMouseUpAction=[!CommandMeasure Module `"CycleVisual($($control.Delta))`"]`nToolTipText=Previous or next visual style`nHidden=1`n"
}
$ini+=Text-Meter 'MeterPrev' '<<' 76 86 46 32 11 '5x5 Rounded' 'Center'
$ini+=Text-Meter 'MeterPlayPause' '%1' 162 86 46 32 11 '5x5 Rounded' 'Center' 'MeasureName=MeasureState'
$ini+=Text-Meter 'MeterNext' '>>' 248 86 46 32 11 '5x5 Rounded' 'Center'
foreach($button in @(@{Id='Prev';X=53;Command='Previous'},@{Id='PlayPause';X=139;Command='PlayPause'},@{Id='Next';X=225;Command='Next'})) {
    $ini+="`n[Meter$($button.Id)Hit]`nMeter=Shape`nX=$($button.X)`nY=84`nShape=Rectangle 0,0,46,32 | Fill Color 0,0,0,1 | StrokeWidth 0`nLeftMouseUpAction=[!CommandMeasure MeasurePlayer $($button.Command)]`nMouseActionCursor=1`nToolTipText=$($button.Command)`n"
}
$ini+=@'

[VolumeDrag]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=drag-volume 0 202
State=Hide
OutputType=UTF8
DynamicVariables=1
UpdateDivider=-1
Timeout=25000

[VolumeTrack]
Meter=Shape
X=22
Y=125
Shape=Rectangle 0,0,236,6 | Fill Color 42,56,66,255 | StrokeWidth 0

[VolumeFill]
Meter=Bar
MeasureName=MeasureVolumeCalc
BarOrientation=Horizontal
X=22
Y=125
W=236
H=6
BarColor=142,239,194,255

[VolumeThumb]
Meter=Shape
X=19
Y=121
Shape=Rectangle 0,0,6,14 | Fill Color 225,245,236,255 | StrokeWidth 0
'@
$ini+=Text-Meter 'VolumePercent' '--' 312 116 48 28 7 '5x5 Rounded' 'Right'
$ini+=@'

[VolumeHit]
Meter=Shape
X=22
Y=115
Shape=Rectangle 0,0,236,20 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Module "StartVolumeDrag()"]
LeftMouseUpAction=[!CommandMeasure Module "SetVolume($MouseX:%$)"]
MouseScrollUpAction=[!CommandMeasure Module "AdjustVolume(2)"]
MouseScrollDownAction=[!CommandMeasure Module "AdjustVolume(-2)"]
MouseActionCursor=1
MouseActionCursorName=SIZE_WE
ToolTipText=Spotify volume / drag or click / mouse wheel changes 2%

[VolumePercentHit]
Meter=Shape
X=264
Y=118
Shape=Rectangle 0,0,60,26 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Module "ToggleMute()"]
MouseActionCursor=1
ToolTipText=Click the percentage to mute or unmute Spotify. Keeps its volume level.
'@
Save-Module 'NowPlaying' $ini

# The tooltip is a single shared, click-through surface with elapsed-time dwell.
$tip=@'
[Rainmeter]
Update=50
DefaultUpdateDivider=-1
DynamicWindowSize=1
ToolTipHidden=1
OnRefreshAction=[!ClickThrough 1][!Draggable 0][!ZPos 2][!Hide]

[Metadata]
Name=PixelDeck Tooltip
Version=0.8.0

[Variables]
ModuleName=Tooltip
TipVisible=0
TipSerial=0

[Tip]
Measure=Script
ScriptFile=#@#Tooltip.lua
UpdateDivider=1

[Panel]
Meter=Shape
Shape=Rectangle 1,1,0,0 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 142,239,194,185

'@
for($row=1;$row -le 8;$row++) {
    $id=if($row -eq 1){'Text'}else{'Text'+$row}
    $tip+="`n[$id]`nMeter=String`nX=6`nY=$(-3+13*($row-1))`nFontFace=5x5 Rounded`nFontSize=5.5`nFontColor=235,243,249,255`nAntiAlias=0`nClipString=0`nText=`nHidden=1`n"
}
Save-Skin (Join-Path $root 'Tooltip\Tooltip.ini') $tip

# Docked widgets are meters in the dashboard's one native window. The same
# definitions still produce independent skins for pop-outs.
. (Join-Path $PSScriptRoot 'Generate-System.ps1')
. (Join-Path $PSScriptRoot 'Generate-TextFiles.ps1')
. (Join-Path $PSScriptRoot 'Generate-Whisper.ps1')
. (Join-Path $PSScriptRoot 'Generate-Visualizer.ps1')
$moduleNames=@('Discord','Audio','Services','Actions','Clock','Weather','NowPlaying','ScreenModes','System','TextFiles','Whisper')
$docked=[Text.StringBuilder]::new()
$hints=[Text.StringBuilder]::new()
foreach($name in $moduleNames) {
    $text=if($name -eq 'ScreenModes'){[IO.File]::ReadAllText((Join-Path $root '..\PixelDeckSaver\rainmeter\Saver.ini')).Replace('ScriptFile=#@#Widget.lua','ScriptFile=#SKINSPATH#PixelDeckSaver\@Resources\Widget.lua').Replace('FontFace=#Font#','FontFace=5x5 Rounded')}else{[IO.File]::ReadAllText((Join-Path $root "Modules\$name\$name.ini"))}
    $sections=[regex]::Matches($text,'(?ms)^\[([^\]]+)\]\r?\n(.*?)(?=^\[|\z)')
    $ids=@{};foreach($section in $sections){$ids[$section.Groups[1].Value]=$true}
    $hint=[regex]::Match($text,'(?m)^Hint=(.*)').Groups[1].Value.Trim()
    [void]$hints.AppendLine($name+'Hint='+$hint)
    [void]$docked.AppendLine("`n[$($name)_Container]`nMeter=Shape`nX=0`nY=0`nShape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0`nHidden=1`nUpdateDivider=-1`n")
    foreach($section in $sections) {
        $id=$section.Groups[1].Value
        if($id -in @('Rainmeter','Metadata','Variables','Motion','Placement','SuiteTheme','Gesture','SelectionClick','Scale')){continue}
        $body=$section.Groups[2].Value.TrimEnd()
        $isMeter=$body -match '(?m)^Meter='
        $isMeasure=$body -match '(?m)^Measure='
        $body=[regex]::Replace($body,'\[([A-Za-z_][\w]*)(?=[:\]])',{param($m) if($ids.ContainsKey($m.Groups[1].Value)){'['+$name+'_'+$m.Groups[1].Value}else{$m.Value}})
        $body=[regex]::Replace($body,'(!(?:CommandMeasure|UpdateMeasure|UpdateMeter|ShowMeter|HideMeter|SetOption|EnableMeasure|DisableMeasure))\s+("?)([A-Za-z_][\w]*)\2',{param($m) if($ids.ContainsKey($m.Groups[3].Value)){$m.Groups[1].Value+' '+$m.Groups[2].Value+$name+'_'+$m.Groups[3].Value+$m.Groups[2].Value}else{$m.Value}})
        $body=[regex]::Replace($body,'(?m)^((?:MeasureName\d*|Parent)=)([^\r\n]+)',{param($m) $key=$m.Groups[2].Value.Trim();$m.Groups[1].Value+$(if($ids.ContainsKey($key)){$name+'_'+$key}else{$key})})
        $body=[regex]::Replace($body,'(?m)^(Formula=)([^\r\n]+)',{param($m) $m.Groups[1].Value+[regex]::Replace($m.Groups[2].Value,'[A-Za-z_][\w]*',{param($token) if($ids.ContainsKey($token.Value)){$name+'_'+$token.Value}else{$token.Value}})})
        $group=if($isMeter){$name+'_Meters'}else{$name+'_Measures'}
        if($body -match '(?m)^Group='){$body=[regex]::Replace($body,'(?m)^Group=([^\r\n]+)',{param($m) 'Group='+$group+'|'+(($m.Groups[1].Value.Split('|')|ForEach-Object {$name+'_'+$_}) -join '|')})}
        else{$body+="`nGroup=$group"}
        if($body -notmatch '(?m)^UpdateDivider='){
            $divider=if(($isMeter -and $name -in @('Discord','Audio','Services','Actions','Clock')) -or ($name -eq 'Clock' -and $id -in @('MeasureHours','MeasureDate'))){-1}elseif($name -eq 'NowPlaying'){1}else{4}
            $body+="`nUpdateDivider=$divider"
        }
        elseif($name -eq 'System' -and $isMeasure -and $id -like 'Sys*'){$body=[regex]::Replace($body,'(?m)^UpdateDivider=(\d+)',{param($m)'UpdateDivider='+([int]$m.Groups[1].Value*4)})}
        if($isMeter){$body+="`nContainer=$($name)_Container"}
        if($id -in @('Module','UI','FX','Widget')){$body+="`nEmbeddedName=$name"}
        [void]$docked.AppendLine("`n[$($name)_$id]`n$body`n")
    }
}
Save-Skin (Join-Path $resources 'Docked.inc') $docked.ToString()

$main=$main.Replace('Update=33','Update=250').Replace('DefaultUpdateDivider=-1','DefaultUpdateDivider=4').Replace('AlwaysOnTop=-1','AlwaysOnTop=0')
$main=$main.Replace('[Dashboard]',"[Variables]`nDeckId=1`nModuleName=Deck`n"+$hints.ToString()+"`n`n[Dashboard]")
$main=$main.Replace('[!CommandMeasure UI "Action(''display save'')" "PixelDeck\Modules\Actions"]','[!CommandMeasure Dashboard "Action(''display save'',''Actions'')"]')
$main=$main.Replace('DRAG HEADER / [>] TO POP OUT','DRAG ANY HEADER / [>] POP OUT')
$main=[regex]::Replace($main,'(?m)^(Meter=[^\r\n]+)','$1'+"`nUpdateDivider=-1")
$main+="`n@IncludeDocked=#@#Docked.inc`n"
$main=[regex]::Replace($main,'(?ms)^\[(Settings|BackgroundToggle)\]\r?\n.*?(?=^\[|\z)',{param($m)
    $id=$m.Groups[1].Value;$icon=if($id -eq 'Settings'){'settings'}else{'background'}
    return "[$id]`nMeter=Image`nImageName=#@#Icons\$icon.png`nImageTint=142,239,194,255`nX=0`nY=14`nW=16`nH=16`nUpdateDivider=-1`n`n"
})
foreach($entry in @(@{Id='Settings';Kind='settings';Tip='Deck settings'},@{Id='BackgroundToggle';Kind='background';Tip='Panel or transparent backgrounds'})) {
    $id=$entry.Id;$kind=$entry.Kind;$tip=$entry.Tip
    $main=[regex]::Replace($main,'(?ms)^\['+$id+'Hit\]\r?\n.*?(?=^\[|\z)',"[$($id)Hit]`nMeter=Shape`nX=0`nY=6`nShape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0`nLeftMouseUpAction=[!CommandMeasure Dashboard `"Menu('$kind')`"]`nToolTipText=$tip`n`n")
}
foreach($entry in @(@{Id='ThemePicker';Icon='palette';Kind='theme';Tip='Theme for the entire suite'},@{Id='AlignmentPicker';Icon='text-size';Kind='alignment';Tip='Text size and alignment'})) {
    $id=$entry.Id;$icon=$entry.Icon;$kind=$entry.Kind;$tip=$entry.Tip
    $main+="`n[$id]`nMeter=Image`nImageName=#@#Icons\$icon.png`nImageTint=142,239,194,255`nX=0`nY=14`nW=16`nH=16`nUpdateDivider=-1`n`n[$($id)Hit]`nMeter=Shape`nX=0`nY=6`nShape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0`nLeftMouseUpAction=[!CommandMeasure Dashboard `"Menu('$kind')`"]`nToolTipText=$tip`n"
}
$main+="`n[Appearance]`nMeasure=Plugin`nPlugin=RunCommand`nProgram=#@#PixelDeck.exe`nParameter=deck-menu theme 0 6 32 32 348 44`nState=Hide`nOutputType=UTF8`nTimeout=-1`nUpdateDivider=-1`n"
$main=[regex]::Replace($main,'(?ms)^\[(Title|ThemePicker|ThemePickerHit|BackgroundToggle|BackgroundToggleHit|AlignmentPicker|AlignmentPickerHit|Settings|SettingsHit)\]\r?\n(.*?)(?=^\[|\z)',{param($m) '['+$m.Groups[1].Value+"]`n"+$m.Groups[2].Value.TrimEnd()+"`nHidden=1`n`n"})
$main=[regex]::Replace($main,'(?ms)^\[HeaderDragHit\]\r?\n(.*?)(?=^\[|\z)',{param($m)'[HeaderDragHit]'+"`n"+$m.Groups[1].Value.TrimEnd()+"`nMouseOverAction=[!CommandMeasure Dashboard `"HeaderHover(1)`"]`n`n"})
Save-Skin (Join-Path $root 'PixelDeck.ini') $main
foreach($dockId in 2..4){$copy=$main.Replace('DeckId=1','DeckId='+$dockId).Replace('ModuleName=Deck','ModuleName=Dock'+$dockId);Save-Skin (Join-Path $root ('Docks\Dock'+$dockId+'\Dock'+$dockId+'.ini')) $copy}
