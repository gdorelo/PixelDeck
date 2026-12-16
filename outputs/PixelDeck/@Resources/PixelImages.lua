-- Rainmeter4.5 always uses cubic image interpolation. Pixel sprites therefore
-- use nearest-neighbour assets at their final integer canvas size, drawn1:1.
local R={}
local function normal(path) return path:gsub(string.char(92),'/') end
function R.resolve(skin,meter,source,factor)
    source=skin:ReplaceVariables(source or '')
    local root=normal(skin:GetVariable('SKINSPATH')..'PixelDeck/@Resources/')
    local path=normal(source)
    if path:sub(1,#root):lower()~=root:lower() then return source,false end
    local relative=path:sub(#root+1)
    if (not relative:match('^Icons/') and not relative:match('^WeatherIcons/')) or relative=='Icons/separator.png' then return source,false end
    factor=factor or tonumber(skin:GetVariable('SuiteScaleFactor','1')) or 1
    local w=math.floor((tonumber(meter:GetOption('PDBaseW','')) or tonumber(meter:GetOption('W','')) or 0)*factor+.5)
    local h=math.floor((tonumber(meter:GetOption('PDBaseH','')) or tonumber(meter:GetOption('H','')) or 0)*factor+.5)
    if w<1 or w~=h then return source,true end
    local cached=normal((os.getenv('LOCALAPPDATA') or '')..'/PixelDeck/PixelCache/'..w..'/'..relative)
    local file=io.open(cached,'rb');if file then file:close();return cached,true end
    return source,true
end
function R.apply(skin,id,factor)
    local meter=skin:GetMeter(id);if not meter or meter:GetOption('Meter','')~='Image' then return end
    local base=meter:GetOption('PDBaseImageName',meter:GetOption('ImageName',''))
    local path,pixel=R.resolve(skin,meter,base,factor)
    if pixel then skin:Bang('!SetOption',id,'PDBaseImageName',base);if meter:GetOption('ImageName','')~=path then skin:Bang('!SetOption',id,'ImageName',path) end end
end
return R
