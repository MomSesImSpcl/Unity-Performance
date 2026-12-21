## Selection table (mostly the Cysharp family)

| Library | Replaces | How it reaches zero allocation | Key constraints | When it fits |
|----|--------|-----------|---------|---------|
| **UniTask** | Coroutines / Task | Custom PlayerLoop driver + struct-based awaiter + IValueTaskSource pooling; 0 B per awaited call | async method signatures change to UniTask; cancellation requires CancellationToken discipline | Standard for async-heavy projects; before Unity 6, the only complete solution |
| **Awaitable** (official, Unity 6 / 2023.1+) | Coroutines | Pooled awaitable (not `BackgroundThreadAsync`) + background-thread switching APIs | Narrower feature surface than UniTask (no rich WhenAll-style operators) | New projects, or when you want zero dependencies; complex async orchestration still picks UniTask |
| **ZString** | string.Format / StringBuilder / interpolation | Struct builder writing into a pooled or thread-static UTF-16/UTF-8 buffer, with TryFormat writing integers directly | The final `.ToString()` still produces one string — full zero requires ending at a TMP.SetText overload | Projects with lots of composed text (chat, descriptions, rich text) |
| **ZLinq** (2025) | System.Linq | Struct chained enumerators (ValueEnumerable); 0 B with `static` lambdas, slower than a loop; no span/SIMD paths in Unity; has LINQ to Tree | Some `foreach` semantics differ on reference-type chains — follow the docs; drop-in support relies on a source generator | When the team can't give up LINQ's expressiveness but the hot path still has to pass — more realistic than "the whole team quits LINQ" |
| **MemoryPack** | JSON / protobuf-net / BinaryFormatter | Zero encoding: the memory layout *is* the wire format, so unmanaged structs (and arrays of them) are one memcpy; an incremental source generator emits the readers and writers | Version tolerance rules must be designed per the docs (adding/removing fields); weaker than protobuf for cross-language use | Binary save data / networking / config tables; the payoff is largest when both ends are C# (client + C# server) |
| **R3** | UniRx / event streams | The successor to UniRx: a rewritten Observable that allocates per subscription, not per event | The reactive paradigm itself has a learning cost; on hot paths still prefer the bare patterns in [allocation-free events and callbacks](allocation-free-events.md) | The upgrade path for projects already on UniRx; new projects adopt as needed |
| **Unity.Collections** | List/Dictionary (at the Job boundary) | NativeArray / NativeList / NativeHashMap in unmanaged memory, invisible to the GC | Manual Dispose; managed objects can't go inside | Anywhere data enters Job/Burst (unity-performance) |
| **System.Buffers** (built in) | `new byte[]` | ArrayPool rent/return | Forgetting to return degrades the pool; the returned length is ≥ requested, so slice it | Occasional and worker-thread buffers; per-frame ones stay resident |

Conditions behind each "0 B": [costs and limits](library-selection-costs.md).

More Cysharp replacements (events, logging, master data, IDs, compression, SoA, HTTP/2): [more libraries](library-selection-more.md).

Tween libraries (LitMotion, PrimeTween, DOTween): [tween libraries](library-selection-tweens.md). DI containers (VContainer, Reflex, Extenject): [DI containers](library-selection-di.md).
