# SRA-02: Paint, coatings, rust and carbon fiber

Follow [conventions](conventions.md). Lit opaque surface for vehicles, machines and weathered props across realistic/stylized games. Use UV or stable triplanar maps; paint/rust/dirt masks are linear data.

**Properties:** `_LayerMask` Texture2D R coverage, `_PaintColor` Color, `_BaseMetalColor` Color, `_PaintRoughness`/`_MetalRoughness` Float [0,1], optional coat strength/roughness supported by target. Artistic starts: paint roughness 0.25, metal 0.4; rust roughness 0.8. Coat features must be enabled in the actual shader target/material mode.

**Graph:** Sample mask → Saturate m; Lerp(metalColor,paintColor,m) → Base Color; One Minus m → Metallic for fully covered dielectric paint; Lerp(metalRoughness,paintRoughness,m) → One Minus → Smoothness. Blend/reorient layer normals with the same mask. For rust replace paint branch with rusty color/roughness and height variation. [Mask blending](../shader-techniques/masks.md), [normal blending](../shader-techniques/normals.md).

**HLSL:** `metallic=1-m; albedo=lerp(substrate,coatColor,m); smoothness=1-lerp(r0,r1,m)` in the Lit surface setup. This mask describes layer coverage; intermediate metallic pixels approximate subpixel mixtures. A transparent dielectric clear coat above intact metal is a separate reflection lobe, not this metallic interpolation. Use supported coat inputs or label the simpler single-lobe finish.

**Variations:** car paint layers body color, metallic flakes and clear coat; flake density must filter at distance. Carbon fiber uses two crossing weave directions, alternating tow masks and normal/roughness detail under coat; the fibers are not bulk metallic. Anodization/pearlescence links [iridescence](iridescence.md). Wetness lowers selected roughness and changes color by a controlled mask; do not turn water into metal.

Runtime drives wetness/wear coverage or swaps variants; persistent damage uses a paint/interaction texture with explicit ownership. Low: painted coverage mask; richer: independent coat lobe, height wear, directional fiber response. Test mask endpoints, scratch scale, continuity across UV seams and highlight movement. Too-glossy rust suggests an inverted roughness channel; noisy glitter suggests unresolved flakes, not necessarily incorrect light color.

Sources: [Filament material layering](https://google.github.io/filament/main/materials.html), [Unity Lit samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Production-Ready-Lit.html). [Sampling limits](../shaders/texture-sampling.md).
