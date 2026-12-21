
[Discord_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[Discord_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=Discord_Measures
EmbeddedName=Discord


[Discord_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure Discord_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure Discord_FX "Finished()"]
UpdateDivider=-1
Group=Discord_Measures


[Discord_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=Discord_Measures
UpdateDivider=4
EmbeddedName=Discord


[Discord_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=Discord_Measures


[Discord_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,124 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure Discord_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure Discord_Module "BodyHover(0)"]
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=123
W=300
H=1
Hidden=1
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Discord_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure Discord_Module "PointerUp()"]
MouseActionCursor=0
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=DISCORD
SuiteHeaderRight=198
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Discord_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Discord_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure Discord_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure Discord_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_WidgetMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Discord_Module "DockMenu()"]
ToolTipText=Widget options
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Discord_Module "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure Discord_Module "Hover('WidgetMenuHit',0)"]
HoverTargets=WidgetMenu
HoverPadding=3
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_UI]
Measure=Script
ScriptFile=#@#Widget.lua
Group=Discord_Measures
UpdateDivider=4
EmbeddedName=Discord


[Discord_Status]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=status
State=Hide
OutputType=UTF8
Timeout=8000
UpdateDivider=-1
FinishAction=[!CommandMeasure Discord_UI "ReadStatus()"]
Group=Discord_Measures


[Discord_Action]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=validate
State=Hide
OutputType=UTF8
Timeout=120000
DynamicVariables=1
UpdateDivider=-1
FinishAction=[!CommandMeasure Discord_UI "ActionComplete()"]
Group=Discord_Measures


[Discord_Tilediscordmic]
Meter=Shape

X=12
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Icondiscordmic]
Meter=Image

ImageName=#@#Icons\microphone.png
X=44
Y=42
W=32
H=32
ImageTint=125,140,150,180
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Labeldiscordmic]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=60
Y=68
W=100
H=28
ClipString=1
Text=MIC
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Subdiscordmic]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=60
Y=83
W=96
H=28
ClipString=1
Text=TOGGLE
FontColor=139,159,171,255
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Hitdiscordmic]
Meter=Shape

X=12
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Discord_UI "Action('discord mute')"]

ToolTipText=Activate Discord microphone control without changing focus.
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Discord_Module "Hover('Hitdiscordmic',1)"]
MouseLeaveAction=[!CommandMeasure Discord_Module "Hover('Hitdiscordmic',0)"]
HoverTargets=Icondiscordmic,Labeldiscordmic,Subdiscordmic
HoverPadding=6
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Tilediscordaudio]
Meter=Shape

X=114
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Icondiscordaudio]
Meter=Image

ImageName=#@#Icons\deafen.png
X=146
Y=42
W=32
H=32
ImageTint=125,140,150,180
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Labeldiscordaudio]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=162
Y=68
W=100
H=28
ClipString=1
Text=AUDIO
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Subdiscordaudio]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=162
Y=83
W=96
H=28
ClipString=1
Text=TOGGLE
FontColor=139,159,171,255
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Hitdiscordaudio]
Meter=Shape

X=114
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Discord_UI "Action('discord deafen')"]

ToolTipText=Activate Discord deafen control without changing focus.
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Discord_Module "Hover('Hitdiscordaudio',1)"]
MouseLeaveAction=[!CommandMeasure Discord_Module "Hover('Hitdiscordaudio',0)"]
HoverTargets=Icondiscordaudio,Labeldiscordaudio,Subdiscordaudio
HoverPadding=6
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Tilediscordleave]
Meter=Shape

X=216
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Icondiscordleave]
Meter=Image

ImageName=#@#Icons\exit.png
X=248
Y=42
W=32
H=32
ImageTint=125,140,150,180
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Labeldiscordleave]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=264
Y=68
W=100
H=28
ClipString=1
Text=LEAVE
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Subdiscordleave]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=264
Y=83
W=96
H=28
ClipString=1
Text=DISCONNECT
FontColor=139,159,171,255
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Hitdiscordleave]
Meter=Shape

X=216
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Discord_UI "Action('discord disconnect')"]

ToolTipText=Disconnect from your Discord voice channel.
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Discord_Module "Hover('Hitdiscordleave',1)"]
MouseLeaveAction=[!CommandMeasure Discord_Module "Hover('Hitdiscordleave',0)"]
HoverTargets=Icondiscordleave,Labeldiscordleave,Subdiscordleave
HoverPadding=6
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_DiscordOpen]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=204
Y=5
W=44
H=24
ClipString=1
Text=OPEN
LeftMouseUpAction=[!CommandMeasure Discord_UI "Action('discord open')"]
SuiteAlign=flex
SuiteBaseX=204
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_Feedback]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=134
W=300
H=56
Text=
ClipString=2
Hidden=1
ToolTipText=
LeftMouseUpAction=[!CommandMeasure Discord_UI "Dismiss()"]
SuiteAlign=flex
SuiteBaseX=12
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
MouseActionCursor=0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Discord_Module "Hover('Feedback',1)"]
MouseLeaveAction=[!CommandMeasure Discord_Module "Hover('Feedback',0)"]
Group=Discord_Meters
UpdateDivider=-1
Container=Discord_Container


[Discord_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=Discord_Measures


[Audio_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[Audio_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=Audio_Measures
EmbeddedName=Audio


[Audio_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure Audio_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure Audio_FX "Finished()"]
UpdateDivider=-1
Group=Audio_Measures


[Audio_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=Audio_Measures
UpdateDivider=4
EmbeddedName=Audio


[Audio_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=Audio_Measures


[Audio_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,236 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure Audio_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "BodyHover(0)"]
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=235
W=300
H=1
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Audio_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure Audio_Module "PointerUp()"]
MouseActionCursor=0
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=AUDIO / OUTPUT
SuiteHeaderRight=240
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure Audio_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_UI]
Measure=Script
ScriptFile=#@#Widget.lua
Group=Audio_Measures
UpdateDivider=4
EmbeddedName=Audio


[Audio_Status]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=status
State=Hide
OutputType=UTF8
Timeout=8000
UpdateDivider=-1
FinishAction=[!CommandMeasure Audio_UI "ReadStatus()"]
Group=Audio_Measures


[Audio_Action]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=validate
State=Hide
OutputType=UTF8
Timeout=120000
DynamicVariables=1
UpdateDivider=-1
FinishAction=[!CommandMeasure Audio_UI "ActionComplete()"]
Group=Audio_Measures


[Audio_Tileout0]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconout0]
Meter=Image
Hidden=1
ImageName=#@#Icons\headset.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelout0]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=OUTPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subout0]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitout0]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio out 0')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage outputs')"]
ToolTipText=Click to select an output / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitout0',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitout0',0)"]
HoverTargets=Iconout0,Labelout0,Subout0
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tileout1]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconout1]
Meter=Image
Hidden=1
ImageName=#@#Icons\headset.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelout1]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=OUTPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subout1]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitout1]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio out 1')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage outputs')"]
ToolTipText=Click to select an output / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitout1',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitout1',0)"]
HoverTargets=Iconout1,Labelout1,Subout1
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tileout2]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconout2]
Meter=Image
Hidden=1
ImageName=#@#Icons\headset.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelout2]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=OUTPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subout2]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitout2]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio out 2')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage outputs')"]
ToolTipText=Click to select an output / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitout2',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitout2',0)"]
HoverTargets=Iconout2,Labelout2,Subout2
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tileout3]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconout3]
Meter=Image
Hidden=1
ImageName=#@#Icons\headset.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelout3]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=OUTPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subout3]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitout3]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio out 3')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage outputs')"]
ToolTipText=Click to select an output / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitout3',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitout3',0)"]
HoverTargets=Iconout3,Labelout3,Subout3
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tileout4]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconout4]
Meter=Image
Hidden=1
ImageName=#@#Icons\headset.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelout4]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=OUTPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subout4]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitout4]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio out 4')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage outputs')"]
ToolTipText=Click to select an output / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitout4',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitout4',0)"]
HoverTargets=Iconout4,Labelout4,Subout4
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tileout5]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconout5]
Meter=Image
Hidden=1
ImageName=#@#Icons\headset.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelout5]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=OUTPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subout5]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitout5]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio out 5')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage outputs')"]
ToolTipText=Click to select an output / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitout5',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitout5',0)"]
HoverTargets=Iconout5,Labelout5,Subout5
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_InputHeading]
Meter=String
FontFace=5x5 Rounded
FontSize=6.4
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=134
W=300
H=26
ClipString=1
Text=INPUT
SuiteHeaderRight=272
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tilein0]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconin0]
Meter=Image
Hidden=1
ImageName=#@#Icons\microphone.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelin0]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=INPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subin0]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitin0]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio in 0')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage inputs')"]
ToolTipText=Click to select an input / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitin0',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitin0',0)"]
HoverTargets=Iconin0,Labelin0,Subin0
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tilein1]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconin1]
Meter=Image
Hidden=1
ImageName=#@#Icons\microphone.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelin1]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=INPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subin1]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitin1]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio in 1')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage inputs')"]
ToolTipText=Click to select an input / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitin1',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitin1',0)"]
HoverTargets=Iconin1,Labelin1,Subin1
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tilein2]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconin2]
Meter=Image
Hidden=1
ImageName=#@#Icons\microphone.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelin2]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=INPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subin2]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitin2]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio in 2')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage inputs')"]
ToolTipText=Click to select an input / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitin2',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitin2',0)"]
HoverTargets=Iconin2,Labelin2,Subin2
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tilein3]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconin3]
Meter=Image
Hidden=1
ImageName=#@#Icons\microphone.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelin3]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=INPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subin3]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitin3]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio in 3')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage inputs')"]
ToolTipText=Click to select an input / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitin3',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitin3',0)"]
HoverTargets=Iconin3,Labelin3,Subin3
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tilein4]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconin4]
Meter=Image
Hidden=1
ImageName=#@#Icons\microphone.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelin4]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=INPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subin4]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitin4]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio in 4')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage inputs')"]
ToolTipText=Click to select an input / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitin4',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitin4',0)"]
HoverTargets=Iconin4,Labelin4,Subin4
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Tilein5]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Iconin5]
Meter=Image
Hidden=1
ImageName=#@#Icons\microphone.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Labelin5]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=INPUT
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Subin5]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Hitin5]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('audio in 5')"]
RightMouseUpAction=[!CommandMeasure Audio_UI "Action('manage inputs')"]
ToolTipText=Click to select an input / ... to manage favorites
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Hitin5',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Hitin5',0)"]
HoverTargets=Iconin5,Labelin5,Subin5
HoverPadding=6
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_OutputMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_InputMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=286
Y=132
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=286
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_OutputMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('manage outputs')"]
ToolTipText=Add, remove, rename or reorder output favorites
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('OutputMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('OutputMenuHit',0)"]
HoverTargets=OutputMenu
HoverPadding=3
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_InputMenuHit]
Meter=Shape
X=278
Y=132
Shape=Rectangle 0,0,36,28 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Audio_UI "Action('manage inputs')"]
ToolTipText=Add, remove, rename or reorder input favorites
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('InputMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('InputMenuHit',0)"]
HoverTargets=InputMenu
HoverPadding=3
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_Feedback]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=258
W=300
H=56
Text=
ClipString=2
Hidden=1
ToolTipText=
LeftMouseUpAction=[!CommandMeasure Audio_UI "Dismiss()"]
SuiteAlign=flex
SuiteBaseX=12
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
MouseActionCursor=0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Audio_Module "Hover('Feedback',1)"]
MouseLeaveAction=[!CommandMeasure Audio_Module "Hover('Feedback',0)"]
Group=Audio_Meters
UpdateDivider=-1
Container=Audio_Container


