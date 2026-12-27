# Entities (ECS, DOTS): when it pays off, systems, jobs, structural changes, spawning, events, baking

Read this whole page before you write Entities code or decide for or against it. It applies when the project uses the Entities package (`ISystem`, `SystemAPI`, `IJobEntity`, `IComponentData`, `EntityManager`, `EntityCommandBuffer`, bakers, subscenes), or when someone considers it for very many units, bullets or crowd members. Version: Entities 6.7, a core package since Unity 6.4; the rules for systems, structural changes and data shapes were written for 6.6. Burst, jobs and native containers in general, also for the loops inside entity jobs: [heavy calculations](burst-jobs.md).

## When Entities is the better choice, and when not

Data-oriented layout (SoA + contiguous archetype chunks) + fully Job-ified + Burst, supporting tens of thousands of active entities and up (bullet hell, RTS armies, crowd simulation). Don't use it for its own sake. Entity count is an indicator, not a threshold: also weigh computational complexity per entity, update frequency, data locality, parallelization potential and the architectural/retrofit cost:

**Worth it:**

- Tens of thousands of homogeneous entities, regular logic, and a team willing to accept a brand-new programming model.
- Unity's own reasons to build a project's foundation on entities (DOTS e-book): ambitious-scale simulation, ambitious-scale environments (many static elements, streaming), netcode with client-side prediction (of Unity's two netcode packages only Netcode for Entities offers it in full; see [networking](../networking/latency-prediction.md)), Unity Physics (deterministic), or the team prefers the ECS way of writing code.

**Usually not needed:** hundreds to a thousand entities. The [hybrid mode](#hybrid-mode-gameobjects-plus-burst-jobs) (Manager + Job + Burst) is usually enough and costs far less to adopt.

**Not worth it:**

- Ordinary gameplay / UI / flow logic.
- A GPU-bound game: DOTS only reduces CPU time; it won't fix the frame ([CPU vs GPU bound](../measurement/cpu-vs-gpu-bound.md)). Freed CPU headroom still helps lower-end targets.

There is no rule of thumb between a thousand and tens of thousands of entities: weigh the points above.

Retrofit cost: Burst jobs with Collections and Mathematics need no entities and retrofit cheaply into a GameObject codebase; retrofitting GameObject code to Entities is usually an invasive rewrite, so decide on entities early. Loading is part of the decision: Entities has its own content management (weak references, content archives), separate from Addressables.

### Hybrid mode: GameObjects plus Burst jobs

**Hybrid mode (the most common frontier practice)**: a GameObject presentation layer plus an ECS/Job computation layer — logic data lives in NativeArrays processed by Burst Jobs, and each frame writes back a small number of Transforms and animation parameters. Pair the rendering with Entities Graphics or BatchRendererGroup (see GPU Resident Drawer in [DrawCalls and batching](../rendering-engine/drawcalls-batching.md) — the same underlying system). How to write the jobs: [heavy calculations](burst-jobs.md).

### Which ECS library

**The pick: Unity Entities with a plain Burst `IJobEntity`.** [Arch](https://github.com/genaray/Arch), a managed ECS, only where Burst or source generators are not an option (it needs neither), or where one-by-one structural changes dominate and cannot be batched ([comparison](ecs-ecosystem.md#entities-or-arch)).

## Systems and jobs

- **[DEFAULT] Systems are `partial struct : ISystem` with `[BurstCompile]` on `OnUpdate` (no effect on a `SystemBase`).** Use `SystemAPI.Query<RefRW<T>, RefRO<U>>()` for simple main-thread loops.
- **[DEFAULT] Heavy per-entity work goes into an `IJobEntity` (or `IJobChunk` for chunk-level control) scheduled with `ScheduleParallel()`**; systems manage job dependencies and completion between each other.
- **Few chunks**: Parallelism stops at the number of matching chunks (one per work item): for heavy work on fewer chunks than hardware threads, gather into an `IJobParallelFor` (batch 1). For heavy work on 3 chunks (12 hardware threads) that was more than 3x faster, but light work (about 50 ns per entity) ran 2.45-2.75x slower, and at 36 chunks heavy work gained only 8-18% ([numbers](../../numbers/ecs.md#work-on-few-chunks)).
- **[HARD RULE] Declare access precisely**: `in` (or `RefRO`) for components a job only reads, `ref` (or `RefRW`) only for those it writes.
- **Keep the job plain**: `[EntityIndexInQuery]` together with a per-entity `if` took up to 2x as long on IL2CPP.
- **1,000,000 entities**: schedule in parallel. On one thread `IJobEntity.Run` was slower than a managed loop over whole chunk spans in another ECS library, Barrage 0.0.3 ([numbers](../../numbers/ecs.md#entities-arch-and-a-hand-written-job)).
- **Fixed data without structural changes, on the hottest path**: a hand-written Burst `IJobParallelFor` over `NativeArray`s took 12-23% less time than `IJobEntity.ScheduleParallel` (light work, 10,000 to 1,000,000 entities; [numbers](../../numbers/ecs.md#entities-arch-and-a-hand-written-job)).

## GameObjects next to entities

- **[DEFAULT] GameObjects for presentation only** (animation, sound, UI): fine while the heavy work runs in entities and Burst jobs; the per-frame cost of syncing them with entities grows with their count, so profile it.
- **[HARD RULE] Access entities from systems, not from GameObject code**: GameObject updates bypass the ECS job safety checks. To touch GameObjects, use a non-Burst system.
- **[DEFAULT] Reference managed objects through `UnityObjectRef` fields**, not managed components (managed `IComponentData` and managed shared components are compile errors, baking included). `UnityObjectRef<T>.Value` looks the object up on every read, first in a managed table, then through `Resources.EntityIdToObject` on a miss, and Burst cannot compile it: read it on the main thread outside inner loops, once per system update into a local. One read cost about 20-30 ns against less than 1 ns for a cached reference, with no GC allocation (a GameObject created at run time; baked and scene-loaded references not measured; [numbers](../../numbers/ecs.md#unityobjectref-reads)).

## Structural changes

- **Structural changes** (creating or destroying entities, adding or removing components, setting a shared component value) run only on the main thread, and each one is a sync point: it waits for all jobs scheduled so far. Let the systems that make them run directly after each other: they then share one sync point, unless the first one also schedules jobs. From a job, record them in an `EntityCommandBuffer`.
- Entities with the same set of component types share an **archetype**; an archetype stores them in **16 KiB chunks of up to 128 entities**, one tightly packed array per component type. An entity of 127 bytes or less (the 8-byte `Entity` and component padding included) gets the full 128; above that, capacity falls roughly in inverse proportion to entity size.
- **Adding or removing a component moves the entity to another archetype**: its components are copied into a chunk there, and the last entity of the old chunk is moved into the gap. Destroying an entity does the same swap.
- **[DEFAULT] Avoid adding/removing components on many entities every frame**: each change is a copy between chunks, except a tag (or shared value) changed on a whole query through the `EntityQuery` overloads, which relabels chunks in place. On 1,000,000 entities adding a tag this way was more than 6x faster than adding a 4-byte component by query; per-entity calls or `EntityCommandBuffer` commands cost 0.3-0.5 µs each ([numbers](../../numbers/ecs.md#structural-changes)).
- A stable set of archetypes also keeps query matching cached and fast.
- **State that flips often** (stunned, burning, visible): an enableable component (`IEnableableComponent`), whose toggle flips a bit and is no structural change, or a plain value field that the job tests. At 100,000 entities the value field was cheaper still where 10-50% of them flip per frame and one job reads the field; where only about 1% flip per frame, set the bits with `ComponentLookup.SetComponentEnabled` on only the flipped entities. A disabled component still costs its full size in every entity ([which one](ecs-chunks.md#state-that-turns-on-and-off-enableable-component-tag-or-value-field)).

## Spawning, destroying, command buffers

- **Outside parallel jobs use `EntityManager` array calls, not a command buffer** (one exception: several systems that each record a few changes, below). Not inside a `foreach` over `SystemAPI.Query`: structural changes throw there. Collect the entities in a `NativeList<Entity>` and make one array call after the loop.
- **What each route costs**: 100,000 clones of one prefab, each with two own values and one added tag, on the main thread ([numbers](../../numbers/ecs.md#spawning-and-destroying)):

| Route | Time |
|---|---|
| instantiate one, add the tag to it, `Instantiate(first, rest)`, Burst job writing values per chunk run | 1x |
| `EntityManager.Instantiate(prefab, array)`, `AddComponent(array)`, Burst job writing through `ComponentLookup` | 2.3-2.4x |
| command buffer with the array overloads, `SetComponent` per entity | 3.3x |
| command buffer, every command per entity | 15-16x |

- **Fastest route**: clones made from an entity that already has the extra components need no second structural change, and writing chunk arrays replaces a lookup per entity. The clones of one call were consecutive in their chunks, but that is not a documented contract: check each entity while writing and fall back to `ComponentLookup`.
- **Destroying scattered entities**: `DestroyEntity(array)` batches only neighbours in one chunk. From about 10,000 entities sort the array by chunk and index in a Burst job first: for 100,000 random ones that was more than 1.5x faster, sort included; at 1,000 it made no clear difference. Not timed: `DestroyEntity(EntityQuery)`, prefabs with a `LinkedEntityGroup`.
- **Several systems that each record a few changes** (4 or 8 systems, 16 changes each): take the buffer from `EndSimulationEntityCommandBufferSystem.Singleton` instead of completing the job and playing back per system: 1.3-1.5x faster. No gain with one system, mostly noise at 1,024 changes. Not where a later system of the same frame needs the change.
- **EntityCommandBuffer** is for recording from parallel jobs. Playback is Burst-compiled but single-threaded on the main thread: record with the batch overloads and give each job its own buffer. A buffer plays back once (`PlaybackPolicy` is obsolete as an error): record repeated commands again.
- **No pools**: Entities don't need pooling when created and destroyed in batches: create from the final archetype (or a prefab) in one call and use the `ComponentTypeSet` and `EntityQuery` overloads ([pools are for GameObjects](spawning.md#pool-instantiate-or-load)). Adding components one at a time creates intermediate archetypes that stay for the run.

## Events between systems

One system writes events that another reads in the same frame. Measured with 20-byte events on IL2CPP and CoreCLR ([numbers](../../numbers/ecs.md#events)).

- **Main thread up to about 1,000 events, or one job per side at any count**: a `DynamicBuffer` on a singleton entity (needs no `Dispose`) or a `NativeList` in a singleton component, equal within noise. The writer clears it before it writes.
- **About 100,000 events on the main thread or from parallel jobs**: a `NativeStream` from `WorldUpdateAllocator`, one index per batch: from parallel jobs 12x faster than `NativeList.ParallelWriter.AddNoResize` per event, which fights over one counter. At 10 events the stream takes 1.7x as long as the list.
- **Few tiny events in jobs**: at 1,000, one single job beats parallel writing; at 10, stay on the main thread, which took less than a thirtieth of the time of two scheduled jobs.
- **Many event types**: one system that clears them all, not one system per type.
- **Never one entity per event**: 5-53x the time of the fastest form.

Not measured: 1,000 to 100,000 events (no exact switch point) and heavier work per event, which shrinks the gaps. What parallel writes may touch: [data and safety in jobs](burst-jobs.md#data-and-safety).

## Data shapes and allocators

- Not everything fits entities: a tree goes into a `BlobAsset` referenced from an entity ([behavior tree as data](behavior-trees.md#a-tree-as-data)), an array or list into a `DynamicBuffer<T>` component, a managed object into a `UnityObjectRef` field. Never one entity per mesh vertex or similar fine-grained element: keep such data in packed arrays.
- **Shared components** only for few distinct values processed one group at a time: entities with different shared values never share a chunk ([component kinds](ecs-chunks.md#shared-components)).
- Per-frame scratch: `Allocator.Temp` or `WorldUpdateAllocator` (freed for you); whole-game data: `Allocator.Persistent` with explicit `Dispose`. Native collections in general: [containers](jobs-containers.md).

## Baking and subscenes

- Entities live in **subscenes**; **bakers** convert authoring GameObjects into entities at edit time, and the baked entities are what load at runtime.
- **Bakers cannot add managed components** (a compile error): reference objects through `UnityObjectRef` ([above](#gameobjects-next-to-entities)).
- **[DEFAULT] Precompute in bakers** (derived values, procedural data) so the runtime never pays for it.
- **[DEFAULT] `GetEntity(TransformUsageFlags.None)` when the entity needs no transform**: the baker then adds no transform components.
- **[DEFAULT] Load and unload large environments by subscene streaming**: entities serialize and deserialize far more cheaply than GameObjects.
- **Archetype budget**: a world that reaches it cannot create more archetypes (an error, not a slowdown), and bakers that add components one at a time can reach it: [budgets](ecs-chunks.md#archetype-and-query-budgets).

## Open only if

- you choose between a tag, an enableable component and a value field, use shared components, change filters or `ComponentLookup` on many entities, or test chunks for visibility: [component and chunk design](ecs-chunks.md)
- you compare Entities with Arch, or need animation, UI, rendering, physics or netcode for entities: [ECS ecosystem](ecs-ecosystem.md)
- you read collision events of Unity Physics (`ICollisionEventsJob`): [collision events](physics-contacts.md#unity-physics-entities-collision-events)
