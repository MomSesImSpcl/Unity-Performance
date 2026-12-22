## XR: URP settings for untethered headsets [XR]

Open when tuning URP for Quest-class standalone headsets (tile-based GPUs). Frame budget and basics: [XR](xr.md). Mobile URP rules: [URP settings](../rendering-engine/urp-settings.md). TPS and URP feature support in XR: [XR URP support, TPS](xr-urp-support-tps.md).

### Checklist (Unity 6.7 manual)
- **Graphics API: Vulkan.** The page calls it more stable and faster than OpenGL ES in URP XR; many newer OpenXR features are Vulkan-only.
- **OpenXR plug-in**: enable Multiview single pass, Foveated rendering and Multiview Render Regions ([resolution and foveation](xr-resolution-foveation.md), [multiview and tiles](xr-multiview-tiles.md)). **Application SpaceWarp** can raise frame rate a lot but may show artifacts on some content.
- **Render graph** (default in new Unity 6 URP projects).
- **Rendering path**: Forward or Forward+; in 6.7 Deferred also has on-tile support (less bandwidth), which makes it viable for scenes with many dynamic lights. MSAA works only with Forward and Forward+, so with Deferred use **temporal pixel synthesis** (TPS) for anti-aliasing. Compare GPU time on the headset.
- **2X MSAA** is described as a good quality/performance balance. On Meta Quest with post-processing, 6.7 with OpenXR 1.19+ skips foveation on URP post-processing and final blit passes, which lowers GPU time only without MSAA: profile with MSAA on and off.
- **Depth Priming Mode: Disabled**: two views raise the prepass cost; hardware LRZ or HSR gives similar benefit.
- **Opaque Texture and Depth Texture off**: each adds a texture copy and GMEM loads. Check intermediate textures in the Render Graph Viewer. Soft Particles and Camera Fading on URP particle materials need the Depth Texture; on mobile GPUs without the StoreAndResolve store action, Opaque Texture also makes URP drop MSAA silently.
- Need current-pixel depth? Use a **depth input attachment** (DX12 and Vulkan only) instead of a Depth Texture copy.
- **Ambient occlusion off** (SSAO and GTAO both need several passes, costly on tile GPUs): disable the Screen Space Ambient Occlusion renderer feature on the XR camera's renderer. **Geometry shaders off** (breaks the tiled flow; some devices lack them).
- **HDR off** saves bandwidth and most untethered devices cannot render HDR; features that need it (for example HDR light estimation) then stop working.
- **Post-processing**: use the **On Tile Post Processing** renderer feature (Unity 6.3+ in XR): color grading, vignette, tonemapping, dithering and film grain run per tile; Bloom, depth of field and the other effects do not. It needs the renderer's integrated post-processing off and **Tile-Only Mode** on; without Tile-Only Mode it renders the same image with no bandwidth saving. Check the path on device in the Render Graph Viewer.
- **GPU Resident Drawer**: avoid on untethered devices such as Meta Quest; it adds GPU overhead that can lower frame rate unless the scene is strictly CPU-bound. Profile to confirm any gain.
- **Adaptive Performance**: Unity 6.6+ supports OpenXR devices; enable the Basic provider to adjust quality from frame timing.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/untethered-device-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/on-tile-post-processing
