## Allocation checks in performance tests

Split from the [Unity Performance Testing package](unity-performance-testing.md) topic: how to assert that code allocates nothing, and why `.GC()` is no substitute (Performance Testing 6.6.0, Unity 6.6).

- Check allocations in a separate test with `Is.Not.AllocatingGCMemory()` in the Editor or a Development player: in non-development test players it passed an allocating canary (a Development control failed it), and `.GC()` failed its test through an assert (Checked variant) or read 0 silently (Release variant). `.GC()` counts allocation calls on the current thread, not bytes, integer-divided by the call count (amortized allocations can read 0), and forces a blocking `GC.Collect()` before each timed region, so timings with and without it are not comparable.
