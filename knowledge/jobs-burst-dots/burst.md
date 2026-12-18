## 2. The Burst compiler (SIMD and GC-free native code)

Enable Burst on a Job (or on a `[BurstCompile]` static method): LLVM compiles the IL into vectorized native code targeting the CPU, commonly giving **10–100×** on math-heavy code (Unity's DOTS e-book: a nearest-target search takes 342.9 ms on Mono and 1.4 ms as a Burst-compiled job, ~245×), and it works on mobile too (ARM NEON).

Experimental ARMV9A target (Android): in Burst 2.0.0, built into Unity 6.6, Neon crypto intrinsics fail to compile for it. `Arm.Neon.IsNeonCryptoSupported` is true there, yet a guarded `vaeseq_u8` stops with the internal compiler error "Cannot select: intrinsic %llvm.aarch64.crypto.aese"; the same code compiles for ARMV8A_AARCH64_HALFFP. No workaround is known that keeps ARMV9A, so leave it unticked in Burst AOT Settings for projects that call crypto intrinsics. Seen with Burst's standalone compiler for `vaeseq_u8`; the other AES and SHA intrinsics were not tried.

Constraints (the HPC# subset):

- Only **unmanaged types**: structs, primitives, NativeContainers, and `Unity.Mathematics` types like float3 and float4x4. **Not allowed**: managed objects, classes, strings, ordinary arrays, boxing, or `throw` (restricted).
- Prefer `Unity.Mathematics` (`math.xxx`, `float3`) over `Mathf` / `Vector3` for math — it's designed for SIMD and has Burst optimization hooks. Most `Mathf` types and methods work inside Burst code, but they are slower in some cases and vectorize worse.
- Use `Unity.Mathematics.Random` for random numbers (a value type, reproducible, one instance per thread).
- Debugging: Jobs > Burst > Inspector shows the generated assembly; `[BurstCompile(CompileSynchronously = true)]` guarantees the first call already runs the optimized version.
- It works outside Jobs too: a `[BurstCompile]` static method plus a function pointer (`BurstCompiler.CompileFunctionPointer`) is a good way to speed up a single math-heavy function in place.
