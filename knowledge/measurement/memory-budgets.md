## Memory budgets and Memory Profiler caveats

### Budget

- **[HARD RULE] Every target platform has a memory budget**, set from the lowest-RAM device you support on that platform. Not all physical RAM is usable (OS, console hypervisor), so budget a share of it, e.g. ~80%; the Memory Profiler's Hardware Resources panel gives a starting figure, cross-check it with the hardware spec (dev kits can have more RAM; unified memory architectures share RAM with VRAM).
- **[DEFAULT] Split the budget** into per-team or per-content budgets (level art per scene, audio, ...) and content budgets for mesh and shader complexity and texture compression. Move surplus to teams that need it. On mobile, consider several device tiers (e.g. HD assets on 4 GB, SD on 2 GB devices) and test each **[mobile]**.

### Memory Profiler caveats

- Editor snapshots are inflated (Editor and Profiler objects, textures forced read/write). Budget decisions come from player snapshots on device.
- Memory profiling adds its own memory overhead; you may need a higher-RAM device, but judge against the low-end budget.
- Snapshots differ by quality level, graphics tier, resolution scaling, texture settings, max LOD, AssetBundle variant and graphics API (shader variants): compare only like-for-like settings.
- **Untracked** memory (drivers, native plugins that allocate outside Unity) is invisible to Unity: use the platform profiler. Plugin allocations made through `IUnityMemoryManager` (named allocators, one virtual call per allocation) do appear in the Memory Profiler's All Of Memory view; for plugins you control, allocate large blocks through it and sub-allocate inside them.
- **Unity Objects** tab: sort by size, look for duplicate memory entries and the biggest categories; assets (textures, meshes, audio, render textures, shader variants, preallocated buffers) usually dominate.
- **Managed Heap Utilization** splits the managed heap into live objects, empty heap space (freed or reserved at the last expansion) and VM memory.
- A frequent leak: objects from an unloaded scene still referenced, so never collected. Find it with [two-snapshot comparison](memory-leak-snapshots.md).
- Profiler Memory module: **GC Allocated In Frame** should be ~0 most frames; each spike is a frame to inspect. The counter exists only in the Editor and Development players, and in Play mode it counts all threads plus Editor-only samples and `EditorLoop` code, so it can exceed the CPU module's `GC.Alloc` number: read it in a Development player.
- **Counters across Unity versions**: from 6.7, release builds on iOS, tvOS, visionOS and Web (UnityDefaultAllocator) report the reserved size in `Profiler.GetTotalAllocatedMemoryLong` and `GetTotalReservedMemoryLong`, and Android's App Committed Memory includes swapped memory: re-record baselines after a Unity upgrade.

### Native allocators

- **Settings**: Project Settings > Memory Settings or `-memorysetup-*` arguments set block sizes; `-log-memory-performance-stats` logs per-allocator peak use, overflow and fail counts at exit. Tune only from that report or a capture; size blocks to the frame peak, not the load peak. Unity calls 1-10 overflows per frame or a few hundred per load fine; a count growing with run length is a per-frame spill.
- **Background job allocator** (`ALLOC_TEMP_JOB_ASYNC (Background)`) only grows: with its default 1 MB blocks concurrent loads can make it keep up to 512 MB until exit, and 256 KB blocks cap it at 128 MB (Unity's figures) with more heap fallbacks while loading. Check its reserved size after heavy loading.
