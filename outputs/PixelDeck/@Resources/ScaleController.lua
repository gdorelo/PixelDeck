local raw,geometry,meters,current,images
local keys={'X','Y','W','H','FontSize','Padding','Shape','Shape2','Shape3','Shape4','Shape5'}
local function inventory(path)
    local file=io.open(path,'rb');if not file then return end;local text=file:read('*a'):gsub('%z','');file:close()
    for id in text:gmatch('%[([%w_]+)%]') do if raw:GetMeter(id) then meters[id]=true end end
end
function Initialize()
    raw=SKIN;geometry=dofile(raw:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\Geometry.lua');meters={};current=1
    images=dofile(raw:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\PixelImages.lua')
    raw:Bang('!SetVariable','SuiteScaleFactor',1)
end
local function desired()
    local file=io.open((os.getenv('LOCALAPPDATA') or '')..'\\PixelDeckSaver\\Settings.json','rb');local settings=''
    if file then settings=file:read('*a');file:close() end
    local percent=tonumber(settings:match('"UiSize"%s*:%s*(%d+)')) or 100
    if percent~=75 and percent~=100 and percent~=125 then percent=100 end
    local name=raw:GetVariable('ModuleName','Deck');local fit=1
    local map=io.open((os.getenv('LOCALAPPDATA') or '')..'\\PixelDeck\\UiScaleMap.inc','rb')
    if map then local text=map:read('*a');map:close();fit=tonumber(text:match(name..'=([%d%.]+)')) or 1 end
    if name=='Tooltip' then return tonumber(raw:GetVariable('TipScaleFactor','')) or percent/100 end
    return percent/100*fit
end
function Apply()
    if not next(meters) then inventory(raw:GetVariable('CURRENTPATH')..raw:GetVariable('CURRENTFILE'));if raw:GetVariable('DeckId','')~='' then inventory(raw:GetVariable('@')..'Docked.inc') end end
    local factor=desired();if math.abs(factor-current)<.0001 and current~=1 then return end
    for id in pairs(meters) do local meter=raw:GetMeter(id);if meter then for _,key in ipairs(keys) do
        local value=meter:GetOption(key,'')
        if value~='' then
            local base=meter:GetOption('PDBase'..key,'')
            if base=='' then base=value;raw:Bang('!SetOption',id,'PDBase'..key,base) end
            local scaled=geometry.value(key,base,factor,value)
            if scaled~=value then raw:Bang('!SetOption',id,key,scaled) end
        end
    end;images.apply(raw,id,factor) end end
    current=factor;raw:Bang('!SetVariable','SuiteScaleFactor',factor)
    raw:Bang('!UpdateMeter','*');raw:Bang('!Redraw')
    if raw:GetVariable('DeckId','')~='' then raw:Bang('!CommandMeasure','Dashboard','Reflow()') end
end
function Update() local factor=desired();if math.abs(factor-current)>.0001 then Apply() end end
