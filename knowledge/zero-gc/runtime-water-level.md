## §4 Runtime backstop: production water-level monitoring

- **Frame allocation sampling**: in Development and beta builds, aggregate and report the delta from `ProfilerRecorder("GC.Alloc")` or `GC.GetAllocatedBytesForCurrentThread` by scene — this is how you close the loop on whether the zero-GC commitment holds on real player paths (feeding into the live-ops system in [field remediation loop](../tencent-ecosystem/field-remediation-loop.md)).
- The GC-off window (L3) must come with a **memory water-level fuse**: exceeding the level force-restores GC and reports an event — better to drop one frame than to crash on OOM.
- **Per-version comparison**: put three curves on the release health dashboard — the number of allocation assertions, the Profiler's top-20 allocation sites, and the Mono peak. Zero GC is a continuous state, not a milestone.
