# Objects that appear and disappear: bullets, effects, popups, enemies (Instantiate, Destroy, object pools)

Read this whole page before you write the code. It applies to everything that is created and removed while the game runs: bullets and other projectiles, hit effects, floating damage numbers, popups, list items, enemies and waves, pickups; `Instantiate`, `Destroy`, `SetActive`, `ObjectPool<T>`, `InstantiateAsync`, spawners. Moving and timing hundreds of them: read [many objects](many-object-gameplay.md) too. The components on the spawned objects also follow [lifecycle](lifecycle.md).

## Pool, instantiate or load

- **[HARD RULE] No `Instantiate`/`Destroy` churn**: use `ObjectPool<T>` with a `maxSize` cap, warm it during loading, clear references on release, and cover every return path. Frequent `Instantiate`/`Destroy` (bullets, floating text, effects, list items) means allocation + Awake/OnDestroy cost + GC pressure.
- **Hard rules for every pool**, each learned the hard way: warm it up during loading, set a cap, clear references on return, count leaks, and reset static pools when domain reload is off. Details below.
- **What a pool costs**: pooled objects stay resident in memory and can carry stale state into their next use; pools must have a cap and leak detection. The object pool is the recommended default for high-frequency creation and destruction (bullets, effects, messages, request contexts) in game clients and high-QPS servers.
- **A large batch at once** (a wave, a filled list, a warm-up): instantiating it synchronously freezes the main thread ([BigJank](../workflows/device-acceptance.md)). Use `InstantiateAsync` (2022.3.20+) and limit its main-thread work per frame with `AsyncInstantiateOperation.SetIntegrationTimeMS()`: [example](../rendering-engine/startup-scene-transitions.md). `Awake` and `OnEnable` still run on the main thread, so heavy work there stays.
- **Loading the prefab**: a direct reference loads it together with the scene or asset that holds the reference, which is enough while the content ships with the game and what each loaded scene references fits in memory. `Resources.Load` of a large asset freezes the main thread: load it asynchronously (`Resources.LoadAsync`, Addressables) and before it is needed. [HARD RULE] No synchronous `Resources.Load` on interaction paths.
- **ECS entities** **[DOTS]**: the GameObject pool rule doesn't apply to them, but structural changes (creating or destroying entities, adding or removing components) can be resource-intensive: they run only on the main thread, and each one is a sync point that waits for all jobs scheduled so far ([spawning entities](ecs.md#spawning-destroying-command-buffers)). For state that changes often, toggle enableable components instead.

## Example: a pool with `UnityEngine.Pool`

```csharp
using UnityEngine.Pool;

ObjectPool<Bullet> _pool;
void Awake() => _pool = new ObjectPool<Bullet>(
    createFunc: () => Instantiate(bulletPrefab),
    actionOnGet: b => b.gameObject.SetActive(true),
    actionOnRelease: b => b.gameObject.SetActive(false),
    actionOnDestroy: b => Destroy(b.gameObject),
    defaultCapacity: 32, maxSize: 256); // defaultCapacity only sizes the internal list and creates no objects: warm up at load time, Get the whole count first, then Release it
```

