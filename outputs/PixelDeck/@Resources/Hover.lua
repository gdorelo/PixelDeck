-- One shared tooltip surface. Moving inside a control never rearms its timer.
return function(skin)
    local active
    local owner=skin:GetVariable('CURRENTCONFIG')..'/'..skin:GetVariable('ModuleName','Deck')
    local function quote(text)
        return "'"..tostring(text):gsub('\\','\\\\'):gsub("'","\\'"):gsub('\r','\\r'):gsub('\n','\\n').."'"
    end
    local function tooltip(command) skin:Bang('!CommandMeasure','Tip',command,'PixelDeck\\Tooltip') end
    local function clear(id)
        local meter=skin:GetMeter(id)
        if meter and meter:GetOption('Meter')=='Shape' and meter:GetOption('HoverBorder','1')~='0' then
            skin:Bang('!CommandMeasure','FX',"Border('"..id.."',0)")
        end
    end
    return function(id,over)
        if not id:match('^[%w_]+$') then return end
        local meter=skin:GetMeter(id)
        if not meter then return end
        if tonumber(over)==1 then
            if active==id then return end
            if active and active~=id then clear(active) end
            active=id
            if meter:GetOption('Meter')=='Shape' and meter:GetOption('HoverBorder','1')~='0' then
                skin:Bang('!CommandMeasure','FX',"Border('"..id.."',1)")
            end
            local text=skin:ReplaceVariables(meter:GetOption('ToolTipText',''))
            if text~='' then
                local scale=tonumber(skin:GetVariable('SuiteScaleFactor','1')) or 1
                tooltip('Enter('..quote(owner)..','..quote(id)..','..quote(text)..','..math.floor(skin:GetX()+(meter:GetX()+8)*scale)..','..math.floor(skin:GetY()+(meter:GetY()+meter:GetH()+8)*scale)..','..scale..')')
            else tooltip('Cancel()') end
        elseif active==id then
            clear(id);active=nil;tooltip('Leave('..quote(owner)..','..quote(id)..')')
        else return end
        skin:Bang('!Redraw')
    end
end
