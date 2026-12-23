# Shaders for particles and VFX Graph

Unity 6.7 / Shader Graph and VFX Graph 17.7. Open for how per-particle color, age and frames reach the shader. Looks (fire, smoke, trail, shockwave): [particle recipes](../shader-recipes/particle-trails.md). Emission and timing: [VFX authoring](../authoring/vfx-authoring.md).

**Start from**
- Graph: templates **Particle Unlit** or **Particle Lit** in the template browser; both already read all per-particle data. Sub Graphs in the Create Node menu: Soft Particles, Particle Camera Fade, Particle Distortion, **Particle Flipbook Blending**. Shader Graph sample **Particle Shaders** (scene `URP_Particles_Shaders`) shows each one, also dissolve by particle age.
- HLSL: `UrpParticle.shader` ([templates](templates.md)): one slider from smoke to glow, soft fade, frame blending.

**Particle System data**

| Data | How it arrives |
| --- | --- |
| Start Color, Color over Lifetime | vertex color: multiply color **and** alpha, or fading does nothing |
| flipbook frame | already in UV0; with frame blending the streams UV2 and AnimBlend |
| age, random value, own curves | Renderer module > Custom Vertex Streams: add `AgePercent`, `StableRandom.x` or `Custom1.xyzw` |

The order of the stream list decides the slot: Unity shows it beside each stream, for example `Custom1.x (TEXCOORD0.z)`. Read exactly that component; from C# set the list with `ParticleSystemRenderer.SetActiveVertexStreams`. Typical use: `Custom1.x` = erosion threshold over lifetime, `StableRandom.x` = noise offset so no two particles match.

**Mesh particles with GPU instancing** ignore vertex streams. In a graph use the nodes under VFX > Particles (**Particle Color**, **Particle Transforms**, **Particle Texcoords**) and write `instancing_options procedural:ParticleInstancingSetup` into Graph Settings > Preprocessor Directives; the plain Vertex Color node misses the particle color there. Own data such as age needs an instance struct: `CustomParticleData.hlsl` in the sample.

**Blend**: smoke = alpha, fire = premultiplied, sparks and beams = additive. [Transparency](../shader-techniques/transparency.md).

**Soft fade** where a particle meets the ground (perspective camera, Depth Texture on in the URP Asset):

```hlsl
float scene = LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(positionCS)), _ZBufferParams);
alpha *= saturate((scene - positionCS.w) / max(_SoftDistance, 1e-4)); // start with 0.5 units
```

**VFX Graph**: turn on Graph Settings > **Support VFX Graph** in the Shader Graph and assign it to the output's **Shader Graph** slot. Its exposed properties become ports of the output. The old Visual Effect target is deprecated. Color and depth of the camera (operator **Main Camera**) work in URP too, with the picture of the previous frame; the normal buffer is HDRP only.

**What goes wrong**
- Square cards visible: alpha of the texture is not connected or does not reach 0 at the edge.
- Smoke glows: additive blending or HDR color on smoke.
- All particles pulse together: time without a per-particle offset.
- Neighbor frame shows: UV scrolling or distortion on a flipbook, or mipmaps without a gutter.
- Trail pattern stretches: Trails module > Texture Mode Tile, not Stretch.

Judge with a running system: birth, middle and end of life differ. A quad in a preview shows only the middle.

Sources: Shader Graph `Particle-Shaders-Introduction.md`, `Particle-Color-Node.md`; VFX Graph `sg-working-with.md`; URP `UniversalRenderer.cs` (`SetupVFXCameraBuffer`).
