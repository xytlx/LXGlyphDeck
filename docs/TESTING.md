> 以下为 0.1.0 版的历史记录，保留当时的项目名、文件名与测试范围。新版请参阅[使用说明](../README.md)和[权利说明](../RIGHTS.md)。

# CodeFont 0.1.0 验收记录

2026-12-21，Windows 11 专业版 x64 10.0.22631，.NET Framework 4.8.1（Release 533320），PowerShell 7.6.3，Node.js 24.22.3。使用独立测试目录、临时 Windows 桌面和便携用户数据，不接管日常桌面、浏览器或 VS Code。全部为本机自动化实测和界面走查，没有真人试用。

最终 CodeFont.exe 的 SHA-256 为 `f2668d5563f94ac876df00551754960845fb7373d349165cd0033dbe2e0660f3`。桌面 ZIP 解压后完成界面和核心测试。

## 目标版本与核验方法

- [微软稳定版接口](https://update.code.visualstudio.com/api/update/win32-x64-archive/stable/latest) 在验收时返回 1.151.1，提交为 `5333c1dd678257d8b3d71cbd683e0923ad2d3d0d`。固定下载地址的响应头也给出相同 SHA-256。接口会随时间更新。
- [原始 ZIP](https://update.code.visualstudio.com/1.151.1/win32-x64-archive/stable) 为 364,487,471 字节，SHA-256 为 `4e6ab3d7468ea9c0aeb743c81a38af44031605be9e410f62d6f830ed5e46d75a`。解压后的 Code.exe 由 Microsoft Corporation 签署，Get-AuthenticodeSignature 返回 Valid。这是测试时查验，不代表 CodeFont 自身签名。
- 用此包核对了工作台设置注册、样式文件、产品元数据及 3,448 个程序文件。工作台的字体设置提案见 [#519](https://github.com/microsoft/vscode/issues/519) 和 [#341761](https://github.com/microsoft/vscode/pull/341761)。官方的[窗口缩放](https://code.visualstudio.com/docs/configure/accessibility/accessibility#_persisted-zoom-level)会改变整个工作台大小。
- 程序树的计算方法为相对路径统一为正斜杠，按序号排序，逐行拼接路径、制表符、小写 SHA-256、LF，对 UTF-8 字节再取 SHA-256。原版结果为 `bfa13295dbf44c55ed0e5a81c4fddfdaac7e66f03ecc354354c157cbd98443b6`。只在受管副本忽略 data，并单独验证工作台 CSS 的原始前缀和完整追加段。

## 真实渲染

在私有桌面启动下载包的试用副本，只打开临时 Sample/demo.txt，未登录、未授予工作区信任。用仅测试时开启的本机临时调试端口读取元素计算样式，并用 Chromium 平台字体接口检查实际字形字体。未向文档插入样式或修改 DOM。使用本机安装的微软雅黑与 Consolas 分别测量。下表为图标修正后的微软雅黑实测，真实工作台为英语。

| 观测位置 | 应用后 | 关闭、恢复并重启后 |
| --- | --- | --- |
| 菜单栏 File | Microsoft YaHei 16 px | Segoe UI 13 px |
| 资源管理器 demo.txt | Microsoft YaHei 16 px | Segoe UI 13 px |
| 文件标签 demo.txt | Microsoft YaHei 16 px | Segoe UI 13 px |
| 状态栏 Restricted Mode | 首选微软雅黑 16 px | 系统字体栈 12 px |
| 编辑器 CodeFont sample | Consolas 14 px | Consolas 14 px |
| 菜单栏更多图标 | codicon | codicon |

状态栏只检查计算样式，其余三个文字区域和代码还核对了实际字形。早期 Consolas 16 px 试验也命中四个区域。修改后真实出现 “Your Code installation appears to be corrupt” 警告，恢复后未再观察到该提示。[微软 FAQ](https://code.visualstudio.com/docs/supporting/faq#_installation-appears-to-be-corrupt-unsupported) 说明了原因。没有绕过检查。CSS 恢复为 2,446,050 字节，SHA-256 为 `984c6b6005baed957f0e588a76c3f6e3eee9c98cf8460e021bf6342755ea5ef6`。

## 复测范围

- `tests/preview.ps1` 对真实 WPF 控件做选择、改字号、原样对比和帮助切换。渲染 1040×665、850×565、920×625 内容区，核对菜单、侧栏、标签和状态栏同步，编辑器示例固定 14 px。小窗口可纵向滚动。[主界面截图](preview.png)
- `tests/core.ps1` 在最终解压版上通过 28 项断言。使用真实 ZIP 和独立解压目录，检查错误包、字体名与字号边界、拒绝覆盖、便携目录、二次应用、恢复、保留数据、拒绝已用目录、版本变动、额外程序文件、未知 CSS、链接及短时文件占用。样本的模拟改动只在自动生成的临时副本内进行。
- `tests/gui.py` 从桌面 ZIP 解压目录启动独立 EXE，用 Windows UI Automation 操作说明、返回、取消、误选 ZIP、重新选择、展开字体列表、重置预览、15 px 创建与启动。副本打开时恢复被阻止，关闭测试窗口后恢复成功。另验证了中文路径。
- `tests/real.ps1` 使用 `tests/desktop.py` 和 `tests/measure.cjs` 检验上表。真实渲染测量之后仅补充处理 Windows 目录改名和退出中进程的竞争情况，最终 EXE 的真实启动与恢复另以 GUI 测试复验。
- `tests/release.py` 核对应用归档与独立文件一致、源文件与 Git 提交一致、路径安全、文件集合、SHA-256 和不含微软程序。复测命令见 [README](../README.md)。

## 发现和限制

首次帮助页存在 WPF 属性错误，已修正。大字号的溢出按钮曾显示方框，已排除图标类并验证 codicon。增加对便携数据树中嵌套链接的拦截。并发测试时观察到 Windows 文件占用使目录改名失败，使用持有读句柄的测试复现并验证有限重试。另一次同时退出测试进程时启动检查报空引用，单独重试未复现，已防护空模块信息，尚不能确定当时的根因。测试中快速退出 VS Code 时，微软 AgentHost 记录了已释放对象的诊断消息，未阻止进程退出与样式恢复。

未验证 Windows 10、其他架构和版本、中文语言包、全部本机字体、读屏器、实体键盘全流程、多屏缩放、真实更新或长时间运行。未进行代码签名、外部发布或远程 CI。下载按钮的目标通过 HTTP 头和本地下载核对，未接管日常浏览器点击下载。
