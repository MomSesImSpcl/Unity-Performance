# ECS: passing events between systems (Entities 6.7)

Open when one system writes events that another reads in the same frame. Measured with 20-byte events in Windows x64 IL2CPP Master and CoreCLR release players, 6000.7.1f1, i7-5930K; both backends rank alike.

- **Main thread up to about 1,000 events, or one job per side at any count**: a `DynamicBuffer` on a singleton entity (needs no `Dispose`) or a `NativeList` in a singleton component, equal within noise. The writer clears it before it writes.
- **About 100,000 events on the main thread or from parallel jobs**: a `NativeStream` from `WorldUpdateAllocator`, one index per batch: 259 / 246 µs from parallel jobs, 12x faster than `NativeList.ParallelWriter.AddNoResize` per event, which fights over one counter. At 10 events the stream takes 1.7x as long as the list.
- **Few tiny events in jobs**: at 1,000, one single job beats parallel writing; at 10, stay on the main thread (0.15 against 5-6 µs for scheduling two jobs).
- **Many event types**: one system that clears them all, not one system per type.
- **Never one entity per event**: 5-53x the time of the fastest form.

Not measured: 1,000 to 100,000 events (no exact switch point) and heavier work per event, which shrinks the gaps. Parallel writes: [job system](../coding/burst-jobs.md#data-and-safety); structural changes: [bulk changes](ecs-bulk-changes.md).
