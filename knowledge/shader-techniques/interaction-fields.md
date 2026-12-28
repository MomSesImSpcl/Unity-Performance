# Interaction: hits, footprints and bending grass

Unity 6.7. Open when the surface reacts to an object or event: shield hit, ripple, footprints, snow, bending grass, paint. C# sends positions, times or a texture. [Runtime properties](../shader-authoring/runtime-control.md).

**Grass bends away from a few actors** (vertex stage, `weight` 0 at the root, 1 at the tip)

```hlsl
for (int i = 0; i < _ActorCount; i++)                      // float4 _Actors[8]: xyz position, w radius
{
    float2 away = posWS.xz - _Actors[i].xz;
    float dist = length(away);
    float push = (1 - smoothstep(0.3 * _Actors[i].w, _Actors[i].w, dist)) * weight;
    posWS.xz += away / max(dist, 1e-3) * push * 0.4;       // 0.4 m at the tip
    posWS.y -= push * 0.25;                                // lower the tip, otherwise the blade gets longer
}
```

**Hits on a shield**: rings that run over the ball, several at once

```hlsl
float HitRings(float3 posOS)                               // float4 _Hits[8] in UnityPerMaterial: xyz local hit point, w start
{
    float sum = 0; float3 dir = normalize(posOS);
    for (int i = 0; i < 8; i++)
    {
        float age = _Time.y - _Hits[i].w;
        float angle = acos(clamp(dot(dir, normalize(_Hits[i].xyz + 1e-5)), -1, 1));   // 0 to PI over the ball
        float ring = saturate(1 - abs(angle - age * 2.5) / 0.15);
        sum += (ring + exp(-angle * 8)) * exp(-age * 4) * step(0, age);
    }
    return sum;
}
```

C#: `shield.transform.InverseTransformPoint(contact.point)`, start time **Time.time** (URP feeds `_Time` from it), next free slot in a ring buffer, `SetVectorArray`. Unused slots: start time -100. On walls use `distance(posOS, hit)` instead of the angle.

**Trail that stays**: a texture seen from above, 512 × 512 for 30 m, updated every frame in a full-screen blit from the old texture into the new one, then swap

```hlsl
float FieldUpdate(float2 uv)
{
    float2 old = uv + (_Origin.xz - _PrevOrigin.xz) / _FieldSize;    // the area follows the player
    float inside = all(old == saturate(old));
    float value = SAMPLE_TEXTURE2D(_OldField, sampler_LinearClamp, old).r * inside;
    value *= exp(-unity_DeltaTime.x / _Decay);                       // seconds: 2 grass, 30 snow
    float2 world = _Origin.xz + (uv - 0.5) * _FieldSize;
    return max(value, 1 - smoothstep(0.5 * _Radius, _Radius, distance(world, _Actor.xz)));
}
```

- Move the origin only in whole texels: `texel = size / 512; origin = round(player / texel) * texel`, otherwise the trail blurs.
- Format R16_SFloat or R16_UNorm. With 8 bit a slow decay stops halfway and leaves ghosts.

**Read it**: `f = (posWS.xz - _Origin.xz) / _FieldSize + 0.5`, in the vertex stage `SAMPLE_TEXTURE2D_LOD(_Field, sampler_LinearClamp, f, 0)`. Fade at the border: `saturate((0.5 - max(abs(f.x - 0.5), abs(f.y - 0.5))) * 10)`. Snow: lower the vertices by value × 0.2 m, darker color, normal from the height differences ([normals](normals.md)).

**What goes wrong**
- Ring starts at the wrong place: world point compared with an object position.
- No ring at all: the array of a material stands outside `UnityPerMaterial`.
- Works for one object only: material shared; use an instance.
- Trail moves with the player: `_PrevOrigin` missing or its sign swapped.
- Later hits missing: the array was first set with a smaller length; always send all 8.

## Plants in a side view that bend away from a character and swing back

For platformers and 2.5D games: grass, reeds, wheat, bushes, thousands of them.

