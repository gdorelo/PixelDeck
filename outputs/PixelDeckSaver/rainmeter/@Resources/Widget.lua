local SKIN,hover
local enabled, minutes, busy = true, 15, false
local mode,themeId,coverage = 'cover','space-moss','all'
local suite,embedded
local running=false
local catalog,palette
local lastBackground,lastOpacity = nil,nil
local ticks,statusBusy = 0,false
local pending,hovered={},{}
local followup
local launchPending,launchAt,spin,requestedMinutes=false,0,0,nil
local currentAction
local function finishPending()
    launchPending=false;SKIN:Bang('!CommandMeasure','PendingTimer','Stop 1');SKIN:Bang('!HideMeter','PendingSpinner');SKIN:Bang('!ShowMeter','StartIcon');SKIN:Bang('!HideMeter','Hint');SKIN:Bang('!HideMeter','HintHit')
end
local moving,selected,glowing=false,false,false
local sizes = {ModeCover={146,76},ModeOff={146,76},Start={146,30},Auto={146,30},Minus={28,32},Plus={28,32},PopHit={36,32},WidgetMenuHit={32,32},CoverageHit={130,18},HintHit={300,16}}
local function showError(message)
    SKIN:Bang('!SetOption','Hint','Text','CHECK SCREEN MODES')
    SKIN:Bang('!SetOption','HintHit','ToolTipText',message)
    SKIN:Bang('!ShowMeter','Hint');SKIN:Bang('!ShowMeter','HintHit')
