local skin
local active, pending, busy, editing=false,true,false,false
local selected, offset, total=0,0,0
local tabs={}
local rows=9

local function text(id,value) skin:Bang('!SetOption',id,'Text',value or '') end
local function visible(id,show) skin:Bang(show and '!ShowMeter' or '!HideMeter',id) end
local function draw(lines,hint)
    local first=selected>0 and math.floor((selected-1)/3)*3+1 or 1
    for i=1,3 do
        local index=first+i-1
        local label=tabs[index]
        visible('FileTab'..i,label~=nil);visible('FileHit'..i,label~=nil);visible('FileUnderline'..i,label~=nil and selected==index)
        text('FileTab'..i,label)
        skin:Bang('!SetOption','FileTab'..i,'FontColor',selected==index and '142,239,194,255' or '139,159,171,255')
    end
    visible('TabPrev',selected>1);visible('TabPrevHit',selected>1)
    visible('TabNext',selected<#tabs);visible('TabNextHit',selected<#tabs)
    for i=1,rows do text('PreviewLine'..i,lines[i]) end
    text('PreviewHint',hint)
    text('PreviewPosition',total>0 and string.format('%d-%d / %d',offset+1,math.min(total,offset+rows),total) or '')
    skin:Bang('!UpdateMeter','*');skin:Bang('!Redraw')
end
function Initialize()
    local raw=getfenv(1).SKIN
    local embedded=SELF:GetOption('EmbeddedName','')
    if embedded~='' then raw=dofile(raw:GetVariable('@')..'Embedded.lua')(raw,embedded) end
    skin=dofile(raw:GetVariable('@')..'Theme.lua').new(raw).skin
    active=embedded==''
end
function Active(value)
    local show=tonumber(value)==1
    if show and not active then pending=true end
    active=show
end
function Update()
    if active and pending and not busy then
        pending=false;busy=true
        skin:Bang('!SetOption','TextView','Parameter','text-files view '..selected..' '..offset)
        skin:Bang('!UpdateMeasure','TextView');skin:Bang('!CommandMeasure','TextView','Run')
    end
    return 0
end
function RefreshPreview() pending=true;Update() end
function Reload() selected=0;offset=0;RefreshPreview() end
function PreviewReady()
    busy=false
    if pending then Update();return end
    if not active then return end
    local result=skin:GetMeasure('TextView'):GetStringValue()
    local file,start,lines,hint=result:match('^text|(%d+)|(%d+)|(%d+)|([^\r\n]*)')
    if not file then total=0;tabs={};draw({},'PREVIEW UNAVAILABLE');return end
    selected,offset,total=tonumber(file),tonumber(start),tonumber(lines)
    local content={}
    tabs={}
    for record in result:gmatch('[^\r\n]+') do
        if record:sub(1,4)=='tab|' then tabs[#tabs+1]=record:sub(5)
        elseif record:sub(1,5)=='line|' then content[#content+1]=record:sub(6) end
    end
    draw(content,hint)
end
function Select(slot)
    if selected<1 then return end
    local index=math.floor((selected-1)/3)*3+tonumber(slot)
    if not tabs[index] then return end
    selected=index;offset=0;pending=true;Update()
end
function Step(direction)
    if #tabs==0 then return end
    selected=math.max(1,math.min(#tabs,selected+tonumber(direction)));offset=0;pending=true;Update()
end
function Scroll(direction)
    if total<=rows then return end
    offset=math.max(0,math.min(total-rows,offset+3*tonumber(direction)))
    pending=true;Update()
end
function Editor(action)
    if editing or (action~='open' and action~='edit' and action~='new') then return end
    editing=true
    skin:Bang('!SetOption','TextEditor','Parameter','text-files editor '..action..' '..selected)
    skin:Bang('!UpdateMeasure','TextEditor');skin:Bang('!CommandMeasure','TextEditor','Run')
end
function EditorDone() editing=false;Reload() end
