// A small picture of the screen for a save slot, without a stop: the GPU makes it small, a worker turns it into a JPG of 10 to 20 KB.
//
//   yield return new WaitForEndOfFrame();                                         // before the menu shows
//   SlotPicture.Take(jpg => _picture = jpg);                                      // some frames later; null after an error
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

/// <summary>Takes the picture of a save slot. Take it when the player opens the menu, before the menu shows, not when the save is written.</summary>
public static class SlotPicture
{
    /// <summary>Width in pixels.</summary>
    private const int Width = 320;

    /// <summary>Height in pixels.</summary>
    private const int Height = 180;

    /// <summary>Quality of the JPG, 1 to 100.</summary>
    private const int Quality = 80;

    /// <summary>Format of the pixels from the screen to the encoder.</summary>
    private const GraphicsFormat Format = GraphicsFormat.R8G8B8A8_SRGB;

    /// <summary>Takes the picture. Call it after <see cref="WaitForEndOfFrame"/>, with the menu hidden.</summary>
    /// <param name="done">Gets the JPG on the main thread some frames later, or <see langword="null"/> after an error.</param>
    public static void Take(Action<byte[]> done)
    {
        var full = RenderTexture.GetTemporary(new RenderTextureDescriptor(Screen.width, Screen.height, Format, 0) { useMipMap = true, autoGenerateMips = false });
        full.filterMode = FilterMode.Trilinear; // the smaller picture reads a fitting mip: no flicker of single pixels
        var small = RenderTexture.GetTemporary(Width, Height, 0, Format);
        ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
        full.GenerateMips();
        bool isUpsideDown = SystemInfo.graphicsUVStartsAtTop;
        Graphics.Blit(full, small, new Vector2(1f, isUpsideDown ? -1f : 1f), new Vector2(0f, isUpsideDown ? 1f : 0f));
        RenderTexture.ReleaseTemporary(full);
        AsyncGPUReadback.Request(small, 0, Format, request =>
        {
            RenderTexture.ReleaseTemporary(small);
            if (request.hasError) done(null);
            else Encode(request.GetData<byte>().ToArray(), done);
        });
    }

    /// <summary>Makes the JPG on a worker, on the Web on the main thread. <i>Only the form with a <c>byte[]</c> may run on a worker.</i></summary>
    /// <param name="pixels">The pixels.</param>
    /// <param name="done">See <see cref="Take"/>.</param>
    private static async void Encode(byte[] pixels, Action<byte[]> done)
    {
        byte[] jpg = null;
        try
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            jpg = ImageConversion.EncodeArrayToJPG(pixels, Format, Width, Height, 0, Quality);
            await Task.CompletedTask;
#else
            jpg = await Task.Run(() => ImageConversion.EncodeArrayToJPG(pixels, Format, Width, Height, 0, Quality));
#endif
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        done(jpg);
    }
}
