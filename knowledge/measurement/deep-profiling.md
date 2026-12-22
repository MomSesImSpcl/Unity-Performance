## Deep profiling

Deep profiling puts a Begin/End marker on every managed call, getters and setters included. It shows the full call tree but slows the app, uses a lot of memory and distorts both absolute and relative timings ([capture procedure](capture-procedure.md)).

- **[DEFAULT] Deep profile last, not first.** Work top-down: find the expensive area with normal markers, then deep profile only that part to see inside a long marker.
- **[DEFAULT] Try cheaper options first**: the Call Stacks toggle for GC.Alloc sources (Unity 2019.3+), a [ProfilerMarker](profiler-marker.md) around the suspect code, or a native CPU profiler for full call stacks on device.

### Setup

1. Build with **Enable Deep Profiling Support** (Build Profiles / Build Settings, Development Build). Mono and IL2CPP are both supported (2019.3+).
2. Toggle **Deep Profile** in the Profiler window while attached. A faded button means the build lacks Deep Profiling Support. The support flag is not free: with nobody recording, Mono adds about 20 ns to every managed call and stops inlining (22.4 against 2.0 ns per call), IL2CPP about 4 ns (6.6 against 2.5 ns), and recording deep-profiles every call without the toggle. Never time anything in such a build; build ordinary capture players without the flag (6000.6.11f1 Development players, Windows x64, one machine).
3. Command line / automation: build with Deep Profiling Support and start recording. `-deepprofiling` is not the switch: 6000.6.11f1 Windows players deep-profile every call as soon as recording starts, with or without it. Android (Mono backend; not measured): `adb shell am start -n <package>/<activity> -e 'unity' '-deepprofiling'`, where `<activity>` is `com.unity3d.player.UnityPlayerGameActivity` (GameActivity entry point, the default for new projects) or `com.unity3d.player.UnityPlayerActivity`, per the Application Entry Point setting **[mobile]**.
4. If the Profiler's ring buffer fills (error message, typical on slow devices), raise `Profiler.maxUsedMemory` (bytes; default 128 MB in players and 512 MB in the Editor, read in a 6000.7.1f1 Windows Development player and the batch-mode Editor; the Manual's command-line page says 16 MB and 256 MB, which is wrong). If the device is still too slow, use your own markers instead.
