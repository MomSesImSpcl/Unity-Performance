## ECS baking and subscenes (Entities 6.6)

Open when writing bakers or loading entity data. Systems and data: [ECS systems and data](ecs-systems.md).

- Entities live in **subscenes**; **bakers** convert authoring GameObjects into entities at edit time, and the baked entities are what load at runtime.
- **[DEFAULT] Precompute in bakers** (derived values, procedural data) so the runtime never pays for it.
- **[DEFAULT] `GetEntity(TransformUsageFlags.None)` when the entity needs no transform**: the baker then adds no transform components.
- **[DEFAULT] Load and unload large environments by subscene streaming**: entities serialize and deserialize far more cheaply than GameObjects.
