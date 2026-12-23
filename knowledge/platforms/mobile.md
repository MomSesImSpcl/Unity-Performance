## Mobile (iOS and Android)

Open only when the project ships on phones or tablets. General rules live in the linked topics; this page adds what is mobile-only.

### Frame rate and budget

- **Leave part of the frame time idle** so the chip can cool; how much is a rule of thumb to re-measure on each target device. Short peaks (cutscenes, loading) are fine, sustained ones trigger thermal throttling. Budget table: [frame budgets](../measurement/frame-budgets.md).
- Unity defaults mobile to 30 fps and most mobile games target 30 (60 fps with that idle margin is hard and costs more battery and heat, by an amount that depends on device, content and thermal state). Set it with `Application.targetFrameRate`; lower it for static scenes and full-screen menus.
- **Vsync is enforced by the device** whatever the Quality setting says. A frame that misses the refresh is held and shown again, so a near miss costs a whole refresh interval (60 to 30 fps), not a few ms.

### Project settings

- Disable **Accelerometer Frequency** in Player settings when the game does not read the accelerometer (otherwise lower it).
- Use **Forward** as the default URP rendering path on mobile; Forward+ (lights culled spatially, not per object) when the frame needs many more lights; the GPU Resident Drawer in URP needs Forward+ or Deferred+.
- **GPU Resident Drawer** needs compute shader support and does not run on OpenGL ES; on GLES-only devices plan for SRP Batcher and the other options in [DrawCalls and batching](../rendering-engine/drawcalls-batching.md). GPU occlusion culling needs it too; baked occlusion culling, the only occlusion option left there, is deprecated in 6.7 ([baked occlusion culling](../rendering-engine/baked-occlusion-culling.md)).
- Each enabled camera adds CPU cost, which matters most on low-end mobile (measure it per device): keep only the cameras that render something.

### Assets

- Textures: ASTC (see [assets and memory](../rendering-engine/assets-memory.md)). Every iOS device Unity 6.7 supports (A9 or newer, iOS 16+) decodes ASTC, so iOS needs no PVRTC fallback. Fallback only for old Android targets: **ETC2** for devices from before 2016. ETC needs **power-of-two** dimensions. If neither looks good enough and ASTC is unavailable, try 16-bit instead of 32-bit textures.
- Audio sample rate: **22,050 Hz at most** for sound effects (Optimize or Override Sample Rate, PCM and ADPCM clips only); 44.1 kHz only sparingly, 48 kHz is waste.

### Thermal adaptation

- Adaptive Performance reads thermal state and scales quality; see [quality tiers](../rendering-engine/quality-tiers.md). It is a built-in module (Basic provider built in, Android and Apple providers as packages): Android gives temperature warning, level and trend, Apple only the warning, and automatic CPU and GPU performance control exists only on Android.

### Profiling on device

Capture steps and native tools: [mobile profiling](mobile-profiling.md).

### Particles

- VFX Graph needs compute shaders and compute buffers in the vertex stage (`SystemInfo.maxComputeBufferInputsVertex` > 0) and does not support OpenGL ES; where those are missing, use the Particle System ([particles](../vfx/particles-vfx.md)). In URP, VFX Graph doesn't support gamma color space.
