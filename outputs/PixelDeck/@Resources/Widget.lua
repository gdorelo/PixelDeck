local SKIN
local tick,statusBusy,actionBusy,lastGood,messageUntil=0,false,false,0,0
local states,widths={},{}
local options,lastStatus={},nil
local dirty=false
local suite,moduleName,lastHeight,noBackground,lastOpacity
local embedded=false
local baseHeight,feedbackShown
local colors={bright='255,255,255,255',dim='125,140,150,180',off='65,72,82,105',mint='142,239,194,255',muted='139,159,171,255',error='245,144,144,255'}
local function option(meter,key,value)
    local cacheKey=meter..':'..key;value=tostring(value)
    if (SKIN:GetMeter(meter) or SKIN:GetMeasure(meter)) and options[cacheKey]~=value then
        SKIN:Bang('!SetOption',meter,key,value);options[cacheKey]=value;dirty=true
    end
end
local function text(meter,value,color) option(meter,'Text',value);if meter=='Feedback' then option(meter,'ToolTipText',value) end;if color then option(meter,'FontColor',color) end end
local function repaint() if dirty then SKIN:Bang('!UpdateMeter','*');SKIN:Bang('!Redraw');dirty=false end end
local function visibility(id,show)
    for _,prefix in ipairs({'Tile','Icon','Label','Sub','Hit'}) do if SKIN:GetMeter(prefix..id) then SKIN:Bang(show and '!ShowMeter' or '!HideMeter',prefix..id) end end
end
local function position(id,x,y,width)
    widths[id]=width
    option('Tile'..id,'X',x);option('Tile'..id,'Y',y)
    option('Icon'..id,'X',x+width/2-16);option('Icon'..id,'Y',y+6)
    option('Label'..id,'X',x+width/2);option('Label'..id,'Y',y+32);option('Label'..id,'W',width+4)
    option('Sub'..id,'X',x+width/2);option('Sub'..id,'Y',y+47);option('Sub'..id,'W',width);option('Sub'..id,'H',28)
    option('Hit'..id,'X',x);option('Hit'..id,'Y',y);option('Hit'..id,'Shape','Rectangle 0,0,'..width..',78 | Fill Color 0,0,0,1 | StrokeWidth 0')
end
local function card(id,tint,sub,selected)
    option('Icon'..id,'ImageTint',tint);text('Sub'..id,sub,selected and colors.mint or colors.muted)
    local border=selected and '111,196,166,225' or '51,66,77,175'
    local fill=selected and '26,43,40,205' or '14,20,26,135'
    fill=fill:gsub('(%d+)$',function(a)return math.min(255,math.floor(tonumber(a)*suite.opacity()/86+.5))end)
    local width=widths[id] or 96
    option('Tile'..id,'Shape','Rectangle 0,0,'..width..',78'..(noBackground and ' | Fill Color 0,0,0,1 | StrokeWidth 0' or ' | Fill Color '..fill..' | StrokeWidth 1 | Stroke Color '..border))
    option('Tile'..id,'Shape2','Line 0,77,'..width..',77 | StrokeWidth 1 | Stroke Color 111,196,166,'..(noBackground and selected and 225 or 0))
end
local function feedback(show)
    if not baseHeight then return end
    local height=baseHeight
    option('Feedback','Y',baseHeight-2);option('Feedback','H',56)
    SKIN:Bang('!HideMeter','Feedback');option('ModuleBackground','Shape',suite.panelShape(height,noBackground))
    if height~=lastHeight then suite.write(moduleName..'Height',height);lastHeight=height end
    feedbackShown=show
end
local function rowHeight(count) return count>0 and math.ceil(count/3)*86-8 or 0 end
local function arrange(counts)
    local height
    if moduleName=='Audio' then
        for i=0,counts.out-1 do position('out'..i,12+(i%3)*102,36+math.floor(i/3)*86,96) end
        local heading=36+rowHeight(counts.out)+8
        option('InputHeading','Y',heading);option('InputMenu','Y',heading-3);option('InputMenuHit','Y',heading-2)
        local start=heading+28
        for i=0,counts.input-1 do
            local wide=counts.input<=2
            position('in'..i,wide and (12+i*153) or (12+(i%3)*102),start+math.floor(i/3)*86,wide and 147 or 96)
        end
        height=start+rowHeight(counts.input)+8
    elseif moduleName=='Services' then
        for i=0,counts.services-1 do position('svc'..i,12+(i%3)*102,36+math.floor(i/3)*86,96) end
        height=36+rowHeight(counts.services)+8
    else height=suite.heights[moduleName]
    end
    if height then
        baseHeight=height;feedback(feedbackShown and os.time()<=messageUntil)
    end
