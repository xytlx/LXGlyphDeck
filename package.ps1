param([Parameter(Mandatory)][string]$Destination,[switch]$DesktopOnly)
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
    if(Test-Path -LiteralPath $Destination){throw 'Choose a new output folder. Existing folders are never overwritten.'}
    if(!$DesktopOnly -and (git status --porcelain)){throw 'Commit the tested source before packaging.'}
    $exe=Get-Item bin/LXGlyphDeck.exe
    if($exe.VersionInfo.FileVersion -ne '0.2.0.0'){throw 'Build LXGlyphDeck 0.2.0 first.'}
    $dist=(New-Item -ItemType Directory -Path $Destination).FullName
    Copy-Item -LiteralPath $exe.FullName,LICENSE,'docs/QuickStart.txt' -Destination $dist
    $desktop=Join-Path $dist 'LXGlyphDeck-Windows-x64.zip'
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip=[IO.Compression.ZipFile]::Open($desktop,'Create')
    try {
        foreach($name in 'LXGlyphDeck.exe','LICENSE','QuickStart.txt'){
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,(Join-Path $dist $name),$name) | Out-Null
        }
    } finally {$zip.Dispose()}
    if(!$DesktopOnly) {
        git archive --format=zip --output="$dist/LXGlyphDeck-Source.zip" HEAD
        if($LASTEXITCODE){throw 'Cannot create source zip'}
    }
    $list=Get-ChildItem -LiteralPath $dist -File | Sort-Object Name | ForEach-Object {
        (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()+'  '+$_.Name
    }
    [IO.File]::WriteAllLines("$dist/SHA256SUMS.txt",[string[]]$list,[Text.UTF8Encoding]::new($false))
} finally {Pop-Location}
