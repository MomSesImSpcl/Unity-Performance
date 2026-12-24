# Card reveal, burn, freeze, crack, shatter, merge, summon

Coordinates `p` (card heights), frame distance `d`: [frames](card-borders.md). `Fbm` and `Voronoi` are in [templates](../shader-authoring/templates.md). `n = saturate(Fbm(p * 8, 4, 0.5) * 1.8 - 0.4)`. Seed per card: add a random offset to `p` once, never per frame.

**One reveal function for all of them**: a field `f` (0 to 1) says when a point goes, `_T` runs 0 to 1.
```hlsl
float e = f - lerp(-_Edge, 1.001, _T);           // starts below 0: no glowing edge at rest
float edge = 1 - smoothstep(0, _Edge, e);        // 1 at the cut
rgb = lerp(rgb, _Char, smoothstep(0, 0.5, edge)) + _Hot * smoothstep(0.55, 1, edge);
alpha *= step(0, e);                             // apply to picture, foil, frame and text alike
```

| Event | Field `f` | Edge | Time |
| --- | --- | --- | --- |
| Burn from below | `0.6 * (p.y + 0.5) + 0.4 * n` | 0.12, char dark brown, hot (3 1 0.15) HDR | 1.0 s |
| Reveal from the middle | `1 - (0.75 * length(p) / 0.61 + 0.25 * n)`, `_T` from 1 to 0 | 0.08, no char, hot = rarity color | 0.6 s |
| Wipe | `dot(p, dir)` scaled to 0..1 | 0.03, white | 0.35 s |
| Digital | `0.5 * (p.y + 0.5) + 0.5 * HashInt2(floor(p * 30)).x` | 0.05, cyan | 0.7 s |
| Summon from the feet | 1 - burn field, `_T` from 1 to 0 | 0.15, blue or gold | 0.8 s |

Sparks: a particle line that moves with the same `_T`.

**Freeze**: `n2 = 0.7 * saturate(-d / 0.3) + 0.3 * n` (frost grows from the edges); `g = saturate((_T * 1.2 - n2) / 0.2)`; color `ice`, frost front and cracks as in [sprite freeze](sprite-surface.md) with `Voronoi(p * 7, 1)`. Foil and glitter × (1 - 0.7 g), tilt stops, text stays at full contrast: `g` × 0.3 there. 0.7 s.

**Crack**, spreading from the hit point
```hlsl
float3 v = Voronoi(p * 6 + 0.3 * n, 1);
float reach = saturate(_T * 1.5 - length(p - _Hit));             // 0 where the crack has not arrived
float w = 0.10 * smoothstep(0, 0.3, reach);
float crack = w > 0.001 ? 1 - smoothstep(w * 0.4, w, v.y - v.x) : 0;
float rim = 1 - smoothstep(w, w + 0.05, v.y - v.x);              // light edge beside the dark line
rgb = lerp(rgb + 0.25 * rim * step(0.001, w), float3(0.02, 0.02, 0.03), crack);
rgb *= 1 + (v.z - 0.5) * 0.2 * reach;    // plates differ a little
```
Magic seal: fill the crack with an HDR color instead of dark.

**Shatter**: a fragment shader cannot move pieces apart. Cut the mesh into cells beforehand, store each piece's center in UV2 and UV3 and a random value in the vertex color. Vertex stage: rotate `position - center` by `random * 6 * _T`, then add `center + normalize(center - _Hit) * _T * 1.5 - float3(0, 2, 0) * _T * _T`. Swap to this mesh while the crack is fully open. For UI: particles with 6 to 10 picture pieces.

**Merge two cards**: 0 to 0.35 s both move to the middle and turn 15° towards each other; 0.35 to 0.5 s `rgb = lerp(rgb, _Flash, w)` up to 1; at full white swap to the result card and hide the others; 0.5 to 0.9 s flash back to 0, reveal glow 1 to 0.3, scale 1.2 to 1.

**Upgrade, enchant**: fade the new frame in by a wipe from below with a bright line, one lap of the running light, then the new resting look. **Corruption**: `f` as burn, but `lerp` to art × (0.5 0.3 0.6) instead of cutting, dark veins from `Voronoi` borders with slow pulse.

One `_T` per card; reset it when the card returns to the pool. More: [erosion](../shader-techniques/erosion.md), [magic dissolve](dissolve-burning.md), [timing](../shader-authoring/look-values.md).