- **Self-releasing objects**: `createFunc` hands the new object its pool (`var b = Instantiate(bulletPrefab); b.Pool = _pool; return b;`, with the field typed `IObjectPool<Bullet>`); the object calls `Pool.Release(this)` when done, instead of searching for its owner. Not from inside a trigger or collision callback: there [the owner releases it](#the-owner-releases-or-destroys).
- **Several prefabs, one entry point**: GameObject pools for different prefabs live in a `Dictionary<GameObject, ObjectPool<GameObject>>` keyed by the prefab reference (`GetInstanceID()` is obsolete in Unity 6.6), created and warmed during loading; factories and spawners get objects from it, never call `Instantiate` directly.
- **One pool API project-wide**, unless the project already has its own pool convention: a [static facade](collection-pools.md#one-pool-api-for-the-whole-project). It keeps its pools across Play sessions when domain reload is disabled: [reset it on entering Play Mode](static-state.md#reset-session-state).
- **`ObjectPool<T>` or your own `Stack<T>`**: on IL2CPP Master both cost the same per get and release ([numbers](../../numbers/spawning.md#object-pool)). For GameObjects `SetActive` over the hierarchy decides (0.65 µs with 1 child, 5.4 µs with 100), so keep pooled hierarchies small instead of tuning the pool.
- **Main thread only**: `UnityEngine.Pool` (`ObjectPool<T>`, `LinkedPool<T>` and the collection pools) is not thread-safe.

## Pool size: warm-up and cap

- **Warm up during loading**: a `new` triggered by the first runtime Get breaks the 0 B commitment; fill the pool to the estimated peak on the loading screen. `Get` the whole count first and `Release` it afterwards: a loop that releases each object at once creates only one.
- **Warm-up without a freeze** (2022.3.20+): create the objects with bulk `Object.InstantiateAsync` ([startup and scene transitions](../rendering-engine/startup-scene-transitions.md)), let `createFunc` hand out those finished objects first (`Instantiate` only when they are used up), then run the `Get` and `Release` loops. Don't `Release` them into the pool without a `Get`: the pool does not count them, and the `CountActive` check below is wrong without an error.
- **How many**: warm up to the realistic simultaneous peak, not to a theoretical maximum. Compute it from what creates the objects (number of towers × shells in flight), not as a constant for today's level: with four times the towers, a fixed cap of 128 destroyed and created shells in every volley. A `maxSize` below the real peak makes the pool destroy on release and instantiate again on the next spike ([pool sizes](garbage.md#object-pools-warm-up-and-cap)).
- **Always set a cap**: `maxSize` prevents a peak from inflating the pool into a resident-memory bomb; past the cap, destroy rather than pool. It bounds only the inactive objects `Release` keeps: `Get` creates without limit, so a peak still raises the live count. A refuse or evict policy checks `CountActive` against a budget before `Get`.
- **`actionOnDestroy`** runs when a `Release` would exceed `maxSize` (and on `Clear`/`Dispose`); destroy the GameObject there, or the surplus leaks.

## Return and reset

- **Cover every return path**: completion, abort, repeat trigger and destruction of the host. A missed return is a leak.
- **[HARD RULE] Destroyed outside the pool** (direct `Destroy`, scene unload): the pool, manager, registry or counter that tracks the object must stay correct, so unregister it in `OnDestroy` ([lifecycle](lifecycle.md#undo-everything-you-start)).
- **Clear references on return**: null out the object's reference fields in the Release callback, or the pool pins the old object graph — a managed leak (it shows up in Memory Profiler as "the pool holds everything").
- **Reset state**: a pooled object can carry stale state into its next use, so set everything the last use changed back to its start value.
- **Stop what still runs for the object** (tween, timer, async wait) before you release it: the pool can hand it out again at once, and the old callback then hits the new user. Guard for late callbacks: [generation guard](lifecycle.md#timeouts-and-delayed-calls-generation-guard).
- **Release at every opportunity**: return an object as soon as it can't be seen or matter (off-screen, hidden behind an explosion), not only at the end of its natural life.
- **Leak counting**: in Debug builds track the Get/Release delta and assert it's zero on scene change — unreturned pool objects are the hardest kind of slow leak to find.
- **Double release check** (Editor only): `collectionCheck: true` throws when an object already in the pool is released again, scanning the pool on every `Release`. No player CoreModule, development or release, contains the check, so it costs and catches nothing in players (6000.7.1f1 Mono and IL2CPP players hand an object released twice to two callers without an exception); add an own debug-only check if players must detect double releases.

## The owner releases or destroys

- An entity never destroys itself inside a trigger or collision callback. It reports what happened (an event, or a callback it got from its owner when it was spawned), and the owner (spawner, pool, wave system) releases or destroys it. Return a callback instead of setting a flag someone polls.
- This keeps pools, registries and counters correct, matching the lifecycle rule that managers unregister what they track ([lifecycle rules](lifecycle.md)).

### Colliders: trigger exits do not arrive

Disabling or destroying a collider (or its GameObject) inside a trigger sends no `OnTriggerExit`, so a pooled object deactivated there leaves stale occupancy counts; a disabled script still gets trigger events (a deactivated GameObject does not). Where exits matter, record overlaps of the colliders that matter on entry, check them each physics step, and clear the record in the trigger's `OnDisable`.

## `Instantiate` without a pool

- **Set parent and pose when instantiating**: `Instantiate(prefab, parent)` or `Instantiate(prefab, position, rotation, parent)`, not `Instantiate` followed by `SetParent` and position writes (each write is another transform change). It saves roughly 10-30% per object, so it matters at hundreds of spawns per frame; one probe version showed the opposite, so treat the gain as likely, not certain ([numbers](../../numbers/spawning.md#instantiate)). Pooling, which removes the instantiation, is the larger lever.
- **No `AddComponent` in per-frame spawning**: Unity checks for duplicate and required components on every call; `new GameObject` plus three `AddComponent` calls cost about 1.2x `Instantiate` of a template with the same components (mobile not measured; [numbers](../../numbers/spawning.md#instantiate)). Adding components at setup or occasionally is fine; spawn per frame from a pool or a prefab that already has the components configured.
- **Heavy `Awake`, `OnEnable` or `Start` on the prefab** runs for every new object: [keep start-up light](lifecycle.md#start-up-keep-awake-onenable-and-start-light).

## Popups and other UI

Don't toggle an entire UI tree with `SetActive` every frame: it triggers a rebuild and `OnEnable` each time (`Awake` only on the first activation). Hide it with the Canvas or a CanvasGroup instead. The `SetActive` calls of the example above are for world objects; before you hide or pool popups, damage numbers or list rows, read [hiding views in uGUI](ugui.md#hide-a-view) or [hiding and pooling in UI Toolkit](ui-toolkit-lists.md#hiding-what-each-approach-keeps).

## Factory, builder or flyweight

| Situation | Pattern | Discipline |
|------|------|------|
| Complex creation (multi-step, dependency resolution, assembly from config) | **Factory / Builder** | Only when the creation logic itself is worth encapsulating; a `PlayerFactory.Create()` that merely wraps `new Player()` and does nothing else should be deleted |
| Many similar read-only objects (config rows, atlas frames) | **Flyweight** | Share the immutable part, externalize the mutable part; fundamentally a space optimization, see [space discipline](data-layout.md#pools-caches-and-other-memory-that-stays) |
| Constructors with many optional parameters | **Builder or named arguments** | In C#/Java use a Builder at ≥5 parameters or when there are mutually exclusive groups; the produced object must be immutable (eliminating temporal coupling, see [coupling criteria](systems.md#dependencies-who-may-reference-whom) item 6) |

- **Things that must match** (model, sounds, stats of one enemy family) are fields of one definition asset, not separate choices.
- **No builder for GameObjects**: use a prefab or prefab variant. `AddComponent` runs `Awake` immediately, before the builder has set anything; if code must add a component, pass the values through [`Init`](shared-access.md#init-for-components-created-by-code).

## Open only if

- you need a temporary list, dictionary, array or byte buffer, or build the project's pool API: [collection pools and buffers](collection-pools.md)
- hundreds of projectiles, enemies or effects move, tick or deal area damage: [many objects](many-object-gameplay.md)
- the pooled object is a particle effect: [playback, completion and pooling](../particle-authoring/lifecycle.md)
- objects must live across scene changes, or you load scenes: [scenes](scenes.md)
- the spawned things are entities: [ECS systems](ecs.md#spawning-destroying-command-buffers)
