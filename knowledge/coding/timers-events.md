# Code that runs every frame, later or when something happens: Update, timers, coroutines, events

Read this whole page before you write the code. It applies to `Update`, `LateUpdate` and `FixedUpdate`, to timers, cooldowns of abilities and weapons, delays, fire rates, waves, fades and other effects over time (`StartCoroutine`, `WaitForSeconds`, `yield return`, `Invoke`, `InvokeRepeating`), and to code that tells other objects that something happened (`event`, `Action`, `UnityEvent`, `AddListener`, event bus, observer). Projectiles, area damage, burning or slowed enemies, turrets: read [many objects](many-object-gameplay.md) too. `async` methods: read [async and threads](async-threads.md) too.

## Which form to use

- **The same work for hundreds of objects or more every frame** (units, bullets, buffs, their timers): one [manager loop](#many-objects-that-update-every-frame), not an `Update` or a coroutine per object. Projectiles: already from [a few dozen](many-object-gameplay.md).
- **One object, every frame**: `Update` or `LateUpdate`. They perform better than a per-frame coroutine that never waits on long work.
- **A delay or a sequence of steps**: a [coroutine with a cached wait](#coroutines-and-other-waits), or an `async` method where you need a return value or exception propagation.
- **Others react when something happens**: an [event](#events), not a check every frame.
- **Expensive data that depends on values which change often**: a [dirty flag](#dirty-flag-recompute-once-after-many-changes).
- **A computation too long for one frame**: [spread it over frames or a background thread](main-thread-slicing.md), or a [job](burst-jobs.md).

## Many objects that update every frame

When thousands of MonoBehaviours each have their own Update, the engine→managed per-object call overhead adds up regardless of the function body: 0.1-0.2 ms per 1,000 behaviours per frame in Windows x64 release players, 20-80 times a manager loop ([numbers](../../numbers/update-loops.md#one-update-per-object)). Several milliseconds take roughly 15,000-30,000 behaviours on the measured desktop; mobile was not measured. Move objects that scale (units, bullets, buffs) to the **manager pattern**:

```csharp
// One UnitSystem.Update() that for-loops over List<Unit> calling unit.Tick(dt)
// Gains: a single cross-boundary call; can be spread across frames (1/N per frame);
// can be rate-reduced by distance; and can later be ported to a Job
```

- **Custom update manager pays off when** hundreds or thousands of per-frame callbacks exist, especially when many return at once (`if (!rareCondition) return;`). Not a one-size-fits-all fix (alternatives: ECS, [Player loop customizing](update-loops.md#player-loop-systems)).
- **Subscribe only while work is needed** (`Register` in `OnEnable` or when the condition becomes true, `Unregister` in `OnDisable` or when it ends). This saves the native-to-managed call and the per-frame check.
- **Manager pitfall**: objects can unregister while the manager iterates its list: iterate backwards or defer the removal. In `OnDisable`, null-check the manager instance, as the manual's sample does.
- **Why many callbacks cost**: Unity keeps internal lists of objects to call. Enabling or disabling a MonoBehaviour adds or removes it. Each `Update`/`FixedUpdate`/`LateUpdate` crosses from native code into managed C#: small per call, large at hundreds or thousands of components.
- **Timers with the same interval on many objects**: give them different first delays, or they all fire in one frame. A group that starts together: `firstDelay = interval * index / count`; objects that start their own timers: [first delays](many-object-gameplay.md#many-timers-with-the-same-interval). Not when the timing is part of the design (damage exactly 0.5 s after the hit, a rhythm) or when the objects start one after another.
- Companion measures: stop updating invisible objects (`OnBecameVisible`/`OnBecameInvisible` where every target has a renderer, they count every camera; else a `CullingGroup` or your own visibility check); time-slice low-priority logic; set `Application.targetFrameRate` explicitly (mobile defaults to 30). How: [visibility for many objects](update-loops.md#visibility-for-many-objects), [lower rate](main-thread-slicing.md#lower-rate).

## Unity event functions

- **Implement only callbacks you need**: an `OnGUI` method, even empty, on any object adds IMGUI processing to every frame. An empty `Update` still costs its call per object and frame.
- **Put physics code in `FixedUpdate`**; use `LateUpdate` only for work that must follow all `Update` calls and animation (camera follow, head look-at).
- **Awake/Start order**: all `Awake` calls finish before the first `Start`; order between objects is arbitrary.
- **Instantiate cost**: prefabs with many MonoBehaviours instantiate slower because `Awake` and `OnEnable` run on each.

## Which clock: `Time.time`, `unscaledTime`, `timeAsDouble`

- **Pause and slow motion**: `Time.time`/`deltaTime` follow `timeScale`. `unscaledTime`/`unscaledDeltaTime` ignore scale and caps (`Time.maximumDeltaTime`): use them for work that keeps full speed during slow motion, such as UI interaction animation ([frame time](frame-time.md)).
- **Long-running time**: keep frame counters and ticks in `int` or `long` and long-running time in `double` (`Time.timeAsDouble`), not `float`. Why, and comparing floats: [float precision](frame-time.md#float-precision).

## Coroutines and other waits

```csharp
// ✗ while(true){ yield return new WaitForSeconds(0.1f); }   // allocates every iteration
// ✓ Cache it: var wait = new WaitForSeconds(0.1f); while(true){ yield return wait; }
// The same goes for yield return 0 and new WaitForEndOfFrame(); yield return null allocates nothing
```

- **`WaitForSecondsRealtime`**: cache it only per coroutine. It keeps per-wait state, so coroutines that wait at the same time must not share one instance.
- **Fewer, longer coroutines**: combine operations into the fewest coroutines. Nested coroutines read better but cost more memory (the coroutine tracks objects). Prefer one long-lived coroutine looping on `yield return null` over starting new ones repeatedly.
- **Where cost sits**: the code up to the first `yield` runs inside `StartCoroutine`; the rest runs from `DelayedCallManager` in the main loop. Start-up allocates fixed overhead plus the compiler-generated iterator object: one per call of the iterator method, whatever its locals (every local becomes a field of it).
- **Not threads**: synchronous work in a coroutine blocks the main thread. Use jobs or `async`/`Awaitable` for off-thread work. How: [long work without jobs](main-thread-slicing.md).
- **Stopping**: a coroutine stops when its GameObject becomes inactive in the hierarchy (`activeInHierarchy` false, so deactivating a parent stops it too) or the MonoBehaviour is destroyed, and does not resume on reactivation: restart it in `OnEnable` if it must survive. `enabled = false` neither stops nor pauses it (6000.6.11f1 Editor Play mode). While running it holds references to its owner and captured variables until it ends: call `StopCoroutine`/`StopAllCoroutines` to avoid leaks.
- **Restarted or cancelled waits**: stop the previous wait before you start a new one (keep the `Coroutine` or `CancellationTokenSource` in a field), and cancel a timeout when the operation succeeds. Otherwise the old wait fires into the new round: [generation guard](lifecycle.md#timeouts-and-delayed-calls-generation-guard).
- **Not `async void` with `Task.Delay`** for the timing of Unity objects: it ignores `Time.timeScale`, the object may already be destroyed after the await, and exceptions have no receiver. Coroutine + a cached Wait object + a destruction guard, or the forms in [async work on Unity objects](async-threads.md#async-work-on-unity-objects).
- **Edit mode**: coroutines run there only with `[ExecuteInEditMode]`/`[ExecuteAlways]`; the loop is less regular. Use the Editor Coroutines package for editor tools.

### Coroutine, UniTask or `Awaitable`

- UniTask and `Awaitable` both add what coroutines lack, return values and exception propagation. UniTask is the pick for async code, `Awaitable` only where it decides ([which async type](async-threads.md#which-async-type)).
- **Per-frame waits** (Unity 6.6 Mono and IL2CPP players, all 0 B in steady state): `Awaitable.NextFrameAsync` costs 2-5x a coroutine `yield return null`, UniTask `NextFrame`/`DelayFrame` about the same as the coroutine, `UniTask.Yield` least. For long waits a pending `Awaitable.WaitForSecondsAsync` or `WaitForSeconds` costs nothing measurable per frame, a pending `UniTask.Delay` about 40-50 ns.
- **Awaitable in coroutines**: `yield return Awaitable.WaitForSecondsAsync(...)` works instead of `new WaitForSeconds`; yielding a generic `Awaitable<T>` from a coroutine is not supported.
- **Await each `Awaitable` once**: an instance returns to its pool once awaited, so await each one exactly once and never keep it after completion.

### Thousands of coroutines that take a step every frame: own sequence runner

The cost of coroutines is in the steps, not in the waits. 10,000 coroutines that wait half a second cost less per frame than the noise of the test (0.05 ms), 10,000 with a step in every frame 4.0 / 5.1 ms; the runner below does those in 0.065 / 0.032 ms (IL2CPP / CoreCLR). Starting one costs 0.71 / 4.1 µs and 441 B as a coroutine, 0.057 / 0.025 µs and 24 B there (bytes: CoreCLR). ([numbers](../../numbers/timers.md))

- **Thousands that only wait** (`WaitForSeconds`): coroutines are fine.
- **Hundreds or more that take a step in each frame**, all doing the same: [one loop over data](#many-objects-that-update-every-frame).
- **Hundreds or more that take a step in each frame, each with its own sequence** (scripted enemies, bullet patterns, many little scenes): iterators that yield the seconds until their next step, run by one loop.

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

/// Runs iterators that yield the seconds until their next step. One instance, ticked from one Update.
public sealed class Sequences
{
    struct Entry { public double Due; public IEnumerator<float> Steps; public int Id; }   // Id 0: stopped

    Entry[] entries = new Entry[64];
    int count, lastId;

    public int Count => count;

    /// First step in the next Tick. The number is for Stop.
    public int Run(IEnumerator<float> steps, double now)
    {
        if (count == entries.Length) Array.Resize(ref entries, count * 2);
        entries[count++] = new Entry { Due = now, Steps = steps, Id = ++lastId };
        return lastId;
    }

    public void Stop(int id)
    {
        for (int i = 0; i < count; i++)
            if (entries[i].Id == id) { entries[i].Id = 0; entries[i].Due = 0; return; }   // Tick takes it out: Stop may be called by a step
    }

    public void Tick(double now)
    {
        for (int i = count - 1; i >= 0; i--)
        {
            if (now < entries[i].Due) continue;
            IEnumerator<float> steps = entries[i].Steps;
            bool more = false;
            try { more = entries[i].Id != 0 && steps.MoveNext(); }
            catch (Exception e) { Debug.LogException(e); }
            if (more && entries[i].Id != 0) { entries[i].Due = now + steps.Current; continue; }
            entries[i] = entries[--count];
            entries[count] = default;
            try { steps.Dispose(); }                                                    // runs finally and using of a stopped sequence
            catch (Exception e) { Debug.LogException(e); }
        }
    }
}
```

```csharp
IEnumerator<float> Blink(SpriteRenderer body)
{
    for (int i = 0; i < 6 && body != null; i++) { body.enabled = !body.enabled; yield return 0.1f; }
}
```

- Yield 0 for the next frame. For real time call `Tick` with `Time.unscaledTimeAsDouble`.
- **A sequence does not end with its GameObject**, unlike a coroutine: test the object after each `yield`, as above, or `Stop` it in `OnDisable` by the number that `Run` returned.
- An exception ends only its own sequence.
- A sequence that starts another and waits for it: yield from it in a loop (`while (inner.MoveNext()) yield return inner.Current;`).

### Waiting for a condition

- **Every polling wait needs a timeout and an invalidation guard** (`while(!cond) await Delay/yield`, where cond depends on normalizedTime or a flag set by a callback). Without them it can run forever: the object gets destroyed (an NRE inside the lambda swallowed by the Task), normalizedTime freezes once the Animator is disabled, OnComplete never arrives after a tween is Killed. The condition is never satisfied and the loop spins every N ms until the process exits.
- **Audit every wait point for "paths on which the condition is never satisfied"**; wrap it in a uniform waiting utility with three pieces: a null check, an enabled/activeInHierarchy check, and a timeout fallback.
- Where it can be event-driven (TaskCompletionSource, Animation Event, an OnComplete callback), don't poll.

## Events

### Which mechanism

- **Code to code** [DEFAULT]: `event Action` / `Action<T>`; a custom delegate type only for signatures `Action<T>` cannot express (`ref`/`in`/`out` parameters, `Span<T>` or another ref struct).
- **Frequent events, listeners rarely change**: a cached `Action` (the delegate kept in a field), the fastest publish on Mono and IL2CPP ([numbers](../../numbers/events.md#publish-and-subscribe)), but a subscribe or unsubscribe that leaves two or more listeners allocates 176 B or more.
- **Frequent events, listeners come and go**: pattern A below: 0 B per subscribe and unsubscribe, but a publish costs 1.6-3x as much as with the `Action`. In the CoreCLR player pattern A also publishes faster than the `Action` at 8 and 64 listeners.
- **`UnityEvent`** [DEFAULT]: only where a designer wires the response in the Inspector, not on per-frame paths. What it adds over a C# event ([costs](../../numbers/events.md#unityevent)): a liveness check before each listener whose target is a `UnityEngine.Object`; Inspector listeners built by reflection on the first invoke and after any change (a possible hitch); Inspector listeners with a static argument box value types on every invoke; `AddListener`/`RemoveListener` allocate and rebuild the list. It matters for many invokes per frame or often-changing listener sets. With runtime listeners (`AddListener`) `UnityEvent<int>.Invoke` allocates nothing per call but cost 4-6.5x a cached `Action<int>` ([numbers](../../numbers/events.md#unityevent)); persistent Inspector listeners not measured.
- **Library**: [R3](data-libraries.md#event-streams-r3) `Subject`, the fastest library publish on IL2CPP at 1-64 listeners, with 127 B per subscription; MessagePipe publishes faster on Mono and on CoreCLR at 8-64 listeners.
- **Commands that need ordering or interceptors**: VitalRouter 2.8.0 (MIT) is a command router, not a faster event bus: on IL2CPP a publish was slower than R3's at 0-10 subscribers and faster only at 100. One interceptor, `Sequential` or `Drop` ordering allocates 24-32 B per publish, `Switch` 280-612 B.
- **Event queue**: when one event would make many objects react at once (a thousand sounds), queue the events and play them back over time or drop the surplus (e.g. a cap on concurrent sounds) with a command buffer.
- **Logic/presentation split**: game logic writes facts into a buffer, queue or bus that the presentation layer reads; one bus per purpose (audio, VFX, UI), never one bus for everything.
- **A listener that throws stops every listener after it**, and the rest of the method that raised the event. So change your own state completely before you raise. For a bus shared by unrelated systems, keep the listeners in a list and call each inside `try`/`catch` with `Debug.LogException`; not for events that run per frame.
- **An event says what happened** (`UnitDied`), it is not an order: [module communication](systems.md#direct-call-event-or-mediator).

### Subscribe and unsubscribe

C# `event` / `Action` multicast allocates whenever a `+=` or `-=` leaves two or more subscribers: each builds a new multicast delegate and its invocation array (176-193 B on Mono, 209-211 B on IL2CPP Master), while with the delegate cached in a field the first `+=` and a `-=` down to one or zero subscribers allocate nothing. A method group (`p.E += s.M`) adds a new delegate (128 B Mono, 145 B IL2CPP Master) to every `+=` and every `-=`, so cache the delegate for both. Lambda capture adds a closure on top. Every `+=` has its `-=` (`OnEnable`/`OnDisable`).

### Patterns without allocations

```csharp
// A. Interface callback + pre-allocated list (most general):
public interface IDamageListener { void OnDamage(in DamageEvent e); }
// Subscribers implement the interface; the bus holds a List<IDamageListener> (pooled);
// Broadcast: a for loop calling the interface directly — no delegates, no boxing;
// unsubscribe by iterating in reverse or deferring removal.

// B. Struct messages + a generic static channel (the type is the route, so even the lookup disappears):
public static class Channel<T> where T : struct {
    static readonly List<IChannelListener<T>> listeners = new(64);
    public static void Add(IChannelListener<T> listener) => listeners.Add(listener);          // OnEnable
    public static void Remove(IChannelListener<T> listener) => listeners.Remove(listener);    // OnDisable
    // Backwards, so that a listener may remove itself during the call.
    public static void Publish(in T msg) { for (int i = listeners.Count - 1; i >= 0; i--) listeners[i].On(in msg); }
}

// C. When a delegate is unavoidable: cache it in a field — allocated once, reused for life.
//    Turn capture needs into explicit (target, state) parameters — a static lambda plus
//    a generic state avoids the closure:
RunDeferred(static (self, dmg) => self.Apply(dmg), this, damage);

// D. Lockstep / heavy systems: a ring command queue — struct commands written into a ring buffer,
//    dispatched by a switch on the consuming side; zero objects along the whole chain,
//    and naturally recordable for replay (a lockstep necessity).
```

- **Struct events**: a `readonly struct` by `in` pays for calls that are not inlined, from 16 B on Mono (8 B with `float` fields), from 32 B in Burst 2.0.0, only at 64 B on IL2CPP; smaller gain nothing ([sizes](garbage.md#extension-methods-and-helpers-that-hot-code-calls)).
- **Unsubscribing during a publish**: the loop in B runs forwards, so there too iterate in reverse or defer the removal if a listener can unsubscribe while it is called.
- Pattern B's static listener list keeps its subscribers across Play sessions when domain reload is off: reset it ([static reset without domain reload](static-state.md)).
- **Pattern C's deferred call** stored as a generic struct (`Action<TState, TArg>`, state, argument) in an array allocates nothing per raise but was slower than a cached `Action` and than `UnityEvent` ([numbers](../../numbers/events.md#deferred-calls)); use it only where deferral is the point.
- Lambdas, method groups and comparers elsewhere: [delegates](delegates.md).

## Dirty flag: recompute once after many changes

- **Dirty flag**: expensive derived data (bounding boxes, sorted lists, UI layout) is recomputed only after the source changes *and* when it is actually read; this pays when the source changes more often than the result is read and recomputing is expensive. The recommended default for UI refresh is **data changes → mark dirty → flush once at the end of the frame**, not a refresh on every assignment. For per-element data pick by change rate: recompute everything when most elements change or the work per element is tiny; keep a dirty list of indices when few change; keep a running total when the result can be updated incrementally. A per-element flag scanned every frame never won clearly in Windows x64 Mono and IL2CPP Master players, IL2CPP Release not timed ([figures](loops.md#results-that-can-be-reused)).
- Beyond UI: load or unload a world sector only when its flag says the player crossed its distance threshold; recompute a path only when an obstacle or the target moved; move a formation's units only after the formation is marked dirty. Cost: state lags until the flush, so a reader that needs the current value flushes first.

## Open only if

- hundreds of towers, projectiles or enemies, damage over time, area damage: [many objects](many-object-gameplay.md)
- you write `async` methods, cancel waits or use threads: [async and threads](async-threads.md)
- you skip work for objects off screen (`CullingGroup`), convert many points with a Transform, activate many GameObjects at once or add systems to the Player loop: [update loops in detail](update-loops.md)
- movement after a hitch, slow motion or the `FixedUpdate` rate matter: [frame time](frame-time.md)
- an object has states or the player can undo steps: [state machines and commands](state-machines.md)

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/scripting/managing-update-order/events-per-frame-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/managing-update-order/event-functions, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/managing-update-order/player-loop-customizing

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/scripting/coroutines-section/coroutines-analyzing, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/coroutines-section/coroutines, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/programming-distribute-work-threads, https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/mono
