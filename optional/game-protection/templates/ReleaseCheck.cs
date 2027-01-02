using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Compilation;
using UnityEngine;

/// <summary>
/// Stops a release build with settings, files or tools that do not belong into a release, and reports names that tell too much. <br/>
/// A release build is each Player build without the option Development Build.
/// </summary>
/// <remarks>
/// <see cref="SettingsPath"/> holds one rule per line, a line that starts with <c>#</c> is a comment: <br/>
/// <c>allow managed</c>: Mono or CoreCLR may ship, for a game with C# mods. <br/>
/// <c>allow low-stripping</c>: a stripping level below Medium may ship. <br/>
/// <c>editor-only Assets/Balancing/*</c>: scripts and assets that must not ship, such as generators, balancing tools and source tables. <br/>
/// <c>word Falcon</c>: a text to look for in the finished files, exactly as written. A hit is only reported. <br/>
/// Without the file the checks for settings and debug files still run. <br/>
/// <i>Addressables and own AssetBundles are not part of the Player report, and compressed bundles hide their texts from the search.</i>
/// </remarks>
public sealed class ReleaseCheck : IPreprocessBuildWithReport, IPostprocessBuildWithReport
{
    /// <summary>The rules of this project, committed with it.</summary>
    public const string SettingsPath = "ProjectSettings/ReleaseCheck.txt";

    /// <summary>What the last release build gives away.</summary>
    public const string ReportPath = "Library/ReleaseReport.txt";

    /// <summary>All builds that the public got, and the assets that each of them showed first. <b>Keep it out of a public repository.</b></summary>
    public const string PublicVersionsPath = "ProjectSettings/PublicVersions.txt";

    /// <summary>Bytes read at once by the search.</summary>
    private const int ChunkBytes = 1 << 20;

    /// <summary>Folders that Unity puts next to a build for the private archive.</summary>
    private static readonly Regex PrivateFolder = new(@"_(BackUpThisFolder_ButDontShipItWithYourGame|BurstDebugInformation_DoNotShip)([\\/]|$)", RegexOptions.IgnoreCase);

    /// <summary>Files with names, lines and source paths, and source files themselves.</summary>
    private static readonly Regex DebugFile = new(@"\.dSYM([\\/]|$)|\.(pdb|mdb|debug|map|cs|usym|symbols\.zip|symbols\.json)$", RegexOptions.IgnoreCase);

    /// <summary>The keys that Obfuz ships with. Everybody can read them in its source.</summary>
    private static readonly Regex ObfuzDefaultKey = new(@"^\s*(defaultStaticSecretKey: Code Philosophy-Static|defaultDynamicSecretKey: Code Philosophy-Dynamic|codeGenerationSecretKey: Obfuz)\s*$", RegexOptions.Multiline);

    /// <summary>Runs last, so that settings and files of other build steps are seen too.</summary>
    public int callbackOrder => int.MaxValue;

    /// <inheritdoc/>
    public void OnPreprocessBuild(BuildReport report)
    {
        if ((report.summary.options & BuildOptions.Development) == 0) CheckSettings(report.summary);
    }

    /// <inheritdoc/>
    public void OnPostprocessBuild(BuildReport report)
    {
        if ((report.summary.options & BuildOptions.Development) == 0) CheckBuild(report);
    }

    /// <summary>Checks the files that really get uploaded, after the packaging. Here the folders for the private archive count as errors too.</summary>
    /// <param name="folder">The folder with these files.</param>
    /// <exception cref="BuildFailedException">The folder is missing, or it contains debug files.</exception>
    public static void CheckUpload(string folder)
    {
        if (!Directory.Exists(folder)) throw new BuildFailedException($"{folder} does not exist, so nothing was checked.");
        string[] files = Directory.GetFiles(folder, "*", SearchOption.AllDirectories);
        Stop(files.Where(f => PrivateFolder.IsMatch(f) || DebugFile.IsMatch(f)).Select(f => "debug file: " + f));
        foreach (string hit in FindWords(files, Rules("word"))) Debug.LogWarning(hit);
    }

    /// <summary>Adds the last release build to <see cref="PublicVersionsPath"/>. Call it when a build has been published.</summary>
    [MenuItem("Tools/Release Check/Last Build Was Published")]
    public static void RecordPublicVersion()
    {
        string report = File.ReadAllText(ReportPath);
        if (!File.Exists(PublicVersionsPath) || !File.ReadAllText(PublicVersionsPath).Contains(report)) File.AppendAllText(PublicVersionsPath, report);
    }

