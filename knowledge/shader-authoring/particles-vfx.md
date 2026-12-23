# Shaders for particles and VFX Graph

Unity 6.7 / Shader Graph and VFX Graph 17.7. Open when you write the shader of a particle. Often URP Particles/Unlit with a good mask is enough: [URP particle material from code](../particle-authoring/urp-material-script.md). Emitters, timing and whole effects: [particle authoring](../particle-authoring/INDEX.md).

**Start from**
- HLSL: `UrpParticle.shader` ([templates](templates.md)): one slider from smoke to glow, soft fade, frame blending.
- Graph: templates **Particle Unlit** or **Particle Lit** in the template browser; both already read all per-particle data. Under VFX > Particles in the Create Node menu are Sub Graphs for soft particles, camera fade, distortion and flipbook blending. The Shader Graph sample **Particle Shaders** (scene `URP_Particles_Shaders`) shows each one, also dissolve by particle age.

**Rules for the shader**
- Multiply color **and** alpha by the vertex color. It carries Start Color and Color over Lifetime; without it nothing fades.
- Vertex color is limited to 1. For bloom put an HDR color on the material and multiply.
- Animate by particle age, not by `_Time`: then pause, slow motion and capture work, and particles do not pulse together. Age, a random value per particle and own curves arrive as [vertex streams](../particle-authoring/vertex-streams.md), packed without gaps in the order of the list.
- Offset noise by the random value: `noise(uv * scale + random * 17)`, so no two particles match.
- States: `Cull Off`, `ZWrite Off`, queue Transparent.

| Look | Blend | Output |
| --- | --- | --- |
| smoke, dust | `SrcAlpha OneMinusSrcAlpha` | straight color |
| fire, magic | `One OneMinusSrcAlpha` | color multiplied by alpha in the shader; output alpha 1 = covers, 0 = only adds |
| sparks, beams | `SrcAlpha One` | straight color |

**Soft fade** where a particle meets the ground (perspective camera, Depth Texture on in the URP Asset):

```hlsl
float scene = LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(positionCS)), _ZBufferParams);
alpha *= saturate((scene - positionCS.w) / max(_SoftDistance, 1e-4)); // start with 0.5 units
```

**Mesh particles with GPU instancing** ignore vertex streams. In a graph use the nodes **Particle Color**, **Particle Transforms**, **Particle Texcoords** and write `instancing_options procedural:ParticleInstancingSetup` into Graph Settings > Preprocessor Directives; the plain Vertex Color node misses the particle color there. Own data needs an instance struct, see `CustomParticleData.hlsl` in the sample. Simpler: turn off Enable Mesh GPU Instancing in the Renderer module.

**VFX Graph**: turn on Graph Settings > **Support VFX Graph** in the Shader Graph and assign it to the output's **Shader Graph** slot; exposed properties become ports of the output. The old Visual Effect target is deprecated. Color and depth of the camera (operator **Main Camera**) work in URP too, with the picture of the previous frame; the normal buffer is HDRP only.

**What goes wrong**
- Square cards: texture alpha not connected, or it does not reach 0 at the edge.
- Smoke glows: additive blending or HDR color on smoke.
- Neighbor frame shows: UV scrolling or distortion on a flipbook, or mipmaps without a gutter.
- Bright card stays at the end of life: `One OneMinusSrcAlpha` without multiplying color by alpha.

[Render the whole effect](../particle-authoring/render-check.md) before calling it done. Looks: [fire, smoke, trails](../shader-recipes/particle-trails.md).

Sources: Shader Graph `Particle-Shaders-Introduction.md`, `Particle-Color-Node.md`; VFX Graph `sg-working-with.md`; URP `UniversalRenderer.cs` (`SetupVFXCameraBuffer`).
