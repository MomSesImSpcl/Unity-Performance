# Particle materials and shader contracts

Unity 6.7. Use the project's pipeline: Built-in particle shaders, URP Particles Unlit/Simple Lit/Lit or a suitable Shader Graph, HDRP-compatible transparent material/output. Built-in shaders do not automatically work in URP/HDRP. From code: [URP material](urp-material-script.md). Verify the actual shader asset and properties rather than assuming `_Color`/`_MainTex` or `Shader.Find` always works in a Player.

| Blend | Appropriate look / common failure |
| --- | --- |
| Straight alpha (`SrcAlpha, OneMinusSrcAlpha`) | Smoke, dust, painted cards; RGB must not already be premultiplied |
| Additive (`SrcAlpha, One` or shader-defined equivalent) | Sparks/glow; cannot darken bright backgrounds; fading depends on that shader's alpha use |
| Premultiplied (`One, OneMinusSrcAlpha`) | Smooth luminous-to-opaque transitions; color must already be multiplied by alpha. URP Particles Unlit does not do it: an alpha-only fade stays bright ([fading](urp-material-script.md)) |
| Multiply (shader-specific) | Darkening soot/shadows; white is neutral, black darkens; unsuitable for luminous fire cores |
| Alpha clipping | Hard-edged stylized/pixel cards; test aliasing and shadow behavior |

Baseline Shader Graph: UV → texture/mask; Vertex Color × texture color × tint → color/emission, texture alpha × Vertex Color alpha × opacity → Alpha. Select transparent surface, correct blend, face culling and depth behavior. For VFX Graph, enable Support VFX Graph on a supported graph target and map required attributes. Shuriken uses [vertex streams](modules-renderer-data.md) instead.

Soft particles fade by scene/particle depth separation. URP Soft Particles need the Depth Texture; opaque depth does not represent every transparent object. Scene Color/Opaque Texture refraction samples the copied scene, not arbitrary future transparent draws. Linearize depths and use the pipeline's screen-coordinate/XR helpers. [Water/refraction](../authoring/shaders-water-refraction.md).

Keep transparent ZWrite off unless a deliberate technique requires it; sorting cannot resolve every interpenetrating surface. Use bounded HDR emission, then assess bloom and exposure in bright/dark scenes. Bloom supplies a halo, not scene illumination. Preserve shader variants referenced only by generated materials; serialize references where possible and test Player builds. [Shader build settings](../rendering-engine/shader-build-settings.md).

Sources: [URP particle shader](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.7/manual/particles-unlit-shader.html), [streams](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVertexStreams.html), [Shader Graph 17.7](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/index.html).