[Audio_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=Audio_Measures


[Services_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[Services_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=Services_Measures
EmbeddedName=Services


[Services_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure Services_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure Services_FX "Finished()"]
UpdateDivider=-1
Group=Services_Measures


[Services_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=Services_Measures
UpdateDivider=4
EmbeddedName=Services


[Services_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=Services_Measures


[Services_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,208 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure Services_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "BodyHover(0)"]
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=207
W=300
H=1
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Services_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure Services_Module "PointerUp()"]
MouseActionCursor=0
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=LOCAL SERVICES
SuiteHeaderRight=240
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure Services_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_UI]
Measure=Script
ScriptFile=#@#Widget.lua
Group=Services_Measures
UpdateDivider=4
EmbeddedName=Services


[Services_Status]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=status
State=Hide
OutputType=UTF8
Timeout=8000
UpdateDivider=-1
FinishAction=[!CommandMeasure Services_UI "ReadStatus()"]
Group=Services_Measures


[Services_Action]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=validate
State=Hide
OutputType=UTF8
Timeout=120000
DynamicVariables=1
UpdateDivider=-1
FinishAction=[!CommandMeasure Services_UI "ActionComplete()"]
Group=Services_Measures


[Services_Tilesvc0]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Iconsvc0]
Meter=Image
Hidden=1
ImageName=#@#Icons\server.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Labelsvc0]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=SERVICE
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Subsvc0]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Hitsvc0]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Inspect('svc0')"]
LeftMouseDoubleClickAction=[!CommandMeasure Services_UI "Action('service 0')"]

ToolTipText=Double-click to start or stop this favorite
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Hitsvc0',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Hitsvc0',0)"]
HoverTargets=Iconsvc0,Labelsvc0,Subsvc0
HoverPadding=6
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Tilesvc1]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Iconsvc1]
Meter=Image
Hidden=1
ImageName=#@#Icons\server.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Labelsvc1]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=SERVICE
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Subsvc1]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Hitsvc1]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Inspect('svc1')"]
LeftMouseDoubleClickAction=[!CommandMeasure Services_UI "Action('service 1')"]

ToolTipText=Double-click to start or stop this favorite
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Hitsvc1',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Hitsvc1',0)"]
HoverTargets=Iconsvc1,Labelsvc1,Subsvc1
HoverPadding=6
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Tilesvc2]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Iconsvc2]
Meter=Image
Hidden=1
ImageName=#@#Icons\server.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Labelsvc2]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=SERVICE
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Subsvc2]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Hitsvc2]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Inspect('svc2')"]
LeftMouseDoubleClickAction=[!CommandMeasure Services_UI "Action('service 2')"]

ToolTipText=Double-click to start or stop this favorite
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Hitsvc2',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Hitsvc2',0)"]
HoverTargets=Iconsvc2,Labelsvc2,Subsvc2
HoverPadding=6
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Tilesvc3]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Iconsvc3]
Meter=Image
Hidden=1
ImageName=#@#Icons\server.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Labelsvc3]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=SERVICE
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Subsvc3]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Hitsvc3]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Inspect('svc3')"]
LeftMouseDoubleClickAction=[!CommandMeasure Services_UI "Action('service 3')"]

ToolTipText=Double-click to start or stop this favorite
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Hitsvc3',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Hitsvc3',0)"]
HoverTargets=Iconsvc3,Labelsvc3,Subsvc3
HoverPadding=6
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Tilesvc4]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Iconsvc4]
Meter=Image
Hidden=1
ImageName=#@#Icons\server.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Labelsvc4]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=SERVICE
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Subsvc4]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Hitsvc4]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Inspect('svc4')"]
LeftMouseDoubleClickAction=[!CommandMeasure Services_UI "Action('service 4')"]

ToolTipText=Double-click to start or stop this favorite
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Hitsvc4',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Hitsvc4',0)"]
HoverTargets=Iconsvc4,Labelsvc4,Subsvc4
HoverPadding=6
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Tilesvc5]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Iconsvc5]
Meter=Image
Hidden=1
ImageName=#@#Icons\server.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Labelsvc5]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=SERVICE
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Subsvc5]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Hitsvc5]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Inspect('svc5')"]
LeftMouseDoubleClickAction=[!CommandMeasure Services_UI "Action('service 5')"]

ToolTipText=Double-click to start or stop this favorite
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Hitsvc5',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Hitsvc5',0)"]
HoverTargets=Iconsvc5,Labelsvc5,Subsvc5
HoverPadding=6
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Tilesvc6]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Iconsvc6]
Meter=Image
Hidden=1
ImageName=#@#Icons\server.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Labelsvc6]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=SERVICE
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Subsvc6]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Hitsvc6]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Inspect('svc6')"]
LeftMouseDoubleClickAction=[!CommandMeasure Services_UI "Action('service 6')"]

ToolTipText=Double-click to start or stop this favorite
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Hitsvc6',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Hitsvc6',0)"]
HoverTargets=Iconsvc6,Labelsvc6,Subsvc6
HoverPadding=6
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Tilesvc7]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Iconsvc7]
Meter=Image
Hidden=1
ImageName=#@#Icons\server.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Labelsvc7]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=SERVICE
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Subsvc7]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Hitsvc7]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Inspect('svc7')"]
LeftMouseDoubleClickAction=[!CommandMeasure Services_UI "Action('service 7')"]

ToolTipText=Double-click to start or stop this favorite
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Hitsvc7',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Hitsvc7',0)"]
HoverTargets=Iconsvc7,Labelsvc7,Subsvc7
HoverPadding=6
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Tilesvc8]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Iconsvc8]
Meter=Image
Hidden=1
ImageName=#@#Icons\server.png
X=32
Y=6
W=32
H=32
ImageTint=125,140,150,180
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Labelsvc8]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=48
Y=32
W=100
H=28
ClipString=1
Text=SERVICE
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Subsvc8]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=48
Y=47
W=96
H=28
ClipString=1
Text=CHECKING
FontColor=139,159,171,255
Hidden=1
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Hitsvc8]
Meter=Shape
Hidden=1
X=0
Y=0
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Inspect('svc8')"]
LeftMouseDoubleClickAction=[!CommandMeasure Services_UI "Action('service 8')"]

ToolTipText=Double-click to start or stop this favorite
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Hitsvc8',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Hitsvc8',0)"]
HoverTargets=Iconsvc8,Labelsvc8,Subsvc8
HoverPadding=6
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_ServicesMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_ServicesMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Services_UI "Action('manage services')"]
ToolTipText=Add, remove, rename or reorder favorite services and apps
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('ServicesMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('ServicesMenuHit',0)"]
HoverTargets=ServicesMenu
HoverPadding=3
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_Feedback]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=228
W=300
H=56
Text=
ClipString=2
Hidden=1
ToolTipText=
LeftMouseUpAction=[!CommandMeasure Services_UI "Dismiss()"]
SuiteAlign=flex
SuiteBaseX=12
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
MouseActionCursor=0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Services_Module "Hover('Feedback',1)"]
MouseLeaveAction=[!CommandMeasure Services_Module "Hover('Feedback',0)"]
Group=Services_Meters
UpdateDivider=-1
Container=Services_Container


[Services_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=Services_Measures


[Actions_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[Actions_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=Actions_Measures
EmbeddedName=Actions


[Actions_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure Actions_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure Actions_FX "Finished()"]
UpdateDivider=-1
Group=Actions_Measures


[Actions_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=Actions_Measures
UpdateDivider=4
EmbeddedName=Actions


[Actions_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=Actions_Measures


[Actions_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,148 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure Actions_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure Actions_Module "BodyHover(0)"]
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=147
W=300
H=1
Hidden=1
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Actions_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure Actions_Module "PointerUp()"]
MouseActionCursor=0
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=MONITORS + SCRIPTS
SuiteHeaderRight=240
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Actions_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Actions_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure Actions_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure Actions_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_WidgetMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Actions_Module "DockMenu()"]
ToolTipText=Widget options
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Actions_Module "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure Actions_Module "Hover('WidgetMenuHit',0)"]
HoverTargets=WidgetMenu
HoverPadding=3
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_UI]
Measure=Script
ScriptFile=#@#Widget.lua
Group=Actions_Measures
UpdateDivider=4
EmbeddedName=Actions


[Actions_Status]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=status
State=Hide
OutputType=UTF8
Timeout=8000
UpdateDivider=-1
FinishAction=[!CommandMeasure Actions_UI "ReadStatus()"]
Group=Actions_Measures


[Actions_Action]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=validate
State=Hide
OutputType=UTF8
Timeout=120000
DynamicVariables=1
UpdateDivider=-1
FinishAction=[!CommandMeasure Actions_UI "ActionComplete()"]
Group=Actions_Measures


[Actions_Tilegame]
Meter=Shape

X=12
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Icongame]
Meter=Image

ImageName=#@#Icons\game.png
X=44
Y=42
W=32
H=32
ImageTint=125,140,150,180
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Labelgame]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=60
Y=68
W=100
H=28
ClipString=1
Text=GAME
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Subgame]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=60
Y=83
W=96
H=28
ClipString=1
Text=MAIN
FontColor=139,159,171,255
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Hitgame]
Meter=Shape

X=12
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Actions_UI "Inspect('game')"]
LeftMouseDoubleClickAction=[!CommandMeasure Actions_UI "Action('display game')"]

ToolTipText=Double-click: main monitor only. Press Escape three times within 10 seconds to undo.
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Actions_Module "Hover('Hitgame',1)"]
MouseLeaveAction=[!CommandMeasure Actions_Module "Hover('Hitgame',0)"]
HoverTargets=Icongame,Labelgame,Subgame
HoverPadding=6
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Tilework]
Meter=Shape

X=114
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Iconwork]
Meter=Image

ImageName=#@#Icons\work.png
X=146
Y=42
W=32
H=32
ImageTint=125,140,150,180
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Labelwork]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=162
Y=68
W=100
H=28
ClipString=1
Text=WORK
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Subwork]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=162
Y=83
W=96
H=28
ClipString=1
Text=ALL
FontColor=139,159,171,255
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Hitwork]
Meter=Shape

