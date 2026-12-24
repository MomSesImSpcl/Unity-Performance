# ECS: spawning and destroying in bulk (Entities 6.7)

Open when code creates, destroys or changes many entities at once. Basics: [ECS systems and data](ecs-systems.md). Figures: Windows x64 IL2CPP Master / CoreCLR release players, 6000.7.1f1, Entities 6.7.0, i7-5930K, one prefab, main thread, recording and playback included.

- **Outside parallel jobs use `EntityManager` array calls, not a command buffer.** 100,000 clones, each with two own values and one added tag:

| Route | ms |
|---|---|
| instantiate one, add the tag to it, `Instantiate(first, rest)`, Burst job writing values per chunk run | 4.7 / 5.1 |
| `EntityManager.Instantiate(prefab, array)`, `AddComponent(array)`, Burst job writing through `ComponentLookup` | 10.7 / 12.3 |
| command buffer with the array overloads, `SetComponent` per entity | 15.3 / 16.8 |
| command buffer, every command per entity | 76 / 78 |

- **Fastest route**: clones made from an entity that already has the extra components need no second structural change, and writing chunk arrays replaces a lookup per entity. The clones of one call were consecutive in their chunks, but that is not a documented contract: check each entity while writing and fall back to `ComponentLookup`.
- **Destroying scattered entities**: `DestroyEntity(array)` batches only neighbours in one chunk. From about 10,000 entities sort the array by chunk and index in a Burst job first: 100,000 random ones took 36 / 38 ms, sort included, against 56 / 63 ms unsorted; at 1,000 it made no clear difference. Not timed: `DestroyEntity(EntityQuery)`, prefabs with a `LinkedEntityGroup`.
- **Several systems that each record a few changes** (4 or 8 systems, 16 changes each): take the buffer from `EndSimulationEntityCommandBufferSystem.Singleton` instead of completing the job and playing back per system: 1.3-1.5x faster. No gain with one system, mostly noise at 1,024 changes. Not where a later system of the same frame needs the change.
- **EntityCommandBuffer** is for recording from parallel jobs. Playback is Burst-compiled but single-threaded on the main thread: record with the batch overloads and give each job its own buffer. A buffer plays back once (`PlaybackPolicy` is obsolete as an error): record repeated commands again.