end
local function shortLabel(label,id)
    label=label:gsub('REPORTS%s+','REPORT ')
    local limit=(widths[id] or 96)>100 and 18 or 12
    if #label>limit then return label:sub(1,limit-2)..'..' end
    return label
end
local function quote(value) return "'"..tostring(value):gsub('\\','\\\\'):gsub("'","\\'"):gsub('\r','\\r'):gsub('\n','\\n').."'" end
local function messageOwner() return SKIN:GetVariable('CURRENTCONFIG')..'/'..moduleName end
function Message(value,isError)
    text('Feedback',value,isError and colors.error or colors.mint);messageUntil=os.time()+12;feedback(true)
    local scale=tonumber(SKIN:GetVariable('SuiteScaleFactor','1')) or 1
    local command='Notify('..quote(messageOwner())..','..quote(value)..','..SKIN:GetX()..','..SKIN:GetY()..','..SKIN:GetW()*scale..','..(baseHeight or SKIN:GetH())*scale..','..scale..','..(isError and 'true' or 'false')..')'
    SKIN:Bang('!CommandMeasure','Tip',command,'PixelDeck\\Tooltip')
end
function Dismiss() messageUntil=0;feedback(false);SKIN:Bang('!CommandMeasure','Tip','Dismiss('..quote(messageOwner())..')','PixelDeck\\Tooltip');repaint() end
function Initialize()
    SKIN=getfenv(1).SKIN
    local embeddedName=SELF:GetOption('EmbeddedName','')
    embedded=embeddedName~=''
    if embeddedName~='' then SKIN=dofile(SKIN:GetVariable('@')..'Embedded.lua')(SKIN,embeddedName) end
    SKIN=dofile(SKIN:GetVariable('@')..'Theme.lua').new(SKIN).skin
    suite=dofile(SKIN:GetVariable('@')..'Suite.lua');moduleName=SKIN:GetVariable('ModuleName')
    noBackground=suite.read().NoBackground==1
end
function Appearance()
    local value=suite.read().NoBackground==1
    local opacity=suite.opacity()
    if value~=noBackground or opacity~=lastOpacity then noBackground=value;lastOpacity=opacity;lastStatus=nil;ReadStatus() end
end
function Update()
    tick=tick+1
    Appearance()
    if tick%3==0 and not suite.isActive('PixelDeck') and not statusBusy then statusBusy=true;SKIN:Bang('!CommandMeasure','Status','Run') end
    if lastGood>0 and os.time()-lastGood>12 then for key,_ in pairs(states) do card(key,colors.off,'UNKNOWN',false) end;Message('Status unavailable. Right-click to refresh.',true)
    elseif os.time()>messageUntil and feedbackShown then feedback(false) end
    repaint()
