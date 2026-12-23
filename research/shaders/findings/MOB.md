# MOB: tile-based and mobile GPUs

No benchmark was run. Vendor figures carry their GPU and conditions. `<pkg>` = `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages` (17.7.0).

## Sources reviewed
- Arm GPU Best Practices Developer Guide 3.4, 101897_0304_10_en (2025-01-31): https://documentation-service.arm.com/static/67a62b17091bfc3e0a947695 (retrieved 2026-12-22; licence Arm proprietary, facts only; status partial: ch. 2, 3, 5, 7-10)
- Arm blog, Immortalis-G925 Fragment Prepass: https://developer.arm.com/community/arm-community-blogs/b/mobile-graphics-and-gaming-blog/posts/immortalis-g925-the-fragment-prepass (2026-12-22; licence not stated; done)
- Arm learning path, Mali Offline Compiler: https://learn.arm.com/learning-paths/mobile-graphics-and-gaming/ams/malioc/ (2026-12-22; licence not stated; partial)
- Qualcomm, Adreno GPU on Mobile: Best Practices, 80-78185-2: https://docs.qualcomm.com/bundle/publicresource/80-78185-2/topics/mobile_best_practices.md (2026-12-22; revision not seen; licence Qualcomm proprietary; partial, last ~30k characters unread)
- Qualcomm blog, Adreno low-power gaming (2025-08): https://www.qualcomm.com/developer/blog/2025/08/optimize-performance-and-graphics-for-adreno-gpu-low-power-gaming (2026-12-22; licence not stated; done)
- Meta, RenderDoc Meta Fork Vulkan shader stats: https://developers.meta.com/horizon/documentation/unreal/ts-renderdoc-shaderstats/ (2026-12-22; licence not stated; done)
- Apple Tech Talk 111373: https://developer.apple.com/videos/play/tech-talks/111373/ (2026-12-22; licence Apple proprietary; done)
- Apple WWDC23 10127: https://developer.apple.com/videos/play/wwdc2023/10127/ (same; done)
- Apple docs: GPU occupancy, inspecting shaders, TBDR (`https://developer.apple.com/tutorials/data/documentation/...json`) (same; done)
- PowerVR Graphics Recommendations: https://docs.imgtec.com/performance-guides/graphics-recommendations/html/index.html (2026-12-22; licence not stated; partial: precision, Z pre-pass, sorting, texture sampling, register pressure, MSAA, on-chip memory, flow control, scalar operations)
- Vulkan Guide, tile-based rendering best practices: https://docs.vulkan.org/guide/latest/tile_based_rendering_best_practices.html (2026-12-22; latest; licence not stated on page; done)
- Vulkan Tutorial, mobile compute optimization: https://docs.vulkan.org/tutorial/latest/Advanced_Vulkan_Compute/12_Mobile_and_Embedded_Compute/03_mobile_optimization.html (same; done)
- Android, game optimization tips: https://developer.android.com/games/optimize/optimization-tips (2026-12-22; licence not stated in fetched text; done)
- Unity 6.7 manual: 16-bit precision, optimize custom shaders, framebuffer fetch, on-tile rendering; script reference RenderTextureMemoryless (URLs per finding; 2026-12-22; Unity documentation terms; done)
- `<pkg>` com.unity.render-pipelines.core and .universal source (17.7.0; Unity Companion License; targeted reads)

## Findings

### MOB-F01: On a tiler the unit of cost is the render pass, so keep attachments on tile
- Topics: gpu-architecture, memory-layout, platform
- Claim: tile memory is initialised at pass start and written back at pass end; loads, stores and intermediate passes that go through DRAM cost bandwidth and power (Arm, Vulkan Guide, Qualcomm, Apple).
- Mechanism: on-chip tile buffer; external memory is far more costly in energy.
- Conditions: tile-based GPUs. On immediate-mode desktop GPUs load/store choices and pass merging matter much less.
- Applies to: Mali, Adreno (binned mode), Apple, PowerVR; Vulkan, Metal, GLES.
- Unity 6.7: available (URP Render Graph native render pass merging, raster passes only; Tile-Only Mode).
- Implementation: `AddRasterRenderPass` + `SetRenderAttachment`/`SetInputAttachment`; no `AddUnsafePass` between them.
- Verify: Render Graph Viewer merge reasons and load/store per attachment; vendor bandwidth counters.
- Evidence: E1 (vendor guides).
- Sources: Arm guide 7.3; https://docs.vulkan.org/guide/latest/tile_based_rendering_best_practices.html
- Overlaps: render-graph-principles.md, urp-tile-vrs-depth-fetch.md agree.

### MOB-F02: Clear or discard on load and do not store what nothing reads
- Topics: platform, memory-layout
- Claim: load with clear or don't-care, store with don't-care for attachments dead after the pass; do not clear inside a pass with a draw or `vkCmdClearAttachments` (Arm), `STORE_OP_NONE` for unmodified read-only attachments.
- Mechanism: a load is a full tile read from DRAM, a store a full write.
- Conditions: any tiler; LOAD is required when the previous contents are used.
- Applies to: all tilers; Vulkan, Metal, GLES (invalidate framebuffer).
- Unity 6.7: available in Render Graph (access flags `WriteAll`/`Discard`, transient textures); with `CommandBuffer.SetRenderTarget` use `RenderBufferLoadAction`/`StoreAction` (unverified here).
- Implementation: `SetRenderAttachment(tex, 0, AccessFlags.WriteAll)` when every pixel is written.
- Correctness: don't-care contents are undefined; a partial write after it shows garbage on tilers only.
- Verify: Render Graph Viewer attachment load/store; Adreno/Mali load and store counters.
- Evidence: E1.
- Sources: Arm guide 7.3; Qualcomm 80-78185-2; https://developer.android.com/games/optimize/optimization-tips
- Overlaps: not covered.

