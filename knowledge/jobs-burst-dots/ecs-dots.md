## 3. ECS / DOTS (Entities 6.7.0, a core package since Unity 6.4) — the ultimate move at maximum scale

Data-oriented layout (SoA + contiguous archetype chunks) + fully Job-ified + Burst, supporting tens of thousands of active entities and up (bullet hell, RTS armies, crowd simulation).

Adoption test (assess honestly; don't use it for its own sake). Entity count is an indicator, not a threshold: also weigh computational complexity per entity, update frequency, data locality, parallelization potential and the architectural/retrofit cost:

- ✅ Tens of thousands of homogeneous entities, regular logic, and a team willing to accept a brand-new programming model → worth it
- ⚠️ Hundreds to a thousand entities → the "hybrid mode" above (Manager + Job + Burst) is usually enough and costs far less to adopt
- ❌ Ordinary gameplay / UI / flow logic → don't ECS it
- ✅ Unity's own reasons to build a project's foundation on entities (DOTS e-book): ambitious-scale simulation, ambitious-scale environments (many static elements, streaming), netcode with client-side prediction (only Netcode for Entities offers it; see [networking](../networking/latency-prediction.md)), Unity Physics (deterministic), or the team prefers the ECS way of writing code.
- ❌ GPU-bound game → DOTS only reduces CPU time; it won't fix the frame ([CPU vs GPU bound](../measurement/cpu-vs-gpu-bound.md)). Freed CPU headroom still helps lower-end targets.
- Retrofit cost: Burst jobs with Collections and Mathematics need no entities and retrofit cheaply into a GameObject codebase; retrofitting GameObject code to Entities is usually an invasive rewrite, so decide on entities early.

**Hybrid mode (the most common frontier practice)**: a GameObject presentation layer plus an ECS/Job computation layer — logic data lives in NativeArrays processed by Burst Jobs, and each frame writes back a small number of Transforms and animation parameters. Pair the rendering with Entities Graphics or BatchRendererGroup (see GPU Resident Drawer in [DrawCalls and batching](../rendering-engine/drawcalls-batching.md) — the same underlying system).

Rules for entities projects:

- **[DEFAULT] GameObjects for presentation only** (animation, sound, UI): fine while the heavy work runs in entities and Burst jobs; the per-frame cost of syncing them with entities grows with their count, so profile it.
- **[HARD RULE] Access entities from systems, not from GameObject code**: GameObject updates bypass the ECS job safety checks. To touch GameObjects, use a non-Burst system.
- **[DEFAULT] Reference managed objects through `UnityObjectRef` fields**, not managed components (managed `IComponentData` and managed shared components are compile errors, baking included). `UnityObjectRef<T>.Value` looks the object up on every read, first in a managed table, then through `Resources.EntityIdToObject` on a miss, and Burst cannot compile it: read it on the main thread outside inner loops, once per system update into a local. One read of a GameObject created at run time cost 19.0-20.1 ns on Mono and 29.0-29.4 ns on IL2CPP Master, against 0.28-0.56 ns for a cached reference, with no GC allocation (Windows x64 players, 6000.6.11f1, Entities 6.6.0, i7-5930K; baked and scene-loaded references not measured).
- Systems, structural changes and allocators: [ECS systems and data](ecs-systems.md); baking: [ECS baking and subscenes](ecs-baking.md); Entities or Arch: [library choice](ecs-library-choice.md).
