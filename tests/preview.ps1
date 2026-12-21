param([string]$Exe = "$PSScriptRoot/../bin/XytlxGlyphDeck.exe")
$ErrorActionPreference='Stop'
if (!(Test-Path $Exe)){throw 'FAIL: no desktop window'}
[IO.Directory]::CreateDirectory((Join-Path $PSScriptRoot "../.qa")) | Out-Null
Add-Type -AssemblyName PresentationFramework
$asm=[Reflection.Assembly]::LoadFrom((Resolve-Path $Exe))
if(!$asm.GetType('XytlxGlyphDeck.Studio')){throw 'FAIL: preview window missing'}
$studio=[XytlxGlyphDeck.Studio]::new()
$win=$studio.Window
function Invoke-Action($key) {
    $win.FindName($key).RaiseEvent([Windows.RoutedEventArgs]::new([Windows.Controls.Button]::ClickEvent))
}
function Save-View($name,$width,$height){
    $v=$win.Content
    $v.Measure([Windows.Size]::new($width,$height))
    $v.Arrange([Windows.Rect]::new(0,0,$width,$height))
    $v.UpdateLayout()
    $bmp=[Windows.Media.Imaging.RenderTargetBitmap]::new($width,$height,96,96,[Windows.Media.PixelFormats]::Pbgra32)
    $bmp.Render($v)
    $enc=[Windows.Media.Imaging.PngBitmapEncoder]::new()
    $enc.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bmp))
    $out=[IO.File]::Create((Join-Path $PSScriptRoot "../.qa/$name.png"))
    try {$enc.Save($out)} finally {$out.Dispose()}
}
Save-View 'preview' 1040 665
if($win.FindName('Typeface').Items.Count -lt 4){throw "FAIL: missing local fonts"}
if(!$win.FindName('Apply').IsEnabled){throw 'FAIL: create unavailable'}
if ($win.FindName('Typeface').SelectedItem -notin $win.FindName('Typeface').Items) {throw 'FAIL: no initial font'}
$win.FindName('Typeface').SelectedItem='Consolas'
$win.FindName('SizeDial').Value=16
Save-View 'narrow' 850 565
foreach($key in 'MenuSample','SideSample','TabSample','StatusSample'){
    $part=$win.FindName($key)
    if($part -is [Windows.Controls.Panel]){$part=$part.Children[0]}
    if($part -is [Windows.Controls.Border]){$part=$part.Child}
    if($part.FontSize -ne 16 -or $part.FontFamily.Source -ne 'Consolas'){throw "FAIL: $key"}
}
if($win.FindName('CodeSample').FontSize -ne 14){throw 'FAIL: code changed'}
Invoke-Action 'DefaultView'
if($win.FindName('TabSample').Children[0].Child.FontSize -ne 13){throw 'FAIL: compare'}
Invoke-Action 'CustomView'
if($win.FindName('TabSample').Children[0].Child.FontSize -ne 16){throw 'FAIL: return'}
Invoke-Action 'HelpButton'
Save-View 'help' 920 625
if(!$win.FindName('HelpLayer').IsVisible -and $win.FindName('HelpLayer').Visibility -ne 'Visible'){throw 'FAIL: help'}
Write-Output "PASS: WPF preview, comparison, code exclusion and offline guide"
