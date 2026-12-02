# Zero-allocation architecture pattern library (structural replacement, cures rebound)

Fixing allocations point by point rebounds as new code arrives. Solidify the high-frequency shapes into the **project-wide uniform patterns** of this topic and the other zero-gc pattern topics ([index](INDEX.md)), and new code naturally grows on a zero-allocation track.

## §1 The pool family: one entry point + leak protection

Only one pool API is permitted project-wide (a hand-built static facade wrapping the various pools); scattered `new` is banned:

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

- **Always set a cap**: `maxSize` prevents a peak from inflating the pool into a resident-memory bomb; past the cap, destroy rather than pool.
- **Clear references on return**: null out the object's reference fields in the Release callback, or the pool pins the old object graph — a managed leak (it shows up in Memory Profiler as "the pool holds everything").
- **Leak counting**: in Debug builds track the Get/Release delta and assert it's zero on scene change — unreturned pool objects are the hardest kind of slow leak to find.
- **Warm up during loading**: a `new` triggered by the first runtime Get breaks the 0 B commitment; fill the pool to the estimated peak on the loading screen.
- **Several prefabs, one entry point**: GameObject pools for different prefabs live in a `Dictionary<int, ObjectPool<GameObject>>` keyed by the prefab's `GetInstanceID()`, created and warmed during loading; factories and spawners get objects from it, never call `Instantiate` directly.
- **ECS entities are not pooled**: the GameObject pool rule doesn't apply to them. Creating and destroying entities is cheap (small footprint, little bookkeeping, unmanaged memory), so pooling them is never really necessary **[DOTS]**.
