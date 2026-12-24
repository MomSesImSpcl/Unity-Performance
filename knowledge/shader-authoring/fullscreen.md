# Full-screen effects

Unity 6.7 / URP 17.7. Open to change the finished camera picture: damage vignette, screen distortion, pixelation, screen outline, transition wipe. Bloom, grading, vignette, grain, chromatic aberration and depth of field already exist as Volume overrides: use those first. Ready graphs for edge detection, halftone, rain on the lens, underwater and VHS: Shader Graph sample **Production Ready Shaders**, folder PostProcess.

**Set up**
1. Make the material: graph (Create > Shader Graph > URP > Fullscreen Shader Graph) or `UrpFullscreen.shader` ([templates](templates.md)).
2. Select the Renderer asset that the camera uses > Add Renderer Feature > **Full Screen Pass Renderer Feature** > assign Pass Material.
3. Set the fields:

| Field | Value |
| --- | --- |
| Injection Point | **Before Rendering Post Processing** for effects that belong to the scene: bloom and tone mapping still follow, colors are HDR. **After Rendering Post Processing** (default) for effects on the final picture, such as palettes and wipes |
| Fetch Color Buffer | on when the effect reads the picture; off for a pure overlay with blending |
| Requirements | Depth, Normal or Motion only if the shader reads them, otherwise those textures are empty or old |
| Bind Depth-Stencil | on for a stencil test or depth test against the scene |

A Canvas in Screen Space - Overlay is drawn later and stays untouched. The feature does not run for preview and reflection cameras.

**Graph**: Screen Position (Default) → change the UV → **URP Sample Buffer** (Source Buffer: Blit Source) → color math → Base Color. This node loads one exact pixel: no filtering, and outside 0 to 1 it returns nothing useful, so distortion looks blocky and shows broken borders. For a filtered, clamped sample use a Custom Function file instead of the node, never both in one graph:

```hlsl
TEXTURE2D_X(_BlitTexture);
void SampleSource_float(float2 UV, out float4 Color)
{
    Color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, saturate(UV));
}
```

Scene Color is not the same picture: it is the copy made before transparent objects.

**HLSL**: include `Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl`. It supplies the vertex function `Vert`, `input.texcoord`, `_BlitTexture` and `_BlitTexture_TexelSize`. States: `Cull Off ZWrite Off ZTest Always`.

**Build the effect**
- One `_Strength` from 0 to 1 that ends in `lerp(source, effect, _Strength)`; at 0 disable the feature (`feature.SetActive(false)`), it otherwise still costs a full pass.
- Keep circles round: `p = (uv - 0.5) * float2(width / height, 1)`.
- Line and block sizes in pixels: divide by `_BlitTexture_TexelSize.zw`. At a Render Scale below 1 these are render pixels, not display pixels.
- Outlines from [depth](../shader-techniques/depth.md) and normals: [outline family](../shader-recipes/outlines-selection.md). Looks: [screen style](../shader-recipes/fullscreen-stylization.md).

**What goes wrong**
- Black or gray screen: Fetch Color Buffer off, or no source read in the shader.
- Nothing happens: feature on another Renderer asset than the camera's.
- Colors wash out or clip: a palette effect placed before tone mapping, or an HDR effect after it.

Blended through Volumes: [own effect](../post-processing-authoring/renderer-volume.md). Several passes, blur: [custom effects](../post-processing/custom-postfx-render-graph.md) and [URP features](../authoring/shaders-urp-features.md).

Sources: URP `FullScreenPassRendererFeature.cs`, `UniversalSampleBufferNode.cs`; Core `Blit.hlsl`.
