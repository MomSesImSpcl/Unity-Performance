# Burst code: what it may contain, float modes, calling it from C#

For the settings around Burst code. The loop rules are in [heavy calculations](burst-jobs.md#simd-loops-that-burst-can-vectorize), math functions in [Burst math](burst-math.md), Inspector, player checks and `OptimizeFor` in [Burst build settings](../jobs-burst-dots/burst-build-settings.md).

- Enable Burst on a Job (or on a `[BurstCompile]` static method). It gains most where loops vectorize; branchy scalar code with random memory access gains far less. The Web target has no SIMD ([Burst targets](../jobs-burst-dots/burst-targets.md)).
- Safety checks: Jobs > Burst > Enable Safety Checks offers Off, On (the Editor default, and back to On after an Editor restart) and Force On, which ignores `DisableSafetyChecks = true`.

## What Burst code may contain

What Burst code may contain, and what fails, throws or crashes instead.

- Only **unmanaged types**: structs, primitives, NativeContainers, and `Unity.Mathematics` types like float3 and float4x4. **Not allowed**: managed objects, `new` of classes or arrays, boxing and non-readonly statics. `static readonly` primitive and struct arrays compile and fold to constant data: index them and read `Length` in place only; never pass, write or nest them. Auto-layout structs, tuples included, compile when they are not part of a method signature or a job struct.
- `decimal` (16-byte software arithmetic) is documented as unsupported and only partly compiles; use `char` only as a 16-bit integer.
- A reference-type job field never runs, even unused: an `int[]` field compiles, but `Schedule` and `Run` throw `InvalidOperationException` in the Editor and in players, and a `string` field fails the player build (BC1051).
- Strings only as literals or interpolation for `Debug.Log`, FixedString and exception messages. Never read a `static readonly string`, use `const string`: the read compiles without a diagnostic, then crashes release players with an access violation inside `lib_burst_generated` (exit code 0xC0000005; an earlier run recorded 139), through `Debug.Log` and a FixedString alike, and in the Editor (safety checks on) the Burst job throws a `NullReferenceException`, logged in the Console, and stops before its later stores.
- Simple `throw` compiles, `catch` does not (BC1006). Players abort; the Editor logs the exception, and `Run()` and `Schedule().Complete()` return normally without rethrowing it; `finally` does not run on that path. Guard throws with `[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]`, otherwise warning BC1370 and an abort in players.

## Float modes

- **`FloatMode.Fast`** allows reciprocals, reassociation and FMA contraction, folds `math.isfinite`, `math.isinf` and `x != x` to constants (`math.isnan` survives), deletes Kahan compensation and reassociates hand-written polynomials and range reductions: use it only where results may change and are tested with a tolerance.
- `FloatMode.Deterministic` sets flush-to-zero around each entry point, turns loop vectorization off (integer loops too), ignores `FloatPrecision.Low`, rejects intrinsics (BC1305), and on ARMv7 sets no flush-to-zero, without any diagnostic.
- The mode belongs to the entry point: a helper called from Burst code compiles in its caller's mode, without a warning.
- `FloatPrecision.Low` changes only `sin`, `cos`, `pow`, `exp10` and `fmod` (Burst 2.0.0): Low `fmod` is wrong once |x / y| reaches 2^31, and Low `pow` must not see NaN, infinity or a negative base with a fractional exponent.

## Calling Burst from managed code

- It works outside Jobs too: in 6.6 managed code can call a `[BurstCompile]` static method directly if it is static and non-generic in a non-generic `[BurstCompile]` type (anything else silently stays managed); IL post-processing turns the call into a function-pointer call.
- Each call is an interop transition, so a small function can be slower than plain C#: pass a batch per call, never one element, and prefer jobs for work worth spreading over threads (light loops: [which form](burst-jobs.md#which-form-to-use)): in the Burst manual's example a plain `IJobParallelFor` beat even a batched function pointer ([numbers](../../numbers/burst.md#calling-from-managed-code)).
- With `FunctionPointer<T>`, call `BurstCompiler.CompileFunctionPointer` once per method into a `static readonly` field (each call repeats reflection and, with Burst disabled, pins the delegate with a `GCHandle` that is never freed) and cache `Invoke` in a static field: each read creates a new delegate, about 150 B of garbage.
- A static method that passes a container and a raw pointer to a helper can compute wrong results: [the bug and its rule](burst-vectorize.md#wrong-results-burst-helper-called-from-a-static-method).
