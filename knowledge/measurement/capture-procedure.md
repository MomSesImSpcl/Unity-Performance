## Standard data capture procedure

1. Build with **on-device + Development Build** (editor data is only good for rough localization and is never a conclusion). Autoconnect Profiler is optional: it adds up to 10 s to startup, so tick it only to profile the first scene's initialization; otherwise connect to the running player via the Profiler's Target Selection dropdown.
2. Reproduce the problem scene, record ≥300 frames, and save the `.raw` data (the pre-optimization baseline — you'll compare against it when re-measuring).
3. In the CPU Usage module, **sort by Time ms** to find cost and **sort by GC Alloc** to find allocation. Switch to the **Timeline view** to see the waiting relationships among the main thread, render thread, and job threads.
4. The conclusion must land on a specific function: localization is only complete when you can write it as `XxxSystem.Update() 4.2 ms, 1.2 KB/frame`.

**WARNING**: Deep Profile has enormous overhead of its own (it instruments every function). Use it only to localize a small section of code for a short period; its absolute numbers are untrustworthy, and so are its relative proportions: every call gets a marker, so code with a deep call stack looks costlier than flat code doing the same work. Setup and alternatives: [deep profiling](deep-profiling.md).

### Capture settings and reading

- **[DEFAULT] Find GC.Alloc callers with the Profiler's Call Stacks toggle** (toolbar), Details view set to **Related Data**: GC.Alloc samples in Hierarchy / Raw Hierarchy and the Timeline tooltip then carry their call stack, at far less overhead than deep profiling.
- **GC.Alloc marker time is artificial**: Unity records only timestamp and size and gives the sample a tiny fake duration so it shows up. The real allocation can take much longer; wrap the allocating code in a [ProfilerMarker](profiler-marker.md) to see its real cost.
- **[DEFAULT] Set VSync Count to Don't Sync** (Quality settings of the profiled level) for bottleneck captures, so frames start as soon as the previous one ends; re-enable it for release builds. Platforms that enforce VSync ignore this ([frame budgets](frame-budgets.md)).
- **[DEFAULT] Disable Profiler modules you don't need**: each enabled module costs the player time (visible as the `Profiler.CollectGlobalStats` marker). Keep CPU, Memory and Rendering on.
- The `Others` marker is profiler overhead; it is absent from final builds, ignore it.
- Record length: 300 frames by default; raise Preferences > Analysis > Profiler > Frame Count up to 2000 for longer captures (costs Editor memory).
- Disable the device's mobile network and keep Wi-Fi on while profiling **[mobile]**.
