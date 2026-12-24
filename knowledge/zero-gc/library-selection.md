## Selection table (mostly the Cysharp family)

One measured pick per job (6000.7.1f1 Mono, IL2CPP and CoreCLR players, i7-5930K); others only under a stated condition.

| Library | Replaces | How it reaches zero allocation | Key constraints | When it fits |
|----|--------|-----------|---------|---------|
| **UniTask** | Coroutines / Task / `Awaitable` | Custom PlayerLoop driver + struct-based awaiter + IValueTaskSource pooling; 0 B per awaited call | signatures change to UniTask; cancellation needs CancellationToken discipline. `Awaitable` only where idle cost, dropped-result bytes or IL2CPP same-frame resumes decide ([costs](library-selection-costs.md)) | The async pick: 25-36x faster than `Awaitable` per synchronously completing await, 3x per suspend-resume |
| **TMP `SetText`** (hand span writer when hot) | string.Format / StringBuilder / interpolation into TMP | Digits into a cached `char[]`, then `SetText(ReadOnlySpan<char>)` (775-803 ns, 0 B); `SetText(format, …)` next, 0 B (CoreCLR: ZString passes it) | `SetText(format, …)` takes `float` arguments (integers above 16,777,216 lose precision); other strings: ZString (CoreCLR: a cached `StringBuilder`) | Every TMP label, set only on change (a mesh rebuild costs 20-50x any formatting) |
| **LinqGen** 0.3.1 (struct functions) | System.Linq | Generated flat loop per call site, 0 B; hand-loop speed on IL2CPP Master, 1.2-3.7x a loop on Mono | No release since 2023-10; `ToList` writes `List<T>` fields directly (correct on 6.7, a class-library change can break it); 3.2 KB `GameAssembly.dll` per call site (hand loop 0.7, System.Linq 15.5) | Readable queries on hot paths; the hand loop stays smallest |
| **MemoryPack** | JSON / protobuf-net / BinaryFormatter | Zero encoding: the memory layout *is* the wire format, so unmanaged structs (and arrays of them) are one memcpy; an incremental source generator emits the readers and writers | Version tolerance rules must be designed per the docs (adding/removing fields); weaker than protobuf for cross-language use | Binary save data / networking / config tables; the payoff is largest when both ends are C# (client + C# server). The binary pick on every backend; hottest paths: a hand `BinaryPrimitives` writer (1.2-1.8x faster on IL2CPP) |
| **R3** | UniRx / event streams | UniRx's successor; allocates per subscription, not per event | The reactive paradigm itself has a learning cost; on hot paths still prefer the bare patterns in [allocation-free events and callbacks](allocation-free-events.md) | The event-stream pick (fastest library publish on IL2CPP); MessagePipe is faster on Mono and on CoreCLR at 8-64 listeners ([events](allocation-free-events.md)); UniRx projects migrate to it |
| **Unity.Collections** | List/Dictionary (at the Job boundary) | NativeArray / NativeList / NativeHashMap in unmanaged memory, invisible to the GC | Manual Dispose; managed objects can't go inside | Anywhere data enters Job/Burst (unity-performance) |
| **System.Buffers** (built in) | `new byte[]` | ArrayPool rent/return | Forgetting to return degrades the pool; the returned length is ≥ requested, so slice it | Occasional and worker-thread buffers; per-frame ones stay resident |

Conditions behind each "0 B": [costs and limits](library-selection-costs.md).

More Cysharp replacements (logging, master data, IDs, compression, SoA, HTTP/2): [more libraries](library-selection-more.md).

Tweens (PrimeTween; a hand easing loop on hot paths): [tweens](library-selection-tweens.md). DI (VContainer with its source generator): [DI](library-selection-di.md).