### MOB-F03: Memoryless attachments save the allocation and the store, only inside one native pass
- Topics: memory-layout, platform, unity-compat
- Claim: a memoryless texture lives only in tile memory (`RenderTextureMemoryless.Color/Depth/MSAA`). Render Graph marks a graph-created texture memoryless by itself when it is created and destroyed within one native pass and is not global; an imported memoryless surface used across two native passes reads undefined data (compiler warns).
- Mechanism: Vulkan lazily allocated transient attachment, Metal memoryless storage.
- Conditions: needs `supportsMemorylessTextures`; lost when the pass breaks.
- Applies to: tilers; Vulkan, Metal.
- Unity 6.7: available (`RenderTexture.memorylessMode`; automatic in Render Graph).
- Correctness: cannot be sampled or read back later.
- Verify: Render Graph Viewer shows memoryless resources.
- Evidence: E1 (API docs plus `NativePassCompiler.cs` source).
- Sources: https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/rendertexturememoryless; `<pkg>/com.unity.render-pipelines.core/Runtime/RenderGraph/Compiler/NativePassCompiler.cs`
- Overlaps: xr-multiview-tiles.md agrees; its "only memoryless intermediate textures stay on-tile" omits that the graph sets this automatically.

### MOB-F04: Read the previous pass with framebuffer fetch, not a texture sample
- Topics: texture-sampling, platform, unity-compat
- Claim: input attachments read the current pixel from tile memory and let URP merge the writing and reading passes.
- Mechanism: Vulkan subpass input, Metal framebuffer fetch.
- Conditions: same pixel only, so blur, bloom or FXAA still need a sampled texture. Manual: Vulkan and Metal; elsewhere the data is copied through video memory with no gain.
- Applies to: tilers (no bandwidth gain promised elsewhere); fragment stage.
- Unity 6.7: available: `builder.SetInputAttachment(h, 0, AccessFlags.Read)`; `FRAMEBUFFER_INPUT_X_HALF|FLOAT|INT|UINT(idx)` (`_MS` variants); `LOAD_FRAMEBUFFER_X_INPUT(idx, positionCS.xy)`, `LOAD_FRAMEBUFFER_INPUT_X_MS(idx, sample, positionCS.xy)`; non-XR `LOAD_FRAMEBUFFER_INPUT`.
- Implementation: `FRAMEBUFFER_INPUT_X_HALF(0); ... half4 c = LOAD_FRAMEBUFFER_X_INPUT(0, i.positionCS.xy);`
- Correctness: declaration type and index must match the attachment; MSAA reads are per sample. In DXC the input exists only in the fragment stage.
- Verify: Render Graph Viewer marks the input with F and one merged pass.
- Evidence: E1 (manual plus `Common.hlsl`, `TextureXR.hlsl`, URP `Core.hlsl`, `OnTileUberPost.shader`).
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/framebuffer-fetch/render-graph-framebuffer-fetch
- Overlaps: urp-settings.md (framebuffer fetch), render-graph-principles.md agree.

### MOB-F05: Framebuffer fetch has a price: it can switch off hidden surface removal
- Topics: gpu-architecture, shaderlab-state
- Claim: programmatic framebuffer reads stop Mali Forward Pixel Kill; on Adreno they can disable LRZ (also blending, stencil, shader depth writes, UAV writes, discard, alpha-to-coverage, color masks or partial MRT writes, ALWAYS/NOTEQUAL or a depth direction flip), some until the next clear.
- Mechanism: the shader depends on earlier fragments, so they cannot be dropped.
- Conditions: order such draws late in the frame (Qualcomm). The fetch still usually beats a store plus sample: judge by counters.
- Applies to: Mali (T620+ for FPK), Adreno.
- Unity 6.7: partly controllable: render queue / `RenderPassEvent`, `ZTest`, `ColorMask`, `Stencil`.
- Verify: Mali overdraw and late-ZS counters; Snapdragon Profiler LRZ metrics.
- Evidence: E1.
- Sources: Arm guide 3.4; Qualcomm 80-78185-2
- Overlaps: not covered.

### MOB-F06: Resolve MSAA on tile; never store the multisampled surface or resolve by hand
- Topics: platform, memory-layout
- Claim: samples stay in tile memory and are resolved at write-back. Arm example: manual 4x 1080p60 write and resolve needs 3.9 GB/s against 500 MB/s inline. Use load clear/don't-care, store don't-care, transient memory, avoid `vkCmdResolveImage`; subpasses with different sample counts do not merge.
- Mechanism: the resolve happens before pixels leave the chip.
- Conditions: breaks when a later pass reads the multisampled surface or a pass boundary intervenes. Desktop MSAA pays for sample storage in DRAM/compression, so this advice does not carry over.
- Applies to: all tilers.
- Unity 6.7: available (MSAA on the URP asset; Render Graph resolves at the native pass end; `memorylessMode = MSAA`). `ExtendedFeatureFlags.MultisampledShaderResolve` is a Meta XR option (last subpass: one color attachment, memoryless inputs).
- Verify: Render Graph Viewer store action "Resolve" with no MSAA store.
- Evidence: E1 (Arm; `RenderGraph.cs` flags).
- Sources: Arm guide 7.5; Vulkan Guide
- Overlaps: urp-tile-vrs-depth-fetch.md lists MSAA among features that force a store in Tile-Only Mode. That matches the manual, but it is a Unity Tile-Only restriction, not a tiler property; `UniversalRenderer.cs` also handles a multisampled backbuffer in Tile-Only Mode. Coordinator should word it so.

