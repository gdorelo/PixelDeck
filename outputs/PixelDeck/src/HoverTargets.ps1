function Set-HoverTargets([string]$text) {
    $targets=@{
        PopHit='PopToggle';WidgetMenuHit='WidgetMenu';OutputMenuHit='OutputMenu';InputMenuHit='InputMenu';ServicesMenuHit='ServicesMenu'
        PlayerModeHit='PlayerMode';SpotifyHit='SpotifyIcon';VisualPrevHit='VisualPrev';VisualNextHit='VisualNext';MeterPrevHit='MeterPrev';MeterPlayPauseHit='MeterPlayPause';MeterNextHit='MeterNext'
        VolumeHit='VolumeTrack';VolumePercentHit='VolumePercent';ThemePickerHit='ThemePicker';BackgroundToggleHit='BackgroundToggle'
        AlignmentPickerHit='AlignmentPicker';SettingsHit='Settings';CityPrevHit='CityPrev';CityNextHit='CityNext';CityAddHit='CityAdd'
        PagePrevHit='PagePrev';PageNextHit='PageNext';ResizeHit='ResizeGrip'
        ModeCover='ModeCoverIcon,ModeCoverLabel';ModeOff='ModeOffIcon,ModeOffLabel';Start='StartIcon,StartLabel';Auto='AutoLabel,AutoState'
        Minus='MinusLabel';Plus='PlusLabel';CoverageHit='CoverageLabel';HintHit='Hint'
    }
    return [regex]::Replace($text,'(?ms)^\[([^\]]+)\]\r?\n(.*?)(?=^\[|\z)',{param($m)
        $id=$m.Groups[1].Value;$body=$m.Groups[2].Value
        if($body -notmatch '(?m)^Meter=Shape\r?$'){return $m.Value}
        $target=$targets[$id]
        if(-not $target -and $id -match '^Hit(.+)$'){$card=$Matches[1];$target="Icon$card,Label$card,Sub$card"}
        if(-not $target -and $id.EndsWith('Hit')){$target=$targets[$id.Substring(0,$id.Length-3)]}
        if(-not $target){return $m.Value}
        $body=[regex]::Replace($body,'(?m)^Hover(?:Targets|Padding)=.*\r?\n','')
        return '['+$id+"]`n"+$body.TrimEnd()+"`nHoverTargets=$target`nHoverPadding="+$(if($id -eq 'VolumeHit'){2}elseif($id -match '^Hit' -or $id -in @('ModeCover','ModeOff')){6}else{3})+"`n`n"
    })
}
