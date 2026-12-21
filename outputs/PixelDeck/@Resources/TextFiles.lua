local skin
local active, pending, busy, editing=false,true,false,false
local selected, offset, total=0,0,0
local tabs={}
local rows,font,height,suite=9,10,328,nil
local cached={}
local initialized=false

local function text(id,value) skin:Bang('!SetOption',id,'Text',value or '') end
local function visible(id,show) skin:Bang(show and '!ShowMeter' or '!HideMeter',id) end
local function draw(lines,hint)
    local first=selected>0 and math.floor((selected-1)/3)*3+1 or 1
    for i=1,3 do
        local index=first+i-1
        local label=tabs[index]
        visible('CloseTab'..i,label~=nil);visible('CloseTab'..i..'Hit',label~=nil)
        visible('FileTab'..i,label~=nil);visible('FileHit'..i,label~=nil);visible('FileUnderline'..i,label~=nil and selected==index)
        text('FileTab'..i,label)
        skin:Bang('!SetOption','FileTab'..i,'FontColor',selected==index and '142,239,194,255' or '139,159,171,255')
    end
    visible('TabPrev',selected>1);visible('TabPrevHit',selected>1)
    visible('TabNext',selected<#tabs);visible('TabNextHit',selected<#tabs)
    cached=lines
    for i=1,rows do text('PreviewLine'..i,lines[i]) end
    text('PreviewHint',hint)
    text('PreviewPosition',total>0 and string.format('%d-%d / %d',offset+1,math.min(total,offset+rows),total) or '')
    skin:Bang('!UpdateMeter','*');skin:Bang('!Redraw')
end
local function layout(h,done)
    local step=math.ceil(font*1.7)
    local count=math.min(60,math.floor((h-128)/step))
    height=h
    local function opt(id,key,v) skin:Bang('!SetOption',id,key,v) end
    opt('PreviewPosition','Y',h-23)
    opt('PreviewScroll','Shape','Rectangle 0,0,300,'..(h-126)..' | Fill Color 0,0,0,1 | StrokeWidth 0')
    opt('PreviewHint','Y',math.floor(h/2+24))
    for i=1,math.max(count,rows) do
        local id='PreviewLine'..i
        if i<=count and (not initialized or i>rows) then
            opt(id,'Y',103+step*(i-1));opt(id,'H',step);opt(id,'FontSize',font)
            text(id,cached[i]);visible(id,true)
        elseif i>count then visible(id,false) end
    end
    initialized=true;rows=count
    text('PreviewPosition',total>0 and string.format('%d-%d / %d',offset+1,math.min(total,offset+rows),total) or '')
    if done==1 then RefreshPreview() end
end
function Zoom(delta)
    font=math.max(8,math.min(16,font+delta))
    suite.write('TextFilesFont',font);initialized=false;layout(height,1)
    skin:Bang('!UpdateMeter','*');skin:Bang('!Redraw')
end
function Initialize()
    local raw=getfenv(1).SKIN
    local embedded=SELF:GetOption('EmbeddedName','')
    if embedded~='' then raw=dofile(raw:GetVariable('@')..'Embedded.lua')(raw,embedded) end
    skin=dofile(raw:GetVariable('@')..'Theme.lua').new(raw).skin
    active=embedded==''
    suite=dofile(raw:GetVariable('@')..'Suite.lua')
    font=suite.read().TextFilesFont or 10
    StartHeight,ResizeWidget,height,HeightDone=dofile(raw:GetVariable('@')..'WidgetHeight.lua')(skin,'TextFiles',layout)
    layout(height,0)
end
function Active(value)
    local show=tonumber(value)==1
    if show and not active then
        local state=suite.read()
        selected=0;offset=0
        font=state.TextFilesFont or 10;initialized=false
        ResizeWidget(suite.height('TextFiles',state),-1)
        pending=true
    end
    active=show
end
function Update()
    if active and pending and not busy then
        pending=false;busy=true
        skin:Bang('!SetOption','TextView','Parameter','text-files view '..selected..' '..offset..' '..rows)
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
function Close(slot)
    if selected<1 then return end
    local index=math.floor((selected-1)/3)*3+slot
    if tabs[index] then Editor('close',index) end
end
function Editor(action,index)
    if editing or (action~='open' and action~='edit' and action~='new' and action~='close') then return end
    editing=true
    skin:Bang('!SetOption','TextEditor','Parameter','text-files editor '..action..' '..(index or selected))
    skin:Bang('!UpdateMeasure','TextEditor');skin:Bang('!CommandMeasure','TextEditor','Run')
end
function EditorDone() editing=false;Reload() end
