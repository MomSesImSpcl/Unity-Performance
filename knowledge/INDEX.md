# Knowledge index

One file per topic. Open the matching category index, then only the topics you need; never load whole folders. Topics are binding: a [HARD RULE] violation fails review; a [DEFAULT] applies unless the project has its own convention, which wins.

- [csharp-rules](csharp-rules/INDEX.md): C#/Unity write-time and universal hard rules, XML documentation
- [gc-allocation](gc-allocation/INDEX.md): allocation sources and fixes (boxing, closures, LINQ, strings, Unity APIs, pooling)
- [zero-gc](zero-gc/INDEX.md): commitment tiers, zero-alloc architecture patterns, libraries, regression guardrails
- [algorithms](algorithms/INDEX.md): complexity, data structures, space budgets, anti-patterns A1–A12
- [unity-api](unity-api/INDEX.md): anti-patterns B1–B24, update architecture, scenes and lifetime, serialization
- [memory-layout](memory-layout/INDEX.md): memory cost model, struct layout, SoA, false sharing
- [compiler-runtime](compiler-runtime/INDEX.md): optimization ladder, runtime compatibility, JIT/IL2CPP, unsafe, AOT
- [span-simd-concurrency](span-simd-concurrency/INDEX.md): Span, SIMD, concurrency and async, string parsing
- [jobs-burst-dots](jobs-burst-dots/INDEX.md): Job System, Burst, ECS systems and adoption, main-thread scheduling
- [rendering-engine](rendering-engine/INDEX.md): draw calls, GPU, URP, lights, post FX, VFX, 2D, physics, assets, audio, loading
- [ui](ui/INDEX.md): uGUI, TextMeshPro, UI Toolkit: canvas, rebuilds, raycasts, lists, binding, styling
- [networking](networking/INDEX.md): netcode: authority, tick rate, bandwidth, interest, prediction, tests, NGO
- [animation](animation/INDEX.md): Animator cost: culling, rigs, curves, constraints, crowds, rebinding
- [measurement](measurement/INDEX.md): acceptance targets, budgets, diagnosis tree, profiling, Project Auditor, benchmarking
- [design](design/INDEX.md): cohesion, coupling, design patterns, ScriptableObjects, reuse and extension methods, naming and style

Optional, only when the task is about them:

- [platforms](platforms/INDEX.md): mobile, XR, web, console and PC rules; open only the platforms the project targets
- [other-languages](other-languages/INDEX.md): Go, C++, Java, Lua rules; cross-language protocol contracts
- [authoring](authoring/INDEX.md): content and editor how-to, opened by area (animation, shaders, lighting, VFX, levels, editor)

[Workflows](workflows/INDEX.md) (reviews, diagnosis, zero-GC plans) when the task calls for one; [guides](guides/INDEX.md) (Git, project settings, netcode, templates) only on request.
