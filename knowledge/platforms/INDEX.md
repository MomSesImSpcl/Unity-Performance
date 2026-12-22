# Platforms

Platform-only settings, budgets and tools. Open a topic only when the project targets that platform; general rules stay in the other categories.

- [Mobile](mobile.md): thermal headroom, 30 fps, enforced vsync, texture fallbacks, 22 kHz audio, Adaptive Performance
- [XR](xr.md): 72/90/120 fps budgets, Single Pass Instanced, foveated rendering
- [Web](web.md): targetFrameRate -1, Brotli, stripping, Code Optimization, WebAssembly 2023, profilers
- [Console](console.md): memory share, Addressables settings, XMA/ATRAC9, PlayStation IL2CPP, Split Graphics Jobs, GPU occupancy, PIX/Razor
- [PC](pc.md): BC7/DXT1, Fast Midphase, Addressables, D3D12 filters, DirectStorage, CRT DLLs, profilers
- [XR URP settings](xr-urp-untethered.md): Vulkan, rendering path, 2X MSAA, on-tile post
- [XR URP support, TPS](xr-urp-support-tps.md): temporal pixel synthesis, unsupported features
- [XR resolution, foveation](xr-resolution-foveation.md): renderViewportScale, levels, dynamic, XR.WaitForGPU
- [XR multiview, on-tile](xr-multiview-tiles.md): render regions, memoryless, Quest shader options
- [XR shaders](xr-shaders.md): Single Pass Instanced macros, foveated remap, procedural indirect
- [Android runtime](android-runtime.md): thread affinity, core classes, job worker count
- [Android startup, JNI](android-startup-jni.md): reportFullyDrawn, start records, game mode, JNI
- [Android graphics](android-graphics.md): Vulkan pre-rotation, device filtering, large screens
- [Mobile profiling](mobile-profiling.md): on-device capture, native tools, simpleperf
- [Mobile build size](mobile-build-size.md): split APK, OBB, ProGuard, iOS stripping, app slicing
- [Build size modules](build-size-modules.md): Build Analysis, engine modules, physics SDK, Android LTO
- [Web memory, loading](web-memory-loading.md): heap, GC quirks, bundles, caching, Burst
- [Web SIMD and threads](web-simd-threads.md): SIMD128 per setting, scalar Burst, no managed threads
- [Web graphics](web-graphics.md): WebGPU limits and filters, Graphics settings stripping, GPU choice
- [Web assets, media](web-assets-media.md): ASTC 8x8, dual build, audio, video
- [XR interaction](xr-interaction.md): locomotion, grab, XR UI
- [XR setup](xr-setup.md): OpenXR, XR Origin, MR, visionOS
- [XR hands and eyes](xr-hands-eyes-input.md): hand and gaze setup, grab, sockets, simulator
- [Meta VR Glasses](xr-meta-vr-glasses.md): Quad Views, subsampled layout, FFR, 64-bit
- [visionOS PolySpatial](xr-visionos-polyspatial.md): app types, material conversion, input
