## 4. Branch optimization

```csharp
// 1. Branchless — worth doing only for hot branches that are random and unpredictable:
int max = a > b ? a : b;                       // RyuJIT usually already emits cmov; read the assembly before acting
// Unity's Mono x64 if-converts only a diamond whose arms are single integer instructions (float selects and
// multi-instruction arms stay branches; ARM64 Mono never emits a conditional select). Burst, clang and MSVC
// (IL2CPP) already turn a ternary into a conditional move or andps, though Burst's x86 backend turns most
// branchless lower-bound shapes back into a branch. So bit-mask forms of abs, min, max and sign pay only on
// Mono with unpredictable data (a float sort-key xor mask ran 4.3 times faster than the ternary with random
// signs, Mono x64). A conditional move is not always faster: in a Windows x64 IL2CPP Master player MSVC put
// the range check (uint)(x - 'a') <= 25u as a cmov into the loop-carried counter chain, and counting the
// lowercase letters of predictable text ran 19% slower than the two-branch form (0.945 against 0.791 ns per
// char), while on Mono the unsigned form was faster (0.838 against 0.905 ns); random input not measured.
// Read the generated code and time it on the shipping backend.
uint mask = (uint)((x - threshold) >> 31);     // manual bit tricks: only when you've proven cmov wasn't emitted
uint r = (a & mask) | (b & ~mask);             // all ones when x < threshold: a, else b; wrong if x - threshold overflows int
// Burst 2.0.0 (Unity 6.6) stops with an internal compiler error when a negated comparison feeds a larger
// expression, e.g. y ^ ((x ^ y) & -(x < y ? 1 : 0)). Write (x < y ? -1 : 0), or negate a local holding the
// 0/1 value. A Windows x64 player build fails; the Editor logs it and runs the job as managed code.
// Min/max/clamp: choose by NaN and signed-zero rules, then by target. math.clamp/saturate turn NaN into the upper
// bound, Mathf.Clamp returns NaN; no form is commutative on -0/+0, and math.min/max/clamp/saturate give different
// zero signs in managed code, Burst x86 and Burst ARM64 (canonicalize before hashing). Burst 2.0.0 instruction
// counts (not timed): Math.Min(float) and MathF.Min slowest; ternary and Mathf.Min one minss on x86, two
// instructions on ARM64; math.min one fminnm on ARM64, four to six on x86. In Burst loops math.min/max float
// reductions vectorize in the default float mode (a ternary does not; FloatMode.Fast stayed scalar), and a float
// argmin in the float4/int4 value-plus-index form with math.select (4-5 times scalar).

// 2. Make branches predictable (more often useful than eliminating them): pre-sort or bucket
//    the data so similar elements are processed consecutively, raising the branch predictor's
//    hit rate (often faster than branchless, and more readable) when the sort or bucketing cost
//    is paid back by the work it speeds up.
```

Hot/cold separation, arm order, Burst branch hints and predictor differences per core: [branch layout](branch-layout.md).