end
local function background()
    local file=io.open(SKIN:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\Layout.inc','rb')
    if not file then return false end
    local text=file:read('*a'):gsub('%z','');file:close()
    return text:match('NoBackground=(%d+)')=='1',math.max(0,math.min(100,tonumber(text:match('BackgroundOpacity=(%d+)')) or 86))
end
local function paintPalette(transparent,opacity)
    if transparent==nil then transparent,opacity=background() end
    lastBackground,lastOpacity=transparent,opacity
    palette=catalog[themeId] or catalog['space-moss']
    for _,name in ipairs({'AutoLabel','Delay','MinusLabel','PlusLabel'}) do SKIN:Bang('!SetOption',name,'FontColor',palette.text) end
    SKIN:Bang('!SetOption','DelayLabel','FontColor',palette.muted)
    SKIN:Bang('!SetOption','CoverageLabel','FontColor',palette.muted)
    SKIN:Bang('!SetOption','StartLabel','FontColor',palette.accent)
    SKIN:Bang('!SetOption','AutoState','FontColor',enabled and palette.accent or palette.muted)
    for _,choice in ipairs({'ModeCover','ModeOff'}) do
        local active=(choice=='ModeCover' and mode=='cover') or (choice=='ModeOff' and mode=='off')
        SKIN:Bang('!SetOption',choice..'Label','FontColor',active and palette.text or palette.muted)
        SKIN:Bang('!SetOption',choice..'Icon','ImageTint',(active and palette.accent or palette.muted)..',255')
    end
    SKIN:Bang('!SetOption','StartIcon','ImageTint',palette.accent..',255')
    SKIN:Bang('!SetOption','Panel','Shape',lastBackground and 'Rectangle 0,0,324,198 | Fill Color 0,0,0,1 | StrokeWidth 0' or 'Rectangle 0,0,324,198 | Fill Color '..palette.panel..','..math.floor(255*(opacity or 86)/100+.5)..' | StrokeWidth 1 | Stroke Color '..palette.border..',190')
    for name in pairs(sizes) do Hover(name,hovered[name] and 1 or 0) end
end
function Initialize()
    SKIN=getfenv(1).SKIN
    local root=SKIN:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\'
    embedded=SELF:GetOption('EmbeddedName','')~=''
    if embedded then SKIN=dofile(root..'Embedded.lua')(SKIN,'ScreenModes') end
    SKIN=dofile(root..'Theme.lua').new(SKIN).skin
    suite=dofile(root..'Suite.lua')
    hover=dofile(root..'Hover.lua')(SKIN)
    SKIN:Bang('!KeepOnScreen',0)
    SKIN:Bang('!Draggable',0);SKIN:Bang('!SnapEdges',0)
    catalog=dofile(SKIN:GetVariable('SKINSPATH')..'PixelDeckSaver\\@Resources\\Themes.lua')
    palette=catalog[themeId]
    lastBackground,lastOpacity=background()
end
function Appearance()
    local transparent,opacity=background()
    if transparent==lastBackground and opacity==lastOpacity then return end
    paintPalette(transparent,opacity)
    SKIN:Bang('!UpdateMeter','*');SKIN:Bang('!Redraw')
end
function Ready()
    paintPalette();Read()
    local file=io.open((os.getenv('LOCALAPPDATA') or '')..'\\PixelDeck\\Selection.json','rb')
    if file then local text=file:read('*a');file:close();Selected(text:find('"ScreenModes"',1,true) and 1 or 0) end
end
local function apply(text)
    local auto,delay,active=text:match('status|(%d+)|(%d+)|(%d+)')
    if not auto then
        if text:match('[Ee][Rr][Rr][Oo][Rr]|') then showError(text) end
        return
    end
    enabled=auto=='1';minutes=tonumber(delay);running=active=='1'
    mode=text:match('status|%d+|%d+|%d+|(%a+)') or 'cover'
    coverage=text:match('status|%d+|%d+|%d+|%a+|[%w%-]+|([%w%-]+)') or 'all'
    SKIN:Bang('!SetOption','CoverageLabel','Text',coverage=='main-off' and 'MAIN + OFF' or 'ALL SCREENS')
    local selected=text:match('status|%d+|%d+|%d+|%a+|([%w%-]+)') or 'space-moss'
    themeId=selected;paintPalette()
    SKIN:Bang('!SetOption','AutoState','Text',enabled and 'ON' or 'OFF')
    SKIN:Bang('!SetOption','AutoState','FontColor',enabled and palette.accent or palette.muted)
    SKIN:Bang('!SetOption','Delay','Text',(requestedMinutes or minutes)..' MIN')
    local phase=text:match('|([^|\r\n]*)[\r\n]*$') or ''
    if launchPending and (phase=='standby' or running and mode=='cover') then finishPending() end
    SKIN:Bang('!SetOption','StartLabel','Text',launchPending and 'WAIT' or running and 'STOP' or 'START')
    SKIN:Bang('!SetOption','StartIcon','ImageName',SKIN:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\Icons\\'..(running and 'stop' or 'play')..'.png')
    local error=text:match('^status|%d+|%d+|%d+|%a+|[%w%-]+|[%w%-]+|([^|\r\n]*)') or ''
    if error~='' then finishPending();showError(error) elseif not launchPending then SKIN:Bang('!HideMeter','Hint');SKIN:Bang('!HideMeter','HintHit') end
    SKIN:Bang('!UpdateMeter','*');SKIN:Bang('!Redraw')
end
function Read() if statusBusy then return end;statusBusy=true;SKIN:Bang('!CommandMeasure','Status','Run') end
function Status() statusBusy=false;apply(SKIN:GetMeasure('Status'):GetStringValue()) end
local function pump()
    if busy or #pending==0 then return end
    local action=table.remove(pending,1)
    currentAction=action
    local command=action.value
    if action.kind=='toggle' then command=enabled and 'idle off' or 'idle on'
    elseif action.kind=='mode' then command='mode '..(mode=='cover' and 'off' or 'cover')
    elseif action.kind=='minutes' then command='idle '..action.value end
    busy=true
    SKIN:Bang('!SetOption','Action','Parameter',command)
    SKIN:Bang('!UpdateMeasure','Action')
    SKIN:Bang('!CommandMeasure','Action','Run')
end
local function enqueue(kind,value) pending[#pending+1]={kind=kind,value=value};pump() end
function Finished()
    if currentAction and currentAction.kind=='minutes' then local more=false;for _,a in ipairs(pending) do if a.kind=='minutes' then more=true end end;if not more then requestedMinutes=nil end end
    apply(SKIN:GetMeasure('Action'):GetStringValue());busy=false;followup=ticks+1;pump()
end
function Run(command)
    if command=='launch' and launchPending then return end
    if command=='launch' and not running then
        if launchPending then return end
        launchPending=true;launchAt=os.time();spin=0
        SKIN:Bang('!SetOption','StartLabel','Text','WAIT');SKIN:Bang('!SetOption','Hint','Text',mode=='off' and 'TURNING SCREENS OFF...' or 'STARTING SCREENSAVER...');SKIN:Bang('!SetOption','Hint','FontColor',palette.muted);SKIN:Bang('!ShowMeter','Hint');SKIN:Bang('!HideMeter','StartIcon');SKIN:Bang('!ShowMeter','PendingSpinner');SKIN:Bang('!CommandMeasure','PendingTimer','Execute 1');Pulse()
    end
    enqueue('command',command)
end
function Pulse()
    if not launchPending then return end
    spin=(spin+1)%8;local points={{4,0},{8,0},{10,4},{10,8},{6,10},{2,10},{0,6},{0,2}}
    for i,p in ipairs(points) do SKIN:Bang('!SetOption','PendingSpinner','Shape'..(i==1 and '' or i),'Rectangle '..p[1]..','..p[2]..',2,2 | Fill Color '..palette.accent..','..(i-1==spin and 255 or 55)..' | StrokeWidth 0') end
    SKIN:Bang('!UpdateMeter','PendingSpinner');SKIN:Bang('!UpdateMeter','StartLabel');SKIN:Bang('!UpdateMeter','Hint');SKIN:Bang('!Redraw')
    if os.time()-launchAt>12 then finishPending();showError('Screen mode did not start. Try again.');Read() end
end
function Toggle() enqueue('toggle') end
function Mode() enqueue('mode') end
function Select(value) if (value=='cover' or value=='off') and value~=mode then enqueue('command','mode '..value) end end
function Coverage()
    local meter=SKIN:GetMeter('CoverageHit');local x,y,w,h=meter:GetX(),meter:GetY(),SKIN:GetW(),SKIN:GetH()
    local owner='ScreenModes'
    if embedded then local ox,oy=SKIN:GetContentOffset();x=x+ox;y=y+oy;w,h=SKIN:GetHostSize();owner=suite.dockName(suite.dockId(SKIN:GetVariable('CURRENTCONFIG'))) end
    SKIN:Bang('!SetOption','CoverageMenu','Parameter','deck-menu coverage '..math.floor(x)..' '..math.floor(y)..' '..math.floor(meter:GetW())..' '..math.floor(meter:GetH())..' '..math.floor(w)..' '..math.floor(h)..' '..owner)
    SKIN:Bang('!UpdateMeasure','CoverageMenu');SKIN:Bang('!CommandMeasure','CoverageMenu','Run')
end
function Change(delta)
    requestedMinutes=math.max(1,math.min(120,(requestedMinutes or minutes)+delta))
    for i=#pending,1,-1 do if pending[i].kind=='minutes' then table.remove(pending,i) end end
    SKIN:Bang('!SetOption','Delay','Text',requestedMinutes..' MIN');SKIN:Bang('!UpdateMeter','Delay');SKIN:Bang('!Redraw');enqueue('minutes',requestedMinutes)
end
function Hover(name,on)
    local size=sizes[name];if not size then return end
    hovered[name]=on==1
    local selected=(name=='ModeCover' and mode=='cover') or (name=='ModeOff' and mode=='off')
    local stroke=selected and palette.activeBorder or palette.border
    local width=(not lastBackground and (selected or name=='Auto' or name=='Start' or name:match('^Mode'))) and 1 or 0
    SKIN:Bang('!SetOption',name,'Shape','Rectangle 0,0,'..size[1]..','..size[2]..' | Fill Color '..(selected and not lastBackground and palette.active..',140' or '0,0,0,1')..' | StrokeWidth '..width..' | Stroke Color '..stroke)
    SKIN:Bang('!SetOption',name,'Shape3','Line 8,'..(size[2]-1)..','..(size[1]-8)..','..(size[2]-1)..' | StrokeWidth 1 | Stroke Color '..palette.accent..','..(selected and 230 or 0))
    SKIN:Bang('!UpdateMeter',name);SKIN:Bang('!Redraw')
    if hover then hover(name,on) end
end
function Drag(on)
    moving=on==1
    local show=moving or selected or glowing;local inset=glowing and 3 or 1
    SKIN:Bang('!SetOption','Panel','Shape2',show and 'Rectangle '..inset..','..inset..','..(324-inset*2)..','..(198-inset*2)..' | Fill Color 0,0,0,0 | StrokeWidth '..(glowing and 5 or selected and 2 or 1)..' | Stroke Color '..palette.accent..',210' or 'Rectangle 0,0,0,0 | StrokeWidth 0')
    for layer=1,2 do local n=layer==1 and 6 or 3
        SKIN:Bang('!SetOption','Panel','Shape'..(layer+2),glowing and 'Rectangle '..n..','..n..','..(324-n*2)..','..(198-n*2)..' | Fill Color 0,0,0,0 | StrokeWidth '..(layer==1 and 12 or 5)..' | Stroke Color '..palette.accent..','..(layer==1 and 30 or 80) or 'Rectangle 0,0,0,0 | StrokeWidth 0')
    end
    SKIN:Bang('!UpdateMeter','Panel');SKIN:Bang('!Redraw')
end
function PointerDown() SKIN:Bang('!CommandMeasure','Gesture','Run') end
function BeginDrag() Drag(1);SKIN:Bang('!CommandMeasure','Module','Dragging(1)') end
function EndDrag() Drag(0);SKIN:Bang('!CommandMeasure','Module','Dragging(0)') end
function Selected(value) selected=tonumber(value)==1;Drag(moving and 1 or 0) end
function Glow(value) glowing=tonumber(value)==1;Drag(moving and 1 or 0) end
function Update()
    ticks=ticks+1;pump()
    if followup and ticks>=followup then followup=nil;Read() end
    if launchPending then Read() end
    if ticks%5==0 then Read() end
end
