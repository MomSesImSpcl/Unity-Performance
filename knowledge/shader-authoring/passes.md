# LightMode tags, matching passes, queue and stencil

Unity 6.7 / URP 17.7. Graph targets generate their passes. A handwritten shader declares them; code and include files: [complete URP shader](unlit-template.md). Render state names: [ShaderLab render state](../shaders/shaderlab-render-state.md).

| `LightMode` | Drawn by URP |
| --- | --- |
| `UniversalForward` | Forward and Forward+. In Deferred it needs a `UniversalGBuffer` pass beside it |
| `UniversalForwardOnly` | every rendering path, always with its own lighting |
| `SRPDefaultUnlit`, or no tag | every rendering path and the 2D Renderer, **in addition** to one of the two above: a fault for a second color pass, the way to add an outline pass on purpose. A skybox draws only with no tag |
| `UniversalGBuffer` | Deferred and Deferred+, lit later by URP's light loop |
| `ShadowCaster` | shadow maps |
| `DepthOnly` | depth prepass and depth priming |
| `DepthNormals`, `DepthNormalsOnly` | prepass with normals. Deferred draws only `DepthNormalsOnly` there |
| `MotionVectors`, `XRMotionVectors` | object motion for TAA, motion blur, Application SpaceWarp |
| `Meta` | light baking |
| `Universal2D`, `NormalsRendering` | 2D Renderer: color and light normals |
| a name of your own | nothing, unless a Renderer Feature asks for it |

**Toon or other own lighting in a Deferred renderer**: tag the color pass `UniversalForwardOnly` and add `DepthNormalsOnly`, `DepthOnly` and `ShadowCaster`. The object is then lit forward, beside the deferred ones. A G-buffer pass cannot carry a custom light response.

**Same shape in every pass.** Position and `clip()` must give identical results in color, shadow, depth, normals and motion; share the functions in `HLSLINCLUDE`. A `UsePass` of URP Lit's shadow on a waving or dissolving surface casts the undeformed shadow. Shadow vertex:

```hlsl
float3 biased = ApplyShadowBias(positionWS, normalWS, lightDirectionWS); // Shadows.hlsl
output.positionCS = ApplyShadowClamping(TransformWorldToHClip(biased));
```

**Motion of an animated vertex.** Graph: Graph Settings > Additional Motion Vectors = Time Based when the movement depends only on the Time node, Custom when a script drives it. HLSL: compute the offset a second time with `_LastTimeParameters.x` instead of `_Time.y`, transform it with `UNITY_PREV_MATRIX_M` and `_PrevViewProjMatrix`; values set by script need a second property with last frame's value. URP writes no motion for transparent materials.

**Queue decides what a shader can read.** Up to 2500 (Geometry 2000, AlphaTest 2450) URP draws the object as opaque; above it (Transparent 3000) after the skybox and the copy of the opaque color. A shader that samples Scene Color or Scene Depth belongs in the Transparent queue, and other transparent objects are missing in both textures. The queue sets no `Blend` or `ZWrite`; set all three: [transparency](../shader-techniques/transparency.md).

**Stencil.** Bits 0 to 3 are free: `Ref` 1 to 15 with `ReadMask 15` and `WriteMask 15`. Bits 4 to 7 belong to the deferred renderer, which also overwrites the stencil settings of opaque materials; use Forward or Forward+ for stencil effects. uGUI masks need the stencil properties of the [Canvas contract](ui-canvas.md).

**Check** in the Frame Debugger that the object appears in the shadow map, the depth prepass and the color pass, and that its shadow has the deformed or cut shape.

Sources: URP `Runtime/UniversalRenderer.cs`, `Runtime/StencilUsage.cs`, `Shaders/Lit.shader`; Manual `urp/features/motion-vectors-shader-support`.
