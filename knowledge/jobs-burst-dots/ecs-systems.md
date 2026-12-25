## ECS systems and data (Entities 6.6)

Open when writing Entities code. Adoption and hybrid mode: [ECS / DOTS](ecs-dots.md).

### Structural changes

- Entities with the same set of component types share an **archetype**; an archetype stores them in **16 KiB chunks of up to 128 entities**, one tightly packed array per component type. An entity of 127 bytes or less (the 8-byte `Entity` and component padding included) gets the full 128; above that, capacity falls roughly in inverse proportion to entity size.
- **Adding or removing a component moves the entity to another archetype**: its components are copied into a chunk there, and the last entity of the old chunk is moved into the gap. Destroying an entity does the same swap.
- **[DEFAULT] Avoid adding/removing components on many entities every frame**: each change is a copy between chunks, except a tag (or shared value) changed on a whole query through the `EntityQuery` overloads, which relabels chunks in place. Adding a tag to 1,000,000 entities by query took 1.19-1.31 ms against 8.08-8.57 ms for a 4-byte component, and per-entity calls or ECB commands cost 0.32-0.47 µs each (Windows x64 Mono and IL2CPP Master players, 6000.6.11f1, Entities 6.6.0, Burst 2.0.0, i7-5930K; the Entities docs give lower figures in the same order, with one query figure of 3.5 ms).
- A stable set of archetypes also keeps query matching cached and fast.
- Enableable and shared components, change filters, lookups: [ECS chunk design](ecs-chunk-design.md). Spawning, command buffers: [bulk changes](ecs-bulk-changes.md).

### Systems and jobs

- **[DEFAULT] Systems are `partial struct : ISystem` with `[BurstCompile]` on `OnUpdate` (no effect on a `SystemBase`).** Use `SystemAPI.Query<RefRW<T>, RefRO<U>>()` for simple main-thread loops.
- **[DEFAULT] Heavy per-entity work goes into an `IJobEntity` (or `IJobChunk` for chunk-level control) scheduled with `ScheduleParallel()`**; systems manage job dependencies and completion between each other. Parallelism stops at the number of matching chunks (one per work item): for heavy work on fewer chunks than hardware threads, gather into an `IJobParallelFor` (batch 1). On 3 chunks that took 0.95-0.97 ms against 3.20-3.58 ms on 3 threads, but light work (about 50 ns per entity) ran 2.45-2.75x slower, and at 36 chunks heavy work gained only 8-18% (Windows x64 Mono and IL2CPP Master players, 6000.6.11f1, Entities 6.6.0, Burst 2.0.0, 12 hardware threads, i7-5930K).
- **[HARD RULE] Declare access precisely**: `in` (or `RefRO`) for components a job only reads, `ref` (or `RefRW`) only for those it writes.

### Baking and subscenes

- Bakers, `TransformUsageFlags` and subscene streaming: [ECS baking and subscenes](ecs-baking.md).

### Allocators and data shapes

- Per-frame scratch: `Allocator.Temp` or `WorldUpdateAllocator` (freed for you); whole-game data: `Allocator.Persistent` with explicit `Dispose`. Native collections in general: [C# Job System](../coding/jobs-containers.md).
- Not everything fits entities: a tree goes into a `BlobAsset` referenced from an entity, an array or list into a `DynamicBuffer<T>` component, a managed object into a `UnityObjectRef` field. Never one entity per mesh vertex or similar fine-grained element: keep such data in packed arrays.
- Entities don't need pooling when created and destroyed in batches: create from the final archetype (or a prefab) in one call and use the `ComponentTypeSet` and `EntityQuery` overloads ([pool family](../zero-gc/pool-family.md)). Adding components one at a time creates intermediate archetypes that stay for the run.
