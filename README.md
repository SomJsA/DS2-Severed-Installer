# DS2 Severed Installer

[最新发布 / Latest release](https://github.com/SomJsA/DS2-Severed-Installer/releases/latest)

死亡空间贴吧汉化组移植&汉化。支持 Steam / EA，安装器界面支持简体中文 / English。

随包使用官方 MarkerPatch 3.3.1。「自定义」可导入兼容发布格式的 MarkerPatch ZIP 或恢复随包版。识别到贴吧汉化 β0.1、β0.11 时可直接尝试升级。遇到旧安装的加载器冲突时，可确认备份后覆盖。

2026.11.26.22 已修复高缩放和低分辨率下安装按钮被裁掉的问题。空间足够时保留大图，高缩放或小屏时自动切为小图标或文字卡片，再按比例缩放；常见小屏无须滚动，极小窗口保留滚动兜底，安装按钮保持可见。布局工作区检查覆盖 1080P 150%／200%、1280×720、1024×768、800×600 等空间，详见本版验收范围。

- 可分别选择简体中文汉化、Severed DLC、MarkerPatch。安装顺序为 MarkerPatch → 原始英文 DLC → 所选汉化。只装英文 DLC 时保留本体语言设置。
- 标题使用 MStiffHei，剧情使用 Swei Shear Sans CJK SC Regular。移除 22 处短操作提示的内部空格，覆盖「确定、返回、确认、继续、取消、选择、启动」等提示。
- 保留原 DLC 核心 `SeveredPC.asi`，随包更新至官方 MarkerPatch 3.3.1。能量节点、存档显示和矿区初始化继续使用独立 ASI。
- 在受支持的英文和汉化 DLC 数据中修正聚能枪站立蓄力动作。中国玩家社区在 Steam 实测确认了蓄力姿势和远处命中。
- DLC 存档按章节显示名称和图片，覆盖主菜单与局内全息保存页。中文随汉化启用，英文为 `Severed, chapter 1 / chapter 2`。只改显示，不转换或写入存档。
- 矿区修正针对已复现的“操作一个面板后死亡读档，三个面板全锁”。仅修正指定共用初始化对象，仍需分别完成三个面板，不能重复操作同一面板刷进度。
- 保留既有设置、节点偏好、原始备份与存档。安装记录 schema 15 支持独立插件的校验、迁移、回滚和卸载；未知或已修改文件会保留并提示。
- 更新检查区分安装器与 MarkerPatch，显示简短摘要，可打开发布页查看完整日志。安装完成后，在“新游戏”中选择 Severed 进入 DLC。

继续使用原 **Severed.marker**，本版不重发完整 DLC 数据包。程序包、纯源码和许可证分别提供；本次新增源码及配套纯源码包不含游戏 DAT、汉化资源、私有字体、美术素材、存档或编译依赖。历史上游文档和研究工具仍保留，预编译 PE 工具已从当前源码分支移除。

能量节点修正仍依赖 `EnableHackerDLC`，会开放本体黑客装备，不自动开启 Ignition 房间。MarkerPatch 选项位置、默认值和依赖保持；字幕默认 1.0 倍。存档图片资源由安装器管理的 `DS2DAT3.DAT` 提供。

DLC 存档需要 DLC 及运行组件；停用、卸载或回到原版后，请重新启用 DLC 再读取这些存档。请用新版安装器执行升级或更改安装，保留原始备份和自定义配置。

新版加强与 DS2PC2ARM 的配合，并为 Severed 的其他语言本地化做准备。[2026.12.30.31 验收范围](installer/VALIDATION-2026.12.30.31.md) · [DS2PC2ARM](https://github.com/SomJsA/DeadSpace2-PC2ARM64)

聚能枪等局内验证见 [2026.11.26.25 验收范围](installer/VALIDATION-2026.11.26.25.md)。

### 如何获得 [Severed.marker](https://mega.nz/file/syYigRDJ#jcF6C03qP9rzYCMkRP278FNWK2PnV4S6rJQRIX6WKVM)

1. 从 [MEGA 下载](https://mega.nz/file/syYigRDJ#jcF6C03qP9rzYCMkRP278FNWK2PnV4S6rJQRIX6WKVM) 或 [Google Drive 下载](https://drive.google.com/file/d/1kuxPOIrQsqK_J31SL2PbiRbvNpCRCndL/view?usp=sharing) 获取 `Severed.marker`，也可以复用之前安装时的文件。
2. 保持文件名为 `Severed.marker`，将它放在 `DS2SeveredOneClick.exe` 旁边，或在安装器中选择它。
3. 安装后打开 Dead Space 2 的“新游戏”，选择 Severed。

## English

The installer bundles MarkerPatch 3.3.1. Use **Custom** on its card to import a release-format ZIP or restore the bundled build. Recognized Tieba β0.1 and β0.11 installations can be upgraded in place. Update notices show a short summary and link to the full release notes.

A bilingual installer for Steam and EA with optional Simplified Chinese localization, original English Severed DLC, and MarkerPatch. An English DLC installation leaves the base-game language settings in place. Reuse the existing `Severed.marker`.

The latest version improves compatibility with DS2PC2ARM and lays the groundwork for more Severed localizations. [Validation for 2026.12.30.31](installer/VALIDATION-2026.12.30.31.md) · [DS2PC2ARM](https://github.com/SomJsA/DeadSpace2-PC2ARM64)

### How to get `Severed.marker`

1. Download [`Severed.marker` from MEGA](https://mega.nz/file/syYigRDJ#jcF6C03qP9rzYCMkRP278FNWK2PnV4S6rJQRIX6WKVM) or [Google Drive](https://drive.google.com/file/d/1kuxPOIrQsqK_J31SL2PbiRbvNpCRCndL/view?usp=sharing), or reuse the file from an earlier install.
2. Keep the filename `Severed.marker` and place it next to `DS2SeveredOneClick.exe`, or select it in the installer's DLC package field.
3. After installing, open **New Game** in Dead Space 2 and select **Severed**.

2026.11.26.22 adapts large artwork to icon or text cards and scales proportionally within smaller work areas. Ordinary smaller desktops need no main-window scrollbars; extreme sizes retain a scroll fallback. It retains the accepted title/dialogue fonts, spacing and punctuation, removes internal spaces from 21 short action labels, and extends 24 existing subtitle windows without moving later subtitle starts or audio cue times. The original DLC core and official MarkerPatch remain separate. Power Node, save display and mining-camp initialization each have their own optional runtime plugin; known combined Extras installations are migrated.

DLC saves receive chapter-specific titles and previews in the menu and native in-game list. Only display buffers change; saves, chapter metadata, difficulty, time and progress remain unchanged. The mining fix corrects only the exact shared initializer responsible for the reproduced post-death/reload panel lock, preserving the three distinct puzzle steps.

Settings, Power Node preferences and original backups are preserved. Ownership schema 15 covers plugin checks, migration, rollback and uninstall. Updates open the release webpage. The Power Node fix retains its `EnableHackerDLC` dependency and does not unlock Ignition rooms. Broader platform/gameplay combinations remain outside the targeted acceptance scope.

Source excludes game data, private fonts/art, saved games and compiled dependencies. See [build instructions](installer/BUILDING.md) and [independent plugin sources](plugins/README.md).

## 致谢 / Credits

当前版本基石：[Wemino/MarkerPatch](https://github.com/Wemino/MarkerPatch)、[Tubzbuster/DS2SeveredPC](https://github.com/Tubzbuster/DS2SeveredPC)。

simgroup 异版简单修复和整合：SomJs。超级校对：lxyun_2（腹黑小喵）、MisakaCharlotte（是的呀啊）。提供部分 Token：天雷本雷。AI 参与 / AI participated.

[交流群 339639634](https://qm.qq.com/q/AsZY1d8WxG) · [死亡空间贴吧](https://tieba.baidu.com/f?kw=%E6%AD%BB%E4%BA%A1%E7%A9%BA%E9%97%B4&fr=personalize_page)

## Related Android and iOS port

This installer is intended for use with your own official Dead Space 2 PC copy. The mobile port and its Android/iOS launch instructions are maintained in [DeadSpace2-PC2ARM64](https://github.com/SomJsA/DeadSpace2-PC2ARM64).
