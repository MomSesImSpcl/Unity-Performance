# Knowledge index

One file per topic. Open the matching category index, then only the topics you need; never load whole folders. Topics are binding rules: a [HARD RULE] violation fails review, a [DEFAULT] applies when the project has no convention of its own, and project conventions take precedence over defaults.

- [csharp-rules](csharp-rules/INDEX.md): C#/Unity write-time and universal hard rules, XML documentation
- [gc-allocation](gc-allocation/INDEX.md): allocation sources and fixes (boxing, closures, LINQ, strings, Unity APIs, pooling, coroutines)
- [zero-gc](zero-gc/INDEX.md): commitment tiers, zero-alloc architecture patterns, libraries, regression guardrails
- [algorithms](algorithms/INDEX.md): complexity, data structures, space budgets, anti-patterns A1–A12
- [unity-api](unity-api/INDEX.md): Unity API, anti-patterns B1–B24, update architecture, scenes and object lifetime, serialization
- [memory-layout](memory-layout/INDEX.md): memory cost model, struct layout, SoA, false sharing
- [compiler-runtime](compiler-runtime/INDEX.md): optimization ladder, runtime compatibility, JIT/IL2CPP, unsafe, AOT
- [span-simd-concurrency](span-simd-concurrency/INDEX.md): Span, SIMD, concurrency and async, string parsing
- [jobs-burst-dots](jobs-burst-dots/INDEX.md): Job System, Burst, ECS systems and adoption, main-thread scheduling
- [rendering-engine](rendering-engine/INDEX.md): draw calls, GPU, URP, lights/shadows, post FX, VFX, 2D, physics, assets, audio, loading, tiers
- [ui](ui/INDEX.md): uGUI, TextMeshPro, UI Toolkit: canvas, rebuilds, raycasts, lists, binding, controls, styling, text
- [networking](networking/INDEX.md): netcode: authority, tick rate, bandwidth, interest, prediction, network tests; NGO page
- [animation](animation/INDEX.md): Animator cost: culling, rigs, curves, constraints, crowds, rebinding
- [measurement](measurement/INDEX.md): acceptance targets, budgets, diagnosis tree, profiling, Project Auditor, benchmarking
- [design](design/INDEX.md): cohesion, coupling, design patterns, ScriptableObjects, reuse and extension methods, naming and style

Optional, only when the task is about them:

- [platforms](platforms/INDEX.md): mobile, XR, web, console and PC rules; open only the platforms the project targets
- [other-languages](other-languages/INDEX.md): Go, C++, Java, Lua rules; cross-language protocol contracts

- [authoring](authoring/INDEX.md): content and editor how-to (animation, shaders, lighting, VFX, 2D, XR, levels, editor tools), routed by area

On request only: [workflows](workflows/INDEX.md) (reviews, diagnosis, zero-GC plans), [guides](guides/INDEX.md) (Git, project settings, netcode choice, script templates).
