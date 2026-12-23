using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Checks original foil, atlas, palette and rounded-progress fragment mechanisms.</summary>
public static class ShaderProbeMechanisms
{
    /// <summary>Produces bounded linear captures and asserts behavior in named regions.</summary>
    public static void Run()
    {
        Material material = null; Texture2D atlas = null, first = null, second = null; RenderTexture target = null; int exit = 0;
        try
        {
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Probe/Mechanisms.shader");
            Check(shader != null && !ShaderUtil.ShaderHasError(shader), "mechanism shader import");
            material = new Material(shader); ShaderUtil.CompilePass(material, 0, true);
            Check(!ShaderUtil.ShaderHasError(shader), "mechanism shader compilation");
            atlas = new Texture2D(32, 16, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 16; y++) for (int x = 0; x < 32; x++)
                atlas.SetPixel(x, y, x >= 16 ? Color.magenta : x >= 4 && x < 12 && y >= 4 && y < 12 ? Color.cyan : Color.clear);
            atlas.Apply(); material.SetTexture("_MainTex", atlas);
            target = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear); target.Create();
            Directory.CreateDirectory("Evidence");
            first = Capture(material, target, 0, 0, "foil-a"); second = Capture(material, target, 0, 0.25f, "foil-b");
            Check(Vector4.Distance(first.GetPixel(70, 200), second.GetPixel(70, 200)) > 0.25f, "foil responds to phase");
            Check(Vector4.Distance(first.GetPixel(128, 128), second.GetPixel(128, 128)) < 0.02f, "readable region stable");
            Check(first.GetPixel(128, 12).maxColorComponent < 0.02f, "dissolved region removed");
            UnityEngine.Object.DestroyImmediate(first); first = null; UnityEngine.Object.DestroyImmediate(second); second = null;
            first = Capture(material, target, 1, 0, "atlas-outline");
            Check(first.GetPixel(128, 128).g > 0.9f && first.GetPixel(128, 128).r < 0.02f, "sprite center cyan");
            Check(first.GetPixel(56, 128).r > 0.9f, "outer outline present");
            for (int y = 0; y < 256; y++) Check(first.GetPixel(254, y).r < 0.02f, "neighbor atlas rect excluded");
            UnityEngine.Object.DestroyImmediate(first); first = Capture(material, target, 2, 0, "palette");
            Check(first.GetPixel(96, 128).r > 0.9f && first.GetPixel(160, 128).g > 0.9f && first.GetPixel(224, 128).b > 0.9f, "palette bins");
            UnityEngine.Object.DestroyImmediate(first); first = Capture(material, target, 3, 0, "rounded-progress");
            Check(first.GetPixel(80, 128).g > 0.7f && first.GetPixel(210, 128).g < 0.2f, "progress endpoint");
            Check(first.GetPixel(0, 0).a < 0.02f, "rounded corner coverage");
            File.WriteAllText("Evidence/mechanisms.txt", "Unity=" + Application.unityVersion + "\nAPI=" + SystemInfo.graphicsDeviceType + "\nGPU=" + SystemInfo.graphicsDeviceName + "\nPassed: foil phase/protected region, dissolve, atlas boundary/outline, palette, rounded progress. Fragment math only; no actual SpriteRenderer or Canvas acceptance.");
            Debug.Log("MECHANISMS_PASSED");
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        finally
        {
            RenderTexture.active = null;
            foreach (UnityEngine.Object asset in new UnityEngine.Object[] { material, atlas, first, second }) if (asset != null) UnityEngine.Object.DestroyImmediate(asset);
            if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(exit);
    }

    /// <summary>Captures an explicit pass without relying on hidden-window automatic rendering.</summary>
    private static Texture2D Capture(Material material, RenderTexture target, int kind, float phase, string name)
    {
        material.SetFloat("_Case", kind); material.SetFloat("_Phase", phase);
        RenderTexture.active = target; GL.Clear(true, true, Color.clear);
        Graphics.Blit(material.GetTexture("_MainTex"), target, material, 0);
        var image = new Texture2D(256, 256, TextureFormat.RGBA32, false, true);
        RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); image.Apply(); RenderTexture.active = null;
        File.WriteAllBytes("Evidence/" + name + ".png", image.EncodeToPNG()); return image;
    }

    /// <summary>Stops on an observable contract failure.</summary>
    private static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}
