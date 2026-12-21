## Scheduling jobs: batch size and when to complete

Detail behind the [C# Job System](job-system.md) example. Burst 2.0.0 Windows x64 Mono and IL2CPP Master players (AVX2 code, i7-5930K), as there.

- **Batch size** (the `64` above): small batches spread uneven work, large ones cut per-batch cost; start at 1 and raise it until the gain stops. Light work wants large batches: in those players a 10,000-float copy took 4.39-4.49 µs with `ScheduleParallel(n, 1024).Complete()`, 5.33-5.87 µs at 256 and 6.18-6.37 µs at 64, all slower than `IJobFor.Run(n)` (1.69-1.72 µs) or a direct `[BurstCompile]` call (1.44-1.46 µs).
- **Complete as late as the result allows**: when the result is needed this frame, schedule as soon as the inputs are ready and complete as late as possible (for example in LateUpdate); otherwise collect it in a later frame. In 6.6 `Schedule` only queues the job locally: workers see it after `JobHandle.ScheduleBatchedJobs()` or when something completes it, so to let jobs run in parallel with main-thread work call `ScheduleBatchedJobs()` once after scheduling a group and before long main-thread work, not after every job in a loop.
