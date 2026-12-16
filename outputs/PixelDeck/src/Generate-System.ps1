$ini=Module-Header 'System' 'SYSTEM' 328
foreach($item in @(@{Id='CPU';Type='CPU';Options='Processor=0';Divider=1},@{Id='Memory';Type='PhysicalMemory';Options='';Divider=2},@{Id='MemoryTotal';Type='PhysicalMemory';Options='Total=1';Divider=2},@{Id='Down';Type='NetIn';Options="Interface=Best`nDynamicVariables=1";Divider=1},@{Id='Up';Type='NetOut';Options="Interface=Best`nDynamicVariables=1";Divider=1})) {
    $ini+="`n[Sys$($item.Id)]`nMeasure=$($item.Type)`n$($item.Options)`nUpdateDivider=$($item.Divider)`n"
}
foreach($drive in @('C','D')){foreach($part in @('Free','Total')){$ini+="`n[Sys$drive$part]`nMeasure=FreeDiskSpace`nDrive=$($drive):`n"+$(if($part -eq 'Total'){"Total=1`n"}else{''})+"UpdateDivider=30`n"}}
$ini+=Text-Meter 'CpuLabel' 'CPU' 12 35 90 24 7 '5x5 Rounded' 'Left' 'FontColor=139,159,171,255'
$ini+=Text-Meter 'CpuValue' '--%' 312 32 184 30 9 '5x5 Rounded' 'Right'
$ini+="`n[CpuTrace]`nMeter=Shape`nX=12`nY=66`nShape=Line 0,12,300,12 | StrokeWidth 1 | Stroke Color 142,239,194,110`n"
$ini+=Text-Meter 'MemoryLabel' 'RAM' 12 87 80 24 7 '5x5 Rounded' 'Left' 'FontColor=139,159,171,255'
$ini+=Text-Meter 'MemoryValue' '-- / -- GB' 312 85 224 30 8 '5x5 Rounded' 'Right'
$ini+=Text-Meter 'MemoryPercent' '--% USED' 312 110 170 22 5 '5x5 Rounded' 'Right' 'FontColor=139,159,171,255'
$ini+=Text-Meter 'NetworkLabel' 'NETWORK' 12 140 200 22 6 '5x5 Rounded' 'Left' 'FontColor=139,159,171,255'
foreach($row in @(@{Id='Down';Label='DOWN';Y=163},@{Id='Up';Label='UP';Y=191})){
    $ini+=Text-Meter ($row.Id+'Label') $row.Label 12 $row.Y 80 24 6 '5x5 Rounded' 'Left' 'FontColor=139,159,171,255'
    $ini+=Text-Meter ($row.Id+'Value') '-- MB/s' 312 ($row.Y-2) 166 26 7 '5x5 Rounded' 'Right'
    $ini+="`n[$($row.Id)Trace]`nMeter=Shape`nX=78`nY=$($row.Y+10)`nShape=Line 0,8,76,8 | StrokeWidth 1 | Stroke Color 142,239,194,90`n"
}
$ini+=Text-Meter 'StorageLabel' 'STORAGE / FREE' 12 228 300 22 6 '5x5 Rounded' 'Left' 'FontColor=139,159,171,255'
foreach($drive in @(@{Id='C';Y=251},@{Id='D';Y=287})){
    $ini+=Text-Meter ($drive.Id+'Label') ($drive.Id+':') 12 $drive.Y 40 22 6 '5x5 Rounded' 'Left' 'FontColor=139,159,171,255'
    $ini+=Text-Meter ($drive.Id+'Value') '-- FREE' 312 ($drive.Y-1) 258 24 6 '5x5 Rounded' 'Right'
    $ini+="`n[$($drive.Id)Track]`nMeter=Shape`nX=12`nY=$($drive.Y+26)`nShape=Rectangle 0,0,300,2 | Fill Color 42,56,66,150 | StrokeWidth 0`nShape2=Rectangle 0,0,0,2 | Fill Color 142,239,194,200 | StrokeWidth 0`n"
}
$ini+="`n[SystemDetailHit]`nMeter=Shape`nX=6`nY=32`nShape=Rectangle 0,0,312,48 | Fill Color 0,0,0,1 | StrokeWidth 0`nHoverTargets=CpuLabel,CpuValue`nHoverPadding=4`nLeftMouseUpAction=[!CommandMeasure TaskManager Run]`nToolTipText=Total processor usage. Click for Task Manager. RAM is physical memory; network is active-adapter traffic, including LAN.`nMouseActionCursor=1`n`n[TaskManager]`nMeasure=Plugin`nPlugin=RunCommand`nProgram=#@#PixelDeck.exe`nParameter=task-manager`nState=Hide`nUpdateDivider=-1`n"
Save-Module 'System' $ini
