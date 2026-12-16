return function(skin)
    local widget={}
    local busy,started=false,false
    local queue={};local previous,lastTheme='',nil
    local nextRefresh=0
    local file=(os.getenv('LOCALAPPDATA') or '')..'\\PixelDeckSaver\\WeatherDisplay.txt'
    local function option(id,key,value) if skin:GetMeter(id) then skin:Bang('!SetOption',id,key,tostring(value)) end end
    local function text(id,value) option(id,'Text',value) end
    local function icon(id,code,day,size)
        local theme=skin:GetVariable('SuiteThemeId','space-moss')
        option(id,'ImageName',skin:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\WeatherIcons\\'..theme..'\\'..code..'-'..day..'-'..size..'.png')
        skin:Bang('!ShowMeter',id)
    end
    local function paint(packet)
        local suffix=skin:ReplaceVariables('[\\176]')
        local current=false
        for line in packet:gmatch('[^\r\n]+') do
            local parts={};for part in (line..'|'):gmatch('(.-)|') do parts[#parts+1]=part end
            if parts[1]=='city' then text('WeatherLocation',parts[3]);option('WeatherLocation','ToolTipText',parts[3]..' / '..parts[4]..' / '..parts[5]..' / Weather: Open-Meteo')
            elseif parts[1]=='current' then
                current=true;text('WeatherTemp',parts[2]);text('WeatherCondition',parts[6]);text('WeatherFeels','FEELS '..parts[3]..suffix..'C')
                text('WeatherFooter',parts[8]..' '..parts[7]..' / OPEN-METEO');icon('WeatherIcon',parts[4],parts[5],48)
            elseif parts[1]=='day' then
                local i=tonumber(parts[2]);if i and i>=1 and i<=7 then
                    text('ForecastDay'..i,parts[3]);text('ForecastHigh'..i,parts[5]..suffix);text('ForecastLow'..i,parts[6]..suffix)
                    text('ForecastDesc'..i,parts[7]);icon('ForecastIcon'..i,parts[4],'d',24)
                    local tip=parts[3]..' / '..(parts[9] or parts[7])..' / HIGH '..parts[5]..suffix..'C / LOW '..parts[6]..suffix..'C / RAIN '..parts[8]..'%'
                    for _,prefix in ipairs({'ForecastDay','ForecastHigh','ForecastLow','ForecastDesc','ForecastIcon'}) do option(prefix..i,'ToolTipText',tip) end
                end
            end
        end
        if not current then
            text('WeatherTemp','--');text('WeatherCondition','LOADING WEATHER');text('WeatherFeels','FEELS --'..suffix..'C');text('WeatherFooter','CONNECTING / OPEN-METEO');skin:Bang('!HideMeter','WeatherIcon')
            for i=1,7 do for _,prefix in ipairs({'ForecastDay','ForecastHigh','ForecastLow','ForecastDesc'}) do text(prefix..i,'--') end;skin:Bang('!HideMeter','ForecastIcon'..i) end
        end
        skin:Bang('!UpdateMeterGroup','WeatherText');skin:Bang('!Redraw')
    end
    local function run()
        if busy or #queue==0 then return end
        busy=true;local direction=table.remove(queue,1)
        skin:Bang('!SetOption','WeatherFetch','Parameter','weather'..(direction~='' and ' '..direction or ''))
        skin:Bang('!UpdateMeasure','WeatherFetch');skin:Bang('!CommandMeasure','WeatherFetch','Run')
    end
    function widget:Refresh(direction) queue[#queue+1]=direction or '';run() end
    function widget:Finished()
        busy=false;local output=skin:GetMeasure('WeatherFetch'):GetStringValue()
        nextRefresh=os.time()+(output:find('retry|300',1,true) and 300 or 1200)
        previous='';self:Update();run()
    end
    function widget:Manage() skin:Bang('!CommandMeasure','WeatherEdit','Run') end
    function widget:Update()
        local handle=io.open(file,'rb');local packet='';if handle then packet=handle:read('*a');handle:close() end
        local theme=skin:GetVariable('SuiteThemeId','space-moss')
        if packet~='' and (packet~=previous or theme~=lastTheme) then paint(packet);previous=packet;lastTheme=theme end
        if not started or (not busy and os.time()>=nextRefresh) then started=true;nextRefresh=os.time()+1200;self:Refresh() end
    end
    return widget
end
