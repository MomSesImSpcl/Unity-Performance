## Android: startup, OS hints, Java calls [Android]

Open when the project ships on Android. Threads: [Android runtime](android-runtime.md). Also open [mobile](mobile.md).

### Startup and OS hints
- Unity calls `reportFullyDrawn` when the first scene loads. If it becomes interactive later, call `DiagnosticsReporting.CallReportFullyDrawn` on that frame; after any manual call the automatic call stops, and only the first call counts.
- Startup times in the field (6.7; Android 15+, an empty array on older versions): `ApplicationStartInfoProvider.GetHistoricalProcessStartReasons(n)` returns recent start records, newest first, with start type, reason, launch mode and `startupTimestamps`, so cold and warm start times can be read without adb. Guard with `UNITY_ANDROID && !UNITY_EDITOR`. It shows how long startup took, not what ran: capture that with the Profiler.
- **Game state hinting** (Android 13+): Unity reports loading state automatically. Calling `AndroidGame.SetGameState` yourself turns the automatic hints off; call it when entering and leaving loading. The OS may give more resources (not guaranteed).
- **Game mode** (Android 13+): read `AndroidGame.GameMode`. In Battery mode lower frame rate or resolution, LOD bias and cull distances, and batch network and sensor use; in Performance mode enable more effects. Needs Player setting **App Category = Game** (also required for Adaptive Performance).

### Java calls (JNI)
- Every call through `AndroidJavaObject`/`AndroidJavaClass` or `AndroidJNI` is costly (per the Manual; not measured): keep calls few and pass data in one call (arrays) on per-frame paths. The high-level API caches each method ID after its first call; with `AndroidJNI`, cache `GetMethodID` results yourself. Wrap the wrappers in `using` so their Java references are released at once, not when the GC finalizes them.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/developing/optimization/optimize-application-startup, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/developing/optimization/game-state-hinting, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/developing/optimization/optimize-for-user-preferences, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/developing/plugins-for/plugins-java-code-from-c-sharp/call-java-kotlin-code-best-practices
