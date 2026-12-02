## ECS systems and data (Entities 1.x)

Open when writing Entities code. Adoption and hybrid mode: [ECS / DOTS](ecs-dots.md).

### Structural changes

- Entities with the same set of component types share an **archetype**; an archetype stores them in **chunks of up to 128 entities**, one tightly packed array per component type.
- **Adding or removing a component moves the entity to another archetype**: its components are copied into a chunk there, and the last entity of the old chunk is moved into the gap. Destroying an entity does the same swap.
- **[DEFAULT] Avoid adding/removing components on many entities every frame**: each change is a copy between chunks.
- A stable set of archetypes also keeps query matching cached and fast.

### Systems and jobs

- **[DEFAULT] Systems are `partial struct : ISystem` with `[BurstCompile]` on `OnUpdate`.** Use `SystemAPI.Query<RefRW<T>, RefRO<U>>()` for simple main-thread loops.
- **[DEFAULT] Heavy per-entity work goes into an `IJobEntity` (or `IJobChunk` for chunk-level control) scheduled with `ScheduleParallel()`**; systems manage job dependencies and completion between each other.
- **[HARD RULE] Declare access precisely**: `in` (or `RefRO`) for components a job only reads, `ref` (or `RefRW`) only for those it writes.

### Baking and subscenes

- Entities live in **subscenes**; **bakers** convert authoring GameObjects into entities at edit time, and the baked entities are what load at runtime.
- **[DEFAULT] Precompute in bakers** (derived values, procedural data) so the runtime never pays for it.
- **[DEFAULT] `GetEntity(TransformUsageFlags.None)` when the entity needs no transform**: the baker then adds no transform components.
- **[DEFAULT] Load and unload large environments by subscene streaming**: entities serialize and deserialize far more cheaply than GameObjects.

### Allocators and data shapes

- Per-frame scratch: `Allocator.Temp` or `WorldUpdateAllocator` (freed for you); whole-game data: `Allocator.Persistent` with explicit `Dispose`. Native collections in general: [C# Job System](job-system.md).
- Not everything fits entities: a tree goes into a `BlobAsset` referenced from an entity, an array or list into a `DynamicBuffer<T>` component, a managed object into a `UnityObjectRef` field. Never one entity per mesh vertex or similar fine-grained element: keep such data in packed arrays.
- Entities don't need pooling: creating and destroying them is cheap ([pool family](../zero-gc/pool-family.md)).
