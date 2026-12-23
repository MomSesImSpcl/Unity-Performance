# Vertex streams: particle and mesh data in a shader

Unity 6.7 Shuriken. Open when: a custom shader needs particle age, random values, Custom Data or extra mesh UVs. "Measured" means read back from a debug shader in 6000.7.1f1.

`renderer.SetActiveVertexStreams(list)` decides what the shader receives. Position, Normal, Tangent and Color use their own semantics. Everything else is packed into `TEXCOORD0`, `TEXCOORD1`, ... in list order, four floats each, **without gaps or padding**: a value may straddle two registers.

| Streams after Position and Color | Packing (measured) |
| --- | --- |
| UV, AgePercent, Custom1XYZW | `T0.xy` UV, `T0.z` age, `T0.w` + `T1.xyz` custom data |
| UV, UV2, UV3, UV4, AgePercent | `T0` UV + UV2, `T1` UV3 + UV4, `T2.x` age |

```csharp
static readonly List<ParticleSystemVertexStream> Streams = new List<ParticleSystemVertexStream>
{
    ParticleSystemVertexStream.Position,
    ParticleSystemVertexStream.Color,
    ParticleSystemVertexStream.UV,           // TEXCOORD0.xy
    ParticleSystemVertexStream.AgePercent,   // TEXCOORD0.z, 0 at birth, 1 at death
    ParticleSystemVertexStream.StableRandomX // TEXCOORD0.w, one value per particle
};
```

```hlsl
struct Attributes
{
    float3 positionOS : POSITION;
    float4 color : COLOR;
    float4 uvAgeRandom : TEXCOORD0;
};
```

- **Mesh UVs: leave no gap in the list.** If the shader needs `UV4`, also list `UV2` and `UV3`. With a gap, the last mesh UV arrives as garbage and no error appears (measured with UV+UV3, UV+UV3+UV4 and UV+UV2+UV4). The mesh itself may lack the unused set; its slot then repeats UV.
- Declare `float4` inputs and pick components; keep the list and the HLSL struct next to each other in comments.
- Drive animation from the age stream, not `_Time`: `Simulate`, pause and slow motion then stay in sync, and the effect can be captured without Play mode.
- Per-particle values from script: `SetCustomParticleData`, or Custom Data curves in the module ([Custom Data](modules-renderer-data.md)).

**Check it**: temporarily return one component as color, `return float4(age.xxx, 1);`. Black means the value never arrived. A layer that has particles but draws nothing is often a packing error that ends in a division by zero: [render check](render-check.md) marks it INVISIBLE.

[Material](materials.md), [erosion by age](../particle-techniques/erosion-distortion.md), [axes and defaults](axes-units-defaults.md).

Sources: [vertex streams](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVertexStreams.html), [SetActiveVertexStreams](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystemRenderer.SetActiveVertexStreams.html).