The array of actors above has no memory: a plant is straight again in the frame in which the character is gone. In a side view the ground is a line, so a **row of 256 numbers** is enough memory for all plants on the screen: one bend per 12.5 cm of ground, 32 m wide. C# lets every number swing like a spring, the vertex shader reads the number at the root of its plant. The cost depends on the 256 cells, not on the plants, and there is no object, collider or script per plant.

Copy [PlantField.cs](../../templates/PlantField.cs) (one in the scene), [PlantStrip.cs](../../templates/PlantStrip.cs) (one per stretch of ground) and [PlantStrip.shader](../../templates/shaders/PlantStrip.shader). `field.Add(feet, 0.6f)` in `OnEnable` of every character, `field.Remove(feet)` in `OnDisable`.

```csharp
int i = Mathf.FloorToInt(x / CellSize) & 255;      // a place keeps its cell for good: nothing is moved when the camera moves, also left of 0

// a step of the spring. Held by a character: stiffness 400, damping 1. Free: 120 and 0.25, two or three swings to be seen
speed = (speed + (target - bend) * stiffness * dt) / (1 + 2 * damping * Mathf.Sqrt(stiffness) * dt);
bend += speed * dt;
```

```hlsl
// vertex stage. x: position of the root of the plant, not of the vertex, or the plant tears
float x = rootWS.x / 0.125 - 0.5; int cell = (int)floor(x);
float bend = lerp(CellBend(cell, rootWS.y), CellBend(cell + 1, rootWS.y), x - cell);   // LOAD_TEXTURE2D(_PlantField, int2(cell & 255, 0))
```

- **The row repeats every 32 m**, so the view has to be narrower, or a plant 32 m beside the character bends with it: orthographic size below 9 at 16:9, below 6.8 at 21:9. Wider: 0.25 m per cell in PlantField.cs and in PlantStrip.shader gives 64 m.
- **Clear the cells that come in** when the window moves, all of them after a jump of the camera. Otherwise plants on the right swing from a character who was on the left 32 m ago.
- **The side is fixed when somebody enters a cell** and stays until all have left. With the sign of the distance alone, a plant flips over in the moment in which the character passes its root.
- **Steps of at most 1/60 s.** With the damping at the start of the step (`speed -= speed * c * dt`), the held spring explodes below 25 fps; in the form above it stays calm. Exact at every step length: [springs](../coding/springs.md).
- **Every scene with plants needs the field**: without it the shader reads a gray stand-in texture, and the plants lean.
- **Sleep**: nobody inside and all numbers near 0 means no steps and no upload.
- **Height of the ground in the second channel**, so that somebody on the bridge bends nothing below it.
- **Texture**: 256 x 1, RGFloat, filled with `GetPixelData<Vector2>(0).CopyFrom(array)` and `Apply(false)`; `SetPixelData(array, 0)` makes garbage in every call (48 B on CoreCLR). With 8 bit a slow swing moves in steps. Read it with `LOAD_TEXTURE2D`: the shader blends the two cells itself, also over the seam.
- **Bend to a circle**, or the plant gets longer when it is pushed: [bend formula](vertex-deformation.md). At least 4 quads one above the other per plant.
- **All plants of a stretch in one mesh**: root and height of its plant in the second UV channel, at most 6,500 plants with 16-bit indices, bounds larger by the height of the plants. One mesh behind the characters, one in front of them.
- **Wind** from the root position inside the strip, not from the world position: a parallax layer moves with the camera, and the wind would run with it.
- **Only a few plants (up to about 50)** that also drop something or can be cut: one object each with a script is less work.
- **Seen from above or in 3D**: the trail texture above, 2D instead of a row.

[Costs against the actor array and against one script per plant](../../numbers/plants.md).

[Energy shields](../shader-recipes/energy.md), [vegetation](../shader-recipes/vegetation.md), [compute](../shader-authoring/compute.md).

Sources: URP 17.7 `ScriptableRenderer.cs` (time).