X=114
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Actions_UI "Inspect('work')"]
LeftMouseDoubleClickAction=[!CommandMeasure Actions_UI "Action('display work')"]

ToolTipText=Double-click: restore saved work layout. Press Escape three times within 10 seconds to undo.
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Actions_Module "Hover('Hitwork',1)"]
MouseLeaveAction=[!CommandMeasure Actions_Module "Hover('Hitwork',0)"]
HoverTargets=Iconwork,Labelwork,Subwork
HoverPadding=6
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Tilescripts]
Meter=Shape

X=216
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 14,20,26,135 | StrokeWidth 1 | Stroke Color 51,66,77,175
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Iconscripts]
Meter=Image

ImageName=#@#Icons\scripts.png
X=248
Y=42
W=32
H=32
ImageTint=125,140,150,180
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Labelscripts]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=264
Y=68
W=100
H=28
ClipString=1
Text=SCRIPTS
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Subscripts]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=264
Y=83
W=96
H=28
ClipString=1
Text=OPEN LIST
FontColor=139,159,171,255
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Hitscripts]
Meter=Shape

X=216
Y=36
Shape=Rectangle 0,0,96,78 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Actions_UI "Action('scripts')"]

ToolTipText=Launch a saved script or add one
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Actions_Module "Hover('Hitscripts',1)"]
MouseLeaveAction=[!CommandMeasure Actions_Module "Hover('Hitscripts',0)"]
HoverTargets=Iconscripts,Labelscripts,Subscripts
HoverPadding=6
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_DisplayState]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
StringAlign=Left
AntiAlias=0
X=12
Y=113
W=300
H=25
ClipString=1
Text=Checking monitors...
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_Feedback]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=158
W=300
H=56
Text=
ClipString=2
Hidden=1
ToolTipText=
LeftMouseUpAction=[!CommandMeasure Actions_UI "Dismiss()"]
SuiteAlign=flex
SuiteBaseX=12
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
MouseActionCursor=0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Actions_Module "Hover('Feedback',1)"]
MouseLeaveAction=[!CommandMeasure Actions_Module "Hover('Feedback',0)"]
Group=Actions_Meters
UpdateDivider=-1
Container=Actions_Container


[Actions_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=Actions_Measures


[Clock_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[Clock_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=Clock_Measures
EmbeddedName=Clock


[Clock_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure Clock_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure Clock_FX "Finished()"]
UpdateDivider=-1
Group=Clock_Measures


[Clock_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=Clock_Measures
UpdateDivider=4
EmbeddedName=Clock


[Clock_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=Clock_Measures


[Clock_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,212 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure Clock_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure Clock_Module "BodyHover(0)"]
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=211
W=300
H=1
Hidden=1
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Clock_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure Clock_Module "PointerUp()"]
MouseActionCursor=0
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=CLOCK
SuiteHeaderRight=240
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Clock_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Clock_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure Clock_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure Clock_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_WidgetMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Clock_Module "DockMenu()"]
ToolTipText=Widget options
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Clock_Module "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure Clock_Module "Hover('WidgetMenuHit',0)"]
HoverTargets=WidgetMenu
HoverPadding=3
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_MeasureHours]
Measure=Time
Format=%R
Group=Clock_Measures
UpdateDivider=-1


[Clock_MeasureDate]
Measure=Time
Format=%a, %B %#d
Group=Clock_Measures
UpdateDivider=-1


[Clock_ClockTime]
Meter=String
FontFace=5x5 Rounded
FontSize=40
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=162
Y=-28
W=300
H=152
ClipString=1
Text=%1
MeasureName=Clock_MeasureHours
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ClockDate]
Meter=String
FontFace=5x5 Rounded
FontSize=8
StringAlign=Center
AntiAlias=0
X=162
Y=88
W=300
H=32
ClipString=1
Text=%1
MeasureName=Clock_MeasureDate
FontColor=139,159,171,255
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ClockFetch]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=clock
State=Hide
OutputType=UTF8
Timeout=4000
UpdateDivider=-1
FinishAction=[!CommandMeasure Clock_Module "ClockReady()"]
Group=Clock_Measures


[Clock_ZoneLabel0]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=12
Y=130
W=68
H=24
ClipString=1
Text=
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneTime0]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=150
Y=129
W=86
H=26
ClipString=1
Text=
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneHit0]
Meter=Shape
X=12
Y=130
Shape=Rectangle 0,0,138,22 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverBorder=0
ToolTipText=
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Clock_Module "Hover('ZoneHit0',1)"]
MouseLeaveAction=[!CommandMeasure Clock_Module "Hover('ZoneHit0',0)"]
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneLabel1]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=12
Y=154
W=68
H=24
ClipString=1
Text=
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneTime1]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=150
Y=153
W=86
H=26
ClipString=1
Text=
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneHit1]
Meter=Shape
X=12
Y=154
Shape=Rectangle 0,0,138,22 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverBorder=0
ToolTipText=
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Clock_Module "Hover('ZoneHit1',1)"]
MouseLeaveAction=[!CommandMeasure Clock_Module "Hover('ZoneHit1',0)"]
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneLabel2]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=12
Y=178
W=68
H=24
ClipString=1
Text=
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneTime2]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=150
Y=177
W=86
H=26
ClipString=1
Text=
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneHit2]
Meter=Shape
X=12
Y=178
Shape=Rectangle 0,0,138,22 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverBorder=0
ToolTipText=
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Clock_Module "Hover('ZoneHit2',1)"]
MouseLeaveAction=[!CommandMeasure Clock_Module "Hover('ZoneHit2',0)"]
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneLabel3]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=174
Y=130
W=68
H=24
ClipString=1
Text=
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=174
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneTime3]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=129
W=86
H=26
ClipString=1
Text=
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneHit3]
Meter=Shape
X=174
Y=130
Shape=Rectangle 0,0,138,22 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverBorder=0
ToolTipText=
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Clock_Module "Hover('ZoneHit3',1)"]
MouseLeaveAction=[!CommandMeasure Clock_Module "Hover('ZoneHit3',0)"]
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneLabel4]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=174
Y=154
W=68
H=24
ClipString=1
Text=
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=174
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneTime4]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=153
W=86
H=26
ClipString=1
Text=
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneHit4]
Meter=Shape
X=174
Y=154
Shape=Rectangle 0,0,138,22 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverBorder=0
ToolTipText=
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Clock_Module "Hover('ZoneHit4',1)"]
MouseLeaveAction=[!CommandMeasure Clock_Module "Hover('ZoneHit4',0)"]
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneLabel5]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=174
Y=178
W=68
H=24
ClipString=1
Text=
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=174
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneTime5]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=177
W=86
H=26
ClipString=1
Text=
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_ZoneHit5]
Meter=Shape
X=174
Y=178
Shape=Rectangle 0,0,138,22 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverBorder=0
ToolTipText=
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Clock_Module "Hover('ZoneHit5',1)"]
MouseLeaveAction=[!CommandMeasure Clock_Module "Hover('ZoneHit5',0)"]
Group=Clock_Meters
UpdateDivider=-1
Container=Clock_Container


[Clock_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=Clock_Measures


[Weather_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[Weather_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=Weather_Measures
EmbeddedName=Weather


[Weather_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure Weather_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure Weather_FX "Finished()"]
UpdateDivider=-1
Group=Weather_Measures


[Weather_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=Weather_Measures
UpdateDivider=4
EmbeddedName=Weather


[Weather_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=Weather_Measures


[Weather_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,436 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure Weather_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure Weather_Module "BodyHover(0)"]
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=435
W=300
H=1
Hidden=1
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Weather_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure Weather_Module "PointerUp()"]
MouseActionCursor=0
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=WEATHER
SuiteHeaderRight=240
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Weather_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Weather_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure Weather_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure Weather_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_WidgetMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Weather_Module "DockMenu()"]
ToolTipText=Widget options
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Weather_Module "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure Weather_Module "Hover('WidgetMenuHit',0)"]
HoverTargets=WidgetMenu
HoverPadding=3
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_WeatherLocation]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=42
Y=36
W=214
H=28
ClipString=1
Text=CORDOBA
Group=Weather_Meters|Weather_WeatherText
SuiteAlign=flex
SuiteBaseX=42
UpdateDivider=4
Container=Weather_Container


[Weather_WeatherTemp]
Meter=String
FontFace=5x5 Rounded
FontSize=21
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=190
Y=47
W=178
H=80
ClipString=1
Text=--
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_WeatherUnit]
Meter=String
FontFace=5x5 Rounded
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=208
Y=67
W=28
H=34
ClipString=1
Text=C
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_WeatherDegree]
Meter=Shape
X=198
Y=79
Shape=Rectangle 0,0,4,4 | Fill Color 0,0,0,0 | StrokeWidth 1 | Stroke Color 235,243,249,255
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_WeatherCondition]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=84
Y=128
W=144
H=26
ClipString=1
Text=LOADING WEATHER
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_WeatherFeels]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Center
AntiAlias=0
X=240
Y=128
W=144
H=26
ClipString=1
Text=FEELS --[\176]C
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastHighLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=5
StringAlign=Center
AntiAlias=0
X=248
Y=156
W=40
H=20
ClipString=1
Text=HI
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastLowLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=5
StringAlign=Center
AntiAlias=0
X=294
Y=156
W=36
H=20
ClipString=1
Text=LO
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_WeatherFetch]
Measure=Plugin
Plugin=RunCommand
Program=%LOCALAPPDATA%\PixelDeckSaver\PixelDeckSaver.exe
Parameter=weather
State=Hide
OutputType=UTF8
Timeout=40000
UpdateDivider=-1
FinishAction=[!CommandMeasure Weather_Module "WeatherReady()"]
Group=Weather_Measures


[Weather_WeatherEdit]
Measure=Plugin
Plugin=RunCommand
Program=%LOCALAPPDATA%\PixelDeckSaver\PixelDeckSaver.exe
Parameter=cities manage
State=Show
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
FinishAction=[!CommandMeasure Weather_Module "WeatherEdited()"]
Group=Weather_Measures


