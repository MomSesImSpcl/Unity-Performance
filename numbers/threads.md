# Numbers: locks, SpinWait, Volatile, ConcurrentDictionary

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Unity 6.6 Windows x64 players, i7-5930K (6 cores, 12 threads).

## Locks

On IL2CPP all monitors share one process-wide free list, so 16 striped locks topped out at 3.4-4.4 million acquisitions per second across 6 or 12 threads, like one lock (Mono: 20 million).

## SpinWait

- `SpinOnce` spins and yields for its first 20 calls (1.8-19 µs in total on Mono, IL2CPP Master and IL2CPP Release), then sleeps on every call for one system timer period: 1.1-2.0 ms measured while another process held the timer resolution at 1 ms, about 15.6 ms at the Windows default (not measured).
- One spin unit (`Thread.SpinWait(64)`) is a `pause` loop on Mono x64 (241 ns), an empty call per iteration on IL2CPP Release (82 ns) and nothing on IL2CPP Master, where the loop is compiled away, so a spin count tuned on Mono spins about 3x shorter on IL2CPP Release and not at all on Master.

## Volatile and Interlocked

On IL2CPP every volatile access carries a full fence. On Windows x64 that fence is a locked instruction, called out of line in Release (with it `Volatile.Read` and `Volatile.Write` cost 17.6 and 21.0 ns against 0.61 on Mono, 17-21x a plain read) and inlined in Master, where one thread on a `long` static took, in ns per operation Mono / IL2CPP Master, 0.279 / 5.42 for a `Volatile.Read` loop, 1.83 / 5.45 for `Volatile.Write` and 5.35 / 5.52 for `Interlocked.Increment`: each volatile access costs about one `Interlocked.Increment`.

## ConcurrentDictionary

With 8 threads racing on a new key the factory ran 5-7 times, extra results dropped undisposed: use `Lazy<T>` values when it must run once.

## System.Threading.Timer

**`System.Threading.Timer`**: each timer creation or firing sorts all live timers on the scheduler thread (a timer due at once fired after 24 ms with 10,000 live; Mono x64 outside the engine, IL2CPP not measured): keep live timers, `CancelAfter` included, few ([B18](../knowledge/coding/async-threads.md#async-work-on-unity-objects)).
