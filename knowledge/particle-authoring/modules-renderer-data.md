# Renderer and Custom Data

Unity 6.7; `ParticleSystemRenderer`, `ps.customData`. The simulation can be correct while material/vertex data makes it invisible.

**Renderer**: Billboard faces the chosen alignment; Stretched Billboard uses speed/length/camera scaling; Horizontal/Vertical Billboard aligns to ground/upright plane; Mesh renders actual geometry; None hides heads but can keep trails. Render Alignment View/World/Local/Facing/Velocity changes orientation. Pivot offsets the graphic relative to the particle; Flip mirrors axes; Allow Roll matters for head-mounted cameras. Mesh selection/distribution and weighting vary silhouettes; use a compatible mesh-instancing shader.

Material and Trail Material are separate. Normal Direction changes billboard lighting approximation. Min/Max Particle Size clamps viewport fractions for billboards and can make world size seem ignored. Sort Mode orders particles within a system; Sorting Fudge biases whole systems, not intersecting pixels. Set sorting layer/order for 2D; Sprite Mask interaction is separate from Canvas masking. Shadows, probes, motion vectors and lighting features must be supported by the selected pipeline shader. [Cost](../vfx/particle-system-cost.md).

**Custom Data**: Custom1/Custom2 each supports Disabled, Vector (1–4 curve components) or Color (HDR MinMaxGradient). Use age-driven erosion, per-particle distortion strength, random phase, or atlas choice. Enable only consumed components. `SetCustomParticleData(cachedList, ParticleSystemCustomData.Custom1)` writes script data; disable the module's writer when scripting owns that channel, or it can overwrite values during simulation.

**Vertex contract**: use `SetActiveVertexStreams(cachedStreams)` at setup. Include Position, Color, UV plus needed custom data/flipbook streams. [Packing and pitfalls](vertex-streams.md). Read the Inspector's generated TEXCOORD packing; adding UV2/custom streams can change which component reaches the shader. HLSL semantics or Shader Graph UV channels must agree with that packing. Multiply particle vertex Color into both output RGB and alpha. A VFX Graph attribute mapping is a different data route from Shuriken vertex streams.

Check with a debug shader that displays one stream at a time before combining dissolve/noise/distortion. [Materials](materials.md), [erosion](../particle-techniques/erosion-distortion.md).

Sources: [Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRendererModule.html), [Custom Data](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysCustomDataModule.html), [streams](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVertexStreams.html).
