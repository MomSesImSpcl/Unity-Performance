# Holographic foil: rainbow, prismatic, embossed, sunburst

For cards, stickers, badges, panels. Gold, silver and glitter: [metal and glitter](card-metal-glitter.md). Layers and depth: [card depth](card-depth.md). No Shader Graph sample contains foil.

**What makes it look like foil**: the color depends on the viewing angle and stays still when nothing moves. Do not scroll it with time.

**Two inputs**
- `p`: position on the card in card heights, center 0: `p = (uv - 0.5) * float2(width / height, 1)`.
- `s`: view slope on the card. Mesh: View Direction node, Space **Tangent**, normalized, `s = clamp(v.xy / max(v.z, 0.25), -1, 1)`. Overlay Canvas, UI Toolkit, sprite: no usable view direction or tangents, so send the tilt from C#: `s = _Tilt.xy`, about the tangent of the angles ([card tilt](card-tilt-interaction.md)). 15° is 0.27.

```hlsl
float3 Rainbow(float t) { float3 c = 0.5 + 0.5 * cos(6.28318 * (t + float3(0, 0.33, 0.67))); return c * c; }

float phase = dot(p, float2(0.8, 0.6)) * 0.9 + dot(s, float2(1.25, 0.95))   // 15 degrees move it by a third
            + 0.08 * sin(p.x * 9 + 2 * sin(p.y * 7));                       // bends the stripes
float band  = 0.5 + 0.5 * cos(6.28318 * (dot(p, float2(1.6, -1.1)) - dot(s, float2(0.9, 0.5))));
float3 foil = Rainbow(phase) * (0.3 + 0.7 * band * band) * 1.4;             // glare bands, other speed
float  k    = _Foil * lerp(1, 0.25, subject) * (1 - text);                  // _Foil 0.6 to 1
rgb = art * lerp(1, foil * 1.2 + 0.3, 0.6 * k) + foil * 0.22 * k;
```
The last line lets the ink show through: bright ink takes the color, dark ink stays dark. A plain `lerp(art, foil, k)` turns the picture gray. In UI clamp the result to 1.

**Patterns**: add to `phase` before `Rainbow`

| Pattern | Addition | Start |
| --- | --- | --- |
| Prismatic cells | `h = Hash(floor(p * 24))`; `0.12 * (h.x - 0.5) + dot(s, h.yz * 2 - 1) * 0.25` | 24 to 40 cells per height |
| Embossed dimples | `a = float2(p.x + p.y, p.x - p.y) * 150`; `dot(s, float2(sin(a.x) * cos(a.y), cos(a.x) * sin(a.y))) * 0.3` | appears when tilted |
| Embossed drawing | normal map `n`: `dot(n.xy, float2(1.5, 1.2))`; also `rgb *= 1 + 0.5 * dot(n.xy, float2(-0.6, 0.8))` | logos, frames |
| Sunburst | `d = normalize(p - center)`: `dot(s, d) * 2`; strength `* exp(-12 * pow(dot(s, float2(-d.y, d.x)), 2))` | flares along the tilt |
| Pearl | `pow(1 - saturate(dot(N, V)), 2) * 0.5` instead of the stripes, saturation halved | [iridescence](iridescence.md) |

`Hash` is in [metal and glitter](card-metal-glitter.md). Fade a pattern whose cell is under 3 pixels.

**Keep the subject readable** (from a rendered comparison of two foil cards)
1. Large triangles or cells in full rainbow colors behind the subject fight with it. Small cells with neighboring hues, wide soft rainbow.
2. Over the subject only a thin veil, over text none: the factors in `k` ([look values](../shader-authoring/look-values.md)).
3. Subject and foil differ in brightness and hue: a brown animal on red-green foil disappears, an orange one on violet-blue stands out.
4. A soft shadow around the subject lifts it: its alpha sampled at LOD 5, moved by 0.02, darkens the foil by 0.5.

Faults: rainbow does not move when the card turns: view in world space or mesh without tangents. Whole card one color: factor on `p` too small. White blotches: foil above 1 under bloom.

More: [thin film](../shader-techniques/thin-film.md), [templates](../shader-authoring/templates.md).