### MOB-F07: MSAA sample count: 2x/4x cheap on some tilers, not free everywhere
- Topics: platform
- Claim: Arm: 4x is not expensive, check anything above. PowerVR Rogue/Volcanic: 2x virtually free, 4x+ noticeable, tiles shrink (32x32 to 16x16). Adreno: 2x likely nearly free; more samples add bins.
- Mechanism: per-sample tile storage shrinks the tile or raises bin count.
- Conditions: holds only with on-tile resolve (F06); alpha test or per-sample shading raises shading cost.
- Applies to: as named per vendor.
- Unity 6.7: available (URP asset Anti Aliasing).
- Verify: GPU time 1x/2x/4x on the device.
- Evidence: E1.
- Sources: Arm guide 7.5; https://docs.imgtec.com/performance-guides/graphics-recommendations/html/topics/msaa-performance.html; Qualcomm 80-78185-2
- Overlaps: not covered for tilers.

### MOB-F08: Tile storage is a budget: fewer and narrower attachments
- Topics: memory-layout, platform
- Claim: Mali colour tile storage went from 128 bpp to 256 bpp (from G72) and up to 1024 bpp on recent parts; larger G-buffers shrink tiles. PowerVR Rogue+: typically 256 bits high-end, 128 low-end, depth separate (GX6250 test: 256 to 288 bits added about 10 ms in their deferred sample). Arm suggests a 128-bit budget; with Fragment Prepass, 128 bpp or at most 256.
- Mechanism: fixed on-chip memory per tile.
- Conditions: deferred and MRT on mobile; a desktop G-buffer layout does not carry over (spills, smaller tiles).
- Applies to: Mali, PowerVR, others similar.
- Unity 6.7: available (formats, MRT count; URP Deferred/Deferred+ can stay on tile).
- Verify: bpp sum of attachments; Mali "tiles rendered" counters.
- Evidence: E1 (vendor), E2 for the GX6250 figure.
- Sources: Arm guide 7.6; https://docs.imgtec.com/performance-guides/graphics-recommendations/html/topics/on-chip-memory-performance.html
- Overlaps: not covered.

### MOB-F09: Prefer B10G11R11 or RGB10_A2 over RGBA16F for mobile HDR
- Topics: memory-layout, precision, platform
- Claim: use 32 bpp HDR formats unless quality or destination alpha needs RGBA16F; Qualcomm calls R10G10B10A2 the best-performing colour format. Mali accelerates simple blends of FP16 and R11G11B10, and advises unorm for blending.
- Mechanism: half the tile and DRAM bytes.
- Conditions: B10G11R11 has no alpha, no negatives and less mantissa: banding possible.
- Applies to: Mali, Adreno; APIs that support the format.
- Unity 6.7: available (URP HDR Precision 32 Bits; `GraphicsFormat.B10G11R11_UFloatPack32`).
- Correctness: check banding and alpha users.
- Verify: bandwidth counters and image compare.
- Evidence: E1.
- Sources: Arm guide 7.7, 7.9; Qualcomm 80-78185-2
- Overlaps: not checked in urp-settings.md.

### MOB-F10: Depth prepass usually loses on HSR/FPK hardware
- Topics: gpu-architecture, shaderlab-state, platform
- Claim: Arm says do not use prepasses for overdraw (double draws and vertex work outweigh the gain); PowerVR says a Z pre-pass gives no benefit; HSR removes occluded opaques before shading.
- Mechanism: FPK/HSR/LRZ already cull hidden opaque fragments.
- Conditions: desktop advice (prepass for heavy overdraw) does not carry over. A prepass still happens when a feature needs a depth texture early. Alpha-tested-heavy scenes: measure.
- Applies to: Mali, PowerVR, Apple, Adreno LRZ.
- Unity 6.7: URP does not recommend priming (Auto) on Android, iOS, tvOS, Embedded Linux; Forced overrides; no priming with MSAA, deferred, or WebGL2.
- Verify: Frame Debugger for DepthPrepass; GPU time both ways.
- Evidence: E1 (vendors; `UniversalRendererRenderGraph.cs` `IsDepthPrimingEnabledRenderGraph`).
- Sources: Arm guide 3.5; https://docs.imgtec.com/performance-guides/graphics-recommendations/html/topics/z-pre-pass-and-powervr.html
- Overlaps: urp-settings-checklist.md (Disabled on mobile) and xr-urp-untethered.md agree. gpu-resident-drawer-conditions.md "set Depth Priming Mode to Auto or Forced" should be limited to non-mobile.

### MOB-F11: Alpha test/discard costs HSR; it does not stop earlier opaques from rejecting it
- Topics: shaderlab-state, control-flow
- Claim: discard, alpha-to-coverage and shader depth writes force late ZS update (Arm), can disable early-Z/LRZ (Qualcomm), and reduce TBDR benefits (PowerVR). Arm: render alpha-tested geometry front to back with depth test so as many fragments as possible fail early ZS.
- Mechanism: coverage is unknown until the shader runs, so the draw cannot act as an occluder early.
- Conditions: draw after solid opaques. Apple says A11+ improved discard performance (no figure).
- Applies to: all mobile GPUs.
- Unity 6.7: available (`clip`, `shader_feature_local_fragment _ALPHATEST_ON`, AlphaTest queue).
- Implementation: opaque queue, then AlphaTest (2450), then Transparent; keep the clip variant off materials that do not need it.
- Verify: Mali late-ZS counters; malioc late-ZS property.
- Evidence: E1.
- Sources: Arm guide 10.12, 3.4; Qualcomm 80-78185-2; https://docs.imgtec.com/performance-guides/graphics-recommendations/html/topics/sorting-geometry-effectively-on-powervr.html
- Overlaps: authoring/shaders-recipes.md "Alpha clip disables early depth rejection on tile-based mobile GPUs" is too strong: earlier depth still rejects clipped fragments; what is lost is the clipped draw's own early depth write / HSR. Reword.

