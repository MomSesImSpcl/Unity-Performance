using System.Diagnostics;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public enum SecretEnum { SecretEnumMemberA, SecretEnumMemberB }

public sealed class SecretMarginAlgorithm
{
    private float _secretMarginFactor = 1.37f;
    public float ComputeSecretMargin(float SecretParameterName)
    {
        float secretLocalVariable = SecretParameterName * _secretMarginFactor;
        for (int i = 0; i < 3; i++) secretLocalVariable += i * SecretParameterName;
        return secretLocalVariable;
    }
    public string Describe() => "SECRET_LITERAL_7731" + SecretEnum.SecretEnumMemberB;
}

public sealed class UnusedPrototype
{
    public string UnusedPrototypeMethod() => "UNUSED_LITERAL_7732";
}

public static class Flags { public static bool Enabled; }

public sealed class FlaggedOffFeature
{
    public string FlaggedFeatureMethod() => "FLAGGED_LITERAL_7733";
}

#if FULL_GAME
public sealed class CutFeature
{
    public string CutFeatureMethod() => "CUT_LITERAL_7734";
}
#endif

[BurstCompile]
public struct SecretKernelJob : IJob
{
    public NativeArray<float> SecretKernelData;
    public void Execute() { for (int i = 0; i < SecretKernelData.Length; i++) SecretKernelData[i] = SecretKernelData[i] * 2f + 1f; }
}

public static class DevLog
{
    [Conditional("DEV_LOG")] public static void Write(string text) => UnityEngine.Debug.Log(text);
}
