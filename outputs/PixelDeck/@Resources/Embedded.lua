-- Give the shared widget scripts a local namespace inside the deck window.
-- Standalone pop-outs continue using Rainmeter's unwrapped SKIN object.
return function(host,name)
    local prefix=name..'_'
    local adapter={}
    local function id(value) return prefix..value end
    function adapter:GetMeter(value) return host:GetMeter(id(value)) end
    function adapter:GetMeasure(value)
        return host:GetMeasure(value:sub(1,1)=='@' and value or id(value))
    end
    function adapter:GetVariable(value,fallback)
        if value=='ModuleName' then return name end
        if value=='Hint' then return host:GetVariable(name..'Hint',fallback) end
        return host:GetVariable(value,fallback)
    end
    function adapter:GetX() return host:GetX()+host:GetMeter(name..'_Container'):GetX() end
    function adapter:GetY() return host:GetY()+host:GetMeter(name..'_Container'):GetY() end
    function adapter:GetW() return 324*(tonumber(host:GetVariable('SuiteScaleFactor','1')) or 1) end
    function adapter:GetH() return host:GetMeter(name..'_Container'):GetH() end
    function adapter:GetContentOffset() local m=host:GetMeter(name..'_Container');return m:GetX(),m:GetY() end
    function adapter:GetHostSize() return host:GetW(),host:GetH() end
    function adapter:ReplaceVariables(value)
        value=value:gsub('%[([%w_]+)',function(section)
            return '['..(host:GetMeasure(id(section)) and id(section) or section)
        end)
        return host:ReplaceVariables(value)
    end
    function adapter:Bang(command,...)
        local args={...}
        if command=='!Draggable' or command=='!Move' then return end
        if command=='!UpdateMeter' and args[1]=='*' then
            return host:Bang('!UpdateMeterGroup',prefix..'Meters')
        end
        local localTarget={['!SetOption']=true,['!UpdateMeter']=true,['!ShowMeter']=true,['!HideMeter']=true,
            ['!UpdateMeasure']=true,['!CommandMeasure']=true,['!EnableMeasure']=true,['!DisableMeasure']=true}
        if localTarget[command] and args[1] and not args[3+(command=='!SetOption' and 1 or 0)] then
            args[1]=id(args[1])
            if command=='!SetOption' and args[2]=='Formula' then
                args[3]=tostring(args[3]):gsub('[%a_][%w_]*',function(token)
                    return host:GetMeasure(id(token)) and id(token) or token
                end)
            end
        elseif command=='!UpdateMeterGroup' then args[1]=id(args[1]) end
        return host:Bang(command,unpack(args))
    end
    return adapter
end