[Weather_WeatherIcon]
Meter=Image
ImageName=#@#WeatherIcons\space-moss\3-d-48.png
X=258
Y=68
W=48
H=48
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDay1]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=180
W=58
H=28
ClipString=1
Text=--
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDesc1]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=104
Y=180
W=112
H=28
ClipString=1
Text=
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastHigh1]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=268
Y=180
W=44
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastLow1]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Right
AntiAlias=0
X=312
Y=180
W=40
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastIcon1]
Meter=Image
ImageName=#@#WeatherIcons\space-moss\3-d-24.png
X=74
Y=180
W=24
H=24
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDay2]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=212
W=58
H=28
ClipString=1
Text=--
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDesc2]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=104
Y=212
W=112
H=28
ClipString=1
Text=
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastHigh2]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=268
Y=212
W=44
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastLow2]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Right
AntiAlias=0
X=312
Y=212
W=40
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastIcon2]
Meter=Image
ImageName=#@#WeatherIcons\space-moss\3-d-24.png
X=74
Y=212
W=24
H=24
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDay3]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=244
W=58
H=28
ClipString=1
Text=--
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDesc3]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=104
Y=244
W=112
H=28
ClipString=1
Text=
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastHigh3]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=268
Y=244
W=44
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastLow3]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Right
AntiAlias=0
X=312
Y=244
W=40
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastIcon3]
Meter=Image
ImageName=#@#WeatherIcons\space-moss\3-d-24.png
X=74
Y=244
W=24
H=24
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDay4]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=276
W=58
H=28
ClipString=1
Text=--
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDesc4]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=104
Y=276
W=112
H=28
ClipString=1
Text=
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastHigh4]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=268
Y=276
W=44
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastLow4]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Right
AntiAlias=0
X=312
Y=276
W=40
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastIcon4]
Meter=Image
ImageName=#@#WeatherIcons\space-moss\3-d-24.png
X=74
Y=276
W=24
H=24
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDay5]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=308
W=58
H=28
ClipString=1
Text=--
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDesc5]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=104
Y=308
W=112
H=28
ClipString=1
Text=
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastHigh5]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=268
Y=308
W=44
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastLow5]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Right
AntiAlias=0
X=312
Y=308
W=40
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastIcon5]
Meter=Image
ImageName=#@#WeatherIcons\space-moss\3-d-24.png
X=74
Y=308
W=24
H=24
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDay6]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=340
W=58
H=28
ClipString=1
Text=--
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDesc6]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=104
Y=340
W=112
H=28
ClipString=1
Text=
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastHigh6]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=268
Y=340
W=44
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastLow6]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Right
AntiAlias=0
X=312
Y=340
W=40
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastIcon6]
Meter=Image
ImageName=#@#WeatherIcons\space-moss\3-d-24.png
X=74
Y=340
W=24
H=24
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDay7]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=372
W=58
H=28
ClipString=1
Text=--
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastDesc7]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=104
Y=372
W=112
H=28
ClipString=1
Text=
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastHigh7]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=268
Y=372
W=44
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastLow7]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Right
AntiAlias=0
X=312
Y=372
W=40
H=28
ClipString=1
Text=--[\176]
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_ForecastIcon7]
Meter=Image
ImageName=#@#WeatherIcons\space-moss\3-d-24.png
X=74
Y=372
W=24
H=24
Group=Weather_Meters|Weather_WeatherText
UpdateDivider=4
Container=Weather_Container


[Weather_WeatherFooter]
Meter=String
FontFace=5x5 Rounded
FontSize=4.5
StringAlign=Center
AntiAlias=0
X=162
Y=410
W=300
H=18
ClipString=1
Text=OPEN-METEO
Group=Weather_Meters|Weather_WeatherText
FontColor=139,159,171,255
UpdateDivider=4
Container=Weather_Container


[Weather_CityPrev]
Meter=Image
ImageName=#@#Icons\arrow-left.png
ImageTint=142,239,194,255
X=16
Y=44
W=16
H=16
Hidden=1
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_CityPrevHit]
Meter=Shape
X=12
Y=40
Shape=Rectangle 0,0,24,24 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
LeftMouseUpAction=[!CommandMeasure Weather_Module "WeatherCity('prev')"]
ToolTipText=Previous saved city
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Weather_Module "Hover('CityPrevHit',1)"]
MouseLeaveAction=[!CommandMeasure Weather_Module "Hover('CityPrevHit',0)"]
HoverTargets=CityPrev
HoverPadding=3
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_CityAdd]
Meter=Image
ImageName=#@#Icons\plus.png
ImageTint=142,239,194,255
X=264
Y=44
W=16
H=16
Hidden=1
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_CityAddHit]
Meter=Shape
X=260
Y=40
Shape=Rectangle 0,0,24,24 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
LeftMouseUpAction=[!CommandMeasure Weather_Module "WeatherManage()"]
ToolTipText=Add or manage weather cities
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Weather_Module "Hover('CityAddHit',1)"]
MouseLeaveAction=[!CommandMeasure Weather_Module "Hover('CityAddHit',0)"]
HoverTargets=CityAdd
HoverPadding=3
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_CityNext]
Meter=Image
ImageName=#@#Icons\arrow-right.png
ImageTint=142,239,194,255
X=292
Y=44
W=16
H=16
Hidden=1
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_CityNextHit]
Meter=Shape
X=288
Y=40
Shape=Rectangle 0,0,24,24 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
LeftMouseUpAction=[!CommandMeasure Weather_Module "WeatherCity('next')"]
ToolTipText=Next saved city
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Weather_Module "Hover('CityNextHit',1)"]
MouseLeaveAction=[!CommandMeasure Weather_Module "Hover('CityNextHit',0)"]
HoverTargets=CityNext
HoverPadding=3
Group=Weather_Meters
UpdateDivider=4
Container=Weather_Container


[Weather_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=Weather_Measures


[NowPlaying_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[NowPlaying_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=NowPlaying_Measures
EmbeddedName=NowPlaying


[NowPlaying_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure NowPlaying_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure NowPlaying_FX "Finished()"]
UpdateDivider=-1
Group=NowPlaying_Measures


[NowPlaying_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=NowPlaying_Measures
UpdateDivider=1
EmbeddedName=NowPlaying


[NowPlaying_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=NowPlaying_Measures


[NowPlaying_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,160 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure NowPlaying_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "BodyHover(0)"]
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=159
W=300
H=1
Hidden=1
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure NowPlaying_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure NowPlaying_Module "PointerUp()"]
MouseActionCursor=0
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=NOW PLAYING
SuiteHeaderRight=198
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure NowPlaying_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure NowPlaying_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_WidgetMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure NowPlaying_Module "DockMenu()"]
ToolTipText=Widget options
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('WidgetMenuHit',0)"]
HoverTargets=WidgetMenu
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_MeasurePlayer]
Measure=Plugin
Plugin=WebNowPlaying
PlayerType=Title
Substitute="":"NOTHING PLAYING"
Group=NowPlaying_Measures
UpdateDivider=1


[NowPlaying_MeasureArtist]
Measure=Plugin
Plugin=WebNowPlaying
PlayerType=Artist
Group=NowPlaying_Measures
UpdateDivider=1


[NowPlaying_MeasureState]
Measure=Plugin
Plugin=WebNowPlaying
PlayerType=State
Substitute="1":"||","2":">","0":">"
Group=NowPlaying_Measures
UpdateDivider=1


[NowPlaying_MeasureCover]
Measure=Plugin
Plugin=WebNowPlaying
PlayerType=Cover
Disabled=1
UpdateDivider=4
Group=NowPlaying_Measures


[NowPlaying_MeasureAppVolumeParent]
Measure=Plugin
Plugin=AppVolume
IgnoreSystemSound=1
Group=NowPlaying_Measures
UpdateDivider=1


[NowPlaying_MeasureVolume]
Measure=Plugin
Plugin=AppVolume
Disabled=1
Parent=NowPlaying_MeasureAppVolumeParent
AppName=Spotify.exe
NumberType=Volume
Group=NowPlaying_Measures
UpdateDivider=1


[NowPlaying_MeasureVolumeCalc]
Measure=Calc
Formula=NowPlaying_MeasureVolume
MinValue=0
MaxValue=1
Group=NowPlaying_Measures
UpdateDivider=1


[NowPlaying_PlayerMode]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=46
Y=7
W=20
H=27
ClipString=1
Text=+
FontColor=142,239,194,255
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_SpotifyIcon]
Meter=Image
ImageName=#@#Icons\spotify.png
X=15
Y=11
W=16
H=16
ImageTint=142,239,194,255
Hidden=1
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_SpotifyHit]
Meter=Shape
X=8
Y=4
Shape=Rectangle 0,0,30,32 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
LeftMouseUpAction=[!CommandMeasure NowPlaying_SpotifyLaunch Run]
ToolTipText=Open or focus Spotify
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('SpotifyHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('SpotifyHit',0)"]
HoverTargets=SpotifyIcon
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_SpotifyLaunch]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=spotify
State=Hide
UpdateDivider=-1
Group=NowPlaying_Measures


[NowPlaying_PlayerModeHit]
Meter=Shape
X=36
Y=4
Shape=Rectangle 0,0,28,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure NowPlaying_Module "TogglePlayerMode()"]
MouseActionCursor=1
ToolTipText=Expand or collapse Now Playing
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('PlayerModeHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('PlayerModeHit',0)"]
HoverTargets=PlayerMode
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_CoverFrame]
Meter=Shape
X=12
Y=38
Shape=Rectangle 0,0,300,96 | Fill Color 23,35,44,45 | StrokeWidth 0
Hidden=1
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_CoverFallback]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=162
Y=70
W=280
H=27
ClipString=1
Text=MUSIC
Hidden=1
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_CoverArt]
Meter=Image
X=114
Y=38
W=96
H=96
PreserveAspectRatio=2
Hidden=1
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_MeterTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=12
Y=38
W=300
H=34
ClipString=1
Text=%1
MeasureName=NowPlaying_MeasurePlayer
ToolTipText=%1
SuiteAlign=center
SuiteBaseX=12
MouseActionCursor=0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('MeterTitle',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('MeterTitle',0)"]
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_MeterArtist]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
StringAlign=Left
AntiAlias=0
X=12
Y=66
W=300
H=29
ClipString=1
Text=%1
MeasureName=NowPlaying_MeasureArtist
FontColor=139,159,171,255
SuiteAlign=center
SuiteBaseX=12
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VisualCanvas]
Meter=Shape
X=12
Y=38
Shape=Rectangle 0,0,300,96 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VisualPrev]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=22
Y=74
W=20
H=27
ClipString=1
Text=<
Hidden=1
FontColor=142,239,194,255
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VisualPrevHit]
Meter=Shape
X=8
Y=64
Shape=Rectangle 0,0,28,44 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure NowPlaying_Module "CycleVisual(-1)"]
ToolTipText=Previous or next visual style
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('VisualPrevHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('VisualPrevHit',0)"]
HoverTargets=VisualPrev
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VisualNext]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=300
Y=74
W=20
H=27
ClipString=1
Text=>
Hidden=1
FontColor=142,239,194,255
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VisualNextHit]
Meter=Shape
X=286
Y=64
Shape=Rectangle 0,0,28,44 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure NowPlaying_Module "CycleVisual(1)"]
ToolTipText=Previous or next visual style
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('VisualNextHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('VisualNextHit',0)"]
HoverTargets=VisualNext
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_MeterPrev]
Meter=String
FontFace=5x5 Rounded
FontSize=11
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=76
Y=86
W=46
H=42
ClipString=1
Text=<<
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_MeterPlayPause]
Meter=String
FontFace=5x5 Rounded
FontSize=11
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=162
Y=86
W=46
H=42
ClipString=1
Text=%1
MeasureName=NowPlaying_MeasureState
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_MeterNext]
Meter=String
FontFace=5x5 Rounded
FontSize=11
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=248
Y=86
W=46
H=42
ClipString=1
Text=>>
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_MeterPrevHit]
Meter=Shape
X=53
Y=84
Shape=Rectangle 0,0,46,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure NowPlaying_MeasurePlayer Previous]
MouseActionCursor=1
ToolTipText=Previous
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('MeterPrevHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('MeterPrevHit',0)"]
HoverTargets=MeterPrev
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_MeterPlayPauseHit]
Meter=Shape
X=139
Y=84
Shape=Rectangle 0,0,46,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure NowPlaying_MeasurePlayer PlayPause]
MouseActionCursor=1
ToolTipText=PlayPause
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('MeterPlayPauseHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('MeterPlayPauseHit',0)"]
HoverTargets=MeterPlayPause
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_MeterNextHit]
Meter=Shape
X=225
Y=84
Shape=Rectangle 0,0,46,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure NowPlaying_MeasurePlayer Next]
MouseActionCursor=1
ToolTipText=Next
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('MeterNextHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('MeterNextHit',0)"]
HoverTargets=MeterNext
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VolumeDrag]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=drag-volume 0 202
State=Hide
OutputType=UTF8
DynamicVariables=1
UpdateDivider=-1
Timeout=25000
Group=NowPlaying_Measures


