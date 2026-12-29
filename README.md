# LXGlyphDeck

**0.2.1**  Updated window colors. Your files and saved preferences keep their existing format.


Preview editor workbench fonts in a Windows desktop app.

[**Download LXGlyphDeck.exe**](https://github.com/xytlx/LXGlyphDeck/releases/latest/download/LXGlyphDeck.exe) · [All downloads](https://github.com/xytlx/LXGlyphDeck/releases/latest) · [Chinese guide](README.zh-CN.md)

![The LXGlyphDeck workspace using demonstration data](docs/preview.png)

## Getting started

Use the Windows x64 executable or extract the full ZIP to a new folder before starting. This release is unsigned. The interface starts in English. Switch to Simplified Chinese in the app. If local preference storage is unavailable, the switch works for the current session.

1. Launch **LXGlyphDeck.exe** on Windows x64 with .NET Framework 4.8. For a complete folder with notices and the guide, extract [the Windows ZIP](https://github.com/xytlx/LXGlyphDeck/releases/latest/download/LXGlyphDeck-Windows-x64.zip). Previewing requires no editor, account or administrator access.
2. Pick an installed font and a size between 11 and 16 px. Type a sample and compare **Original** with **Selected**. This is an approximation. The code sample stays fixed. **Reset** clears the sample.
3. For whole-window zoom, use **View → Appearance** in VS Code. For the code font, search settings for `editor.fontFamily` and `editor.fontSize`.
4. An optional trial uses only a separate original VS Code 1.151.1 Windows x64 archive or fresh extraction. **Use it only if authorized to copy and modify the software.** When in doubt, remain in preview. Read the [license terms](https://code.visualstudio.com/license) first.

A trial needs 1.5 GB of free space in a writable local directory. It changes the workbench style in a separate copy only. The copy can show an integrity warning. Close it before restoring. Keep CF-Trial beside the executable. Do not share modified software or use a trial for sensitive work. The trial retains its own settings.

The preview stores only a language preference under LocalAppData. The official ZIP button opens a Microsoft URL on confirmation. Windows, system fonts and the editor are not included. This project is independent of Microsoft.

## Verification and support

The latest release provides the downloadable files and SHA256SUMS.txt. Keep the old version and export important data before upgrading. Check the new copy before retiring the previous one. For bug reports, include a small synthetic example and the app version. Never post private files or credentials.

[Build and test](docs/verification.md) · [Release notes](CHANGELOG.md) · [Rights and credits](RIGHTS.md) · [MIT license](LICENSE)
