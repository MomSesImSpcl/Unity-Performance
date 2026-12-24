using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Creates version-matched assets only in the disposable lighting probe project.</summary>
public static class LightingProbeBootstrap
{
    /// <summary>Checks the first increment: renderer paths, shadow settings and CoreCLR build configuration.</summary>
    public static void Prepare()
    {
        try
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.CoreCLR);
            PlayerSettings.enableFrameTimingStats = true;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D12 });
            PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            for (int i = 0; i < 4; i++) CreatePipeline((RenderingMode)i);
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Evidence");
            File.WriteAllText("Evidence/prepare.txt", "Unity=" + Application.unityVersion + "\nURP=17.7.0\nAPI=" + SystemInfo.graphicsDeviceType + "\nGPU=" + SystemInfo.graphicsDeviceName + "\nBackend=" + PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone));
            Debug.Log("LIGHTING_PREPARED"); EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    /// <summary>Creates one asset per <see cref="RenderingMode"/> so runtime cases do not mutate renderer internals.</summary>
    private static void CreatePipeline(RenderingMode mode)
    {
        var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
        renderer.renderingMode = mode;
        AssetDatabase.CreateAsset(renderer, "Assets/Probe/Renderer" + mode + ".asset");
        var pipeline = UniversalRenderPipelineAsset.Create(renderer);
        pipeline.msaaSampleCount = 1; pipeline.maxAdditionalLightsCount = 8;
        pipeline.shadowDistance = 60; pipeline.shadowCascadeCount = 2;
        pipeline.mainLightShadowmapResolution = 2048; pipeline.additionalLightsShadowmapResolution = 2048;
        var settings = new SerializedObject(pipeline);
        settings.FindProperty("m_AdditionalLightShadowsSupported").boolValue = true;
        settings.FindProperty("m_SoftShadowsSupported").boolValue = true;
        settings.FindProperty("m_AdditionalLightsRenderingMode").intValue = (int)LightRenderingMode.PerPixel;
        settings.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.CreateAsset(pipeline, "Assets/Probe/Pipeline" + mode + ".asset");
    }

    /// <summary>Builds the second increment only after the preparation result is checked.</summary>
    public static void Build()
    {
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var pipelines = new UniversalRenderPipelineAsset[4];
            int previous = QualitySettings.GetQualityLevel();
            for (int i=0;i<4;i++)
            {
                pipelines[i]=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Probe/Pipeline"+(RenderingMode)i+".asset");
                QualitySettings.SetQualityLevel(i); QualitySettings.renderPipeline=pipelines[i]; QualitySettings.vSyncCount=0;
            }
            QualitySettings.SetQualityLevel(previous); QualitySettings.renderPipeline=pipelines[0]; GraphicsSettings.defaultRenderPipeline=pipelines[0];
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")); material.color=new Color(0.3f,0.3f,0.3f);
            AssetDatabase.CreateAsset(material,"Assets/Probe/Lit.mat");
            var runner=new GameObject("LightingBench").AddComponent<LightingBench>();
            var settings=new SerializedObject(runner); var array=settings.FindProperty("_pipelines"); array.arraySize=4;
            for(int i=0;i<4;i++) array.GetArrayElementAtIndex(i).objectReferenceValue=pipelines[i];
            settings.FindProperty("_material").objectReferenceValue=material; settings.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(runner.gameObject.scene,"Assets/Probe/Benchmark.unity"); AssetDatabase.SaveAssets();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes=new[]{"Assets/Probe/Benchmark.unity"}, locationPathName="Build/LightingBench.exe", target=BuildTarget.StandaloneWindows64, options=BuildOptions.Development });
            File.WriteAllText("Evidence/build.txt","Result="+report.summary.result+"\nBackend="+PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone)+"\nBytes="+report.summary.totalSize+"\nSeconds="+report.summary.totalTime.TotalSeconds);
            Debug.Log("LIGHTING_BUILD "+report.summary.result); EditorApplication.Exit(report.summary.result==BuildResult.Succeeded?0:1);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }
}
