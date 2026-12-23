using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>Checks an original identity/color-swap strip through actual URP Color Lookup.</summary>
public static class PostProbeLut
{
    /// <summary>Validates table dimensions, numeric encoding and visible lookup output.</summary>
    public static void Run()
    {
        Texture2D identity = null, swapped = null, invalid = null; int exit = 0;
        try
        {
            using (var fixture = new PostProbeBuiltins.Fixture())
            {
                Color original = fixture.Capture("lut-original");
                // Scene creation unloads unreferenced assets, so create tables after that boundary.
                identity = MakeLut(32, false); swapped = MakeLut(32, true); invalid = MakeLut(16, false);
                var lookup = fixture.Profile.Add<ColorLookup>(); lookup.texture.Override(identity); lookup.contribution.Override(1);
                if (!lookup.ValidateLUT()) throw new InvalidOperationException("Identity LUT rejected; live N=" + UniversalRenderPipeline.asset.colorGradingLutSize + "; texture=" + identity.width + "x" + identity.height + "; format=" + identity.graphicsFormat);
                Color neutral = fixture.Capture("lut-identity");
                if (Vector4.Distance(original, neutral) > 0.02f) throw new InvalidOperationException("Identity LUT changed output");
                lookup.texture.Override(swapped); Color changed = fixture.Capture("lut-swapped");
                if (Mathf.Abs(changed.r - original.b) > 0.025f || Mathf.Abs(changed.b - original.r) > 0.025f)
                    throw new InvalidOperationException("LUT orientation/channel mapping incorrect");
                lookup.texture.Override(invalid);
                if (lookup.ValidateLUT()) throw new InvalidOperationException("Mismatched LUT size accepted");
                File.WriteAllText("Evidence/lut.txt", "Unity=" + Application.unityVersion + "\nOriginal=" + original + "\nIdentity=" + neutral + "\nSwapped=" + changed + "\n32x32x32 strip, nonsRGB linear container, generated at (r+b*N,g). Actual URP Color Lookup and mismatched-size rejection checked. PNG reimport/external editor workflow and HDR display output remain untested.");
            }
            Debug.Log("POST_LUT_PASSED");
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        finally { foreach (Texture2D texture in new[] { identity, swapped, invalid }) if (texture != null) UnityEngine.Object.DestroyImmediate(texture); }
        EditorApplication.Exit(exit);
    }

    /// <summary>Generates the exact documented bottom-up numeric strip layout.</summary>
    private static Texture2D MakeLut(int size, bool swap)
    {
        var texture = new Texture2D(size * size, size, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        for (int b = 0; b < size; b++) for (int g = 0; g < size; g++) for (int r = 0; r < size; r++)
            texture.SetPixel(r + b * size, g, new Color((swap ? b : r) / (float)(size - 1), g / (float)(size - 1), (swap ? r : b) / (float)(size - 1), 1));
        texture.Apply(); return texture;
    }
}
