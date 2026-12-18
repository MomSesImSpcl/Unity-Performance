## §7 Mopping up: spikes that remain after your own code is clean

- **Third-party SDK allocation**: once the Profiler pins it down, isolate it — reduce call frequency, cache results, move it to load time. Make "zero allocation on hot paths" an SDK admission criterion during selection.
- **Deliberate GC windows**: once allocation is pushed very low, call `GC.Collect()` deliberately on loading screens, results screens, and pauses to settle the account. For L3 scenarios set `GarbageCollector.GCMode = Disabled` entering combat and restore + collect on exit, with memory water-level monitoring as the fuse (exceeding the level force-restores GC).
- **Acceptance**: over an N-minute soak the `GC.CollectionCount(0)` delta is 0 (or occurs only in the expected windows); the memory curve stays flat with no upward drift. Under `GCMode.Disabled` no collection runs, so the count passes trivially: in the GC-off window only the flat memory curve is meaningful.
