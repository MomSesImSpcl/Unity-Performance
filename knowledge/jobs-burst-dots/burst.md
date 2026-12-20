## 2. The Burst compiler (SIMD and GC-free native code)

Enable Burst on a Job (or on a `[BurstCompile]` static method): LLVM compiles the IL into vectorized native code targeting the CPU, commonly giving **10–100×** on math-heavy code (Unity's DOTS e-book: a nearest-target search takes 342.9 ms on Mono and 1.4 ms as a Burst-compiled job, ~245×), and it works on mobile too (ARM NEON).

Editor JIT target: the Editor compiles Burst code for the host CPU, so every `IsXXXSupported` that CPU has is true there (up to AVX2, FMA and F16C on an AVX2 machine, as in a player's AVX2 variant) and Editor runs never take the SSE2 or SSE4 tier of an `IsXXXSupported` ladder. No public Burst option or `BurstCompileAttribute` member names a JIT target, so test lower tiers in a player built with only that target (Burst 2.0.0, Unity 6.6 Editor in batch mode, i7-5930K).

Experimental ARMV9A target (Android): in Burst 2.0.0, built into Unity 6.6, Neon crypto intrinsics fail to compile for it. `Arm.Neon.IsNeonCryptoSupported` is true there, yet a guarded `vaeseq_u8` stops with the internal compiler error "Cannot select: intrinsic %llvm.aarch64.crypto.aese"; the same code compiles for ARMV8A_AARCH64_HALFFP. No workaround is known that keeps ARMV9A, so leave it unticked in Burst AOT Settings for projects that call crypto intrinsics. Seen with Burst's standalone compiler for `vaeseq_u8`; the other AES and SHA intrinsics were not tried.

What Burst code may contain: [the HPC# subset](burst-hpc-subset.md). Inspector, safety checks, `OptimizeFor` and debug mode: [Burst build settings](burst-build-settings.md).

Calling Burst from managed code:

- It works outside Jobs too: in 6.6 managed code can call a `[BurstCompile]` static method directly if it is static and non-generic in a non-generic `[BurstCompile]` type (anything else silently stays managed); IL post-processing turns the call into a function-pointer call. Each call is an interop transition, so a small function can be slower than plain C#: pass a batch per call, never one element, and prefer jobs (in the Burst manual's sqrt kernel a plain `IJobParallelFor` beat a batched function pointer 1.26x and an unbatched one 1.93x). With `FunctionPointer<T>`, call `BurstCompiler.CompileFunctionPointer` once per method into a `static readonly` field (each call repeats reflection and, with Burst disabled, pins the delegate with a `GCHandle` that is never freed) and cache `Invoke` in a static field: each read creates a new delegate (in Windows x64 players 160 B per read on Mono, 146 B on IL2CPP Master and Release).
