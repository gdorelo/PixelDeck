-- Visible content bounds, separate from comfortable invisible click targets.
return function(skin)
    local fonts=dofile(skin:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\TextInk.lua')
    local focus={}
    local function resolved(meter)
        local text=meter:GetOption('Text','')
        text=text:gsub('%%(%d+)',function(index)
            local key='MeasureName'..(index=='1' and '' or index)
            local name=meter:GetOption(key,'');local prefix=skin:GetVariable('ModuleName','')..'_'
            if name:sub(1,#prefix)==prefix then name=name:sub(#prefix+1) end
            local measure=skin:GetMeasure(name)
            return measure and measure:GetStringValue() or ''
        end)
        return skin:ReplaceVariables(text)
    end
    local function textBounds(meter)
        local font=fonts[meter:GetOption('FontFace','')] or fonts['5x5 Rounded']
        local size=(tonumber(meter:GetOption('FontSize','7')) or 7)*4/3
        local left,top,right,bottom,advance=nil,nil,nil,nil,0
        for char in resolved(meter):gmatch('.[\128-\191]*') do
            local bytes={char:byte(1,-1)};local code=bytes[1]
            if #bytes==2 then code=(bytes[1]-192)*64+bytes[2]-128
            elseif #bytes==3 then code=(bytes[1]-224)*4096+(bytes[2]-128)*64+bytes[3]-128 end
            local glyph=font[code] or font[63]
            if glyph[4]>0 and glyph[5]>0 then
                left=math.min(left or math.huge,advance+glyph[2]);top=math.min(top or math.huge,glyph[3])
                right=math.max(right or 0,advance+glyph[2]+glyph[4]);bottom=math.max(bottom or 0,glyph[3]+glyph[5])
            end
            advance=advance+glyph[1]
        end
        if not left then return nil end
        local x,y=meter:GetX(),meter:GetY();local width=meter:GetW()
        local align=meter:GetOption('StringAlign','Left')
        if align:match('^Center') then x=x+(width-advance*size)/2 elseif align:match('^Right') then x=x+width-advance*size end
        return x+left*size,y+top*size,(right-left)*size,(bottom-top)*size
    end
    function focus:Bounds(id)
        local hit=skin:GetMeter(id);if not hit then return 1,1,0,0 end
        if hit:GetOption('HoverBox','')~='' then local x,y,w,h=hit:GetOption('HoverBox'):match('([%-%d%.]+),([%-%d%.]+),([%-%d%.]+),([%-%d%.]+)');if x then return tonumber(x),tonumber(y),tonumber(w),tonumber(h) end end
        local targets=hit:GetOption('HoverTargets','')
        local left,top,right,bottom
        for target in targets:gmatch('[%w_]+') do
            local meter=skin:GetMeter(target)
            if meter and meter:GetOption('Hidden','0')~='1' then
                local x,y,w,h
                if meter:GetOption('Meter')=='String' then x,y,w,h=textBounds(meter)
                else x,y,w,h=meter:GetX(),meter:GetY(),meter:GetW(),meter:GetH() end
                if x and w>0 and h>0 then
                    left=math.min(left or math.huge,x);top=math.min(top or math.huge,y)
                    right=math.max(right or 0,x+w);bottom=math.max(bottom or 0,y+h)
                end
            end
        end
        if not left then return 1,1,math.max(0,hit:GetW()-2),math.max(0,hit:GetH()-2) end
        local pad=tonumber(hit:GetOption('HoverPadding','3')) or 3
        local x,y=math.floor(left-hit:GetX()-pad),math.floor(top-hit:GetY()-pad)
        return x,y,math.ceil(right-left+pad*2),math.ceil(bottom-top+pad*2)
    end
    return focus
end
