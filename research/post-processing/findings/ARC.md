# ARC: GPU architecture for full-screen and post-processing work

No benchmark was run. Vendor figures keep their GPU and conditions. Traffic figures marked "theory" are arithmetic, not measurements. `<pkg>` = `<Unity install>/BuiltInPackages` (17.7.0). General tile, compute and desktop shader rules already live on the shader branch (`research/shaders/findings/MOB.md`, `DSK.md`; `knowledge/shaders/gpu-tile-based.md`, `gpu-tile-based-shaders.md`, `gpu-desktop-architectures.md`); this file records only what is specific to post chains and full-screen passes.

## Sources reviewed
- Arm blog, "Post-processing effects on mobile: optimization and alternatives" (A. Provenzano, 2018-04-17): https://developer.arm.com/community/arm-community-blogs/b/mobile-graphics-and-gaming-blog/posts/post-processing-effects-on-mobile-optimization-and-alternatives (retrieved 2026-12-22; licence: re-use for informational, non-commercial or personal use only; status done)
- M. Bjørge, "Bandwidth-efficient rendering", SIGGRAPH 2015 Moving Mobile Graphics, speaker notes PDF: https://developer.arm.com/cfs-file/__key/communityserver-blogs-components-weblogfiles/00-00-00-20-66/siggraph2015_2D00_mmg_2D00_marius_2D00_notes.pdf (retrieved 2026-12-22; 36 pages; licence not stated, Arm hosted; status done for text; chart values exist only as images and were not read)
- Arm GPU Best Practices Developer Guide, 101897_0304_10_en, issue 10 (2025-02-07): https://documentation-service.arm.com/static/67a62b17091bfc3e0a947695 (retrieved 2026-12-22; licence Arm proprietary, non-confidential, facts only; status partial: 7.10, 8.8-8.10, 9.1; rest already in MOB)
- Qualcomm, Adreno GPU on Mobile: Best Practices, 80-78185-2: https://docs.qualcomm.com/bundle/publicresource/80-78185-2/topics/mobile_best_practices.md (retrieved 2026-12-22; revision not shown; licence Qualcomm proprietary; status done, all 170k characters)
- Apple Metal docs: "Optimizing texture data", "Setting load and store actions", "Choosing a resource storage mode for Apple GPUs": https://developer.apple.com/tutorials/data/documentation/metal/optimizing-texture-data.json, .../setting-load-and-store-actions.json, .../choosing-a-resource-storage-mode-for-apple-gpus.json (retrieved 2026-12-22; undated, copyright 2026; licence Apple proprietary; status done)
- Apple WWDC20 10602 "Harness Apple GPUs with Metal" and 10603 "Optimize Metal apps and games with GPU counters": https://developer.apple.com/videos/play/wwdc2020/10602/, https://developer.apple.com/videos/play/wwdc2020/10603/ (retrieved 2026-12-22; transcripts; licence Apple proprietary; status done)
- PowerVR SDK docs, "Render Pass Optimisations": https://docs.imgtec.com/sdk-documentation/html/framework/renderpass-pls-strategies.html (retrieved 2026-12-22; undated; licence Imagination copyright; status done)
- Imagination blog, "Reducing memory bandwidth with PVRIC" (R. Britton, 2018-07-02): https://blog.imaginationtech.com/reducing-bandwidth-pvric/ (retrieved 2026-12-22; licence not stated; status done)
- AMD RDNA Performance Guide (2023-03-22): https://gpuopen.com/learn/rdna-performance-guide/ (retrieved 2026-12-22; licence not stated; status done for compression, full-screen, clears)
- AMD GPUOpen, "Getting the Most Out of Delta Color Compression" (C. Brennan, 2016-03-14, RDNA update): https://gpuopen.com/dcc-overview/ (retrieved 2026-12-22; licence not stated; status done)
- Meta blog, "Loads, Stores, Passes, and Advanced GPU Pipelines" (R. Palandri, 2020-09-25): https://developers.meta.com/horizon/blog/loads-stores-passes-and-advanced-gpu-pipelines/ (retrieved 2026-12-22; licence not stated; status done)
- NVIDIA blogs "Advanced API Performance: Clears" (I. Belyavtsev, 2022-05-11) and "Memory and Resources" (A. Allan, 2021-10-25): https://developer.nvidia.com/blog/advanced-api-performance-clears, https://developer.nvidia.com/blog/advanced-api-performance-memory-and-resources (retrieved 2026-12-22; licence not stated; status done)
- Intel Xe-LP API Developer and Optimization Guide (updated 2023-03-31): https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html and Gen11 guide (updated 2021-08-03): https://www.intel.com/content/www/us/en/developer/articles/guide/developer-and-optimization-guide-for-intel-processor-graphics-gen11-api.html (retrieved 2026-12-22; licence not stated; status done for render targets, PTBR, post)
- Unity 6.7 manual: URP feature support in XR, Optimize for untethered XR devices, Single-pass instanced rendering and custom shaders, Android Player settings: https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/render-pipeline-compatibility, .../xr/graphics/untethered-device-optimization, .../xr/graphics/stereo-rendering/single-pass-instancing, .../platform-specific/android/getting-started/class-player-settings (retrieved 2026-12-22; last updated 2026-11-06 / 2026-12-09; Unity documentation terms; status done, Android page first 100k characters)
- W3C WebGPU Candidate Recommendation Draft 2026-11-16: https://www.w3.org/TR/2026/CRD-webgpu-20261116/ (retrieved 2026-12-22; W3C document licence; status partial: limits, usages, format table) and MDN EXT_color_buffer_float: https://developer.mozilla.org/en-US/docs/Web/API/EXT_color_buffer_float (retrieved 2026-12-22; CC-BY-SA 2.5; done)
- Arm blog "How low can you go? Building low-power, low-bandwidth Arm Mali GPUs" (T. Olson, 2013-09-11): https://developer.arm.com/community/arm-community-blogs/b/mobile-graphics-and-gaming-blog/posts/how-low-can-you-go-building-low-power-low-bandwidth-arm-mali-gpus (retrieved 2026-12-22; re-use informational/non-commercial only; done)
- Qualcomm, A. Gruber, "Mobile GPU approaches to power efficiency", HPG 2019 HOT3D deck PDF: https://highperformancegraphics.org/wp-content/uploads/2019/hot3d/mobile_gpu_power_and_performance.pdf (retrieved 2026-12-22; 11 slides; copyright Qualcomm; status done for text, charts partly unreadable)
- Qualcomm blog, Adreno low-power gaming (N. Frost, I. Lakhia, 2025-08-05): https://www.qualcomm.com/developer/blog/2025/08/optimize-performance-and-graphics-for-adreno-gpu-low-power-gaming (retrieved 2026-12-22; licence not stated; done)
- Android ADPF Thermal API: https://developer.android.com/games/optimize/adpf/thermal (retrieved 2026-12-22; licence not stated in fetched text, Android docs usually CC-BY 2.5 for text; done)
- M. Pettineo, "Experimenting with Reconstruction Filters for MSAA Resolve" (2012-10-29): https://therealmjp.github.io/posts/msaa-resolve-filters/ (retrieved 2026-12-22; licence not stated; done)
- `<pkg>/com.unity.render-pipelines.universal` and `.core` 17.7.0 (Unity Companion License; targeted reads, lines per finding)

