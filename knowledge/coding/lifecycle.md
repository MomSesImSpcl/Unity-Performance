# Component lifecycle: Awake, OnEnable, OnDisable, OnDestroy, clean-up, destroyed objects, timeouts

Read this whole page before you write the code. It applies to nearly every `MonoBehaviour`, and to every class that subscribes to an event, starts something (coroutine, tween, timer, request, async wait), borrows something (pool object, buffer) or registers with a manager. Also for null checks on Unity objects (`== null`, `?.`, `is null`), a `MissingReferenceException` after `Destroy` or a scene change, work in `Awake` and `Start`, `switch` defaults, and network or login code that keeps a message, response or config in a field. Structure, names and documentation of the class: [new class](new-class.md).

## Undo everything you start

- **[HARD RULE]** Every subscription has a matching unsubscription (OnEnable/OnDisable); every borrowed or started thing (pool object, coroutine, tween, timer) is returned or stopped on completion, abort, repeat trigger and host destruction.
- **[HARD RULE]** Anything tracked by a manager, pool or registry stays correct when it is destroyed outside the API (direct `Destroy`, scene unload): unregister in `OnDestroy`. Objects that must call back into their manager get the reference when they're spawned or created, not through a global lookup.
- Who destroys or releases a spawned object: [the owner, never the object itself inside a trigger or collision callback](spawning.md#the-owner-releases-or-destroys).
- What stops a coroutine, and what does not: [coroutines](timers-events.md#coroutines-and-other-waits).

## Destroyed objects and late callbacks

- **[HARD RULE]** Callbacks that can outlive their host check liveness on their first line. After an `await` too: [async work on Unity objects](async-threads.md#async-work-on-unity-objects).
- **[HARD RULE]** No `?.` or `??` on `UnityEngine.Object`, and no C# 9 `is null`/`is not null` where a destroyed object must count as null: like `?.` and `??` they test only the C# reference, so a destroyed object reads as not null; use `== null` or the implicit bool conversion.
- **[HARD RULE]** Tap-triggered requests need in-flight protection that resets on success and failure.

## Timeouts and delayed calls: generation guard

For request-response timeout fallbacks, DelayCall, room-entry and loading timeouts, and wait coroutines that can be triggered repeatedly. A one-shot timeout or delay closure with no generation guard and no cancellation on the success path has three symptoms: (1) after success, the timeout closure still lives out its full duration, holding captured references; (2) a new round of the same operation and the old closure contaminate each other — the old timeout fires with old arguments and wrongly fails the new operation; (3) repeated triggering stacks multiple wait coroutines/tasks that all release the instant the condition is met (duplicate protocol sends, duplicate callbacks).

- **Generation guard**: an incrementing seq captured by the closure; on firing, ignore it if it doesn't match the current one.
- **Explicitly cancel** the timeout closure on the success path (Cancel/Dispose).
- **One handle per class of wait**: stop the previous one before starting a new one (cache the Coroutine/CTS in a field).
- **Requests dropped because one is already running**: "mutual exclusion by msgId silently dropping subsequent requests" leaves taps with no feedback. Mutual-exclusion drops must give UI feedback or become overwrite semantics.

## Start-up: keep Awake, OnEnable and Start light

Don't run heavy work (bulk instantiation, large data parsing, network or file I/O) in `Awake`, `OnEnable` or `Start`: it all runs before the first frame is shown and becomes one long freeze. Do the minimum there, then continue after the first frame (`await Awaitable.NextFrameAsync(destroyCancellationToken)` or a coroutine `yield return null`) and spread the rest across frames or the loading screen.

- Order of `Awake` and `Start`: [event functions](timers-events.md#unity-event-functions).
- Slow system calls (device ID, clipboard, file access) in these frames: [crowded frames](unity-api-calls.md#system-calls-on-crowded-frames).

## Empty callbacks

- **Delete empty Unity callbacks** (`Update`, `LateUpdate`, `FixedUpdate`, ...). An empty body still costs a native-to-managed call per object per frame. Test-only callbacks go inside `#if UNITY_EDITOR`. At scale: [one manager loop](timers-events.md#many-objects-that-update-every-frame).
- Deleting is safe for per-frame callbacks and empty `Start`/`Awake`, but some messages change engine behaviour by existing: an empty `OnAnimatorMove` suppresses root motion (`Animator.applyRootMotion` has no effect while a script implements it). Check a message's semantics before bulk-applying Rider's `Unity.RedundantEventFunction` quick fix.

## Static fields and events

- **[HARD RULE]** With domain reload off, static fields, static events and cached singletons keep their values from one play session to the next. It may be on or off: new 6000.7 projects start with it off, an upgraded project keeps its setting; check Project Settings > Editor > Enter Play Mode Settings. So every static that holds session state is reset: [how](static-state.md#reset-session-state). Read that page before you add a static field, static event or singleton.
- After Play Mode exits, nothing may survive: no static state, no `DontDestroyOnLoad` objects, no running tasks or subscriptions to static events.

## Large data kept alive by a field

Don't store an entire network message or large data object in a member field when only one or two scalars from it are ever read afterwards (keeping the login response or a full config push in a field just to check a bool). The large object lingers for the host's lifetime and can't be collected (and may also block the message object pool from recycling); the heap rarely shrinks (the collector returns only whole free blocks unused for 6 collections, and only where it is built with `USE_MUNMAP`: IL2CPP; Mono not checked), and this kind of retention directly raises the lifetime water level.

- Extract the scalars you need into their own fields immediately after consumption and null the large object reference.
- Audit method: for every message type stored in a field, ask "what am I actually reading out of this whole object?"

## Errors and unexpected values

- **[HARD RULE]** Errors are never silent: no empty `catch`, no logging-and-continuing into a bad state.
- **[HARD RULE]** Every `switch` has a `default` that logs an error or throws on an unexpected value, even when the cases cover every current value: a value added or cast later must not fall through silently. Not on hot paths: there, `Debug.Assert` or a `[Conditional]` log ([zero alloc: logging](garbage.md#log-calls)).

## Open only if

- you add a static field, static event, singleton or cache, or code that runs at start-up: [static state](static-state.md)
- you create, pool or destroy objects: [spawning](spawning.md)
- you load scenes or keep services alive across scene changes: [scenes](scenes.md)
- you use `Update`, coroutines, timers or events: [timers and events](timers-events.md)
- you look up components, tags or the camera: [Unity API calls](unity-api-calls.md)
