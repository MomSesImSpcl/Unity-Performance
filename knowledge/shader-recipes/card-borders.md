# Card frames: engraving, glow, running light, sweep, rarity

Works on any rounded panel. `p` = position in card heights, center 0; `H` = half size, for example (0.35, 0.5). Plain shape: sample UGUI Shaders > Rounded Rectangle Bubble.

**Bands from one distance**: `d = SdRoundedBox(p, H, R)` ([templates](../shader-authoring/templates.md)); the frame is `-W < d < 0`; `u = -d / W` runs from 0 at the outer edge to 1 inside. Start: R 0.045, W 0.055.

**Engraved or raised frame**
```hlsl
float Profile(float u) {        // bevel, flat top, groove in the middle, bevel
    return min(smoothstep(0, 0.18, u), 1 - smoothstep(0.82, 1, u))
         - 0.6 * (smoothstep(0.40, 0.46, u) - smoothstep(0.54, 0.60, u));
}
float slope = (Profile(u + 0.02) - Profile(u - 0.02)) / 0.04;
float2 q = abs(p) - (H - R);    // direction from the nearest edge to the middle
float2 inward = -sign(p) * (min(q.x, q.y) > 0 ? normalize(q) : q.x > q.y ? float2(1, 0) : float2(0, 1));
float3 n = normalize(float3(-slope * 0.25 * inward, 1));
// "tone = ..." of the metal topic
rgb = Metal(tone, deep, mid, light) * (0.55 + 0.6 * saturate(dot(n, normalize(float3(-0.5, 0.7, 0.6)))));
```
`Metal`, `tone` and colors: [metal](card-metal-glitter.md). Lit mesh: `n` to Normal (Tangent Space).

**Glowing border**: `glow = 0.4 * pow(saturate(1 - max(d, 0) / G), 2)`, G 0.07. It is exactly 0 at G, so the mesh or rect must extend by G; an `exp` falloff ends in a visible square. Pulse `0.8 + 0.2 * sin(t * 2)`.

**Light running around the frame at constant speed**
```hlsl
float Lap(float2 p, float2 h, float r, out float len) {   // 0..1 clockwise from the top center
    float2 core = h - r, q = abs(p), c = q - core;
    float quarter = core.x + 1.570796 * r + core.y;
    float s = min(c.x, c.y) > 0 ? core.x + r * atan2(c.x, c.y) : c.y > c.x ? q.x : quarter - q.y;
    len = 4 * quarter;
    if (p.y < 0) s = 2 * quarter - s;
    if (p.x < 0) s = len - s;
    return s / len;
}
float len, behind = frac(t * 0.25 - Lap(p, H - W * 0.5, max(R - W * 0.5, 0.015), len));
float tail = max(exp(-behind * 9), exp(-(1 - behind) * 140));       // long behind, short in front
float head = exp(-min(behind, 1 - behind) * len * 30);
float groove = 1 - smoothstep(0.04, 0.11, abs(u - 0.5));
rgb = rgb * lerp(1, 0.2, groove) + lerp(_Tail.rgb, _Head.rgb, head) * (tail * 0.5 + head * 3) * groove * _Run
    + _Tail.rgb * (tail * 0.05 + head * 0.4) * _Run * exp(-abs(u - 0.5) * 7);   // spill
```
Linear: tail (1 0.55 0.18), head (1 0.92 0.75). `_Run` 1 in UI, 4 to 5 with bloom: the head reaches 12 to 15; at 3 to 5 it passes for a reflection. Keep it in the dark groove, narrow, not round. An angle instead of `Lap` races along the long sides.

**Sweep.** A diagonal is longer than 1, so start and end outside: `e = dot(abs(dir), H)`; `pos = lerp(-e - w, e + w, _Sweep)`; `sweep = 1 - smoothstep(0, w, abs(dot(p, dir) - pos))`. dir (0.8, 0.6), w 0.06, strength 0.35 on the frame, 0.1 over the subject, 0 on text.

**Rarity ladder**

| Step | Frame | Moving part |
| --- | --- | --- |
| Common | matte gray or wood | none |
| Rare | silver bevel | sweep on hover |
| Epic | colored metal, glow 0.25 | foil behind the subject |
| Legendary | engraved gold, gem corners | running light, foil 0.8, glitter, art over the frame, slow glow |

One part moves strongly, the others slowly. Add a symbol per step (Sub Graph Star), so that rarity does not depend on color alone.

More: [depth](card-depth.md), [tilt and hover](card-tilt-interaction.md), [foil](card-foil.md), [timing and brightness](../shader-authoring/look-values.md).
