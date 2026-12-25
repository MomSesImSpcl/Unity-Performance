# Burst targets: SIMD level per platform, intrinsics that fail to compile

Which code each Burst target gets, and what fails to compile on some of them. Checked with Burst 2.0.0 (built into Unity 6.6). How to write intrinsics and their ladder of `IsXxxSupported` tests: [Burst intrinsics](burst-intrinsics.md).

## Targets per platform

- Targets: `IsXXXSupported` folds to a constant per compiled target, and AOT builds compile once per selected target CPU. x64 levels stop at AVX2 (no AVX-512 target); with default Burst AOT settings a project builds X64_SSE2 and AVX2, not the Manual's SSE2 and SSE4 (a saved `BurstAotSettings_<platform>.json` keeps its selection), so every x64 CPU without AVX2, SSE4.2-only ones included, runs the SSE2 code.
- On Arm the default ARMV8A target (Android Arm64; the only Arm64 level for iOS, tvOS and visionOS) has no dot-product, crypto, CRC32, RDM or FP16 path: those intrinsics fail to compile there even inside `IsNeonSupported` and need ARMV8A_AARCH64_HALFFP, which the macOS Apple-silicon slice always uses, so one job compiles to different code on an iPhone and on a Mac.
- The Web (WASM32) target emits no SIMD.

## The Editor's target

Editor JIT target: the Editor compiles Burst code for the host CPU, so every `IsXXXSupported` that CPU has is true there (up to AVX2, FMA and F16C on an AVX2 machine, as in a player's AVX2 variant) and Editor runs never take the SSE2 or SSE4 tier of an `IsXXXSupported` ladder. No public Burst option or `BurstCompileAttribute` member names a JIT target, so test lower tiers in a player built with only that target (Burst 2.0.0, Unity 6.6 Editor in batch mode, i7-5930K).

## Rules for intrinsics

- Intrinsics: `Arm.Neon` runs on ARM64 only, with loads and stores only as `vld1`/`vst1` and one-register table lookups; `v64`/`v128`/`v256` are typeless.
- Guard with `IsXXXSupported` itself, never a cached flag, write the ladder newest to oldest with a 128-bit tier below AVX2, and pass immediates as literals or `const` (BC1304 otherwise). Put these tests outside the loop: [ladders](burst-intrinsics.md#the-ladder-of-isxxxsupported-tests).
- Outside Burst every flag is false, x86 intrinsics run slow reference code and Neon intrinsics throw.

## Neon crypto on ARMV9A (Android)

Experimental ARMV9A target (Android): in Burst 2.0.0, built into Unity 6.6, Neon crypto intrinsics fail to compile for it. `Arm.Neon.IsNeonCryptoSupported` is true there, yet a guarded `vaeseq_u8` stops with the internal compiler error "Cannot select: intrinsic %llvm.aarch64.crypto.aese"; the same code compiles for ARMV8A_AARCH64_HALFFP. No workaround is known that keeps ARMV9A, so leave it unticked in Burst AOT Settings for projects that call crypto intrinsics. Seen with Burst's standalone compiler for `vaeseq_u8`, and in the Editor's Burst Inspector with the ARMV9A target selected ("Unable to compile method", the same error in the Editor log), so the check needs no Android build; the other AES and SHA intrinsics were not tried.

## Neon FP16 vectors

Neon FP16 vectors: in Burst 2.0.0 the Neon FP16 vector intrinsics (for example `vaddq_f16`) and the vector conversion `vcvt_f32_f16` fail to compile with BC0102 ("Failed to resolve assembly: 'Unity.Burst ...'") on every target where `IsNeonHalfFPSupported` is true: Android ARMV8A_AARCH64_HALFFP and ARMV9A, and macOS Apple silicon; on ARMV8A the guarded branch folds away and compiles. Use the scalar FP16 intrinsics, or keep half data as `float` in Burst code; on x86 the F16C conversions compile. Seen with the compiler and shim an Editor build uses, not in an open Editor or a player build.
