local skin,active,height,last,mode
local samples={}
local savedStamp
local fileName=os.getenv('LOCALAPPDATA')..'/PixelDeck/Whisper.status'
local function opt(id,key,value) skin:Bang('!SetOption',id,key,value) end
local function layout(h)
    height=h;last=nil
    opt('RecordTint','Y',h-50)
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
    if action=='open' then
        if not savedStamp then return end
        action='open '..savedStamp
    end
    opt('WhisperCommand','Parameter','whisper '..action)
    skin:Bang('!UpdateMeasure','WhisperCommand');skin:Bang('!CommandMeasure','WhisperCommand','Run')
end
local names={Ready='READY',Dictating='DICTATING',['Recording call']='CALL REC',Transcribing='TRANSCRIBING'}
function Update()
    if not active then return 0 end
    local f=io.open(fileName,'rb');local line=''
    if f then line=f:read(128) or '';f:close() end
    local stamp,status,t,mic,out,result,filename=line:match('^(%d+)|([%a ]+)|(%d+)|(%d+)|(%d+)|?(%a*)|?([%d%-]*)$')
    if not names[status] or math.abs(os.time()-tonumber(stamp))>9 then status='Offline';t=0 end
    local recording=status=='Dictating' or status=='Recording call'
    local signature=status..(result or '')..(filename or '')
    if not recording and last==signature then return 0 end
    last=signature;mode=status;t=tonumber(t)
    local messages={saved='SAVED',copied='COPIED',retry='COPY FAILED',empty='NO SPEECH',unsaved='NOT SAVED',missing='FILE MISSING'}
    local message=status=='Ready' and messages[result]
    local hasFile=message and filename~=''
    savedStamp=hasFile and filename or nil
    local canCopy=message and result~='empty'
    local row=math.floor(height/2-8)
    for _,id in ipairs({'CopyTint','OpenTint'}) do
        skin:Bang((id=='CopyTint' and canCopy or hasFile) and '!ShowMeter' or '!HideMeter',id)
        opt(id,'Y',row-2)
    end
    for _,id in ipairs({'Reveal','RevealHit','Copy','CopyHit'}) do
        local show=canCopy and (hasFile or id~='RevealHit')
        skin:Bang(show and '!ShowMeter' or '!HideMeter',id)
        opt(id,'Y',id:find('Hit') and row-2 or row)
    end
    for _,id in ipairs({'OpenVoice','OpenVoiceHit'}) do
        skin:Bang(hasFile and '!ShowMeter' or '!HideMeter',id)
        opt(id,'Y',id:find('Hit') and row-2 or row)
    end
    opt('Reveal','Text',hasFile and 'Dictations / .txt' or 'Copy before closing')
    opt('Copy','Text',result=='copied' and 'DONE' or 'COPY')
    opt('RecordStatus','Text',message or status=='Ready' and 'WHISPER READY' or names[status] or 'OFFLINE')
    local savedTime=hasFile and filename:match('^%d+%-(%d%d%d%d%d%d)%-')
    if savedTime then opt('Reveal','Text','Dictations / '..savedTime:sub(1,2)..':'..savedTime:sub(3,4)) end
    opt('RecordTime','Text',savedTime and 'VOICE' or string.format('%02d:%02d',math.floor(t/60),t%60))
    opt('Shortcut','Y',math.floor(height/2-8))
    skin:Bang(status=='Ready' and not canCopy and '!ShowMeter' or '!HideMeter','Shortcut')
    local ink=recording and '248,116,121,255' or status=='Ready' and '142,239,194,255' or '139,159,171,180'
    for i,size in ipairs({5,11,17,9,5}) do
        opt('SignalDot',i==1 and 'Shape' or 'Shape'..i,'Rectangle '..((i-1)*5)..','..math.floor((17-size)/2)..',3,'..size..' | Fill Color '..ink..' | StrokeWidth 0')
    end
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
        if canCopy or status=='Ready' and i>=9 and i<=29 then color='139,159,171,0' end
        opt('Sample'..i,'Y',math.floor((height+6-size)/2))
        opt('Sample'..i,'Shape','Rectangle 0,0,5,'..size..' | Fill Color '..color..' | StrokeWidth 0')
    end
    skin:Bang('!UpdateMeter','*');skin:Bang('!Redraw')
    return 0
end
