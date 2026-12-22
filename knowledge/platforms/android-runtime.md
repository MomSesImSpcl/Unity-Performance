## Android: threads, core classes, job workers [Android]

Open when the project ships on Android. Also open [mobile](mobile.md). Startup, game mode, JNI: [Android startup, JNI](android-startup-jni.md). Build size: [Android and iOS build size](mobile-build-size.md). Vulkan and large screens: [Android graphics](android-graphics.md).

### Thread configuration
- Unity sets thread affinity and priority from the CPU topology. Keep the defaults unless you target specific devices or want low power at low frame rates; hard-binding threads can hurt other devices or future OS versions.
- Launch arguments (set in a custom `UnityPlayerActivity`): `-platform-android-unitymain-priority|affinity`, `-platform-android-jobworker-priority|affinity`, `-platform-android-gfxdeviceworker-priority|affinity` (render thread, multithreaded rendering only), `-job-worker-count`. Priority runs -20 (highest) to 19. Affinity: `any`, `little`, `big` or a core bitmask (4 little + 4 big: `0xf0` = big).
- A core counts as big if its capacity is at least 2x the slowest core; change with `-platform-android-cpucapacity-threshold` (0 to 1024), or group cores into clusters with `-platform-android-cluster-core-classification` (6.7: on chips with three or more clusters, a middle cluster counts as big when its capacity is closer to the fastest cluster; a custom threshold overrides it). Matters only when affinities use `big` or `little`.
- Some devices and OS versions ignore them (the app still runs).
- `JobsUtility.JobWorkerCount` can change at run time on Android when the OS reports a change in available cores (for example power-saving mode); setting it yourself stops that until `JobsUtility.ResetJobWorkerCount()`. Read it when scheduling, not once at startup. On big.LITTLE phones a parallel job is as slow as its slowest batch, and a batch on a little core takes longer: give `IJobParallelFor` several batches per worker so faster cores take over the tail, and split long single jobs.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/developing/optimization/thread-configuration
