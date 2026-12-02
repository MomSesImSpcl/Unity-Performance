## §4 The remediation loop (what to do once you have data)

**Definitions first**: pick either the device crash rate (affected devices / connected devices) or the occurrence crash rate and stick to it — never mix them. Common industry thresholds: a crash rate in the 0.1%–0.5% range, with premium titles targeting 0.1%; set a separate target for the C# exception rate.

**The top-N method** (a fixed action every version): aggregate and sort by stack — the top 10–20 usually cover 80% of affected devices. File a ticket for each, fix it, and verify it's gone in the next version. Fixes by category:

| Type | Signature | Direction of the fix |
|------|------|---------|
| Native crash | An .so stack, commonly a null or dangling pointer or a third-party SDK | Symbolicate down to the C# line → usually cross-thread access to a Unity API or wrong parameters into a native plugin; for plugin crashes, compare versions |
| Uncaught C# exception | Aggregated NullReference / IndexOutOfRange | Fix by stack; add defenses and the TryGet pattern on high-frequency paths (see [structure and data layout on hot paths](../memory-layout/hotpath-structure.md)) |
| **ANR** | The main thread unresponsive to input for >5 s (foreground service 20 s, broadcast 10 s) | Read the main-thread stack in the ANR trace: synchronous IO, lock waits, Binder calls, infinite loops. Keep only rendering and light logic on the main thread and move heavy work to Jobs or background threads ([Jobs, Burst and DOTS](../jobs-burst-dots/INDEX.md)) |
| **OOM** | Clustered on low-memory devices, with PSS at the crash site near the limit | Establish per-tier memory budgets (in PSS terms); on the asset side compress textures and unload ([assets and memory](../rendering-engine/assets-memory.md)); respond to `Application.lowMemory` by proactively releasing cache pools and reducing quality; on iOS watch Footprint |
| Production stutter reports | Aggregated stutter stacks (once SDK stutter monitoring is enabled) | Identify the scene from the stack → reproduce with PerfDog + a cloud device → attribute in the Profiler |

**Release guardrails**: no release until the beta crash rate passes; watch the new top entries for 24 h and 72 h after release (with alert thresholds); put three curves — crash rate, C# exception rate, and the BigJank baseline — on the release health dashboard. PerfSight (the production performance dashboard) adds FPS, stutter, memory, and temperature distributions by device model, letting you identify the worst-hit devices for dedicated work — which is where the justification for a low-end-device initiative comes from.
