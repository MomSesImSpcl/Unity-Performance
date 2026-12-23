# Thin film, pearlescence and rainbow shimmer

Unity 6.7. Open for soap bubbles, oil, beetle shells, pearl, anodized metal, holographic foil. The color changes with the viewing angle and with the thickness of the film; a rainbow painted into the UVs does not.

**Artistic version** for most materials

```hlsl
float NdotV = saturate(dot(N, V));
float t = (1 - NdotV) * _AngleScale + _Variation * (ValueNoise(posOS.xy * 6) - 0.5) + _Phase;
float3 film = 0.5 + 0.5 * cos(TWO_PI * (t + float3(0, 0.33, 0.67)));
float3 tint = lerp(_BaseColor.rgb, film, _Strength * lerp(0.3, 1, 1 - NdotV));   // stronger at the edge
```

Start: `_AngleScale` 1 to 1.5 = number of rainbow passes from the middle to the edge, `_Variation` 0.5, `_Strength` 0.3 pearl, 0.6 beetle, 1 foil. With a ramp texture instead of the cosine: Wrap Mode Repeat and **no** Fraction before the sample, otherwise a thin line of wrong color appears at each jump.

**Physical version**: share of reflected light per channel for a film on a base

```hlsl
float3 FilmReflectance(float cosView, float nanometers, float nFilm, float nBase)
{
    float cosFilm = sqrt(1 - (1 - cosView * cosView) / (nFilm * nFilm));
    float a = (1 - nFilm) / (1 + nFilm), b = (nFilm - nBase) / (nFilm + nBase);
    float3 c = cos(4 * PI * nFilm * nanometers * cosFilm / float3(650, 532, 450));
    return (a * a + b * b + 2 * a * b * c) / (1 + a * a * b * b + 2 * a * b * c);
}
```

| Film | nFilm, nBase | Thickness |
| --- | --- | --- |
| Soap bubble | 1.33, 1 | 100 to 650 nm |
| Oil on water | 1.47, 1.33 | 150 to 550 nm |
| Lacquer on dark plastic | 1.5, 1.7 | 200 to 500 nm |

Soap, looking straight on: below 50 nm colorless and dark, 150 orange, 200 magenta, 250 blue, 300 green, 350 orange, 400 magenta, 500 green. At a flat angle the same spot shows the color of a thinner film. A value is at most 0.08, so on its own it is nearly invisible: multiply it with the **reflection of the surroundings** and with 4 to 8 for a stylized look, or use `film / 0.08` as color.

**Bubble**: transparent, Premultiply. Reflection of the sky × film × 6, alpha 0.03 in the middle to 0.3 at the edge (`pow(1 - NdotV, 3)`), thickness = `lerp(150, 600, 1 - uv.y)` + 80 × noise, moving slowly downwards (0.05 per second): film drains to the bottom and gets thin on top. One bright highlight above, a second inverted one below.

**Oil puddle**: film × 6 on a black, smooth, wet base, thickness from two warped noises, colors in bands. **Pearl**: light base, Smoothness 0.8, film mixed in at 0.2 to 0.3 only near the highlight and the edge. **Beetle, car paint**: dark base, Metallic 1, film as Base Color, `_AngleScale` 0.4, so that only two or three neighboring colors appear. [Iridescence recipe](../shader-recipes/iridescence.md), [card foil](../shader-recipes/card-foil.md).

**Where to connect it**: colored metal or lacquer → Base Color with Metallic 1 (then it reacts to light); foil or fantasy → part of it to Emission at 0.2 to 0.5. HDRP Lit has the Material Type Iridescence with the blocks **Iridescence Mask** and **Iridescence Thickness**; URP Lit has none.

**Graph**: Dot Product(Normal World, View Direction World) → Saturate → One Minus → Multiply → Add noise → Add (0, 0.33, 0.67) → Multiply 6.283 → Cosine → Multiply 0.5 → Add 0.5.

**What goes wrong**
- Flat card stays in one color: N·V hardly changes on a plane. Use the tangent-space view direction: `t = dot(viewTS.xy, float2(1.5, 1)) + uv.x`.
- Loud candy colors: strength too high or all hues at once; reduce `_AngleScale`.
- Turns white: values above 1 under tone mapping; lower the intensity.
- Gray: averaged by a blurred normal or too much variation per pixel.

[Fresnel](fresnel-matcap.md), [palettes](color-gradients.md).

Sources: two-interface interference formula, evaluated for the table; HDRP 17.7 `Material-Type.md`.
