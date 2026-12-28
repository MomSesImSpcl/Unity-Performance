# Sprite flash, palette, gradient, dither and pixel looks

Start: Sprite Unlit or Sprite Lit Shader Graph (URP), texture property `_MainTex`; hand-written: the sprite file in [templates](../shader-authoring/templates.md). Flip and SpriteRenderer color arrive per renderer: without `UnityFlipSprite(positionOS, unity_SpriteProps.xy)` and `color * _Color * unity_SpriteColor` (include `Core2D.hlsl`) they do nothing.

**Tint once.** The Sprite Unlit, Lit and Custom Lit targets multiply the graph result by the SpriteRenderer color, rgb and alpha, after your nodes. A second multiply in the graph squares the tint and turns a 0.5 fade into 0.25. Two correct setups:
- Default: no tint in the graph. Alpha = texture alpha times your masks. A white flash comes out in the tint color.
- White flash on a tinted sprite: Graph Settings > **Disable Color Tint** on; `rgb = tex.rgb * vertexColor.rgb` (Vertex Color node) → effects → flash; `alpha = tex.a * vertexColor.a`.

**Effects** (`c` = color, `l = dot(c, float3(0.2126, 0.7152, 0.0722))`)

| Effect | Formula or node | Start |
| --- | --- | --- |
| Hit flash | `lerp(c, flash, amount)`, amount 1 falling to 0 | white, 0.08 s, peak 0.9 |
| Damage tint | `lerp(c, l * float3(1.6, 0.25, 0.2), amount)` | 0.3 s |
| Invincible | `alpha *= lerp(0.35, 1, step(0.5, frac(t * 3)))` | 3 blinks per second, the [limit for the whole screen](../game-feel/comfort-options.md#flash-limits-photosensitive-epilepsy); longer than 5 s, several figures at once, or as an option: a steady 0.5 |
| Gray, dead | Saturation node, 0 is gray | 0 to 0.3 |
| One color stays | Colorspace Conversion RGB to HSV; `hd = abs(frac(h - target + 0.5) - 0.5)`; Saturation = `1 - smoothstep(0.05, 0.1, hd)` | |
| Replace one color | Replace Color node, From and To | Range 0.1, Fuzziness 0.1 |
| Team color | mask texture: `lerp(c, l * 2 * team, mask)` | |
| Vertical gradient | `c * lerp(bottom, top, localUV.y)` | bottom 0.55, top 1.1 |
| Picture A to B | `alpha = lerp(A.a, B.a, t)`; `rgb = lerp(A.rgb * A.a, B.rgb * B.a, t) / max(alpha, 0.001)` | 0.3 s |

`localUV` runs 0 to 1 over the sprite, not over the atlas: [atlas UV](../shader-techniques/atlas-uv.md).

**Indexed palette.** Index map: sRGB off, no compression, no mips, Point, R = index / 255. Palette: one row per variant, Point, Clamp.
`i = round(r * 255)`; `c = palette at ((i + 0.5) / paletteWidth, (row + 0.5) / rows)`. Color cycling for water or fire: `i = first + (i - first + floor(t * 6)) % count`, for that index range only.

**Dither and pixelation**
```hlsl
static const float BAYER[16] = { 0,8,2,10, 12,4,14,6, 3,11,1,9, 15,7,13,5 };
float Bayer(float2 texel) { uint2 t = (uint2)texel & 3; return (BAYER[t.y * 4 + t.x] + 0.5) / 16; }
// texel = localUV * sprite size in texels: the pattern sticks to the sprite, not to the screen
clip(alpha * fade - Bayer(texel));                 // fade out in dots
c = floor(pow(c, 0.4545) * (n - 1) + Bayer(texel)) / (n - 1);   // n = 4 to 6 levels per channel
c = pow(c, 2.2);                                   // steps in linear light would turn dark areas black
uv = (floor(localUV * cells) + 0.5) / cells;       // pixelate, cells 32 to 64
```
The Dither node uses the same table in screen space, so its dots swim over a moving sprite.

Pixel-perfect output is not a shader task: Pixel Perfect Camera, one Pixels Per Unit everywhere, Filter Mode Point, Compression None, Grid Snapping **Upscale Render Texture** if sprites rotate. [2D setup](../2d/2d-art-pipeline.md).

Values per sprite: a material instance. Glowing regions: [sprite lighting](sprite-lighting.md). More: [color](../shader-techniques/color-gradients.md), [retro](retro.md).

## Smooth pixel art at sizes that are no whole multiple: free zoom, rotation, UI scaling

At a size that is not a whole multiple of the texels, with Point some pixels become wider than others and crawl, with Bilinear all is soft. One bilinear sample at a moved position keeps each texel flat and blends only over one screen pixel at its border:
```hlsl
float2 size; _MainTex.GetDimensions(size.x, size.y);
float2 px = uv * size, w = max(fwidth(px), 1e-5), border = floor(px + 0.5);
float2 at = (border + clamp((px - border) / w, -0.5, 0.5)) / size;
c = SAMPLE_TEXTURE2D_GRAD(_MainTex, sampler_LinearClamp, at, ddx(uv), ddy(uv));
```
Import with Bilinear and at least 1 texel of padding or extruded edges in an atlas. It costs 0.026 / 0.025 ms per full screen, a plain sprite 0.013. Only from one screen pixel per texel upwards; smaller than that it gets soft and flickers: Generate Mipmaps and a plain sample. At whole multiples without rotation the Pixel Perfect Camera needs no shader.
