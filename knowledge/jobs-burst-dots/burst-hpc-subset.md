## Burst: the HPC# subset

What Burst code may contain, and what fails, throws or crashes instead. Burst 2.0.0 (built into Unity 6.6); player results from Windows x64 Mono and IL2CPP Master release players. Overview: [the Burst compiler](burst.md).

Constraints (the HPC# subset):

- Only **unmanaged types**: structs, primitives, NativeContainers, and `Unity.Mathematics` types like float3 and float4x4. **Not allowed**: managed objects, `new` of classes or arrays, boxing and non-readonly statics. `static readonly` primitive and struct arrays compile and fold to constant data: index them and read `Length` in place only; never pass, write or nest them. Auto-layout structs, tuples included, compile when they are not part of a method signature or a job struct.
- `decimal` (16-byte software arithmetic) is documented as unsupported and only partly compiles; use `char` only as a 16-bit integer.
- A reference-type job field never runs, even unused: an `int[]` field compiles, but `Schedule` and `Run` throw `InvalidOperationException` in the Editor and in players, and a `string` field fails the player build (BC1051).
- Strings only as literals or interpolation for `Debug.Log`, FixedString and exception messages. Never read a `static readonly string`, use `const string`: the read compiles without a diagnostic, then crashes release players with an access violation inside `lib_burst_generated` (exit code 0xC0000005; an earlier run recorded 139), through `Debug.Log` and a FixedString alike, and in the Editor (safety checks on) the Burst job throws a `NullReferenceException`, logged in the Console, and stops before its later stores.
- Simple `throw` compiles, `catch` does not (BC1006). Players abort; the Editor logs the exception, and `Run()` and `Schedule().Complete()` return normally without rethrowing it; `finally` does not run on that path. Guard throws with `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]`, otherwise warning BC1370 and an abort in players.
- Math (`Unity.Mathematics` against `Mathf`) and `Unity.Mathematics.Random`: [Burst math](burst-math.md).
