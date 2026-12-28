# Grass, leaves and trees: color, wind, light through leaves

Unity 6.7 / URP 17.7. Green cards become plants by three things: dark roots with light tips, wind in **gusts**, and light that shines through the leaf.

**Start with a sample**: Shader Graph > Production Ready Shaders, folder Environment/Details (Grass, Nettle, Ferns, clover), sub graph **FoliageWind**. SpeedTree models bring their own shader. By hand: `UrpLit.shader` ([templates](../shader-authoring/templates.md)), Render Face **Both**, Alpha Clipping 0.4, texture import **Preserve Coverage**.

**Grass**, in this order
1. Color: root (0.02 0.05 0.01) → tip (0.18 0.30 0.05) over the height; patches of 5 to 10 m mixed 30 % with dry yellow (0.35 0.30 0.08).
2. Normal 70 % towards up `(0, 1, 0)`: the meadow is lit as one surface instead of flickering cards.
3. Light from behind, then wind, then [actors that push it aside](../shader-techniques/interaction-fields.md); in a side view the plants also [swing back](../shader-techniques/interaction-fields.md#plants-in-a-side-view-that-bend-away-from-a-character-and-swing-back).

```hlsl
// all passes, world space. weight 0 root, 1 tip (uv.y); height above the root in meters (UV2.x); flutter 0 grass, 1 leaves
float3 Wind(float3 posWS, float3 N, float weight, float height, float flutter, float time)
{
    float2 dir = normalize(_WindDir.xz);
    float gust = ValueNoise((posWS.xz - dir * time * 4) * 0.12);                   // 8 m patches, 4 m/s
    gust = smoothstep(0.2, 0.9, gust);
    float phase = dot(posWS.xz, float2(3.1, 4.7));                                 // smooth, or blades tear
    float lean = weight * weight * _WindAmount * (0.15 + gust + 0.3 * gust * sin(time * 2.5 + phase));
    posWS.xz += dir * lean;
    posWS.y -= height - sqrt(max(height * height - lean * lean, 0));                // blade keeps its length
    return posWS + N * flutter * gust * 0.02 * sin(time * 9 + dot(posWS, 7));       // leaf edges
}
// fragment: light through a leaf; N faces the viewer. × light color × shadow → Emission
float3 LeafGlow(float3 color, float3 N, float3 V, float3 L, float thickness)
{
    float behind = saturate(-dot(N, L)) + pow(saturate(dot(V, -L)), 4);
    return color * float3(2.5, 2.5, 1.6) * exp(-3 * thickness) * behind;   // color = Base Color, so roots stay dark
}
```

`_WindAmount` 0.35 for grass of 0.6 m, 0.1 light breeze. Waves that run over the field are the wind. Thickness 0.35, on the veins 0.85: they stay dark against the sun. Side veins: `1 - smoothstep(0.05, 0.15, abs(frac((p.y - abs(p.x) * 0.7) * 5) - 0.5))`, p from -1 to 1, y along the stem. HDRP: Lit, Material Type **Translucent**.

**Trees move in three layers**, added up, weights painted into vertex colors:

| Layer | Weight | Period | Amplitude, tree of 8 m |
| --- | --- | --- | --- |
| Trunk | (height / 8)² | 5 s | 0.15 m at the top |
| Branch | G: 0 at the trunk, 1 at the end | 1.8 s, phase from B (random per branch) | 0.08 m, mostly up and down |
| Leaf | R: 0 at the stalk, 1 at the tip | 0.35 s | 0.02 m |

All three × gust. The branch weight must be equal where a leaf joins its branch, or leaves tear off. Leaf cards: normals from a ball around the crown; inner leaves × 0.4 darker (AO in A).

**Far away**: shorten blades to 0 between 40 and 60 m instead of cutting them off; trees as upright billboards ([formula](../shader-techniques/vertex-deformation.md)) in an LOD Group with Cross Fade.

**What goes wrong**
- Whole plant slides: weight not 0 at the root.
- Shadow stands still: shadow and depth passes without the same wind.
- Leaves black from behind: back faces without flipped normal (`SV_IsFrontFace`).

Sources: Shader Graph 17.7 sample graphs; HDRP 17.7 `Material-Type.md`.
