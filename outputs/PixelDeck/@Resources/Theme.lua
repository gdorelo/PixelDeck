-- Shared palette conversion preserves each meter's current geometry, alpha and state.
local T={}
function T.new(skin)
    skin=dofile(skin:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\Geometry.lua').wrap(skin)
    local catalog=dofile(skin:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\Palettes.lua')
    local cached,alignment,stamp='space-moss','left',-1
    local settings=(os.getenv('LOCALAPPDATA') or '')..'\\PixelDeckSaver\\Settings.json'
    local function current(force)
        local now=os.time()
        if force or now~=stamp then
            stamp=now
            local file=io.open(settings,'rb')
            if file then
                local text=file:read('*a');file:close();local id=text:match('"Theme"%s*:%s*"([%w%-]+)"');cached=catalog[id] and id or 'space-moss'
                alignment=text:match('"Alignment"%s*:%s*"(%a+)"') or 'left'
                if alignment~='left' and alignment~='center' and alignment~='right' then alignment='left' end
            end
        end
        if not force then local shared=skin:GetVariable('SuiteThemeId','');if catalog[shared] then return shared end end
        return cached
    end
    local function colorOption(key) return key:match('^Shape%d*$') or key:find('Color') or key=='ImageTint' end
    local function convert(value,key,from,to)
        if not colorOption(key) then return value end
        local reverse={};for base,color in pairs(catalog[from].map) do reverse[color]=base end
        return tostring(value):gsub('(%d+)%s*,%s*(%d+)%s*,%s*(%d+)',function(r,g,b)
            local color=r..','..g..','..b
            local base=reverse[color] or color
            -- White image tint and container masks retain their original artwork/alpha.
            if base=='255,255,255' and key~='FontColor' then return color end
            return catalog[to].map[base] or base
        end)
    end
    local context={}
    function context:Id(force) return current(force) end
    function context:Alignment() current();return skin:GetVariable('SuiteAlignment',alignment) end
    function context:SavedAlignment() return alignment end
    function context:Map(value,key) return convert(value,key,'space-moss',current()) end
    function context:Convert(value,key,from,to) return convert(value,key,from,to) end
    local proxy={}
    for _,method in ipairs({'GetMeter','GetMeasure','GetVariable','GetX','GetY','GetW','GetH','ReplaceVariables'}) do
        local name=method;proxy[name]=function(_,...) return skin[name](skin,...) end
    end
    if type(skin)=='table' then for _,method in ipairs({'GetContentOffset','GetHostSize'}) do
        local name=method;if skin[name] then proxy[name]=function(_,...) return skin[name](skin,...) end end
    end end
    function proxy:Bang(command,...)
        local args={...}
        if command=='!SetOption' and (args[2]=='X' or args[2]=='W') then
            local meter=skin:GetMeter(args[1])
            if meter and meter:GetOption('SuiteAlign','')~='' then
                if args[2]=='X' then skin:Bang('!SetOption',args[1],'SuiteBaseX',args[3]) else skin:Bang(command,unpack(args)) end
                context:Align(args[1],meter);return
            end
        end
        if (command=='!SetOption' or command=='!SetOptionGroup') and args[2] and args[3] then args[3]=context:Map(args[3],args[2]) end
        return skin:Bang(command,unpack(args))
    end
    function context:Align(id,meter,selected)
        local policy=meter:GetOption('SuiteAlign','');if policy=='' then return end
        local mode=policy=='center' and 'center' or selected or self:Alignment()
        local x=tonumber(meter:GetOption('SuiteBaseX',''))
        local width=tonumber(meter:GetOption('W',''))
        if not x or not width then return end
        local offset=mode=='center' and width/2 or mode=='right' and width or 0
        if policy=='heading' and mode=='right' then offset=(tonumber(meter:GetOption('SuiteHeaderRight','240')) or 240)-x end
        skin:Bang('!SetOption',id,'StringAlign',mode=='center' and 'Center' or mode=='right' and 'Right' or 'Left')
        skin:Bang('!SetOption',id,'X',x+offset)
    end
    context.skin=proxy
    return context
end
return T
