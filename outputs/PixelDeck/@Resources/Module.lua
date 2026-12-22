local SKIN
local suite,name,docked,popX,popY,lastX,lastY,tick,embedded,noBackground
local volumeAvailable=false
local playerMode,lastVolume,lastCover,lastClockMinute
local hover
local weather
local systemWidget,clockBusy,clockFormat,visualVisible,visualOwned,visualMode=false,false,false,true,false,0
local visualPaint
local pendingReveal=false
local visibilityStamp,windowVisible=-1,true
local hovered,dragging,chromeVisible=false,false,nil
local headingVisible
local separator,lastOpacity
local readerHovered=false
local chromeIds={'FontSizeLabel','PopToggle','PopHit','WidgetMenu','WidgetMenuHit','OutputMenu','OutputMenuHit','InputMenu','InputMenuHit','ServicesMenu','ServicesMenuHit','DiscordOpen','PlayerMode','PlayerModeHit','SpotifyIcon','SpotifyHit','VisualPrev','VisualPrevHit','VisualNext','VisualNextHit'}
local function chrome()
    if separator then local state=suite.read();separator:Update(state.Separators,suite.height(name,state),hovered or dragging) end
    local heading=hovered or readerHovered or dragging
    if heading~=headingVisible then headingVisible=heading;for _,id in ipairs({'ModuleTitle','InputHeading'}) do if SKIN:GetMeter(id) then SKIN:Bang('!CommandMeasure','FX',"Chrome('"..id.."',"..(heading and 1 or 0)..")") end end end
    local visible=hovered or readerHovered or dragging
    if visible==chromeVisible then return end
    chromeVisible=visible
    if name=='TextFiles' or name=='Whisper' then
        local list=name=='TextFiles' and 'OpenFile,NewFile,EditFile,ReadAgain,Smaller,Larger' or ''
        for id in list:gmatch('[^,]+') do
            for _,suffix in ipairs({'','Hit'}) do SKIN:Bang('!CommandMeasure','FX',"Chrome('"..id..suffix.."',"..(visible and 1 or 0)..")") end
        end
        SKIN:Bang('!CommandMeasure','FX',"Chrome('Grip',"..(visible and 1 or 0)..")")
    end
    for _,id in ipairs(chromeIds) do if SKIN:GetMeter(id) then local show=visible and (not id:match('^Visual') or playerMode==1);SKIN:Bang('!CommandMeasure','FX',"Chrome('"..id.."',"..(show and 1 or 0)..")") end end
    SKIN:Bang('!Redraw')
end
local options={}
local function option(id,key,value)
    local cacheKey=id..':'..key;value=tostring(value)
    if SKIN:GetMeter(id) and options[cacheKey]~=value then SKIN:Bang('!SetOption',id,key,value);options[cacheKey]=value end
end
local function value(id,fallback)
    local measure=SKIN:GetMeasure(id)
    local text=measure and measure:GetStringValue() or ''
    if text=='' or text=='null' then return fallback or '--' end
    return text
end
local function setText(id,text) option(id,'Text',text) end
function SetVolume(percent)
    if not volumeAvailable then return end
    percent=math.max(0,math.min(100,math.floor(tonumber(percent) or 0)))
    SKIN:Bang('!CommandMeasure','MeasureVolume','SetVolume '..percent)
    SKIN:Bang('!UpdateMeasure','MeasureVolume');SKIN:Bang('!UpdateMeasure','MeasureVolumeCalc')
    setText('VolumePercent',percent..'%');option('VolumeThumb','X',22+236*percent/100-3)
    SKIN:Bang('!CommandMeasure','FX',"Reframe('VolumePercentHit')")
    for _,id in ipairs({'VolumeFill','VolumeThumb','VolumePercent'}) do SKIN:Bang('!UpdateMeter',id) end
    SKIN:Bang('!Redraw')
end
function AdjustVolume(delta)
    local measure=SKIN:GetMeasure('MeasureVolume')
    if measure then SetVolume(measure:GetValue()*100+delta) end
