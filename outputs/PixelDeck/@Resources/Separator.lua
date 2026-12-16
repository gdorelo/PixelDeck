-- One small, stepped-alpha texture per widget. Reuses the event-driven fade timer.
return function(skin)
    local divider={};local mode,height,shown
    function divider:Update(nextMode,nextHeight,hovered)
        nextMode=tonumber(nextMode) or 1
        if height~=nextHeight then
            height=nextHeight;skin:Bang('!SetOption','Separator','Y',math.max(0,height-1))
            skin:Bang('!UpdateMeter','Separator')
        end
        mode=nextMode
        local show=mode==1 or (mode==2 and hovered) or false
        if show~=shown then shown=show;skin:Bang('!CommandMeasure','FX',"Chrome('Separator',"..(show and 1 or 0)..")") end
    end
    return divider
end
