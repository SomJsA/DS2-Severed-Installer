using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

internal static class ArchiveSafetyChecks
{
    private const BindingFlags Static = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private const BindingFlags Instance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private static Type engine, options;
    private static int passed;

    private static void Check(bool result, string idea)
    {
        if (!result) throw new InvalidOperationException(idea);
        ++passed;
        Console.WriteLine("PASS " + idea);
    }

    private static object Call(Type type, string name, params object[] args)
    {
        try { return type.GetMethod(name, Static).Invoke(null, args); }
        catch (TargetInvocationException error) { throw error.InnerException; }
    }

    private static object Field(object value, string name)
    {
        return value.GetType().GetField(name, Instance).GetValue(value);
    }

    private static void Set(object value, string name, object argument)
    {
        value.GetType().GetField(name, Instance).SetValue(value, argument);
    }

    private static object Selection(bool dlc)
    {
        object result = Activator.CreateInstance(options, true);
        Set(result, "Chinese", false);
        Set(result, "Dlc", dlc);
        Set(result, "MarkerPatch", !dlc);
        Set(result, "IgnoreCompatibilityErrors", true);
        return result;
    }

    private static string Hash(string file)
    {
        using (var input = File.OpenRead(file))
        using (var hash = SHA256.Create())
            return BitConverter.ToString(hash.ComputeHash(input)).Replace("-", "").ToLowerInvariant();
    }

    private static Dictionary<string, string> Snapshot(string root)
    {
        return Directory.GetFiles(root, "*", SearchOption.AllDirectories).ToDictionary(path => path, Hash);
    }

    private static bool Same(Dictionary<string, string> before, string root)
    {
        var after = Snapshot(root);
        return after.Count == before.Count &&
            before.All(pair => after.ContainsKey(pair.Key) && after[pair.Key] == pair.Value);
    }

    private static void RefuseWithoutChange(string game, Action action, string reason, string description)
    {
        var before = Snapshot(game);
        string errorText = null;
        try { action(); }
        catch (Exception error) { errorText = error.Message; }
        Check(errorText != null && errorText.IndexOf(reason, StringComparison.OrdinalIgnoreCase) >= 0,
            description + " rejected (" + (errorText == null ? "no error" : errorText.Split('\n')[0]) + ")");
        Check(Same(before, game), description + " preserved files and record");
    }

    private static string CreateGame(string root, string name)
    {
        string game = Path.Combine(root, name);
        Directory.CreateDirectory(game);
        File.WriteAllText(Path.Combine(game, "deadspace2.exe"), "Fixture only");
        return game;
    }

