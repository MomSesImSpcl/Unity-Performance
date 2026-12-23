# Knowledge index

One file per topic. Open the matching category index, then only the topics you need; never load whole folders. Topics are binding: a [HARD RULE] violation fails review; a [DEFAULT] applies unless the project has its own convention, which wins.

- [csharp-rules](csharp-rules/INDEX.md): write-time hard rules, XML docs, static reset
- [gc-allocation](gc-allocation/INDEX.md): allocation sources and fixes, coroutines, GC modes
- [zero-gc](zero-gc/INDEX.md): tiers, zero-alloc patterns, guardrails
- [algorithms](algorithms/INDEX.md): complexity, data structures, space budgets, anti-patterns A1–A12
- [unity-api](unity-api/INDEX.md): anti-patterns B1–B24, update loop, scenes, serialization, time
- [memory-layout](memory-layout/INDEX.md): memory cost, struct layout, SoA, false sharing
- [compiler-runtime](compiler-runtime/INDEX.md): optimization ladder, IL2CPP, generics, unsafe, AOT
- [span-simd-concurrency](span-simd-concurrency/INDEX.md): Span, SIMD, concurrency and async, parsing
- [jobs-burst-dots](jobs-burst-dots/INDEX.md): Job System, Burst, ECS, scheduling
- [rendering-engine](rendering-engine/INDEX.md): draw calls, GPU, URP, LOD, assets, loading, tiers
- [lighting](lighting/INDEX.md): lightmaps, GI, shadows, probes, light cost
- [vfx](vfx/INDEX.md): Particle System, VFX Graph, decals, lines and trails
- [physics](physics/INDEX.md): stepping, colliders, rigidbodies, queries, 2D physics
- [audio](audio/INDEX.md): import settings, load types, mixer, voices, video playback
- [ui](ui/INDEX.md): uGUI, TextMeshPro, UI Toolkit
- [networking](networking/INDEX.md): authority, tick rate, bandwidth, prediction, tests, NGO
- [animation](animation/INDEX.md): Animator cost, rigs, clips and curves, skinning, rebinding
- [measurement](measurement/INDEX.md): targets, budgets, diagnosis, profiling, benchmarks
- [design](design/INDEX.md): cohesion, coupling, patterns, ScriptableObjects, reuse, naming

Optional, only when the task is about them:

- [2d](2d/INDEX.md): 2D Renderer, sprites, atlases, tilemaps; 2D projects only
- [platforms](platforms/INDEX.md): mobile, Android, XR, web, console, PC; targets only
- [shaders](shaders/INDEX.md): HLSL, ShaderLab, compute, GPU architecture, Shader Graph cost; shader or GPU work only
- [other-languages](other-languages/INDEX.md): Go, C++, Java, Lua rules; embedded scripting; protocol contracts
- [authoring](authoring/INDEX.md): content and editor how-to, opened by area
- [particle-recipes](particle-recipes/INDEX.md): effects: fire, weather, magic, combat, UI
- [particle-techniques](particle-techniques/INDEX.md): building blocks
- [particle-authoring](particle-authoring/INDEX.md): modules, art, materials
- [packages](packages/INDEX.md): Unity packages; check before new systems
- [post-processing](post-processing/INDEX.md): full-screen effects, bandwidth, blur, temporal, grading; post work only
- [post-processing-authoring](post-processing-authoring/INDEX.md): visual design, setup, integration
- [post-processing-recipes](post-processing-recipes/INDEX.md): effect families and art styles

[Workflows](workflows/INDEX.md) (reviews, diagnosis, zero-GC plans) when the task calls for one; [guides](guides/INDEX.md) (Git, project settings, netcode, templates) only on request.