end
function StartVolumeDrag()
    if not volumeAvailable then return end
    local scale=tonumber(SKIN:GetVariable('SuiteScaleFactor','1')) or 1
    SKIN:Bang('!SetOption','VolumeDrag','Parameter','drag-volume '..math.floor(SKIN:GetX()+22*scale)..' '..math.floor(236*scale)..' '..(embedded and suite.dockId(SKIN:GetVariable('CURRENTCONFIG')) or 0))
    SKIN:Bang('!UpdateMeasure','VolumeDrag');SKIN:Bang('!CommandMeasure','VolumeDrag','Run')
end
function ToggleMute()
    if volumeAvailable then SKIN:Bang('!CommandMeasure','MeasureVolume','ToggleMute') end
end
function SetPlayerMode(mode)
    local previous=suite.read()
    playerMode=tonumber(mode)==1 and 1 or 0
    local expanded=playerMode==1
    local height=expanded and 248 or 160
    option('ModuleBackground','Shape',suite.panelShape(height,noBackground))
    option('ModuleTitle','X',76);option('ModuleTitle','W',172);option('ModuleTitle','SuiteHeaderRight',248);option('ModuleTitle','FontSize',6.4)
    option('PlayerMode','Text',expanded and '-' or '+')
    option('MeterTitle','X',12);option('MeterTitle','W',300);option('MeterTitle','Y',expanded and 128 or 38)
    option('MeterTitle','H',34);option('MeterTitle','ClipString',1)
    option('MeterArtist','X',12);option('MeterArtist','W',300)
    option('MeterArtist','Y',expanded and 156 or 66);option('MeterArtist','H',29)
    for _,id in ipairs({'MeterPrev','MeterPlayPause','MeterNext'}) do
        option(id,'Y',expanded and 184 or 94);option(id,'H',42);option(id..'Hit','Y',expanded and 192 or 102);option(id..'Hit','Shape','Rectangle 0,0,46,28 | Fill Color 0,0,0,1 | StrokeWidth 0')
    end
    for _,id in ipairs({'CoverFrame','CoverFallback'}) do SKIN:Bang(expanded and visualMode==0 and '!ShowMeter' or '!HideMeter',id) end
    SKIN:Bang(expanded and visualMode>0 and '!ShowMeter' or '!HideMeter','VisualCanvas')
    if not expanded then SKIN:Bang('!HideMeter','CoverArt') end
    SKIN:Bang(expanded and visualMode==0 and '!EnableMeasure' or '!DisableMeasure','MeasureCover')
    lastCover=nil
    option('VolumeTrack','Y',expanded and 226 or 144);option('VolumeFill','Y',expanded and 226 or 144)
    option('VolumeThumb','Y',expanded and 222 or 140);option('VolumeHit','Y',expanded and 219 or 137);option('VolumeHit','Shape','Rectangle 0,0,236,20 | Fill Color 0,0,0,1 | StrokeWidth 0')
    option('VolumePercent','Y',expanded and 214 or 132);option('VolumePercent','H',28)
    option('VolumePercentHit','Y',expanded and 216 or 134)
    if previous.NowPlayingHeight~=height then suite.write('NowPlayingHeight',height) end
    if previous.NowPlayingMode~=playerMode then suite.write('NowPlayingMode',playerMode) end
    chromeVisible=nil;chrome()
    SKIN:Bang('!UpdateMeter','*');SKIN:Bang('!Redraw')
    VisualUpdate();if previous.NowPlayingHeight~=height then
        suite.reflow()
        if expanded and embedded and suite.owner(name)==suite.dockId(SKIN:GetVariable('CURRENTCONFIG')) then
            pendingReveal=true
        end
    end
    if not expanded then pendingReveal=false end
end
function Active(value)
    visualVisible=tonumber(value)==1
    if name=='NowPlaying' then VisualUpdate()
    elseif name=='TextFiles' or name=='Whisper' then SKIN:Bang('!CommandMeasure','UI','Active('..(visualVisible and 1 or 0)..')') end
