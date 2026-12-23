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
    defaultCapacity: 32, maxSize: 256); // defaultCapacity only sizes the internal list and creates no objects: warm up with a load-time Get + Release loop

// Don't `new` temporary containers either: the framework ships static pools, and what you get you must return
using (ListPool<Enemy>.Get(out var tmp)) { /* tmp is returned when the using ends: safe only if nothing else (a job, a callback, pending async work) still holds it, since the pool can hand it out again at once */ }
// Same family: DictionaryPool / HashSetPool / GenericPool; for byte[] and similar use System.Buffers.ArrayPool<T>.Shared (Mono re-allocates its arrays after every GC, IL2CPP players a 64 KB byte[] after some: keep per-frame buffers resident; for reference-type arrays clear the used slots before Return, default clearArray: false, or they keep object graphs alive)
```

Pooling acceptance: warm-up (fill during loading; on 2022.3.20+ use bulk `Object.InstantiateAsync` asynchronously, see [startup and scene transitions](../rendering-engine/startup-scene-transitions.md)) + a cap (`maxSize` caps only the inactive objects `Release` keeps, the surplus goes to `actionOnDestroy`; `Get` creates without limit, so a refuse or evict policy needs its own `CountActive` check before `Get`) + full coverage of the return paths (a missed return is a leak).

`ObjectPool<T>` details:

- **The pick, measured** (6000.7.1f1 IL2CPP Master, i7-5930K): `ObjectPool<T>` and a hand `Stack<T>` tie at 19-40 ns per get and release. For GameObjects `SetActive` over the hierarchy decides (0.65 µs with 1 child, 1.1 µs with 10, 5.4 µs with 100), so keep pooled hierarchies small instead of tuning the pool.
- **Double release check** (Editor only): `collectionCheck: true` throws when an object already in the pool is released again, scanning the pool on every `Release`. No player CoreModule, development or release, contains the check, so it costs and catches nothing in players (6000.7.1f1 Mono and IL2CPP players hand an object released twice to two callers without an exception); add an own debug-only check if players must detect double releases.
- **Self-releasing objects**: `createFunc` hands the new object its pool (`var b = Instantiate(bulletPrefab); b.Pool = _pool; return b;`, with the field typed `IObjectPool<Bullet>`); the object calls `Pool.Release(this)` when done, instead of searching for its owner.
- **`actionOnDestroy`** runs when a `Release` would exceed `maxSize` (and on `Clear`/`Dispose`); destroy the GameObject there, or the surplus leaks.
- **Release at every opportunity**: return an object as soon as it can't be seen or matter (off-screen, hidden behind an explosion), not only at the end of its natural life.
- **Main thread only**: `UnityEngine.Pool` (`ObjectPool<T>`, `LinkedPool<T>` and the collection pools) is not thread-safe.
