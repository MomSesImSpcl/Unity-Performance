## §5 OOM: Bugly's memory monitoring system — "OOM isn't only the heap"

Bugly Professional breaks memory problems out under **progressive monitoring** (capturing and reporting the scene *before* a resource is exhausted, rather than waiting for the crash when the data is gone):

| Monitoring dimension | How exhaustion shows up | Common root causes in Unity mobile games |
|---------|---------|------------------|
| Java / managed memory | An OOM crash | Assets kept resident and never released (the [UPA memory split: Unity and GFX Reserved](upa-unity-gfx-reserved.md) case), managed leaks |
| **FD (file descriptor) count** | Reports OOM while the heap isn't full; thread creation fails | Uncapped download concurrency, leaked AssetBundle/file handles, unclosed sockets |
| **Thread count** | `pthread_create failed`-style OOM | SDKs and in-house modules spawning thread pools freely; the fix is a converged global thread pool |
| **Virtual memory** | A 32-bit process exhausting its ~3 GB limit (mmap failures) | Large AssetBundle mappings, graphics driver usage; a 64-bit build is the prerequisite for a real fix |
| Native memory | High PSS that the Unity Profiler can't see | Plugin or driver allocation; capture PSS/VSS/VRAM at the crash site as corroboration |

**Remediation essentials**: (1) classify the OOM report by type first (heap / FD / threads / virtual memory) — don't investigate every one as a memory leak; (2) FD and thread counts are **hard numeric limits** (Android commonly caps FDs at 1024, and thread count is bounded by virtual memory) — stress-test both curves before launch; (3) managed-side leaks go back to the two-snapshot method in [memory leak localization](../measurement/memory-leak-snapshots.md), asset-side ones to the [UPA memory split: Unity and GFX Reserved](upa-unity-gfx-reserved.md) checklist; (4) self-rescue when nearing exhaustion: respond to `Application.lowMemory` by releasing cache pools and reducing quality ([field remediation loop](field-remediation-loop.md)).