    private static void BigEndian(BinaryWriter output, uint value)
    {
        output.Write(new[] { (byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value });
    }

    private static void WriteTable(string game, string voice, params string[] text)
    {
        var rows = new List<string> { "11", "0", "0", "0", "0", "0", "0", "0", "0", "1", text.Length.ToString() };
        rows.AddRange(new[] { voice, "0", "0", "0" });
        foreach (string id in text) rows.AddRange(new[] { id, "0", "0", "0", "0", "0", "0" });
        byte[] table = Encoding.UTF8.GetBytes(string.Join("\r\n", rows) + "\r\n");
        using (var writer = new BinaryWriter(File.Create(Path.Combine(game, "DS2DAT0.DAT"))))
        {
            writer.Write(Encoding.ASCII.GetBytes("BIGH"));
            writer.Write(36 + table.Length);
            BigEndian(writer, 1);
            BigEndian(writer, 36);
            BigEndian(writer, 36);
            BigEndian(writer, (uint)table.Length);
            BigEndian(writer, 0x78e854c7);
            writer.Write(new byte[8]);
            writer.Write(table);
        }
    }

    private static void WriteOwnedEpisode(string root, string currentHash, string originalHash)
    {
        string value = "version=15\r\nowns_dat2=True\r\ninstalled_dat2_sha256=" + currentHash + "\r\n";
        if (originalHash != null) value += "dat2_backup_sha256=" + originalHash + "\r\n";
        File.WriteAllText(Path.Combine(root, "DS2SeveredOneClick.install.txt"), value);
    }

    private static void Install(string game, object selection)
    {
        Call(engine, "ApplySelection", game, selection, new Action<string>(_ => { }));
    }

    private static void Uninstall(string game)
    {
        Call(engine, "Uninstall", game, new Action<string>(_ => { }));
    }

    [STAThread]
    private static int Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        try
        {
            string root = Path.GetFullPath(args[1]);
            if (!root.StartsWith(@"E:\DS2-Severed-Patch\work\", StringComparison.OrdinalIgnoreCase) || Directory.Exists(root))
                throw new ArgumentException("Use a fresh isolated fixture path.");
            Directory.CreateDirectory(root);
            Console.WriteLine("FIXTURE " + root);
            var app = Assembly.LoadFrom(Path.GetFullPath(args[0]));
            engine = app.GetType("InstallerEngine");
            options = app.GetType("InstallOptions");
            var discovery = app.GetType("GameLanguageDiscovery");
            Call(app.GetType("L"), "Initialize", "en");
            app.GetType("InstallAudit").GetField("OutputRootOverride", Static).SetValue(null, Path.Combine(root, "reports"));
            app.GetType("RuntimePrerequisite").GetField("AllowInteractive", Static).SetValue(null, false);

            string game = CreateGame(root, "archive-scan");
            File.WriteAllText(Path.Combine(game, "47780_install.vdf"), "Fixture");
            WriteTable(game, "en", "en", "fr", "es");
            Directory.CreateDirectory(Path.Combine(game, @"movies\en"));
            File.WriteAllText(Path.Combine(game, @"movies\en\vt_01_01.vp6"), "Opener fixture");
            object read = Call(discovery, "Scan", game);
            Check((bool)Field(read, "HasLanguageTable"), "v11 table was read from BIGH");
            Check((string)Field(read, "SourceKind") == "Steam", "Steam provenance");
            Check(((List<string>)Field(read, "TextLanguages")).SequenceEqual(new[] { "en", "fr", "es" }), "three advertised text languages");
            Check(((List<string>)Field(read, "VoiceLanguages")).SequenceEqual(new[] { "en" }), "voice list independent of text");
            Check(((List<string>)Field(read, "MovieLanguages")).SequenceEqual(new[] { "en" }), "movies from opener evidence");

            game = CreateGame(root, "unknown-language");
            File.WriteAllText(Path.Combine(game, "DS2DAT0.DAT"), "en fr es ru");
            Directory.CreateDirectory(Path.Combine(game, "__Installer"));
            File.WriteAllText(Path.Combine(game, @"__Installer\ru_RU.txt"), "installer UI");
            read = Call(discovery, "Scan", game);
            Check(!(bool)Field(read,"HasLanguageTable") && ((List<string>)Field(read, "TextLanguages")).Count == 0,
                "no invented language from a DAT sample or EA UI");
            WriteTable(game, "en", "en", "ru");
            RefuseWithoutChange(game, () => Install(game, Selection(true)), "lists Russian", "unverified Russian with no DAT2/3");

            game = CreateGame(root, "unknown-archive");
            WriteTable(game, "en", "en", "es");
            string dat2 = Path.Combine(game, "DS2DAT2.DAT");
            string dat3 = Path.Combine(game, "DS2DAT3.DAT");
            File.WriteAllText(dat2, "Foreign DAT2");
            RefuseWithoutChange(game, () => Install(game, Selection(true)), "DS2DAT2.DAT", "foreign DAT2 with no DAT3");
            File.Delete(dat2);
            File.WriteAllText(dat3, "Foreign DAT3");
            RefuseWithoutChange(game, () => Install(game, Selection(true)), "DS2DAT3.DAT", "foreign DAT3 with no DAT2");
            File.WriteAllText(dat2, "Foreign DAT2");
            string foreign2 = Hash(dat2), foreign3 = Hash(dat3);
            Install(game, Selection(false));
            Uninstall(game);
            Check(Hash(dat2) == foreign2 && Hash(dat3) == foreign3, "MarkerPatch-only install/uninstall preserves both foreign archives");

            game = CreateGame(root, "restore");
            dat2 = Path.Combine(game, "DS2DAT2.DAT");
            string backup = dat2 + ".ds2oneclick.bak";
            File.WriteAllText(dat2, "Installed data");
            File.WriteAllText(backup, "Original content");
            string installed = Hash(dat2), original = Hash(backup);
            WriteOwnedEpisode(game, installed, null);
            RefuseWithoutChange(game, () => Uninstall(game), "unverified original backup", "legacy unverified backup");
            WriteOwnedEpisode(game, installed, original);
            File.WriteAllText(backup, "Changed contents");
            RefuseWithoutChange(game, () => Uninstall(game), "original backup", "tampered recorded backup");
            File.Delete(backup);
            RefuseWithoutChange(game, () => Uninstall(game), "original backup", "missing recorded backup");
            File.WriteAllText(backup, "Original content");
            File.WriteAllText(dat2, "A language pack installed later");
            RefuseWithoutChange(game, () => Install(game, Selection(true)), "installation record", "owned DAT2 replaced since install");
            RefuseWithoutChange(game, () => Uninstall(game), "DS2DAT2.DAT", "changed owned DAT2");
            File.WriteAllText(dat2, "Installed data");
            Uninstall(game);
            Check(Hash(dat2) == original && !File.Exists(backup), "verified backup restored");
            WriteOwnedEpisode(game, original, "none");
            File.WriteAllText(backup, "Unexpected backup");
            RefuseWithoutChange(game, () => Uninstall(game), "original backup", "unexpected backup when record specifies none");

            game = CreateGame(root, "verification-rollback");
            var selection = Selection(false);
            Action failVerification = () => { throw new InvalidDataException("Test verification failure"); };
            RefuseWithoutChange(game, () => Call(engine, "ApplySelectionCore", game, selection,
                new Action<string>(_ => { }), failVerification), "Test verification failure", "post-write verification rollback");
            Install(game, selection);
            Set(selection, "SubtitleScale", 1.7m);
            RefuseWithoutChange(game, () => Call(engine, "ApplySelectionCore", game, selection,
                new Action<string>(_ => { }), failVerification), "Test verification failure", "same-version settings rollback");

            Console.WriteLine("ARCHIVE SAFETY CHECKS PASSED " + passed);
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine("FAIL " + error);
            return 1;
        }
    }
}
