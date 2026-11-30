## Frame budget reference (by target device)

| Platform / target | Frame budget | Suggested for logic | For rendering |
|----------|--------|-------------|---------|
| Mobile 30 FPS | 33.3 ms | ~15 ms | ~15 ms (leave thermal headroom; plan against a real budget of ~22 ms total) |
| Mobile 60 FPS | 16.6 ms | ~7 ms | ~7 ms |
| PC/console 60 FPS | 16.6 ms | ~8 ms | ~8 ms |

On mobile, watch for **thermal throttling**: smooth at the start and dropping frames ten minutes in is usually heat-induced downclocking, not code suddenly getting slower. Use the Adaptive Performance package (Samsung GameSDK and others) to read thermal state and scale quality dynamically, or plan the whole stable budget at 70%.

## Acceptance definition

Every optimization commit must be able to answer:
- The **frame time before and after** the optimized point (same scene, same recording method)
- The **GC Alloc/frame** comparison before and after (target 0 B on hot paths)
- If rendering is involved: the **SetPass Calls / Batches** comparison before and after (Game view Stats, or the Profiler's Rendering module)
