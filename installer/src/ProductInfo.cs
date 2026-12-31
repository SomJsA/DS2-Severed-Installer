using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static class ProductInfo
{
    public const string ReleaseVersion = "2027.0.1";
    public static string GroupTitle { get { return L.T("死亡空间贴吧汉化组移植&汉化"); } }
    public static string Contact { get { return L.T("交流群339639634 && 死亡空间贴吧"); } }
    public const string GroupUrl = "https://qm.qq.com/q/AsZY1d8WxG";
    public const string TiebaUrl = "https://tieba.baidu.com/f?kw=%E6%AD%BB%E4%BA%A1%E7%A9%BA%E9%97%B4&fr=personalize_page";
    public const string MarkerRepository = "https://github.com/Wemino/MarkerPatch";
    public const string DlcRepository = "https://github.com/Tubzbuster/DS2SeveredPC";
    public const string OwnRepository = "https://github.com/SomJsA/DS2-Severed-Installer";
    public const string OwnReleasesPage = OwnRepository + "/releases";
    public static string CurrentCredits
    {
        get { return L.T("当前版本基石：")+"Wemino/MarkerPatch、Tubzbuster/DS2SeveredPC\r\n"+
            L.T("simgroup异版简单修复和整合：")+"SomJs\r\n"+
            L.T("超级校对：")+"lxyun_2（腹黑小喵）、MisakaCharlotte（是的呀啊）\r\n"+
            L.T("提供部分Token：")+"天雷本雷"; }
    }
    public static string LegacyCredits
    {
        get { return L.T("汉化总负责：")+"lxyun_2（腹黑小喵）\r\n"+
            L.T("汉化技术负责：")+"Erwin Qins\r\n"+
            L.T("翻译、校对、游戏测试：")+"特洛克·洛克莱斯\r\n"+
            L.T("翻译、校对：")+"attprtt、MisakaCharlotte（是的呀啊）、零之境、上白石泽雨\r\n"+
            L.T("校对：")+"SomJs"; }
    }
    private static string Credits { get { return CurrentCredits+"\r\n\r\n"+L.T("历史版本人员名单")+"\r\n"+LegacyCredits; } }
    private static string Heading { get { return GroupTitle+"\r\n"+Contact+"\r\n"+L.T("版本：")+ReleaseVersion; } }
    private static string Links { get { return L.T("项目引用")+"\r\n"+MarkerRepository+"\r\n"+DlcRepository+"\r\n\r\n"+L.T("本项目源码（不含游戏数据）")+"\r\n"+OwnRepository; } }
    public static string StartupNotice
    {
        get { return Heading+"\r\n\r\n"+L.T("使用提示")+"\r\n"+
            L.T("本程序未签名，包含游戏插件，可能被安全软件提示风险。如检测到具体威胁，请先停止运行并核对来源。")+
            "\r\n\r\n"+SupportNotice+"\r\n\r\n"+Credits+"\r\n\r\n"+Links; }
    }
    public static string SupportNotice { get { return L.T("遇到问题可提交诊断报告。需要降级时，先用当前安装器卸载并确认还原，再使用旧版。语言适配可携带原版语言数据或语言包联系发布者。") + "\r\n" + OwnReleasesPage; } }
    public static string Details { get { return Heading+"\r\n\r\n"+SupportNotice+"\r\n\r\n"+Credits+"\r\n\r\n"+Links+"\r\n\r\n"+SaveCompatibility; } }
    public static Image LoadImage(string name)
    {
        using(Stream stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        {
            if(stream==null)throw new InvalidDataException("Missing UI image: "+name);
            using(Image image=Image.FromStream(stream))return new Bitmap(image);
        }
    }
    public static Icon LoadIcon()
    {
        using(Stream stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("DS2_APP_ICON"))
        {
            if(stream==null)throw new InvalidDataException("Missing legacy application icon.");
            using(var icon=new Icon(stream))return (Icon)icon.Clone();
        }
    }
    public static string VersionHistory
    {
        get { return "2026.11.1 — " + L.T("Playable：Severed 已可游玩。") + "\r\n" +
            "2026.11.2 — " + L.T("新增能量节点购买修正与提示优化。") + "\r\n" +
            "2026.11.2.1 — " + L.T("完善更新提示与安装流程。") + "\r\n" +
            "2026.11.3 — " + L.T("新增安装前 MarkerPatch 功能确认与推荐勾选。") + "\r\n" +
            "2026.11.3.1 — " + L.T("功能提示移至主页面，按需打开详细设置。") + "\r\n" +
            "2026.11.3.2 — " + L.T("测试候选：DLC 菜单名称与说明汉化，游戏内显示待验证。") + "\r\n" +
            "2026.11.3.3 — " + L.T("测试候选：章节选择中的本体名称改为“死亡空间2本体”。") + "\r\n" +
            "2026.11.3.4 — " + L.T("存档名称测试候选：只在确认 DLC 条目时改显示；图标尚未替换。") + "\r\n" +
            "2026.11.3.5 — " + L.T("存档图标测试候选：新增两章原始图片与 DLC 存档兼容性提示，实机待验证。") + "\r\n" +
            "2026.11.3.7 — " + L.T("存档显示候选：修正读档列表的 DLC 章节名称与两章图片。") + "\r\n" +
            "2026.11.3.8 — " + L.T("改进网页打开兼容性，打不开时可复制发布页地址。") + "\r\n" +
            "2026.11.3.9 — " + L.T("能量节点与 DLC 存档修复改为独立 ASI，原有选项与汉化方式不变。") + "\r\n" +
            "2026.11.11.20 — " + L.T("延长现有字幕窗口；不移动后续字幕和音频起点。") + "\r\n" +
            "2026.11.4.17 — " + L.T("人名中点和常用句读标点左侧增加少量留白，保持现有中文与英数字距。") + "\r\n" +
            "2026.11.4.16 — " + L.T("收紧中文字间空格，恢复英文数字的源字体步进和左右留白；保留标题与剧情字体分工。") + "\r\n" +
            "2026.11.4.15 — " + L.T("修正标题与剧情共用字体：菜单使用 MStiffHei，剧情字幕使用 Swei Regular；中文额外字距为零。") + "\r\n" +
            "2026.11.3.13 — " + L.T("调整标点和英文数字间距，中文字距较上一候选收紧。") + "\r\n" +
            "2026.11.3.12 — " + L.T("安装 MarkerPatch 或 DLC 前检查必需的 x86 运行库；保留安装诊断报告。") + "\r\n" +
            "2026.11.26.22 — " + L.T("适配低分辨率与高缩放：大图自动切换为小图标或文字卡片，必要时等比缩放。") + "\r\n" +
            "2026.11.26.23 — " + L.T("区分安装器与 MarkerPatch 的更新通知；安装记录不再按日期标为旧版。") + "\r\n" +
            "2027.0.1 — " + L.T("恢复简体中文通用确认框的稳定布局，修正其脚本常量顺序。") + "\r\n" +
            "2026.12.30.31 — " + L.T("升级和卸载核对 Severed 档案与原始备份。语言提示读取本体实际语言表。") + "\r\n" +
            "2026.12.30.29 — " + L.T("新增安装前语言槽说明；遇到问题可反馈或退回上一版，语言适配请携带数据联系发布者。") + "\r\n" +
            "2026.12.29.28 — " + L.T("新增 Steam/EA 游戏语言资源检测，并在发现未知 DAT2/3 时阻止覆盖。") + "\r\n" +
            "2026.11.28.26 — " + L.T("新增自定义 MarkerPatch ZIP 导入，支持两种旧贴吧汉化升级，并精简双语更新提示。") + "\r\n" +
            "2026.11.26.25 — " + L.T("随包 MarkerPatch 3.3.1，修复 DLC 聚能枪站立蓄力和部分弹窗“确定”的字间空格。") + "\r\n" +
            L.T("支持更改安装、保存设置、根目录管理器与更新检查。"); }
    }
    public static string SaveCompatibility { get { return L.T("DLC 存档需要 Severed DLC 及运行组件。卸载、停用或回到原版后，请勿读取这些存档；原版读档失败的具体表现尚未验证。请备份存档，重新安装并启用 DLC 后继续。名称和图标修复只改显示，不转换存档。"); } }
    public static string InstallationComplete(bool dlc)
    {
        return L.T("安装完成。") + (dlc ? "\r\n\r\n" + L.T("进入游戏后，在“新游戏”中选择 Severed，即可进入 DLC。") + "\r\n\r\n" + SaveCompatibility : "") + "\r\n\r\n" + L.T("点击确定后退出安装器。");
    }
    public static DialogResult ShowStartupNotice()
    {
        DialogResult result = MessageBox.Show(StartupNotice,L.T("使用须知"),MessageBoxButtons.OKCancel,MessageBoxIcon.Information);
        if (result == DialogResult.OK) MessageBox.Show(VersionHistory,L.T("累计更新"),MessageBoxButtons.OK,MessageBoxIcon.Information);
        return result;
    }
}