### MOB-F12: Alpha clip versus alpha blend has no universal winner
- Topics: shaderlab-state
- Claim: PowerVR prefers blending to discard. Arm says blending disables early ZS and FPK occlusion by that draw, and costs per layer.
- Mechanism: discard breaks deferred shading of the draw; blend keeps every layer shaded.
- Conditions: clip can win when it occludes later geometry (dense foliage, front to back); blend can win for few small layers. Unity 6.7 manual's own advice is only to avoid discard where possible.
- Applies to: mobile GPUs.
- Unity 6.7: available (Surface Type, Alpha Clipping, `AlphaToMask` with MSAA; A2C is also modified coverage).
- Correctness: blend needs back-to-front order and writes no depth by default.
- Verify: A/B GPU time and overdraw counters on target.
- Evidence: E1.
- Sources: https://docs.imgtec.com/performance-guides/graphics-recommendations/html/topics/flow-control.html; Arm guide 7.9
- Overlaps: overdraw-render-queue.md agrees (no single fix).

### MOB-F13: Opaques must have blending off; split opaque parts out of large transparent quads
- Topics: shaderlab-state
- Claim: alpha=1 with blending on still blends; disable blend and A2C for opaque draws; split big UI elements into opaque and blended meshes.
- Mechanism: hidden surface removal keys on state, not alpha value.
- Conditions: UI and 2D with many layers benefit most; the split adds draws.
- Applies to: all tilers.
- Unity 6.7: available (`Blend Off`, opaque sprite/UI materials).
- Verify: overdraw view; Mali fragments-per-pixel.
- Evidence: E1.
- Sources: Arm guide 7.9
- Overlaps: ui-gpu-cost.md not read.

### MOB-F14: Submission order: FPK is a safety net, G625/G725/G925 prepass and PowerVR HSR reduce the need to sort opaques
- Topics: gpu-architecture, platform
- Claim: Arm: still draw opaques front to back and transparents after; FPK fails with blending, framebuffer access, late ZS, small triangles. Fragment Prepass (Mali-G625, G725, Immortalis-G925) is order-insensitive until the first incompatible draw in a tile. PowerVR: do not distance-sort opaques.
- Mechanism: per-tile visibility resolve.
- Conditions: keep front-to-back while older Mali or Adreno are targets.
- Applies to: as named.
- Unity 6.7: available (URP opaque sorting is automatic; SortingCriteria in custom passes).
- Verify: fragments shaded per output pixel with transparents off should be near 1.
- Evidence: E1.
- Sources: Arm guide 3.4; Arm G925 blog
- Overlaps: overdraw-render-queue.md covers BiRP/HDRP sorting only.

### MOB-F15: Draws that end Mali's Fragment Prepass: put them last
- Topics: gpu-architecture, shaderlab-state
- Claim: incompatible: non-opaque draws writing Z/S, Z-only draws after them, read-write of one resource, coverage-dependent shaders (centroid, coverage mask, helper-lane checks), tile reads at uncovered samples, draws not overwriting all earlier render targets that also write depth/stencil. All later draws in that tile are then treated as incompatible. Measured by Arm with prepass on vs off on G925: 1.2-6.5% GPU cycles across four contents, FPK still on.
- Mechanism: the prepass terminates at the first incompatible draw per tile.
- Conditions: only those GPUs. The guide says discard/A2C are handled, the blog that early-ZS draws modifying coverage are incompatible: minimise them either way.
- Applies to: Mali-G625/G725, Immortalis-G925.
- Unity 6.7: partial (queue/pass order, shader features); no direct control.
- Verify: Arm counters.
- Evidence: E2 (Arm measurements, not Unity).
- Sources: Arm G925 blog; Arm guide 3.4
- Overlaps: not covered.

### MOB-F16: Use half for fragment work; it is real 16-bit only where the target runs it
- Topics: precision, arithmetic, unity-compat
- Claim: FP16 raises throughput and lowers register, bandwidth and power cost: Arm (highp can use twice the resources and halve speed), Qualcomm, Apple (all Apple GPUs; half/float conversions free there), PowerVR Rogue (FP16 SOP pipeline, about double float throughput on most variants).
- Mechanism: 16-bit ALUs, two halves per 32-bit register.
- Conditions: no gain where the driver runs mediump as fp32 (desktop). Explicit scalar float16 loses Mali's packed f16x2 advantage (Arm 10.1).
- Applies to: mobile GPUs.
- Unity 6.7: `half` maps to `min16float` when `REAL_IS_HALF` (mobile, Switch, or `UNITY_UNIFIED_SHADER_PRECISION_MODEL`): DX keeps min16float, GL mediump, Vulkan RelaxedPrecision, Metal 16-bit computation. Otherwise 32-bit. Player > Shader Precision Model (manual says "Uniform"; API name Unified).
- Implementation: half for colour, normals, directions; float for positions, depth, large UVs, time.
- Correctness: test on a device; desktop testing of precision is worthless (Arm).
- Verify: malioc 16-bit arithmetic share; Adreno half register footprint; Xcode ALU.
- Evidence: E1.
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom/shader-writing/sl/writing-shader-writing-shader-programs-hlsl/sl-use16bit-precision-in; Arm guide 10.1; Apple 111373; `<pkg>/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl`
- Overlaps: gpu-load.md and shader-graph-compile-log.md agree.

