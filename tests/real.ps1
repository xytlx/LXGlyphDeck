param([string]$Exe,[string]$Python='python',[string]$Zip,[switch]$Resume,[string]$Family="Consolas")
$ErrorActionPreference='Stop'
$exePath=(Resolve-Path $Exe).Path
if ($exePath -notlike '*\.qa\*') {throw 'Run a copy inside .qa only'}
[Reflection.Assembly]::LoadFrom($exePath)|Out-Null
$t=[XytlxGlyphDeck.Trial]::new((Split-Path $exePath))
if(!$Resume){$t.Create((Resolve-Path $Zip).Path,$Family,16)}
foreach($state in 'custom','restored'){
    if($state -eq 'restored'){$t.Restore()}
    $info=$t.LaunchInfo()
    $listener=[Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,0)
    $listener.Start()
    $port=$listener.LocalEndpoint.Port
    $listener.Stop()
    & $Python "$PSScriptRoot/desktop.py" $info.FileName $info.Arguments $port $state $Family
    if($LASTEXITCODE){throw "Failed $state"}
    Start-Sleep -Seconds 3
}
