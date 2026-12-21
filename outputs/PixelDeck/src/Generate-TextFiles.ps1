$ini=Module-Header 'TextFiles' 'TEXT FILES' 282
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
$buttons=@(
    @{Id='OpenFile';Label='OPEN';X=12;W=65;Y=38;Action="Editor('open')";Tip='Open one or more text files'},
    @{Id='NewFile';Label='NEW';X=82;W=61;Y=38;Action="Editor('new')";Tip='Start a new plain-text note'},
    @{Id='EditFile';Label='EDIT';X=148;W=65;Y=38;Action="Editor('edit')";Tip='Open the selected file in the tabbed editor'},
    @{Id='ReadAgain';Label='REFRESH';X=218;W=94;Y=38;Action='RefreshPreview()';Tip='Read the saved text and tab list again'},
    @{Id='TabPrev';Label='<';X=12;W=18;Y=70;Action='Step(-1)';Tip='Previous file'},
    @{Id='TabNext';Label='>';X=294;W=18;Y=70;Action='Step(1)';Tip='Next file'}
)
foreach($button in $buttons){
    $center=$button.X+[int]($button.W/2)
    $ini+=Text-Meter $button.Id $button.Label $center ($button.Y+2) $button.W 24 6.4 '5x5 Rounded' 'Center'
    $ini+="`n[$($button.Id)Hit]`nMeter=Shape`nX=$($button.X)`nY=$($button.Y)`nShape=Rectangle 0,0,$($button.W),25 | Fill Color 0,0,0,1 | StrokeWidth 0`nHoverTargets=$($button.Id)`nLeftMouseUpAction=[!CommandMeasure UI `"$($button.Action)`"]`nToolTipText=$($button.Tip)`n"
}
foreach($i in 1..3){
    $x=33+($i-1)*87
    $ini+=Text-Meter "FileTab$i" '' ($x+4) 74 79 20 9 'Consolas' 'Left' 'ClipString=1'
    $ini+="`n[FileUnderline$i]`nMeter=Shape`nX=$x`nY=96`nShape=Rectangle 0,0,83,1 | Fill Color 142,239,194,185 | StrokeWidth 0`nHidden=1`n"
    $ini+="`n[FileHit$i]`nMeter=Shape`nX=$x`nY=70`nShape=Rectangle 0,0,83,26 | Fill Color 0,0,0,1 | StrokeWidth 0`nHoverTargets=FileTab$i`nLeftMouseUpAction=[!CommandMeasure UI `"Select($i)`"]`nHidden=1`n"
}
foreach($row in 1..9){$ini+=Text-Meter "PreviewLine$row" '' 16 (105+16*($row-1)) 291 16 9 'Consolas' 'Left' "ClipString=1`nAntiAlias=1"}
$ini+=Text-Meter 'PreviewHint' 'OPEN A FILE OR START A NOTE' 162 142 295 30 6.7 '5x5 Rounded' 'Center' 'FontColor=139,159,171,255'
$ini+=Text-Meter 'PreviewPosition' '' 306 256 240 20 7 'Consolas' 'Right' 'FontColor=139,159,171,255'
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
Save-Module 'TextFiles' $ini
