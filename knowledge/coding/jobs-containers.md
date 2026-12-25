# Native containers and allocators for jobs

`NativeArray`, `NativeList`, `NativeHashMap`, their `Unsafe*` twins (all in the prebuilt engine module `UnityEngine.ManagedKernelModule`), and which allocator to use. Jobs in general: [heavy calculations](burst-jobs.md).

## Native or Unsafe

- **[DEFAULT] `Native*` collections over their `Unsafe*` twins** (`NativeList` vs `UnsafeList`, `NativeHashMap` vs `UnsafeHashMap`). Use the `Unsafe*` twin where the `Native*` wrapper cost shows in a Burst profile or in managed player code, accepting the lost safety checks.
- **Checks**: only `Native*` containers have safety handles (disposal and thread-safety checks), but `Unsafe*` containers run the same bounds and capacity checks. All of these checks run only in the Editor: the player copy of the module is built without them, so neither project defines (`ENABLE_UNITY_COLLECTIONS_CHECKS`, `UNITY_DOTS_DEBUG`) nor the Checked and Debug managed code variants add any. Unity's release notes and manual say Checked players include them, but in Windows players (Mono in every variant, IL2CPP Development plus Checked) out-of-range writes, use after `Dispose` through a copy, job races and a double `Dispose` passed silently. In Burst the checks also follow Burst's safety-check setting.
- **Wrapper cost without checks**: creating a `NativeList` makes two allocations (header, then buffer), and every element access loads the header pointer first. In Burst jobs this showed no gap, but managed player code still paid for the wrapper in places: `NativeList` index reads on Mono and `NativeList.Add` on IL2CPP ([numbers](../../numbers/jobs.md#native-containers)).
- The types of the Collections package that are neither `Native*` nor `Unsafe*` are small pointer-free structs: nothing allocated, no `Dispose`, no thread-safety issue.
- Unmanaged collections add no GC pressure, but every one you create must be disposed.

## Allocators

- **Scratch data in one job or frame**: Per-frame scratch data uses `Allocator.Temp` (freed automatically at the end of the frame or job; can't be passed into jobs; not free in Burst).
- **`Allocator.Temp` in Burst**: a Temp `NativeArray` is still an engine allocate call, a clear (unless `NativeArrayOptions.UninitializedMemory`) and a free call. Allocate once per job, not per element or chunk, and put small bounded buffers on the stack (`stackalloc` or a `FixedList`).
- **`Allocator.Temp` limits**: each thread's block defaults to 4 MB on the main thread and 256 KB per worker in players (16 MB and 256 KB in the Editor; `Profiler.GetTempAllocatorSize`, `Profiler.SetTempAllocatorRequestedSize`). Past it, main-thread allocations fall back to `TempJob` and worker allocations to an overflow allocator, which can fragment. All Temp containers of one thread share one `AtomicSafetyHandle`: invalidating one `NativeList` or hash map enumerator or `AsArray` view invalidates the others.
- **`Allocator.TempJob` limits**: a fixed pool, up to 64 MB on most platforms (16 MB on small-memory systems). An allocation older than 4 frames stays valid with a warning (`Unsafe*` containers raise it too, through allocation tracking) but keeps its pool space, so later allocations fall back to the `Persistent` path, which the Collections manual calls much slower (256 B allocations measured the other way round: [cost per allocation](memory-cost.md#native-allocations-from-c)): use `Persistent` for data that may live longer. Memory Profiler regions: Temp `ALLOC_TEMP_TLS` (`ALLOC_TEMP_MAIN`, `ALLOC_TEMP_THREAD`), TempJob `ALLOC_TEMP_JOB_4_FRAMES`, Persistent `ALLOC_DEFAULT` or `ALLOC_BUCKET`.
- `Allocator.Persistent`: costlier than `Temp`, lives until disposed, can be large and passed into jobs.
- **`Allocator.Domain`**: Unity frees these allocations at domain unload, a safety net for a missed `Dispose` of system-lifetime buffers, not a faster allocator. It tracks at most 262,144 allocations (beyond that Unity logs an error and does not free the excess), and freeing very many in one frame can cost measurable time.

## Build settings and tools

The containers, `NativeArray`, `UnsafeUtility` and `JobHandle` are prebuilt in the engine module `UnityEngine.ManagedKernelModule` (`UnityEngine.CoreModule` and the `com.unity.collections` package only forward to it): `link.xml` entries and IL inspection must name that module.
