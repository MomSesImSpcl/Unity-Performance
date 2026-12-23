# Spells: orb, projectile, healing, teleport, elements

Unity 6.7. Open for energy balls, fire, ice and lightning magic, summoning, healing, souls. Emission, trails and impact are particle work: [projectile](../particle-recipes/magic-projectile.md), [healing](../particle-recipes/healing.md), [lightning](../particle-recipes/lightning.md). This topic: the materials.

**Three layers for every spell**: small white core (HDR 4 to 6), colored body with moving noise (HDR 1.5 to 2.5), wide faint halo (0.2 to 0.4). One hue per element; only the core is white. A second hue is allowed at the tail end.

| Element | Core / body / tail end (linear) | Noise | Edge |
| --- | --- | --- | --- |
| Fire | (1, .8, .4) / (1, .25, .01) / (.5, .02, 0) | rises, 4 cells | ragged |
| Ice | (.9, 1, 1) / (.2, .7, 1) / (.05, .2, .6) | still, Voronoi cracks | hard facets |
| Lightning | white / (.25, .45, 1) / none | 12 new shapes per second | thin |
| Poison | (.8, 1, .3) / (.15, .6, .02) / (.2, .02, .3) | slow bubbles | soft |
| Holy, healing | (1, 1, .8) / (.3, 1, .4) / (.1, .6, .6) | long vertical streaks | soft |
| Dark, soul | (.8, .9, 1) / (.2, .1, .6) / black | slow curls, Alpha blend | smoky |

**Projectile on one billboard** that points along the flight (additive; stretched quad, head at the right)

```hlsl
float3 Projectile(float2 uv, float t, float3 hue)
{
    float2 p = (uv - 0.5) * 3; p.x -= 0.6; float behind = max(-p.x, 0);
    float width = 0.42 * exp(-behind * 0.9);                              // tail gets thinner
    float n = Fbm(float2(p.x * 2.5 + t * 4, p.y * 4), 3, 0.5) - 0.5;      // streams backward
    float d = length(float2(max(p.x, 0), p.y * 0.42 / width)) / 0.42 + n * 1.6 * saturate(behind * 1.2);
    float body = saturate(1.1 - d) * exp(-behind * 0.75);                 // head solid, tail torn
    return lerp(hue, 1, pow(body, 3)) * body * 2.2 + exp(-dot(p, p) * 28) * 4 + hue * exp(-length(p) * 3.2) * 0.35;
}
```

**Energy orb** (ball with moving veins, sphere mesh or quad): `q = objectNormal * 2.2; n = Fbm(q + 2.5 * (Fbm(q + t * 0.4, 3, 0.5) - 0.5) + t * 0.3, 3, 0.5); vein = pow(1 - abs(2 * n - 1), 14);` color `lerp(hue, 1, vein * 0.7) * vein * 3.5 + hue * pow(1 - dot(N, V), 3) * 2 + hue * 0.1`. q and noise are float3.

**Column of light** (healing, summoning, level up): open cylinder without caps, Cull Off, additive: `(1 - uv.y) * (1 - uv.y) * (0.3 + 1.5 * streak) * hue * 2`, `streak = smoothstep(0.55, 0.8, ValueNoise(float2(uv.x * 40, uv.y * 1.5 - t * 1.2)))`; whole number of cells around. Below it a [magic circle](portals-runes.md).

**Teleport**: character material: world height scan with bright edge from feet to head, 0.4 s, clip above the line: [dissolve](dissolve-burning.md) with field = height; stretch vertices near the edge upward by 0.3 m. Light column at the same time, white flash of 0.05 s at the end.

**Ice shard**: low-poly mesh, flat normals, [ice](gems-ice.md) or: `hue * (0.15 + 0.6 * pow(1 - dot(N, V), 2)) + crack * 1.5`. Ground: Voronoi cracks inside a growing circle.

**Soul flame**: [fire](fire-smoke.md) with scroll speed × 0.4, ramp of the Dark row, Alpha blend with dark body.

**Timing**: gather 0.3 to 0.6 s (dim, shrinking ring), release 0.05 s (white), fade 0.3 to 0.8 s. [Brightness, light and timing](../shader-authoring/look-values.md).

**What goes wrong**: white blob (halo as strong as the body, or two additive layers over HDR 2); looks like a toy ball (no torn tail); flat orb (veins fill more than a third of the area).

Sources: code rendered outside Unity; sample Visual Effect Graph Additions (Flames, Lightning).
