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
Parameter=text-files view 0 0
State=Hide
OutputType=UTF8
Timeout=8000
UpdateDivider=-1
FinishAction=[!CommandMeasure UI "PreviewReady()"]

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
    @{Id='Smaller';Label='A-';X=241;W=34;Y=38;Action='Zoom(-1)';Tip='Smaller preview text'},
    @{Id='Larger';Label='A+';X=278;W=34;Y=38;Action='Zoom(1)';Tip='Larger preview text'},
    @{Id='OpenFile';Label='OPEN';X=10;W=52;Y=38;Action="Editor('open')";Tip='Open one or more text files'},
    @{Id='NewFile';Label='NEW';X=64;W=42;Y=38;Action="Editor('new')";Tip='Start a new plain-text note'},
    @{Id='EditFile';Label='EDIT';X=108;W=50;Y=38;Action="Editor('edit')";Tip='Open the selected file in the tabbed editor'},
    @{Id='ReadAgain';Label='REFRESH';X=160;W=78;Y=38;Action='RefreshPreview()';Tip='Read the saved text and tab list again'},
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
    $ini+=Text-Meter "FileTab$i" '' ($x+4) 74 59 20 9 'Consolas' 'Left' 'ClipString=1'
    $ini+="`n[FileUnderline$i]`nMeter=Shape`nX=$x`nY=96`nShape=Rectangle 0,0,83,1 | Fill Color 142,239,194,185 | StrokeWidth 0`nHidden=1`n"
    $ini+="`n[FileHit$i]`nMeter=Shape`nX=$x`nY=70`nShape=Rectangle 0,0,63,26 | Fill Color 0,0,0,1 | StrokeWidth 0`nHoverTargets=FileTab$i`nLeftMouseUpAction=[!CommandMeasure UI `"Select($i)`"]`nHidden=1`n"
    $ini+=Text-Meter "CloseTab$i" 'x' ($x+73) 73 19 20 9 'Consolas' 'Center' "Hidden=1`nFontColor=139,159,171,255"
    $ini+=@"

[CloseTab$($i)Hit]
Meter=Shape
X=$($x+63)
Y=70
Shape=Rectangle 0,0,20,26 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=CloseTab$i
LeftMouseUpAction=[!CommandMeasure UI "Close($i)"]
ToolTipText=Close tab without deleting the file
Hidden=1

"@
}
foreach($row in 1..60){$ini+=Text-Meter "PreviewLine$row" '' 16 105 291 16 9 'Consolas' 'Left' "Hidden=1`nClipString=1`nAntiAlias=1"}
$ini+=Text-Meter 'PreviewHint' 'OPEN A FILE OR START A NOTE' 162 142 295 30 6.7 '5x5 Rounded' 'Center' 'FontColor=139,159,171,255'
$ini+=Text-Meter 'PreviewPosition' '' 306 305 110 20 7 'Consolas' 'Right' 'FontColor=139,159,171,255'
$ini+=@'

[PreviewScroll]
Meter=Shape
X=12
Y=102
Shape=Rectangle 0,0,300,150 | Fill Color 0,0,0,1 | StrokeWidth 0
MouseScrollUpAction=[!CommandMeasure UI "Scroll(-1)"]
MouseScrollDownAction=[!CommandMeasure UI "Scroll(1)"]
LeftMouseDoubleClickAction=[!CommandMeasure UI "Editor('edit')"]
'@
$ini+=Add-HeightGrip 328
Save-Module 'TextFiles' $ini
