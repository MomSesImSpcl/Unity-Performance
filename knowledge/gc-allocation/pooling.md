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
// Same family: DictionaryPool / HashSetPool / GenericPool; for byte[] and similar use System.Buffers.ArrayPool<T>.Shared
```

Pooling acceptance: warm-up (fill during loading; on 2022.3.20+ use bulk `Object.InstantiateAsync` asynchronously, see [startup and scene transitions](../rendering-engine/startup-scene-transitions.md)) + a cap (so a peak doesn't blow it up) + full coverage of the return paths (a missed return is a leak).
