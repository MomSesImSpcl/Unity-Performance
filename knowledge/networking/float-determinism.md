## Float determinism per backend

Part of [interpolation, prediction, rollback](latency-prediction.md) (Determinism).

- **Plain `float` math is not reproducible across backends or machines.** Unity's Mono x64 added `float`s in double precision (the JIT code of a `float` sum loop in a Windows x64 player; the cause, likely the `-O=-float32` option in Unity's binaries, is not isolated, and other float operations were not read). IL2CPP maps `Mathf` functions to each platform's C library.
- **State that must match**: use fixed-point integers (bit-identical on every backend; a Q16.16 multiply vectorizes in Burst) or Burst with `FloatMode.Deterministic` on every entry point that computes it. That mode turns loop vectorization off, and on ARMv7 it sets no flush-to-zero, so it is not reproducible there.
- **Raw float bits**: before hashing, comparing or serializing them, canonicalize NaN and signed zeros; only "the value is NaN" is portable. `float.NaN` is `FFC00000` on Mono and `7FC00000` on IL2CPP; a computed NaN was `FFC00000` on Mono x64 and is `7FC00000` on ARM64 (Arm's default NaN); which payload survives `a + b` depends on operand order. `Math.Pow(1, NaN)`, `Math.Pow(NaN, 0)` and `Math.Pow(-1, ±∞)` return NaN on IL2CPP but 1 on Mono, and `math.min`, `max`, `clamp` and `saturate` give different zero signs in managed code, Burst x86 and Burst ARM64.