end
function ReadStatus()
    statusBusy=false
    local output
    if suite.isActive('PixelDeck') then
        local file=io.open(SKIN:GetVariable('@')..'Status.cache','rb')
        if file then output=file:read('*a');file:close() end
    end
    output=output or SKIN:GetMeasure('Status'):GetStringValue()
    if output:match('^ERROR|') then Message(output:gsub('^ERROR|',''),true);repaint();return end
    local comparable=output:gsub('ready|[^\r\n]+','')
    if comparable==lastStatus then lastGood=os.time();return end
    lastStatus=comparable
    for _,prefix in ipairs({'out','in','svc'}) do local maximum=prefix=='svc' and 8 or 5;for i=0,maximum do visibility(prefix..i,false);position(prefix..i,0,0,96) end end
    local rows={};local counts={out=0,input=0,services=0}
    for line in output:gmatch('[^\r\n]+') do
        local fields={};for part in (line..'|'):gmatch('(.-)|') do fields[#fields+1]=part end;rows[#rows+1]=fields
        if fields[1]=='audio' then local kind,index=fields[2]:match('^(%a+)(%d+)$');if kind=='out' then counts.out=math.max(counts.out,tonumber(index)+1) else counts.input=math.max(counts.input,tonumber(index)+1) end
        elseif fields[1]=='service' then counts.services=counts.services+1 end
    end
    arrange(counts);states={};local received=false
    for _,fields in ipairs(rows) do
        local kind=fields[1]
        if kind=='audio' then
            local id=fields[2];local available=fields[3]=='connected';local selected=fields[4]=='selected';visibility(id,true)
            states[id]={label=fields[5],status=available and (selected and 'SELECTED' or 'READY') or 'OFFLINE',identity=fields[8]}
            text('Label'..id,shortLabel(fields[5],id),selected and colors.bright or colors.muted)
            local label=fields[5]:upper()
            local icon=label:find('ALPHA') and 'headset' or (id:sub(1,2)=='in' and 'microphone' or label:find('M34') and 'monitor' or label:find('LIBERTY') and 'buds' or 'headset')
            option('Icon'..id,'ImageName',SKIN:GetVariable('@')..'Icons\\'..icon..'.png')
            card(id,available and (selected and colors.bright or colors.dim) or colors.off,states[id].status,available and selected)
            option('Hit'..id,'ToolTipText',fields[5]..' / '..states[id].status..(id:sub(1,2)=='in' and '\nSets recording and communications input.' or '\nClick to use for sound.'))
        elseif kind=='service' then
            local id=fields[2];local running=fields[3]=='Running';local pending=fields[3]:find('Pending')~=nil;visibility(id,true)
            states[id]={label=fields[4],status=fields[3]:upper(),identity=fields[8]};text('Label'..id,shortLabel(fields[4],id),running and colors.bright or colors.muted)
            card(id,running and colors.bright or colors.off,pending and 'WORKING' or fields[3]:upper(),running)
            option('Icon'..id,'ImageName',SKIN:GetVariable('@')..'Icons\\'..fields[6]..'.png')
            option('Hit'..id,'ToolTipText',fields[4]..' / '..fields[3]..'\nDouble-click to '..(running and 'stop' or 'start')..(fields[7]=='app' and ' this app.' or '. Windows may ask for admin approval.'))
        elseif kind=='discord' then local ready=fields[2]=='READY';for _,id in ipairs({'discordmic','discordaudio','discordleave'}) do card(id,ready and colors.bright or colors.off,ready and (id=='discordleave' and 'DISCONNECT' or 'TOGGLE') or 'OFFLINE',false) end
        elseif kind=='display' then text('DisplayState',fields[2]..' SCREENS / '..fields[3],colors.muted);card('game',tonumber(fields[2])==1 and colors.bright or colors.dim,'MAIN',tonumber(fields[2])==1);card('work',tonumber(fields[2])>1 and colors.bright or colors.dim,'ALL',tonumber(fields[2])>1);card('scripts',colors.bright,'OPEN LIST',false)
        elseif kind=='ready' then received=true end
    end
    if received then lastGood=os.time() else Message('Cannot read status. Refresh or check the Rainmeter log.',true) end;repaint()
end
function Inspect(id) if actionBusy then return end;local state=states[id];if state then Message(state.label..' / '..state.status,false);repaint() end end
function Action(command)
    if actionBusy then Message('An action is already open. Finish it first.',true);repaint();return end
    if not command:match('^[a-z0-9 %-]+$') then return end
    SKIN:Bang('!CommandMeasure','Tip','Cancel()','PixelDeck\\Tooltip')
    if command=='scripts' then
        local m=SKIN:GetMeter('Hitscripts');local x,y,w,h=0,0,SKIN:GetW(),SKIN:GetH()
        if embedded then x,y=SKIN:GetContentOffset();w,h=SKIN:GetHostSize() end
        command=command..' '..(embedded and suite.dockId(SKIN:GetVariable('CURRENTCONFIG')) or 0)..' '..math.floor(x+m:GetX())..' '..math.floor(y+m:GetY())..' '..math.floor(m:GetW())..' '..math.floor(m:GetH())..' '..math.floor(w)..' '..math.floor(h)
    end
    local direction,index=command:match('^audio (out) (%d+)$')
    if not direction then direction,index=command:match('^audio (in) (%d+)$') end
    local serviceIndex=command:match('^service (%d+)$')
    local target=direction and states[direction..index] or serviceIndex and states['svc'..serviceIndex]
    if direction or serviceIndex then
        if not target or not target.identity then Message('Wait for the tiles to refresh, then retry.',true);repaint();return end
        command=command..' '..target.identity
    end
    actionBusy=true;Message('Working...',false);option('Action','Parameter',command);option('Action','Timeout',command:match('^manage ') and -1 or 120000);SKIN:Bang('!UpdateMeasure','Action');SKIN:Bang('!CommandMeasure','Action','Run');repaint()
end
function ActionComplete()
    actionBusy=false;local output=SKIN:GetMeasure('Action'):GetStringValue();local last='';for line in output:gmatch('[^\r\n]+') do last=line end
    if last~='' then Message(last:gsub('^OK|',''):gsub('^ERROR|',''),last:match('^ERROR|')~=nil) else Message('Action closed.',false) end
    if suite.isActive('PixelDeck') then SKIN:Bang('!CommandMeasure','Dashboard','PollStatus()','PixelDeck')
    elseif not statusBusy then statusBusy=true;SKIN:Bang('!CommandMeasure','Status','Run') end;repaint()
end
