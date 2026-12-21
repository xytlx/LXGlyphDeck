param([Parameter(Mandatory)][string]$Destination,[switch]$DesktopOnly)
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
    if(Test-Path -LiteralPath $Destination){throw 'Choose a new output folder. Existing folders are never overwritten.'}
    if(!$DesktopOnly -and (git status --porcelain)){throw 'Commit the tested source before packaging.'}
    $exe=Get-Item bin/XytlxGlyphDeck.exe
    if($exe.VersionInfo.FileVersion -ne '0.1.1.0'){throw 'Build XytlxGlyphDeck 0.1.1 first.'}
    $dist=(New-Item -ItemType Directory -Path $Destination).FullName
    Copy-Item -LiteralPath $exe.FullName,LICENSE,'docs/使用说明.txt' -Destination $dist
    $desktop=Join-Path $dist 'XytlxGlyphDeck-Windows-x64.zip'
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip=[IO.Compression.ZipFile]::Open($desktop,'Create')
    try {
        foreach($name in 'XytlxGlyphDeck.exe','LICENSE','使用说明.txt'){
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,(Join-Path $dist $name),$name) | Out-Null
        }
    } finally {$zip.Dispose()}
    if(!$DesktopOnly) {
        git archive --format=zip --output="$dist/XytlxGlyphDeck-Source.zip" HEAD
        if($LASTEXITCODE){throw 'Cannot create source zip'}
    }
    $list=Get-ChildItem -LiteralPath $dist -File | Sort-Object Name | ForEach-Object {
        (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()+'  '+$_.Name
    }
    [IO.File]::WriteAllLines("$dist/SHA256SUMS.txt",[string[]]$list,[Text.UTF8Encoding]::new($false))
} finally {Pop-Location}
