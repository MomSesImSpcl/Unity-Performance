# ARC: GPU architecture for full-screen and post-processing work

No benchmark was run. Vendor figures keep their GPU and conditions. Traffic figures marked "theory" are arithmetic, not measurements. `<pkg>` = `<Unity install>/BuiltInPackages` (17.7.0). General tile, compute and desktop shader rules already live on the shader branch (`research/shaders/findings/MOB.md`, `DSK.md`; `knowledge/shaders/gpu-tile-based.md`, `gpu-tile-based-shaders.md`, `gpu-desktop-architectures.md`); this file records only what is specific to post chains and full-screen passes.

## Sources reviewed
- Arm blog, "Post-processing effects on mobile: optimization and alternatives" (A. Provenzano, 2018-04-17): https://developer.arm.com/community/arm-community-blogs/b/mobile-graphics-and-gaming-blog/posts/post-processing-effects-on-mobile-optimization-and-alternatives (retrieved 2026-12-22; licence: re-use for informational, non-commercial or personal use only; status done)
- M. Bjørge, "Bandwidth-efficient rendering", SIGGRAPH 2015 Moving Mobile Graphics, speaker notes PDF: https://developer.arm.com/cfs-file/__key/communityserver-blogs-components-weblogfiles/00-00-00-20-66/siggraph2015_2D00_mmg_2D00_marius_2D00_notes.pdf (retrieved 2026-12-22; 36 pages; licence not stated, Arm hosted; status done for text; chart values exist only as images and were not read)
- Arm GPU Best Practices Developer Guide, 101897_0304_10_en, issue 10 (2025-02-07): https://documentation-service.arm.com/static/67a62b17091bfc3e0a947695 (retrieved 2026-12-22; licence Arm proprietary, non-confidential, facts only; status partial: 7.10, 8.8-8.10, 9.1; rest already in MOB)
- Qualcomm, Adreno GPU on Mobile: Best Practices, 80-78185-2: https://docs.qualcomm.com/bundle/publicresource/80-78185-2/topics/mobile_best_practices.md (retrieved 2026-12-22; revision not shown; licence Qualcomm proprietary; status done, all 170k characters)
- `<pkg>/com.unity.render-pipelines.universal` 17.7.0 (Unity Companion License; targeted reads, lines per finding)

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

## Rejected

## Open questions
- Does Unity create Vulkan images with `ALIAS_BIT` or `MUTABLE_FORMAT_BIT` for Render Graph pooled textures or sRGB/linear views? Either would disable UBWC (Qualcomm) and, for alias, AFBC (Arm) on every intermediate post texture.
- Does `enableRandomWrite` map to `VK_IMAGE_USAGE_STORAGE_BIT` in Unity's Vulkan back end (native code, not in packages)?

## Discovered sources
