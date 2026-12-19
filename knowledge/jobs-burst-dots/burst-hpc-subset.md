## Burst: the HPC# subset

What Burst code may contain, and what fails, throws or crashes instead. Burst 2.0.0 (built into Unity 6.6); player results from Windows x64 Mono and IL2CPP Master release players. Overview: [the Burst compiler](burst.md).

Constraints (the HPC# subset):

- Only **unmanaged types**: structs, primitives, NativeContainers, and `Unity.Mathematics` types like float3 and float4x4. **Not allowed**: managed objects, `new` of classes or arrays, boxing and non-readonly statics. `static readonly` primitive and struct arrays compile and fold to constant data: index them and read `Length` in place only; never pass, write or nest them.
- A reference-type job field never runs, even unused: an `int[]` field compiles, but `Schedule` and `Run` throw `InvalidOperationException` in the Editor and in players, and a `string` field fails the player build (BC1051).
- Strings only as literals or interpolation for `Debug.Log`, FixedString and exception messages. Never read a `static readonly string`, use `const string`: the read compiles without a diagnostic, then crashes players (exit 139, through `Debug.Log` and a FixedString alike) and gives an empty result in the Editor.
- Simple `throw` compiles, `catch` does not (BC1006). Players abort; the Editor logs the exception, and `Run()` and `Schedule().Complete()` return normally without rethrowing it; `finally` does not run on that path. Guard throws with `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]`, otherwise warning BC1370 and an abort in players.
- Prefer `Unity.Mathematics` (`math.xxx`, `float3`) over `Mathf` / `Vector3` for math — it's designed for SIMD and has Burst optimization hooks. Most `Mathf` types and methods work inside Burst code, but they are slower in some cases and vectorize worse.
- Use `Unity.Mathematics.Random` for random numbers (a value type, reproducible, one instance per thread).
