$ini=Module-Header 'Whisper' 'WHISPER' 174 $false 250
$ini+=@"

[UI]
Measure=Script
ScriptFile=#@#Whisper.lua
UpdateDivider=1

[WhisperCommand]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
State=Hide
Timeout=5000
UpdateDivider=-1

[SignalDot]
Meter=Shape
X=17
Y=46
Shape=Rectangle 0,0,7,7 | Fill Color 142,239,194,255 | StrokeWidth 0

"@
$ini+=Text-Meter 'RecordStatus' 'WHISPER' 33 36 195 28 7.4
$ini+=Text-Meter 'RecordTime' '00:00' 306 35 96 28 8 '5x5 Rounded' 'Right' 'FontColor=142,239,194,255'
foreach($i in 1..37){
    $ini+="`n[Sample$i]`nMeter=Shape`nX=$(16+8*($i-1))`nY=85`nShape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0`n"
}
$ini+=Text-Meter 'Shortcut' 'CTRL + ALT + SPACE' 162 79 168 24 6 '5x5 Rounded' 'Center' 'FontColor=139,159,171,255'
$items=@(
    @('Dictate','DICTATE',14,82,'Record to Whisper Transcripts / Dictations. Stop to save and copy.'),
    @('Call','CALL',100,59,'Choose playback for a call, or stop the recording'),
    @('File','FILE',163,57,'Transcribe an audio or video file'),
    @('History','HISTORY',224,86,'Open your local transcript folder')
)
foreach($item in $items){
    $id,$label,$x,$w,$tip=$item
    $color=if($id -eq 'Dictate'){'142,239,194,255'}else{'235,243,249,255'}
    $ini+=Text-Meter $id $label ($x+[int]($w/2)) 125 $w 26 6.6 '5x5 Rounded' 'Center' "FontColor=$color"
    $ini+=@"

[$($id)Hit]
Meter=Shape
X=$x
Y=122
Shape=Rectangle 0,0,$w,30 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=$id
LeftMouseUpAction=[!CommandMeasure UI "Action('$($id.ToLowerInvariant())')"]
ToolTipText=$tip

"@
}
$ini+=Text-Meter 'Reveal' '' 16 77 218 24 8 'Consolas' 'Left' "Hidden=1`nAntiAlias=1`nFontColor=139,159,171,255"
$ini+=Text-Meter 'Copy' 'COPY' 274 77 72 24 7 '5x5 Rounded' 'Center' "Hidden=1`nFontColor=142,239,194,255"
$ini+=@"

[RevealHit]
Meter=Shape
X=13
Y=75
Shape=Rectangle 0,0,220,26 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
HoverTargets=Reveal
ToolTipText=Show saved file in Whisper Transcripts / Dictations
LeftMouseUpAction=[!CommandMeasure UI "Action('reveal')"]

[CopyHit]
Meter=Shape
X=237
Y=75
Shape=Rectangle 0,0,74,26 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
HoverTargets=Copy
ToolTipText=Copy the last dock dictation to the clipboard
LeftMouseUpAction=[!CommandMeasure UI "Action('copy')"]

"@
$ini+=Add-HeightGrip 174
Save-Module 'Whisper' $ini
