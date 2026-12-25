# Temporary collections and buffers: ListPool, ArrayPool, stackalloc, one pool API

For temporary lists, dictionaries, sets, arrays and byte buffers on hot paths. Pooled GameObjects, and size, return and leak rules for every pool: [spawning](spawning.md). Tiers, stack sizes and buffers in more detail: [three-tier buffers](../zero-gc/three-tier-buffers.md).

## Pooled lists, dictionaries and sets

```csharp
// Don't `new` temporary containers either: the framework ships static pools, and what you get you must return
using (ListPool<Enemy>.Get(out var tmp)) { /* tmp is returned when the using ends: safe only if nothing else (a job, a callback, pending async work) still holds it, since the pool can hand it out again at once */ }
// Same family: DictionaryPool / HashSetPool / GenericPool; for byte[] and similar use System.Buffers.ArrayPool<T>.Shared (Mono re-allocates its arrays after every GC, IL2CPP players a 64 KB byte[] after some: keep per-frame buffers resident; for reference-type arrays clear the used slots before Return, default clearArray: false, or they keep object graphs alive)
```

Main thread only: `UnityEngine.Pool` (the collection pools `ListPool<T>`, `DictionaryPool`, `HashSetPool` and `GenericPool`, and `ObjectPool<T>` and `LinkedPool<T>`) is not thread-safe.

## Which buffer for which size

- **Tiered buffer strategy**: ≤512 B uses `stackalloc` (a sound default; bound larger buffers and recursion by the thread's stack: job workers 1 MB on Windows x64 and unknown elsewhere, Web 512 KB with silent overflow, IL2CPP threads on Android, Linux and macOS ignore `maxStackSize`); medium uses `ArrayPool<T>.Shared` rent/return (on Mono it re-allocates after every GC, on IL2CPP a 64 KB `byte[]` after some, so per-frame buffers stay resident); very large and long-lived uses a one-time pre-allocation plus reuse. A shared helper can hold the thresholds and the pooled and pre-allocated tiers, not the `stackalloc` tier: its memory lives until the allocating method returns and cannot be passed out, so the caller allocates it, and async and iterator methods cannot use it.
- **Never `stackalloc` inside a loop body**, whatever the size: the memory is freed only when the method returns, so allocate once before the loop and reuse the span.
- **Return rented arrays in `finally`**, and only when nothing else (a job, a callback, pending async I/O, a span or pointer) can still hold the buffer: after `Return` the pool can hand it out at once, and the data is corrupted silently.
- **Copies, clears and fills**: small block copies and array copy, clear and fill APIs per backend: [block copies, clears and fills](block-copies.md).

## Limits of `ArrayPool<T>.Shared`

**`ArrayPool<T>.Shared` in Unity**: on Mono it trims after GCs, so steady rent/return re-allocates after collections (6000.7.1f1 IL2CPP players kept 1 KB and 64 KB `byte[]` through 10 forced GCs); arrays over 1,048,576 elements are never pooled; a second array of a size held at once per thread costs locks. Per-frame main-thread buffers: a resident buffer or a hand pool. The 64 KB `byte[]` that IL2CPP players re-allocated after some GCs was measured in 6000.6 ([library costs](../zero-gc/library-selection-costs.md)). A rented array can be longer than you asked for: slice it to the real length with a `Span` ([three-tier buffers](../zero-gc/three-tier-buffers.md)).

## Slots that hold references

Clear ring-buffer and pooled-array slots that hold references (or structs containing them) when they leave use (`slot = default`, bulk `Array.Clear`): a vacated slot keeps its object graph alive until overwritten, which is a managed leak. Unmanaged element types need no clearing. `ArrayPool<T>` does not clear by default (`clearArray: false`). Objects in a pool: [clear references on return](spawning.md#return-and-reset).

## One pool API for the whole project

Recommended default, unless the project already has its own pool convention: one pool API project-wide (a hand-built static facade wrapping the various pools), and no scattered `new` on hot paths:

```csharp
public static class Pools
{
    // GameObject pools: UnityEngine.Pool.ObjectPool<T>, batch-warmed with InstantiateAsync during loading
    // Collection pools: ListPool<T> / DictionaryPool<K,V> / HashSetPool<T> (official, returned via using)
    // Byte pools: ArrayPool<byte>.Shared (network / IO)
    // Custom struct pools: ring buffer (fixed capacity, overwrite, no return needed — suits frame-scoped temporaries)
}
```

**Reset with domain reload off**: a static facade keeps its pools across Play sessions when domain reload is disabled; reset it on entering Play Mode ([static state with domain reload off](static-state.md)).

## Lists of structs

**Hold structs directly in collections**: `List<StructItem>` beats `List<ClassItem>` (contiguous memory, no object headers). Note that `list[i].Field = x` won't compile (the indexer returns a copy) — `CollectionsMarshal` does not exist in Unity 6.6, so use an array or your own array-plus-count list.

## Many equal strings

**String deduplication**: with masses of duplicate strings in configuration and protocol data, build a manual dedup table at load time (normalize through a `Dictionary<string,string>`) — this often saves tens of megabytes. Use `string.Intern` with care (it's process-wide and never collected).
