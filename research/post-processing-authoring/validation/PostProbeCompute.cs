using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Checks an original 2D post-image compute kernel with HDR/alpha and edge pixels.</summary>
public static class PostProbeCompute
{
    /// <summary>Checks every pixel at 19 by 13 rather than a thread-group multiple.</summary>
    public static void Run()
    {
        Texture2D input = null, output = null; RenderTexture target = null; int exit = 0;
        try
        {
            if (!SystemInfo.supportsComputeShaders) throw new InvalidOperationException("Compute unavailable");
            const int width = 19, height = 13;
            input = new Texture2D(width, height, TextureFormat.RGBAFloat, false, true);
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++) input.SetPixel(x, y, new Color(2f * (x + 0.5f) / width, (y + 0.5f) / height, 0.25f, 0.4f));
            input.Apply();
            ComputeShader shader = AssetDatabase.LoadAssetAtPath<ComputeShader>("Assets/Probe/PostGray.compute");
            int kernel = shader.FindKernel("Grayscale"); shader.GetKernelThreadGroupSizes(kernel, out uint tx, out uint ty, out uint tz);
            target = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear) { enableRandomWrite = true };
            if (!target.Create()) throw new InvalidOperationException("Writable output format unavailable");
            shader.SetTexture(kernel, "_Input", input); shader.SetTexture(kernel, "_Output", target); shader.SetInts("_Size", width, height); shader.SetFloat("_Blend", 1);
            shader.Dispatch(kernel, (width + (int)tx - 1) / (int)tx, (height + (int)ty - 1) / (int)ty, 1);
            RenderTexture.active = target; output = new Texture2D(width, height, TextureFormat.RGBAFloat, false, true);
            output.ReadPixels(new Rect(0, 0, width, height), 0, 0); output.Apply(); RenderTexture.active = null;
            for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
            {
                Color source = input.GetPixel(x, y); float expected = source.r * 0.2126f + source.g * 0.7152f + source.b * 0.0722f;
                Color actual = output.GetPixel(x, y);
                if (Vector4.Distance(actual, new Color(expected, expected, expected, 0.4f)) > 0.0002f) throw new InvalidOperationException("Compute mismatch at " + x + "," + y);
            }
            Directory.CreateDirectory("Evidence"); File.WriteAllBytes("Evidence/compute-gray.png", output.EncodeToPNG());
            File.WriteAllText("Evidence/compute.txt", "Unity=" + Application.unityVersion + "\nAPI=" + SystemInfo.graphicsDeviceType + "\n247 pixels at 19x13; 8x8 groups; HDR-valued input and alpha 0.4; tolerance 0.0002. Isolated 2D kernel, not camera/viewport/XR integration.");
            Debug.Log("POST_COMPUTE_PASSED pixels=247");
        }
        catch (Exception exception) { Debug.LogException(exception); exit = 1; }
        finally
        {
            RenderTexture.active = null;
            if (input != null) UnityEngine.Object.DestroyImmediate(input);
            if (output != null) UnityEngine.Object.DestroyImmediate(output);
            if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(exit);
    }
}
