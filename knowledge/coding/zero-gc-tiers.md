# Zero-garbage target for a system: tiers L1 to L3, acceptance, GC off during combat, monitoring in players

For a system or project that has to become free of garbage and stay so. How to write the code: [zero garbage](garbage.md). The tiers here are commitments; the rungs L0 to L5 of the [optimization ladder](optimization-ladder.md) are something else.

Zero GC is not a pile of tricks; it is an engineering commitment: which paths are promised allocation-free, how that is accepted, and how it is still zero six months from now. How you get there is yours to design. Unity 6.6 compiles C# 9: `Span`, `ref struct` and source generators are available; `params` collections (C# 13) and interceptors (C# 12 preview) are not.

## Which tier

Declare the tier before starting work. The following are non-negotiable acceptance criteria.

| Tier | Commitment | Applies to | Acceptance definition |
|------|------|------|---------|
| L1 Peak controlled | Allocation is concentrated in the loading phase; runtime peak stays within the device's memory budget | The floor for every project | Peak of PerfDog PSS (Android) or of the `System Used Memory` counter (every platform, read through `ProfilerRecorder`) passes; steps in the `GC Reserved Memory` curve appear only on loading frames |
| L2 Zero B/frame on hot paths | Combat, main loop, UI refresh, and network send/receive allocate 0 GC bytes within a frame | The target for the vast majority of games; standard | Profiler GC Alloc column stays at 0 B; CI allocation assertions all green |
| L3 Zero B throughout | No code path allocates after the loading screen; GC can be turned off | Lockstep, competitive, VR — genres with zero tolerance for spikes | Over an N-minute soak, the delta in GC.CollectionCount is 0; memory stays flat during the GC-off window |

- L3 is the larger commitment: it requires third-party libraries and SDKs to be allocation-free too, which constrains your options. For most projects the right answer is L2 plus localized L3 (for example, the lockstep simulation frame).
- **Acceptance**: over an N-minute soak the `GC.CollectionCount(0)` delta is 0 (or occurs only in the expected windows); the memory curve stays flat with no upward drift. Under `GCMode.Disabled` no collection runs, so the count passes trivially: in the GC-off window only the flat memory curve is meaningful.

## Guards: keep it at zero

Zero GC without guardrails gets eaten away by everyday commits, so preventing regressions matters as much as getting to zero. Three lines of defense, from the inside out:

1. while the code is written: [analyzers](allocation-analyzers.md)
2. at commit time: [allocation checks in CI](allocation-checks.md)
3. in review: the [hot-path questions](review.md#hot-paths)

## Spikes that remain after your own code is clean

- **Third-party SDK allocation**: once the Profiler pins it down, isolate it — reduce call frequency, cache results, move it to load time. Make "zero allocation on hot paths" an SDK admission criterion during selection.
- **Deliberate GC windows**: once allocation is pushed very low, call `GC.Collect()` deliberately on loading screens, results screens, and pauses to settle the account. What each call does: [when to collect by hand](gc-strategy.md#when-to-collect-by-hand).
- For L3 scenarios set `GarbageCollector.GCMode = Disabled` (Mono and IL2CPP; in the CoreCLR player setting it throws `InvalidOperationException`: [what to use there](gc-modes.md#garbagecollectorgcmode)) entering combat and restore + collect on exit, with memory water-level monitoring as the fuse (exceeding the level force-restores GC). The GC-off window (L3) must come with a **memory water-level fuse**: exceeding the level force-restores GC and reports an event — better to drop one frame than to crash on OOM.

## Monitoring in players

- **Frame allocation sampling**: in Development builds, aggregate and report by scene the bytes of the `GC Allocated In Frame` counter (`ProfilerRecorder.LastValue`: previous frame, all threads) — this is how you close the loop on whether the zero-GC commitment holds on real player paths. Check `Valid` first: non-development players (betas built that way included) create the recorder without error, but it is not `Valid` and reads 0. `ProfilerRecorder("GC.Alloc")` gives nanoseconds and a call count, never bytes, and `GC.GetAllocatedBytesForCurrentThread` returns 0 on Unity.
- **Per-version comparison**: put three curves on the release health dashboard — the number of allocation assertions, the Profiler's top-20 allocation sites, and the peaks of the `GC Reserved Memory` and `GC Used Memory` counters (both readable through `ProfilerRecorder` in release players). Zero GC is a continuous state, not a milestone.
