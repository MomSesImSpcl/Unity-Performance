# Iridescence: soap bubble, oil slick, pearl, beetle, heat-tinted metal

Unity 6.7 / URP 17.7. Color that changes with the viewing angle. Formulas: [thin film](../shader-techniques/thin-film.md). Cards: [foil](card-foil.md).

**The rule for all of them**: the color belongs to the **reflection**, not to the surface. Multiply it with the reflected surroundings and the highlight; a rainbow in Base Color or a plain glow looks like printed foil. Two or three neighboring hues, not the whole rainbow.

**HDRP**: Lit graph, Material Type **Iridescence**, blocks **Iridescence Mask** (1) and **Iridescence Thickness**. **URP** has no such type, but the same function is in the Core package. Lit graph, Workflow Mode **Specular**, this Custom Function → block **Specular Color**, Base Color black for metal:

```hlsl
void FilmSpecular_float(float3 N, float3 V, float3 F0, float Thickness, float Mask, out float3 Specular)
{
    Specular = F0;
    #ifndef SHADERGRAPH_PREVIEW
        Specular = lerp(F0, saturate(EvalIridescence(1, saturate(dot(N, V)), Thickness, F0)), Mask);
    #endif
}
```

Color on metal (F0 0.55 0.50 0.45) seen straight on, also for HDRP:

| Thickness | 0.05 | 0.07 | 0.10 | 0.13 | 0.16 | 0.20 | 0.23 | 0.26 | 0.30 | 0.33 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Color | straw | brown | violet | blue | pale | yellow | orange | purple | blue | green |

- **Heat-tinted steel, titanium, exhaust pipe**: Thickness from 0.03 (cold) to 0.13 (at the weld) along the distance, plus noise ±0.01, Smoothness 0.65.
- **Anodized jewelry**: one fixed value, 0.10 to 0.30.
- The film shifts to the color on its **left** at the edge of a round object.

**Beetle, color-shift paint**: Metallic 1, Smoothness 0.8, clear coat; three chosen colors instead of a formula

```hlsl
float t = 1 - saturate(dot(N, V)) + 0.15 * (Fbm(uv * 6, 3, 0.5) - 0.5);
baseColor = lerp(float3(0.03, 0.40, 0.14), float3(0.50, 0.42, 0.06), smoothstep(0.05, 0.45, t));   // green, gold
baseColor = lerp(baseColor, float3(0.55, 0.08, 0.05), smoothstep(0.45, 0.9, t));                    // copper
```

**Pearl, shell**: Metallic 0, Base Color (0.82 0.78 0.74), Smoothness 0.75. Tint only edge and highlight:
```hlsl
float k = 1 - saturate(dot(N, V));
float3 shimmer = cos(TWO_PI * (1.2 * k + 0.15 * Fbm(uv * 2, 3, 0.5) + float3(0, 0.33, 0.67)));     // -1..1
emission = 0.1 * k * shimmer * lightColor * saturate(dot(N, L) + 0.3) + reflection * 0.12 * (1 + 0.5 * shimmer);
```

**Oil on wet asphalt**: colored rings only on the wet, black, smooth patch, seen from the side
```hlsl
float2 q = uv - 0.5 + 0.3 * (float2(Fbm(uv * 3, 3, 0.5), Fbm(uv * 3 + 5, 3, 0.5)) - 0.5);
float d = length(q) * 2;
float nm = lerp(520, 120, saturate(d)) + 260 * (Fbm(uv * 4 + 3 * Fbm(uv * 2.2, 4, 0.5), 4, 0.5) - 0.5);
float3 film = 0.5 - 0.5 * cos(4 * PI * 1.4 * nm / float3(650, 532, 450));
color = (0.06 + 0.55 * film * (1 - smoothstep(0.75, 1, d))) * reflection;
```

**Soap bubble**: Transparent, Premultiply, film × reflection × 6, alpha 0.03 to 0.3 at the edge, 150 nm on top to 600 nm below, slow noise.

**What goes wrong**
- Nothing visible: gray surroundings; the film needs bright windows or sky to color.
- Same color everywhere on a flat card: N·V is constant; bend the normal or vary the thickness.
- Rainbow rings on a ball: thickness above 0.4; choose 0.05 to 0.3.

Sources: core 17.7 `BSDF.hlsl` (table evaluated from `EvalIridescence`); HDRP 17.7 `Material-Type.md`.
