# SRA-28: Sprite erosion, motion and surface states

Follow [conventions](conventions.md) and [sprite target/atlas](../shader-authoring/sprites-atlases.md). Atlas UV samples art; local UV drives masks/distortion. Keep source alpha, flip, renderer tint and mask/sort integration.

**Controls:** `_Amount` [0,1], `_EdgeWidth` >0 normalized field units, `_Distortion` local texels/UV, `_Phase`, `_FreezeMask` linear R, `_RootAnchor` UV/vertex-color mask. Artistic starts: distortion 1 sprite texel and edge width 0.05; test at final pixel size.

**Graph dissolve/burn:** local UV → stable field → threshold and retained-side edge; source atlas alpha constrains coverage/edge. Wire into the sprite target's actual alpha/clip blocks. Char then hot emission follows [erosion](../shader-techniques/erosion.md). Freeze uses a frost/crack mask to blend pale color/roughness/normal/emission where the target supports them; ordinary recoloring does not create ice geometry/refraction.

**Graph UV wobble:** local UV → add bounded sinusoid/noise × anchor → valid local→atlas remap → source sample. Outside samples return transparent or a declared edge policy; wrapping the whole atlas samples unrelated sprites. HLSL uses the same mapping with an explicit reject/padding policy. UV distortion changes texture content within the mesh, not the silhouette.

**Vertex motion:** Position Object + root-weighted bend/wobble → Vertex Position; derive anchor from stable local geometry/UV and preserve pivot/flip orientation. Sprite mesh density limits deformation. Bounds, depth/shadow behavior and CPU collisions follow [vertex rules](../shader-techniques/vertex-deformation.md). A tight mesh may not contain the margin required for large warp/outline.

**Variations:** sprite wind keeps base fixed; freezing adds cracks/frost; reflection uses a separate mirrored renderer/plane with fade/mask, not a flipped sample in the original silhouette; trails need a history renderer/geometry with owned state; sprite refraction needs supported camera color and renderer ordering, not a normal Sprite Lit assumption. [Particle/trail](particle-trails.md), [refraction](../shader-techniques/reflection-refraction.md).

Low: color/mask animation; richer: supported deformation, effect geometry and history resources. Runtime drives bounded phases/state and refreshes mapping when sprite changes. Verify animated atlas swaps, neighbor bleed, flips, pivot, source coverage, SpriteMask and pause/reset. Distorted black borders often mean missing RGB padding or sampling outside the allowed region. [Existing sampling](../shaders/texture-sampling.md).

Sources: [Cyanilux local UV](https://www.cyanilux.com/tutorials/sprite-local-uv/), [dissolve](https://www.cyanilux.com/tutorials/dissolve-shader-breakdown/).
