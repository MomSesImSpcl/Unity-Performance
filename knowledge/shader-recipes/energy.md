# Shields, force fields, enchanted weapons

Unity 6.7 / URP 17.7. Open for bubble shields, energy walls, glowing weapons, buffs, legendary items. Sparks and contact stars: [particle shields](../particle-recipes/shields.md). Orbs: [magic](magic-spells.md).

**Start from**: sphere mesh, UrpUnlit in [templates](../shader-authoring/templates.md), Transparent, Blend One OneMinusSrcAlpha, ZWrite Off, Cull Back. Graph: Unlit, Transparent, Premultiply; hexagons from the sample graph `HexGrid` (Feature Examples; sub graph inputs Scale 10, LineWidth 0.05, output EdgeDistance).

**Bubble shield**: empty in the middle, bright at the rim, hexagons only where something happens

```hlsl
// HexCell and HitRings: links below; hue 0.05, 0.5, 1
float4 Shield(float3 N, float3 V, float3 posOS, float contact, float3 hue)
{
    float3 dir = normalize(posOS);
    float3 hex = HexCell(float2(atan2(dir.x, dir.z), asin(clamp(dir.y, -1, 1))) * 5);
    float hexLine = 1 - smoothstep(0.02, 0.07, hex.z);
    float rim = pow(1 - saturate(dot(N, V)), 3), hit = HitRings(posOS);
    float cell = 0.5 + 0.5 * sin(6.2832 * (HashInt2(int2(round(hex.xy * 2))).x + _Time.y * 0.5));   // slow shimmer per cell
    float mask = rim + hexLine * (0.12 + 0.6 * rim + 1.5 * hit) + 0.04 * cell + 0.35 * hit + contact;
    return float4(lerp(hue, 1, saturate(mask - 0.6)) * mask * 2.2, 0.25 * saturate(mask));
}
```

`contact` = bright line where the shield cuts the ground: `pow(saturate(1 - (sceneEye - surfaceEye) / 0.25), 2)`, 0.25 m wide, needs the Depth Texture. Graph: Scene Depth Difference node. [Depth](../shader-techniques/depth.md).

1. First only the rim; the object behind it must stay readable. 2. [Hexagons](../shader-techniques/patterns.md) at 0.12: hardly visible at rest. 3. [Hits](../shader-techniques/interaction-fields.md): ring 0.3 to 0.5 s, up to 8 at once, positions in **object space**. 4. Extra: bend the background by `N.xy * 0.02 * hit`. [Refraction](../shader-techniques/reflection-refraction.md).

Switch on: reveal from the hit point or bottom to top in 0.3 s with an [erosion](../shader-techniques/erosion.md) edge. Low energy: hue to red, faster shimmer, cells drop out (`hash > charge`). Energy wall: hexagons from UV × 12, `distance` instead of the angle in HitRings, fade at the border.

**Enchanted weapon**: a second, slightly larger copy of the blade (vertices + normal × 0.01 m), additive

```hlsl
// uv.x along the blade, 0 at the handle
float n = Fbm(float2(uv.x * 4 - _Time.y * 0.8, uv.y * 3 + _Time.y * 0.2), 4, 0.5);
float flame = smoothstep(0.45, 0.7, n + 0.35 * rim) * smoothstep(0, 0.15, uv.x);   // starts behind the handle
float3 glow = lerp(hue, 1, flame * flame * 0.6) * flame * 2.5;
```

The blade itself: metal, darker than without magic, plus engraved [runes](portals-runes.md) in Emission (HDR 3, wave from handle to tip in 1.2 s). Fire: orange, scroll 1.5. Frost: scroll 0.1, white rim. Poison: green, scroll 0.3 toward the ground.

**Legendary item**: calm surface, one accent. Gold or dark [metal](metals.md), a light band that crosses every 3 to 4 s ([sweep](directional-highlights.md); shipped sub graph `Animated Sheen`), rim in the rarity color at HDR 1.5, few slow sparks.

**What goes wrong**
- Milky ball: rim power under 2, or front and back both drawn.
- No glow: values under the bloom threshold, or Bloom off. [Values](../shader-authoring/look-values.md).
- Hexagons squeezed at the poles: turn the poles away from the camera.

Sources: Shader Graph 17.7 sample Feature Examples; code rendered outside Unity.
