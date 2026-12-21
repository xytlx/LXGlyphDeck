$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
    $fx="$env:WINDIR/Microsoft.NET/Framework64/v4.0.30319"
    New-Item -ItemType Directory bin -Force | Out-Null
    $flags=@('/nologo','/target:winexe','/platform:x64','/optimize+','/codepage:65001','/warnaserror+','/out:bin/XytlxGlyphDeck.exe',
      '/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll',
      "/r:$fx/WPF/WindowsBase.dll","/r:$fx/WPF/PresentationCore.dll","/r:$fx/WPF/PresentationFramework.dll",'/r:System.Xaml.dll')
    if(Test-Path src/Studio.xaml){ $flags+='/resource:src/Studio.xaml,Studio.xaml' }
    if(Test-Path src/Icon.ps1){ & ./src/Icon.ps1; $flags+='/win32icon:bin/xytlxglyphdeck.ico' }
    & "$fx/csc.exe" @flags (Get-ChildItem src/*.cs).FullName
    if ($LASTEXITCODE -ne 0) {throw "Build failed"}
    Get-Item bin/XytlxGlyphDeck.exe | Select-Object Name,Length
} finally {Pop-Location}