## Findings

### ARC-F01: Theory: bytes one full-screen pass moves, by resolution and format
- Topics: bandwidth, formats, architecture
- Claim (theory, E0): a pass that reads one full-resolution texture once per pixel and writes one target moves at least 2 x bpp x pixels. 4 bpp (RGBA8, B10G11R11, RGB10A2) / 8 bpp (RGBA16F) per pass: 720p 7.4 / 14.7 MB; 1080p 16.6 / 33.2 MB; 1440p 29.5 / 59.0 MB; 4K 66.4 / 132.7 MB; phone 2400x1080 20.7 / 41.5 MB; phone 3120x1440 35.9 / 71.9 MB; stereo 2 x 2048x2048 67.1 / 134.2 MB. Times frame rate: 1080p at 60 Hz is 1.0 / 2.0 GB/s per pass, stereo example at 90 Hz 6.0 / 12.1 GB/s.
- Mechanism: one read and one write per pixel; extra taps add traffic only on cache misses, so wide kernels can exceed this (F03).
- Conditions: lower bound with no compression and perfect texture cache. Framebuffer compression (F05-F09) lowers real bytes by a content-dependent ratio; cache misses on wide or dependent-UV kernels raise them. Downsampled passes scale with pixel count (half resolution: a quarter).
- Applies to: all pipelines and GPUs; the absolute GB/s matters more on mobile (shared LPDDR) and integrated GPUs (F18).
- Unity 6.7: n/a (arithmetic). URP HDR 32 Bits picks B10G11R11 (4 bpp) when no alpha is needed, else RGBA16F (8 bpp): `<pkg>/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipelineCore.cs:1499-1512`.
- Verify: compare with measured external read/write bytes (Arm Streamline, Snapdragon Profiler, Xcode, RGP/Nsight); a 3-4x gap over this floor points at redundant passes (MOB-F32).
- Evidence: E0 (theory).
- Sources: arithmetic; URP source above.
- Overlaps: none in knowledge/; task Phase 3.2 asks for exactly this table, coordinator should label it theory.

### ARC-F02: On a tiler a post chain's extra cost is the scene store, the reload and each intermediate
- Topics: architecture, bandwidth, mobile
- Claim: Arm's blog and Bjørge: post-processing reads back rendered results from memory, which tilers handle poorly; only per-pixel effects can stay on chip. Qualcomm: a correct subpass chain runs per tile without resolving to system memory between passes, "over 10%" frametime gain depending on the chain.
- Mechanism (theory, E0): without post the scene pass writes only the backbuffer (depth discarded). One conventional post pass adds a full store of scene colour and a full reload: about +2 x bpp x pixels (F01), plus the post target write replacing the scene write. Each further full-resolution intermediate adds another write and read. On immediate-mode GPUs scene colour already goes to VRAM through ROP caches during rendering, so the post pass adds its own read and write but no "tile store" penalty.
- Conditions: holds in binned mode; Adreno FlexRender may run a pass in direct mode, where the tile saving shrinks (Qualcomm).
- Applies to: Mali, Adreno (binned), Apple, PowerVR; Vulkan, Metal, GLES.
- Unity 6.7: Render Graph merges raster passes into native passes; On Tile Post Processing feature for the per-pixel subset (F04).
- Verify: Render Graph Viewer native pass count and store actions; external write bytes before and after adding the effect.
- Evidence: E1 (vendor docs); traffic arithmetic E0.
- Sources: Arm blog; Bjørge notes p. 9-11; Qualcomm 80-78185-2 (subpasses).
- Overlaps: MOB-F01 and gpu-tile-based.md give the general pass rule; this adds the post-specific accounting. Agrees.

