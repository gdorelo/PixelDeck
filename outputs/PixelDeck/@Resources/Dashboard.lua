local SKIN,suite,id,name,key,config,hover,lastLayout,tick,dragging
local statusBusy=false
local visible={}
local page,pageCount=1,1
local pendingWidth,pendingHeight
local pendingFull,resizing,resizeVisible
local widgetPages={}
local dockHovered,emptyDock=false,false
local headerVisible,titleVisible
local positionReady=false
local headerIds={'ThemePicker','ThemePickerHit','BackgroundToggle','BackgroundToggleHit','AlignmentPicker','AlignmentPickerHit','Settings','SettingsHit'}
local function option(meter,k,value) SKIN:Bang('!SetOption',meter,k,tostring(value)) end
local function headerChrome(state)
    if not suite then return end
    state=state or suite.read()
    local resizeShow=dockHovered or dragging or resizing or false
    if resizeShow~=resizeVisible then resizeVisible=resizeShow;SKIN:Bang('!CommandMeasure','FX',"Chrome('ResizeGrip',"..(resizeShow and 1 or 0)..")") end
    local show=state[key..'HeaderHover']==0 or dockHovered or dragging or false
    local showTitle=show or (emptyDock and state.NoBackground==1)
    if showTitle~=titleVisible then titleVisible=showTitle;SKIN:Bang('!CommandMeasure','FX',"Chrome('Title',"..(showTitle and 1 or 0)..")") end
    if show==headerVisible then return end
    headerVisible=show
    for _,meter in ipairs(headerIds) do if SKIN:GetMeter(meter) then SKIN:Bang('!CommandMeasure','FX',"Chrome('"..meter.."',"..(show and 1 or 0)..")") end end
end
local function owns(widget,state) return suite.owns(widget,id,state) end
local function area()
    local scale=tonumber(SKIN:GetVariable('SuiteScaleFactor','1')) or 1
    local width=(tonumber(SKIN:GetVariable('WORKAREAWIDTH')) or 2752)/scale
    local height=(tonumber(SKIN:GetVariable('WORKAREAHEIGHT')) or 1152)/scale
    local top=tonumber(SKIN:GetVariable('WORKAREAY')) or 0
    local x,y=SKIN:GetX()+8,SKIN:GetY()+8
    for monitor=1,16 do
        local suffix='@'..monitor;local left=tonumber(SKIN:GetVariable('SCREENAREAX'..suffix));local t=tonumber(SKIN:GetVariable('SCREENAREAY'..suffix))
        local w=tonumber(SKIN:GetVariable('SCREENAREAWIDTH'..suffix));local h=tonumber(SKIN:GetVariable('SCREENAREAHEIGHT'..suffix))
        if not left or not t or not w or not h then break end
        if x>=left and x<left+w and y>=t and y<t+h then
            width=(tonumber(SKIN:GetVariable('WORKAREAWIDTH'..suffix)) or w)/scale;height=(tonumber(SKIN:GetVariable('WORKAREAHEIGHT'..suffix)) or h)/scale
            top=tonumber(SKIN:GetVariable('WORKAREAY'..suffix)) or t;break
        end
    end
    return width,height,top
end
function Initialize()
    local raw=getfenv(1).SKIN;SKIN=dofile(raw:GetVariable('@')..'Theme.lua').new(raw).skin
    suite=dofile(raw:GetVariable('@')..'Suite.lua');id=tonumber(SKIN:GetVariable('DeckId','1'));name=suite.dockName(id);key='Dock'..id;config=suite.dockConfig(id)
    local state=suite.read();positionReady=false
    SKIN:Bang('!KeepOnScreen',0);SKIN:Bang('!Draggable',0);SKIN:Bang('!SnapEdges',0);SKIN:Bang('!ZPos',0)
    hover=dofile(raw:GetVariable('@')..'Hover.lua')(SKIN);tick=0;lastLayout=''
    emptyDock=true
    for _,widget in ipairs(suite.names) do if owns(widget,state) then emptyDock=false;break end end
    headerChrome(state)
    if id==1 then for _,legacy in ipairs({'PixelTime\\Clock\\HH;MM\\With Date','LargeCleanWeather','MediaControls'}) do if suite.isActive(legacy) then SKIN:Bang('!DeactivateConfig',legacy) end end end
