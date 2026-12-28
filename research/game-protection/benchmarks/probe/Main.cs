using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Unity.Collections;
using Unity.Jobs;
using Unity.Profiling;
using UnityEngine;
using Debug = UnityEngine.Debug;

public sealed class Main : MonoBehaviour
{
    [SerializeField] private BossData _hiddenBoss;

    [StructLayout(LayoutKind.Sequential)]
    private struct Counters { public uint cb, faults; public UIntPtr peakWorkingSet, workingSet, a, b, c, d, pagefile, peakPagefile; }
    [DllImport("kernel32.dll")] private static extern IntPtr GetCurrentProcess();
    [DllImport("psapi.dll")] private static extern bool GetProcessMemoryInfo(IntPtr process, out Counters counters, uint size);

    private void Start()
    {
        var core = new SecretMarginAlgorithm();
        Debug.Log("LOG_LITERAL_7736 " + core.ComputeSecretMargin(2f) + core.Describe());
        DevLog.Write("CONDLOG_LITERAL_7737");
        if (Flags.Enabled) Debug.Log(new FlaggedOffFeature().FlaggedFeatureMethod());
#if FULL_GAME
        Debug.Log(new CutFeature().CutFeatureMethod());
#endif
        var data = new NativeArray<float>(64, Allocator.TempJob);
        new SecretKernelJob { SecretKernelData = data }.Schedule().Complete();
        data.Dispose();
        string[] args = Environment.GetCommandLineArgs();
        int at = Array.IndexOf(args, "-case");
        StartCoroutine(Run(args, at));
    }

    private static IEnumerator Run(string[] args, int at)
    {
        if (at >= 0)
        {
            for (int i = 0; i < 5; i++) yield return null;
#if ENABLE_IL2CPP
            UnityEngine.Scripting.GarbageCollector.GCMode = UnityEngine.Scripting.GarbageCollector.Mode.Disabled;
#endif
            long allocated = Allocated();
            string line;
            try { line = Measure(args[at + 1], args[at + 2]); }
            catch (Exception e) { line = args[at + 1] + "," + e.GetType().Name + ",0,0,0,0,0"; }
            allocated = Allocated() - allocated;
            yield return null;
            File.AppendAllText(args[at + 3], line + "," + allocated + "," + (s_encrypted?.IsDamaged == true ? "damaged" : "whole") + "\n");
        }
        Application.Quit();
    }

    private static EncryptedBundleStream s_encrypted;

    /// <summary>All bytes allocated so far. Release players have no garbage counter: CoreCLR counts itself, on IL2CPP the collector is off and the heap only grows.</summary>
    private static long Allocated()
    {
#if ENABLE_IL2CPP
        return GC.GetTotalMemory(false);
#else
        return (long)typeof(GC).GetMethod("GetTotalAllocatedBytes", new[] { typeof(bool) }).Invoke(null, new object[] { true });
#endif
    }

    private static uint Peak()
    {
        GetProcessMemoryInfo(GetCurrentProcess(), out Counters c, (uint)Marshal.SizeOf<Counters>());
        return (uint)(c.peakPagefile.ToUInt64() / 1024 / 1024);
    }

    private static string Measure(string name, string dir)
    {
        string plain = Path.Combine(dir, "content"), secret = Path.Combine(dir, "content.aes"), crcFile = Path.Combine(dir, "crc.txt");
        uint crc = uint.Parse(File.ReadAllText(crcFile));
        byte[] key = new byte[32], iv = new byte[16];
        for (int i = 0; i < 32; i++) key[i] = (byte)i;
        uint before = Peak();
        long managed = GC.GetTotalMemory(false);
        var watch = Stopwatch.StartNew();
        AssetBundle bundle = null;
        bool one = name.EndsWith("1", StringComparison.Ordinal); // loads one of the eight assets
        switch (one ? name.Substring(0, name.Length - 1) : name)
        {
            case "file": bundle = AssetBundle.LoadFromFile(plain); break;
            case "filestream": bundle = AssetBundle.LoadFromStream(new FileStream(plain, FileMode.Open, FileAccess.Read, FileShare.Read, 1), 0, 65536); break;
            case "burst": bundle = AssetBundle.LoadFromStream(s_encrypted = new EncryptedBundleStream(Path.Combine(dir, "content.enc"), key), 0, 65536); break;
            case "plaincode": bundle = AssetBundle.LoadFromStream(new PlainCodeStream(Path.Combine(dir, "content.enc"), key), 0, 65536); break;
            case "library": bundle = AssetBundle.LoadFromStream(new LibraryCipherStream(Path.Combine(dir, "content.ctr"), key), 0, 65536); break;
            case "crc": bundle = AssetBundle.LoadFromFile(plain, crc); break;
            case "memory": bundle = AssetBundle.LoadFromMemory(File.ReadAllBytes(plain)); break;
            case "sha256":
                using (var sha = SHA256.Create()) using (FileStream s = File.OpenRead(plain)) sha.ComputeHash(s);
                bundle = AssetBundle.LoadFromFile(plain);
                break;
            case "aes":
                using (Aes aes = Aes.Create())
                using (ICryptoTransform t = aes.CreateDecryptor(key, iv))
                {
                    byte[] cipher = File.ReadAllBytes(secret);
                    bundle = AssetBundle.LoadFromMemory(t.TransformFinalBlock(cipher, 0, cipher.Length));
                }
                break;
        }
        double open = watch.Elapsed.TotalMilliseconds;
        if (bundle == null) return name + ",no bundle";
        UnityEngine.Object[] all = one ? new[] { bundle.LoadAsset(bundle.GetAllAssetNames()[3]) } : bundle.LoadAllAssets();
        double total = watch.Elapsed.TotalMilliseconds;
        return FormattableString.Invariant($"{name},{open:F1},{total:F1},{Array.FindAll(all, o => o != null).Length},{before},{Peak()},{(GC.GetTotalMemory(false) - managed) / 1048576}");
    }
}
