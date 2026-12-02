## Deep profiling

Deep profiling puts a Begin/End marker on every managed call, getters and setters included. It shows the full call tree but slows the app, uses a lot of memory and distorts both absolute and relative timings ([capture procedure](capture-procedure.md)).

- **[DEFAULT] Deep profile last, not first.** Work top-down: find the expensive area with normal markers, then deep profile only that part to see inside a long marker.
- **[DEFAULT] Try cheaper options first**: the Call Stacks toggle for GC.Alloc sources (Unity 2019.3+), a [ProfilerMarker](profiler-marker.md) around the suspect code, or a native CPU profiler for full call stacks on device.

### Setup

1. Build with **Enable Deep Profiling Support** (Build Profiles / Build Settings, Development Build). Mono and IL2CPP are both supported (2019.3+).
2. Toggle **Deep Profile** in the Profiler window while attached. A faded button means the build lacks Deep Profiling Support. Leaving the support flag on costs nothing until the toggle is on.
3. Command line / automation: add `-deepprofiling` to the player's arguments. Android (Mono backend): `adb shell am start -n <package>/com.unity3d.player.UnityPlayerActivity -e 'unity' '-deepprofiling'` **[mobile]**.
4. If the Profiler's ring buffer fills (error message, typical on slow devices), raise `Profiler.maxUsedMemory` (bytes; default 128 MB in players, 512 MB in the Editor). If the device is still too slow, use your own markers instead.