### MOB-F17: Unity half traps: no `h` suffix, 32-bit in buffers, avoid mixed-precision churn
- Topics: precision, unity-compat
- Claim: Unity treats `2.0h` as `2.0f`; `half` in a buffer has 32-bit size and alignment. Metal wants `h` literals to keep expressions in half (not expressible in Unity HLSL: unverified whether the cross-compiler narrows them). Arm and Qualcomm: casts between FP16 and FP32 cost cycles on most GPUs (Apple: free). PowerVR Volcanic `normalize/length/sqrt` promote to the widest input.
- Mechanism: conversion instructions; promotion rules.
- Conditions: convert once at the boundary, keep whole chains half.
- Applies to: mobile GPUs.
- Unity 6.7: available; `#pragma metal_fxc_allow_float16_in_cpu_visible_buffers` for the pre-Unity-6 Metal size behaviour.
- Correctness: C# side must not assume 16-bit buffer elements.
- Verify: disassembly (malioc, Xcode shader editor).
- Evidence: E1.
- Sources: Unity 16-bit page (F16); Arm guide 10.1; https://docs.imgtec.com/performance-guides/graphics-recommendations/html/topics/demystifying-precision.html
- Overlaps: not covered.

### MOB-F18: Range limits of FP16 that bite: positions, big UVs, framebuffer values, infinities
- Topics: precision, correctness
- Claim: mediump UVs suit non-tiled textures up to about 512x512 (Arm); global world position and UI UVs are poor in FP16; camera-relative position may do; centre angles around zero to use the sign bit. Overflow gives Inf/NaN that propagates in ESSL 3 and Vulkan.
- Mechanism: 10-bit mantissa, max 65504.
- Conditions: always check wrapping UVs and HDR values.
- Applies to: all FP16 GPUs.
- Unity 6.7: available (HDRP is camera-relative; URP world space not checked).
- Implementation: `float2 uv`, `half3 n`.
- Correctness: this is the finding.
- Verify: device visual test; `isnan` debug output.
- Evidence: E1.
- Sources: Arm guide 5.7, 10.1; PowerVR precision page
- Overlaps: not covered.

### MOB-F19: Framebuffer-fetch and tile inputs: declare the precision that matches the target
- Topics: precision, correctness
- Claim: Arm reports developer overflows from mediump last-fragment variables.
- Mechanism: the fetched value takes the declared precision.
- Conditions: HDR or integer-like attachments need `FRAMEBUFFER_INPUT_X_FLOAT`/`UINT`, not `_HALF`.
- Applies to: tilers.
- Unity 6.7: available (macros of F04).
- Correctness: overflow or corruption.
- Verify: device test with HDR values.
- Evidence: E1.
- Sources: Arm guide 10.2
- Overlaps: not covered.

### MOB-F20: Varyings are memory traffic on tilers: fewer components, lowest precision
- Topics: shader-stages, memory-layout, precision
- Claim: Mali writes vertex outputs to main memory before fragment shading; use mediump where possible and no unused outputs; FP16 outputs help even if the fragment reads fp32 (RelaxedPrecision). Adreno: each interpolant takes a register with four components, so pack two float2 in one float4. PowerVR: each varying costs parameter buffer, interpolation and registers.
- Mechanism: post-transform parameter storage.
- Conditions: moving math to the vertex stage pays only if fragment savings exceed the added interpolator cost.
- Applies to: all tilers.
- Unity 6.7: available (`half` TEXCOORD interpolators, packing, `nointerpolation`; Shader Graph precision).
- Implementation: `float4 uv01 : TEXCOORD0; half3 normalWS : TEXCOORD1;`
- Correctness: interpolating normals needs renormalising.
- Verify: malioc V cycles and varying usage; Adreno input/output component count.
- Evidence: E1.
- Sources: Arm guide 5.7; Qualcomm 80-78185-2; PowerVR precision page
- Overlaps: note URP `LitForwardPass.hlsl` keeps positionWS and normalWS float3, tangent half4.

### MOB-F21: Compute coordinates before the fragment shader (PowerVR, Vulkan Guide)
- Topics: texture-sampling, shader-stages
- Claim: fragment-computed coordinates are dependent reads that defeat prefetch. On PowerVR, vertex-stage reads and coordinates taken from varying `.zw` are dependent; far less harmful on Rogue/Volcanic than SGX. This qualifies F20's packing advice: avoid `.zw` UVs on Series5/5XT (no longer a Unity 6.7 target concern).
- Mechanism: hardware prefetch needs coordinates straight from interpolators.
- Conditions: small gain on modern parts; do not contort code without a profile.
- Applies to: PowerVR, other mobile.
- Unity 6.7: available (`TRANSFORM_TEX` in vertex).
- Verify: PVRShaderEditor / vendor texture stall counters.
- Evidence: E1.
- Sources: https://docs.imgtec.com/performance-guides/graphics-recommendations/html/topics/texture-sampling.html; Vulkan Guide
- Overlaps: not covered.

### MOB-F22: Texture unit cycles on Mali depend on format and filter
- Topics: texture-sampling
- Claim: full rate for nearest, bilinear and bilinear-mip; 2x cost for trilinear, 3D and FP32; cubemap 1x per face touched; depth compare 2x on Valhall; highp samplers can be half speed. 2x bilinear AF is faster than trilinear and better where anisotropic; 8x bilinear AF costs up to 8x, 8x trilinear up to 16x (worst case).
- Mechanism: texture pipe width and sample count.
- Conditions: matters when texture-bound; bandwidth or ALU bound shaders hide it.
- Applies to: Mali (Bifrost/Valhall as stated); Qualcomm also says trilinear/aniso/3D cost more.
- Unity 6.7: available (Filter Mode, Aniso Level, Quality anisotropic setting, `TEXTURE2D_HALF`).
- Correctness: bilinear-mip shows mip seams.
- Verify: malioc T cycles (assumes 1 cycle per texel: de-rate by hand); texture utilisation counters.
- Evidence: E1.
- Sources: Arm guide 8.4, 8.5; Qualcomm 80-78185-2
- Overlaps: textures-meshes.md not re-read.

