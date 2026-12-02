## Recommended combinations (by project profile)

- **Ordinary mobile game (L2 target)**: UniTask + ZString + UnityEngine.Pool + ArrayPool — these four cover 90% of allocation sources. Hand-converting hot-path LINQ into for loops is enough; you don't need ZLinq.
- **Logic-heavy / lockstep (localized L3)**: the four above + MemoryPack (frame command and snapshot serialization) + an SoA / NativeCollections skeleton ([frame data structures](frame-data-structures.md)); no third-party black boxes at all inside the logic frame.
- **UI / cinematics-heavy**: add LitMotion to replace DOTween; run text through the ZString → TMP.SetText path.
- **Existing UniRx codebase**: while migrating to R3, take the opportunity to convert high-frequency streams to the bare events in [allocation-free events and callbacks](allocation-free-events.md) — reactive sugar doesn't belong on hot paths.

## Versions and maintenance status (mid-2026)

The Cysharp suite (UniTask / ZString / ZLinq / MemoryPack / R3) is actively maintained, supports both Unity and .NET, and installs via UPM/NuGet. MemoryPack needs a reasonably recent Unity (its source generator requires it; 2022.3 or newer is advisable). When adopting any of these, defer to the current requirements in the official README — this table is a selection map, not a version lock.
