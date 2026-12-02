## Mobile (iOS and Android)

Open only when the project ships on phones or tablets. General rules live in the linked topics; this page adds what is mobile-only.

### Frame rate and budget

- **Spend about 65% of the frame time** and leave ~35% idle so the chip can cool: ~22 ms at 30 fps, ~11 ms at 60 fps. Short peaks (cutscenes, loading) are fine, sustained ones trigger thermal throttling. Budget table: [frame budgets](../measurement/frame-budgets.md).
- Unity defaults mobile to 30 fps and most mobile games target 30 (60 fps under the 65% rule is hard and drains the battery about twice as fast). Set it with `Application.targetFrameRate`; lower it for static scenes and full-screen menus.
- **Vsync is enforced by the device** whatever the Quality setting says. A frame that misses the refresh is held and shown again, so a near miss costs a whole refresh interval (60 to 30 fps), not a few ms.

### Project settings

- Disable **Accelerometer Frequency** in Player settings when the game does not read the accelerometer (otherwise lower it).
- Use **Forward** as the default URP rendering path on mobile; Forward+ (lights culled spatially, not per object) when the frame needs many more lights; it is also required by the GPU Resident Drawer in URP.
- **GPU Resident Drawer** needs compute shader support and does not run on OpenGL ES; on GLES-only devices plan for SRP Batcher and the other options in [DrawCalls and batching](../rendering-engine/drawcalls-batching.md).
- Each enabled camera can cost **up to ~1 ms of CPU** on low-end mobile: keep only the cameras that render something.

### Assets

- Textures: ASTC (see [assets and memory](../rendering-engine/assets-memory.md)). Fallbacks only for old targets: **PVRTC** for iOS A7 and older (iPhone 5/5S), **ETC2** for Android devices from before 2016. PVRTC and ETC need **power-of-two** dimensions. If neither looks good enough and ASTC is unavailable, try 16-bit instead of 32-bit textures.
- Audio sample rate: **22,050 Hz at most** for sound effects (Optimize or Override Sample Rate, PCM and ADPCM clips only); 44.1 kHz only sparingly, 48 kHz is waste.

### Thermal adaptation

- The Adaptive Performance package reads thermal state and scales quality; see [quality tiers](../rendering-engine/quality-tiers.md). The 2024 mobile e-book says it works only on Samsung devices; that may be outdated, so check the package docs for the providers of your Unity version before relying on it.

### Profiling on device

Follow the [capture procedure](../measurement/capture-procedure.md), plus:

- Profile in **short bursts** and let the device cool **10–15 minutes** between runs; a hot device reports worse numbers than players see.
- Test on both the **minimum- and maximum-spec** device you support.
- Turn the device's **mobile data off and leave Wi-Fi on** while the Profiler is connected.
- Native tools: **Xcode Instruments** (iOS); **Android Studio Profiler**, **Arm Performance Studio** (formerly Arm Mobile Studio; GPU profiling needs a Mali or Immortalis GPU), **Snapdragon Profiler** (Snapdragon only). The **System Metrics Mali** package adds Arm GPU counters to the Unity Profiler. FTrace or Perfetto show CPU frequency scaling, which can hide or fake an improvement.

### Particles

- VFX Graph needs compute shaders, which many mobile GPUs lack; use the Particle System there ([particles](../vfx/particles-vfx.md)). In URP, VFX Graph doesn't support gamma color space.
