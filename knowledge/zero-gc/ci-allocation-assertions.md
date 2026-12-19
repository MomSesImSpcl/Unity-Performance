## §2 Commit time: CI allocation assertions (the core regression guard)

**EditMode unit test template — an allocation assertion for pure logic functions:**

```csharp
[Test]
public void BattleTick_ZeroAlloc()
{
    var sim = BattleSimFixture.Create();
    sim.Tick(0.033f);                                   // warm-up: lazy init allocation is allowed on the first frame
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < 100; i++) sim.Tick(0.033f);
    long delta = GC.GetAllocatedBytesForCurrentThread() - before;
    Assert.AreEqual(0, delta, $"BattleTick allocated {delta}B");
}
```

**PlayMode / Performance Testing assertion — whole-frame level:**

```csharp
[UnityTest, Performance]
public IEnumerator MainLoop_ZeroAlloc()
{
    yield return LoadBattleSceneAndWarmup();            // warm up several frames, fill the pools
    using (Measure.Scope("MainLoop"))
    {
        // Sample GC() from com.unity.test-framework.performance and assert the GC.Alloc SampleGroup == 0
    }
}
// Or the plain version: record GC.CollectionCount(0), run 600 frames, assert it didn't increase
```

Discipline:
- **Count after warm-up** — the one-time allocation from lazy initialization on the first frame is allowed; don't let it turn the assertion into red noise. On Mono, `ArrayPool<T>.Shared` re-allocates per-frame rentals after every collection (IL2CPP players a 64 KB `byte[]` after some), so a warmed-up window with no GC passes while gameplay allocates: force a collection after warm-up and inside the window, or keep such buffers resident.
- **Prove the measured path ran.** A zero-allocation result only counts if the code under test actually executed inside the measured window. Otherwise a test that skips the hot path (an empty registry, a branch never taken, an early return) passes trivially. Drive the scenario so every committed branch fires (hits, kills, despawns, rare events), and assert counters or state changes for each one alongside the allocation assertion, e.g. `Assert.Greater(hitsProcessed, 0)` and `Assert.Greater(deathsProcessed, 0)`. Also add a canary: a deliberate allocation inside the same window that must make the test fail, proving the measurement itself works.
- Every system committed to L2/L3 gets **at least one allocation assertion**, and new systems ship their assertion at merge time — this is where clause 3 of the [zero-GC reporting](../workflows/zero-gc-reporting.md) output specification lands.
- Assertion tests must run against an **IL2CPP CI target** at least daily (Mono and IL2CPP occasionally differ in allocation behavior, for instance on certain generic and enumerator paths). That target must be a Development player (Test Runner players are Development by default): `GC.Alloc` recorders and `GC Allocated In Frame` are invalid in release players and read 0, so checks pass there. In non-development Windows x64 Mono and IL2CPP Master test players `Is.Not.AllocatingGCMemory()` passed an allocating canary in 3 of 3 runs each, and again under both the Checked variant (the Test Runner's default) and the Release variant, while Development Mono and IL2CPP test players and Editor Play mode failed it (Test Framework 1.8.0).
- Threshold assertions (such as ≤64 B) are a transitional compromise only and must carry a TODO and an expiry date; otherwise the threshold creeps right back up.
