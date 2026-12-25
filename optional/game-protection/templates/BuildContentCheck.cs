using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Stops a build that contains an asset or file nobody approved. After each Player build it compares what Unity packed
/// with the list in <see cref="ListPath"/> and writes everything it found to <see cref="FoundPath"/>.
/// </summary>
/// <remarks>
/// The list holds one path per line: <c>*</c> matches any text, <c>#</c> starts a comment. Without the file the check
/// is off. Content of Addressables and of own AssetBundles is not part of the Player report: check those with the
/// Addressables Build Layout report or the bundle manifests.
/// </remarks>
public sealed class BuildContentCheck : IPostprocessBuildWithReport
{
    /// <summary>The approved content, committed with the project.</summary>
    public const string ListPath = "ProjectSettings/BuildContentAllowlist.txt";

    /// <summary>What the last build contained, one path per line, to start or update the list from.</summary>
    public const string FoundPath = "Library/BuildContentFound.txt";

    /// <summary>Files that belong into the private symbol archive, never into a release.</summary>
    private static readonly Regex Private = new(@"_(BackUpThisFolder_ButDontShipItWithYourGame|BurstDebugInformation_DoNotShip)|\.(pdb|mdb|dSYM|symbols\.zip)$", RegexOptions.IgnoreCase);

    /// <summary>Runs last, so that files other build steps add are seen too.</summary>
    public int callbackOrder => int.MaxValue;

    /// <inheritdoc/>
    public void OnPostprocessBuild(BuildReport report) => Check(report);

    /// <summary>Compares a finished build with the list.</summary>
    /// <param name="report">The report of the build.</param>
    /// <exception cref="BuildFailedException">Something in the build is not on the list, or the report is empty.</exception>
    public static void Check(BuildReport report)
    {
        if (!File.Exists(ListPath)) return;
        List<string> found = report.packedAssets.SelectMany(p => p.contents).Select(c => c.sourceAssetPath)
            .Concat(Directory.Exists("Assets/StreamingAssets") ? Directory.GetFiles("Assets/StreamingAssets", "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".meta")) : Array.Empty<string>())
            .Where(p => !string.IsNullOrEmpty(p) && !p.StartsWith("Built-in ", StringComparison.Ordinal)).Select(p => p.Replace('\\', '/')).Distinct().OrderBy(p => p, StringComparer.Ordinal).ToList();
        File.WriteAllLines(FoundPath, found);
        if (report.packedAssets.Length == 0) throw new BuildFailedException("The build report lists no assets, so nothing could be checked. Make a clean build.");
        Regex[] allowed = File.ReadAllLines(ListPath).Select(l => l.Split('#')[0].Trim()).Where(l => l.Length > 0)
            .Select(l => new Regex("^" + Regex.Escape(l).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase)).ToArray();
        List<string> unknown = found.Where(p => !allowed.Any(a => a.IsMatch(p))).ToList();
        string[] symbols = report.GetFiles().Select(f => f.path).Where(p => Private.IsMatch(p)).ToArray();
        if (symbols.Length > 0) Debug.LogWarning($"{symbols.Length} debug files lie next to the build. Archive them privately and leave them out of the upload, for example {symbols[0]}");
        if (unknown.Count > 0) throw new BuildFailedException($"{unknown.Count} assets are not on {ListPath}:\n{string.Join("\n", unknown)}");
    }
}
