# Outlines, selection and X-ray

Unity 6.7 / URP 17.7. Open for ink lines, a highlight around the picked object, silhouettes behind walls. [Sprite outlines](sprite-outlines.md) and [toon light](toon.md) are separate.

| Look | Route |
| --- | --- |
| Outline on some objects | second pass or material: back faces pushed outward |
| Ink lines on everything | one full-screen pass on depth and normals |
| Thick outline around the selected object, also behind walls | mask of the object, then a full-screen pass |
| Colored silhouette behind walls | Renderer Feature Render Objects |

**1. Pushed-out back faces.** HLSL: pass Outline of UrpToon in [templates](../shader-authoring/templates.md), constant pixel width. Graph: Unlit, Render Face **Back**, Position = Position (Object) + Normal × 0.02, as second material. 2 to 3 pixels, 4 for selection. Gaps at hard edges: store smoothed normals in a UV channel and push along those. Depth Priming off.

**2. Ink lines on the whole screen.** Shipped graph `PostProcessEdgeDetection`, sample Production Ready Shaders (Edge Thickness 2, Depth Step 0.01, Normal Step 0.2), in a **Full Screen Pass Renderer Feature**, Requirements Depth and Normal, Before Rendering Post Processing. HLSL body for the full-screen template:

```hlsl
// include DeclareDepthTexture.hlsl and DeclareNormalsTexture.hlsl of the URP ShaderLibrary
float Eye(float2 uv) { return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams); }
float Edge(float2 uv, float2 px)                                         // px = width / _ScreenParams.xy, width 1 to 2
{
    float2 a = uv + px * 0.5, b = uv - px * 0.5, c = uv + px * float2(0.5, -0.5), d = uv - px * float2(0.5, -0.5);
    float4 e = float4(Eye(a), Eye(b), Eye(c), Eye(d));
    float depth  = length(e.xz - e.yw) / min(min(e.x, e.y), min(e.z, e.w));   // relative: same line near and far
    float normal = length(float2(distance(SampleSceneNormals(a), SampleSceneNormals(b)),
                                 distance(SampleSceneNormals(c), SampleSceneNormals(d))));
    return max(smoothstep(0.05, 0.1, depth), smoothstep(0.4, 0.6, normal));
}
```

`col = lerp(scene, ink, Edge(uv, px))`. Floors at a flat angle turn black: raise 0.05 and leave the work to the normals.

**3. Selection outline**
1. Renderer Feature: draw the selected renderers white (Unlit) into an own R8 texture of the screen size. Without depth test the outline shows through walls.
2. Full-screen pass: `m` = mask at the pixel, `g` = largest mask in 8 directions at the width (3 to 5 pixels) and at half of it.
3. `outline = saturate(g - m)` in the accent color, HDR 1 to 1.5; add `m * 0.08` inside.

Skeleton: [Renderer Features](../authoring/shaders-urp-features.md). If walls may hide it, route 1 as a second material is enough. HDRP ships `HighlightFullscreen` in Fullscreen Samples.

**4. Silhouette behind walls** (Render Objects, no code)
1. Layer `Hero`; remove it from the renderer's Opaque Layer Mask.
2. Render Objects A: Event AfterRenderingOpaques, layer Hero, Overrides: Material = flat Unlit color, Depth Test **Greater**, Write Depth off.
3. Render Objects B below A: same layer, no overrides. In the other order the arm shows through the chest.

Dotted version: sample URP Package Samples, OcclusionEffect (`Dither_Graph`).

**Colors**: one meaning each, such as selected = warm yellow, enemy = red, ally = blue; hover 60 % of the selected width.

**What goes wrong**: transparent objects have no line (no depth or normals: route 3); lines flicker (inject before post-processing so that anti-aliasing smooths them).

Sources: Shader Graph 17.7 `PostProcessEdgeDetection`; URP 17.7 `RenderObjects.cs`.