[NowPlaying_VolumeTrack]
Meter=Shape
X=22
Y=125
Shape=Rectangle 0,0,236,6 | Fill Color 42,56,66,255 | StrokeWidth 0
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VolumeFill]
Meter=Bar
MeasureName=NowPlaying_MeasureVolumeCalc
BarOrientation=Horizontal
X=22
Y=125
W=236
H=6
BarColor=142,239,194,255
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VolumeThumb]
Meter=Shape
X=19
Y=121
Shape=Rectangle 0,0,6,14 | Fill Color 225,245,236,255 | StrokeWidth 0
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VolumePercent]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=116
W=48
H=28
ClipString=1
Text=--
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VolumeHit]
Meter=Shape
X=22
Y=115
Shape=Rectangle 0,0,236,20 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure NowPlaying_Module "StartVolumeDrag()"]
LeftMouseUpAction=[!CommandMeasure NowPlaying_Module "SetVolume($MouseX:%$)"]
MouseScrollUpAction=[!CommandMeasure NowPlaying_Module "AdjustVolume(2)"]
MouseScrollDownAction=[!CommandMeasure NowPlaying_Module "AdjustVolume(-2)"]
MouseActionCursor=1
MouseActionCursorName=SIZE_WE
ToolTipText=Spotify volume / drag or click / mouse wheel changes 2%
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('VolumeHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('VolumeHit',0)"]
HoverTargets=VolumeTrack
HoverPadding=2
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_VolumePercentHit]
Meter=Shape
X=264
Y=118
Shape=Rectangle 0,0,60,26 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure NowPlaying_Module "ToggleMute()"]
MouseActionCursor=1
ToolTipText=Click the percentage to mute or unmute Spotify. Keeps its volume level.
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure NowPlaying_Module "Hover('VolumePercentHit',1)"]
MouseLeaveAction=[!CommandMeasure NowPlaying_Module "Hover('VolumePercentHit',0)"]
HoverTargets=VolumePercent
HoverPadding=3
Group=NowPlaying_Meters
UpdateDivider=1
Container=NowPlaying_Container


[NowPlaying_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=NowPlaying_Measures


[ScreenModes_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[ScreenModes_FX]
Measure=Script
ScriptFile=#SKINSPATH#PixelDeck\@Resources\Fade.lua
UpdateDivider=-1
Group=ScreenModes_Measures
EmbeddedName=ScreenModes


[ScreenModes_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure ScreenModes_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure ScreenModes_FX "Finished()"]
UpdateDivider=-1
Group=ScreenModes_Measures


[ScreenModes_Module]
Measure=Script
ScriptFile=#SKINSPATH#PixelDeck\@Resources\ScreenModesHost.lua
Group=ScreenModes_Measures
UpdateDivider=4
EmbeddedName=ScreenModes


[ScreenModes_Widget]
Measure=Script
ScriptFile=#SKINSPATH#PixelDeckSaver\@Resources\Widget.lua
Group=ScreenModes_Measures
UpdateDivider=4
EmbeddedName=ScreenModes


[ScreenModes_PendingTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Pulse,100,120
Pulse=[!CommandMeasure ScreenModes_Widget "Pulse()"]
UpdateDivider=-1
Group=ScreenModes_Measures


[ScreenModes_Action]
Measure=Plugin
Plugin=RunCommand
Program=%LOCALAPPDATA%\PixelDeckSaver\PixelDeckSaver.exe
Parameter=idle-status
State=Hide
OutputType=UTF8
Timeout=4000
UpdateDivider=-1
FinishAction=[!CommandMeasure ScreenModes_Widget "Finished()"]
Group=ScreenModes_Measures


[ScreenModes_Status]
Measure=Plugin
Plugin=RunCommand
Program=%LOCALAPPDATA%\PixelDeckSaver\PixelDeckSaver.exe
Parameter=idle-status
State=Hide
OutputType=UTF8
Timeout=4000
UpdateDivider=30
FinishAction=[!CommandMeasure ScreenModes_Widget "Status()"]
Group=ScreenModes_Measures


[ScreenModes_Panel]
Meter=Shape
Shape=Rectangle 0,0,324,198 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
MouseOverAction=[!CommandMeasure ScreenModes_Module "Chrome(1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Module "Chrome(0)"]
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_Separator]
Meter=Image
ImageName=#SKINSPATH#PixelDeck\@Resources\Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=197
W=300
H=1
Hidden=1
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_Title]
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
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_ModeCover]
Meter=Shape
X=12
Y=34
Shape=Rectangle 0,0,146,76 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=ModeCoverIcon,ModeCoverLabel
HoverPadding=6
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_ModeCoverIcon]
Meter=Image
ImageName=#SKINSPATH#PixelDeck\@Resources\Icons\cover.png
ImageTint=139,159,171,255
X=73
Y=38
W=24
H=24
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_ModeCoverLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
AntiAlias=0
StringAlign=Center
X=85
Y=61
W=140
H=25
ClipString=1
Text=SCREENSAVER
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_ModeOff]
Meter=Shape
X=166
Y=34
Shape=Rectangle 0,0,146,76 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=ModeOffIcon,ModeOffLabel
HoverPadding=6
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_ModeOffIcon]
Meter=Image
ImageName=#SKINSPATH#PixelDeck\@Resources\Icons\screens-off.png
ImageTint=139,159,171,255
X=227
Y=38
W=24
H=24
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_ModeOffLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
AntiAlias=0
StringAlign=Center
X=239
Y=61
W=140
H=25
ClipString=1
Text=SCREENS OFF
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_Start]
Meter=Shape
X=12
Y=120
Shape=Rectangle 0,0,146,30 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=StartIcon,StartLabel
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_StartIcon]
Meter=Image
ImageName=#SKINSPATH#PixelDeck\@Resources\Icons\play.png
ImageTint=142,239,194,255
X=50
Y=129
W=12
H=12
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_StartLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
AntiAlias=0
StringAlign=Center
X=96
Y=120
W=100
H=27
ClipString=1
Text=START
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_Auto]
Meter=Shape
X=166
Y=120
Shape=Rectangle 0,0,146,30 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=AutoLabel,AutoState
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_AutoLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
AntiAlias=0
StringAlign=Left
X=178
Y=121
W=64
H=25
ClipString=1
Text=AUTO
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_AutoState]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
AntiAlias=0
StringAlign=Right
X=300
Y=121
W=50
H=25
ClipString=1
Text=ON
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_DelayLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
AntiAlias=0
StringAlign=Left
X=12
Y=154
W=132
H=25
ClipString=1
Text=AFTER
SuiteAlign=flex
SuiteBaseX=12
FontColor=139,159,171,255
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_Minus]
Meter=Shape
X=166
Y=152
Shape=Rectangle 0,0,28,32 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=MinusLabel
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_Plus]
Meter=Shape
X=284
Y=152
Shape=Rectangle 0,0,28,32 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=PlusLabel
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_MinusLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
AntiAlias=0
StringAlign=Center
X=180
Y=153
W=24
H=27
ClipString=1
Text=-
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_PlusLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
AntiAlias=0
StringAlign=Center
X=298
Y=153
W=24
H=27
ClipString=1
Text=+
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_Delay]
Meter=String
FontFace=5x5 Rounded
FontSize=6.5
FontColor=235,243,249,255
AntiAlias=0
StringAlign=Center
X=239
Y=154
W=82
H=25
ClipString=1
Text=15 MIN
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_Hint]
Meter=String
FontFace=5x5 Rounded
FontSize=5.5
AntiAlias=0
StringAlign=Center
X=162
Y=180
W=300
H=21
ClipString=1
Text=
Hidden=1
FontColor=240,138,138,255
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_CoverageLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=5.25
AntiAlias=0
StringAlign=Center
X=85
Y=84
W=132
H=20
ClipString=1
Text=ALL SCREENS
FontColor=139,159,171,255
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_ModeCoverHit]
Meter=Shape
X=12
Y=34
Shape=Rectangle 0,0,146,76 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!UpdateMeter ScreenModes_ModeCoverHit]
LeftMouseUpAction=[!CommandMeasure ScreenModes_Widget "Select('cover')"]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('ModeCover',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('ModeCover',0)"]
MouseActionCursor=1
ToolTipText=Clock and seven-day weather on the selected displays. Click the caption to choose coverage.
ToolTipHidden=1
HoverTargets=ModeCoverIcon,ModeCoverLabel
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_ModeOffHit]
Meter=Shape
X=166
Y=34
Shape=Rectangle 0,0,146,76 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!UpdateMeter ScreenModes_ModeOffHit]
LeftMouseUpAction=[!CommandMeasure ScreenModes_Widget "Select('off')"]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('ModeOff',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('ModeOff',0)"]
MouseActionCursor=1
ToolTipText=Put the screens into standby. Background work continues; startup mouse movement is ignored for two seconds.
ToolTipHidden=1
HoverTargets=ModeOffIcon,ModeOffLabel
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_StartHit]
Meter=Shape
X=12
Y=120
Shape=Rectangle 0,0,146,30 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!UpdateMeter ScreenModes_StartHit]
LeftMouseUpAction=[!CommandMeasure ScreenModes_Widget "Run('launch')"]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('Start',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('Start',0)"]
MouseActionCursor=1
ToolTipText=Start or stop the selected mode now. Screensaver exit: Ctrl+Alt+Shift+S.
ToolTipHidden=1
HoverTargets=StartIcon,StartLabel
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_AutoHit]
Meter=Shape
X=166
Y=120
Shape=Rectangle 0,0,146,30 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!UpdateMeter ScreenModes_AutoHit]
LeftMouseUpAction=[!CommandMeasure ScreenModes_Widget "Toggle()"]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('Auto',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('Auto',0)"]
MouseActionCursor=1
ToolTipText=Enable or disable automatic start after the idle delay below.
ToolTipHidden=1
HoverTargets=AutoLabel,AutoState
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_MinusHit]
Meter=Shape
X=166
Y=152
Shape=Rectangle 0,0,28,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!UpdateMeter ScreenModes_MinusHit]
LeftMouseUpAction=[!CommandMeasure ScreenModes_Widget "Change(-1)"]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('Minus',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('Minus',0)"]
MouseActionCursor=1
ToolTipText=Shorter idle delay
ToolTipHidden=1
HoverTargets=MinusLabel
HoverPadding=3
HoverBox=5,8,18,18
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_PlusHit]
Meter=Shape
X=284
Y=152
Shape=Rectangle 0,0,28,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!UpdateMeter ScreenModes_PlusHit]
LeftMouseUpAction=[!CommandMeasure ScreenModes_Widget "Change(1)"]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('Plus',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('Plus',0)"]
MouseActionCursor=1
ToolTipText=Longer idle delay
ToolTipHidden=1
HoverTargets=PlusLabel
HoverPadding=3
HoverBox=5,8,18,18
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_PendingSpinner]
Meter=Shape
X=50
Y=129
Shape=Rectangle 0,0,0,0 | StrokeWidth 0
Hidden=1
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_CoverageHit]
Meter=Shape
X=20
Y=90
Shape=Rectangle 0,0,130,18 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!UpdateMeter ScreenModes_CoverageHit]
LeftMouseUpAction=[!CommandMeasure ScreenModes_Widget "Coverage()"]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('CoverageHit',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('CoverageHit',0)"]
ToolTipText=Screensaver coverage: all displays, or main display with the others off
ToolTipHidden=1
MouseActionCursor=1
HoverTargets=CoverageLabel
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_HintHit]
Meter=Shape
X=12
Y=182
Shape=Rectangle 0,0,300,16 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
LeftMouseDownAction=[!UpdateMeter ScreenModes_HintHit]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('HintHit',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('HintHit',0)"]
ToolTipText=
ToolTipHidden=1
HoverTargets=Hint
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_CoverageMenu]
Measure=Plugin
Plugin=RunCommand
Program=#SKINSPATH#PixelDeck\@Resources\PixelDeck.exe
Parameter=deck-menu coverage 20 90 130 18 324 198 ScreenModes
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=ScreenModes_Measures


