# 2D tilemap, material and VFX tips

2D lights and sprites: [2D rendering and lights](2d-rendering.md). Tilemap colliders (Delaunay, Composite Merge): [Physics colliders and 2D](../physics/physics-colliders-2d.md).

- **[2D]** Level colliders that never move: mark them **Static** for batching.
- **[2D]** Lit sprites: set the normal and mask maps as Secondary Textures of each sprite so one sprite material serves them all and they can batch (the e-book: one draw call instead of hundreds). Per-sprite materials that can't batch cost performance; check with the Frame Debugger.
- **[2D]** 2D IK: for two-bone limbs (humanoid arms, legs) the **Limb Solver** is the e-book's choice, fast and optimized for two bones. Longer bone chains: Chain (CCD); FABRIK adapts quickly to bones moved at runtime. Both get more accurate the more times they run.
- **[VFX Graph]** Weather over a camera-sized area (rain): **camera tiling** spawns particles in an AABox shape sized to the camera (slightly larger to avoid popping; Spawn mode Surface in 2D, Volume in 3D) instead of simulating the whole scene, so capacity and particle count shrink. The alternative: enable Frustum Culling on the effect to skip rendering off-camera particles.
- **[2D]** Sprite Atlas Analyzer (see [2D rendering](2d-rendering.md); install its package first) also reports sprite count and textures with different secondary texture counts in one atlas.
- Test 2D light cost on the actual target hardware, including the lowest supported spec.

Sources: https://unity.com/resources/2d-game-art-animation-lighting-unity-6-3-lts?isGated=false (PDF: https://cdn.bfldr.com/S5BC9Y64/at/w3gts7mvwqptm8wfssrhbnp/2D_game_art_animation_lighting_Unity_63LTS_final.pdf)
