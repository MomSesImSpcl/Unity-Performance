## Memory budgets and Memory Profiler caveats

### Budget

- **[HARD RULE] Every target platform has a memory budget**, set from the lowest-RAM device you support on that platform. Not all physical RAM is usable (OS, console hypervisor), so budget a share of it, e.g. ~80%; the Memory Profiler's Hardware Resources panel gives a starting figure, cross-check it with the hardware spec (dev kits can have more RAM; unified memory architectures share RAM with VRAM).
- **[DEFAULT] Split the budget** into per-team or per-content budgets (level art per scene, audio, ...) and content budgets for mesh and shader complexity and texture compression. Move surplus to teams that need it. On mobile, consider several device tiers (e.g. HD assets on 4 GB, SD on 2 GB devices) and test each **[mobile]**.

### Memory Profiler caveats

- Editor snapshots are inflated (Editor and Profiler objects, textures forced read/write). Budget decisions come from player snapshots on device.
- Memory profiling adds its own memory overhead; you may need a higher-RAM device, but judge against the low-end budget.
- Snapshots differ by quality level, graphics tier, resolution scaling, texture settings, max LOD, AssetBundle variant and graphics API (shader variants): compare only like-for-like settings.
- **Untracked** memory (native plugins, drivers) is invisible to Unity: use the platform profiler.
- **Unity Objects** tab: sort by size, look for duplicate memory entries and the biggest categories; assets (textures, meshes, audio, render textures, shader variants, preallocated buffers) usually dominate.
- **Managed Heap Utilization** splits the managed heap into live objects, empty heap space (freed or reserved at the last expansion) and VM memory.
- A frequent leak: objects from an unloaded scene still referenced, so never collected. Find it with [two-snapshot comparison](memory-leak-snapshots.md).
- Profiler Memory module: **GC Allocated In Frame** should be ~0 most frames; each spike is a frame to inspect.
