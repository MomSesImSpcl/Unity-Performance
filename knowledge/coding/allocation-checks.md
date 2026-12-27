# Tests that fail when code allocates: `Is.Not.AllocatingGCMemory()`, CI, canary, warm-up; struct size

Read this whole page before you write such a test or trust its result. How to write code without garbage: [zero garbage](garbage.md). More on what the Performance Testing package counts: [allocation checks in tests](../measurement/test-allocation-checks.md).

## One function: EditMode test

```csharp
[Test]
public void BattleTick_ZeroAlloc()
{
    var sim = BattleSimFixture.Create();
    sim.Tick(0.033f);                                   // warm-up: lazy init allocation is allowed on the first frame
    // using UnityEngine.TestTools.Constraints; using Is = UnityEngine.TestTools.Constraints.Is;
    // not GC.GetAllocatedBytesForCurrentThread(): it returns 0 on Unity's Mono and IL2CPP, so it never fails
    Assert.That(() => { for (int i = 0; i < 100; i++) sim.Tick(0.033f); }, Is.Not.AllocatingGCMemory());
}
```

## Whole frames: PlayMode test

This block is a skeleton that fails until you replace its last line with an assertion. Its comments name what you can assert.

```csharp
[UnityTest, Performance]
public IEnumerator MainLoop_ZeroAlloc()
{
    yield return LoadBattleSceneAndWarmup();            // warm up several frames, fill the pools
    // Not Measure.Scope: it has no allocation option, boxes into a static list and its string overload
    // allocates a SampleGroup, so a check around it sees the harness. The package's only allocation
    // measurement is Measure.Method(...).GC(): a count of GC.Alloc calls on the current thread
    // Or a ProfilerRecorder on GC.Alloc read as a sample count (calls, not bytes)
    Assert.Fail("add an allocation assertion");         // replace this line
}
// Soak check only, beside a real allocation assertion: record GC.CollectionCount(0), run 600 frames,
// assert it didn't increase (heap headroom lets an allocating path pass without a collection)
```

## Which systems, which limit

- Every system committed to L2/L3 gets **at least one allocation assertion**, and new systems ship their assertion at merge time — this is where clause 3 of the [zero-GC reporting](../workflows/zero-gc-reporting.md) output specification lands. The tiers: [L2 and L3](zero-gc-tiers.md#which-tier).
- Threshold assertions (such as ≤64 B) are a transitional compromise only and must carry a TODO and an expiry date; otherwise the threshold creeps right back up.

## Make sure that the check can fail

- **What the checks do not see**: `Is.Not.AllocatingGCMemory()` and a `GC.Alloc` `ProfilerRecorder` both read 0 and pass when the recorder is invalid (release players) and miss worker-thread allocations (the recorder only with `CollectOnlyOnCurrentThread`, which the constraint sets): keep the canary below.
- **Count after warm-up** — the one-time allocation from lazy initialization on the first frame is allowed; don't let it turn the assertion into red noise. On Mono, `ArrayPool<T>.Shared` re-allocates per-frame rentals after every collection (6000.6 IL2CPP players a 64 KB `byte[]` after some, not in 6000.7.1f1), so a warmed-up window with no GC passes while gameplay allocates: force a collection after warm-up and inside the window, or keep such buffers resident (or pass an `ArrayPool<T>.Create()` pool).
- **Prove the measured path ran.** A zero-allocation result only counts if the code under test actually executed inside the measured window. Otherwise a test that skips the hot path (an empty registry, a branch never taken, an early return) passes trivially. Drive the scenario so every committed branch fires (hits, kills, despawns, rare events), and assert counters or state changes for each one alongside the allocation assertion, e.g. `Assert.Greater(hitsProcessed, 0)` and `Assert.Greater(deathsProcessed, 0)`.
- Also add a canary: a deliberate allocation inside the same window that must make the test fail, proving the measurement itself works.
- Assertion tests must run against an **IL2CPP CI target** at least daily (Mono and IL2CPP occasionally differ in allocation behavior, for instance on certain generic and enumerator paths). That target must be a Development player (Test Runner players are Development by default): `GC.Alloc` recorders and `GC Allocated In Frame` are invalid in release players and read 0, so checks pass there. `Is.Not.AllocatingGCMemory()` passes in non-development players too, also when the code allocates ([numbers](../../numbers/allocation-checks.md#canary-in-non-development-players)).
- **Empty-player baseline (6000.7.1f1)**: an empty-scene Development player allocated 0 B per frame, also with the Input System active (Mono and IL2CPP) or with an Entities default world of empty systems (Mono), no uGUI or UI Toolkit (6000.7.1f1, Windows x64; [numbers](../../numbers/allocation-checks.md#empty-player)). An allocation a frame check sees in such a player comes from project code or other packages.

## Which counters work in Unity

- **GC behavior**: assert zero allocation in a unit test with the Test Framework's `Is.Not.AllocatingGCMemory()` or a `ProfilerRecorder` on the "GC.Alloc" marker, read as a sample count; the Performance Testing package's `.GC()` is no substitute: it divides the allocation calls by the call count, so rare allocations can read 0 ([allocation checks in tests](../measurement/test-allocation-checks.md)). Count collections with `ProfilerRecorder` on the built-in counters, the Unity Profiler or `GC.CollectionCount(0)`. `GC.GetAllocatedBytesForCurrentThread()` always returns 0 on Unity's Mono and IL2CPP, so a zero-delta test passes for every input, and `dotnet-counters` (the .NET diagnostics stack) does not work with Unity's players or the Editor.

## Struct size and cache misses

- **Layout**: assert `Unsafe.SizeOf<T>()` in a unit test so a later contributor adding a field can't silently break it. How to choose the layout: [struct layout](struct-layout.md).
- **Cache behavior**: BenchmarkDotNet's `[HardwareCounters(CacheMisses)]` (Windows, requires administrator, out of process only in 0.15.8, so not on the in-process Mono-player route; not tried with a Mono job, whose JIT frames it would not symbolize) measures CoreCLR, not IL2CPP or Burst; on the Unity side, scaling is only a hint (4× the data taking more than 4× the time can also come from TLB reach, branches or the algorithm), so a cache-miss claim needs profiling evidence.