end
function PollStatus() if id==1 and not statusBusy then statusBusy=true;SKIN:Bang('!CommandMeasure','SharedStatus','Run') end end
function StatusReady()
    statusBusy=false;local file=io.open(SKIN:GetVariable('@')..'Status.cache','wb');if not file then return end
    file:write(SKIN:GetMeasure('SharedStatus'):GetStringValue());file:close();local state=suite.read()
    for _,widget in ipairs({'Discord','Audio','Services','Actions'}) do
        if state[widget..'Docked']==1 then SKIN:Bang('!CommandMeasure',widget..'_UI','ReadStatus()',suite.dockConfig(suite.owner(widget,state)))
        elseif suite.isActive(suite.config(widget)) then SKIN:Bang('!CommandMeasure','UI','ReadStatus()',suite.config(widget)) end
    end
end
function Reflow() lastLayout='' end
function Reveal(widget)
    local state=suite.read();if not suite.heights[widget] or not owns(widget,state) then return end
    Reflow();Update(true);page=widgetPages[widget] or 1;Reflow();Update(true)
end
function Ready()
    -- Rainmeter applies its own window position during the first update.
    -- Restore the saved dock only after the skin is ready to receive the move.
    local state=suite.read()
    local x=state[key..'X'] or (id==1 and state.DeckX);local y=state[key..'Y'] or (id==1 and state.DeckY)
    if x and y then SKIN:Bang('!Move',x,y) end
    positionReady=true
    suite.ensureTooltip();SKIN:Bang('!CommandMeasure','Motion','Refresh()')
    if id==1 then for other=2,4 do if state['Dock'..other..'Enabled']==1 and not suite.isActive(suite.dockConfig(other)) then SKIN:Bang('!ActivateConfig',suite.dockConfig(other),'Dock'..other..'.ini') end end end
end
function SetBackground(value) suite.write('NoBackground',tonumber(value)==1 and 1 or 0);suite.reflow() end
function SetOpacity(value) suite.write('BackgroundOpacity',math.max(0,math.min(100,tonumber(value) or 86)));suite.reflow() end
function ToggleBackground() suite.toggleBackground() end
function SetSeparators(value) suite.write('Separators',math.max(0,math.min(2,tonumber(value) or 1)));suite.reflow() end
function SetVertical(value) suite.write(key..'Align',math.max(0,math.min(2,tonumber(value) or 0)));Reflow() end
function SetHeaderHover(value) suite.write(key..'HeaderHover',tonumber(value)==0 and 0 or 1);headerChrome() end
function HeaderHover(value) dockHovered=tonumber(value)==1;headerChrome() end
function SetFullHeight(value) suite.write(key..'FullHeight',tonumber(value)==1 and 1 or 0);if tonumber(value)~=1 then suite.write(key..'Height',64) end;pendingHeight=nil;Reflow() end
function Assign(widget,dock) suite.assign(widget,dock) end
function ShowScreenModes()
    local state=suite.read()
    if state.ScreenModesDocked==1 then
        local target=suite.owner('ScreenModes',state)
        if target~=id then SKIN:Bang('!CommandMeasure','Dashboard','ShowScreenModes()',suite.dockConfig(target));return end
        Reflow();Update();page=widgetPages.ScreenModes or 1;Reflow();Update();SKIN:Bang('!Show')
    else suite.activate('ScreenModes') end
end
function ThemeChanged()
    for other=1,4 do if suite.isActive(suite.dockConfig(other)) then SKIN:Bang('!CommandMeasure','SuiteTheme','Apply()',suite.dockConfig(other)) end end
    for _,widget in ipairs(suite.names) do if suite.isActive(suite.config(widget)) then SKIN:Bang('!CommandMeasure','SuiteTheme','Apply()',suite.config(widget)) end end
    if suite.isActive('PixelDeck\\Tooltip') then SKIN:Bang('!CommandMeasure','SuiteTheme','Apply()','PixelDeck\\Tooltip') end
    local state=suite.read();if state.ScreenModesDocked==1 then SKIN:Bang('!CommandMeasure','ScreenModes_Widget','Read()',suite.dockConfig(suite.owner('ScreenModes',state))) elseif suite.isActive('PixelDeckSaver') then SKIN:Bang('!CommandMeasure','Widget','Read()','PixelDeckSaver') end
    suite.reflow()
