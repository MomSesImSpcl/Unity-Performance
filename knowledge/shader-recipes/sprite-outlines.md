# Sprite outlines, glow, inner glow and drop shadow

Start: Sprite Unlit Shader Graph (URP), texture property named `_MainTex`, or the sprite file in [templates](../shader-authoring/templates.md), which also holds the component that sends the sprite's atlas rect. No Shader Graph sample draws a sprite outline.

**Three conditions, or nothing shows outside the art**
- Sprite Mesh Type **Full Rect** and empty pixels around the art, at least as wide as the effect. The shader cannot draw outside the mesh.
- Atlas: Allow Rotation and Tight Packing off, or each sprite outside the atlas. Samples beyond the sprite rect must return 0, else the neighbor sprite appears.
- The target multiplies the finished color, outline included, by the SpriteRenderer color. For an outline that ignores it: turn on **Disable Color Tint**, multiply art by a Vertex Color node first, and multiply only the final alpha by its A.

**Samples** (`_SpriteRect` = corner xy, size zw in the texture; `texel` = 1 / texture size, from the Texture Size node or `_MainTex.GetDimensions`; in a graph use a Custom Function)
```hlsl
float SpriteAlpha(float2 uv) {
    float2 ok = step(_SpriteRect.xy, uv) * step(uv, _SpriteRect.xy + _SpriteRect.zw);
    return SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv, 0).a * ok.x * ok.y;
}
float Dilate(float2 uv, float texels) {
    float m = 0;
    for (int i = 0; i < 12; i++) {
        float2 dir; sincos(i * 0.5235988, dir.y, dir.x);
        m = max(m, SpriteAlpha(uv + dir * texels * texel));
    }
    return m;
}
float Blur(float2 uv, float texels) {   // 1 inside, about 0.5 on an edge, 0 outside
    float sum = SpriteAlpha(uv), w = 1;
    for (int r = 1; r <= 3; r++) for (int i = 0; i < 12; i++) {
        float2 dir; sincos((i + 0.5 * r) * 0.5235988, dir.y, dir.x);
        float k = 1.2 - 0.3 * r; w += k;
        sum += k * SpriteAlpha(uv + dir * texels * r / 3 * texel);
    }
    return sum / w;
}
```

| Effect | With art color `c`, art alpha `a` | Start (64 to 128 px sprite) |
| --- | --- | --- |
| Outer line | `m = Dilate(uv, w)`; `rgb = lerp(lineColor, c, a)`; `alpha = max(a, m)` | w 2 texels; above 4, add a second ring at w/2 |
| Pixel-art line | the 4 neighbors at exactly 1 texel, Point filter | w 1 |
| Inner line | `a * (1 - min of the neighbor alphas)`, lerp to line color | w 1 to 2 |
| Outer glow | `g = pow(saturate(2 * Blur(uv, R)), 1.5)`; `rgb = lerp(glowColor, c, a)`; `alpha = max(a, 0.8 * g)` | R 10 texels |
| Inner glow | `g = a * pow(saturate(2 * (1 - Blur(uv, R))), 2)`; `rgb += glowColor * 0.8 * g` | R 7 texels |
| Drop shadow | `s = 0.5 * SpriteAlpha(uv - offset * texel)`; `alpha = a + s * (1 - a)`; `rgb = c * a / max(alpha, 0.001)` | offset (4, -4) texels |

`flipX` mirrors the mesh, so the shadow flips too: negate offset.x from C#. Often simpler: a child SpriteRenderer with the same sprite, black at alpha 0.5, moved and one lower Order in Layer.

Wide glow (over 12 texels) shows the rings: bake a blurred alpha or a distance field into a second texture instead. A pulse: multiply the glow by `0.75 + 0.25 * sin(t * 3)`.

In Sprite Lit the glow darkens with the lights: [emission routes](sprite-lighting.md). A fixed screen width needs `w * texelsPerPixel`, = `fwidth(uv) / texel`.

More: [atlas UV](../shader-techniques/atlas-uv.md), [sprite host](../shader-authoring/sprites-atlases.md), [start values](../shader-authoring/look-values.md).
