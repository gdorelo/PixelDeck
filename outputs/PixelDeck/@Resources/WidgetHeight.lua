return function(skin,name,layout)
    local suite=dofile(skin:GetVariable('@')..'Suite.lua')
    local dock=suite.dockId(skin:GetVariable('CURRENTCONFIG')) or 0
    local height=suite.height(name,suite.read())
    local dragging=false
    local function start()
        dragging=true
        local scale=math.floor(1000*tonumber(skin:GetVariable('SuiteScaleFactor','1'))+.5)
        skin:Bang('!SetOption','HeightDrag','Parameter','widget-height '..name..' '..dock..' '..height..' '..scale)
        skin:Bang('!UpdateMeasure','HeightDrag');skin:Bang('!CommandMeasure','HeightDrag','Run')
    end
    local function resize(h,done)
        height=h
        local state=suite.read()
        if done==1 then dragging=false;suite.write(name..'Height',h) end
        if dock>0 and done>=0 then
            skin:Bang('!CommandMeasure','Dashboard',"WidgetHeight('"..name.."',"..h..","..done..")",skin:GetVariable('CURRENTCONFIG'))
        end
        skin:Bang('!SetOption','ModuleBackground','Shape',suite.panelShape(h,state.NoBackground==1))
        skin:Bang('!SetOption','GripHit','Y',h-20)
        skin:Bang('!SetOption','Grip','Y',h-21)
        skin:Bang('!SetOption','Separator','Y',h-1)
        layout(h,done)
        skin:Bang('!UpdateMeter','*');skin:Bang('!Redraw')
    end
    return start,resize,height,function() if dragging then resize(height,1) end end
end
