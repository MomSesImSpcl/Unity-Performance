using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Builds a disposable Windows validation Player through supported build APIs.</summary>
public static class ValidationBuild
{
    /// <summary>Persists the camera/driver scene and checks the Player build result.</summary>
    public static void Build()
    {
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("ValidationCamera").AddComponent<Camera>(); camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0f, 0.9f, -7f); camera.transform.LookAt(new Vector3(0f, 0.9f, 0f));
            camera.orthographic = true; camera.orthographicSize = 2.2f; camera.backgroundColor = new Color(0.035f, 0.045f, 0.065f); camera.clearFlags = CameraClearFlags.SolidColor;
            new GameObject("ValidationDriver").AddComponent<ValidationPlayer>();
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Validation/Player.unity");
            PlayerSettings.enableFrameTimingStats = true;
            bool release = Array.IndexOf(Environment.GetCommandLineArgs(), "-probeRelease") >= 0;
            string directory = release ? "ReleaseBuild" : "Build"; Directory.CreateDirectory(directory);
            var options = new BuildPlayerOptions { scenes = new[] { "Assets/Validation/Player.unity" }, locationPathName = directory + "/ParticleValidation.exe", target = BuildTarget.StandaloneWindows64, options = release ? BuildOptions.None : BuildOptions.Development };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded) throw new InvalidOperationException("Player build: " + report.summary.result);
            Debug.Log("PLAYER_BUILD_PASSED " + report.summary.totalTime); EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }
}
