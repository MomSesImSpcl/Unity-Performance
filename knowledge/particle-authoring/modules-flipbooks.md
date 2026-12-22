# Texture Sheet Animation

Unity 6.7; `ps.textureSheetAnimation`. A flipbook gives each billboard evolving internal detail without simulating volumetric fire or fluid.

**Grid mode**: Tiles X/Y defines a uniform atlas; Animation Whole Sheet traverses frames, Single Row chooses one row. Row Mode can be custom, random or mesh-index based. Frame over Time controls frame progression, Start Frame offsets it, Cycles repeats. Select Time Mode Lifetime, Speed or FPS intentionally: lifetime stretches the sequence to fit each particle, FPS maintains the authored frame cadence, Speed couples frame progression to motion. Speed Range applies to the speed-driven mode; FPS sets the clock for FPS mode.

**Sprites mode**: assign frames explicitly, preserving a common footprint/pivot. Use sprites packed into compatible textures/materials; avoid rotated/tight-packed layouts when the shader expects a rectangular uniform grid. UV Channel Mask chooses modified UV sets; don't animate a UV channel needed for another texture.

For one-shot smoke/explosion, use an ordered non-looping sequence with a transparent ending and fade before death. Randomize the starting row for alternate smoke variants, not the start frame when it makes explosions begin half-finished. For continuous flames, loop a seam-matched sequence and stagger ages.

Material/shader flipbook blending needs the appropriate extra UV/frame streams. The standard renderer cannot blend two frames just because the module is enabled. Inspect Renderer > Custom Vertex Streams against material requirements. Frame blending reduces stepping but adds samples and can ghost bright edges. Motion-vector interpolation needs a matching motion-vector atlas and shader convention; do not confuse it with scene motion vectors.

Produce/bake: render equal-size frames with fixed camera, lighting, padding and no clipped bounds; pack consistently, test first/last rows and mipmaps. Normal/six-way maps must match frame order. [Texture production](textures.md), [VFX flipbooks](../authoring/vfx-graph-techniques.md).

Sources: [Texture Sheet Animation](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTexSheetAnimModule.html), [vertex streams](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVertexStreams.html).
