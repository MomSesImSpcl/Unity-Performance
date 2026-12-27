# Burst build settings: Inspector, safety checks, Editor fallback, `ExpectVectorized`, `OptimizeFor`

Settings that change which Burst code runs and how fast. Checked with Burst 2.0.0 (built into Unity 6.6) on Windows x64 with the AVX2 target. What each platform gets: [Burst targets](burst-targets.md). Float modes and calling Burst from C#: [Burst code](burst-compiler.md).

## Safety checks, Inspector and timing

- Debugging: Jobs > Burst > Inspector shows the generated assembly; read it with Burst safety checks off. With them On (the Editor default) `NativeArray` and `NativeList.AsArray()` loops compile to scalar code with per-element checks while `UnsafeList` and `FixedList` loops keep their vector code, so the Inspector understates what players (checks off) get.
- **In the Editor, safety checks slow `NativeArray` loops**: on 4,096 `int` a sum ran 6.8x and a store loop 20x slower, while the `NativeList` and `UnsafeList` loops timed did not change (a loop over `NativeList.AsArray()` does lose its vector code); with checks off an Editor `NativeArray` sum still ran 1.5x slower than in release players ([numbers](../../numbers/burst-settings.md#safety-checks-in-the-editor)). If you time Burst jobs, turn the checks off and confirm in a player.
- Players compile Burst safety checks off. `UNITY_BURST_ENABLE_SAFETY_CHECKS_IN_PLAYER_BUILD` turns them on only in a Development build and only when the Burst step reruns (an incremental rebuild kept them off until `Library/Bee` and `Library/BurstCache` were deleted), and in a Mono Development player it did not bring the container checks back.
- `[BurstCompile(CompileSynchronously = true)]` matters only in the Editor, where Play mode compiles Burst asynchronously and runs the managed version until compilation finishes; the flag makes the first call wait for Burst instead. Players load Burst code compiled ahead of time into one native library, so it has no effect there.

## Editor fallback to managed code

In the Editor one failing job can make the jobs compiled with it run managed, without a clear message (Editor in batch mode; players not run with these jobs): BC1064 errors (`v64`/`v128`/`v256` by value at a `DllImport`) kept two error-free jobs of their assembly managed in every run, and a job calling `Marshal.GetLastWin32Error` compiled with no BC error, then failed to bind at load ("Unable to find internal function", then "Burst is disabled for ...") and took four other jobs of its compile request with it. Editor timings of such jobs are managed timings: check the Editor log for BC errors and "Burst is disabled for" lines before trusting them.

## Compile-time check: `Loop.ExpectVectorized()`

Compile-time check: `Loop.ExpectVectorized()` called unconditionally in a hot Burst loop's body fails compilation (BC1321) when the loop stops vectorizing. Do not put it inside an `if` (Unity 6.6 reported BC1321 there, although the Manual says it gives no error); it is no width guard for float sums (on ARMV8A an in-order float reduction counts as vectorized); and the Web (WASM32) target emits no SIMD, so the call fails Web builds: keep it out of code compiled for the Web.

## `OptimizeFor` and debug mode

- **`OptimizeFor`**: leave it at Default unless the Inspector shows a difference: Default, Balanced, Performance and FastCompilation gave identical x64 code on all methods tested, and FastCompilation compiled within 3% of Balanced ([numbers](../../numbers/burst-settings.md#optimizefor)). Size changes code (no loop vectorization on small loops) and as the global AOT setting wins over a per-method `Performance`: do not set it globally for a platform whose hot loops need SIMD. Arm targets not probed.
- **Native Debug Mode Compilation** slowed Editor Burst jobs at least 3x on a float loop, a job with an explicit `OptimizeFor.Performance` included, and is a per-user preference shared by every project: turn it off after native debugging ([numbers](../../numbers/burst-settings.md#native-debug-mode)).
