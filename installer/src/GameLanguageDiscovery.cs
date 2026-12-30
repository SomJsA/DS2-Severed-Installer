using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

internal sealed class GameLanguageReport
{
    public string SourceKind = "Unknown";
    public bool HasLanguageTable;
    public readonly List<string> TextLanguages = new List<string>();
    public readonly List<string> VoiceLanguages = new List<string>();
    public readonly List<string> MovieLanguages = new List<string>();

    public bool ContainsRussian { get { return TextLanguages.Contains("ru") || VoiceLanguages.Contains("ru"); } }

    public string Summary
    {
        get
        {
            return SourceKind + " · " + (HasLanguageTable
                ? L.T("文字") + " " + Format(TextLanguages) + " · " + L.T("语音") + " " + Format(VoiceLanguages)
                : L.T("未识别本体语言"));
        }
    }

    public static string Format(List<string> items)
    {
        return items.Count == 0 ? L.T("未识别") : string.Join(", ", items);
    }
}

internal static class GameLanguageDiscovery
{
    // BIGH index key of text\localetable.txt in the PC base archive.
    private const uint LocaleTableKey = 0x78e854c7;

    public static GameLanguageReport Scan(string game)
    {
        var report = new GameLanguageReport();
        if (string.IsNullOrWhiteSpace(game) || !Directory.Exists(game)) return report;
        string root = Path.GetFullPath(game);
        report.SourceKind = DetectSourceKind(root);
        try
        {
            byte[] table = ReadArchiveTable(Path.Combine(root, "DS2DAT0.DAT"));
            if (table != null) ParseTable(table, report);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        catch (DecoderFallbackException) { }

        try
        {
            string movies = Path.Combine(root, "movies");
            if (Directory.Exists(movies))
                foreach (string directory in Directory.EnumerateDirectories(movies).OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
                {
                    string id = Path.GetFileName(directory).ToLowerInvariant();
                    var opener = new FileInfo(Path.Combine(directory, "vt_01_01.vp6"));
                    if (IsLanguageId(id) && opener.Exists && opener.Length > 0) report.MovieLanguages.Add(id);
                }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return report;
    }

    private static string DetectSourceKind(string root)
    {
        if (File.Exists(Path.Combine(root, "47780_install.vdf"))) return "Steam";
        DirectoryInfo common = new DirectoryInfo(root).Parent;
        if (common != null && common.Name.Equals("common", StringComparison.OrdinalIgnoreCase)
            && common.Parent != null && common.Parent.Name.Equals("steamapps", StringComparison.OrdinalIgnoreCase))
        {
            var manifest = new FileInfo(Path.Combine(common.Parent.FullName, "appmanifest_47780.acf"));
            try
            {
                if (manifest.Exists && manifest.Length <= 128 * 1024 &&
                    Regex.IsMatch(File.ReadAllText(manifest.FullName),
                        "\"installdir\"\\s+\"" + Regex.Escape(new DirectoryInfo(root).Name) + "\"", RegexOptions.IgnoreCase))
                    return "Steam";
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
        return File.Exists(Path.Combine(root, "__Installer", "installerdata.xml")) ? "EA" : "Unknown";
    }

    private static uint ReadBigEndian(BinaryReader reader)
    {
        return ((uint)reader.ReadByte() << 24) | ((uint)reader.ReadByte() << 16)
             | ((uint)reader.ReadByte() << 8) | reader.ReadByte();
    }

    private static byte[] ReadArchiveTable(string archive)
    {
        using (var stream = new FileStream(archive, FileMode.Open, FileAccess.Read, FileShare.Read))
        using (var reader = new BinaryReader(stream))
        {
            if (stream.Length < 24 || reader.ReadUInt32() != 0x48474942 || reader.ReadUInt32() != stream.Length)
                return null;
            uint count = ReadBigEndian(reader), indexEnd = ReadBigEndian(reader);
            if (count == 0 || count > 65536 || indexEnd != 24L + 12L * count || indexEnd > stream.Length)
                return null;

            uint tableOffset = 0, tableLength = 0;
            for (int i = 0; i < count; i++)
            {
                uint offset = ReadBigEndian(reader), length = ReadBigEndian(reader);
                if (ReadBigEndian(reader) != LocaleTableKey) continue;
                if (tableLength != 0 || offset < indexEnd || length == 0 || length > 65536
                    || offset + (long)length > stream.Length)
                    return null;
                tableOffset = offset;
                tableLength = length;
            }
            if (tableLength == 0) return null;
            stream.Position = tableOffset;
            byte[] table = reader.ReadBytes((int)tableLength);
            return table.Length == tableLength ? table : null;
        }
    }

    private static void ParseTable(byte[] bytes, GameLanguageReport report)
    {
        string source = new UTF8Encoding(false, true).GetString(bytes);
        if (source.IndexOf('\0') >= 0) return;
        string[] lines = source.TrimStart('\uFEFF').TrimEnd('\r', '\n').Split('\n');
        for (int i = 0; i < lines.Length; i++) lines[i] = lines[i].TrimEnd('\r');
        if (lines.Length < 11 || lines[0] != "11" || lines.Any(line => line.Length == 0)) return;

        int audioCount, textCount;
        if (!TryReadCount(lines[9], out audioCount) || !TryReadCount(lines[10], out textCount)
            || textCount == 0 || lines.Length != 11 + 4 * audioCount + 7 * textCount) return;
        var voice = new List<string>();
        var text = new List<string>();
        int at = 11;
        for (int i = 0; i < audioCount + textCount; i++)
        {
            bool audio = i < audioCount;
            var destination = audio ? voice : text;
            string id = lines[at];
            if (!IsLanguageId(id) || destination.Contains(id)) return;
            destination.Add(id);
            at += audio ? 4 : 7;
        }
        report.HasLanguageTable = true;
        report.TextLanguages.AddRange(text);
        report.VoiceLanguages.AddRange(voice);
    }

    private static bool TryReadCount(string value, out int count)
    {
        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out count) && count <= 32;
    }

    private static bool IsLanguageId(string value)
    {
        return value.Length == 2 && value[0] >= 'a' && value[0] <= 'z' && value[1] >= 'a' && value[1] <= 'z';
    }
}
