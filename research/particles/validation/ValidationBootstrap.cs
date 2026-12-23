using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
#if PROBE_URP || PROBE_URP2D
using UnityEngine.Rendering.Universal;
#endif
#if PROBE_HDRP
using UnityEngine.Rendering.HighDefinition;
#endif

/// <summary>Initializes one disposable render-pipeline validation project.</summary>
public static class ValidationBootstrap
{
    /// <summary>Creates persistent pipeline assets through public APIs and records the rendering device.</summary>
    public static void Prepare()
    {
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
#if PROBE_URP || PROBE_URP2D || PROBE_HDRP
            PlayerSettings.colorSpace = ColorSpace.Linear;
#else
            PlayerSettings.colorSpace = ColorSpace.Gamma;
#endif
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
#if PROBE_URP || PROBE_URP2D
#if PROBE_URP2D
            var renderer = ScriptableObject.CreateInstance<Renderer2DData>();
#else
            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
#endif
            AssetDatabase.CreateAsset(renderer, "Assets/Validation/Renderer.asset");
            UniversalRenderPipelineAsset pipeline = UniversalRenderPipelineAsset.Create(renderer);
            pipeline.msaaSampleCount = 1;
            pipeline.supportsCameraDepthTexture = true;
            AssetDatabase.CreateAsset(pipeline, "Assets/Validation/Pipeline.asset");
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
#endif
#if PROBE_HDRP
            var pipeline = ScriptableObject.CreateInstance<HDRenderPipelineAsset>();
            AssetDatabase.CreateAsset(pipeline, "Assets/Validation/Pipeline.asset");
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
#endif
            AssetDatabase.SaveAssets();
            string information = "Unity=" + Application.unityVersion + "\nGPU=" + SystemInfo.graphicsDeviceName +
                "\nAPI=" + SystemInfo.graphicsDeviceType + "\nDriver=" + SystemInfo.graphicsDeviceVersion +
                "\nCPU=" + SystemInfo.processorType + "\nCores=" + SystemInfo.processorCount +
                "\nRAMMB=" + SystemInfo.systemMemorySize + "\nGPUMemoryMB=" + SystemInfo.graphicsMemorySize +
                "\nCompute=" + SystemInfo.supportsComputeShaders + "\nPipeline=" + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "Builtin");
            File.WriteAllText("hardware.txt", information);
            Debug.Log("VALIDATION_PREPARED " + information);
            EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }
}
