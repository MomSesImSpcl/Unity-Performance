# Burst math, random numbers, porting from Mathf

Which math and random-number APIs to use in and outside Burst code. Loop rules: [heavy calculations](burst-jobs.md).

## Which math API

- **In Burst code**: prefer `Unity.Mathematics` (`math.xxx`, `float3`) over `Mathf` / `Vector3` for math. `Mathf` and `System.Math` calls compile to double-precision kernels (half the vector lanes) and `Matrix4x4 *` stays an out-of-line call, while `math.*` runs float kernels and the `float4` types are native SIMD types. This does not carry over to `float3` fields in array-of-struct loops ([which fields](burst-vectorize.md#array-of-structs-which-fields)).
- **Transcendental functions in Burst**: batch `sin`, `exp`, `log`, `pow` over arrays so they vectorize (scalar calls go to SLEEF).
- **Outside Burst**: `math` gains nothing over `Mathf`: its transcendentals and rounding call `System.Math` in double, `float4x4` products run scalar, and on Mono every `float3`/`float4` operator is a struct-returning call evaluated in double, so managed loops over them ran 3-5x slower ([numbers](../../numbers/burst.md#math-outside-burst)): prefer `math` in Burst code.
- Conversions between UnityEngine and Mathematics types are inlined field copies: convert at the job boundary.
- **`System.Numerics` in Burst**: `Vector2/3/4` and `Matrix4x4` compile to packed code, `Vector4` loops as fast as `float4` loops. Burst code may keep them; porting to them gains nothing.

## Random numbers

- Use `Unity.Mathematics.Random` for random numbers (a value type, reproducible): in jobs create one generator per index with `Random.CreateFromIndex(index)`, since a generator copied into parallel jobs repeats one sequence (by design; not tested).
- It is xorshift32: a zero state returns 0 forever (the Editor throws on a zero seed, players do not check), small consecutive seeds give near-zero first draws (hash the seed), and it fails BigCrush and PractRand; where quality matters use [NRandom](https://github.com/nuskey8/NRandom)'s `Xoshiro256StarStar` struct, faster in Burst and slightly slower in managed code ([numbers](../../numbers/burst.md#random-numbers)).
- On Mono keep the generator in a local inside the loop.
- Keep `System.Random` out of hot code: Unity's is the Knuth subtractive generator behind virtual calls, and one instance shared by several threads on Mono collapses to returning 0 permanently. On CoreCLR `System.Random()` is faster without a seed.

## Porting Mathf code: results that change

Differences from the Unity 6.7 Manual's comparison:

- `math.sign(0)` returns 0; `Mathf.Sign(0)` returns 1.
- `float2/3/4 ==` compares each component exactly and returns `bool2/3/4`; `Vector2/3/4 ==` (and `Quaternion`, `Matrix4x4 ==`) compares approximately and returns `bool`; `quaternion` has no `==`.
- `math.normalize` of a very small vector returns NaN where `Vector3.Normalize` returns zero: `math.normalizesafe` is the closer match. A zero `Quaternion.Normalize` returns identity.
- `quaternion.Euler` takes radians, `Quaternion.Euler` degrees.
- `float4x4 *` multiplies componentwise: use `math.mul` for the matrix product that `Matrix4x4 *` gives.
- `Unity.Mathematics.Random` and `UnityEngine.Random` use different algorithms, so equal seeds give different sequences and replays seeded through `UnityEngine.Random` do not reproduce. `NextFloat(min, max)` excludes the maximum; `Random.Range(float, float)` includes it (integer `Random.Range` excludes it).
- `math.lerp` matches `LerpUnclamped`, and `dot` and `cross` match; `math.slerp` and `SlerpUnclamped` switch to normalized lerp at different thresholds, so close quaternions can differ slightly.
