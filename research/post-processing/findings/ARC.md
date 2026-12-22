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

## Rejected

## Open questions
- Does Unity create Vulkan images with `ALIAS_BIT` or `MUTABLE_FORMAT_BIT` for Render Graph pooled textures or sRGB/linear views? Either would disable UBWC (Qualcomm) and, for alias, AFBC (Arm) on every intermediate post texture.
- Does `enableRandomWrite` map to `VK_IMAGE_USAGE_STORAGE_BIT` in Unity's Vulkan back end (native code, not in packages)?
- Does Unity's Metal back end set `MTLTextureUsagePixelFormatView` on sRGB render textures (would disable Apple lossless compression, F11)?

## Discovered sources
