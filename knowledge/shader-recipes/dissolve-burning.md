# Burning, disintegration, freezing, corruption, teleport

Unity 6.7. Open when an object disappears, appears or changes into another material. The cut itself, its code, graph steps and the correct endpoints: [erosion](../shader-techniques/erosion.md). Here: the field and the colors that make each look. Cards: [card transitions](card-transitions.md).

**Start from**: UrpLit in [templates](../shader-authoring/templates.md) with that code, or a Lit graph with Alpha Clipping. `d` = field minus threshold, 0 at the front, positive on the part that is still there; the threshold runs from `-_CharWidth` to 1.001, so nothing glows at amount 0.

| Look | Field (0 disappears first) | Bands at the front | Duration |
| --- | --- | --- | --- |
| Burning paper, leaf, cloth | 0.6 × height + 0.4 × fBm, 5 cells | orange line 0.04, brown 0.12, black ash 0.05 | 1.5 to 3 s |
| Disintegration | 0.5 × gradient along the wind + 0.5 × fBm, 12 cells | thin line in the object's color, HDR 2 | 0.8 to 1.5 s |
| Digital | hash of `floor(posOS * 12)` × 0.5 + height × 0.5 | cyan, whole cells flash white | 0.6 s |
| Teleport, materialize | height × 0.9 + fBm × 0.1 | bright line HDR 6, 0.05 wide | 0.4 s |
| Death to light | fBm, 4 cells | white, brighter toward the end | 1 s |

**Burning in four layers**

```hlsl
// d from the erosion topic, _CharWidth 0.22
float brown = 1 - smoothstep(0, 0.22, d), ash = 1 - smoothstep(0.02, 0.09, d), hot = 1 - smoothstep(0, 0.04, d);
float live = ValueNoise(uv * 14 + float2(0, _Time.y * 1.5));            // embers breathe along the line
albedo = lerp(lerp(albedo, albedo * float3(0.35, 0.2, 0.1), brown), 0.015, ash);
emission = lerp(float3(1, 0.12, 0.01), float3(1, 0.6, 0.15), live) * hot * hot * lerp(1.5, 7, live * live);
```

Paper curls: move vertices near the front along the normal by `0.05 * brown`. Flames and embers above the edge: [particle campfire](../particle-recipes/campfire.md), [flame material](fire-smoke.md).

**Freeze and corruption** keep the object: no clip, the front blends in a second material

```hlsl
float covered = saturate(-d / 0.05), front = exp(-abs(d) * 30);         // 1 behind the front
float3 v = Voronoi(posOS.xy * 6, 1); float veins = 1 - smoothstep(0, 0.06, v.y - v.x);
// freeze: pale blue, smooth, white rim and up-facing frost
albedo = lerp(albedo, float3(0.55, 0.8, 0.95) * (0.6 + 0.4 * frost), covered); smoothness = lerp(smoothness, 0.85, covered);
emission += front * float3(0.4, 0.9, 1) * 2;
// corruption instead: near black, glowing veins that pulse
albedo = lerp(albedo, 0.02, covered); emission += covered * veins * float3(0.6, 0.02, 0.9) * (2 + sin(_Time.y * 3));
```

`frost = saturate(N_world.y * 0.6 + fBm)`. Freeze spreads from the hit point: field = `length(posOS - hit) / size`, 0.5 s; thaw in 1.5 s.

**Pieces that fly off** come from a particle system or VFX Graph on the mesh, not from the shader: [disintegration](../particle-recipes/disintegration.md). Give it the same height front and start both with one value.

**Make it read**: one clear direction beats noise from everywhere; the front moves fast at the start and slows down (`1 - (1 - x) * (1 - x)`).

**What goes wrong**
- Glowing specks before the start, or a full rectangle around a sprite: plain `noise - amount`; use the endpoints from the erosion topic.
- Shadow stays whole: other passes without the same clip.
- Boiling pattern: the field reads `_Time`.

Sources: [Dissolve study](https://www.cyanilux.com/tutorials/dissolve-shader-breakdown/); code rendered outside Unity.
