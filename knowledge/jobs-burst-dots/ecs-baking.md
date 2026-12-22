## ECS baking and subscenes (Entities 6.7)

Open when writing bakers or loading entity data. Systems and data: [ECS systems and data](ecs-systems.md).

- Entities live in **subscenes**; **bakers** convert authoring GameObjects into entities at edit time, and the baked entities are what load at runtime.
- Bakers cannot add managed components (a compile error): reference objects through `UnityObjectRef` ([ECS / DOTS](ecs-dots.md)).
- **Archetype and query budgets**: each world caps archetype data and entity-query data, 16 MB each by default; a world that reaches one cannot create more archetypes or queries (an error, not a slowdown), and bakers that add components one at a time during subscene import can reach it. Watch use in the Entities Memory Profiler module; raise the budgets under Memory Settings > Entities Allocators (Editor and Players tabs, per platform) or with `memorysetup-entities-archetype-allocator-budget` and `memorysetup-entities-query-allocator-budget`.
- **[DEFAULT] Precompute in bakers** (derived values, procedural data) so the runtime never pays for it.
- **[DEFAULT] `GetEntity(TransformUsageFlags.None)` when the entity needs no transform**: the baker then adds no transform components.
- **[DEFAULT] Load and unload large environments by subscene streaming**: entities serialize and deserialize far more cheaply than GameObjects.
