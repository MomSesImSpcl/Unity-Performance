# Numbers: third-party libraries

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Windows x64 players. Rules: [libraries](../knowledge/coding/libraries.md).

## UniTask

6000.6.11f1 where a sentence names no version.

- **UniTask**: 0 B for awaited calls in steady state, except on IL2CPP with the shipped workaround for calls completing within one frame (a new runner each, 471-1,332 B per call in Development players). A dropped `async UniTask` costs 240 B per call on Mono, 376 B on IL2CPP; pools keep a burst's peak until capped (`TaskPool.SetMaxPoolSize`). A thrown cancellation: 288-368 B and 6-15 µs; the 33 PlayerLoop systems: 10-26 µs per idle frame.
- Against `Awaitable` (6000.7.1f1 Mono, IL2CPP Master and CoreCLR players): the systems cost 6.3-10.6 µs per idle frame where `Awaitable` costs nothing, also with 1,000 long waits pending; a dropped result 160-406 B against 96-111 B; a same-frame resume on IL2CPP 421 B against 0. By backend: 10.6 µs on Mono, 9.9 on IL2CPP, 6.3 on CoreCLR; dropped results, in the same order, 238 against 111 B, 406 against 111 B and 160 against 96 B.

## Text into TextMeshPro

6000.7.1f1, i7-5930K.

| Library | Replaces | How it reaches zero allocation | Key constraints | When it fits |
|----|--------|-----------|---------|---------|
| **TMP `SetText`** (hand span writer when hot) | string.Format / StringBuilder / interpolation into TMP | Digits into a cached `char[]`, then `SetText(ReadOnlySpan<char>)` (775-803 ns, 0 B); `SetText(format, …)` next, 0 B (CoreCLR: ZString passes it) | `SetText(format, …)` takes `float` arguments (integers above 16,777,216 lose precision); other strings: ZString (CoreCLR: a cached `StringBuilder`) | Every TMP label, set only on change (a mesh rebuild costs 20-50x any formatting) |

## LinqGen

- **LinqGen** 0.3.1: 0 B with struct functions; lambdas keep a delegate call per element (1.5-4.3x slower on IL2CPP). `Where.Select.Sum` per element on IL2CPP Master: 3.32 ns over `int[]`, 3.98 over `List<int>`, 0.91 over 1,024 one-field structs, against a hand loop's 3.51, 4.37 and 1.08; on Mono 1.2-3.7x the loop (the struct case is bimodal per process: 1.7-2.0 or 4.0-4.1 ns); CoreCLR: hand-loop speed over arrays and lists, 0.88 against 0.62 ns over structs (6000.7.1f1).

## BurstLinq

6000.7.1f1.

- **Sum, min, max, search over plain number arrays**: [BurstLinq](https://github.com/annulusgames/BurstLinq) 1.2.0 (MIT) from about 64 elements (at 1,024 and more 5-18x a `for` loop on IL2CPP, 3-14x on CoreCLR), a loop at 8, `Span.IndexOf` for searches up to 64.

## Tweens

6000.7.1f1, i7-5930K; the numbers hold for that machine only.

- **Measured** (position tweens on root Transforms, OutQuad, pools presized, IL2CPP Master): PrimeTween 1.5.3 starts a tween in 352 ns at 0 B and updates 1,000 live tweens in 74 µs per frame (the fastest library start, and the fastest library update at 1,000-10,000 live tweens); the hand loop takes 62 ns and 29 µs, and was fastest at every count from 10 to 50,000. On Mono, the Editor's backend, PrimeTween updates 1,000 tweens in 210 µs and libraries rank differently: rank tween costs in an IL2CPP build, not in Play Mode. In the CoreCLR player (stripping Disabled) PrimeTween updated 10 and 1,000 live tweens faster than the hand loop (1,000: 86 against 109 µs), which leads from 10,000; the hand loop still starts faster (100-148 against 225-398 ns), both at 0 B.
- At the default capacity the 201st live tween cost 0.57 ms on IL2CPP, 2.9 ms on Mono and 14.3 ms on CoreCLR in its start call (up to 66 KB); with `SetTweensCapacity(1000)` 5-9 µs and 0 B.

## Dependency injection

Timings: 6000.7.1f1 Windows x64 players (Mono Release, IL2CPP Master), Managed Stripping Medium, i7-5930K (that machine only).

- **Resolve cost**, ns, Mono / IL2CPP: singleton 86 / 126 (0 B), transient without dependencies 82 / 113, chain of 6 transients 694 / 845, against 338 / 277 for plain `new`. Injecting a 4-GameObject prefab adds about 4 µs to `Instantiate`. Building 25 contracts (per scope): 47.0 / 34.8 µs.
- The first `LifetimeScope` adds 10 PlayerLoop systems for the app's lifetime; its tick loop costs 10-18 ns per `ITickable` against 2.3-2.7 ns for a plain interface array (6000.6.11f1): a system with many tickables owns one `ITickable` that loops its own array.
- **CoreCLR player** (stripping Disabled): resolves are 5-7x faster than on IL2CPP (singleton 24 ns, transient 22 ns, chain of 6 121 ns; building 25 contracts 8.1 µs), but `Object.Instantiate` of the 4-GameObject prefab is slower (17.3 µs against 9.7 on IL2CPP and 12.8 on Mono; injecting adds about 5 µs). The first round cost about 9x the warmed value.
- **Not evidence**: VContainer's README benchmark chart (2020).

## MasterMemory

Unity 6.6 where a sentence names no version.

- `FindById` cost 88.9 ns on Mono and 44.8 ns on IL2CPP (the same on 6000.7.1f1, 116 ns at 100,000 rows), 0 B per query. Against SQLite with a prepared statement it is 10-21x faster inside one transaction and about 640-1,550x outside one (6000.7.1f1); the README's "1900x faster than SQLite" is a .NET measurement.

## ObservableCollections

Unity 6.6 where a sentence names no version.

- **ObservableCollections**: every member, reads and enumeration included, takes a lock and runs handlers inside it, and `foreach` allocates an 82 B iterator that holds the lock for the whole loop (enumeration about 3.6-4.2x a `List<int>` on Mono and IL2CPP).
- ObservableCollections.R3 3.3.4, 6000.7.1f1 release players, CoreCLR stripping Disabled, i7-5930K: Each subscribe on Mono and IL2CPP and each `Dispose` on every backend also copies the collection's whole handler list (4.9-6.5 KB per call at 1,000 subscribers; a CoreCLR subscribe costs 305 B): keep subscribers per collection few. Each change then reaches R3 as a struct event without allocating (0 B per `Add` with 1 or 10 subscribers on every backend), synchronously and inside the collection's lock, so every operator and subscriber runs under it. Views: `AttachFilter` re-tests every item (7-28 ns per item) and enumeration tests the filter per item, so attach once; an unfiltered view enumerates 1.2-3.2x slower than the list. Skip the `ToNotifyCollectionChanged` bridge unless a binding framework needs it: it costs 0.8 µs and 224 B per `Add` on Mono and IL2CPP (0.29 µs, 144 B on CoreCLR), and through the `SynchronizationContext` dispatcher a worker-thread change arrives one frame later.

## Whole-file reads

- **Whole-file reads** (6000.7.1f1 IL2CPP / CoreCLR players; files in the OS cache, so no disk time): where the frame may block, `FileStream` into a reused `byte[]` (64 MB: 19.6 / 17.8 ms). `File.ReadAllBytesAsync` blocks its caller 6.2 / 31.6 ms at 64 MB.
