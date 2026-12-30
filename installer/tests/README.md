# 更新检查兼容性检查

`UpdatePresentationChecks.cs` 使用相同的 x86 UI 引用，参数为安装器 EXE、预览输出目录。验证中英文的 MarkerPatch-only、installer-only、两者更新、无更新、失败和部分失败六种状态，以及旧安装记录的中性显示；覆盖三组工作区。只在生成预览图时创建透明窗口，不执行安装或打开网页。

`AdaptiveLayoutChecks.cs` 使用 x86 csc，引用 System、System.Core、System.Drawing、System.Windows.Forms。参数为安装器 EXE。使用透明预览窗口验证 9 组逻辑工作区、中英文、紧凑卡片、常见小屏无滚动条、极小窗口滚动兜底、固定操作按钮及窄屏弹窗；不修改 Windows 分辨率、缩放或游戏文件。逻辑工作区覆盖 1080P 100%／125%／150%／200%，1366×768、1280×720、1024×768、800×600 以及更小空间，预留任务栏。

`DialogLayoutChecks.cs` 引用相同程序集，参数为安装器 EXE、预览图片输出目录。覆盖 1920×1040、1280×680、800×560、640×440 逻辑工作区下的中英文详细设置两页、最后参数、关闭并重开、详情链接、日志、更新及浏览器备用窗口，共 328 项。使用 PreviewOnly 并取消对话框，不执行真实游戏安装或保存设置。系统原生确认/错误提示没有通过真实安装逐个触发。

使用 .NET Framework 的 x86 csc 编译 UpdateCompatibilityCheck.cs。运行：

    UpdateCompatibilityCheck.exe <installer.exe> releases-fixture.json <expected embedded release>

已分发基线使用 expected release 2026.11.2；上个发布版使用 2026.11.2.1；当前新版使用 2026.11.3。分别启动进程，避免同名程序集的加载上下文混淆。每份 EXE 检查新版本识别、新旧日志合并、草稿/预发布过滤、无重复通知以及无二进制下载方法，共 7 项。JSON 为模拟发布记录，不会创建或下载这些发布。2026.11.1 历史 EXE 尚无此更新检查器。


2026.11.3.1 已移除安装前强制功能页与倒计时。主页面简短说明预设和兼容性，详细设置按需打开。原首装审阅检查对应历史版，保存在 v2026.11.3 源码中。

MenuLocalizationChecks.cs 使用 x86 C# 编译器。参数：<候选安装器.exe> <runtime-fixes/build/menu_abi_tests.exe> <E:/DS2-Severed-Patch/work/下新的测试目录> <旧 C2 SeveredPC.asi>。验证配置跨语言传入实际 x86 AddEpisode，以及旧 C2 的升级、卸载和原始备份恢复。52 项，不操作真实游戏。

候选 2 的 MenuLocalizationChecks.cs 增加第 5 个参数：旧菜单候选 1 的 ASI 路径；共 55 项。原生 base_label_tests.cpp 验证目录精确匹配、重排、只改标题、原调用及异常指针／边界，共 20 项。

存档名称候选：MenuLocalizationChecks.cs 共 66 项，参数依次为候选 EXE、原生 menu_abi_tests.exe、新的项目 work 测试目录、旧 C2 ASI、菜单候选 1 ASI、菜单候选 2 ASI。HeadlessUiChecks.cs 的 10 项不显示窗口，适合用户正使用游戏时运行。
# 语言归档与升级恢复

`ArchiveSafetyChecks.cs` 使用 x86 csc。参数为候选安装器 EXE 和 `E:/DS2-Severed-Patch/work/` 下的新测试目录。测试用合成归档验证语言表、DAT2/3 冲突、原始备份、只装 MarkerPatch，以及文件校验失败后对升级和设置变更的回滚。
