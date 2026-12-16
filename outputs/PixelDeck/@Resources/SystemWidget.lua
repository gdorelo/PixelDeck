return function(skin,suite)
    local self={};local last,adapter,driveStamp,driveSelection;local histories={CPU={},Down={},Up={}};local shapes={}
    local function get(id) local m=skin:GetMeasure('Sys'..id);return m and m:GetValue() or 0 end
    local function text(id,value) skin:Bang('!SetOption',id,'Text',value);skin:Bang('!UpdateMeter',id) end
    local function gb(n) return string.format('%.1f',n/1073741824) end
    local function trace(id,samples,width,height,max)
        local parts={};for i=2,#samples do parts[#parts+1]=string.format('Line %.1f,%.1f,%.1f,%.1f | StrokeWidth 1 | Stroke Color 142,239,194,160',(i-2)*width/59,height-height*samples[i-1]/max,(i-1)*width/59,height-height*samples[i]/max) end
        for i=1,math.max(#parts,shapes[id] or 0) do skin:Bang('!SetOption',id,'Shape'..(i==1 and '' or i),parts[i] or 'Rectangle 0,0,0,0 | StrokeWidth 0') end
        shapes[id]=#parts;skin:Bang('!UpdateMeter',id)
    end
    function self:Update()
        local now=os.time();if now==last then return end;last=now;local state=suite.read()
        if not driveStamp or now-driveStamp>=5 then
            driveStamp=now;local file=io.open(skin:GetVariable('SKINSPATH')..'PixelDeck/@Resources/Config.json','rb')
            if file then local json=file:read('*a');file:close();local first,second=json:match('"storageDrives"%s*:%s*%[%s*"([A-Za-z]?)"%s*,%s*"([A-Za-z]?)"');first,second=first or 'C',second or 'D'
                if driveSelection~=first..':'..second then driveSelection=first..':'..second
                    for i,id in ipairs({'C','D'}) do local drive=i==1 and first or second;for _,part in ipairs({'Label','Value','Track'}) do skin:Bang(drive~='' and '!ShowMeter' or '!HideMeter',id..part) end;text(id..'Label',drive..':');for _,part in ipairs({'Free','Total'}) do local measure='Sys'..id..part;skin:Bang(drive~='' and '!EnableMeasure' or '!DisableMeasure',measure);if drive~='' then skin:Bang('!SetOption',measure,'Drive',drive..':');skin:Bang('!UpdateMeasure',measure) end end end
                end
            end
        end
        local interface=state.SystemInterface or 0
        if interface~=adapter then adapter=interface;for _,id in ipairs({'Down','Up'}) do skin:Bang('!SetOption','Sys'..id,'Interface',interface==0 and 'Best' or interface) end;histories.Down={};histories.Up={} end
        local cpu=math.max(0,math.min(100,get('CPU')));text('CpuValue',string.format('%.0f%%',cpu))
        local total,used=get('MemoryTotal'),get('Memory');text('MemoryValue',gb(used)..' / '..gb(total)..' GB');text('MemoryPercent',total>0 and string.format('%.0f%% USED',100*used/total) or 'UNAVAILABLE')
        for _,id in ipairs({'CPU','Down','Up'}) do local samples=histories[id];samples[#samples+1]=id=='CPU' and cpu or math.max(0,get(id));if #samples>60 then table.remove(samples,1) end end
        local bits=state.SystemBits==1
        for _,id in ipairs({'Down','Up'}) do text(id..'Value',string.format('%.2f %s',get(id)*(bits and 8 or 1)/1000000,bits and 'Mb/s' or 'MB/s')) end
        local visible=state.SystemHistory~=0
        for _,id in ipairs({'CPU','Down','Up'}) do local meter=id=='CPU' and 'CpuTrace' or id..'Trace';skin:Bang(visible and '!ShowMeter' or '!HideMeter',meter);if visible then local max=id=='CPU' and 100 or 1024;for _,n in ipairs(histories[id]) do max=math.max(max,n) end;trace(meter,histories[id],id=='CPU' and 300 or 76,id=='CPU' and 14 or 8,max) end end
        for _,id in ipairs({'C','D'}) do local free,capacity=get(id..'Free'),get(id..'Total');text(id..'Value',capacity>0 and (gb(free)..' / '..gb(capacity)..' GB FREE') or 'UNAVAILABLE');skin:Bang('!SetOption',id..'Track','Shape2','Rectangle 0,0,'..(capacity>0 and math.floor(300*math.max(0,math.min(1,1-free/capacity))) or 0)..',2 | Fill Color 142,239,194,200 | StrokeWidth 0');skin:Bang('!UpdateMeter',id..'Track') end
        skin:Bang('!Redraw')
    end
    return self
end
