local S={}
S.names={'Discord','Audio','Services','Actions','Clock','Weather','NowPlaying','ScreenModes','System','TextFiles','Whisper'}
S.columns={{'Clock','Weather'},{'Discord','Audio'},{'Services','Actions','NowPlaying','ScreenModes','System','TextFiles','Whisper'}}
S.heights={Discord=124,Audio=236,Services=208,Actions=148,Clock=212,Weather=436,NowPlaying=160,ScreenModes=198,System=328,TextFiles=328,Whisper=174}
S.order={'Clock','Weather','Discord','Audio','Services','Actions','NowPlaying','ScreenModes','System','TextFiles','Whisper'}
S.file=SKIN:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\Layout.inc'
function S.config(name) return name=='ScreenModes' and 'PixelDeckSaver' or 'PixelDeck\\Modules\\'..name end
function S.dockConfig(id) return tonumber(id)==1 and 'PixelDeck' or 'PixelDeck\\Docks\\Dock'..tonumber(id) end
function S.dockName(id) return tonumber(id)==1 and 'Deck' or 'Dock'..tonumber(id) end
function S.dockId(config) return config=='PixelDeck' and 1 or tonumber(config:match('\\Docks\\Dock(%d)$')) end
function S.owner(name,state) return math.max(1,math.min(4,(state or S.read())[name..'Dock'] or 1)) end
function S.owns(name,id,state) state=state or S.read();return state[name..'Docked']==1 and S.owner(name,state)==id end
function S.height(name,state) state=state or S.read();return state[name..'Height'] or S.heights[name] end
function S.reflow()
    for id=1,4 do if S.isActive(S.dockConfig(id)) then SKIN:Bang('!CommandMeasure','Dashboard','Reflow()',S.dockConfig(id)) end end
    for _,name in ipairs(S.names) do
        if S.isActive(S.config(name)) then SKIN:Bang('!CommandMeasure',name=='ScreenModes' and 'Widget' or 'Module','Appearance()',S.config(name)) end
    end
end
function S.assign(name,id)
    if not S.heights[name] then return end
    id=tonumber(id) or 0;local state=S.read()
    if id==0 then S.write(name..'NeedsPlacement',1);S.write(name..'Docked',0)
    else S.write(name..'Dock',math.max(1,math.min(4,id)));S.write(name..'Docked',1) end
    S.ensureDashboard();S.reflow()
end
function S.widgetMenu(skin,name)
    local meter=skin:GetMeter('PopHit');if not meter then return end
    local id=S.dockId(skin:GetVariable('CURRENTCONFIG')) or 0
    local x,y=meter:GetX(),meter:GetY();local w,h=skin:GetW(),skin:GetH()
    if id>0 then local ox,oy=skin:GetContentOffset();x=x+ox;y=y+oy;w,h=skin:GetHostSize() end
    skin:Bang('!SetOption','DockMenu','Parameter','deck-menu widget '..math.floor(x)..' '..math.floor(y)..' '..math.floor(meter:GetW())..' '..math.floor(meter:GetH())..' '..math.floor(w)..' '..math.floor(h)..' '..(id>0 and S.dockName(id) or name)..' '..name)
    skin:Bang('!UpdateMeasure','DockMenu');skin:Bang('!CommandMeasure','DockMenu','Run')
end
local function readText(path)
    local file=io.open(path,'rb'); if not file then return '' end
    local text=file:read('*a') or ''; file:close()
    if text:sub(1,2)=='\255\254' then text=text:sub(3):gsub('%z','') elseif text:sub(1,3)=='\239\187\191' then text=text:sub(4) end
    return text
end
function S.isActive(config)
    local text=readText((SKIN:GetVariable('SETTINGSPATH') or '')..'Rainmeter.ini')
    local found=false
    for line in text:gmatch('[^\r\n]+') do
        local section=line:match('^%[([^%]]+)%]$')
        if section then found=section==config elseif found then local active=line:match('^Active=(%d+)'); if active then return tonumber(active)>0 end end
    end
    return false
end
function S.read()
    local values={}
    for line in readText(S.file):gmatch('[^\r\n]+') do local key,value=line:match('^([%w]+)=([%-%d%.]+)'); if key then values[key]=tonumber(value) end end
    for _,name in ipairs(S.names) do if values[name..'Docked']==nil then values[name..'Docked']=(name=='ScreenModes' or name=='System') and 0 or 1 end end
    if values.TextFilesDock==nil then values.TextFilesDock=values.Dock2Enabled==1 and 2 or 1 end
    values.WhisperDock=values.WhisperDock or values.TextFilesDock
    return values
end
function S.write(key,value)
    if not key:match('^[%w]+$') or type(value)~='number' then return end
    SKIN:Bang('!WriteKeyValue','Variables',key,math.floor(value),S.file)
end
function S.panelShape(height,transparent)
    if transparent==nil then transparent=S.read().NoBackground==1 end
    return 'Rectangle 0,0,324,'..height..(transparent and ' | Fill Color 0,0,0,1 | StrokeWidth 0' or ' | Fill Color 12,18,24,'..math.floor(255*S.opacity()/100+.5)..' | StrokeWidth 1 | Stroke Color 51,66,77,190')
end
function S.opacity(state) return math.max(0,math.min(100,(state or S.read()).BackgroundOpacity or 86)) end
function S.toggleBackground()
    S.write('NoBackground',S.read().NoBackground==1 and 0 or 1)
    S.reflow()
end
function S.activate(name) if not S.isActive(S.config(name)) then SKIN:Bang('!ActivateConfig',S.config(name),name=='ScreenModes' and 'Saver.ini' or name..'.ini') end end
function S.ensureDashboard() if not S.isActive('PixelDeck') then SKIN:Bang('!ActivateConfig','PixelDeck','PixelDeck.ini') end end
function S.ensureTooltip() if not S.isActive('PixelDeck\\Tooltip') then SKIN:Bang('!ActivateConfig','PixelDeck\\Tooltip','Tooltip.ini') end end
return S
