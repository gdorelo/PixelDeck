local SKIN,suite,embedded,lastX,lastY,hovered,dragging,docked,lastAppearance
local separator
local function chrome()
    if separator then separator:Update(suite.read().Separators,198,hovered or dragging) end
    local show=hovered or dragging
    for _,id in ipairs({'PopToggle','PopHit','WidgetMenu','WidgetMenuHit'}) do SKIN:Bang('!CommandMeasure','FX',"Chrome('"..id.."',"..(show and 1 or 0)..")") end
    SKIN:Bang('!CommandMeasure','FX',"Chrome('Title',"..((hovered or dragging) and 1 or 0)..")")
end
function Initialize()
    SKIN=getfenv(1).SKIN;local root=SKIN:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\'
    embedded=SELF:GetOption('EmbeddedName','')~=''
    if embedded then SKIN=dofile(root..'Embedded.lua')(SKIN,'ScreenModes') end
    SKIN=dofile(root..'Theme.lua').new(SKIN).skin;suite=dofile(root..'Suite.lua')
    separator=dofile(root..'Separator.lua')(SKIN)
    docked=suite.read().ScreenModesDocked
end
function Sync()
    docked=suite.read().ScreenModesDocked
    SKIN:Bang('!SetOption','PopToggle','Text',docked==1 and '[>]' or '[<]');SKIN:Bang('!UpdateMeter','PopToggle');chrome()
    SKIN:Bang('!SetOption','PopHit','ToolTipText','Click to float or return to your dock. Right-click to choose a dock or change the order.')
end
function Ready()
    suite.ensureTooltip()
    if not embedded then
        local state=suite.read()
        if state.ScreenModesX and state.ScreenModesY then SKIN:Bang('!Move',state.ScreenModesX,state.ScreenModesY) end
        if state.ScreenModesNeedsPlacement==1 then SKIN:Bang('!CommandMeasure','Placement','Run') end
    end
    Sync()
end
function Chrome(value) hovered=tonumber(value)==1;chrome() end
function Dragging(value)
    dragging=tonumber(value)==1;chrome()
    if not dragging and not embedded and suite.read().ScreenModesDocked==0 then lastX=SKIN:GetX();lastY=SKIN:GetY();suite.write('ScreenModesX',lastX);suite.write('ScreenModesY',lastY) end
end
function PointerDown() if embedded then SKIN:Bang('!CommandMeasure','Dashboard','PointerDown()',SKIN:GetVariable('CURRENTCONFIG')) else SKIN:Bang('!CommandMeasure','Gesture','Run') end end
function PointerUp() if embedded then SKIN:Bang('!CommandMeasure','Dashboard','PointerUp()',SKIN:GetVariable('CURRENTCONFIG')) else SKIN:Bang('!CommandMeasure','SelectionClick','Run') end end
function DockMenu() suite.widgetMenu(SKIN,'ScreenModes') end
function Toggle()
    local state=suite.read()
    if state.ScreenModesDocked==0 and not embedded then suite.write('ScreenModesX',SKIN:GetX());suite.write('ScreenModesY',SKIN:GetY()) end
    suite.assign('ScreenModes',state.ScreenModesDocked==1 and 0 or suite.owner('ScreenModes',state))
end
function Placed()
    local output=SKIN:GetMeasure('Placement'):GetStringValue()
    if output:match('^position|') or output:match('^ERROR|') then suite.write('ScreenModesNeedsPlacement',0);lastX=nil;lastY=nil end
end
function Update()
    local state=suite.read()
    local appearance=tostring(state.NoBackground)..':'..suite.opacity(state)
    if appearance~=lastAppearance then
        lastAppearance=appearance;SKIN:Bang('!CommandMeasure','Widget','Appearance()')
    end
    if separator then separator:Update(state.Separators,198,hovered or dragging) end
    if state.ScreenModesDocked~=docked then Sync() end
    if not embedded and state.ScreenModesDocked==0 then local x,y=SKIN:GetX(),SKIN:GetY();if x~=lastX or y~=lastY then lastX=x;lastY=y;suite.write('ScreenModesX',x);suite.write('ScreenModesY',y) end end
end
