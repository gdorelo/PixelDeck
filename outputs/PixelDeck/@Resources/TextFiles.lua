local skin,active,height,suite,font,dock
local busy,pending,editing,running=false,true,false,false
local selected,revision,beat,retry=0,os.time(),0,0
local tabs={}
local lastFrame,signal
local saveRequest=0
local function opt(id,key,value) skin:Bang('!SetOption',id,key,value) end
local function text(id,value) opt(id,'Text',value or '') end
local function visible(id,show) skin:Bang(show and '!ShowMeter' or '!HideMeter',id) end
local function publish()
    local now=os.time()
    local packet='0|0|0|0|0|0|0|0'
    if active and selected>0 then
        local x,y=0,0
        if dock>0 then x,y=skin:GetContentOffset() end
        local scale=tonumber(skin:GetVariable('SuiteScaleFactor','1')) or 1
        local function px(v) return math.floor(v*scale+.5) end
        packet=table.concat({selected,px(x+11),px(y+98),px(302),px(height-122),px(font*165),revision,saveRequest},'|')
    end
    if packet~=lastFrame or (active and selected>0 and now>=beat) then
        local file=io.open(signal,'wb')
        if not file then return end
        file:write(packet);file:close();lastFrame=packet;beat=now+3
    end
    if active and selected>0 and not running and now>=retry then
        running=true
        opt('TextReader','Parameter','text-files reader '..dock)
        skin:Bang('!UpdateMeasure','TextReader');skin:Bang('!CommandMeasure','TextReader','Run')
    end
end
function EditStatus(value)
    text('PreviewPosition',value~='' and value or selected>0 and selected..' / '..#tabs or '')
    skin:Bang('!UpdateMeter','PreviewPosition');skin:Bang('!Redraw')
end
function SaveInline()
    if running and not busy and not pending and selected>0 then
        saveRequest=saveRequest+1;publish()
    end
end
function ReaderDone()
    running=false;retry=os.time()+1
    skin:Bang('!CommandMeasure','Module','ReaderHover(0)')
end
local function draw(hint)
    local first=selected>0 and math.floor((selected-1)/3)*3+1 or 1
    for i=1,3 do
        local index=first+i-1
        local label=tabs[index]
        for _,id in ipairs({'CloseTab'..i,'CloseTab'..i..'Hit','FileTab'..i,'FileHit'..i}) do visible(id,label~=nil) end
        visible('TabTint'..i,label~=nil and selected==index)
        visible('FileUnderline'..i,label~=nil and selected==index)
        text('FileTab'..i,label)
        opt('FileHit'..i,'ToolTipText',label or '')
        opt('FileTab'..i,'FontColor',selected==index and '142,239,194,255' or '139,159,171,255')
    end
    visible('TabPrev',selected>1);visible('TabPrevHit',selected>1)
    visible('TabNext',selected<#tabs);visible('TabNextHit',selected<#tabs)
    text('PreviewHint',selected==0 and hint or '')
    text('PreviewPosition',selected>0 and selected..' / '..#tabs or '')
    text('FileCaption',tabs[selected] or '')
    revision=revision+1;publish()
    skin:Bang('!UpdateMeter','*');skin:Bang('!Redraw')
end
local function layout(h)
    height=h
    opt('PreviewPosition','Y',h-23);opt('FileCaption','Y',h-23)
    opt('PreviewHint','Y',math.floor(h/2+24))
    text('FontSizeLabel',tostring(font))
    if active then publish() end
end
function Zoom(delta)
    font=math.max(5,math.min(16,font+delta))
    suite.write('TextFilesFont',font);layout(height)
    skin:Bang('!UpdateMeter','*');skin:Bang('!Redraw')
end
function Initialize()
    local raw=getfenv(1).SKIN
    local embedded=SELF:GetOption('EmbeddedName','')
    if embedded~='' then raw=dofile(raw:GetVariable('@')..'Embedded.lua')(raw,embedded) end
    skin=dofile(raw:GetVariable('@')..'Theme.lua').new(raw).skin
    active=embedded==''
    suite=dofile(raw:GetVariable('@')..'Suite.lua')
    dock=suite.dockId(skin:GetVariable('CURRENTCONFIG')) or 0
    signal=os.getenv('LOCALAPPDATA')..'/PixelDeck/Reader'..dock..'.frame'
    font=suite.read().TextFilesFont or 10
    StartHeight,ResizeWidget,height,HeightDone=dofile(raw:GetVariable('@')..'WidgetHeight.lua')(skin,'TextFiles',layout)
    layout(height)
end
function Active(value)
    local show=tonumber(value)==1
    if show and not active then
        local state=suite.read()
        selected=0;font=state.TextFilesFont or 10
        ResizeWidget(suite.height('TextFiles',state),-1)
        pending=true
    end
    active=show
    if not show and running then publish() end
end
function Update()
    if active and pending and not busy then
        pending=false;busy=true
        opt('TextView','Parameter','text-files tabs '..selected)
        skin:Bang('!UpdateMeasure','TextView');skin:Bang('!CommandMeasure','TextView','Run')
    elseif active and not busy then publish() end
    return 0
end
function RefreshPreview() pending=true;Update() end
function Reload() selected=0;RefreshPreview() end
function PreviewReady()
    busy=false
    if pending then Update();return end
    if not active then return end
    local result=skin:GetMeasure('TextView'):GetStringValue()
    selected=tonumber(result:match('^tabs|(%d+)')) or 0
    tabs={}
    for label in result:gmatch('tab|([^\r\n]+)') do tabs[#tabs+1]=label end
    draw(result:match('^tabs|') and 'OPEN A FILE OR START A NOTE' or 'PREVIEW UNAVAILABLE')
end
function Select(slot)
    if selected<1 then return end
    local index=math.floor((selected-1)/3)*3+tonumber(slot)
    if not tabs[index] then return end
    selected=index;RefreshPreview()
end
function Step(direction)
    if #tabs==0 then return end
    selected=math.max(1,math.min(#tabs,selected+tonumber(direction)));RefreshPreview()
end
function Close(slot)
    if selected<1 then return end
    local index=math.floor((selected-1)/3)*3+slot
    if tabs[index] then Editor('close',index) end
end
function Editor(action,index)
    if editing or (action~='open' and action~='edit' and action~='create' and action~='close') then return end
    editing=true
    skin:Bang('!SetOption','TextEditor','Parameter','text-files editor '..action..' '..(index or selected))
    skin:Bang('!UpdateMeasure','TextEditor');skin:Bang('!CommandMeasure','TextEditor','Run')
end
function EditorDone() editing=false;Reload() end
