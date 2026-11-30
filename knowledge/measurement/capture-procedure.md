## Standard data capture procedure

1. Build with **on-device + Development Build + Autoconnect Profiler** (editor data is only good for rough localization and is never a conclusion).
2. Reproduce the problem scene, record ≥300 frames, and save the `.raw` data (the pre-optimization baseline — you'll compare against it when re-measuring).
3. In the CPU Usage module, **sort by Time ms** to find cost and **sort by GC Alloc** to find allocation. Switch to the **Timeline view** to see the waiting relationships among the main thread, render thread, and job threads.
4. The conclusion must land on a specific function: localization is only complete when you can write it as `XxxSystem.Update() 4.2 ms, 1.2 KB/frame`.

**WARNING**: Deep Profile has enormous overhead of its own (it instruments every function). Use it only to localize a small section of code for a short period; its absolute numbers are untrustworthy — read only the relative proportions.
