# Numbers: Entities (ECS)

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Windows x64 release players, i7-5930K (12 hardware threads); Entities 6.7.0 on Unity 6000.7.1f1 or Entities 6.6.0 on 6000.6.11f1.

## Entities, Arch and a hand-written job

Rule: [Entities or Arch](../knowledge/coding/ecs-ecosystem.md#entities-or-arch).

One step of `Pos += Vel * dt` on two `float3` components, scheduled in parallel and completed (Entities 6.7.0, Arch 3.2.0; Windows x64 release players, 6000.7.1f1, i7-5930K, 12 hardware threads), IL2CPP / CoreCLR:

| Variant | 10,000 entities | 100,000 | 1,000,000 |
|---|---|---|---|
| hand Burst `IJobParallelFor` over arrays | 7.0 / 6.7 µs | 29.5 / 33.8 µs | 0.81 / 0.85 ms |
| Entities `IJobEntity.ScheduleParallel` | 8.9 / 8.6 µs | 34.7 / 38.2 µs | 1.00 / 1.00 ms |
| Arch `InlineParallelQuery` | 10.6 / 11.5 µs | 43.3 / 42.1 µs | 0.90 / 0.91 ms |

Entities leads at 10,000 entities on both backends and at 100,000 on IL2CPP; the other three pairs are within noise.

- **Keep the job plain**: `[EntityIndexInQuery]` together with a per-entity `if` took up to 2x as long on IL2CPP (68.1 against 34.7 µs at 100,000).
- **One thread at 1,000,000 entities**: a managed loop over whole chunk spans led (Barrage 0.0.3: 2.6-2.7 ms against 4.0-4.1 ms for `IJobEntity.Run`): schedule in parallel at that size.
- **Structural changes** (per entity, at 10,000): Entities is fastest for batches (create 7.0-9.0 ns, add a tag by query 1.6 ns); one-by-one add, remove and destroy are 1.4-2x faster in Arch on IL2CPP and 5.8-7.6x on CoreCLR.

## Work on few chunks

Rule: [systems and jobs](../knowledge/coding/ecs.md#systems-and-jobs). Work gathered into an `IJobParallelFor` (batch 1) against an `IJobEntity`.

- On 3 chunks that took 0.95-0.97 ms against 3.20-3.58 ms on 3 threads, but light work (about 50 ns per entity) ran 2.45-2.75x slower, and at 36 chunks heavy work gained only 8-18% (Windows x64 Mono and IL2CPP Master players, 6000.6.11f1, Entities 6.6.0, Burst 2.0.0, 12 hardware threads, i7-5930K).

## `UnityObjectRef` reads

Rule: [GameObjects next to entities](../knowledge/coding/ecs.md#gameobjects-next-to-entities).

- One read of a GameObject created at run time cost 19.0-20.1 ns on Mono and 29.0-29.4 ns on IL2CPP Master, against 0.28-0.56 ns for a cached reference, with no GC allocation (Windows x64 players, 6000.6.11f1, Entities 6.6.0, i7-5930K; baked and scene-loaded references not measured).

## Structural changes

Rule: [structural changes](../knowledge/coding/ecs.md#structural-changes).

- Adding a tag to 1,000,000 entities by query took 1.19-1.31 ms against 8.08-8.57 ms for a 4-byte component, and per-entity calls or ECB commands cost 0.32-0.47 µs each (Windows x64 Mono and IL2CPP Master players, 6000.6.11f1, Entities 6.6.0, Burst 2.0.0, i7-5930K; the Entities docs give lower figures in the same order, with one query figure of 3.5 ms).

## Spawning and destroying

Rule: [spawning and destroying](../knowledge/coding/ecs.md#spawning-destroying-command-buffers).

Figures: Windows x64 IL2CPP Master / CoreCLR release players, 6000.7.1f1, Entities 6.7.0, i7-5930K, one prefab, main thread, recording and playback included. 100,000 clones, each with two own values and one added tag (IL2CPP / CoreCLR):

| Route | ms |
|---|---|
| instantiate one, add the tag to it, `Instantiate(first, rest)`, Burst job writing values per chunk run | 4.7 / 5.1 |
| `EntityManager.Instantiate(prefab, array)`, `AddComponent(array)`, Burst job writing through `ComponentLookup` | 10.7 / 12.3 |
| command buffer with the array overloads, `SetComponent` per entity | 15.3 / 16.8 |
| command buffer, every command per entity | 76 / 78 |

- Destroying scattered entities: From about 10,000 entities sort the array by chunk and index in a Burst job first: 100,000 random ones took 36 / 38 ms, sort included, against 56 / 63 ms unsorted; at 1,000 it made no clear difference.

## Events

Rule: [events between systems](../knowledge/coding/ecs.md#events-between-systems).

- Measured with 20-byte events in Windows x64 IL2CPP Master and CoreCLR release players, 6000.7.1f1, i7-5930K; both backends rank alike.
- **About 100,000 events on the main thread or from parallel jobs**: a `NativeStream` from `WorldUpdateAllocator`, one index per batch: 259 / 246 µs from parallel jobs, 12x faster than `NativeList.ParallelWriter.AddNoResize` per event, which fights over one counter.
- **Few tiny events in jobs**: at 1,000, one single job beats parallel writing; at 10, stay on the main thread (0.15 against 5-6 µs for scheduling two jobs).

## Enableable components

Rule: [enableable component, tag or value field](../knowledge/coding/ecs-chunks.md#state-that-turns-on-and-off-enableable-component-tag-or-value-field).

- Measured per frame at 100,000 entities (half on, a set step plus a Burst job over the on entities; Windows x64 Mono and IL2CPP Master players, 6000.6.11f1, Entities 6.6.0, Burst 2.0.0, i7-5930K): at 10-50% flips `EnabledRefRW` over every entity (0.23-0.60 ms) beat a tag (0.55-4.92 ms), but a value field read by one job was cheaper still (0.19-0.42 ms); at about 1% flips setting the bits with `ComponentLookup.SetComponentEnabled` on only the flipped entities was cheapest (0.10-0.18 ms), and a tag was competitive only for flips contiguous in chunk order (0.18-0.27 ms; 0.58-0.81 ms scattered).
- At 10,000 entities every mode stayed at or under 0.07 ms per frame, except tags at 1% scattered flips (0.087 ms) and at 10-50% flips (0.09-0.45 ms) and lookups at 50% (0.14-0.15 ms).

## `ComponentLookup`

Rule: [random access](../knowledge/coding/ecs-chunks.md#random-access-componentlookup).

- In a 1,000,000-entity world one Burst read of a scattered target cost 35-124 ns (warm to cold): hundreds per frame cost microseconds, 10,000 cost 0.39-0.89 ms and 100,000 cost 5.67-7.15 ms on one thread.
- Targets in chunk order made lookups 5-11x cheaper (6.4-13.6 ns), so sort many targets by chunk; from managed code a lookup cost 14-19 ns (IL2CPP Master) and 45-52 ns (Mono) in chunk order and 45-300 ns scattered (Windows x64 players, 6000.6.11f1, Entities 6.6.0, Burst 2.0.0, i7-5930K; read-only, one archetype, one thread).

## Chunk culling

Rule: [cull chunks before entities](../knowledge/coding/ecs-chunks.md#cull-chunks-before-entities).

- **Cull chunks before entities**: with the bounds of its entities in a chunk component, testing the chunk first cut a Burst frustum job 2.6-3.0x where chunks were spatially tight (1,000,000 static AABBs, one thread: 14.2 to 4.7 ms) and cost about 10% more where entities were scattered over chunks (6000.7.1f1, i7-5930K; keeping bounds and order current not included).
