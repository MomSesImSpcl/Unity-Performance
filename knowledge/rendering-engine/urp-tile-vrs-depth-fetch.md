# URP bandwidth tools: Tile-Only mode, VRS, depth input attachment

Color framebuffer fetch: [URP settings](urp-settings.md).

## Tile-Only mode (tile-based GPUs)
- **What**: Universal Renderer > Rendering > Tile-Only Mode keeps camera targets in tile memory; only the backbuffer color is stored to main memory. Lower bandwidth; can lower power use. Needs a tile-based GPU and an API with native render passes; all platforms except WebGL. Elsewhere it renders correctly with no bandwidth gain (desktop can use it for testing).
- **Features that force a store (avoid)**: depth and opaque textures, TAA, MSAA (On Tile Post Processing resolves 2x/4x on tile; so do tilers outside Tile-Only: [tile passes](../shaders/gpu-tile-based.md)), built-in post-processing, HDR, upscaling, dynamic resolution (the last two except on Android XR), IMGUI, subrectangle viewports, camera stacking. Deferred and Deferred+ keep the G-buffer and lighting on tile. Post-processing on tile: [Post-processing](post-processing.md).
- **Check** passes in the Render Graph Viewer before enabling. Validation is on by default and throws on an incompatible pass; turn it off (Project Settings > Graphics > Render Graph > Enable Validity Checks) only when profiling a development build, because rendering can then silently leave the tile and raise bandwidth. Validation is stripped from release builds.

## Variable rate shading (URP)
- **What**: shading rate varies per screen tile; each tile shares one quality. Uses: areas behind transparent UI, motion-blurred areas (from motion vectors). Costs visual quality there.
- **Platforms**: Windows DX12 with a VRS GPU; Android Vulkan with fragment shading rate; PS5; Xbox Series X|S.
- **Method**: check `Vrs.IsColorMaskTextureConversionSupported()` and skip VRS if false; write the pass with Render Graph in a Scriptable Renderer Feature; color mask texture (default LUT red 1x1, green 2x2, dark blue 4x4) converted to a shading rate image with `Vrs.ColorMaskTextureToShadingRateImage`; apply with `builder.SetShadingRateImageAttachment` or one rate per draw with `SetShadingRateFragmentSize`. Size the image with `ShadingRateImage.GetAllocTileSize` (differs per platform).
- **Verify**: Rendering Debugger > Display Stats (Play mode) GPU frame time, a smaller `Gfx.WaitForPresentOnGfxThread` in the Profiler, and Frame Debugger > Event Information > Shading Rate Image.

## Depth input attachment
- Read depth from on-chip memory with `FetchSceneDepth` instead of sampling a depth texture (Shader Graph: Fetch Scene Depth node). URP only; DX12 and Vulkan; check `SystemInfo.supportsDepthAttachmentAsInputAttachment`. No automatic fallback.
- Render Objects feature: Depth and Set As Input Attachment on, Event After Rendering Opaques or later. Keywords `_DEPTH_AS_INPUT_ATTACHMENT[_MSAA]` are set by URP.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/on-tile-rendering, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/variable-rate-shading/introduction, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/variable-rate-shading/implementation, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/variable-rate-shading/profile-debug, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/framebuffer-fetch/read-depth-input-attachment, https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67