[ScreenModes_PopToggle]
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
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
LeftMouseDownAction=[!UpdateMeter ScreenModes_PopHit]
LeftMouseUpAction=[!CommandMeasure ScreenModes_Module "Toggle()"]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('PopHit',0)"]
ToolTipText=Float or dock Screen Modes. Right-click to choose a dock.
ToolTipHidden=1
MouseActionCursor=1
RightMouseUpAction=[!CommandMeasure ScreenModes_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_WidgetMenu]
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
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
LeftMouseDownAction=[!UpdateMeter ScreenModes_WidgetMenuHit]
LeftMouseUpAction=[!CommandMeasure ScreenModes_Module "DockMenu()"]
MouseOverAction=[!CommandMeasure ScreenModes_Widget "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure ScreenModes_Widget "Hover('WidgetMenuHit',0)"]
ToolTipText=Choose a dock, float this widget, or change its order
ToolTipHidden=1
MouseActionCursor=1
HoverTargets=WidgetMenu
HoverPadding=3
Group=ScreenModes_Meters
UpdateDivider=4
Container=ScreenModes_Container


[ScreenModes_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#SKINSPATH#PixelDeck\@Resources\PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 198 ScreenModes ScreenModes
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=ScreenModes_Measures


[System_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[System_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=System_Measures
EmbeddedName=System


[System_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure System_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure System_FX "Finished()"]
UpdateDivider=-1
Group=System_Measures


[System_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=System_Measures
UpdateDivider=4
EmbeddedName=System


[System_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=System_Measures


[System_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,328 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure System_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure System_Module "BodyHover(0)"]
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=327
W=300
H=1
Hidden=1
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure System_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure System_Module "PointerUp()"]
MouseActionCursor=0
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=SYSTEM
SuiteHeaderRight=240
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure System_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure System_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure System_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure System_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_WidgetMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure System_Module "DockMenu()"]
ToolTipText=Widget options
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure System_Module "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure System_Module "Hover('WidgetMenuHit',0)"]
HoverTargets=WidgetMenu
HoverPadding=3
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_SysCPU]
Measure=CPU
Processor=0
UpdateDivider=4
Group=System_Measures


[System_SysMemory]
Measure=PhysicalMemory

UpdateDivider=8
Group=System_Measures


[System_SysMemoryTotal]
Measure=PhysicalMemory
Total=1
UpdateDivider=8
Group=System_Measures


[System_SysDown]
Measure=NetIn
Interface=Best
DynamicVariables=1
UpdateDivider=4
Group=System_Measures


[System_SysUp]
Measure=NetOut
Interface=Best
DynamicVariables=1
UpdateDivider=4
Group=System_Measures


[System_SysCFree]
Measure=FreeDiskSpace
Drive=C:
UpdateDivider=120
Group=System_Measures


[System_SysCTotal]
Measure=FreeDiskSpace
Drive=C:
Total=1
UpdateDivider=120
Group=System_Measures


[System_SysDFree]
Measure=FreeDiskSpace
Drive=D:
UpdateDivider=120
Group=System_Measures


[System_SysDTotal]
Measure=FreeDiskSpace
Drive=D:
Total=1
UpdateDivider=120
Group=System_Measures


[System_CpuLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Left
AntiAlias=0
X=12
Y=35
W=90
H=27
ClipString=1
Text=CPU
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_CpuValue]
Meter=String
FontFace=5x5 Rounded
FontSize=9
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=32
W=184
H=34
ClipString=1
Text=--%
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_CpuTrace]
Meter=Shape
X=12
Y=66
Shape=Line 0,12,300,12 | StrokeWidth 1 | Stroke Color 142,239,194,110
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_MemoryLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Left
AntiAlias=0
X=12
Y=87
W=80
H=27
ClipString=1
Text=RAM
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_MemoryValue]
Meter=String
FontFace=5x5 Rounded
FontSize=8
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=85
W=224
H=31
ClipString=1
Text=-- / -- GB
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_MemoryPercent]
Meter=String
FontFace=5x5 Rounded
FontSize=5
StringAlign=Right
AntiAlias=0
X=312
Y=110
W=170
H=22
ClipString=1
Text=--% USED
FontColor=139,159,171,255
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_NetworkLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=12
Y=140
W=200
H=23
ClipString=1
Text=NETWORK
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_DownLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=12
Y=163
W=80
H=24
ClipString=1
Text=DOWN
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_DownValue]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=161
W=166
H=27
ClipString=1
Text=-- MB/s
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_DownTrace]
Meter=Shape
X=78
Y=173
Shape=Line 0,8,76,8 | StrokeWidth 1 | Stroke Color 142,239,194,90
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_UpLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=12
Y=191
W=80
H=24
ClipString=1
Text=UP
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_UpValue]
Meter=String
FontFace=5x5 Rounded
FontSize=7
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=189
W=166
H=27
ClipString=1
Text=-- MB/s
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_UpTrace]
Meter=Shape
X=78
Y=201
Shape=Line 0,8,76,8 | StrokeWidth 1 | Stroke Color 142,239,194,90
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_StorageLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=12
Y=228
W=300
H=23
ClipString=1
Text=STORAGE / FREE
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_CLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=12
Y=251
W=40
H=23
ClipString=1
Text=C:
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_CValue]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=250
W=258
H=24
ClipString=1
Text=-- FREE
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_CTrack]
Meter=Shape
X=12
Y=277
Shape=Rectangle 0,0,300,2 | Fill Color 42,56,66,150 | StrokeWidth 0
Shape2=Rectangle 0,0,0,2 | Fill Color 142,239,194,200 | StrokeWidth 0
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_DLabel]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Left
AntiAlias=0
X=12
Y=287
W=40
H=23
ClipString=1
Text=D:
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=12
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_DValue]
Meter=String
FontFace=5x5 Rounded
FontSize=6
FontColor=235,243,249,255
StringAlign=Right
AntiAlias=0
X=312
Y=286
W=258
H=24
ClipString=1
Text=-- FREE
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_DTrack]
Meter=Shape
X=12
Y=313
Shape=Rectangle 0,0,300,2 | Fill Color 42,56,66,150 | StrokeWidth 0
Shape2=Rectangle 0,0,0,2 | Fill Color 142,239,194,200 | StrokeWidth 0
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_SystemDetailHit]
Meter=Shape
X=6
Y=32
Shape=Rectangle 0,0,312,48 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=CpuLabel,CpuValue
HoverPadding=4
LeftMouseUpAction=[!CommandMeasure System_TaskManager Run]
ToolTipText=Total processor usage. Click for Task Manager. RAM is physical memory; network is active-adapter traffic, including LAN.
MouseActionCursor=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure System_Module "Hover('SystemDetailHit',1)"]
MouseLeaveAction=[!CommandMeasure System_Module "Hover('SystemDetailHit',0)"]
Group=System_Meters
UpdateDivider=4
Container=System_Container


[System_TaskManager]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=task-manager
State=Hide
UpdateDivider=-1
Group=System_Measures