end
function VisualUpdate()
    if name~='NowPlaying' then return end
    local state=suite.read();local owner=not embedded or (state.NowPlayingDocked==1 and suite.owner(name,state)==suite.dockId(SKIN:GetVariable('CURRENTCONFIG')))
    if visibilityStamp~=os.time() then
        visibilityStamp=os.time();local file=io.open(SKIN:GetVariable('@')..'Status.cache','rb')
        if file then local packet=file:read('*a');file:close();local list=packet:match('visible|([^\r\n]*)');if list then local key=embedded and suite.dockName(suite.dockId(SKIN:GetVariable('CURRENTCONFIG'))) or 'NowPlaying';windowVisible=(','..list..','):find(','..key..',',1,true)~=nil end end
    end
    local phase=io.open((os.getenv('LOCALAPPDATA') or '')..'/PixelDeckSaver/session-phase.txt','rb');local covering=phase~=nil;if phase then phase:close() end
    local analyzer=owner and visualVisible and windowVisible and not covering and playerMode==1 and visualMode>0 and SKIN:GetMeasure('MeasureState'):GetValue()==1
    if analyzer then
        if not visualOwned then SKIN:Bang('!ActivateConfig','PixelDeck\\Visualizer','Visualizer.ini');visualOwned=true end
        SKIN:Bang('!CommandMeasure','Visual',string.format('Configure(%d,%q,%q)',visualMode,SKIN:GetVariable('CURRENTCONFIG'),embedded and 'NowPlaying_Module' or 'Module'),'PixelDeck\\Visualizer')
    elseif visualOwned then SKIN:Bang('!DeactivateConfig','PixelDeck\\Visualizer');visualOwned=false end
end
function VisualFrame(preset,...)
    if name~='NowPlaying' or not visualVisible or playerMode~=1 or visualMode~=tonumber(preset) then return end
    if not visualPaint then visualPaint=dofile(SKIN:GetVariable('@')..'VisualPaint.lua')(SKIN) end
    visualPaint:Draw(tonumber(preset),{...})
end
function CycleVisual(direction)
    visualMode=(visualMode+(tonumber(direction) or 1))%4;suite.write('NowPlayingVisual',visualMode);SetVisual();SetPlayerMode(playerMode)
end
function SetVisual()
    local label=({'Album art','Pixel spectrum','Mirrored spectrum','Stereo VU'})[visualMode+1]
    option('VisualPrevHit','ToolTipText','Previous visual style / '..label);option('VisualNextHit','ToolTipText','Next visual style / '..label);lastCover=nil
    SKIN:Bang('!HideMeter','CoverArt')
