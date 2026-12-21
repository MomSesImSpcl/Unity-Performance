## Porting Mathf code to Unity.Mathematics: results that change

Open when moving `Mathf`/`Vector3` code into Burst. Differences from the Unity 6.7 Manual's comparison; which API to use and its speed: [Burst math](burst-math.md).

- `math.sign(0)` returns 0; `Mathf.Sign(0)` returns 1.
- `float2/3/4 ==` compares each component exactly and returns `bool2/3/4`; `Vector2/3/4 ==` (and `Quaternion`, `Matrix4x4 ==`) compares approximately and returns `bool`; `quaternion` has no `==`.
- `math.normalize` of a very small vector returns NaN where `Vector3.Normalize` returns zero: `math.normalizesafe` is the closer match. A zero `Quaternion.Normalize` returns identity.
- `quaternion.Euler` takes radians, `Quaternion.Euler` degrees.
- `float4x4 *` multiplies componentwise: use `math.mul` for the matrix product that `Matrix4x4 *` gives.
- `Unity.Mathematics.Random` and `UnityEngine.Random` use different algorithms, so equal seeds give different sequences and replays seeded through `UnityEngine.Random` do not reproduce. `NextFloat(min, max)` excludes the maximum; `Random.Range(float, float)` includes it (integer `Random.Range` excludes it).
- `math.lerp` matches `LerpUnclamped`, and `dot` and `cross` match; `math.slerp` and `SlerpUnclamped` switch to normalized lerp at different thresholds, so close quaternions can differ slightly.
