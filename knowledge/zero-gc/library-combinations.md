## Recommended combinations (by project profile)

- **Ordinary mobile game (L2 target)**: UniTask + ZString + UnityEngine.Pool + ArrayPool. `ArrayPool<T>.Shared`, and ZString's default builder that rents from it, re-allocate after every GC on Mono (Unity trims the shared pool at each collection; IL2CPP players re-allocated ZString's 64K-`char` array at most once in 10 forced collections, a 64 KB `byte[]` after some collections), never pool arrays over 1,048,576 elements, and a second array of a size held at once per thread costs locks: keep per-frame main-thread buffers in a resident buffer or a hand pool ([pooling](../gc-allocation/pooling.md)). Hand-converting hot-path LINQ into for loops is enough; you don't need ZLinq.
- **Logic-heavy / lockstep (localized L3)**: the four above + MemoryPack (frame command and snapshot serialization) + an SoA / NativeCollections skeleton ([frame data structures](frame-data-structures.md)); no third-party black boxes at all inside the logic frame.
- **UI / cinematics-heavy**: add PrimeTween to replace DOTween, which allocates per tween start, and a hand easing loop for many simple tweens on hot paths ([tweens](library-selection-tweens.md)); run text through the ZString → TMP.SetText path.
- **Existing UniRx codebase**: while migrating to R3, take the opportunity to convert high-frequency streams to the bare events in [allocation-free events and callbacks](allocation-free-events.md) — reactive sugar doesn't belong on hot paths.

## Versions and maintenance status (mid-2026)

The Cysharp suite (UniTask / ZString / ZLinq / MemoryPack / R3) is actively maintained, supports both Unity and .NET, and installs via UPM/NuGet. MemoryPack's README states Unity 2022.3.12f1 as its minimum, and MessagePack for C# v4 states the same; earlier 2022.3 releases do not qualify. When adopting any of these, defer to the current requirements in the official README — this table is a selection map, not a version lock.