end
function ClockReady()
    clockBusy=false;local packet=SKIN:GetMeasure('ClockFetch'):GetStringValue();local visible,format,time=packet:match('clock|(%d)|(%d)|([^\r\n]+)');if not visible then return end
    clockFormat=format=='1';setText('ClockTime',time);option('ClockTime','FontSize',clockFormat and 29 or 40)
    local rows={};for i,label,time,day,detail in packet:gmatch('zone|(%d)|([^|]*)|([^|]*)|([^|]*)|([^\r\n]+)') do rows[#rows+1]={label=label,time=time,day=day,detail=detail} end
    local perColumn=math.ceil(#rows/2)
    for i=0,5 do local row=rows[i+1];for _,prefix in ipairs({'ZoneLabel','ZoneTime','ZoneHit'}) do SKIN:Bang(row and '!ShowMeter' or '!HideMeter',prefix..i) end
        if row then local col=math.floor(i/perColumn);local y=130+24*(i%perColumn);option('ZoneLabel'..i,'X',12+162*col);option('ZoneLabel'..i,'Y',y);option('ZoneTime'..i,'X',150+162*col);option('ZoneTime'..i,'W',86);option('ZoneTime'..i,'Y',y-1);option('ZoneHit'..i,'X',12+162*col);option('ZoneHit'..i,'Y',y);setText('ZoneLabel'..i,row.label);setText('ZoneTime'..i,row.time..(row.day~='' and ' '..row.day or ''));option('ZoneHit'..i,'ToolTipText',row.detail) end
    end
    local h=#rows>0 and 140+24*perColumn or 128;local state=suite.read();if state.ClockHeight~=h then suite.write('ClockHeight',h);option('ModuleBackground','Shape',suite.panelShape(h,noBackground));suite.reflow() end
    SKIN:Bang('!UpdateMeter','*');SKIN:Bang('!Redraw')
end
function TogglePlayerMode() SetPlayerMode(playerMode==1 and 0 or 1) end
function ToggleBackground() suite.toggleBackground() end
function Hover(id,over) if hover then hover(id,over) end end
function WeatherReady() if weather then weather:Finished() end end
function WeatherCity(direction) if weather then weather:Refresh(direction) end end
function WeatherManage() if weather then weather:Manage() end end
function WeatherEdited() if weather then weather:Refresh() end end
function WeatherHover(value) SKIN:Bang('!CommandMeasure','FX',"Scope('weather',"..tonumber(value)..",'CityPrev,CityPrevHit,CityNext,CityNextHit,CityAdd,CityAddHit')") end
function ReaderHover(value) readerHovered=tonumber(value)==1;chrome() end
function BodyHover(value) Chrome(value);if name=='Weather' then WeatherHover(value) end end
function DockMenu() suite.widgetMenu(SKIN,name) end
function FrameHover(value)
    if embedded then SKIN:Bang('!CommandMeasure','Dashboard','FrameHover('..(tonumber(value)==1 and 1 or 0)..')',SKIN:GetVariable('CURRENTCONFIG'))
    else SKIN:Bang('!CommandMeasure','Motion','Set('..(tonumber(value)==1 and 1 or 0)..')') end
end
function Chrome(value) hovered=tonumber(value)==1;chrome() end
function BeginDrag() dragging=true;chrome();FrameHover(1) end
function EndDrag()
    dragging=false;chrome();FrameHover(0)
    if not embedded and docked==0 then popX=SKIN:GetX();popY=SKIN:GetY();lastX=popX;lastY=popY;suite.write(name..'X',popX);suite.write(name..'Y',popY) end
end
function PointerDown()
    if embedded then SKIN:Bang('!CommandMeasure','Dashboard','PointerDown()',SKIN:GetVariable('CURRENTCONFIG'))
    else SKIN:Bang('!CommandMeasure','Gesture','Run') end
end
function PointerUp()
    if embedded then SKIN:Bang('!CommandMeasure','Dashboard','PointerUp()',SKIN:GetVariable('CURRENTCONFIG'))
    else SKIN:Bang('!CommandMeasure','SelectionClick','Run') end
end
function Selected(value) SKIN:Bang('!CommandMeasure','Motion','Selected('..tonumber(value)..')') end
function Glow(value) SKIN:Bang('!CommandMeasure','Motion','Glow('..tonumber(value)..')') end
function Ready()
    suite.ensureTooltip()
    if not embedded then SKIN:Bang('!CommandMeasure','Motion','Refresh()') end
    chromeVisible=nil;chrome()
    if not embedded and suite.read()[name..'NeedsPlacement']==1 then SKIN:Bang('!CommandMeasure','Placement','Run') end
end
function Placed()
    local output=SKIN:GetMeasure('Placement'):GetStringValue()
    if not output:match('^position|') and not output:match('^ERROR|') then return end
    suite.write(name..'NeedsPlacement',0)
    if output:match('^ERROR|') then SKIN:Bang('!Log',output:gsub('^ERROR|',''),'Warning') end
    popX=SKIN:GetX();popY=SKIN:GetY();lastX=popX;lastY=popY
    suite.write(name..'X',popX);suite.write(name..'Y',popY)
end
function Refresh()
    if suite.isActive('PixelDeck') then SKIN:Bang('!CommandMeasure','Dashboard','RefreshSuite()','PixelDeck')
    else
        SKIN:Bang('!DeactivateConfig',suite.config(name));SKIN:Bang('!ActivateConfig',suite.config(name),name..'.ini')
    end
end
local function appearance(state)
    if separator then separator:Update(state.Separators,suite.height(name,state),hovered or dragging) end
    local nextValue=state.NoBackground==1
    local opacity=suite.opacity(state)
    if nextValue~=noBackground or opacity~=lastOpacity then
        lastOpacity=opacity
        noBackground=nextValue
        option('ModuleBackground','Shape',suite.panelShape(state[name..'Height'] or suite.heights[name],noBackground))
        if not embedded then SKIN:Bang('!CommandMeasure','Motion','Transparent('..(noBackground and 1 or 0)..')') end
        SKIN:Bang('!UpdateMeter','ModuleBackground');SKIN:Bang('!Redraw')
    end
end
function Appearance() appearance(suite.read()) end
local function style()
    option('PopToggle','Text',docked==1 and '[>]' or '[<]')
    option('PopHit','ToolTipText',docked==1 and 'Click to float this widget. Right-click to choose another dock or change its order.' or ('Click to return to Dock '..suite.owner(name)..'. Right-click to choose a dock.'))
    SKIN:Bang('!Draggable',0)
    chrome()
    SKIN:Bang('!UpdateMeter','PopToggle'); SKIN:Bang('!Redraw')
end
function Initialize()
    SKIN=getfenv(1).SKIN
    local embeddedName=SELF:GetOption('EmbeddedName','')
    embedded=embeddedName~=''
    if embedded then SKIN=dofile(SKIN:GetVariable('@')..'Embedded.lua')(SKIN,embeddedName) end
    SKIN=dofile(SKIN:GetVariable('@')..'Theme.lua').new(SKIN).skin
    if not embedded then SKIN:Bang('!KeepOnScreen',0);SKIN:Bang('!SnapEdges',0) end
    hover=dofile(SKIN:GetVariable('@')..'Hover.lua')(SKIN)
    suite=dofile(SKIN:GetVariable('@')..'Suite.lua')
    name=SKIN:GetVariable('ModuleName')
    separator=dofile(SKIN:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\Separator.lua')(SKIN)
    if name=='Weather' then weather=dofile(SKIN:GetVariable('@')..'WeatherWidget.lua')(SKIN) end
    if name=='System' then systemWidget=dofile(SKIN:GetVariable('@')..'SystemWidget.lua')(SKIN,suite) end
    local state=suite.read()
    appearance(state)
    docked=state[name..'Docked']; popX=state[name..'X'] or 300; popY=state[name..'Y'] or 150
    tick=0
    if docked==0 and not embedded then SKIN:Bang('!Move',popX,popY) end
    style()
    if name=='NowPlaying' then visualMode=state.NowPlayingVisual or 0;SetVisual();SetPlayerMode(state.NowPlayingMode or 0) end
end
function Sync()
    local state=suite.read()
    if name=='NowPlaying' and (state.NowPlayingVisual or 0)~=visualMode then visualMode=state.NowPlayingVisual or 0;SetVisual();SetPlayerMode(state.NowPlayingMode or 0) end
    appearance(state)
    local nextDock=state[name..'Docked']
    if nextDock==docked then
        if embedded and name=='NowPlaying' and (state.NowPlayingMode or 0)~=playerMode then SetPlayerMode(state.NowPlayingMode or 0) end
        return
    end
    if nextDock==1 and not embedded then
        popX=SKIN:GetX(); popY=SKIN:GetY(); suite.write(name..'X',popX); suite.write(name..'Y',popY)
    elseif nextDock==0 and not embedded then SKIN:Bang('!Move',popX,popY) end
    docked=nextDock; lastX=nil; lastY=nil; style()
    if embedded and docked==1 and name=='NowPlaying' then
        volumeAvailable=false;tick=0;SKIN:Bang('!DisableMeasure','MeasureVolume')
        SetPlayerMode(state.NowPlayingMode or 0)
    end
end
function Toggle()
    SKIN:Bang('!CommandMeasure','Tip','Cancel()','PixelDeck\\Tooltip')
    if not embedded and docked==0 then suite.write(name..'X',SKIN:GetX());suite.write(name..'Y',SKIN:GetY()) end
    suite.assign(name,docked==1 and 0 or suite.owner(name))
end
function Update()
    tick=tick+1
    Sync()
    if pendingReveal and suite.read().NowPlayingHeight==248 then pendingReveal=false;SKIN:Bang('!CommandMeasure','Dashboard',"Reveal('NowPlaying')",SKIN:GetVariable('CURRENTCONFIG')) end
    if docked==0 and not embedded then
        local x,y=SKIN:GetX(),SKIN:GetY()
        if x~=lastX or y~=lastY then popX=x;popY=y;suite.write(name..'X',x);suite.write(name..'Y',y);lastX=x;lastY=y end
    end
    if name=='Clock' then
        local minute=math.floor(os.time()/60)
        if minute~=lastClockMinute then
            for _,id in ipairs({'MeasureHours','MeasureDate'}) do SKIN:Bang('!UpdateMeasure',id) end
            setText('ClockTime',os.date(clockFormat and '%I:%M %p' or '%H:%M'):gsub(clockFormat and '^0' or '^$',''))
            for _,id in ipairs({'ClockTime','ClockDate'}) do SKIN:Bang('!UpdateMeter',id) end
            if not clockBusy then clockBusy=true;SKIN:Bang('!CommandMeasure','ClockFetch','Run') end
            SKIN:Bang('!Redraw');lastClockMinute=minute
        end
    elseif name=='Weather' then
        if weather then weather:Update() end
    elseif name=='System' then if systemWidget then systemWidget:Update() end
    elseif name=='NowPlaying' then
        if tick==1 or tick%4==0 then
            local parent=SKIN:GetMeasure('MeasureAppVolumeParent')
            local count=parent and math.floor(parent:GetValue()) or 0
            local available=false
            for i=1,count do
                local app=SKIN:ReplaceVariables('[MeasureAppVolumeParent:GetFileNameFromIndex('..i..')]')
                if app:lower()=='spotify.exe' then available=true end
            end
            if available~=volumeAvailable or tick==1 then
                volumeAvailable=available
                SKIN:Bang(available and '!EnableMeasure' or '!DisableMeasure','MeasureVolume')
                SKIN:Bang('!SetOption','MeasureVolumeCalc','Formula',available and 'MeasureVolume' or '0')
                -- A newly enabled AppName child has no session index until its
                -- first measure update. The plugin's Update command rejects
                -- that unset index before it attempts to reload options.
                if available then SKIN:Bang('!UpdateMeasure','MeasureVolume') end
                option('VolumeHit','ToolTipText',available and 'Spotify volume / drag or click / wheel changes 2%' or 'No Spotify audio session on the current output')
                option('VolumePercent','FontColor',available and '235,243,249,255' or '90,107,118,255')
                option('VolumePercentHit','ToolTipText',available and 'Click the percentage to mute or unmute Spotify. Keeps its volume level.' or 'No Spotify audio session on the current output')
            end
        end
        local measure=SKIN:GetMeasure('MeasureVolume')
        local volume=volumeAvailable and measure and math.max(0,math.min(1,measure:GetValue())) or 0
        local volumeText=volumeAvailable and (math.floor(volume*100+0.5)..'%') or '--'
        if volumeText~=lastVolume then
            setText('VolumePercent',volumeText);option('VolumeThumb','X',22+236*volume-3)
            SKIN:Bang('!UpdateMeter','VolumePercent');SKIN:Bang('!UpdateMeter','VolumeThumb');lastVolume=volumeText
            SKIN:Bang('!CommandMeasure','FX',"Reframe('VolumePercentHit')")
        end
        option('MeterTitle','ToolTipText',value('MeasurePlayer','Nothing playing'))
        if tick%4==0 or visualOwned then VisualUpdate() end
        if playerMode==1 and visualMode==0 then
            local cover=value('MeasureCover','')
            if cover~=lastCover then
                option('CoverArt','ImageName',cover);SKIN:Bang(cover~='' and '!ShowMeter' or '!HideMeter','CoverArt')
                SKIN:Bang('!UpdateMeter','CoverArt');lastCover=cover
            end
        end
    end
end
