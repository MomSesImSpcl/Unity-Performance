using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Executes the exact documented compute kernel at a non-multiple dispatch size.</summary>
public static class ShaderProbeCompute
{
    /// <summary>Checks every numeric output pixel, including right/top guard boundaries.</summary>
    public static void Run()
    {
        RenderTexture target = null; Texture2D image = null; int exit = 0;
        try
        {
            if (!SystemInfo.supportsComputeShaders) throw new InvalidOperationException("Compute unavailable");
            const int width = 19, height = 13;
            ComputeShader shader = AssetDatabase.LoadAssetAtPath<ComputeShader>("Assets/Probe/Fill.compute");
            if (shader == null) throw new InvalidOperationException("Kernel import failed");
            int kernel = shader.FindKernel("Fill"); shader.GetKernelThreadGroupSizes(kernel, out uint tx, out uint ty, out uint tz);
            target = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear) { enableRandomWrite = true };
            if (!target.Create()) throw new InvalidOperationException("Writable texture creation failed");
            shader.SetInts("_Size", width, height); shader.SetTexture(kernel, "_Output", target);
            shader.Dispatch(kernel, (width + (int)tx - 1) / (int)tx, (height + (int)ty - 1) / (int)ty, 1);
            RenderTexture.active = target; image = new Texture2D(width, height, TextureFormat.RGBAFloat, false, true);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply(); RenderTexture.active = null;
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                Color actual = image.GetPixel(x, y); var expected = new Color((x + 0.5f) / width, (y + 0.5f) / height, 0, 1);
                if (Vector4.Distance(actual, expected) > 0.0001f) throw new InvalidOperationException("Kernel output mismatch at " + x + "," + y);
            }
            Directory.CreateDirectory("Evidence");
            File.WriteAllBytes("Evidence/compute.png", image.EncodeToPNG());
            File.WriteAllText("Evidence/compute.txt", "Unity=" + Application.unityVersion + "\nAPI=" + SystemInfo.graphicsDeviceType + "\nGPU=" + SystemInfo.graphicsDeviceName + "\n247 pixels checked; 19x13 dispatch; thread group=" + tx + "," + ty + "," + tz + "; tolerance=0.0001; exact documented kernel.");
            Debug.Log("COMPUTE_PASSED pixels=247");
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        finally
        {
            RenderTexture.active = null;
            if (image != null) UnityEngine.Object.DestroyImmediate(image);
            if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(exit);
    }
}
