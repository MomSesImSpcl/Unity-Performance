### 7. Coroutines and async

```csharp
// ✗ while(true){ yield return new WaitForSeconds(0.1f); }   // allocates every iteration
// ✓ Cache it: var wait = new WaitForSeconds(0.1f); while(true){ yield return wait; }
// The same goes for yield return 0 and new WaitForEndOfFrame(); yield return null allocates nothing

// The async pick: UniTask (Cysharp, Unity 2018.4+): 0 B when awaited, PlayerLoop-driven,
// 25-36x faster than Awaitable per synchronous completion, 3x per suspend-resume (6.7 players).
// Awaitable (Unity 6+, pooled) only where it decides: no idle per-frame cost, fewer bytes per
//           dropped result, 0 B per same-frame resume on IL2CPP; BackgroundThreadAsync()
//           (not pooled) and MainThreadAsync() switch threads. A coroutine may yield return
//           an Awaitable, but not an Awaitable<T>.
// Both add what coroutines lack, return values and exception propagation; per frame,
// UniTask.Yield costs less than a coroutine's yield, Awaitable.NextFrameAsync more
```

Costs in 6.6, per await or call:

- **Await each `Awaitable` once**: instances return to their pool once awaited, so never await one twice or keep it after completion.
- **What Awaitable pooling does not remove** (Mono x64; IL2CPP runs the same IL, not measured): a cancellable token adds 48 B per await; `NextFrameAsync`/`EndOfFrameAsync` cost about 1.2-1.6 µs of managed work per await; each cancel of a pending `NextFrameAsync` scans the frame queue and allocates 656 B, so mass cancellation is quadratic (cancelling 100,000 pending `WaitForSecondsAsync` at once took 99-248 s in Mono and IL2CPP players); `CancellationTokenSource` registration slows with the live registrations on one source (0.5 µs with a few, 82 µs at 30,000).
- **`BackgroundThreadAsync()`**: each switch from the main thread is a `Task.Run` copying the main-thread context, about 1.0-1.1 kB per round trip in Mono and IL2CPP Master players (`MainThreadAsync()` back adds about 0 B). An `async Awaitable` ending on a worker makes the main thread allocate a new box and `MoveNext` delegate (72 + 128 B) per call: switch back before it ends. Fine for coarse work; for frequent switches use jobs or a minimal thread-pool awaiter.
- **UniTask** (players): awaited calls cost 0 B in steady state, except on IL2CPP with the shipped deferred-runner workaround: each call that completes within one frame takes a new runner, pooled only at the next PlayerLoop step and then kept (471-1,332 B per call in Windows x64 IL2CPP Development players, UniTask 2.5.11; 0 B with the workaround compiled out by a package edit). A dropped `async UniTask` (never awaited, no `Forget()`) allocates 240 B per call on Mono, 376 B on IL2CPP; its pools have no size limit by default, so a burst's peak stays pooled until capped with `TaskPool.SetMaxPoolSize` (10,000 runners, 3.3 MB on Mono and 5.4 MB on IL2CPP after a 10,000-call burst); a cancellation awaited in `try/catch` costs 288 B and 6.4 µs (Mono) or 368 B and 15.4 µs (IL2CPP), with `SuppressCancellationThrow` about 300 B and 1.3 µs; the 33 injected PlayerLoop systems cost about 20-26 µs (Mono) and 10 µs (IL2CPP) per idle frame, 2-3 µs with the `Minimum` set.
- **Per-frame waits** (Mono and IL2CPP players, all 0 B in steady state): `Awaitable.NextFrameAsync` costs 2-5x a coroutine `yield return null`, UniTask `NextFrame`/`DelayFrame` about the same as the coroutine, `UniTask.Yield` least. For long waits a pending `Awaitable.WaitForSecondsAsync` or `WaitForSeconds` costs nothing measurable per frame, a pending `UniTask.Delay` about 40-50 ns.
