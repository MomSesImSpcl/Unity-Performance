# Choosing an ECS library

Open when a project wants entities and has not picked a library, or asks whether a managed ECS would be faster. Whether ECS fits at all: [ECS / DOTS](ecs-dots.md). Rules for Entities code: [ECS systems and data](ecs-systems.md).

**The pick: Unity Entities with a plain Burst `IJobEntity`.** One step of `Pos += Vel * dt` on two `float3` components, scheduled in parallel and completed (Entities 6.7.0, Arch 3.2.0; Windows x64 release players, 6000.7.1f1, i7-5930K, 12 hardware threads), IL2CPP / CoreCLR:

| Variant | 10,000 entities | 100,000 | 1,000,000 |
|---|---|---|---|
| hand Burst `IJobParallelFor` over arrays | 7.0 / 6.7 µs | 29.5 / 33.8 µs | 0.81 / 0.85 ms |
| Entities `IJobEntity.ScheduleParallel` | 8.9 / 8.6 µs | 34.7 / 38.2 µs | 1.00 / 1.00 ms |
| Arch `InlineParallelQuery` | 10.6 / 11.5 µs | 43.3 / 42.1 µs | 0.90 / 0.91 ms |

Entities leads at 10,000 entities on both backends and at 100,000 on IL2CPP; the other three pairs are within noise.

- **Fixed data without structural changes, on the hottest path**: the hand-written job over `NativeArray`s takes 12-23% less time than Entities.
- **Keep the job plain**: `[EntityIndexInQuery]` together with a per-entity `if` took up to 2x as long on IL2CPP (68.1 against 34.7 µs at 100,000).
- **One thread at 1,000,000 entities**: a managed loop over whole chunk spans led (Barrage 0.0.3: 2.6-2.7 ms against 4.0-4.1 ms for `IJobEntity.Run`): schedule in parallel at that size.
- **Structural changes** (per entity, at 10,000): Entities is fastest for batches (create 7.0-9.0 ns, add a tag by query 1.6 ns); one-by-one add, remove and destroy are 1.4-2x faster in Arch on IL2CPP and 5.8-7.6x on CoreCLR. In Entities change whole queries or toggle [enableable components](ecs-chunk-design.md).
- **[Arch](https://github.com/genaray/Arch) (Apache-2.0) instead** only where Burst or source generators are not an option (it needs neither), or where one-by-one structural changes dominate and cannot be batched. Its component storage is managed arrays on the GC heap.
- **Arch.Unity's Burst chunk jobs do not close the gap**: 0.2.0 fails the Burst build on 6.7 (BC1045) without a patch, and scheduling costs 1.2-3.8 µs per chunk on IL2CPP, 0.5-1.0 µs on CoreCLR.

Not measured: heavier work per entity, more components, Arm, consoles.
