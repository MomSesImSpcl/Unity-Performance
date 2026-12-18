## Mobile: profiling on device [mobile]

Open when profiling an iOS or Android build on a device. Also open [mobile](mobile.md).

Follow the [capture procedure](../measurement/capture-procedure.md), plus:

- Profile in **short bursts** and let the device cool **10–15 minutes** between runs; a hot device reports worse numbers than players see.
- Test on both the **minimum- and maximum-spec** device you support.
- Turn the device's **mobile data off and leave Wi-Fi on** while the Profiler is connected.
- Native tools: **Xcode Instruments** (iOS); **Android Studio Profiler**, **simpleperf** (free, in the NDK r27c Unity bundles; hardware counters on any CPU vendor), **Tracy** (free; sampling and counters on Android; no maintained Unity integration), **Arm Performance Studio** (formerly Arm Mobile Studio; GPU profiling needs a Mali or Immortalis GPU), **Snapdragon Profiler** (Snapdragon only). These name IL2CPP and Burst code; Mono JIT frames stay unnamed on Android players. The **System Metrics Mali** package adds Arm GPU counters to the Unity Profiler. FTrace or Perfetto show CPU frequency scaling, which can hide or fake an improvement.
