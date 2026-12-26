param([string]$Exe = "$PSScriptRoot/../bin/LXGlyphDeck.exe",[string]$Screens)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationFramework
$original = $env:LOCALAPPDATA
$private = (New-Item -ItemType Directory -Path (Join-Path $PSScriptRoot ('../.qa/prefs-'+[guid]::NewGuid().ToString('N'))) -Force).FullName
$env:LOCALAPPDATA=$private
function Require-View($Condition,[string]$Name){
    if(!$Condition){throw "Failed $Name"}
    Write-Output "PASS $Name"
}
function Select-Control([string]$Id){
    $c=$win.FindName($Id)
    if(!$c){throw "Missing $Id"}
    $c.RaiseEvent([Windows.RoutedEventArgs]::new([Windows.Controls.Button]::ClickEvent))
}
function Measure-Window([string]$Name,[int]$Width=1140,[int]$Height=710){
    $v=$win.Content
    $v.Measure([Windows.Size]::new($Width,$Height))
    $v.Arrange([Windows.Rect]::new(0,0,$Width,$Height))
    $v.UpdateLayout()
    foreach($id in 'English','Chinese','HelpButton','Apply','Reset','CustomView','DefaultView','SizeDial','Typeface','TryText'){
        $el=$win.FindName($id)
        $point=$el.TranslatePoint([Windows.Point]::new(0,0),$v)
        if ($point.X -lt 0 -or $point.X+$el.ActualWidth -gt $Width+1 -or $el.ActualWidth -lt 20){throw "Check width $Name $id"}
    }
    if($Screens -and $Name -in @('en','zh','action')){
        $bitmap=[Windows.Media.Imaging.RenderTargetBitmap]::new($Width,$Height,96,96,[Windows.Media.PixelFormats]::Pbgra32)
        $bitmap.Render($v)
        $enc=[Windows.Media.Imaging.PngBitmapEncoder]::new()
        $enc.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
        $out=[IO.File]::Create((Join-Path $Screens "LXGlyphDeck-$Name.png"))
        try {$enc.Save($out)} finally {$out.Dispose()}
    }
}
try {
    [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $Exe).Path)|Out-Null
    $win=[LXGlyphDeck.Studio]::new().Window
    Require-View ($win.Title -match 'Font preview') 'English first'
    Require-View ($win.FindName('Apply').Content -match 'ZIP') 'separate opt-in'
    Measure-Window 'en'
    $win.FindName('Typeface').SelectedItem='Consolas'
    $win.FindName('SizeDial').Value=16
    $win.FindName('TryText').Text='Abc 012'
    Require-View ($win.FindName('Specimen').Text -eq 'Abc 012') 'own sample text'
    Require-View ($win.FindName('MenuSample').FontSize -eq 16 -and $win.FindName('CodeSample').FontSize -eq 14) 'preview only'
    Measure-Window 'action'
    Select-Control 'DefaultView'
    Require-View ($win.FindName('MenuSample').FontSize -eq 13) 'default comparison'
    Select-Control 'Chinese'
    Require-View ($win.Title -match '界面字体' -and $win.FindName('MenuSample').Text -match '文件') 'Chinese labels'
    Require-View ($win.FindName('MenuSample').FontSize -eq 13 -and $win.FindName('TryText').Text -eq 'Abc 012') 'compare view and draft retained'
    Select-Control 'CustomView'
    Require-View ($win.FindName('MenuSample').FontSize -eq 16 -and $win.FindName('Typeface').SelectedItem -eq 'Consolas') 'choice retained'
    $win.FindName('TryText').Text='字形 Aa'
    Measure-Window 'zh'
    Measure-Window 'compact' 830 530
    Select-Control 'HelpButton'
    Require-View ($win.FindName('Back').Content -match '返回' -and $win.FindName('HelpLayer').Visibility -eq 'Visible') 'offline help'
    Select-Control 'Back'
    Select-Control 'Reset'
    Require-View ($win.FindName('TryText').Text -eq '' -and $win.FindName('SizeDial').Value -eq 14) 'reset preview'
    $win.Close()
    $win=[LXGlyphDeck.Studio]::new().Window
    Require-View ($win.Title -match '界面字体') 'retained Chinese'
    Select-Control 'English'
    Require-View ($win.FindName('MenuSample').Text -match 'File') 'return to English'
    Measure-Window 'compact-English' 830 530
    $win.Close()
    $prefs=Get-ChildItem -LiteralPath $private -File -Recurse
    Require-View (@($prefs).Count -eq 1 -and (Get-Content -LiteralPath $prefs.FullName -Raw).Trim() -eq 'en') 'only language stored'
    $env:LOCALAPPDATA=Join-Path $prefs.FullName 'invalid'
    $win=[LXGlyphDeck.Studio]::new().Window
    Select-Control 'Chinese'
    Require-View ($win.Title -match '界面字体') 'read-only storage fallback'
    $win.Close()
} finally {$env:LOCALAPPDATA=$original}
