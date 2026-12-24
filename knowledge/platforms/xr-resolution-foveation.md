## XR: resolution control, foveation, frame timing [XR]

Open when scaling resolution at runtime, enabling foveated rendering or reading VR frame timing. Budgets: [XR](xr.md).

### Resolution (URP)
- **`XRSettings.renderViewportScale`** is the recommended runtime lever: it changes the part of the eye texture URP renders into, so it can change every frame with no reallocation. It is a hint; the runtime may ignore it. Read `XRSettings.appliedRenderViewportScale` for what is used. Works with fixed foveation.
- With post-processing on (URP renders to an intermediate texture), enable **URP Dynamic Resolution** on the camera and still drive `renderViewportScale`. That route is not compatible with fixed foveation or TAA.
- **URP asset Render Scale** reallocates the eye texture: never change it per frame. With [TPS](xr-urp-support-tps.md) the compositor upscales, but you set Render Scale yourself.
- `XRSettings.eyeTextureResolutionScale` is not supported in URP (HDRP only; there `renderViewportScale` is unsupported).
- Automatic viewport dynamic resolution: Unity 6.3+ and OpenXR 1.16+.

### Foveated rendering
- Modes: **fixed** (high resolution at the center, for devices without eye tracking), **gaze-based** (needs eye tracking; set `XRDisplaySubsystem.foveatedRenderingFlags = GazeAllowed`, request the eye-tracking permission first; falls back to fixed if denied).
- Enable it in the provider's XR Plug-in Management settings and set `XRDisplaySubsystem.foveatedRenderingLevel` (0 to 1; 0 is off). The project setting must be on or the runtime value is ignored. Wait about three frames after start before touching the subsystem.
- **Dynamic foveation** (not a mode; works with fixed or gaze-based): the device raises foveation as GPU load rises and lowers it as load falls. The level becomes a maximum and does nothing at 0. Needs OpenXR plug-in 1.19+, Vulkan, the foveation method `foveatedRenderingLevel` controls, and runtime support for `XR_FB_foveation`, `XR_FB_foveation_configuration`, `XR_FB_foveation_vulkan` and `XR_FB_swapchain_update_state`. Eye tracking does not enable it.
- 6.7 no longer foveates URP's final blit; with OpenXR 1.19+ on Quest it also skips post-processing passes, which per the Manual lowers GPU time only without MSAA.
- On Quest the level picks one of several discrete steps. On visionOS (Metal) it is always full strength when on.
- Check `SystemInfo.foveatedRenderingCaps`. Shaders that ship with Unity need no change; foveated rendering needs URP (Built-In Render Pipeline unsupported). On VRS platforms (OpenXR, Quest) custom shaders also work unchanged; only non-uniform raster (visionOS) needs remapping, see [XR shaders](xr-shaders.md).

### Frame timing
- Read the refresh rate at run time; frame time is 1 / rate (90 Hz = 11.1 ms).
- Profiler marker **`XR.WaitForGPU`** longer than one frame means GPU-bound. Frame over budget with a shorter wait means CPU-bound.
- A missed frame makes the SDK repeat the last frame (judder) or reproject it (fine for static content only). If frames keep dropping, Unity renders every other frame.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/resolution-scaling, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/foveated-rendering/introduction, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/foveated-rendering/enable, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/foveated-rendering/support, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/vrframe-timing
