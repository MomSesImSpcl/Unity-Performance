# UV distortion, flow maps and advection

Unity 6.7. Open for heat haze, rivers, lava, energy, wobbling pictures. Distortion moves the sample position, not the surface.

**Sign**: the picture moves against what you add to the UV. `uv + velocity * time` drifts backwards; for "moves along the flow" always **subtract**.

```hlsl
// wobble: strength in UV; subtract 0.5, otherwise the whole picture is shifted
float2 n = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, uv * 3 - float2(0.05, 0.08) * _Time.y).rg - 0.5;
float4 warped = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + n * _Strength);

// flow map: two phases, each hidden while it jumps back
float2 flow = (SAMPLE_TEXTURE2D(_FlowMap, sampler_FlowMap, uv).rg * 2 - 1) * _FlowDistance;
float p0 = frac(_Time.y / _Period), p1 = frac(p0 + 0.5);
float4 a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv * _Tiling - flow * p0);
float4 b = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv * _Tiling - flow * p1 + 0.37);
float4 flowing = lerp(a, b, abs(2 * p0 - 1));
```

The weights `1 - abs(2*p - 1)` of the two phases always add up to 1. The offset 0.37 stops both phases from showing the same picture, which looks like pulsing. The visible speed is `_FlowDistance / _Period`; a larger distance stretches the detail, a shorter period repeats sooner.

| Use | Start |
| --- | --- |
| Wobble of a picture, magic, card background | `_Strength` 0.03 to 0.06 (noise ±0.5 gives half of it) |
| Heat haze on the screen | 0.01 to 0.02 screen UV; 0.03 for an underwater view |
| River | `_FlowDistance` 0.2, `_Period` 2 s |
| Lava | distance 0.3, period 6 s, warp the color ramp coordinate too |
| Plain scroll | [UV transforms](uv-transform.md) |

Fade strength to 0 at the edge of a quad (`* saturate(min(uv, 1 - uv) * 8)` per axis) and in readable areas. For flames let the strength grow with height.

**Graph**
- Wobble: Tiling And Offset (Offset = Negate(Time × speed)) → Simple Noise (Scale 20 to 40) → Subtract 0.45 → Multiply strength → Add to UV. One noise pushes both axes along one diagonal; take a second one with another offset for V.
- Flow: Fraction(Time / Period) = p0; Fraction(p0 + 0.5) = p1; two Multiply → Subtract from UV → two samples; Lerp T = Absolute(p0 × 2 - 1).

**Flow map import**: sRGB off, no compression that shifts the neutral value, Repeat only if the map tiles. Neutral is (0.5, 0.5); 8 bit stores 0.498, a slow drift that a small dead zone removes. A map of another surface or painted with V down needs `flow.y = -flow.y`.

**Normal and color must share the phases.** Blend the two decoded normals with the same lerp factor and normalize, otherwise highlights slide over the waves.

**Simulated field**: read the old field against the velocity, `field = Sample(old, uv - velocity * dt / domainSize)`, write into a second texture and swap. [Compute recipes](../shader-recipes/compute-simulations.md), [interaction fields](interaction-fields.md).

**What goes wrong**
- Everything shifts to one corner: noise not centered around 0.
- Rhythmic pulsing: missing offset between the phases, or equal phase everywhere; add a low-frequency noise of 0 to 1 to `_Time.y / _Period`.
- Sudden jump: weight and phase belong to different samples.
- Smeared detail: distance too large for the texture; under half a tile.
- Streaks at the sprite border: distort local UV, [atlas UV](atlas-uv.md).

[Noise](noise.md), [water](../shader-recipes/water.md).

Sources: Shader Graph 17.7 `SimpleNoiseNode.cs`; [Catlike flow](https://catlikecoding.com/unity/tutorials/flow/texture-distortion/); [water overview](../authoring/shaders-water-refraction.md).
