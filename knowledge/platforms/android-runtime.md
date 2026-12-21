## Android: threads, startup, game mode [Android]

Open when the project ships on Android. Also open [mobile](mobile.md). Build size: [Android and iOS build size](mobile-build-size.md). Vulkan and large screens: [Android graphics](android-graphics.md).

### Thread configuration
- Unity sets thread affinity and priority from the CPU topology. Keep the defaults unless you target specific devices or want low power at low frame rates; hard-binding threads can hurt other devices or future OS versions.
- Launch arguments (set in a custom `UnityPlayerActivity`): `-platform-android-unitymain-priority|affinity`, `-platform-android-jobworker-priority|affinity`, `-platform-android-gfxdeviceworker-priority|affinity` (render thread, multithreaded rendering only), `-job-worker-count`. Priority runs -20 (highest) to 19. Affinity: `any`, `little`, `big` or a core bitmask (4 little + 4 big: `0xf0` = big).
- A core counts as big if its capacity is at least 2x the slowest core; change with `-platform-android-cpucapacity-threshold` (0 to 1024).
- Some devices and OS versions ignore them (the app still runs).
- `JobsUtility.JobWorkerCount` can change at run time on Android when the OS reports a change in available cores (for example power-saving mode); setting it yourself stops that until `JobsUtility.ResetJobWorkerCount()`. Read it when scheduling, not once at startup. On big.LITTLE phones a parallel job is as slow as its slowest batch, and a batch on a little core takes longer: give `IJobParallelFor` several batches per worker so faster cores take over the tail, and split long single jobs.
- A parallel job is as slow as its slowest batch, and a batch on a little core takes longer: give each worker several batches so faster cores take the tail, and split long single jobs.

### Startup and OS hints
- Unity calls `reportFullyDrawn` when the first scene loads. If it becomes interactive later, call `DiagnosticsReporting.CallReportFullyDrawn` on that frame; after any manual call the automatic call stops, and only the first call counts.
- **Game state hinting** (Android 13+): Unity reports loading state automatically. Calling `AndroidGame.SetGameState` yourself turns the automatic hints off; call it when entering and leaving loading. The OS may give more resources (not guaranteed).
- **Game mode** (Android 13+): read `AndroidGame.GameMode`. In Battery mode lower frame rate or resolution, LOD bias and cull distances, and batch network and sensor use; in Performance mode enable more effects. Needs Player setting **App Category = Game** (also required for Adaptive Performance).

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/thread-configuration, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/optimize-application-startup, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/game-state-hinting, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/optimize-for-user-preferences