end
function Menu(kind)
    local ids={theme='ThemePickerHit',background='BackgroundToggleHit',alignment='AlignmentPickerHit',settings='SettingsHit'}
    local meter=ids[kind] and SKIN:GetMeter(ids[kind]);if not meter then return end
    option('Appearance','Parameter','deck-menu '..kind..' '..math.floor(meter:GetX())..' '..math.floor(meter:GetY())..' '..math.floor(meter:GetW())..' '..math.floor(meter:GetH())..' '..math.floor(SKIN:GetW())..' '..math.floor(SKIN:GetH())..' '..name)
    SKIN:Bang('!UpdateMeasure','Appearance');SKIN:Bang('!CommandMeasure','Appearance','Run')
end
function Hover(meter,over) if hover then hover(meter,over) end end
function FrameHover(value) SKIN:Bang('!CommandMeasure','Motion','Set('..tonumber(value)..')') end
function BeginDrag() dragging=true;headerChrome();FrameHover(1) end
function EndDrag()
    dragging=false;headerChrome();FrameHover(0);local y=SKIN:GetY();if suite.read()[key..'FullHeight']==1 then local _,_,top=area();y=top;SKIN:Bang('!Move',SKIN:GetX(),y) end
    suite.write(key..'X',SKIN:GetX());suite.write(key..'Y',y);if id==1 then suite.write('DeckX',SKIN:GetX());suite.write('DeckY',y) end
end
function PointerDown() SKIN:Bang('!CommandMeasure','Gesture','Run') end
function PointerUp() SKIN:Bang('!CommandMeasure','SelectionClick','Run') end
function Selected(value) SKIN:Bang('!CommandMeasure','Motion','Selected('..tonumber(value)..')') end
function Glow(value) SKIN:Bang('!CommandMeasure','Motion','Glow('..tonumber(value)..')') end
function Page(delta) page=math.max(1,math.min(pageCount,page+(tonumber(delta) or 0)));SKIN:Bang('!CommandMeasure','Tip','Cancel()','PixelDeck\\Tooltip');Reflow() end
function SetSize(width,height,persist,keepFull)
    local maxWidth,maxHeight=area();pendingWidth=math.floor(math.max(348,math.min(maxWidth-2,tonumber(width) or 348)))
    pendingHeight=math.floor(math.max(44,math.min(maxHeight,tonumber(height) or 64)));pendingFull=keepFull==true
    if persist then suite.write(key..'Width',pendingWidth);suite.write(key..'Height',pendingHeight);suite.write(key..'FullHeight',pendingFull and 1 or 0);pendingWidth=nil;pendingHeight=nil;pendingFull=nil end
    Reflow();Update(true)
end
function CancelResize() pendingWidth=nil;pendingHeight=nil;pendingFull=nil;Reflow();Update(true) end
function ResizeFinished() resizing=false;headerChrome();FrameHover(0) end
function StartResize() resizing=true;headerChrome();FrameHover(1);option('Resize','Parameter','resize '..math.ceil(SKIN:GetW())..' '..math.ceil(SKIN:GetH())..' '..name);SKIN:Bang('!UpdateMeasure','Resize');SKIN:Bang('!CommandMeasure','Resize','Run') end
local function setDocked(widget,active,state)
    local container=widget..'_Container'
    if active then
        SKIN:Bang('!SetOptionGroup',widget..'_Meters','UpdateDivider',widget=='NowPlaying' and 1 or widget=='Weather' and 4 or -1)
        if suite.isActive(suite.config(widget)) then SKIN:Bang('!DeactivateConfig',suite.config(widget)) end
        if visible[widget]~=true then SKIN:Bang('!EnableMeasureGroup',widget..'_Measures');SKIN:Bang('!CommandMeasure',widget..'_Module','Sync()');if widget=='ScreenModes' then SKIN:Bang('!CommandMeasure','ScreenModes_Widget','Ready()') end end
        option(container,'Shape','Rectangle 0,0,324,'..suite.height(widget,state)..' | Fill Color 255,255,255,255 | StrokeWidth 0');SKIN:Bang('!ShowMeter',container)
    else
        SKIN:Bang('!SetOptionGroup',widget..'_Meters','UpdateDivider',-1);SKIN:Bang('!HideMeter',container)
        option(container,'X',0);option(container,'Y',0);option(container,'Shape','Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0')
        if visible[widget]~=false then
            if visible[widget] and (widget=='TextFiles' or widget=='Whisper') then SKIN:Bang('!CommandMeasure',widget..'_UI','Active(0)') end
            SKIN:Bang('!DisableMeasureGroup',widget..'_Measures')
        end
        if state[widget..'Docked']==0 then suite.activate(widget) end
    end
    visible[widget]=active
