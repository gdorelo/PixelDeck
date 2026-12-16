-- Draw in the owning widget, so panels, hover arrows and dragging share one
-- surface. Audio frames update only this meter; the deck timer stays unchanged.
return function(skin)
    local self={};local peaks,values,previous={},{};local count=0
    local function rect(parts,x,y,w,h,alpha) parts[#parts+1]=string.format('Rectangle %.2f,%.2f,%.2f,%.2f | Fill Color 142,239,194,%d | StrokeWidth 0',x,y,w,h,alpha) end
    function self:Draw(preset,data)
        if preset~=previous then peaks,values={},{};previous=preset end
        local parts={}
        if preset==3 then
            for channel=1,2 do local v=math.max(0,math.min(1,1+math.log(math.max(.000001,data[20+channel] or 0))/math.log(10)/3));local peak=math.max(v,(peaks[channel] or 0)-.015);peaks[channel]=peak
                for i=0,29 do rect(parts,26+i*8.5,channel==1 and 30 or 60,3,6,i/30<v and 220 or 18) end
                rect(parts,26+math.floor(peak*29)*8.5,(channel==1 and 30 or 60)-5,3,2,240)
            end
        else
            for i=0,19 do local v=math.min(1,math.max(0,data[i+1] or 0));local smooth=(values[i] or v)*.25+v*.75;values[i]=smooth;local peak=math.max(smooth,(peaks[i] or 0)-.018);peaks[i]=peak
                local steps=math.floor(smooth*(preset==2 and 7 or 13));local x=26+i*13
                if preset==2 then for j=0,steps-1 do rect(parts,x,45-j*5,3,2,220);rect(parts,x,49+j*5,3,2,150) end;rect(parts,x,45-math.floor(peak*7)*5,3,2,245)
                else for j=0,steps-1 do rect(parts,x,84-j*5,3,2,210) end;rect(parts,x,84-math.floor(peak*13)*5,3,2,245) end
                rect(parts,x,90,3,1,45)
            end
        end
        for i=1,math.max(#parts,count) do skin:Bang('!SetOption','VisualCanvas','Shape'..(i+1),parts[i] or 'Rectangle 0,0,0,0 | StrokeWidth 0') end
        count=#parts;skin:Bang('!UpdateMeter','VisualCanvas');skin:Bang('!Redraw')
    end
    return self
end
