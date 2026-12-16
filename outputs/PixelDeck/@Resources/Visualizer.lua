-- Dedicated 20Hz analyzer. Its hidden skin owns one AudioLevel parent. Frames
-- go to the visible widget's canvas, never to an independent desktop overlay.
local preset,owner,controller,heartbeat=1,nil,nil,os.time()
function Configure(p,target,measure)
    if measure~='Module' and measure~='NowPlaying_Module' then return end
    preset=tonumber(p) or 1;owner=target;controller=measure;heartbeat=os.time()
end
function Update()
    if os.time()-heartbeat>2 then SKIN:Bang('!DeactivateConfig',[[PixelDeck\Visualizer]]);return end
    if not owner then return end
    local values={};for i=0,19 do values[#values+1]=string.format('%.5f',SKIN:GetMeasure('Band'..i):GetValue()) end
    values[#values+1]=string.format('%.5f',SKIN:GetMeasure('Left'):GetValue());values[#values+1]=string.format('%.5f',SKIN:GetMeasure('Right'):GetValue())
    SKIN:Bang('!CommandMeasure',controller,'VisualFrame('..preset..','..table.concat(values,',')..')',owner)
end