### MOB-F23: ASTC plus mipmaps first; narrow data beats wide floats
- Topics: texture-sampling, memory-layout
- Claim: offline ASTC/ETC2 and mipmaps cut bandwidth; prefer packed 32-bit HDR to FP16/FP32 textures. On PowerVR each extra 32 bits per texel counts as another texture read. ASTC decode mode can lower filtering intermediate precision (Arm).
- Mechanism: fewer bytes per cache miss.
- Conditions: compression artefacts on data textures.
- Applies to: mobile GPUs.
- Unity 6.7: available (import formats); ASTC decode mode: unverified (no Unity setting found in this research).
- Verify: external read bytes counter.
- Evidence: E1.
- Sources: Arm guide 8.4; PowerVR texture sampling page
- Overlaps: mobile.md, textures-meshes.md agree.

### MOB-F24: Use `Sample`/`SampleLevel`, not explicit gradients, unless needed
- Topics: texture-sampling
- Claim: Mali `textureGrad` is slower than implicit or LOD sampling; keeping gradients uniform across the quad (coarse derivatives) helps. Adreno: shader gradients add cost not reused across lookups.
- Mechanism: per-fragment gradient setup.
- Conditions: needed for seams in branched or wrapped UVs.
- Applies to: Mali, Adreno.
- Unity 6.7: available (`SAMPLE_TEXTURE2D_GRAD`, `_LOD`, `ddx_coarse` on targets that support it: unverified).
- Correctness: switching to LOD changes filtering.
- Verify: malioc.
- Evidence: E1.
- Sources: Arm guide 8.4, 9.1; Qualcomm 80-78185-2
- Overlaps: not covered.

### MOB-F25: Register footprint drives occupancy: shorten live ranges, watch unrolling and uber-shaders
- Topics: gpu-architecture, control-flow
- Claim: exceeding register limits reduces resident threads and can spill to memory (Mali stack, Adreno scratch). Unrolling can raise Adreno GPR use by hoisting texture fetches; uber-shaders often raise it. PowerVR: keep locals short-lived, use 3-component vectors where 4 is not needed. FP16 roughly halves footprint.
- Mechanism: per-core register file split among threads.
- Conditions: splitting a shader on a tiler only pays if intermediates stay on tile.
- Applies to: all mobile GPUs.
- Unity 6.7: available (`[loop]`, `shader_feature` specialisation).
- Verify: malioc work registers/stack spilling; Adreno register footprint and scratch; Xcode occupancy.
- Evidence: E1.
- Sources: Qualcomm 80-78185-2; Arm guide 9.2; https://docs.imgtec.com/performance-guides/graphics-recommendations/html/topics/optimising-register-pressure-on-powervr.html; Meta stats page
- Overlaps: not covered.

### MOB-F26: Specialise away uniform branches; keep branches for large skippable work
- Topics: control-flow, compilation-variants
- Claim: Arm and Qualcomm rank compile-time/specialisation constants above uniform branches; Apple's function constants removed uber-shader spill (WWDC23 demo material pass 58 ms to 12.5 ms, uber vs specialised, Apple GPU not named). Arm: small branches to min/max/lerp, but do not replace two expensive paths with `lerp`; a real branch is better then.
- Mechanism: dead code removal lowers ALU, registers, i-cache.
- Conditions: variants cost build time, memory and PSO creation.
- Applies to: mobile GPUs.
- Unity 6.7: keywords (`shader_feature_local`, `multi_compile`); user-set Metal function constants / Vulkan specialisation constants are not exposed (unsupported).
- Verify: variant count plus GPU time.
- Evidence: E2 (Apple demo, not Unity); otherwise E1.
- Sources: Apple 10127; Arm guide 10.10, 10.11; Qualcomm 80-78185-2
- Overlaps: Unity 6.7 optimize-shaders page agrees (asymmetric branches).

### MOB-F27: Mali promotes about 128 bytes of uniforms to registers; dynamic indexing defeats it
- Topics: memory-layout, platform
- Claim: keep hot uniform data small and statically indexed; instanced data indexed by instance ID counts as dynamic.
- Mechanism: register-mapped uniforms load once per draw.
- Conditions: a trade against instancing/batching CPU savings, which are usually larger; not a reason to drop SRP Batcher or GRD.
- Applies to: Mali.
- Unity 6.7: partial (cbuffer layout; no promotion control).
- Verify: malioc uniform registers and load/store counts.
- Evidence: E1.
- Sources: Arm guide 10.8
- Overlaps: instancing topics not contradicted; coordinator should note the CPU/GPU trade.

### MOB-F28: Post-processing: fragment first on Mali and Adreno; compute when it removes passes
- Topics: compute, platform
- Claim: fragment gets tile write-back, framebuffer compression and transaction elimination; compute must finish memory writes before the next kernel; consuming fragment output in compute then fragment can create a pipeline bubble. Compute wins with shared neighbourhood data or many-pass algorithms (FFT).
- Mechanism: separate hardware queues and fixed-function paths.
- Conditions: desktop "compute is faster for post" does not carry over.
- Applies to: Mali, Adreno.
- Unity 6.7: available (raster vs `AddComputePass`; on-tile post-processing in URP).
- Verify: Streamline/Snapdragon timeline, bandwidth.
- Evidence: E1.
- Sources: Arm guide 9.1; Qualcomm 80-78185-2
- Overlaps: not covered.

