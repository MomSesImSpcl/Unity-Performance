# Knowledge index

Open the matching category index, then only the topics you need; never load whole folders. Topics are binding: a [HARD RULE] violation fails review; a [DEFAULT] applies unless the project has its own convention, which wins.

- [coding](coding/INDEX.md): while you write C#, by what you write: heavy calculations (Burst, jobs, SIMD)
- [csharp-rules](csharp-rules/INDEX.md): write-time hard rules, XML docs, static reset
- [gc-allocation](gc-allocation/INDEX.md): allocation sources and fixes, coroutines, GC modes
- [zero-gc](zero-gc/INDEX.md): tiers, zero-alloc patterns, guardrails
- [algorithms](algorithms/INDEX.md): complexity, data structures, anti-patterns A1–A12
- [unity-api](unity-api/INDEX.md): anti-patterns B1–B24, update loop, scenes, serialization, time
- [memory-layout](memory-layout/INDEX.md): memory cost, struct layout, SoA
- [compiler-runtime](compiler-runtime/INDEX.md): optimization ladder, IL2CPP, generics, unsafe, AOT
- [span-simd-concurrency](span-simd-concurrency/INDEX.md): Span, concurrency, async, parsing
- [jobs-burst-dots](jobs-burst-dots/INDEX.md): ECS, Burst targets and build settings
- [rendering-engine](rendering-engine/INDEX.md): draw calls, GPU, URP, LOD, assets, loading, tiers
- [lighting](lighting/INDEX.md): paths, lights, shadows, GI/lightmap cost
- [vfx](vfx/INDEX.md): Particle System, VFX Graph, decals, trails
- [physics](physics/INDEX.md): stepping, colliders, rigidbodies, queries, 2D
- [audio](audio/INDEX.md): import settings, load types, mixer, voices, video
- [ui](ui/INDEX.md): uGUI, TextMeshPro, UI Toolkit
- [networking](networking/INDEX.md): authority, tick rate, bandwidth, prediction, tests, NGO
- [animation](animation/INDEX.md): Animator cost, rigs, clips, curves, skinning, rebinding
- [measurement](measurement/INDEX.md): targets, budgets, diagnosis, profiling, benchmarks
- [design](design/INDEX.md): cohesion, coupling, patterns, ScriptableObjects, reuse, naming

Only when the task is about them:

- [2d](2d/INDEX.md): 2D Renderer, sprites, atlases, tilemaps
- [platforms](platforms/INDEX.md): mobile, Android, XR, web, console, PC; targets only
- [shaders](shaders/INDEX.md): shader speed: HLSL, compute, GPU, Shader Graph cost
- Create shaders: [recipes](shader-recipes/INDEX.md), [techniques](shader-techniques/INDEX.md), [setup](shader-authoring/INDEX.md)
- [other-languages](other-languages/INDEX.md): Go, C++, Java, Lua; embedded scripting; protocols
- [authoring](authoring/INDEX.md): content and editor how-to
- Create particles: [recipes](particle-recipes/INDEX.md), [techniques](particle-techniques/INDEX.md), [setup](particle-authoring/INDEX.md)
- [packages](packages/INDEX.md): check before new systems
- [post-processing](post-processing/INDEX.md): full-screen cost: bandwidth, blur, temporal
- Light a scene: [recipes](lighting-recipes/INDEX.md)
- Create looks, screen effects: [recipes](post-processing-recipes/INDEX.md), [setup](post-processing-authoring/INDEX.md)

[Workflows](workflows/INDEX.md) (reviews, diagnosis, zero-GC plans) when the task calls for one; [guides](guides/INDEX.md) (Git, project settings, netcode, templates) only on request.
