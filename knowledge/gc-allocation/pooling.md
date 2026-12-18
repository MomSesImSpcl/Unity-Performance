### 6. Object lifecycle: pooling

Frequent `Instantiate`/`Destroy` (bullets, floating text, effects, list items) means allocation + Awake/OnDestroy cost + GC pressure. Use the official `UnityEngine.Pool`:

```csharp
using UnityEngine.Pool;

ObjectPool<Bullet> _pool;
void Awake() => _pool = new ObjectPool<Bullet>(
    createFunc: () => Instantiate(bulletPrefab),
    actionOnGet: b => b.gameObject.SetActive(true),
    actionOnRelease: b => b.gameObject.SetActive(false),
    actionOnDestroy: b => Destroy(b.gameObject),
    defaultCapacity: 32, maxSize: 256);

// Don't `new` temporary containers either: the framework ships static pools, and what you get you must return
using (ListPool<Enemy>.Get(out var tmp)) { /* tmp is returned automatically when done */ }
// Same family: DictionaryPool / HashSetPool / GenericPool; for byte[] and similar use System.Buffers.ArrayPool<T>.Shared (Mono re-allocates its arrays after every GC, IL2CPP players a 64 KB byte[] after some: keep per-frame buffers resident)
```

Pooling acceptance: warm-up (fill during loading; on 2022.3.20+ use bulk `Object.InstantiateAsync` asynchronously, see [startup and scene transitions](../rendering-engine/startup-scene-transitions.md)) + a cap (so a peak doesn't blow it up) + full coverage of the return paths (a missed return is a leak).

`ObjectPool<T>` details:

- **Double release check**: `collectionCheck: true` throws when an object already in the pool is released again. It scans the pool on every `Release`, so pass `collectionCheck: Debug.isDebugBuild` (on in the Editor and development builds, off in release builds).
- **Self-releasing objects**: `createFunc` hands the new object its pool (`var b = Instantiate(bulletPrefab); b.Pool = _pool; return b;`, with the field typed `IObjectPool<Bullet>`); the object calls `Pool.Release(this)` when done, instead of searching for its owner.
- **`actionOnDestroy`** runs when a `Release` would exceed `maxSize` (and on `Clear`/`Dispose`); destroy the GameObject there, or the surplus leaks.
- **Release at every opportunity**: return an object as soon as it can't be seen or matter (off-screen, hidden behind an explosion), not only at the end of its natural life.