### MOB-F29: Mobile thread groups: baseline 64, small when using barriers or groupshared
- Topics: compute
- Claim: Arm: 64 baseline, not above 64, multiple of 4, square 8x8 for images; subgroups are 16 or smaller. Vulkan Tutorial: invocation limit can be 128 and shared memory 16 KB. With barriers all threads must be co-resident, limiting registers. Qualcomm: GLES indirect dispatch wants at least 64 per group to avoid a CPU wait.
- Mechanism: register file and scheduler limits.
- Conditions: measure; wider groups can suit other vendors.
- Applies to: as named.
- Unity 6.7: available (`[numthreads]`, `GetKernelThreadGroupSizes`, `SystemInfo.maxComputeWorkGroupSize*`).
- Correctness: never omit barriers on a wave-width assumption from desktop.
- Verify: GPU time per size.
- Evidence: E1.
- Sources: Arm guide 9.2; Vulkan Tutorial; Qualcomm 80-78185-2
- Overlaps: compute topics belong to DSK/ALG; merge there.

### MOB-F30: Groupshared is not on-chip memory on Mali
- Topics: compute, memory-layout
- Claim: Mali shared memory is system RAM behind the load/store cache: do not copy buffers into it as a cache; use it only to share computed results; keep it small; splitting setup/reduce into separate dispatches can beat barriers. Apple Family 9: device, constant and threadgroup share one cache hierarchy, so copy-in may not help when the set fits in cache.
- Mechanism: no dedicated LDS.
- Conditions: the desktop GCN/NVIDIA LDS-caching pattern can be a loss. The Vulkan Tutorial's generic "use shared memory to stay on-chip" conflicts on Mali.
- Applies to: Mali; Apple M3/A17 Pro+.
- Unity 6.7: available (`groupshared`).
- Verify: A/B with counters.
- Evidence: E1.
- Sources: Arm guide 9.3; Apple 111373
- Overlaps: not covered.

### MOB-F31: Compute image access on Mali: sample read-only data, match quads to the tile layout
- Topics: compute, texture-sampling
- Claim: read textures with sample/load through the texture unit, not as read-write images (keeps framebuffer compression, balances pipes); make four adjacent lanes write one 64-byte line (8x8 groups or manual swizzle).
- Mechanism: texture unit vs load/store unit; block-interleaved images.
- Conditions: texture-heavy compute.
- Applies to: Mali.
- Unity 6.7: available (`Texture2D.Load`/`SampleLevel` instead of reading `RWTexture2D`).
- Verify: load/store vs texture utilisation counters.
- Evidence: E1.
- Sources: Arm guide 9.1
- Overlaps: not covered.

### MOB-F32: Judge mobile compute by bytes moved and sustained clocks
- Topics: compute, measurement
- Claim: fuse passes that each read and write whole buffers (example: 12 MP FP16x4 image is about 96 MB each way per pass); measure over tens of seconds because of throttling (Qualcomm: at least 10 minutes of play); compare DRAM bytes with the input+output minimum, a 3-4x gap signalling redundancy.
- Mechanism: DRAM traffic dominates energy; thermal governors.
- Conditions: fusion can raise register pressure (F25).
- Applies to: mobile.
- Unity 6.7: available (kernel design; FrameTimingManager for GPU time).
- Verify: byte counters in Snapdragon Profiler, Streamline, AGI.
- Evidence: E1 (arithmetic example, not a measurement).
- Sources: Vulkan Tutorial; Qualcomm blog
- Overlaps: mobile.md (thermals) agrees.

### MOB-F33: GPU readbacks are costly on tilers beyond the latency
- Topics: platform, memory-layout
- Claim: Qualcomm: any CPU readback from the GPU disables UBWC compression for that resource. Reading a render target also forces its store, breaking on-tile rendering.
- Mechanism: compressed, tile-resident data must be materialised linearly in memory.
- Conditions: avoid readback of frequently rendered targets; copy to a dedicated small target first.
- Applies to: Adreno (UBWC); all tilers (store).
- Unity 6.7: `AsyncGPUReadback` avoids the CPU stall but not the store.
- Verify: Render Graph Viewer store actions; bandwidth counters.
- Evidence: E1 (UBWC); E0 for the "copy first" mitigation.
- Sources: Qualcomm 80-78185-2
- Overlaps: web-graphics.md (AsyncGPUReadback) agrees.

### MOB-F34: FlexRender and binning: some workloads push Adreno to direct mode
- Topics: gpu-architecture, platform
- Claim: the driver picks binned or direct by hidden heuristics; direct is likelier with many vertex-shader texture reads per vertex, few draws, tessellation/geometry. Vertex texture fetches run twice (binning and full). Fewer samples/targets and lower resolution reduce bins.
- Mechanism: per-pass mode choice.
- Conditions: tile advice (F01-F09) assumes binned mode.
- Applies to: Adreno.
- Unity 6.7: unsupported as a control; only workload shape.
- Verify: Snapdragon Profiler rendering-stage trace.
- Evidence: E1.
- Sources: Qualcomm 80-78185-2
- Overlaps: not covered.

### MOB-F35: Position work runs for binning: cheap positions, positions in their own stream
- Topics: shader-stages, memory-layout
- Claim: Mali IDVS shades positions first and varyings only for surviving primitives: keep a tight position stream and a second stream for the rest; no power-of-two stride padding. Vulkan Guide says the same for binning.
- Mechanism: separate position shader.
- Conditions: vertex-heavy scenes, depth/shadow passes.
- Applies to: Mali, Adreno, other tilers.
- Unity 6.7: available (`Mesh.SetVertexBufferParams` streams; Vertex Compression).
- Correctness: position stays float.
- Verify: vertex bandwidth counters; malioc position vs varying variant cost.
- Evidence: E1.
- Sources: Arm guide 5.6; Vulkan Guide
- Overlaps: textures-meshes.md not re-read.

