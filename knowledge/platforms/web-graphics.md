## Web: WebGPU, Graphics settings stripping, GPU choice [Web]

Open when a Unity Web build uses WebGPU or GPU-driven features, or its shaders inflate the build. Build settings: [Web](web.md).

### WebGL2 or WebGPU
- WebGL2 (the default) has no compute shaders. Compute shaders, indirect rendering, GPU skinning and VFX Graph need WebGPU on Web: keep a CPU or WebGL2 path for every GPU-driven feature.
- WebGPU limits: no async compute, no synchronous GPU readback (use `AsyncGPUReadback`), no wave intrinsics, Int64 or 16-bit types, no `RWBuffer` (use `RWStructuredBuffer`), barriers only in uniform control flow, restricted read-write storage formats (check `SystemInfo.GetCompatibleFormat`). Devices that miss core limits run a stricter compatibility mode.
- Known 6.7 issue: GPU occlusion culling's depth-pyramid kernel (`OccluderDepthDownscale` in Core RP 17.7.0 `OccluderDepthPyramidKernels.compute`) skips its groupshared barriers under `SHADER_API_WEBGPU`; the compiled WGSL has no `workgroupBarrier()` (Unity 6000.7.1f1), a data race by construction. A copy of it on WebGPU (6000.7.1f1, Chrome 159, GTX 1080 Ti) gave wrong pyramid texels in 6 of 2000 frames (D3D12: 0 in 200): treat GPU occlusion culling on WebGPU as unreliable; test it in the target browsers or turn it off there.
- WebGPU Device Filter assets also filter by browser engine (6.7); a new asset allows only Chromium-based 146+, Firefox-based 152+ and Safari-based 26+ (every iOS browser is Safari-based). A browser the filter rejects uses the next API in Player > Graphics APIs: without WebGL2 in that list it cannot launch.

### Graphics settings (6.7 Manual)
- Most projects: Lightmap and Fog Modes Automatic, Instancing Variants Strip Unused, BRG variants "Strip if Entities Graphics Package is not installed", Video "Include if referenced", unused Always Included Shaders removed. Smallest build: Lightmap and Fog Modes Custom with every box cleared, Instancing and BRG variants Strip All, Video Don't Include, an empty Always Included list.
- URP: enable Strip Runtime Debug Shaders, Strip Unused Post Processing Variants And Resources (drops effects enabled only at runtime), Strip Unused Variants and Strip Screen Coord Override Variants; disable Include Terrain Shaders and GPU Resident Drawer in every URP asset, and Post-processing and unused Renderer Features in every Universal Renderer the build uses.
- Strip only what the project does not use, then test rendering. Size per setting not measured.

### GPU choice
- **Power Preference** (Player settings) asks the browser for the integrated (Low Performance) or discrete (High Performance) GPU on dual-GPU devices; the browser may ignore it. A Web template that sets `webglContextAttributes` must pass `powerPreference` too (`{{{ WEBGL_POWER_PREFERENCE }}}`), or the setting is lost.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/graphics/web-graphics-apis-intro, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/graphics/web-gpu/limitations, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/graphics/web-gpu/webgpu-device-filter-asset/webgpu-intro-device-filter-asset, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/building-distribution/web-optimization/graphics, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/graphics/web-gl2, com.unity.render-pipelines.core@17.7.0 Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute
