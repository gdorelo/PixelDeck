$ini=Module-Header 'TextFiles' 'TEXT FILES' 328 $false 250
$ini+=@'

[UI]
Measure=Script
ScriptFile=#@#TextFiles.lua
UpdateDivider=1

[TextView]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=text-files tabs 0
State=Hide
OutputType=UTF8
Timeout=8000
UpdateDivider=-1
FinishAction=[!CommandMeasure UI "PreviewReady()"]

[TextReader]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
FinishAction=[!CommandMeasure UI "ReaderDone()"]

[TextEditor]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=text-files editor edit 0
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
FinishAction=[!CommandMeasure UI "EditorDone()"]

'@
function Add-HeightGrip([int]$height) {
    $result=Text-Meter 'Grip' '===' 162 ($height-21) 46 20 9 'Consolas' 'Center' "Hidden=1`nFontColor=139,159,171,255"
    return $result+@"

[GripHit]
Meter=Shape
X=124
Y=$($height-20)
Shape=Rectangle 0,0,76,20 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure UI "StartHeight()"]
ToolTipText=Drag up or down to resize

[HeightDrag]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
State=Hide
Timeout=22000
FinishAction=[!CommandMeasure UI "HeightDone()"]
UpdateDivider=-1
"@
}
$buttons=@(
    @{Id='Smaller';Label='A-';X=230;W=32;Y=38;Action='Zoom(-1)';Tip='Smaller text'},
    @{Id='Larger';Label='A+';X=284;W=32;Y=38;Action='Zoom(1)';Tip='Larger text'},
    @{Id='OpenFile';Label='OPEN';X=10;W=52;Y=38;Action="Editor('open')";Tip='Open one or more text files'},
    @{Id='NewFile';Label='NEW';X=64;W=42;Y=38;Action="Editor('create')";Tip='Start a new plain-text note'},
    @{Id='EditFile';Label='SAVE';X=106;W=50;Y=38;Action='SaveInline()';Tip='Save edits (Ctrl+S). Ctrl+Shift+S saves a copy.'},
    @{Id='ReadAgain';Label='REFRESH';X=156;W=72;Y=38;Action='RefreshPreview()';Tip='Refresh tabs and keep drafts. Ctrl+Shift+R to discard edits.'},
    @{Id='TabPrev';Label='<';X=12;W=18;Y=70;Action='Step(-1)';Tip='Previous file'},
    @{Id='TabNext';Label='>';X=294;W=18;Y=70;Action='Step(1)';Tip='Next file'}
)
foreach($button in $buttons){
    $hide=if($button.Y -eq 38){'Hidden=1'}else{''}
    $center=$button.X+[int]($button.W/2)
    $ini+=Text-Meter $button.Id $button.Label $center ($button.Y+2) $button.W 24 6.4 '5x5 Rounded' 'Center' $hide
    $ini+="`n[$($button.Id)Hit]`nMeter=Shape`nX=$($button.X)`nY=$($button.Y)`nShape=Rectangle 0,0,$($button.W),25 | Fill Color 0,0,0,1 | StrokeWidth 0`nHoverTargets=$($button.Id)`nLeftMouseUpAction=[!CommandMeasure UI `"$($button.Action)`"]`nToolTipText=$($button.Tip)`n$hide`n"
}
foreach($i in 1..3){
    $x=33+($i-1)*87
    $ini+=@"

[TabTint$i]
Meter=Shape
X=$x
Y=70
Shape=Rectangle 0,0,83,24 | Fill Color 142,239,194,26 | StrokeWidth 0
Hidden=1

"@
    $ini+=Text-Meter "FileTab$i" '' ($x+5) 74 58 20 8 'Consolas' 'Left' 'ClipString=1'
    $ini+="`n[FileUnderline$i]`nMeter=Shape`nX=$x`nY=94`nShape=Rectangle 0,0,83,2 | Fill Color 142,239,194,210 | StrokeWidth 0`nHidden=1`n"
    $ini+="`n[FileHit$i]`nMeter=Shape`nX=$x`nY=70`nShape=Rectangle 0,0,63,26 | Fill Color 0,0,0,1 | StrokeWidth 0`nToolTipText=Open tab`nHoverTargets=FileTab$i`nLeftMouseUpAction=[!CommandMeasure UI `"Select($i)`"]`nHidden=1`n"
    $ini+=Text-Meter "CloseTab$i" 'x' ($x+73) 73 19 20 9 'Consolas' 'Center' "Hidden=1`nFontColor=139,159,171,255"
    $ini+=@"

[CloseTab$($i)Hit]
Meter=Shape
X=$($x+63)
Y=70
Shape=Rectangle 0,0,20,26 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=CloseTab$i
LeftMouseUpAction=[!CommandMeasure UI "Close($i)"]
ToolTipText=Close tab. Unsaved edits reopen with the file.
Hidden=1

"@
}
$ini+=Text-Meter 'PreviewHint' 'OPEN A FILE OR START A NOTE' 162 142 295 30 6.7 '5x5 Rounded' 'Center' 'FontColor=139,159,171,255'
$ini+=Text-Meter 'FontSizeLabel' '8' 273 40 22 20 9 'Consolas' 'Center' "Hidden=1`nFontColor=142,239,194,255"
$ini+=Text-Meter 'FileCaption' '' 14 305 122 19 8 'Consolas' 'Left' 'FontColor=139,159,171,255'
$ini+=Text-Meter 'PreviewPosition' '' 306 305 108 19 7.5 'Consolas' 'Right' 'FontColor=139,159,171,255'
$ini+=Add-HeightGrip 328
Save-Module 'TextFiles' $ini
