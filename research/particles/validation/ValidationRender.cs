using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Renders and persists representative recipes in a disposable project.</summary>
public static class ValidationRender
{
    /// <summary>Tile resolution; each sheet contains twenty-five effects.</summary>
    private const int TileWidth = 480, TileHeight = 320;

    /// <summary>Runs finite editor checks; native Play Mode checks are separate.</summary>
    public static void Run()
    {
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Shader validationShader = Shader.Find("Validation/Particle");
            if (validationShader == null || ShaderUtil.ShaderHasError(validationShader)) throw new InvalidOperationException("Validation shader failed to compile");
            Directory.CreateDirectory("Evidence");
            var camera = new GameObject("ValidationCamera").AddComponent<Camera>();
            camera.tag = "MainCamera"; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.035f, 0.045f, 0.065f);
            camera.transform.position = new Vector3(0f, 0.9f, -7f); camera.transform.LookAt(new Vector3(0f, 0.9f, 0f));
            camera.orthographic = true; camera.orthographicSize = 2.2f; camera.nearClipPlane = 0.05f; camera.farClipPlane = 100f;
            var early = new Texture2D(TileWidth * 5, TileHeight * 5, TextureFormat.RGB24, false);
            var late = new Texture2D(TileWidth * 5, TileHeight * 5, TextureFormat.RGB24, false);
            string[] results = new string[ValidationEffects.Names.Length];
            for (int i = 0; i < ValidationEffects.Names.Length; i++)
            {
                string id = ValidationEffects.Names[i]; GameObject root = ValidationEffects.Build(id);
                ParticleSystem[] systems = root.GetComponentsInChildren<ParticleSystem>(true);
                bool loop = false; foreach (ParticleSystem ps in systems) if (ps.main.loop) loop = true;
                float firstTime = loop ? 1.5f : id == "fireworks" ? 0.7f : id == "rewards" || id == "card-reveal" ? 0.4f : id == "muzzle-impact" ? 0.035f : 0.12f;
                Simulate(root, firstTime);
                Texture2D first = Capture(camera);
                Place(early, first, i); File.WriteAllBytes("Evidence/" + id + "-early.png", first.EncodeToPNG());
                Simulate(root, loop ? 2.3f : id == "fireworks" ? 1.1f : 0.6f);
                Texture2D second = Capture(camera);
                Place(late, second, i); File.WriteAllBytes("Evidence/" + id + "-late.png", second.EncodeToPNG());
                int alive = 0; foreach (ParticleSystem ps in systems) alive += ps.particleCount;
                results[i] = "{\"id\":\"" + id + "\",\"systems\":" + systems.Length + ",\"aliveLate\":" + alive + ",\"earlyChangedPixels\":" + ChangedPixels(first) + ",\"lateChangedPixels\":" + ChangedPixels(second) + "}";
                UnityEngine.Object.DestroyImmediate(first); UnityEngine.Object.DestroyImmediate(second);
                UnityEngine.Object.DestroyImmediate(root);
            }
            early.Apply(); late.Apply();
            File.WriteAllBytes("Evidence/contact-early.png", early.EncodeToPNG()); File.WriteAllBytes("Evidence/contact-late.png", late.EncodeToPNG());
            File.WriteAllText("Evidence/recipes.json", "[" + string.Join(",", results) + "]");
            UndoCheck();
            PrefabCheck();
            Debug.Log("RECIPE_RENDER_PASSED " + GraphicsSettings.currentRenderPipeline);
            EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    /// <summary>Advances independent emitters and transform-driven layers at a fixed preview step.</summary>
    private static void Simulate(GameObject root, float seconds)
    {
        ParticleSystem[] systems = root.GetComponentsInChildren<ParticleSystem>(true);
        for (int i = 0; i < systems.Length; i++) systems[i].Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        for (int i = 0; i < systems.Length; i++) systems[i].Simulate(0f, false, true, true);
        int frames = Mathf.CeilToInt(seconds * 60f);
        for (int f = 1; f <= frames; f++)
        {
            float t = f / 60f;
            Pose(root, t);
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i].name == "death-starburst") continue;
                systems[i].Simulate(1f / 60f, false, false, true);
            }
        }
    }

    /// <summary>Applies authored transform animation, separately from particle simulation.</summary>
    public static void Pose(GameObject root, float time)
    {
        if (root.name == "magic-projectile") root.transform.position = new Vector3(Mathf.Sin(time * 2f) * 0.8f, 0.4f, 0f);
        if (root.name == "healing") root.transform.position = new Vector3(Mathf.Sin(time) * 0.4f, 0f, 0f);
        for (int i = 0; i < root.transform.childCount; i++)
        {
            Transform child = root.transform.GetChild(i);
            if (child.name == "shockwave" || child.name == "ripple" || child.name == "reward-ring") child.localScale = Vector3.one * Mathf.Lerp(0.1f, 2f, Mathf.Clamp01(time / 0.7f));
            if (child.name == "slash") child.localScale = Vector3.one * Mathf.Lerp(0.5f, 1.4f, Mathf.Clamp01(time / 0.4f));
            if (child.name == "aura-ring" || child.name == "portal-rim") child.localScale = Vector3.one * (1f + Mathf.Sin(time * 3f) * 0.08f);
            if (child.name.StartsWith("coin-")) { float offset = i * 0.035f; float t = Mathf.Clamp01((time - offset) / 0.9f); Vector3 a = new Vector3(-1.5f, -0.5f, 0f), b = new Vector3(0f, 1.6f + i * 0.02f, 0f), c = new Vector3(1.6f, 1f, 0f); child.localPosition = (1f - t) * (1f - t) * a + 2f * (1f - t) * t * b + t * t * c; }
            if (child.name == "dissolving-body") child.localScale = Vector3.one * (1.4f * Mathf.Clamp01(1f - time / 2f));
            Renderer renderer = child.GetComponent<Renderer>();
            if (renderer != null && !(renderer is ParticleSystemRenderer))
            {
                Material material = renderer.sharedMaterial;
                if (child.name == "dissolving-body") { child.localScale = Vector3.one * 1.4f; material.SetFloat("_Erosion", Mathf.Clamp01(time / 2f)); }
                if (child.name == "card") material.SetFloat("_Erosion", Mathf.Clamp01(1f - time * 2f));
                if (child.name == "shockwave" || child.name == "ripple" || child.name == "slash") { Color tint = material.GetColor("_Color"); tint.a = Mathf.Clamp01(1f - time / 0.8f); material.SetColor("_Color", tint); }
            }
        }
    }

    /// <summary>Captures a camera using the active pipeline's supported render request.</summary>
    private static Texture2D Capture(Camera camera)
    {
        var target = new RenderTexture(TileWidth, TileHeight, 24);
        if (GraphicsSettings.currentRenderPipeline == null) { camera.targetTexture = target; camera.Render(); camera.targetTexture = null; }
        else { var request = new RenderPipeline.StandardRequest { destination = target }; RenderPipeline.SubmitRenderRequest(camera, request); }
        RenderTexture.active = target;
        var image = new Texture2D(TileWidth, TileHeight, TextureFormat.RGB24, false); image.ReadPixels(new Rect(0, 0, TileWidth, TileHeight), 0, 0); image.Apply();
        RenderTexture.active = null; target.Release(); UnityEngine.Object.DestroyImmediate(target); return image;
    }

    /// <summary>Copies one tile into its stable grid position.</summary>
    private static void Place(Texture2D sheet, Texture2D tile, int index)
    {
        sheet.SetPixels((index % 5) * TileWidth, (4 - index / 5) * TileHeight, TileWidth, TileHeight, tile.GetPixels());
    }

    /// <summary>Counts visible pixels against the tile corner to detect empty or failed renders.</summary>
    private static int ChangedPixels(Texture2D image)
    {
        Color32[] pixels = image.GetPixels32(); Color32 background = pixels[0]; int count = 0;
        for (int i = 0; i < pixels.Length; i++) if (Math.Abs(pixels[i].r - background.r) + Math.Abs(pixels[i].g - background.g) + Math.Abs(pixels[i].b - background.b) > 24) count++;
        return count;
    }

    /// <summary>Checks scene-object Undo without claiming that file creation is undoable.</summary>
    private static void UndoCheck()
    {
        Undo.IncrementCurrentGroup(); int group = Undo.GetCurrentGroup(); var go = new GameObject("UndoProbe");
        Undo.RegisterCreatedObjectUndo(go, "Particle probe creation"); Undo.CollapseUndoOperations(group); Undo.PerformUndo();
        if (go != null) throw new InvalidOperationException("Creation Undo failed");
    }

    /// <summary>Checks supported prefab overwrite preserves identity and avoids duplicate children.</summary>
    private static void PrefabCheck()
    {
        const string Target = "Assets/Validation/Rerun.prefab";
        var root = new GameObject("Rerun"); new GameObject("Layer").transform.SetParent(root.transform, false);
        PrefabUtility.SaveAsPrefabAsset(root, Target); string guid = AssetDatabase.AssetPathToGUID(Target);
        PrefabUtility.SaveAsPrefabAsset(root, Target); UnityEngine.Object.DestroyImmediate(root);
        GameObject loaded = PrefabUtility.LoadPrefabContents(Target);
        try { if (loaded.transform.childCount != 1 || guid != AssetDatabase.AssetPathToGUID(Target)) throw new InvalidOperationException("Prefab rerun changed identity or child count"); }
        finally { PrefabUtility.UnloadPrefabContents(loaded); }
        Debug.Log("PREFAB_RERUN_PASSED");
    }
}
