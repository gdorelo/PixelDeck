param([string]$Resources)
Add-Type -AssemblyName System.Drawing
$line=[Drawing.Bitmap]::new(300,1)
try {
    for($x=0;$x -lt 300;$x++) {
        $distance=[math]::Abs($x-149.5)/149.5
        $alpha=[int](255*[math]::Floor([math]::Min(1,[math]::Max(0,1-$distance)*1.3)*8)/8)
        $line.SetPixel($x,0,[Drawing.Color]::FromArgb($alpha,255,255,255))
    }
    $line.Save((Join-Path $Resources 'Icons\separator.png'),[Drawing.Imaging.ImageFormat]::Png)
} finally {$line.Dispose()}
function Save-PixelGlyph([string]$name,[string[]]$rows) {
    if($rows.Count -ne 16 -or @($rows | Where-Object Length -ne 16).Count) { throw "Invalid pixel glyph: $name" }
    $palette=@{k='18252D';d='526570';g='9EADB4';w='E9F2F4';m='8EEFC2';b='568FD0';r='E56666';o='C4915A';s='775638'}
    $bitmap=[Drawing.Bitmap]::new(32,32)
    try {
        for($y=0;$y -lt 16;$y++) {for($x=0;$x -lt 16;$x++) {
            $key=[string]$rows[$y][$x];if($key -eq '.') {continue}
            $color=[Drawing.ColorTranslator]::FromHtml('#'+$palette[$key])
            for($dy=0;$dy -lt 2;$dy++) {for($dx=0;$dx -lt 2;$dx++) {$bitmap.SetPixel($x*2+$dx,$y*2+$dy,$color)}}
        }}
        $bitmap.Save((Join-Path $Resources ('Icons\'+$name+'.png')),[Drawing.Imaging.ImageFormat]::Png)
    } finally {$bitmap.Dispose()}
}
Save-PixelGlyph 'headset' @(
 '................','.....kkkkkk.....','...kkggwwggkk...','..kgwwkkkkwwgk..',
 '..kwgk....kgwk..','.kgwk......kwgk.','.kwdk......kdwk.','kkwdk......kdwkk',
 'kbgdk......kdgbk','kbggk......kggbk','kbgdk......kdgbk','.kkk........kkdk',
 '.............kdk','.........kkkkdk.','........kmwwdk..','.........kkkk...')
Save-PixelGlyph 'spotify' @(
 '................','.....wwwwww.....','...wwwwwwwwww...','..wwwwwwwwwwww..',
 '.www........www.','.ww..wwwwww..ww.','www.wwwwwwww.www','www..........www',
 'www..wwwwww..www','www.wwwwwwww.www','.ww..........ww.','.www.wwwwww.www.',
 '..wwwwwwwwwwww..','...wwwwwwwwww...','.....wwwwww.....','................')
Save-PixelGlyph 'buds' @(
 '................','...kkkk.........','..kwwwwk...kkk..','.kwggwwk..kwwwk.',
 '.kwdggwk.kwwggwk','..kwgwk..kwggdwk','...kwk...kwggwk.','...kwk....kwgk..',
 '...kwk....kwk...','...kgk....kwk...','....k.....kgk...','...........k....',
 '..kkkkkkkkkkkk..','.kggwwwwwwwwggk.','.kdggggggggggdk.','..kkkkkkkkkkkk..')
Save-PixelGlyph 'exit' @(
 '................','..kkkkkkkk......','..kwwwwwwk......','..kwsooowk......',
 '..kwsooswk......','..kwsookwk..r...','..kwsooswk..rr..','..kwsookkrrrrrr.',
 '..kwsoogkrrrrrrr','..kwsooswk..rr..','..kwsooswk..r...','..kwsooswk......',
 '..kwsooowk......','..kwwwwwwk......','..kkkkkkkk......','................')
Save-PixelGlyph 'palette' @(
 '................','.....wwwwww.....','...wwwwwwwwww...','..www..ww..www..',
 '.wwww..ww..wwww.','.wwwwwwwwwwwwww.','www..wwwwww..www','www..wwwwww..www',
 'wwwwwwwwwwwwwwww','.wwwwwwwwww..ww.','.www..wwww...ww.','..ww..wwwwwwww..',
 '...wwwwwwwwww...','.....wwwwww.....','................','................')
Save-PixelGlyph 'background' @(
 '................','..wwwwwwwwwwww..','..w..........w..','..w.ww..ww...w..',
 '..w.ww..ww...w..','..w...ww..ww.w..','..w...ww..ww.w..','..w.ww..ww...w..',
 '..w.ww..ww...w..','..w...ww..ww.w..','..w...ww..ww.w..','..w..........w..',
 '..wwwwwwwwwwww..','................','................','................')
Save-PixelGlyph 'alignment' @(
 '................','..wwwwwwwwwwww..','................','..wwwwwwww......',
 '................','..wwwwwwwwwwww..','................','..wwwwwwww......',
 '................','..wwwwwwwwwwww..','................','..wwwwwwww......',
 '................','................','................','................')
Save-PixelGlyph 'settings' @(
 '................','......wwww......','...ww.wwww.ww...','..wwwwwwwwwwww..',
 '...wwwwwwwwww...','...www....www...','.wwwww....wwwww.','.wwwww....wwwww.',
 '.wwwww....wwwww.','...www....www...','...wwwwwwwwww...', '..wwwwwwwwwwww..',
 '...ww.wwww.ww...','......wwww......','................','................')
Save-PixelGlyph 'text-size' @(
 '................','................','....ww..........','...wwww.........',
 '..ww..ww........','..ww..ww........','.ww....ww.......','.wwwwwwww..www..',
 '.ww....ww..w..w.','ww......ww...ww.','ww......ww..www.','ww......ww.w..w.',
 'ww......ww..www.','................','................','................')
Save-PixelGlyph 'arrow-left' @(
 '................','................','......ww........','.....ww.........',
 '....ww..........','...ww...........','..ww............','.wwwwwwwwwwwww..',
 '.wwwwwwwwwwwww..','..ww............','...ww...........','....ww..........',
 '.....ww.........','......ww........','................','................')
Save-PixelGlyph 'arrow-right' @(
 '................','................','........ww......','.........ww.....',
 '..........ww....','...........ww...','............ww..','..wwwwwwwwwwwww.',
 '..wwwwwwwwwwwww.','............ww..','...........ww...', '..........ww....',
 '.........ww.....','........ww......','................','................')
Save-PixelGlyph 'plus' @(
 '................','................','.......ww.......','.......ww.......',
 '.......ww.......','.......ww.......','.......ww.......','..wwwwwwwwwwww..',
 '..wwwwwwwwwwww..','.......ww.......','.......ww.......','.......ww.......',
 '.......ww.......','.......ww.......','................','................')
Save-PixelGlyph 'cover' @(
 '................','................','..wwwwwwwwwwww..','..w..........w..',
 '..w.......ww.w..','..w..w.......w..','..w.....w....w..','..w..........w..',
 '..w.......w..w..','..wwwwwwwwwwww..','.......ww.......','.......ww.......',
 '.....wwwwww.....','................','................','................')
Save-PixelGlyph 'screens-off' @(
 '................','................','..wwwwwwwwwwww..','..w..........w..',
 '..w....w.....w..','..w...w......w..','..w..w.......w..','..w.w........w..',
 '..ww.........w..','..wwwwwwwwwwww..','.......ww.......','.......ww.......',
 '.....wwwwww.....','................','................','................')
Save-PixelGlyph 'play' @(
 '................','................','....ww..........','....www.........',
 '....wwww........','....wwwww.......','....wwwwww......','....wwwwwww.....',
 '....wwwwww......','....wwwww.......','....wwww........','....www.........',
 '....ww..........','................','................','................')
Save-PixelGlyph 'stop' @(
 '................','................','................','...wwwwwwwwww...',
 '...wwwwwwwwww...','...wwwwwwwwww...','...wwwwwwwwww...','...wwwwwwwwww...',
 '...wwwwwwwwww...','...wwwwwwwwww...','...wwwwwwwwww...','...wwwwwwwwww...',
 '................','................','................','................')
