# 2D tilemap, material and VFX tips

2D lights and sprites: [2D rendering and lights](2d-rendering.md). Tilemap colliders (Delaunay, Composite Merge): [Physics colliders and 2D](../coding/physics-2d.md#tilemap-colliders-and-custom-outlines).

- **[2D]** Level colliders that never move: mark them **Static** for batching.
- **[2D]** Lit sprites: set the normal and mask maps as Secondary Textures of each sprite so one sprite material serves them all and they can batch (the e-book: one draw call instead of hundreds). Per-sprite materials that can't batch cost performance; check with the Frame Debugger.
- **[2D]** 2D IK: for two-bone limbs (humanoid arms, legs) the **Limb Solver** is the e-book's choice, fast and optimized for two bones. Longer bone chains: Chain (CCD); FABRIK adapts quickly to bones moved at runtime. Both get more accurate the more times they run.
- **[VFX Graph]** Weather over a camera-sized area (rain): **camera tiling** spawns particles in an AABox shape sized to the camera (slightly larger to avoid popping; Spawn mode Surface in 2D, Volume in 3D) instead of simulating the whole scene, so capacity and particle count shrink. The alternative: enable Frustum Culling on the effect to skip rendering off-camera particles.
- **[2D]** Sprite Atlas Analyzer (see [2D rendering](2d-rendering.md); install its package first) also reports sprite count and textures with different secondary texture counts in one atlas.
- **[2D]** Sprite Atlas packing: Read/Write off unless scripts read the pixels (on keeps a duplicate copy). **Tight Packing** packs by each sprite's Custom Outline, so check outlines first. Give sprites packed together the same number of secondary textures, or the secondary atlases hold much empty space. Max Texture Size never shrinks a sprite larger than it; a variant scale below 0.25 compresses twice. **Use Crunch Compression**: slowest to compress, smallest size, decompressed on the CPU before upload: measure load time on the lowest target device. A sprite in several atlases gets one picked at random at runtime.
- Test 2D light cost on the actual target hardware, including the lowest supported spec.

Sources: https://unity.com/resources/2d-game-art-animation-lighting-unity-6-3-lts?isGated=false (PDF: https://cdn.bfldr.com/S5BC9Y64/at/w3gts7mvwqptm8wfssrhbnp/2D_game_art_animation_lighting_Unity_63LTS_final.pdf), https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/sprite/atlas/create-sprite-atlas, https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/sprite/atlas/sprite-atlas-reference
