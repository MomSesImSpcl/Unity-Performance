# Branches in hot loops: sorted data, branchless code, min/max/clamp, Burst hints

For `if`, ternaries, `Min`, `Max`, `Clamp` and `math.select` that run per element, in managed and Burst code. Loop rules: [loops](loops.md).

## Make branches predictable first

Making branches predictable is more often useful than eliminating them: pre-sort or bucket the data so similar elements are processed consecutively, raising the branch predictor's hit rate (often faster than branchless, and more readable) when the sort or bucketing cost is paid back by the work it speeds up. A mispredict costs 11-18 cycles on AMD Zen 1 to 5. A mode test that does not change during the loop: [one loop per mode](managed-loops.md#one-loop-per-mode).

## Branchless code

- Worth doing only for hot branches that are random and unpredictable.
- **The compiler often does it**: Burst, clang and MSVC (IL2CPP) already turn a ternary into a conditional move or `andps`, though Burst's x86 backend turns most branchless lower-bound shapes back into a branch; RyuJIT usually already emits `cmov`. Unity's Mono x64 if-converts only a diamond whose arms are single integer instructions (`float` selects and multi-instruction arms stay branches; ARM64 Mono never emits a conditional select).
- **Bit-mask forms** of abs, min, max and sign therefore pay only on Mono with unpredictable data (a `float` sort-key xor mask ran about 4x faster than the ternary with random signs, Mono x64; [numbers](../../numbers/loops.md#branches)):

  ```csharp
  uint mask = (uint)((x - threshold) >> 31);     // manual bit tricks: only when you've proven cmov wasn't emitted
  uint r = (a & mask) | (b & ~mask);             // all ones when x < threshold: a, else b; wrong if x - threshold overflows int
  ```

- **A conditional move is not always faster**: with predictable text the unsigned range check `(uint)(x - 'a') <= 25u` ran 19% slower than the two-branch form in IL2CPP Master on Windows, because MSVC put it as a `cmov` into the loop-carried counter chain; on Mono the unsigned form was faster (random input not measured; [numbers](../../numbers/loops.md#branches)). Read the generated code to see which form you got before you replace a branch; if you time it, use the shipping backend.
- **Burst 2.0.0 (Unity 6.6) compiler error**: Burst stops with an internal compiler error when a negated comparison feeds a larger expression, e.g. `y ^ ((x ^ y) & -(x < y ? 1 : 0))`. Write `(x < y ? -1 : 0)`, or negate a local holding the 0/1 value. A Windows x64 player build fails; the Editor logs it and runs the job as managed code.

## Min, max and clamp

Choose by NaN and signed-zero rules, then by target.

- **NaN**: `math.clamp`/`saturate` turn NaN into the upper bound, `Mathf.Clamp` returns NaN.
- **Signed zero**: no form is commutative on -0/+0, and `math.min`/`max`/`clamp`/`saturate` give different zero signs in managed code, Burst x86 and Burst ARM64 (canonicalize before hashing).
- **Single calls in Burst 2.0.0** (instruction counts, not timed): `Math.Min(float)` and `MathF.Min` slowest; ternary and `Mathf.Min` one `minss` on x86, two instructions on ARM64; `math.min` one `fminnm` on ARM64, four to six on x86.
- **Reductions in Burst loops**: `math.min`/`max` float reductions vectorize in the default float mode (a ternary does not; `FloatMode.Fast` stayed scalar).
- **Index of the smallest `float` in Burst** (argmin): the `float4`/`int4` value-plus-index form with `math.select` vectorizes (4-5 times the scalar speed).

## Arm order and Burst hints

- **Arm order**: order arms for readability. Mono and IL2CPP have no layout hint, and arm order moved time by at most about one cycle per predictable decision, with no sign that holds across Mono, IL2CPP Master and Release ([numbers](../../numbers/loops.md#branches)).
- **`Hint.Likely`/`Hint.Unlikely`** (`Unity.Burst.CompilerServices`) only change block layout (the cold path leaves the loop's fall-through).
- **`Hint.Assume`** feeds a fact to the optimizer: it removes sign fix-ups, null checks, loop guards and remainder loops; nothing checks it, and a false assumption is undefined behaviour.
- Throw paths, logging and other rare code: [throw helpers and cold code](method-calls.md#throw-helpers-and-cold-code).

## If you time branches

- Use the target with the smallest predictor: misprediction rates measured on an M-series Mac or a Snapdragon X laptop understate an Intel desktop's ([predictors](../../numbers/loops.md#branches)).
- Code placement alone moved a branchy binary search 2-7% on Oryon, Cascade Lake and Firestorm, so differences of that size in branchy code are unproven until they survive a rebuild with shifted code.
