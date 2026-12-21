# Zero-allocation architecture pattern library (structural replacement, cures rebound)

Fixing allocations point by point rebounds as new code arrives. Solidify the high-frequency shapes into the **project-wide uniform patterns** of this topic and the other zero-gc pattern topics ([index](INDEX.md)), and new code naturally grows on a zero-allocation track.

## §1 The pool family: one entry point + leak protection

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

Hard rules (every one of these was learned the hard way):

- **Always set a cap**: `maxSize` prevents a peak from inflating the pool into a resident-memory bomb; past the cap, destroy rather than pool. It bounds only the inactive objects `Release` keeps: `Get` creates without limit, so a peak still raises the live count. A refuse or evict policy checks `CountActive` against a budget before `Get`.
- **Clear references on return**: null out the object's reference fields in the Release callback, or the pool pins the old object graph — a managed leak (it shows up in Memory Profiler as "the pool holds everything"). The same goes for ring-buffer and pooled-array slots that hold references (or structs containing them): a vacated slot keeps its object graph alive until overwritten, so clear it when it leaves use (`slot = default`, bulk `Array.Clear`); unmanaged element types need no clearing.
- **Leak counting**: in Debug builds track the Get/Release delta and assert it's zero on scene change — unreturned pool objects are the hardest kind of slow leak to find.
- **Warm up during loading**: a `new` triggered by the first runtime Get breaks the 0 B commitment; fill the pool to the estimated peak on the loading screen.
- **Reset with domain reload off**: a static facade keeps its pools across Play sessions when domain reload is disabled; reset it on entering Play Mode ([static state with domain reload off](../csharp-rules/static-reset-no-domain-reload.md)).
- **`ArrayPool<T>.Shared` in Unity**: on Mono it trims after every GC, so steady rent/return re-allocates after collections (IL2CPP players: a 64 KB `byte[]` after some GCs, 1024-element and 64K-`char` arrays at most once in 10 forced ones); arrays over 1,048,576 elements are never pooled; a second array of a size held at once per thread costs locks. Per-frame main-thread buffers: a resident buffer or a hand pool.
- **Several prefabs, one entry point**: GameObject pools for different prefabs live in a `Dictionary<GameObject, ObjectPool<GameObject>>` keyed by the prefab reference (`GetInstanceID()` is obsolete in Unity 6.6), created and warmed during loading; factories and spawners get objects from it, never call `Instantiate` directly.
- **ECS entities**: the GameObject pool rule doesn't apply to them, but structural changes (creating or destroying entities, adding or removing components) can be resource-intensive and can create sync points when made from jobs; for state that changes often, toggle enableable components instead **[DOTS]**.
