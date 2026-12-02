## Profiler practice: reading captures and the Profile Analyzer

### Healthy capture signs

Learn what a normal capture looks like per target platform; marker names differ by platform and with VSync off.

- Main thread ends in `WaitForTargetFPS` (or another VSync wait): the work fits the budget and the CPU idles until the vblank.
- Render thread idles in `Gfx.WaitForGfxCommandsFromMainThread`: it has submitted this frame and waits for the next one.
- Worker threads mostly gray/idle. Gray or yellow markers mean idle time.
- `WaitForJobGroupID` on the main thread is a job sync point, not idle time: the main thread needs job results early. Worker pitfalls: jobs not Burst-compiled, one long job on a single worker instead of parallel, too little time between schedule and completion, several sync points per frame. Use Timeline **Flow Events** to see where each job is scheduled and awaited.
- Markers from other frames are drawn darker than the current frame's.

### Overhead: sampling vs. instrumentation

Sampling profilers (Windows Performance Analyzer + ETW, Instruments, Android Studio) have low, constant overhead but coarse data. Instrumentation (Unity markers, deep profiling) is precise but its overhead grows with the number of markers, so call-heavy code looks costlier than it is.

### Where to run the Profiler

- **[DEFAULT] Use the Standalone Profiler** (separate process) for Play mode and Editor profiling, so the Profiler UI and Editor don't skew timings.
- Editor-mode target profiles the Editor itself (slow Play-mode entry, sluggish Editor, slow project open); `-profiler-enable` on the command line profiles from Editor startup.
- Iterate in Play mode to reproduce and fix fast, then confirm on device.

### Profile Analyzer techniques

- **Median vs. longest frame**: load the same capture on both sides of Compare; right-click the top graph > Select Median Frame, the bottom > Select Longest Frame. The marker table shows what the spike frame does extra.
- **Order by frame duration** (right-click > Order By Frame Duration) on both sides, then select ranges that include or exclude outliers to compare typical frames with the worst ones.
- **Depth filter 4** isolates your MonoBehaviour scripts from engine levels; filter the same way for animation or physics.
- Data: Pull Data takes the capture open in the Profiler (open a saved `.data` there first); Load Data reads only the Analyzer's own `.pdata`. Keep the original `.data` files.
- Before/after: same repeatable (ideally scripted) playthrough; clear the Profiler between the two recordings.
