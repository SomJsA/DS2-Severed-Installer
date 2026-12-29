using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

internal sealed class GameLanguageReport
{
    public string Root;
    public string SourceKind = "Unknown";
    public List<string> Languages = new List<string>();
    public bool HasLanguageTable;
    public bool UnknownDat2Or3;
    public string Conflict;
    public string Summary
    {
        get
        {
            string languages = Languages.Count == 0 ? L.T("未识别") : string.Join(", ", Languages);
            if (UnknownDat2Or3) return SourceKind + " · " + L.T("检测到未归属的 DS2DAT2/3，已阻止覆盖") + " · " + languages;
            return SourceKind + " · " + L.T("已检测游戏语言") + " " + languages;
        }
    }
}

internal static class GameLanguageDiscovery
{
    private static readonly string[] CandidateLanguages = { "en", "fr", "es", "de", "it", "ru", "zh" };

    public static GameLanguageReport Scan(string game)
    {
        var report = new GameLanguageReport { Root = game };
        if (string.IsNullOrWhiteSpace(game) || !Directory.Exists(game)) return report;
        try
        {
            Ds2LanguageProbeResult probe = Ds2LanguageProbe.Scan(game);
            report.SourceKind = probe.SourceKind;
            report.Languages = probe.Available.Select(id => id.ToLowerInvariant()).Distinct().ToList();
            report.UnknownDat2Or3 = probe.HasUnknownDat2OrDat3;
            report.Conflict = probe.ConflictReason;
            if (report.Languages.Count != 0 || report.UnknownDat2Or3) return report;
        }
        catch (IOException) { }
        string dat0 = Path.Combine(game, "DS2DAT0.DAT");
        if (!File.Exists(dat0)) return report;
        report.Languages.Add("en");
        string record = Path.Combine(game, "DS2SeveredOneClick.install.txt");
        bool managed = File.Exists(record) && File.ReadAllText(record).IndexOf("selected_dlc=True", StringComparison.OrdinalIgnoreCase) >= 0;
        foreach (string name in new[] { "DS2DAT2.DAT", "DS2DAT3.DAT" })
        {
            string path = Path.Combine(game, name);
            if (File.Exists(path) && !managed)
            {
                report.UnknownDat2Or3 = true;
                report.Conflict = L.T("发现未由本安装器管理的 ") + name;
                break;
            }
        }
        return report;
    }

}
