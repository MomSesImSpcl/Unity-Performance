using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ProbeBuild
{
    private static string Out
    {
        get
        {
            string path = Environment.GetEnvironmentVariable("PROBE_OUT");
            if (string.IsNullOrEmpty(path) || !Path.IsPathFullyQualified(path)) throw new InvalidOperationException("Set PROBE_OUT to the full path of an empty folder.");
            return path;
        }
    }

    private static Texture2D Noise(string path, int size, int seed)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var b = new byte[size * size * 4];
        new System.Random(seed).NextBytes(b);
        t.LoadRawTextureData(b);
        File.WriteAllBytes(path, t.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    public static void Setup()
    {
        if (File.Exists("Assets/Main.unity")) return;
        Texture2D skin = Noise("Assets/Art/UnreleasedSkinTexture.png", 64, 1);
        Noise("Assets/Art/UnreferencedTexture.png", 64, 2);
        BossData Make(string path, Texture2D s, string text) { var d = ScriptableObject.CreateInstance<BossData>(); d.Skin = s; d.Text = text; AssetDatabase.CreateAsset(d, path); return d; }
        Make("Assets/Resources/UnreleasedBossInResources.asset", null, "RESOURCES_TEXT_7739");
        Noise("Assets/Resources/Icon #1.png", 64, 3);
        BossData boss = Make("Assets/Art/HiddenBossReferenced.asset", skin, "UNRELEASED_TEXT_7735");
        for (int i = 0; i < 8; i++) Noise($"Assets/Art/Bulk{i}.png", 2048, 10 + i);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        boss = AssetDatabase.LoadAssetAtPath<BossData>("Assets/Art/HiddenBossReferenced.asset"); // NewScene unloaded it
        var so = new SerializedObject(new GameObject("Main").AddComponent<Main>());
        so.FindProperty("_hiddenBoss").objectReferenceValue = boss;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.SaveScene(scene, "Assets/Main.unity");
        AssetDatabase.SaveAssets();
    }

    public static void Bundle()
    {
        string dir = Out + "/bundle";
        Directory.CreateDirectory(dir);
        var build = new AssetBundleBuild { assetBundleName = "content", assetNames = Enumerable.Range(0, 8).Select(i => $"Assets/Art/Bulk{i}.png").ToArray() };
        BuildPipeline.BuildAssetBundles(dir, new[] { build }, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64);
        BuildPipeline.GetCRCForAssetBundle(dir + "/content", out uint crc);
        File.WriteAllText(dir + "/crc.txt", crc.ToString());
        byte[] key = new byte[32];
        for (int i = 0; i < 32; i++) key[i] = (byte)i;
        using Aes aes = Aes.Create();
        using ICryptoTransform t = aes.CreateEncryptor(key, new byte[16]);
        byte[] plain = File.ReadAllBytes(dir + "/content");
        File.WriteAllBytes(dir + "/content.aes", t.TransformFinalBlock(plain, 0, plain.Length));
        EncryptedBundleStream.Encrypt(dir + "/content", dir + "/content.enc", key);
        LibraryCipherStream.Encrypt(dir + "/content", dir + "/content.ctr", key);
    }

    // PROBE_CFGS: name:backend:strip:flags(dev,lines,full,list,all,found,clean),...  "found" approves what the build before contained
    public static void Run()
    {
        Setup();
        Bundle();
        NamedBuildTarget n = NamedBuildTarget.Standalone;
        foreach (string cfg in Environment.GetEnvironmentVariable("PROBE_CFGS").Split(','))
        {
            string[] p = cfg.Split(':');
            if (!System.Text.RegularExpressions.Regex.IsMatch(p[0], @"^[\w-]+$")) throw new ArgumentException($"Bad variant name '{p[0]}'."); // its folder is deleted below
            string[] flags = p[3].Split('+');
            PlayerSettings.SetScriptingBackend(n, p[1] switch { "coreclr" => ScriptingImplementation.CoreCLR, "mono" => ScriptingImplementation.Mono2x, _ => ScriptingImplementation.IL2CPP });
            PlayerSettings.SetManagedStrippingLevel(n, Enum.Parse<ManagedStrippingLevel>(p[2]));
            PlayerSettings.SetIl2CppCompilerConfiguration(n, Il2CppCompilerConfiguration.Release);
            PlayerSettings.SetIl2CppStacktraceInformation(n, flags.Contains("lines") ? Il2CppStacktraceInformation.MethodFileLineNumber : Il2CppStacktraceInformation.MethodOnly);
            if (flags.Contains("list")) File.WriteAllText(BuildContentCheck.ListPath, "# approved\nAssets/Main.unity\nAssets/Probe/*\nLibrary/unity*\nResources/unity*\nPackages/*\n" + (flags.Contains("all") ? "Assets/*\n" : ""));
            else if (flags.Contains("found")) File.Copy(BuildContentCheck.FoundPath, BuildContentCheck.ListPath, true);
            else File.Delete(BuildContentCheck.ListPath);
            string dir = $"{Out}/{p[0]}";
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
            var o = new BuildPlayerOptions { scenes = new[] { "Assets/Main.unity" }, target = BuildTarget.StandaloneWindows64, locationPathName = dir + "/ProbeGame.exe",
                options = (flags.Contains("dev") ? BuildOptions.Development : BuildOptions.None) | (flags.Contains("clean") ? BuildOptions.CleanBuildCache : BuildOptions.None), extraScriptingDefines = flags.Contains("full") ? new[] { "FULL_GAME" } : Array.Empty<string>() };
            var watch = System.Diagnostics.Stopwatch.StartNew();
            string result;
            try { BuildReport r = BuildPipeline.BuildPlayer(o); result = $"{r.summary.result} packed={r.packedAssets.Length} files={r.GetFiles().Length}"; }
            catch (Exception e) { result = e.GetType().Name + " " + e.Message.Replace('\n', '|'); }
            File.AppendAllText(Out + "/builds.txt", $"{p[0]} {cfg} {watch.Elapsed.TotalSeconds:F1}s {result}\n");
            if (File.Exists(BuildContentCheck.FoundPath)) File.Copy(BuildContentCheck.FoundPath, $"{Out}/{p[0]}-found.txt", true);
        }
    }
}
