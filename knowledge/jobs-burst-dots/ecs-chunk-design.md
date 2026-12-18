## ECS chunk design and access costs (Entities 6.6)

Open when choosing component kinds or entity state in Entities code. Basics: [ECS systems and data](ecs-systems.md).

- **Enableable components** (`IEnableableComponent`): a toggle flips a bit, not a structural change; the Entities docs recommend them over add/remove for state that flips often or unpredictably. Chunks where the component is enabled, or disabled, for every entity take fast paths; mixed chunks pay a per-entity bit walk. A disabled component still costs its full size in every entity. Each tag that can be present or absent independently doubles the archetypes an entity can occupy.
- **Shared components fragment chunks**: entities with different shared values never share a chunk, so shared components pay off only for few distinct values processed one group at a time. Every distinct archetype costs at least one 16 KiB chunk.
- **Change filters** work per chunk: a chunk passes when any read-write access touched one of the listed types (at most two; either one is enough) since the system last ran, whether or not a value changed.
- **`ComponentLookup` random access** is a chain of dependent loads, so cache misses serialize; its cost grows with lookups per frame and with how scattered the targets are.
- **EntityCommandBuffer playback** is Burst-compiled but single-threaded on the main thread: record with the batch overloads and give each job its own buffer.
