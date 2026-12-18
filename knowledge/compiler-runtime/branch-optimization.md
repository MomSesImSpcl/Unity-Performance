## 4. Branch optimization

```csharp
// 1. Branchless — worth doing only for hot branches that are random and unpredictable:
int max = a > b ? a : b;                       // the JIT usually already emits cmov; read the assembly before acting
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
```
