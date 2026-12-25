using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Unity.Collections;
using Unity.Jobs;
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
        if (at >= 0) Measure(args[at + 1], args[at + 2], args[at + 3]);
        Application.Quit();
    }

    private static uint Peak()
    {
        GetProcessMemoryInfo(GetCurrentProcess(), out Counters c, (uint)Marshal.SizeOf<Counters>());
        return (uint)(c.peakPagefile.ToUInt64() / 1024 / 1024);
    }

    private static void Measure(string name, string dir, string outFile)
    {
        string plain = Path.Combine(dir, "content"), secret = Path.Combine(dir, "content.aes"), crcFile = Path.Combine(dir, "crc.txt");
        uint crc = uint.Parse(File.ReadAllText(crcFile));
        byte[] key = new byte[32], iv = new byte[16];
        for (int i = 0; i < 32; i++) key[i] = (byte)i;
        uint before = Peak();
        long managed = GC.GetTotalMemory(false);
        var watch = Stopwatch.StartNew();
        AssetBundle bundle = null;
        switch (name)
        {
            case "file": bundle = AssetBundle.LoadFromFile(plain); break;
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
        UnityEngine.Object[] all = bundle.LoadAllAssets();
        double total = watch.Elapsed.TotalMilliseconds;
        File.AppendAllText(outFile, FormattableString.Invariant($"{name},{open:F1},{total:F1},{all.Length},{before},{Peak()},{(GC.GetTotalMemory(false) - managed) / 1048576}\n"));
    }
}
