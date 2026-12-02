## Job rules, collection kinds and scaling limits

Source: Unity's DOTS e-book, 2022 LTS edition; check names against your Unity 6 package versions. Basics: [C# Job System](job-system.md), [Burst](burst.md).

### Job lifecycle
- The job system keeps one worker thread per extra core (8 cores: 1 main + 7 workers). An idle worker takes the next job from the queue; a started job runs to completion and is never preempted.
- **Only the main thread** schedules jobs (not jobs from jobs) and calls `Complete()`. After `Complete()` returns, the job's data is safe on the main thread and for newly scheduled jobs.
- Safety checks throw when you schedule a job whose data conflicts with another job. Fix it with a dependency ([job system](job-system.md)): B starts only after A finished. Completing a job also completes every job it depends on, directly and indirectly.
- Many engine features use the job system too, so the Profiler shows more worker jobs than your own.

### Collection kinds (Collections package)
- `Native*` types run safety checks: they throw if not disposed or if used unsafely across jobs. `Unsafe*` types run no checks ([Native over Unsafe](job-system.md)).
- The remaining types are small pointer-free structs: nothing allocated, no `Dispose`, no thread-safety issue.
- Unmanaged collections add no GC pressure, but every one you create must be disposed.
- `Allocator.Persistent`: costlier than `Temp`, lives until disposed, can be large and passed into jobs. `Temp` and the others: [job system](job-system.md), [ECS systems](ecs-systems.md).

### Why Burst is fast
- Gains come from SIMD and from better aliasing knowledge (when two pointers may hit the same memory, the compiler must be conservative), among other techniques.
- It compiles a subset of C# without managed objects ([Burst](burst.md)), so it is applied only to chosen parts such as jobs.

### Scaling limits
- Threads share memory bandwidth: a task that splits across 10 threads rarely runs 10x faster; the e-book suggests 5-7x as more realistic, depending on the case.
- When a task has a high ratio of memory access to computation, fewer threads can be faster, because fewer threads contend for memory.
- See also [false sharing](../memory-layout/false-sharing.md).

Sources: https://unity.com/resources/introduction-to-dots-ebook (p10-15, p38, p39-40)
