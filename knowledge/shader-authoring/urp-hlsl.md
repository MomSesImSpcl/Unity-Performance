# Construct a handwritten URP shader

Unity 6.7 / URP 17.7. Start with the [minimal unlit template](unlit-template.md); the existing [porting overview](../authoring/shaders-urp-hlsl.md) covers Built-in conversion and 6.7 lighting integrations.

1. Define the material properties and stable reference names. Put numeric material values in a shared `UnityPerMaterial` constant buffer; keep textures/samplers outside. Reuse that declaration across all passes.
2. Set the compatible SubShader tag and choose the pass LightMode for the selected renderer. `SRPDefaultUnlit` is a simple unlit route; lit Forward/ForwardOnly/GBuffer passes require their actual lighting contract. A name on a pass does not implement that contract.
3. Use Core.hlsl and its transform/sampling helpers. Attributes are mesh inputs, Varyings are stage outputs; include the needed UV, color, normal, tangent and position data only with explicitly named spaces. Support instancing/stereo through the target macros rather than writing one eye's matrices manually.
4. Build the fragment path incrementally: texture UV transform → sample → color/mask math → surface output. Vertex color can carry tint or authored masks, but declare its meaning; particles/UI have existing color/alpha semantics to preserve.
5. To receive scene lighting, use the matching Lighting.hlsl data/functions or adapt a versioned Lit implementation. Construct SurfaceData/InputData consistently with normals, view, shadows, fog, GI and rendering-layer requirements. URP's additional-light/cluster and 6.7 light-falloff/GI switches are version-specific; retain the [existing 6.7 notes](../authoring/shaders-urp-hlsl.md).
6. Add [required companion passes](passes.md): use the same deformation and alpha test in color/depth/shadow; provide previous-frame data for motion. Confirm pass selection in the actual renderer, including SSAO/deferred paths when supported.

For transparent adaptation, set Queue/RenderType, Blend, ZWrite and alpha math together; do not merely return an alpha below one from an opaque pass. For clipping, call `clip(alpha-cutoff)` and keep that test consistent in companion passes. [Transparency](../shader-techniques/transparency.md).

Compile the actual material variants in a small scene and in a Player; test renderer features and shadow/depth consumers. A basic unlit shader does not demonstrate full PBR, shadow, instancing or XR acceptance just because its base variant compiles. [Validation](validation.md), [existing correctness](../shaders/shader-correctness.md).

Sources: [URP basic structure](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom-shaders-urp/writing-shaders-urp/basic-unlit-structure), [URP 6.7 source](https://github.com/Unity-Technologies/Graphics/tree/6000.7/staging/Packages/com.unity.render-pipelines.universal/Shaders).
