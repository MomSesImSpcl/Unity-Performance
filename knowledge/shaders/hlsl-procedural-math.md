# HLSL procedural math: hashes, coordinates, time, smooth minimum

Open when: writing random numbers, noise, animated or SDF shaders, or effects that run for hours.

Ray march loops, fBm: [ray march, noise](../authoring/shaders-raymarch-noise.md). Unit costs: [arithmetic](hlsl-arithmetic.md). Random values as indices: [numerics](shader-numerics.md).

- **Integer hashes, not `frac(sin(dot(p, k)) * 43758.5453)`**: the multiply amplifies the low bits of `sin`, which D3D lets GPUs differ in by 8e-4; fusing the dot product into a `mad` alone changed 7 to 9% of outputs by more than 0.01 (float32 emulation of the formula, not GPU-measured). Integer mul, xor and shift hashes are bit-exact on every GPU, so results match across platforms, frames and the CPU. Quantize float inputs first (`uint2(floor(p))`): `asuint` differs for +0 and -0.
- **Which hash** (Jarzynski and Olano, JCGT 2020: TestU01 quality, speed on a GTX 1080): fastest to best, 1D iqint1, pcg, xxhash32, pcg3d, pcg4d; N-D inputs pcg3d or pcg4d. Nest dimensions, `Pcg(x + Pcg(y))`; `hash(a * x + b * y)` destroys quality. Where 32-bit integer multiply is quarter rate (GCN), multiply-heavy hashes cost more: time on the target if a hash dominates.

```hlsl
uint Pcg(uint v)
{
    uint s = v * 747796405u + 2891336453u;
    uint w = ((s >> ((s >> 28u) + 4u)) ^ s) * 277803737u;
    return (w >> 22u) ^ w;
}
```

- **Unity's hashes**: Core RP `Hash` and `GenerateHashedRandomFloat(uint2(positionSS.xy))` suit neighbouring pixel seeds; one `XorShift` step or one `JenkinsHash` round seeded with neighbouring indices shows patterns: hash the seed first. Shader Graph noise nodes use `Hash_Tchou` (cheap, weakly mixed): fine for noise gradients, not for Monte Carlo or stochastic effects (pcg in a Custom Function). Verify: render the hash as greyscale and look for structure.
- **Large coordinates quantize**: float32 spacing is 9.8e-4 at 1e4 and 7.8e-3 at 1e5 (128 steps per unit), so noise at `worldPos * frequency` steps visibly from about 1e4 to 1e5. Wrap by the noise period before scaling (`fmod(worldPos, period)`, period a multiple of the cell) or pass an origin offset; non-periodic noise seams at the wrap. Verify: move the camera 1e5 units out.
- **Long-running time**: float32 time spacing is 7.8e-3 s after a day, 0.0625 s after a week; `sin(t * 6.2831853 * f)` at 3.3 Hz errs 0.26 after 1e5 s (float32 emulation of the formula, not GPU-measured). `sin(frac(t * f) * 6.2831853)` keeps `sin` inside D3D's specified [-100 pi, 100 pi] but cannot restore bits lost in `t * f`. Wrap on the CPU in double: `Shader.SetGlobalFloat(id, (float)(Time.timeAsDouble % period));` with `period` a common multiple of every effect period, else the wrap jumps. Verify: add a large time offset and watch for stepping.
- **Smooth minimum**: polynomial forms (quadratic, cubic) are exact `min` outside the blend band and need no transcendental. The exponential form `-k * log2(exp2(-a / k) + exp2(-b / k))` returns +inf once both terms underflow (half, k = 0.1: from a = 3), which ends a ray march; subtract `m = min(a, b)` inside so one term stays 1. Blends are not exact distance bounds: scale march steps below 1. Verify: plot the blend along a line, in the precision used.

Sources: https://jcgt.org/published/0009/03/02/, https://www.reedbeta.com/blog/hash-functions-for-gpu-rendering/, https://iquilezles.org/articles/smin/, https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm, com.unity.render-pipelines.core@17.7.0 ShaderLibrary/Random.hlsl, ShaderLibrary/Hashes.hlsl
