local context,previous,previousAlignment,meters
local keys={'FontColor','ImageTint','BarColor','SolidColor','Shape','Shape2','Shape3','Shape4','Shape5'}
local function inventory(path)
    local file=io.open(path,'rb');if not file then return end
    local text=file:read('*a'):gsub('%z','');file:close()
    for id in text:gmatch('%[([%w_]+)%]') do if SKIN:GetMeter(id) then meters[id]=true end end
end
function Initialize()
    context=dofile(SKIN:GetVariable('SKINSPATH')..'PixelDeck\\@Resources\\Theme.lua').new(SKIN)
    meters={};inventory(SKIN:GetVariable('CURRENTPATH')..SKIN:GetVariable('CURRENTFILE'))
    if SKIN:GetVariable('DeckId','')~='' then inventory(SKIN:GetVariable('@')..'Docked.inc') end
end
function Apply()
    if not next(meters) then inventory(SKIN:GetVariable('CURRENTPATH')..SKIN:GetVariable('CURRENTFILE'));if SKIN:GetVariable('DeckId','')~='' then inventory(SKIN:GetVariable('@')..'Docked.inc') end end
    local selected=context:Id(true)
    local alignment=context:SavedAlignment()
    if selected==previous and alignment==previousAlignment then return end
    SKIN:Bang('!SetVariable','SuiteThemeId',selected);SKIN:Bang('!SetVariable','SuiteAlignment',alignment)
    for id in pairs(meters) do local meter=SKIN:GetMeter(id);if meter then for _,key in ipairs(keys) do
        local value=meter:GetOption(key,'')
        if value~='' then local mapped=context:Convert(value,key,previous or 'space-moss',selected);if mapped~=value then SKIN:Bang('!SetOption',id,key,mapped) end end
    end;context:Align(id,context.skin:GetMeter(id),alignment) end end
    previous=selected;previousAlignment=alignment
    SKIN:Bang('!UpdateMeter','*');SKIN:Bang('!Redraw')
end
function Update() Apply() end
