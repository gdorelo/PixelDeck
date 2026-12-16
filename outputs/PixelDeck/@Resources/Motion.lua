-- Drag lifecycle toggles the frame; hovering only reveals the header controls.
local SKIN
local transparent,moving,selected,glow=false,false,false,false
local names={'Discord','Audio','Services','Actions','Clock','Weather','NowPlaying','ScreenModes','System'}
local function outline(id,width,height,on)
    if not SKIN:GetMeter(id) then return end
    local shape=on and ('Rectangle 1,1,'..math.max(0,width-2)..','..math.max(0,height-2)..' | Fill Color 0,0,0,0 | StrokeWidth '..(selected and 2 or 1)..' | Stroke Color 142,239,194,'..(glow and 255 or selected and 180 or 235)) or 'Rectangle 0,0,0,0 | StrokeWidth 0'
    SKIN:Bang('!SetOption',id,id=='Background' and 'Shape3' or 'Shape2',shape);SKIN:Bang('!UpdateMeter',id)
    for layer=1,2 do
        local inset=layer==1 and 6 or 3
        local value=on and glow and ('Rectangle '..inset..','..inset..','..math.max(0,width-inset*2)..','..math.max(0,height-inset*2)..' | Fill Color 0,0,0,0 | StrokeWidth '..(layer==1 and 12 or 5)..' | Stroke Color 142,239,194,'..(layer==1 and 30 or 80)) or 'Rectangle 0,0,0,0 | StrokeWidth 0'
        SKIN:Bang('!SetOption',id,'Shape'..(id=='Background' and layer+3 or layer+2),value)
    end
    SKIN:Bang('!UpdateMeter',id)
end
local function draw(on)
    local background=SKIN:GetMeter('Background') or SKIN:GetMeter('ModuleBackground')
    if background then outline(SKIN:GetMeter('Background') and 'Background' or 'ModuleBackground',background:GetW(),background:GetH(),on) end
    for _,name in ipairs(names) do
        local container=SKIN:GetMeter(name..'_Container')
        if container then outline(name..(name=='ScreenModes' and '_Panel' or '_ModuleBackground'),324,container:GetH(),on and container:GetW()>0) end
    end
    SKIN:Bang('!Redraw')
end
function Initialize()
    local raw=getfenv(1).SKIN
    SKIN=dofile(raw:GetVariable('@')..'Theme.lua').new(raw).skin
    transparent=dofile(SKIN:GetVariable('@')..'Suite.lua').read().NoBackground==1
end
function Transparent(value)
    transparent=tonumber(value)==1
    draw((moving and transparent) or selected or glow)
end
function Set(value)
    local nextValue=tonumber(value)==1 and transparent
    if nextValue==moving then return end
    moving=nextValue;draw(moving or selected or glow)
    if moving then SKIN:Bang('!CommandMeasure','Tip','Cancel()','PixelDeck\\Tooltip') end
end
function Selected(value) selected=tonumber(value)==1;draw((moving and transparent) or selected or glow) end
function Glow(value) glow=tonumber(value)==1;draw((moving and transparent) or selected or glow) end
function Refresh()
    local file=io.open((os.getenv('LOCALAPPDATA') or '')..'\\PixelDeck\\Selection.json','rb')
    local name=SKIN:GetVariable('ModuleName','Deck');selected=false
    if file then local text=file:read('*a');file:close();selected=text:find('"'..name..'"',1,true)~=nil end
    draw((moving and transparent) or selected or glow)
end
