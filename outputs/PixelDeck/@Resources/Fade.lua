-- Event-driven 140ms reveals and 110ms exits. ActionTimer stops after the transition.
local SKIN,entries,scopes,stepping,scheduled
local focus
local function clock() return math.max(0,os.clock()) end
local function kick() if not stepping and not scheduled then scheduled=true;SKIN:Bang('!CommandMeasure','FXTimer','Execute 1') end end
function Initialize()
    SKIN=getfenv(1).SKIN
    local root=SKIN:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\'
    local embedded=SELF:GetOption('EmbeddedName','')
    if embedded~='' then SKIN=dofile(root..'Embedded.lua')(SKIN,embedded) end
    SKIN=dofile(root..'Theme.lua').new(SKIN).skin
    focus=dofile(root..'Focus.lua')(SKIN)
    entries={};scopes={};scheduled=false
end
function Finished()
    scheduled=false
    for _,scope in pairs(scopes) do if scope.leave then kick();return end end
    for _,entry in pairs(entries) do if entry.started then kick();return end end
end
local function target(key,kind,id,value)
    local entry=entries[key]
    if not entry then entry={kind=kind,id=id,value=0};entries[key]=entry end
    if entry.target==value or (entry.target==nil and entry.value==value) then entry.target=value;return end
    entry.from=entry.value;entry.target=value;entry.started=clock();entry.duration=value>entry.value and .140 or .110
    kick()
end
function Border(id,on)
    local meter=SKIN:GetMeter(id);if not meter or meter:GetOption('Meter')~='Shape' then return end
    target('border:'..id,'border',id,tonumber(on)==1 and 1 or 0)
end
local function paintBorder(id,value)
    local x,y,w,h=focus:Bounds(id)
    SKIN:Bang('!SetOption',id,'Shape2','Rectangle '..x..','..y..','..w..','..h..' | Fill Color 0,0,0,0 | StrokeWidth 1 | Stroke Color 142,239,194,'..math.floor(230*value+.5))
end
function Reframe(id)
    local entry=entries['border:'..id]
    if entry and entry.value>0 then paintBorder(id,entry.value);SKIN:Bang('!UpdateMeter',id);SKIN:Bang('!Redraw') end
end
function Surface(on)
    local entry=entries.surface
    if not entry then entry={kind='surface',id='',value=0};entries.surface=entry end
    if tonumber(on)==1 then SKIN:Bang('!SetTransparency',math.floor(entry.value*255));SKIN:Bang('!Show') end
    target('surface','surface','',tonumber(on)==1 and 1 or 0)
end
function Chrome(id,on)
    local meter=SKIN:GetMeter(id);if not meter then return end
    local show=tonumber(on)==1
    if id:match('Hit$') or meter:GetOption('Meter')=='Shape' then
        SKIN:Bang(show and '!ShowMeter' or '!HideMeter',id);return
    end
    local key='chrome:'..id;local entry=entries[key]
    if not entry then
        local alpha=tonumber(meter:GetOption('FontColor',''):match('^%d+,%d+,%d+,(%d+)$')) or 255
        local hidden=meter:GetOption('Hidden','0')=='1'
        entry={kind='chrome',id=id,value=show and not hidden and 1 or 0,maxAlpha=alpha};entries[key]=entry
        entry.target=entry.value
        if entry.value==0 then
            if meter:GetOption('Meter')=='Image' then SKIN:Bang('!SetOption',id,'ImageAlpha',0)
            else local rgb=meter:GetOption('FontColor','235,243,249,255'):match('^(%d+,%d+,%d+)') or '235,243,249';SKIN:Bang('!SetOption',id,'FontColor',rgb..',0') end
            SKIN:Bang('!HideMeter',id)
        end
        if not show or entry.value==1 then return end
    end
    if show then SKIN:Bang('!ShowMeter',id) end
    target(key,'chrome',id,show and 1 or 0)
end
local function each(list,fn) for id in list:gmatch('[%w_]+') do fn(id) end end
function Scope(group,on,list)
    local scope=scopes[group] or {};scopes[group]=scope;scope.list=list
    if tonumber(on)==1 then scope.leave=nil;each(list,function(id) Chrome(id,1) end)
    else scope.leave=clock()+.060;kick() end
end
function Step()
    stepping=true;local now=clock();local dirty=false
    for _,scope in pairs(scopes) do if scope.leave and now>=scope.leave then scope.leave=nil;each(scope.list,function(id) Chrome(id,0) end) end end
    for _,entry in pairs(entries) do if entry.started then
        local progress=math.min(1,(now-entry.started)/entry.duration)
        entry.value=entry.from+(entry.target-entry.from)*(1-(1-progress)^3)
        if entry.kind=='surface' then
            SKIN:Bang('!SetTransparency',math.floor(255*entry.value+.5));if progress>=1 and entry.target==0 then SKIN:Bang('!Hide') end
        else local meter=SKIN:GetMeter(entry.id)
        if meter then
            if entry.kind=='border' then
                paintBorder(entry.id,entry.value)
            elseif meter:GetOption('Meter')=='Image' then SKIN:Bang('!SetOption',entry.id,'ImageAlpha',math.floor(255*entry.value+.5))
            else
                local rgb=meter:GetOption('FontColor','235,243,249,255'):match('^(%d+,%d+,%d+)') or '235,243,249'
                SKIN:Bang('!SetOption',entry.id,'FontColor',rgb..','..math.floor((entry.maxAlpha or 255)*entry.value+.5))
            end
            if progress>=1 and entry.kind=='chrome' and entry.target==0 then SKIN:Bang('!HideMeter',entry.id) end
            SKIN:Bang('!UpdateMeter',entry.id);dirty=true
        end end
        if progress>=1 then entry.started=nil end
    end end
    if dirty then SKIN:Bang('!Redraw') end
    stepping=false
end
