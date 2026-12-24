## Camera stacking and render captures

Open when: drawing first-person hands, weapons, 3D inventory or UI with an extra camera, or rendering a camera to a texture or file (screen grabs, thumbnails, photo mode).

Every camera costs culling and render time: read [Cameras, lights and shadows](../lighting/cameras-lights-shadows.md) first. Post FX: [Post-processing and grading](post-processing-grading.md).

**Camera stack** (**[URP]**)
1. Create a Camera, remove its Audio Listener, set Render Type **Overlay**.
2. Give the overlay content its own layer (e.g. `FirstPerson`); set the overlay camera's Culling Mask to that layer and remove the layer from the Base camera's Culling Mask.
3. Base camera > **Stack** > **+** the overlay camera. Later cameras in the list draw on top. An Overlay camera outside a stack renders nothing.
4. The overlay camera keeps its own field of view, so hands and weapons do not stretch with the world FOV. Turn on its **Clear Depth** so they never clip into walls.
5. UI on an overlay: Canvas Render Mode Screen Space - Camera with that camera assigned.
6. Disable overlay cameras while their content is hidden: each one still culls and renders. URP skips a camera's passes only when its Culling Mask shares no layer with the renderer's layer masks (hiding objects does not count), so give each camera only its layers.
7. Enable post-processing only on the last camera in the stack, so it runs once. Temporal upscalers do not run on stacked cameras.

From code (`UnityEngine.Rendering.Universal`):
```csharp
var data = baseCamera.GetUniversalAdditionalCameraData();
data.cameraStack.Add(overlayCamera);   // Remove(overlayCamera) to drop it
```
The overlay camera's own data must have `renderType = CameraRenderType.Overlay`.

**Cheaper alternative for a weapon or hands layer**: no second camera. Exclude the layer from the Universal Renderer Data's Opaque Layer Mask, add Renderer Feature **Render Objects** (event After Rendering Opaques, Layer Mask = that layer, Overrides > Camera > Field Of View). The same feature with a material override and Depth Test Greater draws silhouettes of a character hidden behind walls (plus a plain Render Objects pass for the visible part). Override Mode Shader keeps material properties but is slower and breaks the SRP Batcher.

**Render a camera to a texture** (`UnityEngine.Rendering`):
```csharp
var request = new RenderPipeline.StandardRequest { destination = captureRT };
if (RenderPipeline.SupportsRenderRequest(cam, request))
    RenderPipeline.SubmitRenderRequest(cam, request); // renders now, synchronously
```
- Create `captureRT` (`new RenderTexture(1920, 1080, 24)`) once, reuse it, `Release()` it when done.
- **[URP]** The camera takes its color format from `captureRT`: the default ARGB32 cuts light above 1 before bloom and tone mapping. For HDR use `RenderTextureFormat.ARGBHalf` and `Graphics.Blit` to an ARGB32 texture before `ReadPixels`.
- To save: `RenderTexture.active = captureRT; tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();` then `File.WriteAllBytes(path, tex.EncodeToPNG())`. Reuse `tex`, restore the previous `RenderTexture.active`. `ReadPixels` stalls the CPU on the GPU; for frequent captures use `AsyncGPUReadback.Request(captureRT, 0, OnReadback)`.
- **[URP]** `UniversalRenderPipeline.SingleCameraRequest` renders only that camera, not its stack.
- Screenshot of the final screen with overlay UI: `ScreenCapture.CaptureScreenshot(path)`.
- Write files to `Application.persistentDataPath` in builds; `Application.dataPath` is read-only or packed on most platforms.
