## 3. ECS / DOTS (Entities 1.x) — the ultimate move at maximum scale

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

- **[DEFAULT] GameObjects for presentation only** (animation, sound, UI): fine while they number in the tens or hundreds and the heavy work runs in entities and Burst jobs; syncing thousands of them to entities each frame is not.
- **[HARD RULE] Access entities from systems, not from GameObject code**: GameObject updates bypass the ECS job safety checks. To touch GameObjects, use a non-Burst system.
- **[DEFAULT] Reference managed objects through `UnityObjectRef` fields**, not managed components (less efficient, may be phased out).
- Systems, structural changes, baking and allocators: [ECS systems and data](ecs-systems.md).
