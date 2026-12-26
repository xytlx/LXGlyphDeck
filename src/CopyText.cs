using System;
using System.IO;
using System.Text;
using System.Windows;

namespace LXGlyphDeck {
    internal static class CopyText {
        static readonly string[,] Words = {
            // 0
            { "LXGlyphDeck   ·   Font preview for VS Code", "LXGlyphDeck   ·   VS Code 界面字体助手" },
            // 1
            { "Font preview for VS Code", "VS Code 界面字体助手" },
            // 2
            { "Guide", "使用说明" },
            // 3
            { "Local   ·   0.2.0", "本机处理   ·   0.2.0" },
            // 4
            { "Typeface", "界面字体" },
            // 5
            { "Reset", "重置预览" },
            // 6
            { "Aa 09", "Aa 字" },
            // 7
            { "Installed font", "本机字体" },
            // 8
            { "Interface size", "界面字号" },
            // 9
            { "Interface size in pixels", "界面字号（像素）" },
            // 10
            { "Preview", "工作台预览" },
            // 11
            { "Original", "原样" },
            // 12
            { "Selected", "所选字体" },
            // 13
            { "File    Edit    Select    View    Run", "文件    编辑    选择    查看    运行" },
            // 14
            { "Explorer", "资源管理器" },
            // 15
            { "Notes.md", "说明.md" },
            // 16
            { "// Fixed code size", "// 代码字号保持不变" },
            // 17
            { "Ln 4, Col 1     UTF-8     JavaScript", "行 4，列 1     UTF-8     JavaScript" },
            // 18
            { "Example only. Code, terminal and native menus stay the same.", "模拟预览 · 代码、终端和系统原生菜单保持原样。" },
            // 19
            { "Official ZIP ↗", "获取官方 ZIP ↗" },
            // 20
            { "To enlarge everything, use View → Appearance → Zoom In in VS Code.", "只想整体放大？在 VS Code 的「查看 → 外观」中选择「放大」，无需创建副本。" },
            // 21
            { "Restore", "恢复原样" },
            // 22
            { "Select ZIP or Code.exe", "选择 ZIP 或 Code.exe" },
            // 23
            { "Open copy", "启动副本" },
            // 24
            { "Back to preview", "返回预览" },
            // 25
            { "Choose what to change", "先决定改哪里" },
            // 26
            { "Use View → Appearance to scale the whole window. For code only, look for editor.fontFamily and editor.fontSize in settings. This tool simulates the menus, tabs, file list and status bar. Previewing needs no editor files.", "整窗放大用「查看 → 外观」，包括代码和图标。只改代码可在 VS Code 设置里搜索 editor.fontFamily 和 editor.fontSize。想单独更换菜单、标签、文件列表和状态栏的字体，再使用下面的试用副本。" },
            // 27
            { "1    Check permission and prepare", "1    准备 Windows x64 便携版" },
            // 28
            { "Only use the optional copy if you have permission to copy and modify the editor. If unsure, stay in preview. Keep LXGlyphDeck in a writable folder with 1.5 GB free. The copy feature accepts only the original Windows x64 version 1.151.1 ZIP (about 364 MB) or an unused extraction with Code.exe and no data directory. Never distribute a modified copy.", "试用副本需要复制和修改编辑器的授权。拿不准时只用预览，勿分发修改后的副本。把助手放在可写本地文件夹，预留 1.5 GB。只接受微软 Windows x64 1.151.1 的原版 ZIP（约 364 MB），或刚解压、未使用且没有 data 的 Code.exe 所在目录。" },
            // 29
            { "2    Compare and create", "2    预览并创建" },
            // 30
            { "Choose an installed font and size. Type a few letters in the sample field. Compare Original with Selected. Choosing an archive and approving the prompt creates CF-Trial next to this app and changes only the copy’s workbench style. A first launch may open a welcome page.", "选择本机字体和字号，点「原样」对比。选择文件并确认后，助手会在自身旁边新建 CF-Trial。仅更改副本的工作台样式。首次点「启动副本」可能出现欢迎页，可按 Esc 或选 Continue without Signing In。" },
            // 31
            { "3    Adjust or restore", "3    再调整或恢复" },
            // 32
            { "Save your work and close the copy before using Apply font or Restore. Open the copy again to see the result. Restoring keeps its settings and files. Move CF-Trial with LXGlyphDeck.exe. Each folder controls one copy.", "保存并关闭副本，点「应用字体」或「恢复原样」，再点「启动副本」。恢复保留副本的设置与文件。移动时请一起移动 LXGlyphDeck.exe 和 CF-Trial。每个文件夹管理一份副本。" },
            // 33
            { "An altered copy may trigger an Unsupported or integrity warning. Checks stay enabled. An update may replace the style. Avoid signing in or opening valuable projects in the copy. Missing glyphs use fallback fonts. Larger text can clip.", "非官方方式可能触发 Unsupported 或安装损坏提示。程序保留完整性检查。更新可能覆盖样式，版本不符时请另建副本。试用时避免登录同步或打开重要项目。字体缺字会回退，大字号可能截断文字。" },
            // 34
            { "Trial directory  ", "试用目录  " },
            // 35
            { "Microsoft YaHei", "微软雅黑" },
            // 36
            { "DengXian", "等线" },
            // 37
            { "SimSun", "宋体" },
            // 38
            { "SimHei", "黑体" },
            // 39
            { "KaiTi", "楷体" },
            // 40
            { "Wait until this step finishes before closing", "请等当前操作完成后再关闭" },
            // 41
            { "Original preview. Your selected font and size are retained.", "原样模拟 · 预览对比不会更改下方将应用的选择。" },
            // 42
            { "Large text can clip. Code, terminal and native menus stay the same.", "大字可能截断 · 代码、终端和系统原生菜单保持原样。" },
            // 43
            { "Download VS Code from Microsoft", "从微软下载 VS Code" },
            // 44
            { "The browser will request the Windows x64 1.151.1 ZIP (about 364 MB).\nKeep the ZIP and select it in LXGlyphDeck. It will not run automatically.\n\n", "将在浏览器下载 1.151.1 Windows x64 ZIP（约 364 MB）。\n请保留 ZIP，稍后回到 LXGlyphDeck 中选择。不会自动运行。\n\n" },
            // 45
            { "Open this address in a browser\n", "请在浏览器中打开\n" },
            // 46
            { "Cannot open a browser", "无法打开浏览器" },
            // 47
            { "Check disk space and permissions. Try a shorter local folder path. ", "请检查空间和写入权限，把助手放在路径较短的本地文件夹重试。" },
            // 48
            { "Action stopped", "操作已停止" },
            // 49
            { "Apply font", "应用字体" },
            // 50
            { "Optional trial copy", "创建独立试用副本" },
            // 51
            { "Only for a fresh VS Code 1.151.1 Windows x64 archive with permission. Your usual installation stays untouched.", "只在有权复制和修改时使用原版 VS Code 1.151.1 Windows x64 解压版。不会改动日常安装。" },
            // 52
            { "Original style restored", "副本已恢复原样" },
            // 53
            { "Open the copy or choose another font. Personal settings in the copy were kept.", "可直接启动，也可重新选择字体。副本的个人设置已保留。" },
            // 54
            { "Trial copy  ·  ", "试用副本  ·  " },
            // 55
            { "Only the copy is changed. An integrity warning can appear. Restore and restart to return to the original.", "仅副本生效。可能显示安装损坏提示，恢复原样后重启即可。" },
            // 56
            { "This font is no longer available. Choose another or restore.", "该字体已不在可选列表，请重新选择或恢复原样。" },
            // 57
            { "Please wait", "请稍候" },
            // 58
            { "Checking the trial copy…", "正在检查试用环境…" },
            // 59
            { "Launch requested", "已请求启动试用副本" },
            // 60
            { "Check the separate window. Save and close it before changing or restoring the font.", "请在独立窗口查看效果。保存并关闭副本后，可调整或恢复。" },
            // 61
            { "Choose an original version 1.151.1 ZIP or a freshly extracted Code.exe", "选择微软 1.151.1 的 ZIP 或全新解压的 Code.exe" },
            // 62
            { "VS Code archive (*.zip, Code.exe)|*.zip;Code.exe|ZIP files|*.zip|Code.exe from an extracted archive|Code.exe", "VS Code 解压版 (*.zip, Code.exe)|*.zip;Code.exe|ZIP 文件|*.zip|解压目录中的 Code.exe|Code.exe" },
            // 63
            { "Continue only if you have permission to copy and change this software. Do not distribute the changed copy. If unsure, cancel and use the preview.\n\n", "仅在您有权复制和修改该软件时继续。请勿分发修改后的副本。不确定时请取消，仅使用预览。\n\n" },
            // 64
            { "\n\nSource  ", "\n\n来源  " },
            // 65
            { "\nCreate  ", "\n新建  " },
            // 66
            { "\n\nAllow 1.5 GB of free space. Only the copy’s workbench style will change. This unsupported method can trigger an integrity warning. Updates may replace the style.\n\nClose the copy before choosing Restore. Continue?", "\n\n约需 1.5 GB 可用空间。只修改副本的工作台样式。此方式未经官方支持，会触发安装损坏或 Unsupported 提示。更新可能覆盖样式。\n\n可关闭副本后点「恢复原样」。是否继续？" },
            // 67
            { "Change font in trial copy", "更换副本字体" },
            // 68
            { "Proceed only with permission to copy and modify this software. Do not distribute the copy. If unsure, cancel and use preview only.\n\nThis applies only to ", "仅在您有权复制和修改该软件时继续。请勿分发修改后的副本。不确定时请取消，仅使用预览。\n\n仅应用到 " },
            // 69
            { "\n\nAn unofficial style can trigger an integrity warning. Close the trial copy first.", "\n\n非官方样式可能触发安装损坏提示。请先关闭试用副本。" },
            // 70
            { "Restore original style", "恢复副本原样" },
            // 71
            { "Restore the original style and keep the copy’s settings and files. Close the trial copy first.\n\n", "将恢复微软原始样式，保留副本的设置和文件。请先关闭试用副本。\n\n" },
            // 72
            { "Reopen LXGlyphDeck.\n", "请重新打开 LXGlyphDeck。\n" },
            // 73
            { "LXGlyphDeck could not start", "LXGlyphDeck 无法打开" },
            // 74
            { "Select an installed font and choose a size from 11 to 16 px.", "请从本机字体列表中选择字体，字号限 11 至 16 px。" },
            // 75
            { "Unrecognized style. Files were left unchanged. Start in a new folder with the original ZIP.", "发现未知样式，已保留当前文件。请在新文件夹用原版 ZIP 重建。" },
            // 76
            { "Use an original VS Code 1.151.1 Windows x64 ZIP or its freshly extracted Code.exe. See Guide.", "仅支持原版 VS Code 1.151.1 Windows x64 ZIP。请从「使用说明」获取，直接选 ZIP 或全新解压的 Code.exe。" },
            // 77
            { "Unexpected program files. They may have been updated or changed. Start again in a new folder with the original ZIP.", "程序文件与原版不符，可能已更新或被改动。已停止，请用原版 ZIP 在新文件夹重建。" },
            // 78
            { "Links, network paths and unusual folders cannot be used. Put the application and ZIP in regular local folders.", "路径含链接、网络位置或异常目录。请把程序和 ZIP 放在普通的本地文件夹。" },
            // 79
            { "No complete trial copy was found. Start again with LXGlyphDeck.exe in a new folder.", "找不到完整的试用副本。请将 LXGlyphDeck.exe 放在新文件夹中重建。" },
            // 80
            { "Missing portable data folder. Create a new copy from the original ZIP.", "便携数据目录缺失，已停止。请用原版 ZIP 新建副本。" },
            // 81
            { "CF-Trial already exists. It will not be overwritten. Reopen LXGlyphDeck or use a new folder.", "已有 CF-Trial 文件夹，不能覆盖。请重新打开 LXGlyphDeck，或放到新文件夹再试。" },
            // 82
            { "Allow at least 1.5 GB of free disk space.", "磁盘空间不足，请至少留出 1.5 GB。" },
            // 83
            { "Checking the version and file hashes…", "正在核对官方版本和文件指纹…" },
            // 84
            { "Extracting a separate copy. Your ZIP stays unchanged.", "正在解压独立副本，原 ZIP 保持不变…" },
            // 85
            { "Copying the freshly extracted directory…", "正在复制全新解压版…" },
            // 86
            { "Checking 3,448 files in the copy…", "正在核对副本的 3,448 个文件…" },
            // 87
            { "Save and close the trial window. Wait a few seconds and try again. You can keep your everyday editor open.", "请保存并关闭试用副本的窗口，等几秒再试。日常 VS Code 无需关闭。" },
            // 88
            { "Type a sample", "试写几个字" },
            // 89
            { "Sample text", "预览文字" },
            // 90
            { "Use only if permitted", "仅在有授权时使用" },
            // 91
            { "Interface preview", "界面预览" },
            // 92
            { "English", "英文" },
            // 93
            { "Simplified Chinese", "简体中文" },
            // 94
            { "Session only", "仅本次生效" }
        };
        static bool chinese = Load();
        static string PreferencePath {
            get {
                string home=Environment.GetEnvironmentVariable("LOCALAPPDATA");
                if(string.IsNullOrEmpty(home) || !Path.IsPathRooted(home))return null;
                return Path.Combine(home,"LXGlyphDeck","language.txt");
            }
        }
        static bool Load() {
            try {
                string path=PreferencePath;
                return File.Exists(path) && new FileInfo(path).Length<=16 &&
                    File.ReadAllText(path,Encoding.UTF8).Trim()=="zh-CN";
            } catch (Exception) { return false; }
        }
        public static bool Chinese {get {return chinese;}}
        public static string Get(int key) {return Words[key,chinese?1:0];}
        public static void Paint(Window target) {
            for(int i=0;i<Words.GetLength(0);i++)target.Resources["Phrase"+i]=Get(i);
            target.Language=System.Windows.Markup.XmlLanguage.GetLanguage(chinese?"zh-CN":"en-US");
        }
        public static bool Select(Window target,bool useChinese) {
            chinese=useChinese;
            Paint(target);
            try {
                string path=PreferencePath;
                if(String.IsNullOrEmpty(path))return false;
                var folder=Directory.CreateDirectory(Path.GetDirectoryName(path));
                if((folder.Attributes & FileAttributes.ReparsePoint)!=0)return false;
                if(File.Exists(path) && ((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0
                    || new FileInfo(path).Length>16))return false;
                File.WriteAllText(path,chinese?"zh-CN":"en",new UTF8Encoding(false));
                return true;
            } catch(Exception) { return false; }
        }
    }
}