[System_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=System_Measures


[TextFiles_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[TextFiles_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=TextFiles_Measures
EmbeddedName=TextFiles


[TextFiles_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure TextFiles_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure TextFiles_FX "Finished()"]
UpdateDivider=-1
Group=TextFiles_Measures


[TextFiles_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=TextFiles_Measures
UpdateDivider=4
EmbeddedName=TextFiles


[TextFiles_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=TextFiles_Measures


[TextFiles_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,328 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure TextFiles_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "BodyHover(0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=327
W=300
H=1
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure TextFiles_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure TextFiles_Module "PointerUp()"]
MouseActionCursor=0
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=TEXT FILES
SuiteHeaderRight=240
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure TextFiles_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure TextFiles_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_WidgetMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure TextFiles_Module "DockMenu()"]
ToolTipText=Widget options
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('WidgetMenuHit',0)"]
HoverTargets=WidgetMenu
HoverPadding=3
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_UI]
Measure=Script
ScriptFile=#@#TextFiles.lua
UpdateDivider=1
Group=TextFiles_Measures
EmbeddedName=TextFiles


[TextFiles_TextView]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=text-files view 0 0
State=Hide
OutputType=UTF8
Timeout=8000
UpdateDivider=-1
FinishAction=[!CommandMeasure TextFiles_UI "PreviewReady()"]
Group=TextFiles_Measures


[TextFiles_TextEditor]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=text-files editor edit 0
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
FinishAction=[!CommandMeasure TextFiles_UI "EditorDone()"]
Group=TextFiles_Measures


[TextFiles_Smaller]
Meter=String
FontFace=5x5 Rounded
FontSize=6.4
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=258
Y=40
W=34
H=25
ClipString=1
Text=A-
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_SmallerHit]
Meter=Shape
X=241
Y=38
Shape=Rectangle 0,0,34,25 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=Smaller
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Zoom(-1)"]
ToolTipText=Smaller preview text
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('SmallerHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('SmallerHit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_Larger]
Meter=String
FontFace=5x5 Rounded
FontSize=6.4
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=295
Y=40
W=34
H=25
ClipString=1
Text=A+
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_LargerHit]
Meter=Shape
X=278
Y=38
Shape=Rectangle 0,0,34,25 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=Larger
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Zoom(1)"]
ToolTipText=Larger preview text
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('LargerHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('LargerHit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_OpenFile]
Meter=String
FontFace=5x5 Rounded
FontSize=6.4
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=36
Y=40
W=52
H=25
ClipString=1
Text=OPEN
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_OpenFileHit]
Meter=Shape
X=10
Y=38
Shape=Rectangle 0,0,52,25 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=OpenFile
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Editor('open')"]
ToolTipText=Open one or more text files
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('OpenFileHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('OpenFileHit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_NewFile]
Meter=String
FontFace=5x5 Rounded
FontSize=6.4
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=85
Y=40
W=42
H=25
ClipString=1
Text=NEW
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_NewFileHit]
Meter=Shape
X=64
Y=38
Shape=Rectangle 0,0,42,25 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=NewFile
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Editor('new')"]
ToolTipText=Start a new plain-text note
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('NewFileHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('NewFileHit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_EditFile]
Meter=String
FontFace=5x5 Rounded
FontSize=6.4
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=133
Y=40
W=50
H=25
ClipString=1
Text=EDIT
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_EditFileHit]
Meter=Shape
X=108
Y=38
Shape=Rectangle 0,0,50,25 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=EditFile
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Editor('edit')"]
ToolTipText=Open the selected file in the tabbed editor
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('EditFileHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('EditFileHit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_ReadAgain]
Meter=String
FontFace=5x5 Rounded
FontSize=6.4
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=199
Y=40
W=78
H=25
ClipString=1
Text=REFRESH
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_ReadAgainHit]
Meter=Shape
X=160
Y=38
Shape=Rectangle 0,0,78,25 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=ReadAgain
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "RefreshPreview()"]
ToolTipText=Read the saved text and tab list again
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('ReadAgainHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('ReadAgainHit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_TabPrev]
Meter=String
FontFace=5x5 Rounded
FontSize=6.4
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=21
Y=72
W=18
H=25
ClipString=1
Text=<
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_TabPrevHit]
Meter=Shape
X=12
Y=70
Shape=Rectangle 0,0,18,25 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=TabPrev
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Step(-1)"]
ToolTipText=Previous file
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('TabPrevHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('TabPrevHit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_TabNext]
Meter=String
FontFace=5x5 Rounded
FontSize=6.4
FontColor=235,243,249,255
StringAlign=Center
AntiAlias=0
X=303
Y=72
W=18
H=25
ClipString=1
Text=>
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_TabNextHit]
Meter=Shape
X=294
Y=70
Shape=Rectangle 0,0,18,25 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=TabNext
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Step(1)"]
ToolTipText=Next file
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('TabNextHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('TabNextHit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_FileTab1]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=37
Y=74
W=59
H=20
Text=
ClipString=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_FileUnderline1]
Meter=Shape
X=33
Y=96
Shape=Rectangle 0,0,83,1 | Fill Color 142,239,194,185 | StrokeWidth 0
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_FileHit1]
Meter=Shape
X=33
Y=70
Shape=Rectangle 0,0,63,26 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=FileTab1
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Select(1)"]
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('FileHit1',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('FileHit1',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_CloseTab1]
Meter=String
FontFace=Consolas
FontSize=9
StringAlign=Center
AntiAlias=0
X=106
Y=73
W=19
H=20
ClipString=1
Text=x
Hidden=1
FontColor=139,159,171,255
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_CloseTab1Hit]
Meter=Shape
X=96
Y=70
Shape=Rectangle 0,0,20,26 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=CloseTab1
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Close(1)"]
ToolTipText=Close tab without deleting the file
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('CloseTab1Hit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('CloseTab1Hit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_FileTab2]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=124
Y=74
W=59
H=20
Text=
ClipString=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_FileUnderline2]
Meter=Shape
X=120
Y=96
Shape=Rectangle 0,0,83,1 | Fill Color 142,239,194,185 | StrokeWidth 0
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_FileHit2]
Meter=Shape
X=120
Y=70
Shape=Rectangle 0,0,63,26 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=FileTab2
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Select(2)"]
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('FileHit2',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('FileHit2',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_CloseTab2]
Meter=String
FontFace=Consolas
FontSize=9
StringAlign=Center
AntiAlias=0
X=193
Y=73
W=19
H=20
ClipString=1
Text=x
Hidden=1
FontColor=139,159,171,255
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_CloseTab2Hit]
Meter=Shape
X=183
Y=70
Shape=Rectangle 0,0,20,26 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=CloseTab2
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Close(2)"]
ToolTipText=Close tab without deleting the file
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('CloseTab2Hit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('CloseTab2Hit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_FileTab3]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=211
Y=74
W=59
H=20
Text=
ClipString=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_FileUnderline3]
Meter=Shape
X=207
Y=96
Shape=Rectangle 0,0,83,1 | Fill Color 142,239,194,185 | StrokeWidth 0
Hidden=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_FileHit3]
Meter=Shape
X=207
Y=70
Shape=Rectangle 0,0,63,26 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=FileTab3
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Select(3)"]
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('FileHit3',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('FileHit3',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_CloseTab3]
Meter=String
FontFace=Consolas
FontSize=9
StringAlign=Center
AntiAlias=0
X=280
Y=73
W=19
H=20
ClipString=1
Text=x
Hidden=1
FontColor=139,159,171,255
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_CloseTab3Hit]
Meter=Shape
X=270
Y=70
Shape=Rectangle 0,0,20,26 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=CloseTab3
LeftMouseUpAction=[!CommandMeasure TextFiles_UI "Close(3)"]
ToolTipText=Close tab without deleting the file
Hidden=1
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('CloseTab3Hit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('CloseTab3Hit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine1]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine2]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine3]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine4]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine5]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine6]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine7]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine8]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine9]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine10]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine11]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine12]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine13]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine14]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine15]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine16]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine17]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine18]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine19]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine20]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine21]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine22]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine23]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine24]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine25]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine26]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine27]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine28]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine29]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine30]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine31]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine32]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine33]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine34]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine35]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine36]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine37]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine38]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine39]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine40]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine41]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine42]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine43]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine44]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine45]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine46]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine47]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine48]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine49]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine50]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine51]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine52]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine53]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine54]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine55]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine56]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine57]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine58]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine59]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewLine60]
Meter=String
FontFace=Consolas
FontSize=9
FontColor=235,243,249,255
StringAlign=Left
X=16
Y=105
W=291
H=16
Text=
Hidden=1
ClipString=1
AntiAlias=1
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewHint]
Meter=String
FontFace=5x5 Rounded
FontSize=6.7
StringAlign=Center
AntiAlias=0
X=162
Y=142
W=295
H=30
ClipString=1
Text=OPEN A FILE OR START A NOTE
FontColor=139,159,171,255
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewPosition]
Meter=String
FontFace=Consolas
FontSize=7
StringAlign=Right
AntiAlias=0
X=306
Y=305
W=110
H=20
ClipString=1
Text=
FontColor=139,159,171,255
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_PreviewScroll]
Meter=Shape
X=12
Y=102
Shape=Rectangle 0,0,300,150 | Fill Color 0,0,0,1 | StrokeWidth 0
MouseScrollUpAction=[!CommandMeasure TextFiles_UI "Scroll(-1)"]
MouseScrollDownAction=[!CommandMeasure TextFiles_UI "Scroll(1)"]
LeftMouseDoubleClickAction=[!CommandMeasure TextFiles_UI "Editor('edit')"]
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('PreviewScroll',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('PreviewScroll',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_Grip]
Meter=String
FontFace=Consolas
FontSize=9
StringAlign=Center
AntiAlias=0
X=162
Y=307
W=46
H=20
ClipString=1
Text====
Hidden=1
FontColor=139,159,171,255
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_GripHit]
Meter=Shape
X=124
Y=308
Shape=Rectangle 0,0,76,20 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure TextFiles_UI "StartHeight()"]
ToolTipText=Drag up or down to resize
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure TextFiles_Module "Hover('GripHit',1)"]
MouseLeaveAction=[!CommandMeasure TextFiles_Module "Hover('GripHit',0)"]
Group=TextFiles_Meters
UpdateDivider=4
Container=TextFiles_Container


[TextFiles_HeightDrag]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
State=Hide
Timeout=22000
FinishAction=[!CommandMeasure TextFiles_UI "HeightDone()"]
UpdateDivider=-1
Group=TextFiles_Measures


