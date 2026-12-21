## §2 Commit time: CI allocation assertions (the core regression guard)

**EditMode unit test template — an allocation assertion for pure logic functions:**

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

**PlayMode / Performance Testing assertion — whole-frame level:**

```csharp
[UnityTest, Performance]
public IEnumerator MainLoop_ZeroAlloc()
{
    yield return LoadBattleSceneAndWarmup();            // warm up several frames, fill the pools
    // Not Measure.Scope: it has no allocation option, boxes into a static list and its string overload
    // allocates a SampleGroup, so a check around it sees the harness. The package's only allocation
    // measurement is Measure.Method(...).GC(): a count of GC.Alloc calls on the current thread
    // Or a ProfilerRecorder on GC.Alloc read as a sample count (calls, not bytes)
}
// Soak check only, beside a real allocation assertion: record GC.CollectionCount(0), run 600 frames,
// assert it didn't increase (heap headroom lets an allocating path pass without a collection)
```

Discipline:
- **Count after warm-up** — the one-time allocation from lazy initialization on the first frame is allowed; don't let it turn the assertion into red noise. On Mono, `ArrayPool<T>.Shared` re-allocates per-frame rentals after every collection (IL2CPP players a 64 KB `byte[]` after some), so a warmed-up window with no GC passes while gameplay allocates: force a collection after warm-up and inside the window, or keep such buffers resident (or pass an `ArrayPool<T>.Create()` pool).
- **Prove the check works**: the path ran, a canary fails it, an IL2CPP Development target: [CI allocation check validity](ci-allocation-validity.md).
- Every system committed to L2/L3 gets **at least one allocation assertion**, and new systems ship their assertion at merge time — this is where clause 3 of the [zero-GC reporting](../workflows/zero-gc-reporting.md) output specification lands.
- Threshold assertions (such as ≤64 B) are a transitional compromise only and must carry a TODO and an expiry date; otherwise the threshold creeps right back up.
