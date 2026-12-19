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
// Burst 2.0.0 (Unity 6.6) stops with an internal compiler error when a negated comparison feeds a larger
// expression, e.g. y ^ ((x ^ y) & -(x < y ? 1 : 0)). Write (x < y ? -1 : 0), or negate a local holding the
// 0/1 value. Seen with the standalone Burst compiler; how the Editor and player builds react is untested.
// Use the BCL versions of Math.Min/Max/Clamp (already optimal and vectorizable)

// 2. Make branches predictable (more often useful than eliminating them): pre-sort or bucket
//    the data so similar elements are processed consecutively, pushing the branch predictor's
//    hit rate toward 99% — often faster than branchless, and more readable.

// 3. Hot/cold separation: extract the heavy code of exception, logging, and rare branches into
//    NoInlining cold functions. Smaller hot-path code means better icache hit rates and easier inlining.
//    IL2CPP does no hot/cold splitting: throw and check paths already sit after the return as cold blocks.
//    A NoInlining helper helps only when the C++ compiler sees it never returns (same generated .cpp file,
//    full LTO, or MSVC /LTCG in Windows Master builds). A helper in another assembly makes the calling loop
//    save callee-saved registers and reload memory each iteration (33 against 25 ARM64 instructions at -O2),
//    and Android Master's default ThinLTO does not fix that; in a Windows Release build (no /GL) it stays a
//    call in the loop's slow path with a second bounds compare, while Windows Master gives it the same loop
//    as a same-class helper. Keep rare non-throwing calls out of hot loops.

// 4. Arm order: Mono and IL2CPP have no layout hint, and C# arm order is not a portable one. IL2CPP
//    (MSVC, Master and Release) puts the last-written arm (the else, the code after a guard's return, a
//    chain's final else) on the fall-through path, Mono the first arm; the body of an if without else
//    falls through on both (Windows x64 machine code). Timed on an i7-5930K, arm order moved time by at
//    most about one cycle per predictable decision, with no sign that holds across Mono, IL2CPP Master
//    and Release, so order arms for readability.
```
