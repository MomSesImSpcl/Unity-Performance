# SRA-25: Particle, trail, ribbon and physical-effect shading

Follow [conventions](conventions.md) and [particle/VFX contract](../shader-authoring/particles-vfx.md). Unlit/Lit particle or VFX-supported target; renderer streams, current/next flipbook UV, vertex color/lifetime/custom data and geometry must be explicit. A shader does not choose emission/motion on its own.

**Properties:** `_BaseMap`, `_Tint` HDR, `_Erosion`, `_SoftDistance` >0 eye units, `_Distortion` UV units, `_Emission`, normal/flow maps as needed. Artistic start: 0.2 m soft contact for meter-scale particles; this is not a universal particle thickness.

**Graph:** particle UV/flipbook → Sample Texture → multiply renderer color/tint; sampled alpha × vertex alpha × shape/age/erosion → Alpha. Valid scene depth minus particle eye distance → Saturate after division → multiply coverage for soft intersections. Match alpha/premultiplication to target. HLSL Attributes/Varyings must map enabled streams exactly; a custom-data value is not available merely because a property has the same name.

**Flames/smoke/explosions:** [flipbooks](../shader-techniques/flipbooks.md), ramped noise, lifetime alpha/emission; smoke uses intentional lit/unlit/normal/six-way data and does not become physical volume lighting from an emissive ramp. Embers/sparks use tiny mesh/billboard coverage and color envelopes. Heat haze/shockwaves use a masked distortion layer with scene color; zero distortion outside the mask. Splashes use mesh/flipbook/liquid particles, not a flat water tint.

**Trails/ribbons:** UV along age/distance and across width must match Trail/Line/particle export; fade ends and edges, scroll detail along length, keep seams stable. Sword trails/slashes can use a curved ribbon mesh with a stroke mask. Stretching a texture means UV mode/geometry differs from the intended mapping. Damage/impact cracks use a stable projected/local mask and an event envelope; burning links [erosion](dissolve-burning.md).

Low route: single padded texture with lifetime tint; richer: blended flipbook, normal/flow lighting, depth-soft contact and distortion. Runtime owns custom stream values, texture references and effect state; VFX Graph attribute interpolation is distinct from Particle System vertex streams.

Verify lifetime endpoints, source alpha, random phases, soft intersection against participating depth geometry, trails at turns and camera angles. Opaque rectangles suggest alpha/vertex-color/blend errors; missing age suggests streams; dark edges suggest double premultiply. [Existing GPU ladder](../shaders/gpu-optimization-ladder.md).

Sources: [17.7 particle samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Particle-Shaders.html), [existing VFX setup](../authoring/vfx-authoring.md).
