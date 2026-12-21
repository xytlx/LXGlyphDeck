param([string]$Exe = "$PSScriptRoot/../bin/XytlxGlyphDeck.exe",
      [string]$Package, [string]$Original)
$ErrorActionPreference='Stop'
$base=Join-Path $PSScriptRoot "../.qa/t$([guid]::NewGuid().ToString('N').Substring(0,6))"
New-Item -ItemType Directory -Path $base | Out-Null
function Confirm-Result($ok,$label) {
    if(!$ok){throw "FAIL: $label"}
    Write-Output "PASS: $label"
}
function Confirm-Stop([scriptblock]$op,$label) {
    try { & $op | Out-Null } catch {
        if ($_.Exception.GetBaseException() -is [IO.InvalidDataException]) {
            Write-Output "PASS: $label"
            return
        }
        throw
    }
    throw "FAIL: $label"
}
Confirm-Result (Test-Path $Exe) "standalone program"
[Reflection.Assembly]::LoadFrom((Resolve-Path $Exe)) | Out-Null
$trial=[XytlxGlyphDeck.Trial]::new($base)
Confirm-Result (!$trial.Exists) 'no implicit trial'
$bad=Join-Path $base 'other.zip'
Set-Content $bad 'wrong'
Confirm-Stop {$trial.Create($bad,'Arial',14)} 'reject unverified archive'
Confirm-Stop {$trial.Create($bad,'Segoe UI";} @import url(x);',14)} 'reject style injection'
Confirm-Stop {$trial.Create($bad,'Arial',99)} 'reject invalid size'
Confirm-Result (!(Test-Path $trial.Home)) 'no destination on rejection'
Confirm-Stop {$trial.LaunchInfo()} 'cannot launch a missing trial'
if(!$Package){return}
$pkg=(Resolve-Path $Package).Path
$hash=(Get-FileHash $pkg).Hash
$css='5333c1dd67/resources/app/out/vs/workbench/workbench.desktop.main.css'
$pristine='984c6b6005baed957f0e588a76c3f6e3eee9c98cf8460e021bf6342755ea5ef6'
# Hold a file across the directory rename, as an external file indexer can.
Add-Type -TypeDefinition @"
using System;
using System.IO;
using System.Threading;
public static class TransientReader {
    public static volatile bool Observed;
    public static void Start(string staging) {
        var file=File.OpenRead(Path.Combine(staging,"Code","Code.exe"));
        var worker=new Thread(delegate(){
            using(file) {
                for(int i=0;i<1200;i++){
                    if(File.Exists(Path.Combine(staging,"CodeFont.local"))){
                        Thread.Sleep(750);
                        Observed=true;
                        return;
                    }
                    Thread.Sleep(100);
                }
            }
        });
        worker.IsBackground=true;
        worker.Start();
    }
}
"@
$trial.Progress=[Action[string]]{param($note)
    $stage=Get-ChildItem -LiteralPath $base -Directory -Filter 'cf-??????????' | Select-Object -First 1
    if($stage){[TransientReader]::Start($stage.FullName)}
}
$trial.Create($pkg,'Consolas',16)
$trial.Progress=[Action[string]]{param($note)}
Confirm-Result ([TransientReader]::Observed) 'survive a brief file lock before final rename'
$file=Join-Path $trial.Editor $css
$dat=Join-Path $trial.Editor 'data'
Confirm-Result ((Test-Path "$dat/tmp") -and (Test-Path "$dat/extensions") -and (Test-Path "$dat/user-data")) 'portable data'
Confirm-Result ($trial.Read().Family -eq 'Consolas' -and $trial.Read().Pixels -eq 16) 'read back applied style'
Confirm-Result ((Get-FileHash $file).Hash -ne $pristine) 'workbench changed'
Confirm-Result ($hash -eq (Get-FileHash $pkg).Hash) 'archive unchanged'
Confirm-Stop {$trial.Create($pkg,'Arial',14)} 'refuse existing destination'
Confirm-Stop {$trial.Apply('x"{}',14)} 'invalid name on valid trial'
Confirm-Stop {$trial.Apply('Arial',10)} 'invalid size on valid trial'
$launch=$trial.LaunchInfo()
Confirm-Result ($launch.FileName -eq (Join-Path $trial.Editor 'Code.exe') -and $launch.Arguments.Contains($dat) -and !$launch.UseShellExecute) 'only isolated executable'
Set-Content "$dat/user-data/note" 'keep'
$trial.Apply('微软雅黑',15)
Confirm-Result ($trial.Read().Family -eq '微软雅黑' -and $trial.Read().Pixels -eq 15) 'reapply unicode'
$target=Join-Path $base 'outside'
New-Item -ItemType Directory $target | Out-Null
$junction=Join-Path $dat 'link'
New-Item -ItemType Junction -Path $junction -Target $target | Out-Null
Confirm-Stop {$trial.LaunchInfo()} 'reject redirected portable data'
[IO.Directory]::Delete($junction)
$trial.Restore()
Confirm-Result ((Get-FileHash $file).Hash -eq $pristine -and $null -eq $trial.Read()) 'restore exact bytes'
Confirm-Result ((Get-Content "$dat/user-data/note") -eq 'keep') 'preserve trial data'
$trial.Apply('Consolas',16)
$before=(Get-FileHash $file).Hash
Set-Content (Join-Path $trial.Editor 'unrelated') 'x'
Confirm-Stop {$trial.Restore()} 'unexpected program file'
Remove-Item -LiteralPath (Join-Path $trial.Editor 'unrelated')
$prod=Join-Path $trial.Editor '5333c1dd67/resources/app/product.json'
$bytes=[IO.File]::ReadAllBytes($prod)
Add-Content $prod ' '
Confirm-Stop {$trial.LaunchInfo()} 'reject changed product'
Confirm-Stop {$trial.Apply('Arial',12)} 'reject changed build'
[IO.File]::WriteAllBytes($prod,$bytes)
Confirm-Result ((Get-FileHash $file).Hash -eq $before) 'no write on version mismatch'
Add-Content $file 'body{}'
Confirm-Stop {$trial.Restore()} 'preserve third party edits'
if ($Original) {
    $root=(Resolve-Path $Original).Path
    $inputExe=Join-Path $root 'Code.exe'
    $other=[XytlxGlyphDeck.Trial]::new((New-Item -ItemType Directory "$base/第二份").FullName)
    Confirm-Stop {$other.Create((Join-Path $trial.Editor 'Code.exe'),'Arial',14)} 'reject used portable'
    $other.Create($inputExe,'Arial',14)
    Confirm-Result ($other.Read().Family -eq 'Arial' -and (Get-FileHash "$root/$css").Hash -eq $pristine) 'clean extracted source stays clean'
    $other.Restore()
    Confirm-Result ((Get-FileHash (Join-Path $other.Editor $css)).Hash -eq $pristine) 'restore extracted copy'
}
