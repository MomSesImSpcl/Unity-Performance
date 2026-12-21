## GC measurement traps

Other traps: [common measurement traps](measurement-traps.md), [more measurement traps](measurement-traps-more.md).

| Trap | Symptom | Avoidance |
|------|------|------|
| GC measured in the Editor | Editor scripts run in Mono's "Unity Child Domain", where every object that holds a reference is scanned conservatively, word by word: a `long` field holding an address kept 64 of 64 dead arrays alive in the Editor and 0 of 64 in a Mono player, and marking 100,000 live 61-word objects took 13-19 ms per `GC.Collect` in a child domain against 4.6-5.9 ms in the root domain (Mono player runtime) | Measure GC retention and mark time in a player (a Development Build for the Profiler): Mono players run in the root domain with precise bitmaps, and IL2CPP always uses its descriptors |
| Heap counters as allocation measurements | `GC.GetTotalMemory(false)`, `Profiler.GetMonoUsedSizeLong` and used-heap counters move in whole 4 KB blocks and miss allocations that refill slots freed by a collection (Mono and IL2CPP) | Count allocations with the Profiler's `GC.Alloc` samples or the development player's "GC Allocated In Frame" counter; read the used heap only for trends and leaks, at the same point after a full collection |
| Counting collections under Incremental GC | `MONO_LOG_MASK=gc` logs only stop-the-world collections (2 lines for 24,449 collections on the hosted Mono player runtime, x64), while `GC.CollectionCount` counts every incremental cycle | Time incremental work with the Profiler's GC markers or frame timing; never compare `GC.CollectionCount` between incremental and non-incremental runs |
