# C# zero-GC engineering plans

Zero GC is not a pile of tricks; it is an engineering commitment: which paths are promised allocation-free, how that is accepted, and how it is still zero six months from now. This skill pins down three things — the target, the acceptance definition, and the guardrail requirement. How you get there is yours to design: the allocation-free techniques you know, the language features Unity 6.6 supports at C# 9 (Span, ref struct, source generators; `params` collections and interceptors need C# 13 and C# 12 preview, so they are unavailable), and the library ecosystem are all more complete and more current than any list here. Zero GC without guardrails gets eaten away by everyday commits, so preventing regressions matters as much as getting to zero.

## 1. Target tiers

Declare the commitment before you start. The following are non-negotiable acceptance criteria.

| Tier | Commitment | Applies to | Acceptance definition |
|------|------|------|---------|
| L1 Peak controlled | Allocation is concentrated in the loading phase; runtime peak stays within the device's memory budget | The floor for every project | Peak of PerfDog PSS (Android) or of the `System Used Memory` counter (every platform, read through `ProfilerRecorder`) passes; steps in the `GC Reserved Memory` curve appear only on loading frames |
| L2 Zero B/frame on hot paths | Combat, main loop, UI refresh, and network send/receive allocate 0 GC bytes within a frame | The target for the vast majority of games; standard | Profiler GC Alloc column stays at 0 B; CI allocation assertions all green |
| L3 Zero B throughout | No code path allocates after the loading screen; GC can be turned off | Lockstep, competitive, VR — genres with zero tolerance for spikes | Over an N-minute soak, the delta in GC.CollectionCount is 0; memory stays flat during the GC-off window |

Declare the tier before starting work. L3 is the larger commitment: it requires third-party libraries and SDKs to be allocation-free too, which constrains your options. For most projects the right answer is L2 plus localized L3 (for example, the lockstep simulation frame).
