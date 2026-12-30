using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

internal static partial class InstallerEngine
{
    private const string EpisodeArchive = "DS2DAT2.DAT";
    private const string ArchiveBackupSuffix = ".ds2oneclick.bak";
    private const string EpisodeBackupKey = "dat2_backup_sha256";
    private const string IconsBackupKey = "dat3_backup_sha256";
    private const string NoArchiveBackup = "none";

    private static bool OwnsEpisodeArchive(string game)
    {
        return ReadState(game, "owns_dat2") == "True" || ReadState(game, "dlc") == "True";
    }

    private static void CheckArchivePath(string game, string name)
    {
        AssertPlain(game, name);
        if (Directory.Exists(Path.Combine(game, name)))
            throw new IOException(name + L.T(" 的位置已被目录占用。请保留现有文件并检查游戏目录。"));
    }

    private static string CurrentArchiveHash(string game, string name)
    {
        CheckArchivePath(game, name);
        string path = Path.Combine(game, name);
        return File.Exists(path) ? Sha256(path) : null;
    }

    private static string VerifiedArchiveBackup(string game, string name, string recorded, Func<string, bool> knownLegacyBackup)
    {
        string actual = CurrentArchiveHash(game, name + ArchiveBackupSuffix) ?? "";
        if (recorded == NoArchiveBackup) recorded = "";
        bool valid = recorded == null
            ? actual.Length == 0 || knownLegacyBackup(actual)
            : string.Equals(recorded, actual, StringComparison.OrdinalIgnoreCase);
        if (!valid)
            throw new InvalidDataException(name + L.T(" 的安装前备份缺失、已被改动或无法验证归属。请保留备份和安装记录。"));
        return actual;
    }

    private static string EpisodeOriginalHash(string game)
    {
        return VerifiedArchiveBackup(game, EpisodeArchive, StateValue(game, EpisodeBackupKey),
            hash => IsKnownDat2Hash(hash) || hash == StateValue(game, "english_base_sha256"));
    }

    private static string IconsOriginalHash(string game)
    {
        return VerifiedArchiveBackup(game, SaveIconsArchive, StateValue(game, IconsBackupKey), KnownSaveIconsSha);
    }

    private static string ArchiveBackupRecord(string originalHash, string game, string key)
    {
        if (originalHash == null) return ReadState(game, key);
        return originalHash.Length == 0 ? NoArchiveBackup : originalHash;
    }

    private static InvalidDataException ArchiveConflict(string name)
    {
        return new InvalidDataException(name + L.T(" 属于其他语言包或模组，或与安装记录不符。为保留原数据，已停止安装 Severed。"));
    }

    private static string CheckEpisodeDestination(string game)
    {
        string current = CurrentArchiveHash(game, EpisodeArchive);
        if (OwnsEpisodeArchive(game))
        {
            string recorded = StateValue(game, "installed_dat2_sha256");
            if (current != null && (string.IsNullOrEmpty(recorded) ? !IsKnownDat2Hash(current) : current != recorded))
                throw ArchiveConflict(EpisodeArchive);
            return EpisodeOriginalHash(game);
        }
        // A stock Severed payload may predate this installer. Preserve those exact bytes.
        if (current != null && !IsKnownDat2Hash(current)) throw ArchiveConflict(EpisodeArchive);
        VerifiedArchiveBackup(game, EpisodeArchive, "", null);
        return current ?? "";
    }

    private static string CheckIconsDestination(string game)
    {
        string current = CurrentArchiveHash(game, SaveIconsArchive);
        if (!OwnsSaveIcons(game))
        {
            if (current != null) throw ArchiveConflict(SaveIconsArchive);
            return VerifiedArchiveBackup(game, SaveIconsArchive, "", null);
        }
        string recorded = StateValue(game, "save_icons_sha256");
        if (!KnownSaveIconsSha(recorded) || (current != null && current != recorded))
            throw ArchiveConflict(SaveIconsArchive);
        return IconsOriginalHash(game);
    }

    private static void CheckSeveredLanguage(string game)
    {
        if (GameLanguageDiscovery.Scan(game).ContainsRussian)
            throw new InvalidDataException(L.T("本体语言表含有俄语资源。此组合尚未验证，已停止安装 Severed。"));
    }

    private static IEnumerable<string> MutationPaths(string game, bool chinese, bool dlc)
    {
        var preserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!chinese && ReadState(game, "chinese") != "True") preserved.Add("DS2DAT0.DAT");
        if (!dlc && !OwnsEpisodeArchive(game)) preserved.Add(EpisodeArchive);
        if (!dlc && !OwnsSaveIcons(game)) preserved.Add(SaveIconsArchive);
        foreach (string name in preserved.ToArray()) preserved.Add(name + ArchiveBackupSuffix);
        return ManagedPaths(game).Where(name => !preserved.Contains(name));
    }
}
