# Numbers: async methods, UniTask, Awaitable

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Unity 6.6 Windows x64 players, i7-5930K.

## Methods that complete at once

- **`ValueTask<T>`**: `async ValueTask<T>` saves only the synchronous-completion allocation: 0 B against about 80 B per `async Task<T>` call on Mono and 97 B on IL2CPP Master (results outside the task cache), 163 against 324 ns on Mono and 107 against 292 ns on IL2CPP Master.
- A non-async wrapper that checks `IsCompletedSuccessfully` and calls an async local function only on the slow path costs 47 ns on Mono and 25 ns on IL2CPP Master.

## UniTask against Awaitable

- UniTask was 25-36x faster than `Awaitable` per synchronous completion and 3x per suspend-resume (6.7 players).
- UniTask is the pick: a synchronous completion costs 33 / 39 ns against 832 / 1,412 ns with `Awaitable` (6000.7.1f1 Mono / IL2CPP Master players); `Awaitable` allocates less per dropped result (111 against 238 / 406 B) and nothing per same-frame resume, where UniTask allocates 421 B on IL2CPP ([coroutines and async](../knowledge/coding/async-threads.md)).
- **What Awaitable pooling does not remove** (Mono x64; IL2CPP runs the same IL, not measured): a cancellable token adds 48 B per await; `NextFrameAsync`/`EndOfFrameAsync` cost about 1.2-1.6 µs of managed work per await; each cancel of a pending `NextFrameAsync` scans the frame queue and allocates 656 B, so mass cancellation is quadratic (cancelling 100,000 pending `WaitForSecondsAsync` at once took 99-248 s in Mono and IL2CPP players); `CancellationTokenSource` registration slows with the live registrations on one source (0.5 µs with a few, 82 µs at 30,000).
- **`BackgroundThreadAsync()`**: each switch from the main thread is a `Task.Run` copying the main-thread context, about 1.0-1.1 kB per round trip in Mono and IL2CPP Master players (`MainThreadAsync()` back adds about 0 B).
- A dropped `async UniTask` (never awaited, no `Forget()`) allocates 240 B per call on Mono, 376 B on IL2CPP; its pools have no size limit by default, so a burst's peak stays pooled until capped with `TaskPool.SetMaxPoolSize` (10,000 runners, 3.3 MB on Mono and 5.4 MB on IL2CPP after a 10,000-call burst); a cancellation awaited in `try/catch` costs 288 B and 6.4 µs (Mono) or 368 B and 15.4 µs (IL2CPP), with `SuppressCancellationThrow` about 300 B and 1.3 µs; the 33 injected PlayerLoop systems cost about 20-26 µs (Mono) and 10 µs (IL2CPP) per idle frame, 2-3 µs with the `Minimum` set.

## Exceptions in await chains

Each level cost 14.8 µs on Mono and 24.6 µs on IL2CPP with `Task`, 9.3 and 29.4 µs with `Awaitable`; a 20-deep failing chain 0.19-0.58 ms (6000.7.1f1 Windows x64 players, i7-5930K).
