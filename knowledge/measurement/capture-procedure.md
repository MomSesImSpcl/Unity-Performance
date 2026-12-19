## Standard data capture procedure

1. Build with **on-device + Development Build** (editor data is only good for rough localization and is never a conclusion). A Development player is not the shipped one: it runs a different native engine binary, compiles scripts with `DEBUG` (6000.6.11f1), and each marker pair costs 13 to 45 ns idle, 55 to 200 ns while recording (Windows x64, one machine). Use it to localize; take final timings from a non-Development player. Autoconnect Profiler is optional: it adds up to 10 s to startup, so tick it only to profile the first scene's initialization; otherwise connect to the running player via the Profiler's Target Selection dropdown.
2. Reproduce the problem scene, record ≥300 frames, and save the `.raw` data (the pre-optimization baseline — you'll compare against it when re-measuring).
3. In the CPU Usage module, **sort by Time ms** to find cost and **sort by GC Alloc** to find allocation. Switch to the **Timeline view** to see the waiting relationships among the main thread, render thread, and job threads.
4. The conclusion must land on a specific function: localization is only complete when you can write it as `XxxSystem.Update() 4.2 ms, 1.2 KB/frame`.

**WARNING**: Deep Profile has enormous overhead of its own (it instruments every function). Use it only to localize a small section of code for a short period; its absolute numbers are untrustworthy, and so are its relative proportions: every call gets a marker, so code with a deep call stack looks costlier than flat code doing the same work. Setup and alternatives: [deep profiling](deep-profiling.md).

### Capture settings and reading

- **[DEFAULT] Find GC.Alloc callers with the Profiler's Call Stacks toggle** (toolbar), Details view set to **Related Data**: GC.Alloc samples in Hierarchy / Raw Hierarchy and the Timeline tooltip then carry their call stack, at far less overhead than deep profiling. Stacks start with the next recorded frame, and an entry's link opens the method's first line, not the allocating line. Capturing them adds work per allocation, which can inflate allocation-heavy frames: record timings and allocation sites in separate captures.
- **GC.Alloc marker time is artificial**: Unity records only timestamp and size and gives the sample a tiny fake duration so it shows up. The real allocation can take much longer; wrap the allocating code in a [ProfilerMarker](profiler-marker.md) to see its real cost.
- **[DEFAULT] Set VSync Count to Don't Sync** (Quality settings of the profiled level) for bottleneck captures, so frames start as soon as the previous one ends; re-enable it for release builds. Platforms that enforce VSync ignore this ([frame budgets](frame-budgets.md)).
- **[DEFAULT] Disable Profiler modules you don't need**: module statistics cost the player time under `Profiler.FlushCounters` > `Profiler.CollectLegacyStats`, one child per module such as `Profiler.CollectAudioStats` (6000.6.11f1; Play mode adds `Profiler.CollectEditorStats`). Whether disabling a module removes its share is untested. Keep CPU, Memory and Rendering on.
- `Others` in the CPU chart: in a player it is profiler overhead, absent from final builds; in Play mode it also holds `EditorLoop` time (Editor work), so Play-mode numbers at most locate cost.
- Record length: Preferences > Analysis > Profiler > Frame Count sets how many frames the Editor keeps, 600 to 4,000 in Unity 6.6 (costs Editor memory; under memory pressure the Profiler discards data).
- Disable the device's mobile network and keep Wi-Fi on while profiling **[mobile]**.
