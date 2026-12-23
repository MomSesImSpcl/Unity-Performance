# Full-screen effect with Shader Graph

Unity 6.7 / Shader Graph 17.7 / URP. Good for color changes and masks without code. For blur, history or a strength that blends through Volumes take the [PostEffect template](renderer-volume.md).

**Fastest start**: Renderer asset > Add Renderer Feature > **Full Screen Pass Renderer Feature** > Pass Material > **New** > ShaderGraph Fullscreen. Creates and connects both.

**Settings of the feature**

| Setting | Value |
| --- | --- |
| Injection Point | After Rendering Post Processing at the start; Before for light, fog, distortion |
| Fetch Color Buffer | on, or the graph has no picture |
| Requirements | None; Depth, Normal, Motion only if read. Color is something else: only opaque things |
| Pass index | 0 |

It runs in the Scene view and in every camera, also stacked ones, and ignores the camera's Post Processing switch.

**Example: gray with strength**
1. Blackboard: Float `_Blend`, 0 to 1, default 0.
2. Node **URP Sample Buffer**; change Source Buffer from Normal World Space to **Blit Source**.
3. Its output → Dot Product with (0.2126, 0.7152, 0.0722).
4. Lerp: A = Blit Source, B = the dot product, T = `_Blend` → Base Color.
5. **Set `_Blend` to 1 on the material**, or nothing changes.

**The picture is not filtered.** URP Sample Buffer reads one whole pixel: shifts below half a pixel do nothing, warps step, borders read outside. For every effect that moves the picture use a Custom Function node (Type File) instead:

```hlsl
#ifndef SAMPLE_SOURCE_INCLUDED
#define SAMPLE_SOURCE_INCLUDED
#ifdef SHADERGRAPH_PREVIEW
void SampleSource_float(float2 UV, out float4 Out) { Out = float4(UV, 0, 1); }
#else
TEXTURE2D_X(_BlitTexture);
void SampleSource_float(float2 UV, out float4 Out)
{ Out = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, UV, 0); }
#endif
#endif
```
Do not mix it with a URP Sample Buffer node set to Blit Source in the same graph: `_BlitTexture` would be declared twice.

**Useful nodes**
- Screen Position (Default) = uv. Round circles: (uv - 0.5) × (Screen Width ÷ Height, 1).
- World position of what is visible: **Position node, World**, Requirements Depth. Perspective only.
- Posterize = `floor(In × Steps) / Steps`: 4 steps never reach white. Better: `floor(In × (Steps - 1) + 0.5) / (Steps - 1)`.
- Dither gives In minus a pattern: a Step node must follow.
- Colorspace Conversion Linear to sRGB before rounding or comparing colors, back afterwards.
- Contrast works around 0.22 and gives negative values in the dark: Saturate after it.

**Finished graphs to learn from or use**: Shader Graph sample Production Ready Shaders > PostProcess: VHS, HalfTone, EdgeDetection, RainOnLens, Underwater. Template Fullscreen Basic URP: saturation, contrast, tint.

Animate from code through the feature's material: `material.SetFloat("_Blend", x)`; it is an asset, so set it back when you leave Play mode, or use a copy.
