## XR: URP settings for untethered headsets [XR]

Open when tuning URP for Quest-class standalone headsets (tile-based GPUs). Frame budget and basics: [XR](xr.md). Mobile URP rules: [URP settings](../rendering-engine/urp-settings.md).

### Checklist (Unity 6.6 manual)
- **Graphics API: Vulkan.** The page calls it more stable and faster than OpenGL ES in URP XR; many newer OpenXR features are Vulkan-only.
- **OpenXR plug-in**: enable Multiview single pass, Foveated rendering and Multiview Render Regions ([resolution and foveation](xr-resolution-foveation.md), [multiview and tiles](xr-multiview-tiles.md)). **Application SpaceWarp** can raise frame rate a lot but may show artifacts on some content.
- **Render graph** (default in new Unity 6 URP projects).
- **Forward** rendering path: Deferred needs several G-buffer targets and the extra GMEM loads are slow on tile GPUs. MSAA works only with Forward and Forward+.
- **2X MSAA** is described as a good quality/performance balance.
- **Depth Priming Mode: Disabled**: two views raise the prepass cost; hardware LRZ or HSR gives similar benefit.
- **Opaque Texture and Depth Texture off**: each adds a texture copy and GMEM loads. Check intermediate textures in the Render Graph Viewer.
- Need current-pixel depth? Use a **depth input attachment** (DX12 and Vulkan only) instead of a Depth Texture copy.
- **SSAO off** (several passes, costly on tile GPUs). **Geometry shaders off** (breaks the tiled flow; some devices lack them).
- **HDR off** saves bandwidth and most untethered devices cannot render HDR; features that need it (for example HDR light estimation) then stop working.
- **Post-processing**: use on-tile post-processing (Unity 6.3+); in earlier versions disable post-processing.
- **GPU Resident Drawer**: avoid on untethered devices such as Meta Quest; it adds GPU overhead that can lower frame rate unless the scene is strictly CPU-bound. Profile to confirm any gain.
- **Adaptive Performance**: Unity 6.6+ supports OpenXR devices; enable the Basic provider to adjust quality from frame timing.

### Unsupported in URP XR
- Lens Distortion, Spatial Temporal Post-Processing, Physical Camera, Multi Display.
- Frame Debugger works with mock HMDs only (not Meta/Oculus).

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/xr/graphics/untethered-device-optimization, https://docs.unity.com/en-us/engine/6000.6/manual/xr/graphics/render-pipeline-compatibility
