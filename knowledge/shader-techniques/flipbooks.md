# Flipbook frames and particle texture sheets

Unity 6.7. Open for explosions, smoke, flames, coins, animated symbols from one sheet. Frame 0 is the top left picture; counting runs to the right, then down.

```hlsl
float2 FlipbookUV(float2 uv, float frame, float2 grid)       // grid = columns, rows
{
    frame = floor(frame);
    float2 cell = float2(fmod(frame, grid.x), grid.y - 1 - floor(frame / grid.x));  // UV y runs up
    return (uv + cell) / grid;
}
float4 PlayOnce(float2 uv, float age, float2 grid)           // age 0..1, soft change between frames
{
    float last = grid.x * grid.y - 1, f = saturate(age) * last;
    float4 a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, FlipbookUV(uv, f, grid));
    float4 b = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, FlipbookUV(uv, min(f + 1, last), grid));
    return lerp(a, b, frac(f));
}
```

- **Loop**: `f = frac(_Time.y * fps / count) * count`, second frame `fmod(floor(f) + 1, count)`.
- **Hard frames** (pixel art): `frame = min(floor(age * count), count - 1)`, no blending.
- Speed: explosion 25 to 30 frames per second, smoke 10 to 15 with blending, pixel art 8 to 12.
- Copies must not run in step: add a random start per object or particle.

**Motion vectors** make 16 frames look like 60. The second sheet stores the movement to the next frame in RG (0.5 = none, sRGB off):

```hlsl
float2 uvA = FlipbookUV(uv, frame, _Grid.xy), uvB = FlipbookUV(uv, frame + 1, _Grid.xy);
float2 moveA = (SAMPLE_TEXTURE2D(_MotionMap, sampler_MotionMap, uvA).rg * 2 - 1) * _MotionStrength / _Grid.xy;
float2 moveB = (SAMPLE_TEXTURE2D(_MotionMap, sampler_MotionMap, uvB).rg * 2 - 1) * _MotionStrength / _Grid.xy;
float blend = frac(frame);
float4 result = lerp(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uvA - moveA * blend),
                     SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uvB + moveB * (1 - blend)), blend);
```

`_MotionStrength` comes from the exporter, usually 0.02 to 0.1 of a frame. Doubled edges instead of motion: wrong sign, or G inverted.

**Graph**: Flipbook node, Width = columns, Height = rows, Tile = frame number. Invert Y is on by default: frame 0 top left. Tile wraps around, so the frame after the last is the first again: Minimum(frame, count - 1) for a single run. Blending: two Flipbook nodes with Tile f and f + 1, Lerp with Fraction(f).

**Particle System**: the module Texture Sheet Animation already changes the UV. Do **not** use a Flipbook node on top of it. Blending: material option **Flip-Book Blending** of the URP particle shaders, and in the Renderer module Custom Vertex Streams **UV, UV2, AnimBlend** (UV2 arrives in TEXCOORD0.zw, AnimBlend in TEXCOORD1.x). In an own graph: UV0.xy and UV0.zw for the two samples, UV1.x for Lerp. `_Time` runs equally for all particles; use AgePercent or StableRandom.x as extra streams. [Particles](../shader-authoring/particles-vfx.md).

**Texture**: equal cells without gaps, 2 to 4 transparent pixels around each picture, more with mip maps; Wrap Clamp; size divisible by columns and rows. The effect must fade out before the last frame.

**What goes wrong**
- Runs backwards by rows or starts at the bottom: missing row flip, or Invert Y twice.
- Flash at the end of an explosion: first frame again; clamp the frame.
- Thin lines at the quad border: neighbor frame through filtering; `uv = lerp(0.01, 0.99, uv)`.
- Whole sheet visible: grid values not set in the material.
- Seam between frames with mip maps: `frac(uv * grid)` was used; use local UV + cell as above.
- Sprite in an atlas: first local coordinates. [Atlas UV](atlas-uv.md).

Sources: Shader Graph 17.7 `FlipbookNode.cs`; URP 17.7 `ParticleGUI.cs`, `ParticlesInput.hlsl`.
