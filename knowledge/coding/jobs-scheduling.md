# Jobs: workers, dependencies and scaling limits

How the job system runs what you schedule. The rules for scheduling and completing: [heavy calculations](burst-jobs.md#schedule-and-complete). Source: Unity's DOTS e-book, 2022 LTS edition; check names against your Unity 6 package versions.

## Workers and dependencies

- By default the job system keeps one worker thread per logical processor minus one (checked on Windows x64, [numbers](../../numbers/jobs.md#workers-and-scaling)). `JobsUtility.JobWorkerCount` can be set at run time, and on Android Unity changes it when the OS reports a change in available cores. An idle worker takes the next job from the queue; the job scheduler never preempts a started job, but the OS still schedules the worker threads, moves them between cores and can take performance cores away.
- **Only the main thread** schedules jobs (not jobs from jobs) and calls `Complete()`. After `Complete()` returns, the job's data is safe on the main thread and for newly scheduled jobs.
- Safety checks (Editor only) throw when you schedule a job whose data conflicts with another job. Fix it with a dependency ([job system](burst-jobs.md#schedule-and-complete)): B starts only after A finished. Completing a job also completes every job it depends on, directly and indirectly.
- Many engine features use the job system too, so the Profiler shows more worker jobs than your own.
- **Check batch size and the moment of `Complete()` in the Profiler**: the CPU Usage module's New Timeline (Experimental) with Jobs Info lists each job's start time (from scheduling to start) and wait time, and shows where it was scheduled, waited for and completed: [profiler practice](../measurement/profiler-practice.md).

## Scaling limits

- Threads share memory bandwidth: a task that splits across 10 threads rarely runs 10x faster; 5-7x is more realistic, depending on the case (the DOTS e-book's estimate).
- When a task has a high ratio of memory access to computation, fewer threads can be faster, because fewer threads contend for memory.
- See also [false sharing](false-sharing.md).

Sources: https://unity.com/resources/introduction-to-dots-ebook (p10-15, p38, p39-40)
