# GC strategy: when to call `GC.Collect`, heap peaks, large arrays, reflection, finalizers, what Incremental GC costs your code

For loading phases, large allocations, hand-started collections, hot code that stores many references, and everything that makes each collection longer: large arrays with references, reflection objects, finalizers, weak references. How the collector works, its modes and their limits per platform: [GC modes and the managed heap](gc-modes.md). Avoiding garbage in the first place: [zero garbage](garbage.md).

## Keep the peak low

- **Controlling the peak matters more than the mean**: the heap's address range never shrinks, and resident memory comes back only on some targets ([which](gc-modes.md#when-a-collection-runs-and-how-the-heap-grows)), never on Windows Mono (Editor included) or Web. Only whole free blocks qualify, a `GC.Collect` does not force it, and an allocation-free steady state runs few collections, so **the peak tends to stay the footprint** — a single concentrated allocation spike can raise the memory water level for good. On low-end devices, "healthy mean, over-budget peak" still OOMs.
- **Allocate long-lived large objects first** (UPA's official anti-fragmentation strategy; holds for objects over about 2 KB): the heap doesn't compact, so gaps between large objects can force further expansion. During loading, allocate the large blocks (object pools, big arrays, resident caches) all at once first. Smaller objects (up to about 2 KB, header included) come from 4 KB blocks that hold one size class only, so they never fill the gaps between large objects or shatter their space; small-object fragmentation is half-empty blocks of one size, caused by a changing mix of object sizes.

## When to collect by hand

- Call `GC.Collect()` deliberately where a pause is imperceptible (loading screens, results screens) to pay the debt when the user isn't sensitive to it. Every overload is one full blocking collection on Mono and IL2CPP, also with Incremental GC on; `GarbageCollector.CollectIncremental(ulong nanoseconds)` is the time-sliced call, with Incremental GC on only (with it off it returns false and collects nothing).
- `GarbageCollector.GCMode = Disabled` is only for extreme cases, the L3 tier of the [commitment tiers](zero-gc-tiers.md#which-tier) (lockstep, competitive, VR, racing levels), and must be paired with zero-allocation discipline and a restore point. What each mode still allows: [`GCMode`](gc-modes.md#garbagecollectorgcmode).

## What Incremental GC costs your code

- **It slices the pause, not the work**: Incremental GC (Player Settings; on by default in modern versions) turns a single stop-the-world pause into small steps across frames. It treats the *spikes*, not the *volume* — total allocation still has to be reduced by the means in [GC allocation sources](garbage.md). Not supported on Web.
- **Incremental costs**: a write barrier runs on every reference store into the heap, allocation or not (also `null` stores and stores through `ref`, even into stack locals); code that writes only values pays nothing. The barrier costs about 13-15 ns per store on Mono players and 9-10 ns on IL2CPP x64, so 100,000 stores per frame cost about 1 ms (IL2CPP) to 1.5 ms (Mono) on a desktop CPU ([numbers](../../numbers/garbage.md#write-barrier)). Async and event code ran 1.3-4x slower on Mono players with Incremental GC on.
- **Where the barrier is compiled in**: Mono players' JIT emits it when the runtime starts in incremental mode; IL2CPP compiles it in only with Incremental GC on. The define `ENABLE_SCRIPTING_GC_WBARRIERS` stays 1 with it off: check `GarbageCollector.isIncremental`, not the define.
- Heavy reference churn can stop marking from finishing; the GC then falls back to a full non-incremental collection (a spike).
- **On or off**: in some projects disabling Incremental GC improves performance. Keep it enabled unless profiling proves non-incremental better (its pauses can reach hundreds of milliseconds: [on or off](gc-modes.md#incremental-gc-on-or-off)); verify either choice with the Profile Analyzer.

## Large arrays

Keep bulk data in pointer-free element types or `NativeArray`/`Unity.Collections` (usable with jobs and Burst). No element count changes how the GC treats an array: arrays of pointer-free elements (primitives, structs without references) are never scanned at any length, arrays of references are scanned word by word at every length (unused capacity included), and arrays of structs that hold references are marked per element. One `object` field in the struct made a full collection over 1M structs at least 20 times as long ([numbers](../../numbers/garbage.md#large-arrays)). How the heap stores large arrays: [large arrays and pinned buffers](gc-modes.md#large-arrays-and-pinned-buffers).

## Reflection

**Reflection**: Mono and IL2CPP cache `System.Reflection` objects and never collect them, so the GC scans them for the app's lifetime. Avoid `Assembly.GetTypes` and `Type.GetMethods` at runtime. Scan in the Editor and store the type names in a ScriptableObject/JSON, or generate a C# file with a static `Type[]` of `typeof(...)` (no runtime reflection). Reflection into private members, and cached delegates: [reflection calls](unity-api-calls.md#reflection).

## Finalizers and weak references

- **No finalizer on pooled or frequent types**: use `Dispose`. An empty finalizer made an allocation at least 8x dearer (3x with `GC.SuppressFinalize` in the constructor; x64 Mono and IL2CPP Release; [numbers](../../numbers/garbage.md#finalizers)).
- **Live finalizable objects and `WeakReference`s**: with many alive, Incremental GC makes the collection frame shorter than non-incremental mode does, but the walk over registered finalizers and weak links is not sliced: it still lands in one frame per cycle, and incremental mode runs more cycles for the same garbage (Mono and IL2CPP Windows x64 players). A forced `GC.Collect()` is a full collection in either mode: 100,000 live finalizable objects made each one 3x slower, 100,000 `WeakReference`s 6-14x (x64 Mono and IL2CPP Release; [numbers](../../numbers/garbage.md#finalizers)). Keep their count in the hundreds, not tens of thousands.

Source for reflection: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/performance-memory/managed-memory/gc-avoid-reflection

Source: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/performance-memory/managed-memory/incremental-garbage-collection
