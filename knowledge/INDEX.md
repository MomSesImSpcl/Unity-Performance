# Knowledge index

One file per topic. Open the matching category index, then only the topics you need; never load whole folders. Topics are binding rules: a [HARD RULE] violation fails review, a [DEFAULT] applies when the project has no convention of its own, and project conventions take precedence over defaults.

- [csharp-rules](csharp-rules/INDEX.md): C#/Unity write-time and universal hard rules, XML documentation
- [gc-allocation](gc-allocation/INDEX.md): allocation sources and fixes (boxing, closures, LINQ, strings, Unity APIs, pooling, coroutines)
- [zero-gc](zero-gc/INDEX.md): commitment tiers, zero-alloc architecture patterns, libraries, regression guardrails
- [algorithms](algorithms/INDEX.md): complexity, data structures, space budgets, anti-patterns A1–A12
- [unity-api](unity-api/INDEX.md): Unity API, lifecycle and async anti-patterns B1–B24, update architecture
- [memory-layout](memory-layout/INDEX.md): memory cost model, struct layout, SoA, false sharing
- [compiler-runtime](compiler-runtime/INDEX.md): optimization ladder, runtime compatibility, JIT/IL2CPP, unsafe, AOT
- [span-simd-concurrency](span-simd-concurrency/INDEX.md): Span, SIMD, concurrency and async, string parsing
- [jobs-burst-dots](jobs-burst-dots/INDEX.md): Job System, Burst, ECS, main-thread scheduling
- [rendering-engine](rendering-engine/INDEX.md): DrawCalls, GPU, physics, assets, loading, quality tiers
- [ui](ui/INDEX.md): UGUI and TextMeshPro: Canvas, rebuilds, raycasts, scroll lists
- [measurement](measurement/INDEX.md): acceptance targets, diagnosis tree, profiling, benchmarking
- [design](design/INDEX.md): cohesion, coupling, design patterns, naming and style

Optional, only when the task is about them:

- [other-languages](other-languages/INDEX.md): Go, C++, Java, Lua rules; cross-language protocol contracts
- [tencent-ecosystem](tencent-ecosystem/INDEX.md): UPA, PerfDog/WeTest, Bugly/CrashSight field practice

Workflows (performance review, symptom diagnosis, device acceptance, zero-GC plan, code review, defining standards) load only when the task calls for one: [workflows](workflows/INDEX.md).

Text citing an old file name or section ("see engine-rendering.md", "cohesion §3"): [old names](old-names.md).