end
local sizing={}
local positions={}
function WidgetHeight(widget,height,done)
    if widget~='TextFiles' and widget~='Whisper' then return end
    sizing[widget]=height
    local origin=positions[widget]
    if done==1 or not origin or not origin.full then
        lastLayout=''
        Update(true)
        if done==1 then sizing[widget]=nil end
        return
    end
    -- Keep the current column stable while dragging, repack only on release.
    local change=height-origin.h
    option(widget..'_Container','Shape','Rectangle 0,0,324,'..height..' | Fill Color 255,255,255,255 | StrokeWidth 0')
    for name,pos in pairs(positions) do
        if pos.column==origin.column then
            option(name..'_Container','Y',pos.y+(pos.y>origin.y and change or 0))
            SKIN:Bang('!UpdateMeter',name..'_Container')
        end
    end
end
function Update(layoutOnly)
    if not layoutOnly then tick=tick+1;if id==1 and (tick==1 or tick%12==0) then PollStatus() end end
    if not layoutOnly and next(sizing) then return end
    local state=suite.read();for widget,h in pairs(sizing) do state[widget.."Height"]=h end;local workWidth,workHeight,top=area();local full=state[key..'FullHeight']==1
    if pendingFull~=nil then full=pendingFull end
    if positionReady and full and not dragging and math.abs(SKIN:GetY()-top)>1 then SKIN:Bang('!Move',SKIN:GetX(),top);suite.write(key..'Y',top) end
    local width=math.max(348,math.min(pendingWidth or state[key..'Width'] or 348,workWidth-2))
    local minimum=full and workHeight or pendingHeight or state[key..'Height'] or 64
    local align=state[key..'Align'] or 0;local transparent=state.NoBackground==1;local list={}
    for index,widget in ipairs(suite.order) do if owns(widget,state) then list[#list+1]={name=widget,order=state[widget..'Order'] or index} end end
    emptyDock=#list==0;headerChrome(state)
    table.sort(list,function(a,b) if a.order==b.order then return a.name<b.name end;return a.order<b.order end)
    if #list==0 then width=348 end
    local signature=width..':'..minimum..':'..workHeight..':'..tostring(full)..':'..align..':'..tostring(transparent)..':'..page..':'..suite.opacity(state)
    for _,widget in ipairs(suite.names) do signature=signature..':'..tostring(state[widget..'Docked'])..':'..suite.owner(widget,state)..':'..suite.height(widget,state)..':'..tostring(state[widget..'Order']) end
    if signature==lastLayout then return end
    for _,widget in ipairs(suite.names) do setDocked(widget,owns(widget,state),state) end
    for _,widget in ipairs({'Discord','Audio','Services','Actions'}) do if owns(widget,state) then SKIN:Bang('!CommandMeasure',widget..'_UI','Appearance()') end end
    for _,widget in ipairs(suite.names) do
        if owns(widget,state) then SKIN:Bang('!CommandMeasure',widget..(widget=='ScreenModes' and '_Widget' or '_Module'),'Appearance()') end
    end
    SKIN:Bang('!CommandMeasure','Motion','Transparent('..(transparent and 1 or 0)..')')
    local columns=math.max(1,math.min(4,math.floor((width-12)/336)));local gap=columns==1 and 0 or (width-24-columns*324)/(columns-1)
    -- A single page needs only the corner grip, not an empty pagination row.
    local footer,start,spacing=8,30,4;local limit=math.min(workHeight,full and workHeight or minimum>64 and minimum or workHeight)
    local minHeight=120;for _,entry in ipairs(list) do minHeight=math.max(minHeight,start+28+suite.height(entry.name,state)) end
    limit=math.min(workHeight,math.max(minHeight,limit))
    local function pack(bottom)
        local budget=limit-start-bottom;local pages,heights,mapping={{}},{{}},{};local current=1
        for c=1,columns do heights[1][c]=0 end
        for _,entry in ipairs(list) do
            local h=suite.height(entry.name,state);local c=1;for col=2,columns do if heights[current][col]<heights[current][c] then c=col end end
            if heights[current][c]>0 and heights[current][c]+spacing+h>budget then current=current+1;pages[current]={};heights[current]={};for col=1,columns do heights[current][col]=0 end;c=1 end
            pages[current][#pages[current]+1]={name=entry.name,column=c};mapping[entry.name]=current;heights[current][c]=heights[current][c]+(heights[current][c]>0 and spacing or 0)+h
        end
        return pages,heights,mapping
    end
    local pages,heights;pages,heights,widgetPages=pack(footer)
    if #pages>1 or #list==0 then footer=28;pages,heights,widgetPages=pack(footer) end
    pageCount=#pages;page=math.min(page,pageCount);local maxContent=0;for _,h in ipairs(heights[page]) do maxContent=math.max(maxContent,h) end
    local height=full and workHeight or #list==0 and 64 or pageCount>1 and limit or math.min(workHeight,math.max(minimum>64 and minimum or 0,start+maxContent+footer))
    for _,entry in ipairs(list) do if entry.name~='ScreenModes' and widgetPages[entry.name]~=page then SKIN:Bang('!CommandMeasure',entry.name..'_Module','Active(0)') end;SKIN:Bang('!HideMeter',entry.name..'_Container');option(entry.name..'_Container','X',0);option(entry.name..'_Container','Y',0);option(entry.name..'_Container','Shape','Rectangle 0,0,0,0 | Fill Color 255,255,255,255 | StrokeWidth 0') end
    local ys={};for col=1,columns do local spare=math.max(0,height-start-footer-heights[page][col]);ys[col]=start+(align==1 and spare/2 or align==2 and spare or 0) end
    positions={}
    for _,placement in ipairs(pages[page]) do
        local widget=placement.name;local c=placement.column;local h=suite.height(widget,state)
        positions[widget]={column=c,h=h,y=math.floor(ys[c]),full=full}
        if widget~='ScreenModes' then SKIN:Bang('!CommandMeasure',widget..'_Module','Active(1)') end
        option(widget..'_Container','X',math.floor(12+(c-1)*(324+gap)));option(widget..'_Container','Y',math.floor(ys[c]));option(widget..'_Container','Shape','Rectangle 0,0,324,'..h..' | Fill Color 255,255,255,255 | StrokeWidth 0');SKIN:Bang('!ShowMeter',widget..'_Container');ys[c]=ys[c]+h+spacing
    end
    option('Background','Shape','Rectangle 0,0,'..width..','..height..(transparent and ' | Fill Color 0,0,0,0 | StrokeWidth 0' or ' | Fill Color 9,14,20,'..math.floor(255*suite.opacity(state)/100+.5)..' | StrokeWidth 1 | Stroke Color 65,84,98,210'))
    option('Background','Shape2','Rectangle 0,0,'..width..',2 | Fill Color 142,239,194,'..(transparent and 0 or 255)..' | StrokeWidth 0')
    option('Title','Text','DOCK '..id);option('Title','FontSize',9);option('Title','Y',-2);option('Title','W',width-164);option('Title','H',30)
    option('HeaderDragHit','Shape','Rectangle 0,0,'..width..',28 | Fill Color 0,0,0,1 | StrokeWidth 0')
    for meter,offset in pairs({ThemePicker=140,BackgroundToggle=108,AlignmentPicker=76,Settings=44}) do
        option(meter,'X',width-offset+8);option(meter,'Y',6);option(meter..'Hit','X',width-offset);option(meter..'Hit','Y',2);option(meter..'Hit','Shape','Rectangle 0,0,32,24 | Fill Color 0,0,0,1 | StrokeWidth 0')
    end
    local scale=tonumber(SKIN:GetVariable('SuiteScaleFactor','1')) or 1
    local function pixels(n) return math.floor(n*scale+.5)/scale end
    local function bottom(n) return math.ceil(height*scale)/scale-pixels(n) end
    SKIN:Bang('!HideMeter','Help');option('ResizeGrip','X',width-20);option('ResizeGrip','Y',bottom(24));option('ResizeGrip','FontSize',7);option('ResizeGrip','W',18);option('ResizeGrip','H',24);option('ResizeHit','X',width-24);option('ResizeHit','Y',bottom(20));option('ResizeHit','Shape','Rectangle 0,0,'..pixels(24)..','..pixels(20)..' | Fill Color 0,0,0,1 | StrokeWidth 0')
    option('LayoutHint','Y',bottom(28));option('LayoutHint','W',width-144);option('LayoutHint','FontSize',6)
    option('LayoutHint','Text',pageCount>1 and (page..' / '..pageCount) or #list==0 and 'ADD WIDGETS IN SETTINGS' or '')
    SKIN:Bang('!ShowMeter','ResizeHit')
    SKIN:Bang((pageCount>1 or #list==0) and '!ShowMeter' or '!HideMeter','LayoutHint')
    for _,meter in ipairs({'PagePrev','PagePrevHit','PageNext','PageNextHit'}) do option(meter,'X',width-(meter:find('Prev') and 112 or 76));option(meter,'Y',bottom(28));SKIN:Bang(pageCount>1 and '!ShowMeter' or '!HideMeter',meter) end
    SKIN:Bang('!UpdateMeter','*');SKIN:Bang('!Redraw');lastLayout=signature
end
function DockAll() for _,widget in ipairs(suite.names) do suite.write(widget..'Dock',id);suite.write(widget..'Docked',1) end;suite.reflow() end
function FloatAll() local state=suite.read();for _,widget in ipairs(suite.names) do if owns(widget,state) then suite.assign(widget,0) end end;suite.reflow() end
function Action(command,widget) local state=suite.read();if state[widget..'Docked']==1 then SKIN:Bang('!CommandMeasure',widget..'_UI',"Action('"..command.."')",suite.dockConfig(suite.owner(widget,state))) else SKIN:Bang('!CommandMeasure','UI',"Action('"..command.."')",suite.config(widget)) end end
function RefreshSuite()
    for other=1,4 do if suite.isActive(suite.dockConfig(other)) then SKIN:Bang('!DisableMeasure','Dashboard',suite.dockConfig(other)) end end
    for _,widget in ipairs(suite.names) do if suite.isActive(suite.config(widget)) then SKIN:Bang('!DeactivateConfig',suite.config(widget)) end end
    if suite.isActive('PixelDeck\\Tooltip') then SKIN:Bang('!DeactivateConfig','PixelDeck\\Tooltip') end;for other=2,4 do if suite.isActive(suite.dockConfig(other)) then SKIN:Bang('!DeactivateConfig',suite.dockConfig(other)) end end
    SKIN:Bang('!DeactivateConfig','PixelDeck');SKIN:Bang('!ActivateConfig','PixelDeck','PixelDeck.ini')
end
function UnloadSuite() for _,widget in ipairs(suite.names) do SKIN:Bang('!DeactivateConfig',suite.config(widget)) end;for other=2,4 do SKIN:Bang('!DeactivateConfig',suite.dockConfig(other)) end;SKIN:Bang('!DeactivateConfig','PixelDeck\\Tooltip');SKIN:Bang('!DeactivateConfig','PixelDeck') end
function RestoreOriginal() for _,legacy in ipairs({'PixelTime\\Clock\\HH;MM\\With Date','LargeCleanWeather','MediaControls'}) do SKIN:Bang('!ActivateConfig',legacy) end;UnloadSuite() end