    /// <summary>Finds texts in the names and the content of files, as UTF-8 and UTF-16.</summary>
    /// <param name="files">The files to search.</param>
    /// <param name="words">The texts, compared exactly.</param>
    /// <returns>One line per file and text.</returns>
    public static List<string> FindWords(IEnumerable<string> files, IReadOnlyList<string> words)
    {
        var hits = new List<string>();
        if (words.Count == 0) return hits;
        byte[][][] patterns = words.Select(w => new[] { Encoding.UTF8.GetBytes(w), Encoding.Unicode.GetBytes(w) }).ToArray();
        int overlap = patterns.Max(p => p.Max(b => b.Length)) - 1; // a text may lie across two chunks
        byte[] buffer = new byte[ChunkBytes + overlap];
        bool[] found = new bool[words.Count];
        foreach (string file in files)
        {
            for (int w = 0; w < found.Length; w++) found[w] = Path.GetFileName(file).Contains(words[w], StringComparison.Ordinal);
            using FileStream stream = File.OpenRead(file);
            int kept = 0;
            for (int read; (read = stream.Read(buffer, kept, ChunkBytes)) > 0;)
            {
                int length = kept + read;
                for (int w = 0; w < found.Length; w++) found[w] = found[w] || patterns[w].Any(p => buffer.AsSpan(0, length).IndexOf(p) >= 0);
                kept = Math.Min(overlap, length);
                Buffer.BlockCopy(buffer, length - kept, buffer, 0, kept);
            }
            hits.AddRange(words.Where((_, w) => found[w]).Select(w => $"\"{w}\" is in {file}"));
        }
        return hits;
    }

    /// <summary>Tells whether an Obfuz settings file is switched on and still holds a key that Obfuz ships with.</summary>
    /// <param name="settings">The text of <c>ProjectSettings/Obfuz.asset</c>.</param>
    /// <returns><c>true</c> if the build would use a public key.</returns>
    public static bool UsesObfuzDefaultKey(string settings) => Regex.IsMatch(settings, @"buildPipelineSettings:\s+enable: 1") && ObfuzDefaultKey.IsMatch(settings);

