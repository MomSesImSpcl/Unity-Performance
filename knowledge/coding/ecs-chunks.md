# ECS components and chunks: enableable components, tags, shared components, change filters, `ComponentLookup`, archetype budgets

For choosing component kinds and for access to many entities (Entities 6.7). Read [Entities](ecs.md) first.

## State that turns on and off: enableable component, tag or value field

**Enableable components** (`IEnableableComponent`): a toggle flips a bit, not a structural change; the Entities docs recommend them over add/remove for state that flips often or unpredictably. Which form is cheapest depends on the entity count and on how many entities flip per frame (half of them on; per frame one step that sets the state and one Burst job over the entities that are on; [numbers](../../numbers/ecs.md#enableable-components)):

- **100,000 entities, 10-50% flip per frame**: a value field read by one job was cheapest, then `EnabledRefRW` over every entity; a tag was slowest.
- **100,000 entities, about 1% flip**: setting the bits with `ComponentLookup.SetComponentEnabled` on only the flipped entities was cheapest; a tag was competitive only for flips contiguous in chunk order.
- **10,000 entities**: every mode stayed under 0.1 ms per frame, except tags at 10-50% flips (up to 0.45 ms) and `ComponentLookup` at 50% flips (0.15 ms).
- Chunks where the component is enabled, or disabled, for every entity take fast paths; mixed chunks pay a per-entity bit walk. A disabled component still costs its full size in every entity. Each tag that can be present or absent independently doubles the archetypes an entity can occupy.

## Shared components

**Shared components fragment chunks**: entities with different shared values never share a chunk, so shared components pay off only for few distinct values processed one group at a time. Every distinct archetype costs at least one 16 KiB chunk.

## `Entity` fields and chunk capacity

**`Entity` fields add padding**: `Entity` is one packed `ulong` (8 bytes, 8-byte aligned; `Index` and `Version` are mask-and-shift properties), so a component `{ Entity e; int x; }` takes 16 bytes in chunk (4 of them padding), and an odd number of 4-byte fields beside an `Entity` always leaves a 4-byte hole: keep 4-byte fields together. Capacity stays 128 per chunk until an entity passes 127 bytes ([chunks](ecs.md#structural-changes)).

## Change filters

**Change filters** work per chunk: a chunk passes when any read-write access touched one of the listed types (at most two; either one is enough) since the system last ran, whether or not a value changed.

## Random access: `ComponentLookup`

**`ComponentLookup` random access** is a chain of dependent loads, so cache misses serialize; its cost grows with lookups per frame and with how scattered the targets are. In a 1,000,000-entity world, hundreds of Burst reads of scattered targets per frame cost microseconds, 10,000 cost 0.4-0.9 ms and 100,000 cost 5.7-7.2 ms on one thread. Targets in chunk order made lookups 5-11x cheaper, so sort many targets by chunk. From managed code a lookup cost 14-19 ns on IL2CPP and 45-52 ns on Mono in chunk order, and 45-300 ns scattered ([numbers](../../numbers/ecs.md#componentlookup)).

## Cull chunks before entities

With the bounds of its entities in a chunk component, testing the chunk first cut a Burst frustum job 2.6-3.0x where chunks were spatially tight (1,000,000 static AABBs, one thread) and cost about 10% more where entities were scattered over chunks (keeping bounds and order current not included; [numbers](../../numbers/ecs.md#chunk-culling)).

## Archetype and query budgets

**Archetype and query budgets**: each world caps archetype data and entity-query data, 16 MB each by default; a world that reaches one cannot create more archetypes or queries (an error, not a slowdown), and bakers that add components one at a time during subscene import can reach it. Watch use in the Entities Memory Profiler module; raise the budgets under Memory Settings > Entities Allocators (Editor and Players tabs, per platform) or with `memorysetup-entities-archetype-allocator-budget` and `memorysetup-entities-query-allocator-budget`.
