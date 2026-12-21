local skin,active,height,last,mode
local samples={}
local fileName=os.getenv('LOCALAPPDATA')..'/PixelDeck/Whisper.status'
local function opt(id,key,value) skin:Bang('!SetOption',id,key,value) end
local function layout(h)
    height=h;last=nil
    for _,id in ipairs({'Dictate','Call','File','History'}) do
        opt(id,'Y',h-49);opt(id..'Hit','Y',h-52)
    end
    Update()
end
function Initialize()
    local raw=getfenv(1).SKIN
    local embedded=SELF:GetOption('EmbeddedName','')
    active=embedded==''
    if not active then raw=dofile(raw:GetVariable('@')..'Embedded.lua')(raw,embedded) end
    skin=dofile(raw:GetVariable('@')..'Theme.lua').new(raw).skin
    StartHeight,ResizeWidget,height,HeightDone=dofile(raw:GetVariable('@')..'WidgetHeight.lua')(skin,'Whisper',layout)
    layout(height)
end
function Active(value)
    if tonumber(value)==1 and not active then
        active=true
        local suite=dofile(skin:GetVariable('@')..'Suite.lua')
        ResizeWidget(suite.height('Whisper',suite.read()),-1)
    end
    active=tonumber(value)==1
end
function Action(action)
    if action~='history' and mode~='Ready' then
        if (action=='dictate' and mode=='Dictating') or (action=='call' and mode=='Recording call') then action='stop'
        else return end
    end
    opt('WhisperCommand','Parameter','whisper '..action)
    skin:Bang('!UpdateMeasure','WhisperCommand');skin:Bang('!CommandMeasure','WhisperCommand','Run')
end
local names={Ready='READY',Dictating='DICTATING',['Recording call']='CALL REC',Transcribing='TRANSCRIBING'}
function Update()
    if not active then return 0 end
    local f=io.open(fileName,'rb');local line=''
    if f then line=f:read(128) or '';f:close() end
    local stamp,status,t,mic,out=line:match('^(%d+)|([%a ]+)|(%d+)|(%d+)|(%d+)$')
    if not names[status] or math.abs(os.time()-tonumber(stamp))>9 then status='Offline';t=0 end
    local recording=status=='Dictating' or status=='Recording call'
    if not recording and last==status then return 0 end
    last=status;mode=status;t=tonumber(t)
    opt('RecordStatus','Text',status=='Ready' and 'WHISPER READY' or names[status] or 'OFFLINE')
    opt('RecordTime','Text',string.format('%02d:%02d',math.floor(t/60),t%60))
    opt('Shortcut','Y',math.floor(height/2-8))
    skin:Bang(status=='Ready' and '!ShowMeter' or '!HideMeter','Shortcut')
    opt('SignalDot','Shape','Rectangle 0,0,7,7 | Fill Color '..(recording and '248,116,121,255' or status=='Ready' and '142,239,194,255' or '139,159,171,180')..' | StrokeWidth 0')
    opt('Dictate','Text',status=='Dictating' and 'STOP' or 'DICTATE')
    opt('Call','Text',status=='Recording call' and 'STOP' or 'CALL')
    for _,id in ipairs({'Dictate','Call','File'}) do
        local stop=(id=='Dictate' and status=='Dictating') or (id=='Call' and status=='Recording call')
        opt(id,'FontColor',stop and '248,116,121,255' or status~='Ready' and '139,159,171,130' or id=='Dictate' and '142,239,194,255' or '235,243,249,255')
    end
    if recording then
        samples[#samples+1]=math.min(1,math.sqrt(math.max(tonumber(mic),tonumber(out))/4000))
        if #samples>37 then table.remove(samples,1) end
    else samples={} end
    for i=1,37 do
        local v=samples[#samples-37+i] or 0
        local size=math.floor(v*(height-126)/2)*2+2
        local color=v>0 and '142,239,194,245' or '139,159,171,120'
        if status=='Ready' and i>=9 and i<=29 then color='139,159,171,0' end
        opt('Sample'..i,'Y',math.floor((height+6-size)/2))
        opt('Sample'..i,'Shape','Rectangle 0,0,5,'..size..' | Fill Color '..color..' | StrokeWidth 0')
    end
    skin:Bang('!UpdateMeter','*');skin:Bang('!Redraw')
    return 0
end
