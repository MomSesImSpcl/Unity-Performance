using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public sealed class Main : MonoBehaviour
{
    [SerializeField] private BossData _hiddenBoss;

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
        Application.Quit();
    }
}
