# LXGlyphDeck 0.2.0 verification

Use a new source folder on Windows x64, Windows PowerShell 5.1 in STA mode, .NET Framework 4.8 and the included build script. Python 3.11 or later is used for the isolated desktop test. Tests do not require an editor package.

```powershell
.\build.ps1
.\tests\core.ps1
.\tests\workspace.ps1
.\tests\preview.ps1
$dir = New-Item -ItemType Directory -Path (Join-Path '.qa' ([guid]::NewGuid().ToString('N')))
Copy-Item -LiteralPath 'bin/LXGlyphDeck.exe' -Destination $dir.FullName
python -B tests/gui.py (Join-Path $dir.FullName 'LXGlyphDeck.exe') --preview-only
```

The workflow checks the English first launch, language switching, read-only storage, the specimen input, size slider, comparison, help, cancellation and invalid input. The GUI test runs a private instance on a separate Windows desktop. It selects an invalid fixture and requires rejection with no trial directory. The release archive is checked against the Git revision and rebuilt separately.

The current release checks cover preview and rejection paths. Creation and launching of a real third-party editor copy were not exercised in this round. The earlier version notes in TESTING.md have their own scope. Windows alone was tested. Keep original software files and notices intact.
