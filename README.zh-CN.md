# LXGlyphDeck · VS Code 界面字体

**0.2.1**  调整了窗口颜色，保留原有文件和偏好设置。


新版首次启动显示英文。选择「简体中文」即可切换，重新打开时会尝试沿用上次的选择。

[English](README.md) · [下载 0.2.1](https://github.com/xytlx/LXGlyphDeck/releases/tag/v0.2.1) · [验证记录](docs/verification.md)

> [权利与来源](RIGHTS.md) · [下载最新版](https://github.com/xytlx/LXGlyphDeck/releases/latest)　原项目名为 CodeFont，0.1.1 版名为 XytlxGlyphDeck，自 0.1.2 起改用 LXGlyphDeck。保留原有版权署名和历史版本以便追溯。仅在您有权复制和修改该软件时继续。请勿分发修改后的副本。不确定时请取消，仅使用预览。


Windows x64 桌面小工具，在独立的 VS Code 便携副本中试用本机字体与 11–16 px 字号。菜单栏、侧栏文件名、标签、状态栏可同屏预览。助手不安装扩展，无需管理员权限或账号。

![LXGlyphDeck 主窗口](docs/preview.png)

## 首次使用

1. 解压 `LXGlyphDeck-Windows-x64.zip` 到可写的本地短路径目录，双击 `LXGlyphDeck.exe`。如果已拿到单独的 exe，也可直接双击。需要 .NET Framework 4.8，本版本未签名。单独预览无需下载编辑器。输入样文后可对照字体和字号，重置将清空样文。语言选择写在本地应用数据目录，样文不保存。
2. 只有明确取得复制和修改相关软件的权利时才可使用独立副本，且需要至少 1.5 GB 可用空间。选择字体和字号，然后点「选择 ZIP 或 Code.exe」。请使用[微软 1.151.1 Windows x64 ZIP](https://update.code.visualstudio.com/1.151.1/win32-x64-archive/stable)，可选 ZIP 本身或全新解压目录里的 Code.exe。确认后会在助手旁新建 `CF-Trial`。不会自动启动 VS Code。
3. 点「启动副本」。首次可按 Esc 跳过欢迎页，按 Ctrl+N 看空白标签。保存并关闭试用窗口后，点「应用字体」或「恢复原样」，再启动。每个目录只管理一份副本，移动时请将助手和 CF-Trial 放在一起。

**只需整体放大时，优先使用 VS Code 自带的「查看 → 外观 → 放大」。** 此操作对应 [window.zoomLevel](https://code.visualstudio.com/docs/configure/accessibility/accessibility#_persisted-zoom-level)。只改代码请搜索 `editor.fontFamily` 和 `editor.fontSize`。助手不写入日常配置，也不替你更改这些设置。

[离线新手说明](docs/QuickStart.txt) · [实测记录](docs/TESTING.md) · [MIT 许可](LICENSE)

## 适用边界

截至 2026-12-21，核对微软稳定版 1.151.1 桌面包后，未找到统一的工作台字体族和字号设置。[需求 #519](https://github.com/microsoft/vscode/issues/519) 仍开放，[#341761](https://github.com/microsoft/vscode/pull/341761) 仍为草案，不能把提案当成已发布功能。`workbench.fontAliasing` 并非字体选择器。聊天、终端和调试控制台各有自己的设置。若新版原生支持工作台字体，应优先使用新版自带设置。

- **这是非官方修改。** 只改副本的工作台 CSS。[微软的完整性检查](https://code.visualstudio.com/docs/supporting/faq#_installation-appears-to-be-corrupt-unsupported) 可能显示 Unsupported 或安装损坏警告。不会修改产品校验清单、签名、脚本、启动安全选项或掩盖警告。更新可能覆盖样式，请勿原地升级。此版本仅接受下面固定的微软构建，无法处理不匹配的版本。使用前留意微软的更新和安全公告，避免为试用旧版而处理真实项目。
- 只覆盖匹配的 VS Code 自绘文字。系统原生标题栏和菜单、文件对话框、编辑器代码、终端、部分扩展自绘页面和 Webview 不在目标内。字体回退、系统缩放和固定行高都会影响最终效果。大字可能截断。模拟图不代表真实主题或语言。助手不会安装中文语言包。
- Windows 10/11 x64 为目标环境。已验证 Windows 11 x64。其他处理器、商店版、安装版、Insiders、VSCodium、网页版、Linux 与 macOS 未适配。macOS 的数据目录位置与 Windows 不同，Linux 另有运行要求，见[微软便携模式说明](https://code.visualstudio.com/docs/setup/portable)。
- 使用[便携 data 目录](https://code.visualstudio.com/docs/setup/portable)隔离设置、扩展和临时文件。便携副本仍是普通桌面应用，有当前用户的访问权限。请勿在副本登录同步、打开敏感项目或运行不可信内容。助手不收集数据，只有用户确认下载才打开外部链接。VS Code 自身可以联网。
- 若提示停用，关闭试用窗口后重试。文件有变动时请保留旧副本，在新目录用原始 ZIP 重建。未完成的解压可能留下 `cf-` 开头的临时文件夹。不要运行残留文件。恢复功能仅还原样式，不删除用户数据。

## 可核对的实现

`src/Trial.cs` 使用明确的构建指纹。ZIP 以只读句柄做 SHA-256 比对，通过后从同一句柄解压。选择 Code.exe 时比对源目录的文件清单与内容再复制。创建时使用临时目录，验证成功后改名。默认目录为 `CF-Trial/Code`，可变数据放在其 `data` 中。启动和修改前重新核对 3,448 个程序文件。拒绝重解析点、已使用的输入、未知程序文件和现有目标。启动前还会检查数据树中的重解析点。只处理本地固定磁盘。不要在其他进程同时修改文件的环境中使用。

`src/StyleChoice.cs` 只生成固定选择器、受限字体名与整数字号。原始 CSS 字节原封不动保留在文件开头。恢复时须确认原始前缀哈希及整个附加片段与模板一致，生成同目录临时文件后原子替换。其他工具的编辑会导致停止。有意不保存任意 CSS、用户文件、浏览器配置或回滚脚本。

## 构建与测试

运行条件为 Windows x64、.NET Framework 4.8 自带 csc 和 WPF、PowerShell 7（STA）。构建与日常使用无需下载依赖。测试另用 Git、Python 3.11+ 和 Node.js 24，无第三方包。使用全新测试目录。完整测试会生成多套约 1 GB 的副本，仅在隔离环境中运行。

```powershell
./build.ps1
./tests/preview.ps1
./tests/core.ps1
# 将上述官方 ZIP 放到 .qa/VSCode.zip，另行原样解压到 .qa/original
./tests/core.ps1 -Package .qa/VSCode.zip -Original .qa/original
New-Item -ItemType Directory .qa/real, .qa/gui
Copy-Item bin/LXGlyphDeck.exe .qa/real/
Copy-Item bin/LXGlyphDeck.exe .qa/gui/
./tests/real.ps1 -Exe .qa/real/LXGlyphDeck.exe -Zip .qa/VSCode.zip -Family 微软雅黑
python tests/gui.py .qa/gui/LXGlyphDeck.exe .qa/VSCode.zip
# 在已提交、工作区干净的 Git 仓库内制作新发行目录
./package.ps1 .qa/dist
python tests/release.py .qa/dist
```

测试驱动只在私有桌面启动本项目的应用和独立副本。真实渲染测试额外启用临时本机调试端口读取 DOM 与字体，日常程序不使用此端口。源代码压缩包可以直接构建，制作源码归档则需本地 Git 提交。

## 许可与第三方

LXGlyphDeck 的原创代码、图标和说明采用 MIT 许可。系统组件 .NET Framework、WPF、Segoe MDL2 Assets 和本机字体由 Windows 提供，未打包字体文件。Microsoft Visual Studio Code 由微软单独许可，见[软件许可](https://code.visualstudio.com/license)和原包中的第三方声明。仅引用产品名称、文件路径与匹配指纹。此工具与微软没有隶属关系。请勿把试用副本连同程序分享。

## 0.1.2

新增使用权限提醒，继续识别旧版创建的试用副本，方便恢复原样。
