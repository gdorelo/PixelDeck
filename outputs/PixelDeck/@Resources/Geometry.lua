-- Scripts keep a stable design coordinate system while native meters and hit
-- regions use the selected display scale. Screen positions remain unscaled.
local G={}
G.numeric={X=true,Y=true,W=true,H=true,FontSize=true,Padding=true}
function G.factor(skin) return tonumber(skin:GetVariable('SuiteScaleFactor','1')) or 1 end
local function number(value,factor)
    local n=tonumber(value);if n then return string.format('%.4f',n*factor):gsub('0+$',''):gsub('%.$','') end
    if value=='' then return value end
    return '('..value..')*'..string.format('%.6f',factor)
end
local function pixel(value,factor) local n=tonumber(value);if n then return tostring(math.floor(n*factor+.5)) end;return number(value,factor) end
function G.shape(base,factor,current)
    local currentParts={};for part in ((current or base)..'|'):gmatch('(.-)|') do currentParts[#currentParts+1]=part end
    local parts={};local index=0
    for part in (base..'|'):gmatch('(.-)|') do
        index=index+1;local command,args=part:match('^%s*([%a]+)%s+(.-)%s*$')
        if command and (command=='Rectangle' or command=='Ellipse' or command=='Line' or command=='Curve' or command=='Arc' or command=='Offset') then
            local values={};for item in (args..','):gmatch('(.-),') do values[#values+1]=number(item:match('^%s*(.-)%s*$'),factor) end
            part=command..' '..table.concat(values,',')
        elseif command=='StrokeWidth' then part='StrokeWidth '..number(args,factor)
        elseif part:match('Color') and currentParts[index] and currentParts[index]:match('Color') then part=currentParts[index] end
        parts[#parts+1]=part
    end
    return table.concat(parts,' | ')
end
function G.value(key,base,factor,current)
    if key:match('^Shape%d*$') then return G.shape(base,factor,current) end
    if key=='Padding' then local values={};for item in (base..','):gmatch('(.-),') do values[#values+1]=number(item,factor) end;return table.concat(values,',') end
    if key=='FontSize' then return number(base,factor*4/3) end
    if G.numeric[key] then return pixel(base,factor) end
    return base
end
function G.wrap(skin)
    local proxy={};local meters={}
    local images=dofile(skin:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\PixelImages.lua')
    for _,method in ipairs({'GetMeasure','GetVariable','GetX','GetY','ReplaceVariables'}) do local name=method;proxy[name]=function(_,...) return skin[name](skin,...) end end
    function proxy:GetW() return skin:GetW()/G.factor(skin) end
    function proxy:GetH() return skin:GetH()/G.factor(skin) end
    function proxy:GetMeter(id)
        local raw=skin:GetMeter(id);if not raw then return nil end
        if meters[id] then return meters[id] end
        local meter={}
        for _,method in ipairs({'GetX','GetY','GetW','GetH'}) do local name=method;meter[name]=function()
            local value=raw[name](raw)
            if (name=='GetX' or name=='GetY') and type(skin)=='table' and skin.GetContentOffset then
                local x,y=skin:GetContentOffset();value=value-(name=='GetX' and x or y)
            end
            return value/G.factor(skin)
        end end
        function meter:GetOption(key,default)
            if G.numeric[key] or key:match('^Shape%d*$') then return raw:GetOption('PDBase'..key,raw:GetOption(key,default or '')) end
            return raw:GetOption(key,default or '')
        end
        meters[id]=meter;return meter
    end
    if type(skin)=='table' and skin.GetContentOffset then function proxy:GetContentOffset() local x,y=skin:GetContentOffset();local s=G.factor(skin);return x/s,y/s end end
    if type(skin)=='table' and skin.GetHostSize then function proxy:GetHostSize() local w,h=skin:GetHostSize();local s=G.factor(skin);return w/s,h/s end end
    function proxy:Bang(command,...)
        local args={...}
        if command=='!SetOption' and args[2]=='ImageName' then
            local meter=skin:GetMeter(args[1]);if meter then local path,pixel=images.resolve(skin,meter,tostring(args[3]));if pixel then skin:Bang('!SetOption',args[1],'PDBaseImageName',args[3]);args[3]=path end end
        end
        if command=='!SetOption' and args[1] and args[2] and args[3] and (G.numeric[args[2]] or args[2]:match('^Shape%d*$')) then
            local meter=skin:GetMeter(args[1]);if meter then
                skin:Bang('!SetOption',args[1],'PDBase'..args[2],tostring(args[3]))
                args[3]=G.value(args[2],tostring(args[3]),G.factor(skin),tostring(args[3]))
            end
        end
        return skin:Bang(command,unpack(args))
    end
    return proxy
end
return G
