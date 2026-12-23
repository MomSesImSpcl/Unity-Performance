using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Checks finite pixel, shockwave, ordered dither and ping-pong feedback mechanisms.</summary>
public static class PostProbeMath
{
    /// <summary>Checks expected regions/sequences rather than generic changed-pixel counts.</summary>
    public static void Run()
    {
        Material material = null; Texture2D source = null, image = null, red = null, blue = null, green = null;
        RenderTexture target = null, historyA = null, historyB = null; int exit = 0;
        try
        {
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Probe/PostMath.shader");
            if (shader == null || ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Math shader import");
            material = new Material(shader); ShaderUtil.CompilePass(material, 0, true);
            if (ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Math shader compilation");
            source = new Texture2D(256, 256, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++) source.SetPixel(x, y, new Color((x + 0.5f) / 256, (y + 0.5f) / 256, 0.1f, 1));
            source.Apply(); target = MakeTarget(); historyA = MakeTarget(); historyB = MakeTarget(); Directory.CreateDirectory("Evidence");
            material.SetFloat("_Case", 0); Graphics.Blit(source, target, material); image = Read(target, "pixel-grid");
            Check(Mathf.Abs(image.GetPixel(10, 128).r - 0.125f) < 0.01f && Mathf.Abs(image.GetPixel(110, 128).r - 0.375f) < 0.01f, "Pixel cell centers");
            UnityEngine.Object.DestroyImmediate(image); material.SetFloat("_Case", 1); Graphics.Blit(source, target, material); image = Read(target, "shockwave");
            Check(Mathf.Abs(image.GetPixel(128, 128).r - 0.5f) < 0.01f, "Shockwave center unchanged");
            Check(image.GetPixel(205, 128).r > 0.825f, "Shockwave ring displaced");
            Check(Mathf.Abs(image.GetPixel(250, 128).r - 250.5f / 256) < 0.01f, "Shockwave exterior unchanged");
            UnityEngine.Object.DestroyImmediate(image); material.SetFloat("_Case", 2); Graphics.Blit(source, target, material); image = Read(target, "ordered-dither");
            int white = 0;
            foreach (Color pixel in image.GetPixels()) { Check(pixel.r < 0.01f || pixel.r > 0.99f, "Dither levels"); if (pixel.r > 0.5f) white++; }
            Check(white == 32768, "Half-coverage ordered dither"); UnityEngine.Object.DestroyImmediate(image); image = null;
            red = Solid(Color.red); blue = Solid(Color.blue); green = Solid(Color.green); material.SetFloat("_Case", 3);
            Graphics.Blit(red, historyA); material.SetTexture("_History", historyA); Graphics.Blit(blue, historyB, material);
            image = Read(historyB, "feedback-purple"); Check(Vector4.Distance(image.GetPixel(128, 128), new Color(0.5f, 0, 0.5f, 1)) < 0.01f, "Known feedback step one");
            UnityEngine.Object.DestroyImmediate(image); material.SetTexture("_History", historyB); Graphics.Blit(green, historyA, material);
            image = Read(historyA, "feedback-sequence"); Check(Vector4.Distance(image.GetPixel(128, 128), new Color(0.25f, 0.5f, 0.25f, 1)) < 0.01f, "Known feedback step two");
            UnityEngine.Object.DestroyImmediate(image); Graphics.Blit(green, historyB); image = Read(historyB, "feedback-reset");
            Check(Vector4.Distance(image.GetPixel(128, 128), Color.green) < 0.01f, "History reset copies current");
            File.WriteAllText("Evidence/math.txt", "Unity=" + Application.unityVersion + "\nAPI=" + SystemInfo.graphicsDeviceType + "\n256x256 linear fixtures: cell-center sampling; center/ring/exterior shockwave checks; 32768 white dither pixels; red-blue-green feedback sequence and explicit reset. Isolated Graphics.Blit math; no per-camera reprojection/history manager acceptance.");
            Debug.Log("POST_MATH_PASSED");
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        finally
        {
            RenderTexture.active = null;
            foreach (UnityEngine.Object asset in new UnityEngine.Object[] { material, source, image, red, blue, green }) if (asset != null) UnityEngine.Object.DestroyImmediate(asset);
            foreach (RenderTexture texture in new[] { target, historyA, historyB }) if (texture != null) { texture.Release(); UnityEngine.Object.DestroyImmediate(texture); }
        }
        EditorApplication.Exit(exit);
    }

    /// <summary>Allocates one independently owned linear history/output target.</summary>
    private static RenderTexture MakeTarget() { var texture = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear); texture.Create(); return texture; }
    /// <summary>Creates a known one-pixel linear input.</summary>
    private static Texture2D Solid(Color color) { var texture = new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true); texture.SetPixel(0, 0, color); texture.Apply(); return texture; }
    /// <summary>Captures and retains a finite image for expected-region assertions.</summary>
    private static Texture2D Read(RenderTexture target, string name)
    {
        RenderTexture.active = target; var image = new Texture2D(256, 256, TextureFormat.RGBAFloat, false, true);
        image.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); image.Apply(); RenderTexture.active = null;
        File.WriteAllBytes("Evidence/" + name + ".png", image.EncodeToPNG()); return image;
    }
    /// <summary>Stops at the first incorrect expected output.</summary>
    private static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}
