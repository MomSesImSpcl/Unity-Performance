using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Fails a release build that contains an asset nobody approved. After each Player build without the option Development Build it compares what Unity packed
/// with the list in <see cref="ListPath"/> and writes everything it found to <see cref="FoundPath"/>.
/// </summary>
/// <remarks>
/// The list holds one path per line: <c>*</c> matches any text, a line that starts with <c>#</c> is a comment. Without
/// the file nothing is checked, and the build warns about it. The files of a failed build stay on disk: the upload step
/// must depend on the result of the build. Content of Addressables, own AssetBundles and content directories is not part
/// of the Player report and needs its own compare.
/// </remarks>
public sealed class BuildContentCheck : IPostprocessBuildWithReport
{
    /// <summary>The approved content, committed with the project.</summary>
    public const string ListPath = "ProjectSettings/BuildContentAllowlist.txt";

    /// <summary>What the last build contained, one path per line, to start or update the list from.</summary>
    public const string FoundPath = "Library/BuildContentFound.txt";

    /// <summary>Files that belong into the private symbol archive, never into a release.</summary>
    private static readonly Regex Private = new(@"_(BackUpThisFolder_ButDontShipItWithYourGame|BurstDebugInformation_DoNotShip)|\.dSYM(/|\\|$)|\.(pdb|mdb|debug|map|usym|symbols\.zip|symbols\.json)$", RegexOptions.IgnoreCase);

    /// <summary>Runs last, so that files other build steps add are seen too.</summary>
    public int callbackOrder => int.MaxValue;

    /// <inheritdoc/>
    public void OnPostprocessBuild(BuildReport report)
    {
        if ((report.summary.options & BuildOptions.Development) == 0) Check(report);
    }

    /// <summary>Compares a finished build with the list.</summary>
    /// <param name="report">The report of the build.</param>
    /// <param name="listPath">The list to compare with. A demo needs a list of its own: the one of the full game would let everything pass.</param>
    /// <exception cref="BuildFailedException">Something in the build is not on the list, or the report is empty.</exception>
    public static void Check(BuildReport report, string listPath = ListPath)
    {
        List<string> found = report.packedAssets.SelectMany(p => p.contents).Select(c => c.sourceAssetPath)
            .Concat(Directory.Exists("Assets/StreamingAssets") ? Directory.GetFiles("Assets/StreamingAssets", "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".meta")) : Array.Empty<string>())
            .Where(p => !string.IsNullOrEmpty(p) && !p.StartsWith("Built-in ", StringComparison.Ordinal)).Select(p => p.Replace('\\', '/')).Distinct().OrderBy(p => p, StringComparer.Ordinal).ToList();
        File.WriteAllLines(FoundPath, found);
        if (!File.Exists(listPath))
        {
            Debug.LogWarning($"{listPath} is missing, so the content of the build was not checked. {FoundPath} lists what it contains.");
            return;
        }
        if (report.packedAssets.Length == 0) throw new BuildFailedException("The build report lists no assets, so nothing could be checked. Make a clean build.");
        Regex[] allowed = File.ReadAllLines(listPath).Select(l => l.Trim()).Where(l => l.Length > 0 && l[0] != '#')
            .Select(l => new Regex("^" + Regex.Escape(l).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase)).ToArray();
        List<string> unknown = found.Where(p => !allowed.Any(a => a.IsMatch(p))).ToList();
        string[] symbols = report.GetFiles().Select(f => f.path).Where(p => Private.IsMatch(p)).ToArray();
        if (symbols.Length > 0) Debug.LogWarning($"{symbols.Length} debug files are in or next to the build. Archive them privately and leave them out of the upload, for example {symbols[0]}");
        if (unknown.Count > 0) throw new BuildFailedException($"{unknown.Count} assets are not on {listPath}:\n{string.Join("\n", unknown)}");
    }
}