### MOB-F36: Mali Offline Compiler gives static cost per functional unit
- Topics: measurement, compilation-variants
- Claim: reports arithmetic, load/store, varying and texture cycles for total, shortest and longest path with the bound unit; `malioc --core Mali-G76 --vulkan shader.frag`.
- Mechanism: static compile for a chosen core.
- Conditions: ranks shader edits; ignores sampler/format cost, overdraw and caches.
- Applies to: Mali; GLES, Vulkan.
- Unity 6.7: needs extracted GLES/SPIR-V code from "Compile and show code" (workflow unverified here).
- Verify: confirm on device with counters.
- Evidence: E1.
- Sources: https://learn.arm.com/learning-paths/mobile-graphics-and-gaming/ams/malioc/; Arm guide 8.4, 10.11
- Overlaps: native-profilers.md not re-read.

### MOB-F37: Adreno and Apple shader stats worth reading
- Topics: measurement
- Claim: Adreno (via Vulkan pipeline statistics / Offline Compiler): 16 vs 32-bit ALU counts, full/half register footprint, scratch memory, latency syncs. Xcode Shader editor: per-line ALU, memory, control flow, pixel wait, barrier, atomics on Apple GPU family 4+; profile at a fixed performance state. Low occupancy is only a problem if correlated with limiters.
- Mechanism: compiler and hardware counters.
- Conditions: AOC static numbers can differ from the driver compiler.
- Applies to: Adreno, Apple.
- Unity 6.7: tools external; Xcode project from the Unity build.
- Verify: n/a.
- Evidence: E1.
- Sources: https://developers.meta.com/horizon/documentation/unreal/ts-renderdoc-shaderstats/; https://developer.apple.com/documentation/xcode/inspecting-shaders; https://developer.apple.com/documentation/xcode/finding-your-metal-apps-gpu-occupancy
- Overlaps: profiling-tools.md / native-profilers.md: coordinator to merge.

### MOB-F38: Tile-era features Unity cannot express (or only in part)
- Topics: unity-compat, platform
- Claim: raster order groups, imageblocks, tile shaders (Metal), `VK_EXT_shader_tile_image`, rasterization-order attachment access, explicit subpass dependencies/layouts, per-tile dispatch extensions, user function/specialisation constants: no Unity 6.7 shader or Render Graph API found.
- Mechanism: n/a.
- Conditions: transferable principle: keep per-pixel intermediates on tile; Unity's route is `SetInputAttachment` + native pass merging.
- Applies to: all.
- Unity 6.7: unavailable (searched only the 17.7.0 Render Graph builder and include macros).
- Evidence: E0 for absence.
- Sources: Apple TBDR article; Vulkan Guide
- Overlaps: none.

### MOB-F39: WebGL cannot do URP on-tile rendering
- Topics: platform, unity-compat
- Claim: Tile-Only Mode is supported on all platforms except WebGL; URP source turns it off there and also when the backbuffer needs an sRGB blit. It breaks on depth/opaque textures, TAA, MSAA (Unity restriction, see F06), built-in post, HDR, upscaling and dynamic resolution (except Android XR), IMGUI, subrect viewports, camera stacking.
- Mechanism: no native render passes on WebGL.
- Conditions: mobile web still runs on tilers: avoid intermediate targets anyway (principle).
- Applies to: WebGL2 (WebGPU: unverified).
- Unity 6.7: as stated.
- Verify: Render Graph Viewer.
- Evidence: E1 (manual, `UniversalRenderer.cs`).
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/on-tile-rendering
- Overlaps: urp-tile-vrs-depth-fetch.md agrees.

## Rejected
- "Desktop advice: add a depth prepass to cut overdraw" for mobile: contradicts Arm and PowerVR (F10).
- "Depth D24S8 instead of D32S8 saves 20% memory" (Android page): arithmetic and format support vary by GPU; not kept as a figure.
- "Never use more than 64 threads" as a universal rule: Arm-only guidance (F29).
- "Do not use lowp/fixed": lowp is FP16 on Mali, Rogue and Volcanic; Unity has no separate benefit; SGX-only advice obsolete for Unity 6.7 targets.
- PowerVR "half-rate" and SGX swizzle / branch-to-texture-read penalties (Series5): hardware not targeted.
- Arm guide's "vectorise for Midgard" rule as general: Bifrost+ is scalar; only the FP16 pairing note kept (F16).
- Qualcomm combined-image-sampler 2-5% fill-rate figure: Vulkan API choice Unity does not expose.
- "Manual front-to-back sorting is unnecessary" as general: only newer Mali prepass and PowerVR HSR (F14).
- Unity optimize-shaders "mobile notes" returned by the fetch summariser: not page text.

## Open questions
- Unified memory: no vendor source read here quantifies or explains CPU/GPU sharing for Unity (checklist 4.B); only "bandwidth is shared" (Arm 2.3).
- Does Unity 6.7's cross-compiler keep half literals in half on Metal and Vulkan? Needs compiled-code check.
- Which `ExtendedFeatureFlags` / store actions does URP pick with MSAA on Android GLES (`EXT_multisampled_render_to_texture`)?
- Adreno last ~30k characters of 80-78185-2 and Adreno precision/varyings on 8xx unread.
- GLES framebuffer fetch: manual lists only Vulkan and Metal for `SetInputAttachment`, while F06/F04 code paths include a GLES fallback; runtime behaviour unverified.
- ASTC decode mode control in Unity 6.7.

## Discovered sources
- Arm blog, picking the most efficient load/store operations: https://developer.arm.com/community/arm-community-blogs/b/mobile-graphics-and-gaming-blog/posts/picking-the-most-efficient-load-store-operations (F02 depth)
- Arm blog, Vulkan subpasses: https://developer.arm.com/community/arm-community-blogs/b/mobile-graphics-and-gaming-blog/posts/vulkan-subpasses-the-good-the-bad-and-the-ugly
- PowerVR topics not yet read: optimal-particle-rendering, efficient-sprite-rendering, preferred-lighting/shadowing: same site
