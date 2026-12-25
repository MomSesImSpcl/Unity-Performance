# Data shared between threads: lock, SpinLock, Interlocked, Volatile, ConcurrentDictionary

Read this whole page before you write code in which several threads use the same data. Data that jobs share: [heavy calculations](burst-jobs.md#data-and-safety). `async` and threads in general: [async and threads](async-threads.md). On the Web there are [no managed threads](main-thread-slicing.md#background-threads).

## Which tool

- **Counters and sums**: accumulate per thread locally and merge at the end: it eliminates the shared write entirely ([parallel loop](async-threads.md#parallel-loops-and-threads)). `Interlocked.Increment(ref count)` is faster than `lock`, but cache-line ping-pong is still costly under contention ([false sharing](false-sharing.md)).
- **Exclusive access**: `lock` (Monitor) is the default ([locks](#lock-and-spinlock)).
- **Read-heavy**: an immutable snapshot (replacing a volatile reference wholesale) is frequently the faster answer; [publish](#publish-data-to-another-thread) it with `Volatile.Write`. `ReaderWriterLockSlim` often loses to `lock`. `ReaderWriterLockSlim` pays only for long read sections with real concurrent readers and rare writers; otherwise use `lock` or an immutable snapshot.
- **A flag or an object handed to another thread**: never a plain field: [publishing](#publish-data-to-another-thread).

## Publish data to another thread

- **Publishing shared data on every backend**: publish with `Volatile.Write` (or `volatile`, `Interlocked`, `lock`) and read once with `Volatile.Read` into a local.
- IL2CPP gives plain reference stores no release, so fence-free publication and double-checked locking on a plain field are not guaranteed on ARM64.
- A polling loop on a plain field is deleted by IL2CPP's clang, becomes endless under MSVC and compiles to nothing in Burst, while the Editor (Mono) hides it.
- Data published through a plain `int`/`bool` "ready" flag breaks on Mono ARM64 too (Mono's barrier comes only before reference stores), and on IL2CPP and Burst ARM64; publishing an object through a plain reference works on Mono ARM64 only by accident.
- A store-then-load handshake (set mine, read yours) can fail on x86 as on ARM unless `Thread.MemoryBarrier()` sits between the store and the load; `Volatile` alone is not enough.
- Code tested only in the Editor or an x64 IL2CPP player proves nothing for an ARM64 IL2CPP player.

## `Volatile` and `Interlocked` per backend

- **IL2CPP**: it inlines `Volatile.*` and `Interlocked.CompareExchange`/`Exchange`; `Increment`, `Add`, `Read` and `Thread.Volatile*` are runtime calls, and every volatile access carries a full fence. On Windows x64 that fence is a locked instruction, called out of line in Release (17-21x a plain read) and inlined in Master, where each volatile access costs about one `Interlocked.Increment` ([numbers](../../numbers/threads.md#volatile-and-interlocked)).
- **So on IL2CPP** read a shared volatile value once per batch into a local and publish once per batch; fenced volatile accesses also false-share there like atomics ([false sharing](false-sharing.md)).
- Mono x64 compiles `Volatile.*` to plain accesses.
- A misaligned `Interlocked` faults on ARM64 on both backends, except on LSE2 cores, where one inside a 16-byte block runs and one crossing a 16-byte boundary may fault or run: align atomics naturally.

## `Interlocked` in Burst code on ARM64

**Burst `Interlocked` on ARMV8A_AARCH64 is not a full fence** (Burst 2.0.0 in 6000.6.11f1 and 6000.7.1f1): in Android, iOS and Linux ARM64 players (macOS Apple-silicon players are always built for HALFFP) it compiles to an exclusive load/store loop (`ldaxr`/`stlxr`) with no trailing `dmb`, so plain loads and stores around the call can pass the atomic; a failed `CompareExchange` gets no `dmb` on any platform, Windows included. Windows ARM64 puts `dmb ish` after a successful operation; ARMV8A_AARCH64_HALFFP and ARMV9A use LSE `*al` atomics (`ldaddal`, `casal`), fully ordered on success. Where a plain access must not pass the atomic, add `Thread.MemoryBarrier()` (`dmb ish` on every Arm target), or make every shared access atomic or `Volatile`. Read from generated code only, not observed failing at run time (no ARM64 hardware).

## `lock` and `SpinLock`

Figures: Windows x64 release players.

- **`lock` (Monitor)**: spin-then-inflate is CoreCLR, and the CoreCLR player has it: a contended `lock` cost about 3-6x less there ([measured](../compiler-runtime/coreclr-player-costs.md)). On Unity's Mono and IL2CPP a contended `lock` never spins: the waiter blocks (condition variable or semaphore), so even a lock held for nanoseconds costs a kernel block and wake-up. IL2CPP also attaches and detaches a monitor record on every uncontended `lock` (several atomics plus an internal lock). At saturation a contended `lock` gave 3-6x less throughput than `SpinLock`. On IL2CPP all monitors share one process-wide free list, so splitting one lock into 16 striped locks gained nothing across 6 or 12 threads, while 16 striped locks on Mono reached several times the throughput of IL2CPP's ([numbers](../../numbers/threads.md#locks)).
- **`SpinLock`**: on Mono and IL2CPP Unity's is the .NET Framework version (the CoreCLR player's is .NET's and lost to `lock` from 6 threads): owner tracking is on by default, and its contended path can spin for millions of spin units before it yields. If used at all, construct it with `false`, keep it in a non-`readonly` field (a `readonly` field gives every call a defensive copy, so nothing is locked) and pass it by `ref`. "Only for extremely short sections" is backwards for throughput on Unity: `SpinLock` beat `lock` most at long holds; its cost is CPU burned while waiting.

## `ReaderWriterLockSlim` and `SpinWait`

- Unity ships the .NET Framework versions. A contended `ReaderWriterLockSlim` wait pays a thread-id read, an internal CAS lock, a thread-static list walk and kernel events, and both it and `SpinWait.SpinOnce()` still fall back to `Thread.Sleep(1)` under contention.
- `SpinOnce` spins and yields for its first 20 calls, then sleeps on every call for one system timer period: 1.1-2.0 ms while another process holds the timer resolution at 1 ms, about 15.6 ms at the Windows default (not measured; [numbers](../../numbers/threads.md#spinwait)).
- **`Thread.SpinWait` counts do not carry over**: a spin count tuned on Mono spins about 3x shorter on IL2CPP Release and not at all on Master, where the loop is compiled away.

## `ConcurrentDictionary`

Measured on Mono x64 and IL2CPP x64 Release.

- `TryRemove` locks its stripe even for an absent key, so a miss cost 3-6x a `TryGetValue` miss: guard frequent misses with `TryGetValue`.
- Updating a value larger than a pointer allocates a node.
- A capturing `GetOrAdd` lambda allocates 160-178 B per call, hits included: use the `TArg` overload with a `static` lambda.
- **The factory can run several times** when threads race on a new key, extra results dropped undisposed: use `Lazy<T>` values when it must run once ([numbers](../../numbers/threads.md#concurrentdictionary)).
