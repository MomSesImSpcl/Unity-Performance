## Profiler practice: reading captures

### Healthy capture signs

Learn what a normal capture looks like per target platform; marker names differ by platform and with VSync off.

- Main thread ends in `WaitForTargetFPS` (or another VSync wait): the work fits the budget and the CPU idles until the vblank.
- Render thread idles in `Gfx.WaitForGfxCommandsFromMainThread`: it has submitted this frame and waits for the next one.
- Worker threads mostly gray/idle. Gray or yellow markers mean idle time.
- `WaitForJobGroupID` on the main thread is a job sync point, not idle time: the main thread needs job results early. Worker pitfalls: jobs not Burst-compiled, one long job on a single worker instead of parallel, too little time between schedule and completion, several sync points per frame. Use Timeline **Flow Events** to see where each job is scheduled and awaited, or the CPU Usage module's **New Timeline (Experimental)** view: with Jobs Info on it lists per job its run, Start Time (scheduling to start) and Wait Time (job end to the end of the sample that waited for it), and draws who scheduled, depended on, waited for or completed it.
- Markers from other frames are drawn darker than the current frame's.

### Overhead: sampling vs. instrumentation

Sampling profilers (Windows Performance Analyzer + ETW, Instruments, Android Studio) have low overhead but coarse data. Sampling overhead is not constant: it grows with shorter sampling periods and more events (several percent; averages up to about 12-14% with 16 events in a 2014 Ivy Bridge, Linux 3.11 study), while counting mode is near free until the events exceed the free hardware counters and multiplex. Compare sampled timings only between runs with the same events and periods, and use counting mode for A/B comparisons of two builds. Instrumentation (Unity markers, deep profiling) is precise but its overhead grows with the number of markers, so call-heavy code looks costlier than it is.

### Where to run the Profiler

- **[DEFAULT] Use the Standalone Profiler** (separate process) for Play mode and Editor profiling, so the Profiler UI and Editor don't skew timings.
- Editor-mode target profiles the Editor itself (slow Play-mode entry, sluggish Editor, slow project open); `-profiler-enable` on the command line profiles from Editor startup.
- Iterate in Play mode to reproduce and fix fast, then confirm on device.

Profile Analyzer techniques, version and statistics: [Profile Analyzer](profile-analyzer.md). Modules and script markers: [Profiler modules](profiler-modules.md).