[TextFiles_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=TextFiles_Measures


[Whisper_Container]
Meter=Shape
X=0
Y=0
Shape=Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0
Hidden=1
UpdateDivider=-1


[Whisper_FX]
Measure=Script
ScriptFile=#@#Fade.lua
UpdateDivider=-1
Group=Whisper_Measures
EmbeddedName=Whisper


[Whisper_FXTimer]
Measure=Plugin
Plugin=ActionTimer
ActionList1=Repeat Frame,16,12 | Wait 1 | Drain
Frame=[!CommandMeasure Whisper_FX "Step()"]
Drain=[!Delay 1][!CommandMeasure Whisper_FX "Finished()"]
UpdateDivider=-1
Group=Whisper_Measures


[Whisper_Module]
Measure=Script
ScriptFile=#@#Module.lua
Group=Whisper_Measures
UpdateDivider=4
EmbeddedName=Whisper


[Whisper_WindowDrag]
Measure=Plugin
Plugin=WindowMessagePlugin
WindowName=#CURRENTPATH##CURRENTFILE#
WindowMessage=0 0 0
DynamicVariables=1
UpdateDivider=-1
Group=Whisper_Measures


[Whisper_ModuleBackground]
Meter=Shape
Shape=Rectangle 0,0,324,174 | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 51,66,77,190
MouseOverAction=[!CommandMeasure Whisper_Module "BodyHover(1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "BodyHover(0)"]
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Separator]
Meter=Image
ImageName=#@#Icons\separator.png
ImageTint=142,239,194,255
X=12
Y=173
W=300
H=1
Hidden=1
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_HeaderDragHit]
Meter=Shape
Shape=Rectangle 0,0,280,40 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Whisper_Module "PointerDown()"]
LeftMouseUpAction=[!CommandMeasure Whisper_Module "PointerUp()"]
MouseActionCursor=0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_ModuleTitle]
Meter=String
FontFace=5x5 Rounded
FontSize=7.2
FontColor=132,137,144,255
StringAlign=Left
AntiAlias=0
X=12
Y=2
W=300
H=28
ClipString=1
Text=WHISPER
SuiteHeaderRight=240
SuiteAlign=heading
SuiteBaseX=12
Hidden=1
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_PopToggle]
Meter=String
FontFace=Consolas
FontSize=7.5
StringAlign=Left
AntiAlias=0
X=292
Y=9
W=24
H=22
ClipString=1
Text=[>]
FontColor=142,239,194,255
SuiteAlign=flex
SuiteBaseX=292
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_PopHit]
Meter=Shape
X=284
Y=4
Shape=Rectangle 0,0,36,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Whisper_Module "Toggle()"]
MouseActionCursor=1
ToolTipText=Pop out or dock this widget
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Whisper_Module "Hover('PopHit',1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "Hover('PopHit',0)"]
RightMouseUpAction=[!CommandMeasure Whisper_Module "DockMenu()"]
HoverTargets=PopToggle
HoverPadding=3
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_WidgetMenu]
Meter=String
FontFace=Consolas
FontSize=7.5
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=256
Y=6
W=24
H=24
ClipString=1
Text=...
SuiteAlign=flex
SuiteBaseX=256
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_WidgetMenuHit]
Meter=Shape
X=248
Y=4
Shape=Rectangle 0,0,32,32 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseUpAction=[!CommandMeasure Whisper_Module "DockMenu()"]
ToolTipText=Widget options
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Whisper_Module "Hover('WidgetMenuHit',1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "Hover('WidgetMenuHit',0)"]
HoverTargets=WidgetMenu
HoverPadding=3
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_UI]
Measure=Script
ScriptFile=#@#Whisper.lua
UpdateDivider=1
Group=Whisper_Measures
EmbeddedName=Whisper


[Whisper_WhisperCommand]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
State=Hide
Timeout=5000
UpdateDivider=-1
Group=Whisper_Measures


[Whisper_SignalDot]
Meter=Shape
X=17
Y=46
Shape=Rectangle 0,0,7,7 | Fill Color 142,239,194,255 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_RecordStatus]
Meter=String
FontFace=5x5 Rounded
FontSize=7.4
FontColor=235,243,249,255
StringAlign=Left
AntiAlias=0
X=33
Y=36
W=195
H=28
ClipString=1
Text=WHISPER
SuiteAlign=flex
SuiteBaseX=33
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_RecordTime]
Meter=String
FontFace=5x5 Rounded
FontSize=8
StringAlign=Right
AntiAlias=0
X=306
Y=35
W=96
H=31
ClipString=1
Text=00:00
FontColor=142,239,194,255
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample1]
Meter=Shape
X=16
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample2]
Meter=Shape
X=24
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample3]
Meter=Shape
X=32
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample4]
Meter=Shape
X=40
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample5]
Meter=Shape
X=48
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample6]
Meter=Shape
X=56
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample7]
Meter=Shape
X=64
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample8]
Meter=Shape
X=72
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample9]
Meter=Shape
X=80
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample10]
Meter=Shape
X=88
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample11]
Meter=Shape
X=96
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample12]
Meter=Shape
X=104
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample13]
Meter=Shape
X=112
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample14]
Meter=Shape
X=120
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample15]
Meter=Shape
X=128
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample16]
Meter=Shape
X=136
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample17]
Meter=Shape
X=144
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample18]
Meter=Shape
X=152
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample19]
Meter=Shape
X=160
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample20]
Meter=Shape
X=168
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample21]
Meter=Shape
X=176
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample22]
Meter=Shape
X=184
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample23]
Meter=Shape
X=192
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample24]
Meter=Shape
X=200
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample25]
Meter=Shape
X=208
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample26]
Meter=Shape
X=216
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample27]
Meter=Shape
X=224
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample28]
Meter=Shape
X=232
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample29]
Meter=Shape
X=240
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample30]
Meter=Shape
X=248
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample31]
Meter=Shape
X=256
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample32]
Meter=Shape
X=264
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample33]
Meter=Shape
X=272
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample34]
Meter=Shape
X=280
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample35]
Meter=Shape
X=288
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample36]
Meter=Shape
X=296
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Sample37]
Meter=Shape
X=304
Y=85
Shape=Rectangle 0,0,5,2 | Fill Color 139,159,171,130 | StrokeWidth 0
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Shortcut]
Meter=String
FontFace=5x5 Rounded
FontSize=6
StringAlign=Center
AntiAlias=0
X=162
Y=79
W=168
H=24
ClipString=1
Text=CTRL + ALT + SPACE
FontColor=139,159,171,255
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Dictate]
Meter=String
FontFace=5x5 Rounded
FontSize=6.6
StringAlign=Center
AntiAlias=0
X=55
Y=125
W=82
H=26
ClipString=1
Text=DICTATE
FontColor=142,239,194,255
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_DictateHit]
Meter=Shape
X=14
Y=122
Shape=Rectangle 0,0,82,30 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=Dictate
LeftMouseUpAction=[!CommandMeasure Whisper_UI "Action('dictate')"]
ToolTipText=Record to Whisper Transcripts / Dictations. Stop to save and copy.
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Whisper_Module "Hover('DictateHit',1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "Hover('DictateHit',0)"]
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Call]
Meter=String
FontFace=5x5 Rounded
FontSize=6.6
StringAlign=Center
AntiAlias=0
X=130
Y=125
W=59
H=26
ClipString=1
Text=CALL
FontColor=235,243,249,255
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_CallHit]
Meter=Shape
X=100
Y=122
Shape=Rectangle 0,0,59,30 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=Call
LeftMouseUpAction=[!CommandMeasure Whisper_UI "Action('call')"]
ToolTipText=Choose playback for a call, or stop the recording
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Whisper_Module "Hover('CallHit',1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "Hover('CallHit',0)"]
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_File]
Meter=String
FontFace=5x5 Rounded
FontSize=6.6
StringAlign=Center
AntiAlias=0
X=191
Y=125
W=57
H=26
ClipString=1
Text=FILE
FontColor=235,243,249,255
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_FileHit]
Meter=Shape
X=163
Y=122
Shape=Rectangle 0,0,57,30 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=File
LeftMouseUpAction=[!CommandMeasure Whisper_UI "Action('file')"]
ToolTipText=Transcribe an audio or video file
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Whisper_Module "Hover('FileHit',1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "Hover('FileHit',0)"]
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_History]
Meter=String
FontFace=5x5 Rounded
FontSize=6.6
StringAlign=Center
AntiAlias=0
X=267
Y=125
W=86
H=26
ClipString=1
Text=HISTORY
FontColor=235,243,249,255
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_HistoryHit]
Meter=Shape
X=224
Y=122
Shape=Rectangle 0,0,86,30 | Fill Color 0,0,0,1 | StrokeWidth 0
HoverTargets=History
LeftMouseUpAction=[!CommandMeasure Whisper_UI "Action('history')"]
ToolTipText=Open your local transcript folder
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Whisper_Module "Hover('HistoryHit',1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "Hover('HistoryHit',0)"]
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Reveal]
Meter=String
FontFace=Consolas
FontSize=8
StringAlign=Left
X=16
Y=77
W=218
H=24
ClipString=1
Text=
Hidden=1
AntiAlias=1
FontColor=139,159,171,255
SuiteAlign=flex
SuiteBaseX=16
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Copy]
Meter=String
FontFace=5x5 Rounded
FontSize=7
StringAlign=Center
AntiAlias=0
X=274
Y=77
W=72
H=27
ClipString=1
Text=COPY
Hidden=1
FontColor=142,239,194,255
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_RevealHit]
Meter=Shape
X=13
Y=75
Shape=Rectangle 0,0,220,26 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
HoverTargets=Reveal
ToolTipText=Show saved file in Whisper Transcripts / Dictations
LeftMouseUpAction=[!CommandMeasure Whisper_UI "Action('reveal')"]
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Whisper_Module "Hover('RevealHit',1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "Hover('RevealHit',0)"]
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_CopyHit]
Meter=Shape
X=237
Y=75
Shape=Rectangle 0,0,74,26 | Fill Color 0,0,0,1 | StrokeWidth 0
Hidden=1
HoverTargets=Copy
ToolTipText=Copy the last dock dictation to the clipboard
LeftMouseUpAction=[!CommandMeasure Whisper_UI "Action('copy')"]
LeftMouseDownAction=[!UpdateMeter #CURRENTSECTION#]
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Whisper_Module "Hover('CopyHit',1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "Hover('CopyHit',0)"]
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_Grip]
Meter=String
FontFace=Consolas
FontSize=9
StringAlign=Center
AntiAlias=0
X=162
Y=153
W=46
H=20
ClipString=1
Text====
Hidden=1
FontColor=139,159,171,255
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_GripHit]
Meter=Shape
X=124
Y=154
Shape=Rectangle 0,0,76,20 | Fill Color 0,0,0,1 | StrokeWidth 0
LeftMouseDownAction=[!CommandMeasure Whisper_UI "StartHeight()"]
ToolTipText=Drag up or down to resize
Shape2=Rectangle 0,0,0,0 | StrokeWidth 0
ToolTipHidden=1
MouseOverAction=[!CommandMeasure Whisper_Module "Hover('GripHit',1)"]
MouseLeaveAction=[!CommandMeasure Whisper_Module "Hover('GripHit',0)"]
Group=Whisper_Meters
UpdateDivider=4
Container=Whisper_Container


[Whisper_HeightDrag]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
State=Hide
Timeout=22000
FinishAction=[!CommandMeasure Whisper_UI "HeightDone()"]
UpdateDivider=-1
Group=Whisper_Measures


[Whisper_DockMenu]
Measure=Plugin
Plugin=RunCommand
Program=#@#PixelDeck.exe
Parameter=deck-menu widget 0 0 32 32 324 144 Clock Clock
State=Hide
OutputType=UTF8
Timeout=-1
UpdateDivider=-1
Group=Whisper_Measures
