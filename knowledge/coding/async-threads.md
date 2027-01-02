# Async code and threads: async/await, UniTask, Awaitable, Task, cancellation, parallel loops

Read this whole page before you write the code. It applies to `async` methods (loading, web requests, waits in game logic, long sequences with a result), to `Task`, `ValueTask`, `Awaitable`, UniTask, `CancellationToken` and timeouts (`CancelAfter`), and to work on other threads (`Task.Run`, `Parallel.For`, `Thread`). Delays, timers and coroutines: [timers and events](timers-events.md) too. Numeric work over many elements: [jobs](burst-jobs.md).

## Which async type

- **UniTask (Cysharp, Unity 2018.4+) is the pick**: 0 B when awaited ([except on IL2CPP for a call that completes within one frame](#rules-for-unitask)), PlayerLoop-driven, 25-36x faster than `Awaitable` per synchronous completion, 3x per suspend-resume ([numbers](../../numbers/async.md#unitask-against-awaitable)).
- **`Awaitable` (Unity 6+, pooled) only where it decides**: no idle per-frame cost, fewer bytes per dropped result, 0 B per same-frame resume on IL2CPP. `BackgroundThreadAsync()` (not pooled) and `MainThreadAsync()` switch threads.
- **.NET `Task`**: Unity APIs are generally not thread-safe (main thread only, Mono and IL2CPP alike), so avoid .NET `Task` with them. For long-running async work, `Awaitable` is the more efficient alternative to `Task`; for short compute-heavy parallel work, jobs (can be Burst compiled).
- **Interfaces called often that usually complete at once**: [`ValueTask<T>`](#methods-that-usually-complete-at-once).
- **Waits per frame or for a time**: what a coroutine, UniTask and `Awaitable` cost there: [coroutine, UniTask or `Awaitable`](timers-events.md#coroutine-unitask-or-awaitable).

## Async work on Unity objects

Pass `destroyCancellationToken` (Unity 2022.2+; `Awaitable` needs 2023.1+ / Unity 6) to the awaits of a MonoBehaviour that must be interrupted when it is destroyed, so the work stops when the object is destroyed instead of touching a dead object:

```csharp
private async Awaitable BlinkAsync()
{
    await Awaitable.WaitForSecondsAsync(0.5f, destroyCancellationToken);
    // Not reached after destruction: the await throws OperationCanceledException.
    _renderer.enabled = false;
}
```

Let the `OperationCanceledException` end the method; don't catch-and-continue.

- **Decide what a second call does while the first still runs**, and write it in the method's doc comment. The same action again (a double click on Buy or Next map): ignore it. Other data (another map, another player's profile): the newest call wins, so cancel the first or start the newest when it ends, and never let an older result overwrite a newer one.
- **After every `await` that did not get the token, check that the object is still alive** (`this != null` / IsValid) before touching a Unity object, also when other awaits of the method got it. The object may already be destroyed after the await (leaving the table, switching scenes), which ends in an NRE. With UniTask: `GetCancellationTokenOnDestroy()`.
- **Never `async void` + `Task.Delay` for the timing logic of Unity objects.** Exceptions from async void have no receiver. `Task.Delay` ignores `Time.timeScale` and drifts out of sync with tween and animation durations, and it runs on Unity's `System.Threading.Timer` scheduler: `Task.Delay(1)` busy-spins a core, longer delays round up to the OS timer period (about 16 ms at the Windows default period, which another process can lower), and every timer firing re-sorts all live timers under one lock (24 ms per firing with 10,000 live timers, Mono x64).
- **Instead**: a coroutine + a cached Wait object + a destruction guard; `Awaitable.WaitForSecondsAsync`/`NextFrameAsync` or a frame-driven schedule; or UniTask + `GetCancellationTokenOnDestroy()`.
- **Waiting until a flag or state changes**: needs a timeout and a guard: [waiting for a condition](timers-events.md#waiting-for-a-condition).

## Cancellation and timeouts

- **The token has a cost**: it adds 48 B per `NextFrameAsync`/`EndOfFrameAsync` await (Mono x64), and one token passed to many pending awaits makes each cancellation scan every pending wait and throw one exception per cancelled await, so cancelling them together is O(n²): milliseconds with a few hundred, seconds with tens of thousands. Where the wait need not be interrupted, check `destroyCancellationToken.IsCancellationRequested` after the await instead, and keep the awaits few (one loop per system rather than one per object).
- Each cancel of a pending `NextFrameAsync` scans the frame queue and allocates 656 B; `CancellationTokenSource` registration slows with the live registrations on one source (0.5 µs with a few, 82 µs at 30,000). Both on Mono x64; IL2CPP runs the same IL, not measured.
- **UniTask**: a cancellation awaited in `try/catch` costs 288 B and 6.4 µs (Mono) or 368 B and 15.4 µs (IL2CPP), with `SuppressCancellationThrow` about 300 B and 1.3 µs.
- **Timeouts with `CancelAfter`, and `System.Threading.Timer`**: each timer creation or firing sorts all live timers on the scheduler thread: keep live timers, `CancelAfter` included, few (Mono x64, IL2CPP not measured; [numbers](../../numbers/threads.md#systemthreadingtimer)).
- **Exceptions in await chains**: a failure that crosses N awaiting `async` methods is thrown N times, once per level, with `Task` and `Awaitable` alike: each awaiter rethrows the exception stored in the task it awaited. Each level costs about 9-30 µs ([numbers](../../numbers/async.md#exceptions-in-await-chains)). Cancelling a token that deep chains await throws one `OperationCanceledException` per level per chain: keep such chains shallow, or check `IsCancellationRequested` and return a result instead of throwing.

## Rules for `Awaitable`

- **Await each `Awaitable` once**: instances return to their pool once awaited, so never await one twice or keep it after completion.
- `NextFrameAsync`/`EndOfFrameAsync` cost about 1.2-1.6 µs of managed work per await (Mono x64; IL2CPP runs the same IL, not measured): one loop per system, not one per object.
- **`BackgroundThreadAsync()`**: each switch from the main thread is a `Task.Run` copying the main-thread context, about 1 kB per round trip. An `async Awaitable` ending on a worker makes the main thread allocate a new box and `MoveNext` delegate (72 + 128 B) per call: switch back before it ends. Fine for coarse work; for frequent switches use jobs or a minimal thread-pool awaiter. Example and limits: [background threads](main-thread-slicing.md#background-threads).

## Rules for UniTask

- **Awaited calls cost 0 B in steady state**, except on IL2CPP with the shipped deferred-runner workaround: each call that completes within one frame takes a new runner, pooled only at the next PlayerLoop step and then kept (UniTask 2.5.11, Windows x64 IL2CPP: 421 B per call in a Master player, 471-1,332 B in Development players; 0 B with the workaround compiled out by a package edit). On hot paths use `Awaitable` for such calls: 0 B.
- **Await the result or call `Forget()`**: a dropped `async UniTask` (never awaited, no `Forget()`) allocates 240 B per call on Mono, 376 B on IL2CPP.
- **Its pools** have no size limit by default, so a burst's peak stays pooled until capped with `TaskPool.SetMaxPoolSize` (3.3 MB on Mono and 5.4 MB on IL2CPP after a 10,000-call burst; [numbers](../../numbers/async.md#unitask-against-awaitable)).
- **Idle cost**: the 33 injected PlayerLoop systems cost about 20-26 µs (Mono) and 10 µs (IL2CPP) per idle frame in 6000.6.11f1, 2-3 µs with the `Minimum` set. In 6000.7.1f1 they cost 10.6 µs (Mono), 9.9 µs (IL2CPP) and 6.3 µs (CoreCLR), `Minimum` set not timed. `Awaitable` costs nothing per idle frame.

## Methods that usually complete at once

- **`ValueTask<T>`** for high-frequency interfaces that usually complete synchronously, avoiding the `Task` allocation (await it exactly once). `async ValueTask<T>` saves only the synchronous-completion allocation (about 80-97 B per `async Task<T>` call for results outside the task cache) and is then about 2x faster on Mono and 2.7x on IL2CPP Master ([numbers](../../numbers/async.md#methods-that-complete-at-once)).
- Once it suspends it allocates like `async Task<T>`: Unity's builder does not pool, and a pooling builder needs C# 10's method-level attribute. So add a non-async fast path: a non-async wrapper that checks `IsCompletedSuccessfully` and calls an async local function only on the slow path is at least 3x faster than `async ValueTask<T>` when the call completes at once.
- `ValueTask.CompletedTask` and `ValueTask.FromResult` are missing in 6.6: use `default` and `new ValueTask<T>(value)`.
- **Pooled sources**: use UniTask, which has done this layer. A hand-written pooled `IValueTaskSource` over Unity's `ManualResetValueTaskSourceCore<T>` (the .NET Core 3.0 code) posts a new `Tuple` per captured-context completion on the main thread; allocation-free needs completion on the main thread, consumed by an `async Awaitable` method with `ConfigureAwait(false)`.
- **Forwarding methods**: a method that only returns another method's task can return it directly instead of being `async` and awaiting it, which skips one state machine per layer (on the synchronous path, the `async Task<T>` allocation above). Keep `async`/`await` where the method has a `using`, a `try`/`finally` or code after the call (elided, the scope ends before the task does: a disposed client, a lock released early), and at entry points whose stack trace matters: an elided frame is missing from exception traces, and an exception thrown before the first `await` surfaces at the call instead of in the task. `Awaitable` forwarders not checked.
- **`Span<T>` in async methods**: a Span inside an async method won't compile: hoist the synchronous core into a non-async method that takes the Span, and leave only IO in the async shell.

## Parallel loops and threads

- **Per-frame data-parallel work**: `IJobFor`/`IJobParallelFor` with Burst ([jobs](burst-jobs.md)), not `Parallel.For` or `Task.Run`.
- **`Parallel` only for editor tools or offline work** (set `MaxDegreeOfParallelism`): it runs part of the loop on the calling thread (from the main thread it blocks the frame, and main-thread-only APIs or waits on the main thread fail or deadlock), allocates per call, competes with the job workers and hangs on the Web.
- **Task granularity**: if a unit takes <1 μs, chunk manually (`Partitioner.Create`), otherwise scheduling overhead dominates.
- **On Web there are no managed threads**: an awaited `Task.Run` never continues, without an error ([background threads](main-thread-slicing.md#background-threads)).

```csharp
// The correct form of a parallel loop:
Parallel.For(0, n, () => 0L,                            // thread-local state
    (i, _, local) => local + Work(i),
    local => Interlocked.Add(ref total, local));        // synchronize once, at the end
```

- Thread-count discipline: parallelism for CPU-bound work equals the physical core count (beyond that you're only buying context switches) only as a starting point: Unity 6.6 keeps one job worker per logical processor minus one by default ([job scaling](jobs-scheduling.md)) and on Android adapts the count at run time, big.LITTLE cores make core counts misleading, and AMD advises physical cores for gameplay only on Ryzen with 8 or more cores (all logical processors below that); outside Unity's main loop, use the Job System rather than starting your own threads (which fight the engine's worker threads).

## Data that several threads use

- **Counters and sums**: accumulate per thread locally and merge at the end, as above. A shared `Interlocked.Increment` is faster than `lock`, but cache-line ping-pong is still costly under contention.
- **Exclusive access**: `lock` is the default.
- **Read often, written rarely**: replace an immutable snapshot wholesale. Publish it with `Volatile.Write`, read it once into a local with `Volatile.Read`; a plain field or a plain "ready" flag can fail on ARM64 and in IL2CPP or Burst builds while it works in the Editor.
- Before you write any of these, read [data shared between threads](thread-sync.md).

## Open only if

- several threads read and write the same data (`lock`, `Interlocked`, `Volatile`, `ConcurrentDictionary`): [data shared between threads](thread-sync.md)
- long work must not block the frame but cannot be a job: [spread over frames and background threads](main-thread-slicing.md)
- parallel code is slower than expected and threads write next to each other: [false sharing](false-sharing.md)

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/scripting/coroutines-section/coroutines-analyzing, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/coroutines-section/coroutines, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/programming-distribute-work-threads, https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/mono
