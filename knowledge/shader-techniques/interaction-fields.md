# Interaction: hits, footprints and bending grass

Unity 6.7. Open when the surface reacts to an object or event: shield hit, ripple, footprints, snow, grass that bends, paint. The shader does not know other objects; C# sends positions, times or a texture. [Runtime properties](../shader-authoring/runtime-control.md).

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
float HitRings(float3 posOS)                               // float4 _Hits[8]: xyz local hit point, w start time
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

C#: `shield.transform.InverseTransformPoint(contact.point)`, start time **Time.time** (URP feeds `_Time` from it), next free slot in a ring buffer, `SetVectorArray`. Unused slots: start time -100. On walls use `distance(posOS, hit)` instead of the angle. Hexagons light up when the ring uses the cell center: [patterns](patterns.md).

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
- Clear both textures at the start and after a teleport.

**Read it**: `f = (posWS.xz - _Origin.xz) / _FieldSize + 0.5`, in the vertex stage `SAMPLE_TEXTURE2D_LOD(_Field, sampler_LinearClamp, f, 0)`. Fade at the border: `saturate((0.5 - max(abs(f.x - 0.5), abs(f.y - 0.5))) * 10)`. Snow: lower the vertices by value × 0.2 m, darker color, normal from the height differences ([normals](normals.md)). Paint: use the value in [masks](masks.md). Direction for grass: gradient of the field.

**What goes wrong**
- Ring starts at the wrong place: world point compared with an object position.
- Works for one object only: material shared; use an instance or a MaterialPropertyBlock.
- Trail moves with the player: `_PrevOrigin` missing or its sign swapped.
- Nothing happens: array set before the material got its shader, or set with another length than at first.
- Picture feeds back into itself: reading and writing the same texture.

[Energy shields](../shader-recipes/energy.md), [vegetation](../shader-recipes/vegetation.md), [compute](../shader-authoring/compute.md).

Sources: URP 17.7 `ScriptableRenderer.cs` (time), core `GlobalSamplers.hlsl`; [RenderTexture](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/RenderTexture.html).
