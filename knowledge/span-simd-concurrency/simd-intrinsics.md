## SIMD intrinsics and dispatch (Route B)

Split from [SIMD vectorization](simd.md), which holds the prerequisite, lane counts and the Unity route (Burst, Route C); Route A: [SIMD loops](simd-loops.md).

### Route B: hardware intrinsics (x86 Sse/Avx, Arm AdvSimd)

Only for extreme cases (specific shuffles, saturating arithmetic); you write one version per architecture plus a scalar fallback, which is expensive to maintain. Dispatch on `Vector128.IsHardwareAccelerated`. **Not available under IL2CPP/Mono.** That holds for .NET intrinsics only: Unity's Burst intrinsics (x86 up to AVX2 with FMA, F16C, BMI1/2, POPCNT; Arm Neon v8.0-v8.2) compile everywhere but accelerate only under Burst.

Burst intrinsics need an `IsXxxSupported` test on every tier and in every helper method that calls one (else BC1200), and a plain C# last tier (else a target with no true test silently skips the work). Test outside the loop, one loop per tier (dispatch at the Burst entry point): in Burst 2.0.0 a ladder in a loop can turn the whole method into `burst_abort`, silently; an X64_SSE4-only Mono player crashed, and so did a default-target non-development Mono player on an AVX2 CPU (one shape, 3 of 3 runs, exit code 0x80000003, "burst will now abort the Application"; 6000.6.11f1, Windows x64, i7-5930K), so it is not limited to older CPUs. All aborted shapes had an unguarded lower tier holding a loop; not all such shapes aborted. An in-loop `else if (Sse2.IsSse2Supported)` is no fix: an AVX2, SSE2, Neon, plain C# ladder still aborted on ARM64; hoisted, every tested ladder compiled on all 7 x64/Arm targets (Inspector, Arm compile only). Search each shipped target's Inspector output (ARM64 too) for `burst_abort`.

In Windows x64 players Mono and IL2CPP code is legacy SSE/SSE2 (IL2CPP compiles without `/arch`; the AVX code in `GameAssembly.dll` is runtime-dispatched library routines that carry `vzeroupper`), so SSE/AVX transition stalls do not come from managed code; a native AVX plug-in that returns without `vzeroupper` can cause them, while Burst's AVX2 target emits it itself.
