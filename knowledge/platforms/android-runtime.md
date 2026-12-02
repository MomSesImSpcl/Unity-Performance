## Android: threads, startup, game mode, Vulkan [Android]

Open when the project ships on Android. Also open [mobile](mobile.md). Build size: [Android and iOS build size](mobile-build-size.md).

### Thread configuration
- Unity sets thread affinity and priority from the CPU topology. Keep the defaults unless you target specific devices or want low power at low frame rates; hard-binding threads can hurt other devices or future OS versions.
- Launch arguments (set in a custom `UnityPlayerActivity`): `-platform-android-unitymain-priority|affinity`, `-platform-android-jobworker-priority|affinity`, `-platform-android-gfxdeviceworker-priority|affinity` (render thread, multithreaded rendering only), `-job-worker-count`. Priority runs -20 (highest) to 19. Affinity: `any`, `little`, `big` or a core bitmask (4 little + 4 big: `0xf0` = big).
- A core counts as big if its capacity is at least 2x the slowest core; change with `-platform-android-cpucapacity-threshold` (0 to 1024).
- Some devices and OS versions ignore them (the app still runs).

### Startup and OS hints
- Unity calls `reportFullyDrawn` when the first scene loads. If it becomes interactive later, call `DiagnosticsReporting.CallReportFullyDrawn` on that frame; after any manual call the automatic call stops, and only the first call counts.
- **Game state hinting** (Android 13+): Unity reports loading state automatically. Calling `AndroidGame.SetGameState` yourself turns the automatic hints off; call it when entering and leaving loading. The OS may give more resources (not guaranteed).
- **Game mode** (Android 13+): read `AndroidGame.GameMode`. In Battery mode lower frame rate or resolution, LOD bias and cull distances, and batch network and sensor use; in Performance mode enable more effects. Needs Player setting **App Category = Game** (also required for Adaptive Performance).

### Graphics
- **Framebuffer pre-rotation** (Vulkan): if the framebuffer differs from the device's native orientation, Android rotates it every frame, which can cost performance. Enable `PlayerSettings.vulkanEnablePreTransform` ("Apply display rotation during rendering"). Check shaders using `SV_Position` or `ddx`/`ddy` and native swapchain plug-ins.
- Some Vulkan devices run Unity apps poorly. Vulkan Device Filtering Assets allow or deny Vulkan and set graphics jobs modes per device; the manual recommends **Vulkan hardware profiles** instead.
- Foldables and large screens: App Category = Game exempts the app from the Android 16 resizing override. Detect changes with `AndroidApplication.onConfigurationChanged`. Non-resizable apps run in compatibility mode, where an OS restart prompt loses app state.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/thread-configuration, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/optimize-application-startup, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/game-state-hinting, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/optimize-for-user-preferences, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/graphics/vulkan-swapchain-pre-rotation, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/graphics/vulkanapi-graphics-jobs-configuration, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/large-screen-and-foldable-support
