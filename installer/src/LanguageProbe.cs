using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

// Offline-safe language discovery for the DS2 installer.
// It only reports languages whose table and required resource folders are visible.
public sealed class Ds2LanguageProbeResult
{
    public string SourceKind;
    public bool HasUnknownDat2OrDat3;
    public string ConflictReason;
    public readonly List<string> Voice = new List<string>();
    public readonly List<string> Text = new List<string>();
    public readonly List<string> Movies = new List<string>();
    public readonly List<string> Available = new List<string>();
}

public static class Ds2LanguageProbe
{
    public static Ds2LanguageProbeResult Scan(string root)
    {
        if (String.IsNullOrWhiteSpace(root)) throw new ArgumentNullException("root");
        var result = new Ds2LanguageProbeResult();
        result.SourceKind = DetectSourceKind(root);
        string table = FindLocaleTable(root);
        if (!String.IsNullOrEmpty(table)) ParseLocaleTable(File.ReadAllText(table, Encoding.UTF8), result);
        string movies = Path.Combine(root, "movies");
        if (Directory.Exists(movies))
            foreach (string dir in Directory.GetDirectories(movies))
            {
                string id = Path.GetFileName(dir).ToLowerInvariant();
                if (IsCode(id) && Directory.EnumerateFiles(dir, "*", SearchOption.TopDirectoryOnly).Any()) result.Movies.Add(id);
            }
        string dat2 = Path.Combine(root, "DS2DAT2.DAT"), dat3 = Path.Combine(root, "DS2DAT3.DAT");
        if (File.Exists(dat2) || File.Exists(dat3))
        {
            string marker = Path.Combine(root, "DS2SeveredOneClick.install.txt");
            string recordText = File.Exists(marker) ? File.ReadAllText(marker) : "";
            bool owned = recordText.IndexOf("owns_dat2=True", StringComparison.OrdinalIgnoreCase) >= 0 ||
                recordText.IndexOf("selected_dlc=True", StringComparison.OrdinalIgnoreCase) >= 0;
            if (!owned)
            {
                result.HasUnknownDat2OrDat3 = true;
                result.ConflictReason = "DS2DAT2/DS2DAT3 already exist without an installer ownership record.";
            }
        }
        foreach (string id in result.Text)
            if (id == "en" || result.Voice.Contains(id) || result.Movies.Contains(id)) result.Available.Add(id);
        result.Available.Sort(StringComparer.Ordinal);
        return result;
    }

    private static string DetectSourceKind(string root)
    {
        if (Directory.Exists(Path.Combine(root, "__Installer"))) return "EA";
        if (File.Exists(Path.Combine(root, "steam_api.dll")) || Directory.Exists(Path.Combine(root, "steamapps"))) return "Steam";
        return "Unknown";
    }

    private static string FindLocaleTable(string root)
    {
        string direct = Path.Combine(root, "text", "localetable.txt");
        if (File.Exists(direct)) return direct;
        foreach (string file in Directory.Exists(root) ? Directory.GetFiles(root, "localetable.txt", SearchOption.AllDirectories) : new string[0]) return file;
        return null;
    }

    private static void ParseLocaleTable(string text, Ds2LanguageProbeResult result)
    {
        string[] lines = text.Replace("\r", "").Split('\n');
        if (lines.Length < 11 || lines[0].Trim() != "11") return;
        int voiceCount, textCount;
        if (!Int32.TryParse(lines[9].Trim(), out voiceCount) || !Int32.TryParse(lines[10].Trim(), out textCount)) return;
        int at = 11;
        for (int i = 0; i < voiceCount + textCount && at < lines.Length; i++)
        {
            string id = lines[at].Trim().ToLowerInvariant();
            if (IsCode(id)) (i < voiceCount ? result.Voice : result.Text).Add(id);
            at += i < voiceCount ? 4 : 7;
        }
    }

    private static bool IsCode(string value)
    {
        return value != null && value.Length == 2 && value[0] >= 'a' && value[0] <= 'z' && value[1] >= 'a' && value[1] <= 'z';
    }
}
