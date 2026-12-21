## Branch layout: hot/cold code, arm order, Burst hints

Branchless code and predictable branches: [branch optimization](branch-optimization.md).

```csharp
// 1. Hot/cold separation: extract the heavy code of exception, logging, and rare branches into
//    NoInlining cold functions. Smaller hot-path code means better icache hit rates and easier inlining.
//    IL2CPP does no hot/cold splitting: throw and check paths already sit after the return as cold blocks.
//    A NoInlining helper helps only when the C++ compiler sees it never returns (same generated .cpp file,
//    full LTO, or MSVC /LTCG in Windows Master builds). A helper in another assembly makes the calling loop
//    save callee-saved registers and reload memory each iteration (33 against 25 ARM64 instructions at -O2),
//    and Android Master's default ThinLTO does not fix that; in a Windows Release build (no /GL) it stays a
//    call in the loop's slow path with a second bounds compare, while Windows Master gives it the same loop
//    as a same-class helper. Keep rare non-throwing calls out of hot loops.

// 2. Arm order: Mono and IL2CPP have no layout hint, and C# arm order is not a portable one. IL2CPP
//    (MSVC, Master and Release) puts the last-written arm (the else, the code after a guard's return, a
//    chain's final else) on the fall-through path, Mono the first arm; the body of an if without else
//    falls through on both (Windows x64 machine code). Timed on an i7-5930K, arm order moved time by at
//    most about one cycle per predictable decision, with no sign that holds across Mono, IL2CPP Master
//    and Release, so order arms for readability.

// 3. Burst hints (Unity.Burst.CompilerServices): Hint.Likely/Hint.Unlikely only change block layout (the cold
//    path leaves the loop's fall-through). Hint.Assume feeds a fact to the optimizer: it removes sign fix-ups,
//    null checks, loop guards and remainder loops; nothing checks it, and a false assumption is undefined behaviour.
```

**Predictors per core**: Apple Firestorm and first-generation Qualcomm Oryon predict with about 44K- and 40K-entry TAGE tables and the last 100 taken branches of path history, against about 6K entries on Skylake, so misprediction rates measured on an M-series Mac or a Snapdragon X laptop understate an Intel desktop's (simulated MPKI over 20% higher on Skylake): measure branch-heavy systems on the target with the smallest predictor. A mispredict costs 11-18 cycles on AMD Zen 1 to 5. Code placement alone moved a branchy binary search 2-7% on Oryon, Cascade Lake and Firestorm, so differences of that size in branchy code are unproven until they survive a rebuild with shifted code.