    /// <summary>Checks what is known before the build starts, so that a wrong setting costs no build time.</summary>
    /// <param name="summary">The summary of the build that starts.</param>
    private static void CheckSettings(BuildSummary summary)
    {
        NamedBuildTarget target = Target(summary);
        List<string> allowed = Rules("allow");
        var problems = new List<string>();
        bool il2cpp = PlayerSettings.GetScriptingBackend(target) == ScriptingImplementation.IL2CPP;
        if (!il2cpp && !allowed.Contains("managed")) problems.Add($"scripting backend {PlayerSettings.GetScriptingBackend(target)} ships readable assemblies: use IL2CPP, or write \"allow managed\" for a game with C# mods");
        ManagedStrippingLevel stripping = PlayerSettings.GetManagedStrippingLevel(target);
        if (stripping is not (ManagedStrippingLevel.Medium or ManagedStrippingLevel.High) && !allowed.Contains("low-stripping")) problems.Add($"Managed Stripping Level {stripping} ships unused code: use High or Medium, or write \"allow low-stripping\"");
        if (il2cpp && PlayerSettings.GetIl2CppStacktraceInformation(target) != Il2CppStacktraceInformation.MethodOnly) problems.Add("IL2CPP Stacktrace Information ships source paths and line numbers: use Method Name");
        if (PlayerSettings.GetStackTraceLogType(LogType.Log) == StackTraceLogType.Full) problems.Add("Stack Trace of normal logs is Full: use None or ScriptOnly");
        if (File.Exists("ProjectSettings/Obfuz.asset") && UsesObfuzDefaultKey(File.ReadAllText("ProjectSettings/Obfuz.asset"))) problems.Add("Obfuz still uses a key that it ships with: set all secret keys to your own and create the key files again");
        Regex[] editorOnly = EditorOnly();
        // shortcut: defines that only the build call adds (extraScriptingDefines) are unknown here, compare the finished assemblies if a tool depends on one
        problems.AddRange(CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies).SelectMany(a => a.sourceFiles).Where(f => editorOnly.Any(e => e.IsMatch(f))).Select(f => "editor-only script is part of the game: " + f));
        Stop(problems);
    }

    /// <summary>Checks the finished build and writes <see cref="ReportPath"/>.</summary>
    /// <param name="report">The report of the build.</param>
    private static void CheckBuild(BuildReport report)
    {
        string[] files = report.GetFiles().Select(f => f.path).Where(f => !PrivateFolder.IsMatch(f) && File.Exists(f)).ToArray();
        List<string> assets = report.packedAssets.SelectMany(p => p.contents).Select(c => c.sourceAssetPath).Where(p => p.StartsWith("Assets/", StringComparison.Ordinal)).Distinct().OrderBy(p => p, StringComparer.Ordinal).ToList();
        Regex[] editorOnly = EditorOnly();
        List<string> problems = files.Where(f => DebugFile.IsMatch(f)).Select(f => "debug file: " + f).Concat(assets.Where(a => editorOnly.Any(e => e.IsMatch(a))).Select(a => "editor-only asset is part of the game: " + a)).ToList();
        if (editorOnly.Length > 0 && report.packedAssets.Length == 0) problems.Add("the build report lists no assets, so editor-only assets were not checked: make a clean build");
        Stop(problems);

        string root = Path.GetDirectoryName(Path.GetFullPath(report.summary.outputPath)).Replace('\\', '/') + "/"; // the list of public versions is committed: no folders of this PC
        List<string> hits = FindWords(files, Rules("word")).Select(h => h.Replace('\\', '/').Replace(root, "")).ToList();
        foreach (string hit in hits) Debug.LogWarning(hit);
        NamedBuildTarget target = Target(report.summary);
        IEnumerable<string> logs = CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies).SelectMany(a => a.sourceFiles).Where(f => f.StartsWith("Assets/", StringComparison.Ordinal))
            .SelectMany(f => File.ReadLines(f).Select((line, i) => (line, place: $"{f}:{i + 1}"))).Where(l => l.line.Contains("Debug.Log(") || l.line.Contains("Debug.LogFormat(")).Select(l => l.place);
        string[] known = File.Exists(PublicVersionsPath) ? File.ReadAllLines(PublicVersionsPath) : Array.Empty<string>();
        File.WriteAllLines(ReportPath, new[] { $"== {PlayerSettings.bundleVersion}, {report.summary.platform}, {PlayerSettings.GetScriptingBackend(target)}, built {report.summary.buildEndedAt.ToUniversalTime():yyyy-MM-dd HH:mm} UTC", "-- telling names" }.Concat(hits)
            .Append("-- direct Debug.Log calls, each stays in the game unless its method is Conditional").Concat(logs)
            .Append(report.packedAssets.Length == 0 ? "-- assets: unknown, make a clean build" : "-- assets that no earlier public version had").Concat(assets.Except(known)));
        Debug.Log($"Release check passed, {hits.Count} telling names. Details: {ReportPath}");
    }

    /// <summary>The build target that the Player settings use, with the dedicated server as one of its own.</summary>
    /// <param name="summary">The summary of the build.</param>
    /// <returns>The target.</returns>
    private static NamedBuildTarget Target(BuildSummary summary) => summary.platformGroup == BuildTargetGroup.Standalone && summary.GetSubtarget<StandaloneBuildSubtarget>() == StandaloneBuildSubtarget.Server
        ? NamedBuildTarget.Server : NamedBuildTarget.FromBuildTargetGroup(summary.platformGroup);

    /// <summary>The patterns of all <c>editor-only</c> rules.</summary>
    /// <returns>One expression per rule.</returns>
    private static Regex[] EditorOnly() => Rules("editor-only").Select(p => new Regex("^" + Regex.Escape(p).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase)).ToArray();

    /// <summary>Reads the rules of one kind.</summary>
    /// <param name="kind">The first word of the lines.</param>
    /// <returns>The rest of these lines.</returns>
    /// <exception cref="BuildFailedException">A line is no rule. A typing error must not switch a check off.</exception>
    private static List<string> Rules(string kind) => File.Exists(SettingsPath) ? Rules(kind, File.ReadAllLines(SettingsPath)) : new List<string>();

    /// <summary>Reads the rules of one kind from lines.</summary>
    /// <param name="kind">The first word of the lines.</param>
    /// <param name="lines">All lines of the settings.</param>
    /// <returns>The rest of these lines.</returns>
    /// <exception cref="BuildFailedException">A line is no rule.</exception>
    public static List<string> Rules(string kind, IEnumerable<string> lines)
    {
        string[] rules = lines.Select(l => l.Trim()).Where(l => l.Length > 0 && l[0] != '#').ToArray();
        string wrong = rules.FirstOrDefault(l => !Regex.IsMatch(l, @"^(allow (managed|low-stripping)|editor-only \S.*|word \S.*)$"));
        if (wrong != null) throw new BuildFailedException($"{SettingsPath} has an unknown line: {wrong}");
        return rules.Where(l => l.StartsWith(kind + " ", StringComparison.Ordinal)).Select(l => l[(kind.Length + 1)..].Trim()).ToList();
    }

    /// <summary>Stops the build if there are problems.</summary>
    /// <param name="problems">One line per problem.</param>
    /// <exception cref="BuildFailedException">There is at least one.</exception>
    private static void Stop(IEnumerable<string> problems)
    {
        string text = string.Join("\n", problems);
        if (text.Length > 0) throw new BuildFailedException("Release check:\n" + text);
    }
}
