local SKIN
local pending,serial,shown=nil,0,false
local deferredHover
local function hide()
    if shown then SKIN:Bang('!CommandMeasure','FX','Surface(0)') else SKIN:Bang('!Hide') end
    SKIN:Bang('!SetVariable','TipVisible',0);shown=false
end
function Initialize()
    local raw=getfenv(1).SKIN
    SKIN=dofile(raw:GetVariable('@')..'Theme.lua').new(raw).skin
    hide()
end
function Cancel(force)
    deferredHover=nil
    if not force and pending and pending.kind=='notice' then return end
    serial=serial+1;pending=nil
    hide()
end
function Leave(owner,id)
    if deferredHover and deferredHover[1]==owner and deferredHover[2]==id then deferredHover=nil end
    if pending and pending.kind~='notice' and pending.owner==owner and pending.id==id then Cancel() end
end
function Enter(owner,id,text,x,y,scale)
    if pending and pending.kind=='notice' then deferredHover={owner,id,text,x,y,scale};return end
    if pending and pending.owner==owner and pending.id==id then return end
    Cancel()
    SKIN:Bang('!SetVariable','TipScaleFactor',tonumber(scale) or 1);SKIN:Bang('!CommandMeasure','Scale','Apply()')
    if text=='' then return end
    pending={owner=owner,id=id,text=text,x=x,y=y,started=os.clock(),ticks=0,prepared=false}
end
function Notify(owner,text,x,y,width,height,scale,isError)
    Cancel(true)
    if text=='' then return end
    scale=tonumber(scale) or 1
    SKIN:Bang('!SetVariable','TipScaleFactor',scale);SKIN:Bang('!CommandMeasure','Scale','Apply()')
    pending={kind='notice',owner=owner,id='notice',text=text,rect={x,y,width,height},scale=scale,isError=isError,started=os.clock(),ticks=0,prepared=false,seconds=isError and 8 or 3}
end
function Dismiss(owner) if pending and pending.kind=='notice' and pending.owner==owner then Cancel(true) end end
local function noticePosition(width,height)
    local r=pending.rect;local scale=pending.scale;local w,h=width*scale,height*scale
    local left=tonumber(SKIN:GetVariable('WORKAREAX')) or 0;local top=tonumber(SKIN:GetVariable('WORKAREAY')) or 0
    local right=left+(tonumber(SKIN:GetVariable('WORKAREAWIDTH')) or 1920);local bottom=top+(tonumber(SKIN:GetVariable('WORKAREAHEIGHT')) or 1080)
    for i=1,16 do local suffix='@'..i;local x=tonumber(SKIN:GetVariable('SCREENAREAX'..suffix));local y=tonumber(SKIN:GetVariable('SCREENAREAY'..suffix));local sw=tonumber(SKIN:GetVariable('SCREENAREAWIDTH'..suffix));local sh=tonumber(SKIN:GetVariable('SCREENAREAHEIGHT'..suffix))
        if not x or not y or not sw or not sh then break end
        if r[1]+r[3]/2>=x and r[1]+r[3]/2<x+sw and r[2]+r[4]/2>=y and r[2]+r[4]/2<y+sh then
            left=tonumber(SKIN:GetVariable('WORKAREAX'..suffix)) or x;top=tonumber(SKIN:GetVariable('WORKAREAY'..suffix)) or y
            right=left+(tonumber(SKIN:GetVariable('WORKAREAWIDTH'..suffix)) or sw);bottom=top+(tonumber(SKIN:GetVariable('WORKAREAHEIGHT'..suffix)) or sh);break
        end
    end
    local x=r[1]+r[3]+16*scale;if x+w>right then x=r[1]-w-16*scale end
    return math.floor(math.max(left,math.min(x,right-w))),math.floor(math.max(top,math.min(r[2]+(r[4]-h)/2,bottom-h)))
end
local function wrap(text)
    local lines={}
    text=text:gsub('\r',''):gsub('#CRLF#','\n')
    for paragraph in (text..'\n'):gmatch('(.-)\n') do
        local line=''
        for word in paragraph:gmatch('%S+') do
            local chunks,chars={},{}
            for char in word:gmatch('.[\128-\191]*') do
                chars[#chars+1]=char
                if #chars==36 then chunks[#chunks+1]=table.concat(chars);chars={} end
            end
            if #chars>0 then chunks[#chunks+1]=table.concat(chars) end
            for _,chunk in ipairs(chunks) do
                local width=#(line:gsub('[\128-\191]',''))+#(chunk:gsub('[\128-\191]',''))+1
                if #line>0 and width>36 then lines[#lines+1]=line;line='' end
                line=line=='' and chunk or line..' '..chunk
            end
        end
        if line~='' then lines[#lines+1]=line end
    end
    if #lines==0 then lines[1]=' ' end
    while #lines>8 do table.remove(lines) end
    return lines
end
function ShowPending(request)
    if not pending or request~=serial or shown then return end
    if not pending.prepared then
        pending.lines=wrap(pending.text)
        for row=1,8 do
            local id=row==1 and 'Text' or 'Text'..row
            SKIN:Bang('!SetOption',id,'Text',pending.lines[row] or '')
            SKIN:Bang('!SetOption',id,'FontColor',pending.isError and '245,144,144,255' or pending.kind=='notice' and '142,239,194,255' or '235,243,249,255')
            SKIN:Bang('!SetOption',id,'Y',pending.lines[row] and (-3+13*(row-1)) or 0)
            SKIN:Bang(pending.lines[row] and '!ShowMeter' or '!HideMeter',id)
            SKIN:Bang('!UpdateMeter',id)
        end
        pending.prepared=true;return
    end
    local width,height=0,0
    for row=1,#pending.lines do
        local text=SKIN:GetMeter(row==1 and 'Text' or 'Text'..row)
        width=math.max(width,text:GetW()+12);height=math.max(height,text:GetY()+text:GetH())
    end
    width,height=math.ceil(width),math.ceil(height)
    SKIN:Bang('!SetOption','Panel','Shape','Rectangle 1,1,'..(width-2)..','..(height-2)..' | Fill Color 12,18,24,220 | StrokeWidth 1 | Stroke Color 142,239,194,185')
    SKIN:Bang('!UpdateMeter','*');SKIN:Bang('!Redraw')
    local x,y=pending.x,pending.y;if pending.kind=='notice' then x,y=noticePosition(width,height) end
    SKIN:Bang('!Move',x,y);SKIN:Bang('!CommandMeasure','FX','Surface(1)')
    SKIN:Bang('!SetVariable','TipVisible',1);SKIN:Bang('!SetVariable','TipSerial',serial)
    shown=true
end
function Update()
    if not pending then return end
    pending.ticks=pending.ticks+1
    local now=os.clock()
    if pending.kind=='notice' and ((now>=0 and pending.started>=0 and now-pending.started>=pending.seconds) or pending.ticks>=pending.seconds*20) then
        local nextHover=deferredHover;Cancel(true);if nextHover then Enter(unpack(nextHover)) end;return
    end
    if shown then return end
    -- Rainmeter's Windows CRT clock is elapsed wall time. Its long-uptime
    -- fallback waits at least 21 native 50ms ticks rather than showing early.
    if pending.kind=='notice' or (now>=0 and pending.started>=0 and now-pending.started>=1) or
       ((now<0 or pending.started<0) and pending.ticks>=21) then ShowPending(serial) end
end