### ARC-F03: Wide blur kernels thrash small mobile texture caches; short multi-pass chains win there
- Topics: bloom-blur, bandwidth, mobile, filtering
- Claim: Bjørge (Mali-T760 MP8, 1080p input, 97x97-equivalent bloom blur): dual filtering (4 down, 4 up passes) was fastest, Kawase close; dual filter used about 7% of the total bandwidth of a linear-sampling reference and under half of Kawase's; a separable 5x5 Gaussian chain needed 16 render target switches, which hurt directly. Mobile texture caches are small (die area), so smaller kernels keep cache locality. Arm's blog cites "14x" for dual filter over Gaussian at 1080p from those slides.
- Mechanism: per-tap cache misses become DRAM reads; each render target switch on a tiler is a pass with its own load/store.
- Conditions: holds for large blur radii on mobile. Many passes also cost pass setup; the best pass count is device-dependent. Desktop caches are larger, so the ratio differs.
- Applies to: Mali (measured), likely other mobile GPUs (not measured).
- Unity 6.7: built in: URP Bloom Filter Gaussian, Dual, Kawase (knowledge/rendering-engine/post-processing.md).
- Verify: per-pass GPU time and external read bytes, texture cache miss counters (Streamline).
- Evidence: E2 (Arm measurement on Mali-T760 MP8; the slide charts were not read, the 14x figure is the blog's).
- Sources: Bjørge notes p. 13, 23-33; Arm blog.
- Overlaps: post-processing.md agrees (Dual faster on mobile). Filter algorithms belong to FLT; only the cache and pass-count reason is ARC's.

### ARC-F04: Only per-pixel effects can stay on tile; neighbourhood effects need a stored texture
- Topics: architecture, uber, mobile, unity-compat
- Claim: Bjørge: pixel local storage and framebuffer fetch see only the current pixel, so they help colour grading and tone mapping but not bloom, DoF, blur or SSAO. Unity's On Tile Post Processing implements exactly that per-pixel subset (grading, tonemapping, vignette, dithering, film grain) as one pass reading the scene colour as an input attachment.
- Mechanism: tile memory holds only the pixels of the current tile; a tap outside the tile needs the full image in DRAM.
- Conditions: any neighbourhood effect in the chain (bloom, DoF, FXAA, TAA, motion blur) forces the scene store. With Tile-Only Mode off Unity uses a texture-read fallback: same image, no saving.
- Applies to: tilers with framebuffer fetch (Vulkan, Metal). Not WebGL (MOB-F39).
- Unity 6.7: built in: `OnTilePostProcessPass` uses `builder.SetInputAttachment(source, 0)` and writes the destination with `AccessFlags.WriteAll`, fallback `UseTexture` when `!useTileOnlyMode` (`<pkg>/com.unity.render-pipelines.universal/Runtime/RendererFeatures/OnTilePostProcessPass.cs:164-186`, `OnTilePostProcessFeature.cs:105`). It can shader-resolve an MSAA source when `SystemInfo.supportsMultisampledShaderResolve` (`OnTilePostProcessPass.cs:40, 191-194`).
- Verify: Render Graph Viewer: on-tile pass merged with the scene pass, no scene colour store.
- Evidence: E1 (Bjørge) and E4 (URP source).
- Sources: Bjørge notes p. 8-10; URP source above.
- Overlaps: post-processing.md On Tile Post Processing agrees. urp-tile-vrs-depth-fetch.md lists MSAA as forcing a store in Tile-Only Mode; the on-tile post pass does accept an MSAA input (see MOB-F06 note). Coordinator should check with URR.

### ARC-F05: Compute or storage-image writes switch off mobile framebuffer compression
- Topics: compute, bandwidth, formats, mobile
- Claim: Arm: `VK_IMAGE_USAGE_STORAGE_BIT` or `VK_IMAGE_CREATE_ALIAS_BIT` stops AFBC; `TRANSIENT_ATTACHMENT_BIT` or `MUTABLE_FORMAT_BIT` also stop it before Valhall; `imageLoad`/`imageStore` on a texture rendered as an attachment triggers decompression; read previous fragment output with `texture()`/`texelFetch()`. Qualcomm: compute, linear tiling, CPU readback, fragment shading rate or density map, alias, mutable format and sparse images "almost certainly disable UBWC".
- Mechanism: the compressed layout is only written by the tile write-back path; random-access writes bypass it.
- Conditions: a compute post pass loses compression on its output and can force decompression of its input; fragment post keeps both (MOB-F28 gives the pipeline-bubble reason). Compute can still win when it removes passes.
- Applies to: Mali (AFBC), Adreno (UBWC); Vulkan, GLES.
- Unity 6.7: `RenderTextureDescriptor.enableRandomWrite` / Render Graph `TextureDesc.enableRandomWrite` request UAV use. URP STP sets it on its full-resolution output (`<pkg>/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/StpPostProcessPass.cs:101-102`); GTAO, SSR pyramids, volumetric fog also use it. That Unity maps it to `STORAGE_BIT` on Vulkan is likely but unverified (native code).
- Verify: Vulkan `VkImageCompressionPropertiesEXT` via a capture tool; external bandwidth A/B fragment vs compute version.
- Evidence: E1 (Arm 8.8, 8.9, 9.1; Qualcomm) and E4 for the URP flags.
- Sources: Arm guide 8.8, 8.9, 9.1; Qualcomm 80-78185-2 (UBWC).
- Overlaps: MOB-F28/F31/F33 and gpu-tile-based-shaders.md ("Post: fragment first") agree; the compression-loss list and the Unity flag mapping are new.

### ARC-F06: AFBC format support decides whether URP's HDR target is compressed on Mali
- Topics: formats, bandwidth, mobile, unity-compat
- Claim: AFBC (Mali-T760 and later; Vulkan partial from G71, full from G31/G51/G76) needs 1 sample, 2D, optimal tiling. Valhall: any format of 32 bits or less; RGBA16 including float from Mali-G710. The Bifrost list contains RGBA8, RGB10A2 and R8/RG8 but not B10G11R11 or RGBA16F.
- Mechanism: compression is per format in the hardware path.
- Conditions: on Bifrost, URP's default HDR target (B10G11R11, F01) and RGBA16F intermediates are uncompressed per this list; on Valhall before G710, B10G11R11 is compressed but RGBA16F is not. That makes HDR 64 Bits (or an alpha-needing camera) cost more than the bpp ratio alone on those GPUs (inference, E0).
- Applies to: Mali by generation; Vulkan (the GLES list was not given).
- Unity 6.7: HDR Precision on the URP Asset; format chosen in `UniversalRenderPipelineCore.cs:1499-1512`; custom passes choose `GraphicsFormat`.
- Verify: Arm Streamline external bytes per pass, or the Vulkan compression query, on the target GPU.
- Evidence: E1 (Arm 8.9); the URP consequence is E0.
- Sources: Arm guide 8.8, 8.9.
- Overlaps: MOB-F09 (prefer 32-bit HDR) agrees and gains a compression reason.

### ARC-F07: Multisampled surfaces are never AFBC-compressed: resolve on tile before post
- Topics: antialiasing, bandwidth, mobile
- Claim: AFBC requires `VK_SAMPLE_COUNT_1_BIT`. Qualcomm: lazily allocated memory for MSAA attachments, each resolve attachment in exactly one subpass, MSAA 2x likely practically free.
- Mechanism: a stored multisampled colour target is both N times larger and uncompressed; the on-tile resolve writes one compressed single-sample image.
- Conditions: post must read the resolved single-sample texture; any pass that reads the samples later (custom resolve, depth-based effects on MSAA depth) forces the full store.
- Applies to: Mali (AFBC rule), Adreno; Vulkan.
- Unity 6.7: URP resolves at the end of the native pass; `RenderTextureMemoryless.MSAA`; on-tile post can shader-resolve (F04).
- Verify: Render Graph Viewer store action Resolve and no MSAA store.
- Evidence: E1.
- Sources: Arm guide 8.9; Qualcomm 80-78185-2 (MSAA).
- Overlaps: MOB-F06 and gpu-tile-based.md (resolve on tile) agree; the compression reason is new.

### ARC-F08: Transaction elimination saves only on pixels identical to last frame
- Topics: bandwidth, mobile
- Claim: Arm transaction elimination skips writing tiles whose signature matches the previous frame; conditions: 1 sample, 1 mip, colour attachment, not transient, effective 16x16 tile; layout transitions to an unsafe layout (including `GENERAL`, storage use) invalidate the signatures. Benefit: games with many static opaque overlays.
- Mechanism: per-tile CRC compared before write-back.
- Conditions (theory, E0): full-screen effects that change every pixel each frame (animated film grain, temporal dither, TAA jitter, animated noise) make every tile differ, so the final target loses this saving; effects that leave static UI regions unchanged keep it. No Arm measurement of post's effect on TE was found.
- Applies to: Mali; the GLES and Vulkan paths.
- Unity 6.7: no control; Film Grain and dithering are URP Volume/camera settings.
- Verify: Mali counter for killed tile writes, with and without the effect.
- Evidence: E1 (TE rules); the post consequence is E0.
- Sources: Arm guide 7.10.
- Overlaps: not covered.

### ARC-F09: Adreno: fewer targets and lower resolution mean fewer bins; blit-upscale beats a quad
- Topics: upscaling, mobile, architecture
- Claim: Qualcomm: use the lowest render resolution that looks good, then upscale (preferring Adreno Neural Fusion on Adreno 850+, then Snapdragon GSR, then framebuffer blits); upscaling with a framebuffer blit is faster than drawing a full-screen quad that samples the low-resolution target; Android SurfaceFlinger rescales a smaller surface to native with bilinear filtering; post can run at lower resolution while geometry stays at 1:1; fewer simultaneous render targets and fewer MSAA samples reduce bins.
- Mechanism: blits use dedicated hardware; bin count scales with target bytes per pixel and resolution.
- Conditions: bilinear upscaling blurs UI and text; render UI at native.
- Applies to: Adreno; Android.
- Unity 6.7: URP Render Scale and Upscaling Filter; the final blit is a shader pass, not `vkCmdBlitImage` (unverified whether any URP path uses a hardware blit). Snapdragon GSR is not built in to URP (custom); Unity's Android Resolution Scaling (Fixed DPI) changes the surface size, so SurfaceFlinger scales (see F21).
- Verify: Snapdragon Profiler bin count and GPU time.
- Evidence: E1.
- Sources: Qualcomm 80-78185-2 (resolution, blits, binning).
- Overlaps: urp-upscaling.md not contradicted.

### ARC-F10: Every full-screen write must say "all pixels": otherwise Render Graph loads or clears it
- Topics: render-graph, bandwidth, architecture, unity-compat
- Claim: Render Graph picks `Load` for a written attachment that existed before the native pass, `Clear` for a graph-created one used first, and `DontCare` only when the access includes `Discard` (`AccessFlags.WriteAll`). Apple: load is "significantly slower" than clear or don't-care, clear costs a write per pixel, don't-care is free. PowerVR: Preserve (load) is "an entire round-trip to main memory"; clear and don't-care practically equal. AMD: skip a clear when every pixel is written; use Discard / `LOAD_OP_DONT_CARE`.
- Mechanism: a tiler loads the whole target into tile memory before shading; a desktop GPU reads or fast-clears metadata.
- Conditions: only valid when the pass writes every pixel of the viewport (full-screen triangle, no `clip`, no subrect viewport, all channels). A partial write after don't-care shows garbage on tilers only.
- Applies to: all GPUs; largest effect on tilers (Load into an imported backbuffer on every post pass).
- Unity 6.7: `builder.SetRenderAttachment(dst, 0, AccessFlags.WriteAll)`; logic in `<pkg>/com.unity.render-pipelines.core/Runtime/RenderGraph/Compiler/NativePassCompiler.cs:1554-1632`, flag in `RenderGraph.cs:42-45`. URP Uber and Final Blit pick `WriteAll` only for a default viewport without alpha output (`UberPostProcessPass.cs:126-141`, `FinalBlitPass.cs:167`); Final Post, FSR1, Motion Blur, Panini, SMAA and the Full Screen Pass feature (`FullScreenPassRendererFeature.cs:252`) use `Write` (URR should check whether that costs a clear or load in practice).
- Verify: Render Graph Viewer load audit ("FullyRewritten" vs "LoadPreviouslyWritten"/"ClearCreated").
- Evidence: E4 (core source) for Unity; E1 vendors.
- Sources: NativePassCompiler.cs above; Apple "Setting load and store actions"; PowerVR "Render Pass Optimisations"; AMD RDNA guide (clears).
- Overlaps: MOB-F02 and gpu-tile-based.md ("Load and store only what is used") agree; the per-pass URP list is new.

### ARC-F11: Apple lossless compression: automatic for render targets, lost with shaderWrite or pixelFormatView
- Topics: formats, bandwidth, compute, mobile
- Claim: from `MTLGPUFamily.apple5` (A12), Metal attempts lossless compression for textures that are not block-compressed, not buffer-backed, and whose usage excludes `unknown`, `shaderWrite` and `pixelFormatView`; private or render-target textures are GPU-optimised by default. Apple's counters talk: lossless compression for run-time textures has "a big impact" on bandwidth.
- Mechanism: compression metadata kept with the texture; reads and writes move fewer bytes, footprint grows slightly.
- Conditions: a post target written by compute (`shaderWrite`) or viewed in another format (sRGB/linear views) is not compressed. CPU read-back of a GPU-optimised target can be slower.
- Applies to: Apple A12+ and M-series; Metal.
- Unity 6.7: `enableRandomWrite` (STP output, F05) presumably sets `shaderWrite`; whether Unity sets `pixelFormatView` for sRGB render textures is unverified (open question).
- Verify: Xcode Metal debugger texture properties (compression shown per texture: unverified UI label); memory bandwidth counter A/B.
- Evidence: E1.
- Sources: Apple "Optimizing texture data"; WWDC20 10603.
- Overlaps: not covered; parallels F05 (Mali, Adreno).

### ARC-F12: Apple: no VRAM, post is often texture-sampler bound, and the bandwidth counter can exceed DRAM rate
- Topics: measurement, formats, mobile
- Claim: Apple GPUs have no video memory (unified memory, shared with the CPU); in Apple's demo the post-processing passes were texture-sampler limited; 128-bit formats such as RGBA32Float sample at quarter rate and are often used for post noise textures and LUTs; the Memory Bandwidth counter can show bursts above real DRAM throughput because of the system level cache.
- Mechanism: texture unit rate per format; SLC hits counted as transfers.
- Conditions: use RGBA8/RGBA16F or packed formats for post LUTs and noise; read bandwidth counters over a whole pass, not peaks.
- Applies to: Apple GPUs; Metal.
- Unity 6.7: format choice for user LUTs, noise and custom intermediates (`GraphicsFormat`); URP's internal LUT format belongs to CLR.
- Verify: Xcode GPU counters: Texture Sample limiter, Memory Bandwidth.
- Evidence: E1 (Apple talk; demo E2 without bandwidth figures).
- Sources: WWDC20 10602, 10603.
- Overlaps: MOB-F22 (Mali texture rates) is the Mali counterpart; agrees.

### ARC-F13: Framebuffer compression pays most on render-to-texture post chains (PVRIC data)
- Topics: bandwidth, formats, mobile
- Claim: PVRIC is lossless, typically about 2:1, applied to intermediate render targets (post, separable blurs, SSAO, DoF, tone mapping, resolution scaling) and optionally the display. On a PowerVR GE8310 (Synaptics BG5CT, Android), Angry Birds 2, which renders to an intermediate target and blits, saved 43% system-wide bandwidth and up to 18% memory power (5 s clip); Minecraft, with few uncompressed images, 2.4%.
- Mechanism: intermediates are written and read back once per frame, so halving them halves that traffic.
- Conditions: no gain on block-compressed textures or non-image traffic; gain depends on content entropy (noise, grain compress poorly: inference E0).
- Applies to: PowerVR Series8XE and later with PVRIC; the same logic for AFBC, UBWC, Apple, DCC.
- Unity 6.7: no control; keep intermediates in formats and usages the hardware compresses (F05, F06, F11).
- Verify: vendor bandwidth counters with and without the intermediate.
- Evidence: E2 (Imagination measurement, not Unity).
- Sources: Imagination PVRIC blog.
- Overlaps: not covered.

### ARC-F14: Desktop compression (AMD DCC): shader-readable and UAV flags cost ratio; partial writes decompress
- Topics: formats, bandwidth, compute
- Claim: AMD DCC (GCN 1.2+, RDNA): shaders read compressed data directly, render-target-to-texture transitions are no-ops; targets flagged shader-readable compress less; a writable UAV flag disabled compression in the 2016 article, while the 2023 RDNA guide says storage usage blocks colour compression only before GCN 3; partial (masked) writes need read-decompress-write; write all channels; clear to 0/1 values; skip clears when every pixel is written; mipmapped render target arrays get no compression.
- Mechanism: block delta encoding in the colour block.
- Conditions: post targets are always shader-readable (sampled later), so they compress less than pure attachments; `ColorMask RGB` on an RGBA post target is a partial write. Check current behaviour in RGP (the article says so).
- Applies to: AMD GCN 1.2+, RDNA; D3D12, Vulkan.
- Unity 6.7: `ColorMask`, `enableRandomWrite`, clear values (Render Graph texture `clearColor`); no direct DCC control.
- Verify: RGP resource/barrier view (DCC decompress events).
- Evidence: E1.
- Sources: https://gpuopen.com/dcc-overview/; AMD RDNA guide.
- Overlaps: gpu-desktop-architectures.md does not cover compression; DSK-F26 agrees on UAV costs. Two AMD sources disagree on UAV + DCC by generation (2016 vs 2023): coordinator should state the 2023 rule and say "verify in RGP".

### ARC-F15: Adreno and Quest: a lone full-screen pass often runs in direct mode; loads and stores are visible as ms
- Topics: architecture, xr, mobile, measurement
- Claim: Meta (Quest/Quest 2, Snapdragon 835/XR2, 1 MB tile memory): full-screen quads without depth or MSAA run in direct mode, bypassing tiling and fixed foveated rendering; an extra full-screen pass costs a fixed store and load set by resolution and bandwidth, not draw count. Example capture (1216x1344, 2x MSAA, 28 bins, 10.62 ms total): LoadColor 0.71 ms, StoreColor 1.525 ms, LoadDepthStencil 0.828 ms, StoreDepthStencil 0.871 ms; about 1.5 ms of loads were avoidable. Subpasses suit tonemapping and vignette, not bloom or DoF; an intermediate subpass that resolves MSAA forces a store and reload.
- Mechanism: FlexRender picks direct mode for few draws (Qualcomm); direct mode writes system memory like an immediate-mode GPU.
- Conditions: GLES path (foveation by compositor) differs from Vulkan (fragment density map on any pass). Numbers are one capture, not a benchmark.
- Applies to: Adreno 540/650 class (Quest, Quest 2), likely later Adreno XR.
- Unity 6.7: Vulkan + URP Render Graph merging; on-tile post (F04); foveation of post passes: xr-resolution-foveation.md.
- Verify: `ovrgpuprofiler` trace or GPU systrace: bins, LoadColor/StoreColor stages.
- Evidence: E2 (Meta capture outside Unity's current versions) and E1 (Qualcomm).
- Sources: Meta blog; Qualcomm 80-78185-2 (FlexRender).
- Overlaps: xr-multiview-tiles.md (on-tile rendering) agrees; MOB-F34 (FlexRender) agrees.

### ARC-F16: Compute versus fragment for full-screen passes: the vendors contradict each other
- Topics: compute, architecture, platform
- Claim: AMD RDNA guide: "use a compute shader for full-screen passes", up to about 2% over a quad (no helper lanes at triangle edges, better cache hits; divergent work faster in compute before RDNA 3 because pixel waves can block on export). Arm and Qualcomm: fragment first for post (tile write-back, AFBC/UBWC, transaction elimination; compute must flush to memory and disables UBWC). Intel Gen11/Xe-LP: avoid compute in bandwidth-limited binned passes, yet recommends compute post AA (CMAA 2.0).
- Mechanism: desktop compute skips raster and export limits; tilers lose compression and the tile path.
- Conditions: on desktop the gain is small and divergence-dependent; on tilers compute loses unless it removes passes (shared neighbourhood data, FFT, SPD-style reductions). Never port one vendor's rule to another.
- Applies to: AMD (compute), Mali/Adreno (fragment), Intel (pass-dependent).
- Unity 6.7: both exist: `AddRasterRenderPass` vs `AddComputePass`; URP ships fragment post except STP and some AO/SSR paths (F05).
- Verify: per-platform A/B GPU time and DRAM bytes.
- Evidence: E1 (vendor guides).
- Sources: AMD RDNA guide; Arm guide 9.1; Qualcomm 80-78185-2; Intel Gen11 and Xe-LP guides.
- Overlaps: DSK-F26 and MOB-F28 each state one side; gpu-tile-based-shaders.md ("Post: fragment first") agrees for mobile. The coordinator must keep the platform split explicit.

### ARC-F17: One full-screen triangle, not a two-triangle quad
- Topics: architecture, uber
- Claim: Intel Xe-LP: use one triangle covering the screen; the shared diagonal of a quad gives sub-optimal utilisation. AMD: a triangle does not fill a wave's 8x8 pixel tile; helper lanes at edges cost up to about 2% versus compute.
- Mechanism: pixel quads and wave tiles straddling the diagonal are shaded twice or partly empty; also a second triangle's setup.
- Conditions: small gain per pass, larger for many cheap passes (bloom mip chains). Scaled or viewport blits may need a quad.
- Applies to: all GPUs (vendor statements from Intel, AMD).
- Unity 6.7: built in: core `Blitter` draws a full-screen triangle (`DrawProcedural` with 3 vertices or a 3-vertex mesh) and keeps a quad mesh for quad blits (`<pkg>/com.unity.render-pipelines.core/Runtime/Utilities/Blitter.cs:215-228, 352-354`); `GetFullScreenTriangleVertexPosition` in `ShaderLibrary/Common.hlsl:1613-1622`.
- Verify: custom passes: draw 3 vertices with the Common.hlsl helpers, not a quad mesh.
- Evidence: E1 (vendors), E4 (Unity source).
- Sources: Intel Xe-LP guide; AMD RDNA guide; Blitter.cs.
- Overlaps: URS/URR may record the Blitter detail; no knowledge/ topic yet.

### ARC-F18: The same pass is a different share of the budget: discrete, integrated, mobile
- Topics: bandwidth, platform, architecture
- Claim: Qualcomm HPG 2019 table: RTX 2080 Ti 616 GB/s (dedicated GDDR), GTX 1050 112 GB/s, Galaxy S10 (Snapdragon 855) 33 GB/s, low-end phone 4 GB/s; Adreno 640 34.1 GB/s system memory versus about 300 GB/s tile memory; Xbox One 68 GB/s DDR3 plus 200 GB/s ESRAM. Mobile GPUs share LPDDR with other IP and get low priority. Apple: no video memory, unified memory. Intel: GPU and CPU share the last-level cache and DRAM.
- Mechanism (theory, E0): a 1080p RGBA16F pass at 60 Hz (2.0 GB/s, F01) is about 0.3% of 616 GB/s but about 6% of 33 GB/s; ten such passes are 60% of that phone's total, shared with CPU and display.
- Conditions: shared-memory GPUs also lose bandwidth to CPU traffic; desktop compression and caches cut real bytes further. Figures are 2019 parts.
- Applies to: all.
- Unity 6.7: quality tiers per platform (knowledge/rendering-engine/quality-tiers.md).
- Verify: DRAM counters per platform; on integrated GPUs, run with CPU load representative of the game.
- Evidence: E1 (vendor deck figures), E0 (share arithmetic).
- Sources: Qualcomm HPG 2019 deck slides 3-4; Apple WWDC20 10602/10603; Intel Gen9/OpenCL memory docs via search summary (not read in full).
- Overlaps: gpu-load.md not contradicted.

### ARC-F19: Intel integrated GPUs bin too (PTBR): render pass discard rules apply there
- Topics: architecture, platform, bandwidth
- Claim: Intel Gen11 position-only tile-based rendering keeps per-tile data in L3 to cut external bandwidth; for bandwidth-limited passes use triangle lists or strips, end passes with `DISCARD` (D3D12) or `STORE_OP_DONT_CARE` (Vulkan), avoid tessellation, geometry and compute in them, no read-after-write inside a pass. Xe-LP: fewer and narrower render targets help lower caches; a UAV bind flag on a resource never used as UAV may disable compression; fast clears through the API with 128-bit horizontal and 64-bit vertical alignment.
- Mechanism: binning plus on-die per-tile storage, like mobile tilers but in L3.
- Conditions: when the driver enables PTBR is not documented.
- Applies to: Intel Gen11, Xe-LP; D3D12, Vulkan.
- Unity 6.7: Render Graph native render passes on D3D12/Vulkan apply the same load/store decisions (F10); `enableRandomWrite` only where needed.
- Verify: Intel GPA render pass view.
- Evidence: E1.
- Sources: Intel Gen11 guide; Intel Xe-LP guide.
- Overlaps: urp-tile-vrs-depth-fetch.md says Tile-Only gives no bandwidth gain off tile-based GPUs; Intel PTBR is a partial exception worth noting (unverified whether Unity treats Intel as tile-based).

### ARC-F20: Bandwidth is power: about 150 pJ per byte on old LPDDR
- Topics: bandwidth, mobile
- Claim: Arm (2013): a mobile memory system moves about 4-8 GB/s at about 150 pJ per byte (ballpark for 2x32 LPDDR2), 0.6-1.2 W, against a GPU budget of about 1 W; transaction elimination removed about 75% of tile writebacks in an Angry Birds capture on a Mali-T604 prototype (6.5 to 3.4 MB per frame). Qualcomm (2019): GPU and memory are the dominant power consumers in a Fortnite silicon measurement; LP5 is 20% more power-efficient than LP4X; 6-8 W is the absolute handheld limit.
- Mechanism (theory, E0): 150 pJ/byte is 150 mW per GB/s; one 1080p RGBA16F post pass at 60 Hz (2 GB/s) would be about 0.3 W at that rate. Newer LPDDR is cheaper per byte; no current figure was found.
- Conditions: order of magnitude only; use it to rank, not to budget.
- Applies to: mobile and XR SoCs.
- Unity 6.7: n/a.
- Verify: device power rails (Snapdragon Profiler, Arm Streamline power, Xcode energy gauge) with and without the pass.
- Evidence: E1 (vendor statements), E0 (conversion).
- Sources: Arm 2013 blog; Qualcomm HPG 2019 deck slides 3, 5, 10.
- Overlaps: mobile.md (idle margin, thermals) agrees in direction.

### ARC-F21: Post cost shows up as throttled clocks after minutes, not in the first frames
- Topics: mobile, measurement, platform
- Claim: Android: devices sustain peak performance only for a limited time before thermal throttling; `getThermalHeadroom(forecastSeconds)` returns 0 (none) to 1 (severe), polled at most every 10 s; once overheated the workload must drop below the sustainable level. Qualcomm: profile at least 10 minutes of continuous play, plugged and unplugged; under thermal stress cut non-essential post-processing first, then particles and dynamic lights, before frame rate; render lower and upscale (GSR).
- Mechanism: post adds both ALU and DRAM energy (F20); DVFS lowers GPU clocks, so the same pass takes longer.
- Conditions: a short benchmark measures peak, not sustained cost; compare GPU time at minute 1 and minute 10.
- Applies to: Android (API 30+ for the Java API), iOS has only a thermal state; XR headsets.
- Unity 6.7: Adaptive Performance (mobile.md, quality-tiers.md); Volume weights or post feature toggles per thermal level are custom.
- Verify: frame time and GPU clock trace over 10+ minutes; thermal headroom log.
- Evidence: E1.
- Sources: Android ADPF Thermal page; Qualcomm 2025 blog.
- Overlaps: mobile.md (Thermal adaptation, idle margin) agrees; adds "post first" ordering.

### ARC-F22: High-DPI phones: post cost follows pixel count, so lower the render resolution, not the effect list only
- Topics: mobile, upscaling, bandwidth, platform
- Claim: Bjørge: high-end phones have small displays with very high resolution, so native rendering plus post is often out of question; render as low as quality allows and upscale. Qualcomm: lowest resolution that looks good, SurfaceFlinger rescales a smaller surface bilinearly. Unity Android FixedDPI scales by min(Target DPI x Factor / Screen DPI, 1); Blit Type Always renders to an offscreen buffer and blits, "usually slower" than Never.
- Mechanism: every full-resolution pass scales with pixels (F01); 3120x1440 has 2.2x the pixels of 1080p.
- Conditions: UI and text need native resolution; Render Scale plus upscaling filter keeps UI native, FixedDPI scales everything.
- Applies to: Android, iOS (no FixedDPI; Render Scale).
- Unity 6.7: Player > Resolution Scaling Mode FixedDPI, `QualitySettings.resolutionScalingFixedDPIFactor`, Blit Type Never/Auto; URP Render Scale.
- Verify: GPU time and DRAM bytes at native vs scaled; Frame Debugger for an extra final blit.
- Evidence: E1.
- Sources: Bjørge notes p. 9; Qualcomm 80-78185-2; Unity Android Player settings page.
- Overlaps: post-processing.md (lower Max Iterations on high-DPI) and urp-upscaling.md agree.

### ARC-F23: MSAA before post: hardware resolve is cheapest; HDR resolve leaves bright edges aliased
- Topics: antialiasing, architecture, formats
- Claim: tilers resolve on tile at store (F07, MOB-F06); an intermediate subpass that resolves MSAA forces a store and reload, and Adreno 540/650 read two input-attachment subsamples in parallel, not four (Meta). Pettineo (2012, AMD and NVIDIA GPUs unnamed): every custom resolve ran slower than the hardware resolve, worse on AMD; resolving linear HDR lets bright samples dominate, and tone-map-before-resolve needs special handling in an HDR post chain. AMD: 4x MSAA or less.
- Mechanism: hardware resolve uses compressed sample metadata; custom resolve reads every sample in a shader.
- Conditions: URP resolves linear HDR before post (standard resolve); custom tonemap-aware resolve only if edge quality demands it, and measure.
- Applies to: all; costs differ by architecture.
- Unity 6.7: URP MSAA setting; on-tile post shader resolve on tilers (F04); TAA in XR requires MSAA off (Unity XR page).
- Verify: Render Graph Viewer resolve store; GPU time of resolve; image compare at bright edges.
- Evidence: E2 (Pettineo, Meta), E1 (AMD).
- Sources: Meta blog; Pettineo blog; AMD RDNA guide; Unity XR compatibility page.
- Overlaps: MOB-F06/F07 agree.

### ARC-F24: Stereo multiplies post by pixels; single-pass saves draws, not shading
- Topics: xr, bandwidth, architecture
- Claim: URP renders both eyes to texture arrays in single-pass instanced or multiview; post shaders sample the array slice per eye (`TEXTURE2D_X` style macros, `UNITY_DECLARE_SCREENSPACE_TEXTURE` in Built-in); URP doubles instance counts with `SetInstanceMultiplier`. Every URP post effect runs per eye (motion blur sets per-eye matrices); STP is unsupported on untethered devices; TAA needs MSAA off in XR. Unity advises on-tile post on untethered XR, and disabling HDR, Opaque/Depth Texture and SSAO there. The occlusion mesh limits post to visible pixels.
- Mechanism (theory, E0): two eyes of 2048x2048 are 8.4 M pixels, about 4K (F01: 67 MB per 4-bpp pass); at 72-90 Hz one pass is 4.8-6.0 GB/s.
- Conditions: with the occlusion mesh URP Uber uses `AccessFlags.Write` instead of `WriteAll` (`UberPostProcessPass.cs:140-141`), trading masked shading for a load or clear on the target.
- Applies to: URP XR; Vulkan multiview on Quest-class tilers, D3D12/Vulkan instanced on PC VR.
- Unity 6.7: as listed; Render Graph Viewer to confirm one merged pass.
- Verify: GPU time with post on/off per eye count; ovrgpuprofiler stores.
- Evidence: E1 (Unity manual), E4 (URP source lines), E0 (traffic).
- Sources: Unity XR compatibility, untethered optimization and single-pass pages; `<pkg>/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/MotionBlurPostProcessPass.cs:137-158`, `UberPostProcessPass.cs:136-185`.
- Overlaps: xr-multiview-tiles.md and xr-resolution-foveation.md agree.

### ARC-F25: XR final passes: foveation is skipped so the device can use direct mode
- Topics: xr, architecture, mobile
- Claim: Meta: full-screen quads without depth or MSAA run in direct mode, which bypasses tiling and fixed foveated rendering. URP 17.7 disables foveated rasterization on screen-space passes when the XR plug-in requests `skipFDMForFinalPasses` "to allow Direct mode on the device"; the Unity 6.7 manual: with OpenXR 1.19+ Unity skips foveation on URP post and final blit, which lowers GPU time only in projects without MSAA.
- Mechanism: a fragment density map forces binned rendering; a cheap full-screen pass is faster in direct mode at full density.
- Conditions: with MSAA the trade differs; profile both.
- Applies to: Quest-class Adreno, Vulkan, OpenXR 1.19+.
- Unity 6.7: automatic (`UberPostProcessPass.cs:180-186`).
- Verify: ovrgpuprofiler: post pass shown as one bin (direct).
- Evidence: E4 (URP source) and E1 (manual, Meta).
- Sources: Meta blog; Unity untethered optimization page; URP source above.
- Overlaps: xr-resolution-foveation.md states the 6.7 change; this adds the direct-mode reason.

### ARC-F26: Web: WebGPU makes B10G11R11 render targets optional; WebGL has no on-tile path
- Topics: platform, formats, bandwidth
- Claim: WebGPU CRD 2026-11-16: `rg11b10ufloat` is renderable, blendable and multisampled only with the optional `rg11b10ufloat-renderable` feature; `rgba16float` renders, blends and resolves in core, storage write-only/read-only by default; `maxColorAttachmentBytesPerSample` default 32 (rgba8unorm and rgba16float both cost 8); a `TRANSIENT_ATTACHMENT` usage exists and requires store op discard; no framebuffer fetch or input attachments. WebGL2: RGBA16F and R11F_G11F_B10F are colour-renderable only with `EXT_color_buffer_float`.
- Mechanism: browsers expose the lowest common format set.
- Conditions (inference, E0): URP picks B10G11R11 only if `SystemInfo.IsFormatSupported(..., Blend)` (`UniversalRenderPipelineCore.cs:1506`); without the feature HDR falls back to RGBA16F, doubling post traffic. Whether Unity's WebGPU back end requests the feature, and maps transient textures to `TRANSIENT_ATTACHMENT`, is unverified.
- Applies to: WebGPU, WebGL2.
- Unity 6.7: WebGL cannot use Tile-Only (MOB-F39); web-graphics.md strip settings.
- Verify: log `SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32, GraphicsFormatUsage.Blend)` in the browser build.
- Evidence: E1 (spec, MDN); E0 for the URP consequence.
- Sources: WebGPU CRD (limits table, 6.1.2 usages, 25.12, 26.1.1); MDN.
- Overlaps: web-graphics.md does not cover formats; MOB-F39 agrees on WebGL.

### ARC-F27: NVIDIA: R11G11B10 over RGBA16F; small targets are not compressed; use API clears
- Topics: formats, bandwidth
- Claim: NVIDIA: prefer `R11G11B10_FLOAT` to `R16G16B16A16_FLOAT` for bandwidth; render targets, depth and textures/UAVs larger than 512x512 are compressed, smaller ones and block-compressed ones are not; never use clear shaders instead of API clears; fast-clear colours are limited per frame (25 on Ampere, 10 on Turing).
- Mechanism: compression tiers by size; clear hardware path.
- Conditions: bloom and DoF mips below 512x512 move little data anyway; the size rule matters for full-resolution intermediates only.
- Applies to: NVIDIA Turing, Ampere (named); D3D12.
- Unity 6.7: URP HDR 32 Bits (B10G11R11) by default (F01); Render Graph clears through the API.
- Verify: Nsight Graphics range profiler, memory throughput.
- Evidence: E1.
- Sources: NVIDIA Memory and Resources; NVIDIA Clears.
- Overlaps: MOB-F09 (32-bit HDR on mobile) agrees; the same advice holds on NVIDIA desktop.

### ARC-F28: Vendor rules that conflict, for the coordinator to keep apart
- Topics: platform, architecture
- Claim: (a) compute vs fragment for post (F16). (b) Clear cost: Apple says clear costs a write per pixel and don't-care is free; PowerVR calls them practically equal; AMD prefers skipping clears. Use `WriteAll` (don't-care) for full-screen writes everywhere (F10). (c) UAV and compression: off on Mali, Adreno, Apple, likely Intel; AMD keeps compression with storage usage from GCN 3 per the 2023 guide, while the 2016 DCC article says UAV disables it (F05, F11, F14). (d) Clear colours: AMD fast clears need 0/1 values; NVIDIA accepts any colour but limits the count. (e) Depth format: NVIDIA lists D24/D16 as optimal; AMD says D24 costs the same as D32 (not post-specific). (f) MSAA 2x "practically free" (Qualcomm, PowerVR) vs desktop sample storage in DRAM.
- Mechanism: different memory hierarchies and compression designs.
- Conditions: phrase each rule with its vendor and generation.
- Applies to: as named.
- Unity 6.7: per-platform quality settings or shader variants where a choice matters.
- Verify: per-vendor A/B.
- Evidence: E1 (each side documented).
- Sources: as in F05, F10, F11, F14, F16, F27.
- Overlaps: gpu-desktop-architectures.md and gpu-tile-based.md each hold one side; no contradiction inside one topic.

### ARC-F29: In a post chain only same-pass attachments can be memoryless; sampled intermediates cannot
- Topics: render-graph, bandwidth, mobile, unity-compat
- Claim: Apple: memoryless textures exist only during one render pass, cannot be loaded or stored, and suit attachments used within one pass (depth, stencil, fully transient MSAA). Render Graph marks a graph texture memoryless only when it lives inside one native pass and is not global (MOB-F03). A post intermediate sampled by a later pass (bloom mips, DoF, TAA history, scene colour read by blur) must have memory and a store.
- Mechanism: neighbourhood sampling reads outside the current tile, which tile memory cannot serve (F04).
- Conditions: the scene depth and MSAA colour can still be memoryless before post if nothing samples them later (Depth Texture, Opaque Texture, depth-based post force a store); on-tile post keeps scene colour memoryless only when every effect is per-pixel.
- Applies to: tilers with memoryless support (Metal, Vulkan lazily allocated).
- Unity 6.7: automatic in Render Graph; `RenderTexture.memorylessMode` for imported textures; check `SystemInfo.supportsMemorylessTextures`.
- Verify: Render Graph Viewer resource list (memoryless flag) and store actions.
- Evidence: E1 (Apple), E4 via MOB-F03 (core source).
- Sources: Apple "Choosing a resource storage mode for Apple GPUs", "Setting load and store actions"; MOB-F03.
- Overlaps: xr-multiview-tiles.md ("only memoryless intermediate textures stay on-tile") and MOB-F03 agree; this adds which post resources can never qualify.

## Rejected
- "Compute is faster for post-processing" as a general rule: AMD measured up to about 2% on desktop; Arm and Qualcomm advise the opposite on mobile (F16).
- "Clears are free on tilers": Apple documents a per-pixel cost; PowerVR says clear and don't-care are equal. Rule kept as "declare WriteAll" instead (F10).
- Qualcomm HPG 2019 Fortnite power split percentages: the chart text did not map labels to values reliably; only the "GPU and memory dominate" statement is kept (F20).
- The "14x" dual-filter speed-up as a measured Unity-relevant figure: only the Arm blog states it; the slide chart was not read (F03).
- Arm's 150 pJ/byte as a current budget number: LPDDR2-era ballpark; kept as order of magnitude only (F20).

## Open questions
- Does Unity create Vulkan images with `ALIAS_BIT` or `MUTABLE_FORMAT_BIT` for Render Graph pooled textures or sRGB/linear views? Either would disable UBWC (Qualcomm) and, for alias, AFBC (Arm) on every intermediate post texture.
- Does `enableRandomWrite` map to `VK_IMAGE_USAGE_STORAGE_BIT` in Unity's Vulkan back end (native code, not in packages)?
- Does Unity's Metal back end set `MTLTextureUsagePixelFormatView` on sRGB render textures (would disable Apple lossless compression, F11)?

- Consoles: no public, citable post-processing guidance found beyond spec figures (Xbox One via the Qualcomm deck); PS5/Xbox Series notes need an NDA-free source.
- Does Unity's WebGPU back end request `rg11b10ufloat-renderable` and use `TRANSIENT_ATTACHMENT` for memoryless/transient textures (F26)?
- Does any URP 17.7 upscale path use a hardware blit (`vkCmdBlitImage`), which Qualcomm says beats a full-screen quad (F09)?
- Does Unity treat Intel Gen11+/Xe integrated GPUs as tile-based for Tile-Only Mode or native render pass decisions (F19)?
- URR: do URP post passes that declare `AccessFlags.Write` on graph-created targets actually emit a clear or load in captures (F10)?

## Discovered sources
- Arm "Tile-Based Rendering" guide 102662: https://developer.arm.com/documentation/102662/0100/Overview (linked from the Unity XR page; general background)
- Arm Vulkan AFBC tutorial in the Khronos Vulkan samples (referenced by Arm guide 8.9; compression query example)
- Imagination, "PowerVR performance tips for Unreal Engine 4": https://blog.imaginationtech.com/powervr-performance-tips-for-unreal-engine-4/ (clears before render on tilers)
- NVIDIA, "Advanced API Performance: Vulkan Clearing and Presenting": https://developer.nvidia.com/blog/advanced-api-performance-vulkan-clearing-and-presenting (not read)
- Arm SIGGRAPH 2015 MMG slides (Andy): https://developer.arm.com/cfs-file/__key/communityserver-blogs-components-weblogfiles/00-00-00-20-66/siggraph2015_2D00_mmg_2D00_andy_2D00_slides.pdf (bandwidth and power; not read)
- Intel Gen9 performance guide and OpenCL memory hierarchy pages (shared LLC on integrated GPUs; not read in full)
