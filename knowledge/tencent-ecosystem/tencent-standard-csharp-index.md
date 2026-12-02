## §6 Tencent's performance standard: measurement definitions and usage

The WeTest mobile game quality standard covers seven dimensions: **FPS, CPU usage, PSS memory, GPU usage / video memory (VBO), network traffic, power draw, and device tiering**. The specific thresholds are configured per project on the platform by genre and device tier (wetest.qq.com/solution/standard) — **don't cite the fixed numbers that circulate online.** The correct approach: at project kickoff, set one red line per dimension against your target device matrix, freeze it into the acceptance baseline table in [PerfDog acceptance baselines](perfdog-baselines.md), and run PerfDog against that table every version.

## §7 C# optimization index (the Tencent C# practices distilled here → where they land)

| Tencent practice | Where it lands |
|-----------|------|
| Mono only rises → control the peak, not the mean | The basis for the discipline throughout [GC allocation sources](../gc-allocation/INDEX.md) |
| Allocate large before small (anti-fragmentation) | Concentrated pre-allocation during loading: pool warm-up, big arrays, and caches first |
| Fix functions that are both time-expensive and allocation-heavy first | The review sort order, folded into the [performance reporting](../workflows/perf-reporting.md) output specification |
| Single-frame task overload → spread across frames | The time-slicing template in [main-thread scheduling techniques](../jobs-burst-dots/main-thread-scheduling.md) |
| Load UI lists a few at a time | Virtualization in [raycasting and scrolling lists](../ui/raycasts-scroll-lists.md) |
| Automated config-table screening for oversized assets | An engineering guardrail, paired with CI baselines |
| The >200 ms main-thread long-message criterion | Main-thread budget awareness: move heavy work to the background ([Jobs, Burst and DOTS](../jobs-burst-dots/INDEX.md)) |
| Converged thread pools / capped FDs | Concurrency limit design in the download and IO modules |
