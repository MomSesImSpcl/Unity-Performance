## Coroutine cost and lifetime

Cached yields and Awaitable: [Coroutines and async](coroutines-async.md).

- **Where cost sits**: the code up to the first `yield` runs inside `StartCoroutine`; the rest runs from `DelayedCallManager` in the main loop. Start-up allocates fixed overhead plus the compiler-generated iterator object: one per call of the iterator method, whatever its locals (every local becomes a field of it).
- **Fewer, longer coroutines**: combine operations into the fewest coroutines. Nested coroutines read better but cost more memory (the coroutine tracks objects). Prefer one long-lived coroutine looping on `yield return null` over starting new ones repeatedly.
- **Per-frame coroutine that never waits on long work**: `Update` or `LateUpdate` performs better.
- **Not threads**: synchronous work in a coroutine blocks the main thread. Use jobs or `async`/`Awaitable` for off-thread work.
- **Stopping**: a coroutine stops when its GameObject becomes inactive in the hierarchy (`activeInHierarchy` false, so deactivating a parent stops it too) or the MonoBehaviour is destroyed, and does not resume on reactivation: restart it in `OnEnable` if it must survive. `enabled = false` neither stops nor pauses it (6000.6.11f1 Editor Play mode). While running it holds references to its owner and captured variables until it ends: call `StopCoroutine`/`StopAllCoroutines` to avoid leaks.
- **Awaitable in coroutines**: `yield return Awaitable.WaitForSecondsAsync(...)` works instead of `new WaitForSeconds`; yielding a generic `Awaitable<T>` from a coroutine is not supported.
- **Awaitable is pooled**: an instance returns to its pool once awaited, so await each one exactly once and never keep it after completion ([Coroutines and async](coroutines-async.md)).
- **Threads, Mono and IL2CPP alike**: Unity APIs are generally not thread-safe (main thread only), so avoid .NET `Task` with them. For long-running async work, `Awaitable` is the more efficient alternative to `Task`; for short compute-heavy parallel work, jobs (can be Burst compiled).
- **Edit mode**: coroutines run there only with `[ExecuteInEditMode]`/`[ExecuteAlways]`; the loop is less regular. Use the Editor Coroutines package for editor tools.
- **Profile** with Deep Profiling to see every script call; inspect in the CPU Usage module.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/scripting/coroutines-section/coroutines-analyzing, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/coroutines-section/coroutines, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/programming-distribute-work-threads, https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/mono
