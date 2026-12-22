# UDC: Unity 6.7 manual on post-processing and full-screen effects

Manual pages are read as E1 (engine documentation). Where a page was thin, the matching URP 17.7.0 package file
was read to check it; those checks are marked E4. Manual base: `https://docs.unity.com/en-us/engine/6000.7/manual/`
(written below as `manual/`). Manual licence: Unity documentation terms (https://unity.com/legal/docs-terms);
package source: Unity Companion License (`com.unity.render-pipelines.universal/LICENSE.md`). No code copied.

## Sources reviewed
- Add post-processing in URP: manual/post-processing-and-full-screen-effects/urp/add-post-processing (retrieved 2026-12-22; revision 6000.7 manual; licence Unity docs terms; status done)
- Post-processing effect list (URP): manual/post-processing-and-full-screen-effects/urp/effect-list (retrieved 2026-12-22; 6000.7; Unity docs terms; done: index only, no cost data)
- On-tile post-processing in URP: manual/post-processing-and-full-screen-effects/urp/on-tile-post-processing (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Reduce GPU bandwidth with on-tile rendering: manual/analysis/graphics-performance-profiling/in-urp/on-tile-rendering (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Graphics performance and profiling in URP (landing): manual/analysis/graphics-performance-profiling/in-urp (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Understanding performance in URP: manual/analysis/graphics-performance-profiling/in-urp/understand-performance/understand-performance (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- URP Asset reference: manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Render graph introduction: manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/introduction (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Optimize a render graph: manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/optimize (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Render Graph Viewer reference: manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/viewer-reference (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Read depth as an input attachment: manual/analysis/graphics-performance-profiling/in-urp/framebuffer-fetch/read-depth-input-attachment (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Full Screen Pass Renderer Feature reference: manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Custom post-processing with Volume support: manual/post-processing-and-full-screen-effects/urp/custom-post-processing/with-volume (retrieved 2026-12-22; 6000.7; Unity docs terms; done: page is a stub, template read in source)
- Camera stacking concepts: manual/cameras/urp/multiple/camera-stacking-concepts (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Introduction to upscaling in URP: manual/cameras/urp/change-resolution-scale-urp/upscaling-introduction (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Upscaling requirements in URP: manual/cameras/urp/change-resolution-scale-urp/upscaling-requirements (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Color Lookup override: manual/post-processing-and-full-screen-effects/urp/effect-list/color-lookup (retrieved 2026-12-22; 6000.7; Unity docs terms; done: two properties, no cost data)
- Integration with post-processing (URP): manual/post-processing-and-full-screen-effects/urp/integration-with-post-processing (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Post-processing effect availability reference: manual/post-processing-and-full-screen-effects/effect-availability-reference (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Bloom override: manual/post-processing-and-full-screen-effects/urp/effect-list/bloom (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Depth of Field landing: manual/post-processing-and-full-screen-effects/urp/effect-list/depth-of-field-urp (retrieved 2026-12-22; 6000.7; Unity docs terms; done: links only)
- URP post-process Volume script templates: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt`, `NewPostProcessVolumeComponent.cs.txt` (read 2026-12-22; URP 17.7.0 sha1 247aa70; Unity Companion License; done)
- Full Screen Pass feature source: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/FullScreenPassRendererFeature.cs`, `Runtime/RenderingUtils.cs` (read 2026-12-22; URP 17.7.0; Unity Companion License; done for the lines cited)

## Findings

### UDC-F01: Full Screen Pass "Fetch Color Buffer" (on by default) adds a full-screen copy pass
- Topics: architecture, bandwidth, render-graph, unity-compat
- Claim: The manual says Fetch Color Buffer binds the camera's current color to `_BlitTexture` and gives no cost. The 17.7 source shows the field defaults to true; with it on, the pass sets `requiresIntermediateTexture`, creates `_CameraColorFullScreenPass`, records an extra `AddBlitPass` named "Copy Color Full Screen" (camera color to the new texture), then draws the material from that copy back into `activeColorTexture`. Two full-screen passes per feature, not one.
- Mechanism: the material cannot read and write the same target, so the copy is the price of sampling the color; it is a sampled read (`UseTexture`), so the copy and the draw cannot merge into one native pass with the color producer.
- Conditions: needed when the shader samples the scene color (any neighbour taps). Turn it off for effects that only blend over the image (vignette overlay, fade, tint with blend state): then no copy and no forced intermediate texture.
- Applies to: URP; all GPUs; all APIs. Unity 6.7: built in (Full Screen Pass Renderer Feature > Fetch Color Buffer).
- Implementation: for a single-pass color read, use a custom feature that writes a new texture and swaps `resourceData.cameraColor` (UDC-F05) instead of copy then draw back.
- Verify: Render Graph Viewer shows "Copy Color Full Screen" plus the feature pass; Frame Debugger shows two draws.
- Evidence: E4 (FullScreenPassRendererFeature.cs default and RecordRenderGraph); E1 for the manual's property text.
- Sources: manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/FullScreenPassRendererFeature.cs` lines 46, 126, 174-186
- Overlaps: render-graph-principles.md lists Requirements and Bind Depth-Stencil cost but not this copy; shaders-urp-features.md "Full-screen effect, no code" omits it. Both agree as far as they go; the copy is new.

### UDC-F02: Full Screen Pass Requirements map to URP passes, and decide Tile-Only compatibility
- Topics: architecture, render-graph, mobile, unity-compat
- Claim: Manual: None adds no pass; Depth makes a depth texture copy; Normal adds a normals pass; Color creates the opaque texture (not the Fetch Color Buffer texture); Motion creates motion vectors; Everything adds all four; Bind Depth-Stencil "has an impact on performance". Source: in Tile-Only Mode the feature logs an error and does not enqueue when it is incompatible. Incompatible: Fetch Color Buffer on, Color requested, any of Depth/Normal/Motion on the Deferred path, Depth or Motion without Normal at an injection point after Before Rendering Opaques (URP then copies depth). Depth with Normal is compatible on Forward (URP adds a depth-normals prepass instead of a copy).
- Mechanism: copies sample a stored attachment (forces a store); a prepass writes its own target before the main pass.
- Conditions: request only what the shader samples. On tile GPUs, a depth copy after opaques costs a store and reload of depth; a depth prepass costs extra geometry work instead: measure which is cheaper.
- Applies to: URP; tile-based GPUs for the Tile-Only rules; all APIs.
- Unity 6.7: built in.
- Verify: Render Graph Viewer for Copy Depth, Copy Color, DepthNormals prepass, MotionVectors; Console error "not compatible with Tile-Only Mode".
- Evidence: E1 (manual property list); E4 (RenderingUtils.IsCompatibleWithTileOnlyMode, AddRenderPasses).
- Sources: manual/.../custom-post-processing/renderer-feature-full-screen-pass; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RenderingUtils.cs` lines 137-154; `.../RendererFeatures/FullScreenPassRendererFeature.cs` lines 89-95, 113-119
- Overlaps: render-graph-principles.md says each Requirements entry adds its pass: agrees. urp-tile-vrs-depth-fetch.md lists depth and opaque textures as store-forcing: agrees; the Depth+Normal prepass exception is new.

### UDC-F03: Full Screen Pass has no activity gate; it runs on every eligible camera while the feature is enabled
- Topics: cpu, architecture, unity-compat
- Claim: `AddRenderPasses` skips only Preview and Reflection cameras, offscreen depth cameras, a null material, an out-of-range pass index and Tile-Only incompatibility. It reads no Volume and no intensity, so a full-screen material with zero visual effect still costs its passes (and the copy of UDC-F01) on every game camera every frame.
- Mechanism: renderer features have no notion of "effect off" unless the feature checks something.
- Conditions: effects toggled at runtime (damage flash, underwater) should turn the feature off (`ScriptableRendererFeature.SetActive(false)`) when idle, or use a Volume-driven custom feature (UDC-F04).
- Applies to: URP; all. Unity 6.7: built in (feature), gating is a custom implementation.
- Verify: Render Graph Viewer or Frame Debugger with the effect visually off: the pass must be absent.
- Evidence: E4 (source lines read).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/FullScreenPassRendererFeature.cs` lines 98-127
- Overlaps: none; post-processing-grading.md suggests animating `volume.weight` for flashes, which only works for Volume-driven effects.

### UDC-F04: URP's custom post-process template skips the pass when the Volume effect is inactive
- Topics: cpu, architecture, unity-compat
- Claim: The manual page only says to edit the `AddRenderPasses` line that reads the Volume. The template (Assets > Create > Scripting > URP Post-process Volume Scripts) returns early, before `EnqueuePass`, for a null material or pass, for Preview and Reflection cameras, and when `VolumeManager.instance.stack?.GetComponent<T>()` is null or `!IsActive()`. The Volume component implements `IPostProcessComponent.IsActive()` as `intensity > 0`. It sets `ConfigureInput(ScriptableRenderPassInput.None)` and injects at After Rendering Post Processing.
- Mechanism: a pass that is never enqueued records nothing, allocates no texture and forces no intermediate texture.
- Conditions: keep the early-out for every custom effect; make `IsActive` reflect every parameter that makes the effect visible (not only intensity). Keep `ConfigureInput(None)` unless the shader samples depth, normals, motion or opaque.
- Applies to: URP; all. Unity 6.7: built in (template).
- Verify: Volume intensity 0: no pass in the Render Graph Viewer, no `_CameraColorCustomPostProcessing` texture.
- Evidence: E4 (template source); E1 for the manual excerpt.
- Sources: manual/post-processing-and-full-screen-effects/urp/custom-post-processing/with-volume; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt` lines 41-66; `NewPostProcessVolumeComponent.cs.txt` lines 21-35
- Overlaps: no existing topic covers custom Volume effects or the inactive skip. Candidate CPU-side rule for the new topic.

### UDC-F05: The template writes a new texture and swaps cameraColor: one raster pass, sampled read, forced intermediate
- Topics: render-graph, bandwidth, architecture
- Claim: In `RecordRenderGraph` the template creates a texture from the camera color descriptor (`clearBuffer = false`), reads `cameraColor` with `UseTexture` (sampling), renders a 3-vertex `DrawProcedural` into the new texture and sets `resourcesData.cameraColor` to it, so no copy back. A code comment says to use `SetInputAttachment` if the material uses framebuffer fetch. The constructor sets `requiresIntermediateTexture = true`. A `kBindDepthStencilAttachment` switch shows how to bind depth.
- Mechanism: swapping the handle saves the second full-screen pass of copy-then-draw-back (UDC-F01). Sampled input still splits the native render pass from the producer; input-attachment reads keep it merged on Vulkan, Metal and D3D12 when only the current pixel is read.
- Conditions: swap pattern fits any single-input effect. Framebuffer fetch only for per-pixel effects (grading, tint, vignette), not blurs. Forced intermediate texture costs a final blit to the backbuffer when the camera could otherwise render straight to it.
- Applies to: URP; all GPUs; framebuffer fetch on Vulkan, Metal, D3D12. Unity 6.7: built in (template).
- Verify: Render Graph Viewer: one pass, F marker on the input when fetch is used, merge bar.
- Evidence: E4 (template lines 207-258).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt` lines 103-113, 207-258
- Overlaps: shaders-urp-features.md skeleton uses `AddBlitPass` plus the swap: agrees. urp-settings.md framebuffer fetch rule: agrees.

### UDC-F06: Template resource handling: shared material asset, static property block, two Volume lookups per camera
- Topics: cpu, unity-compat
- Claim: The template does not create a material: it serializes a hidden `Material` field, assigned in the Editor from `Runtime/Materials/FullscreenInvertColors.mat` (a Shader Graph material), and builds the pass in `Create()` only if the material exists. A static `MaterialPropertyBlock` is cleared and refilled per draw; `_BlitTexture` and `_BlitScaleBias` use cached `Shader.PropertyToID`, but `_Intensity` is set by string. `VolumeManager.instance.stack.GetComponent<T>()` runs twice per camera (enqueue and execute). The render function lambda captures nothing (compiler-cached delegate, no per-frame allocation). No keywords are used.
- Mechanism: no per-frame `new` of managed objects; the string overload hashes each call; `GetComponent` on the stack is a dictionary lookup.
- Conditions: harmless at one effect; with many custom effects cache the property ID and pass the Volume values through the pass data instead of a second lookup.
- Applies to: URP; CPU. Unity 6.7: built in (template).
- Verify: Profiler CPU, GC Alloc column 0 B in the feature's marker.
- Evidence: E4 (template lines 11-38, 87-99, 126-144, 250).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt`
- Overlaps: post-processing-grading.md "cache the override once": agrees in spirit. CPU domain owns Volume lookup cost.

### UDC-F07: On-tile post-processing: five effects, version floor, and a silent same-image fallback
- Topics: mobile, bandwidth, architecture, xr, unity-compat
- Claim: The On Tile Post Processing renderer feature applies color grading, vignette, tonemapping, dithering and film grain per tile before the tile is stored, so only the processed tile reaches memory. Needs Unity 6.5+ (untethered XR: 6.3+), URP renderer Post-processing off, Tile-Only Mode on, then the feature; effects still need their Volume overrides. With Tile-Only Mode off it falls back to texture sampling: same image, no bandwidth saving.
- Mechanism: per-pixel effects need only the current pixel, so they can read the color through framebuffer fetch inside the merged pass.
- Conditions: helps on tile-based GPUs when the effect set fits the five; Bloom, DoF, motion blur and other neighbour-reading effects are not offered. Tile-Only Mode excludes HDR, so on-tile grading runs on LDR color.
- Applies to: URP; tile-based GPUs (Mali, Adreno, Apple, PowerVR, XR headsets); APIs with native render passes, not WebGL. Unity 6.7: built in.
- Verify: Render Graph Viewer on the device: framebuffer input (F) on the post pass, one merged pass; no texture-sampling fallback.
- Evidence: E1.
- Sources: manual/post-processing-and-full-screen-effects/urp/on-tile-post-processing; manual/analysis/graphics-performance-profiling/in-urp/on-tile-rendering
- Overlaps: post-processing.md On Tile Post Processing bullet agrees; the 6.5/6.3 floor, the LDR consequence (inferred from Tile-Only's HDR exclusion) and the device check are new.

### UDC-F08: Tile-Only Mode validation disables URP Asset settings and throws on incompatible passes
- Topics: mobile, bandwidth, measurement, unity-compat
- Claim: The URP Asset reference marks Depth Texture, Opaque Texture, GPU Occlusion Culling, HDR, MSAA, Scaling Mode and (on some platforms) Render Scale as disabled by On-Tile Validation. Tile-Only Mode keeps camera targets on tile and stores only the backbuffer color; main camera targets then use the backbuffer UV orientation. Compatible custom features "work automatically". Validation (shared with Render Graph Enable Validity Checks) throws on an incompatible pass, is stripped from release builds, and with it off rendering "can silently fall off-tile".
- Mechanism: each listed feature samples or resolves a camera target as a texture, which needs a store.
- Conditions: helps tile GPUs with an LDR, no-AA or FXAA-in-shader, single-camera frame. Not useful on desktop discrete GPUs (renders correctly, no saving).
- Applies to: URP; tile-based GPUs; all platforms except WebGL. Unity 6.7: built in.
- Verify: Render Graph Viewer before and after; keep validation on in development builds except while profiling; Load/Store view shows only the backbuffer store.
- Evidence: E1.
- Sources: manual/analysis/graphics-performance-profiling/in-urp/on-tile-rendering; manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset
- Overlaps: urp-tile-vrs-depth-fetch.md holds the store-forcing list and validation warning: agrees. New: GPU Occlusion Culling and Scaling Mode in the disabled set, backbuffer UV orientation.

### UDC-F09: Render Graph Viewer fields to check full-screen passes
- Topics: measurement, render-graph
- Claim: The viewer reference lists: pass filters (Culled, Raster, Unsafe, Compute); View Options > Load Store Actions (triangles: blue Clear, green Load, red Store, gray Don't Care); F icon for framebuffer fetch reads; globe for global textures; blue merge bar under merged passes; Pass List > Native Render Pass Info and "Pass break reasoning" (why it did not merge with the next pass); Resource List Size, Format (`GraphicsFormat`), Clear, BindMS, Samples, Memoryless; yellow resource-access bar for graphics fences (async compute waits). Targets: Editor, Local or Remote player, Direct Connection by IP.
- Mechanism: these show where a post chain stores to memory, which format and size each intermediate has, and why merging stopped.
- Conditions: an intermediate in a 64-bit format where 32-bit would do, a red Store on a texture nobody reads later, or a pass break before a per-pixel effect are the post-processing red flags.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: this is the verification tool; confirm on the target device (merging is platform dependent).
- Evidence: E1.
- Sources: manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/viewer-reference
- Overlaps: render-graph-principles.md mentions "Failed to merge", F and player requirements: agrees. Load/Store view, Format and Memoryless columns, pass break reasoning and fence colours are new.

### UDC-F10: Render Graph optimize page: reuse URP copies, input attachments, fewer passes, swap instead of blit back
- Topics: render-graph, architecture, mobile
- Claim: Unity's five rules: request URP's Copy Color (`_CameraTargetAttachment` to opaque texture) and Copy Depth with `ConfigureInput` instead of own copies; use a depth input attachment instead of Copy Depth when only the current pixel's depth is needed; prefer `AddRasterRenderPass`; read only the current pixel through `SetInputAttachment` and `LOAD_FRAMEBUFFER_X_INPUT`; do not split passes for code organisation (each costs CPU); `AddUnsafePass` can combine work but URP cannot optimise it; write a new texture and set `resourceData.cameraColor` instead of blitting to and from the camera color. Merging matters most on TBDR devices (energy, battery).
- Mechanism: every pass boundary on TBDR is a potential store and load; every pass is CPU record and compile work.
- Conditions: applies to every custom full-screen effect.
- Applies to: URP; TBDR most; all APIs (input attachments: Vulkan, Metal, D3D12). Unity 6.7: built in.
- Verify: Render Graph Viewer pass count and merge bar.
- Evidence: E1.
- Sources: manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/optimize; manual/.../render-graph/introduction
- Overlaps: render-graph-principles.md and urp-settings.md hold nearly all of it: agrees. New only: the `LOAD_FRAMEBUFFER_X_INPUT` macro name and Copy Color's source/target names.

### UDC-F11: Depth input attachment for on-tile depth effects: D3D12 and Vulkan only, no fallback
- Topics: mobile, bandwidth, screen-space, unity-compat
- Claim: `FetchSceneDepth(fragCoord)` (or with a sample index under MSAA) reads the current pixel's depth from on-chip memory; URP sets `_DEPTH_AS_INPUT_ATTACHMENT[_MSAA]`; include `DeclareDepthTexture.hlsl`. D3D12 and Vulkan only; check `SystemInfo.supportsDepthAttachmentAsInputAttachment`; "no automatic fallback" (the sample returns 0). Setup is documented only through Render Objects (Depth, Set As Input Attachment, event After Rendering Opaques or later). Named uses: on-tile depth fog and smoke. Unity says it reduces bandwidth, especially on TBDR.
- Mechanism: no depth store and no depth texture sample.
- Conditions: per-pixel depth effects drawn as geometry (fog volumes, soft particles). Not for effects that read neighbouring depth (SSAO, DoF, edge detection). Metal is not listed.
- Applies to: URP; D3D12, Vulkan. Unity 6.7: built in.
- Verify: log the SystemInfo flag on device; Render Graph Viewer: no Copy Depth.
- Evidence: E1.
- Sources: manual/analysis/graphics-performance-profiling/in-urp/framebuffer-fetch/read-depth-input-attachment
- Overlaps: urp-tile-vrs-depth-fetch.md Depth input attachment: agrees. New: Metal not listed, neighbour reads unsupported (inferred from the API signature).

### UDC-F12: URP Asset settings with stated post-processing cost
- Topics: formats, bandwidth, color, cpu, unity-compat
- Claim: HDR off skips HDR calculations for better performance on lower-end hardware. HDR Precision 64 bit avoids banding but "requires higher bandwidth and might make sampling slower"; 32 bit has no alpha, so Alpha Processing with HDR needs 64 bit. LUT Size (default 32): higher sizes have a potential performance and memory cost. Fast sRGB/Linear Conversions: faster, less accurate approximations. Grading Mode HDR grades before tonemapping; LDR applies a limited grade after tonemapping. Store Actions: Auto uses Discard but falls back to Store when injected passes are detected; Store "significantly increases" bandwidth on mobile and tile GPUs. Debug Level Profiling adds Frame Debugger tags.
- Mechanism: 64-bit color doubles bytes per pixel of every full-screen read and write; store actions decide main-memory writes.
- Conditions: Alpha Processing (UDC-F15) silently forces the 64-bit cost when HDR is on.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: Render Graph Viewer Format column for `_CameraColorAttachment`; Load/Store view.
- Evidence: E1.
- Sources: manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset
- Overlaps: urp-settings.md (64-bit HDR cost) and urp-settings-checklist.md (LUT size, LDR grading, Fast sRGB, Store Actions) agree. New: Alpha Processing needs 64-bit with HDR; Auto falls back to Store when passes are injected.

### UDC-F13: Lens flare toggles in the URP Asset allocate variants and memory
- Topics: cpu, unity-compat
- Claim: URP Asset > Post-processing > Data Driven Lens Flare and Screen Space Lens Flare each "allocate the shader variants and memory" URP needs for that effect.
- Mechanism: the toggle decides whether the lens flare shaders and their resources are kept and prepared, independent of whether any Volume or light uses them.
- Conditions: turn each off in URP Assets (per quality tier) that never show that flare type; build size and memory saving, no visual change if unused.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: build Shader Variant Log Level output; Memory Profiler for lens flare textures.
- Evidence: E1.
- Sources: manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset
- Overlaps: post-processing-grading.md covers lens flare setup only: new.

### UDC-F14: Upscaler choices that cost GPU time at Render Scale 1 or block the upscaler with post on
- Topics: upscaling, unity-compat
- Claim: Temporal upscalers and FSR 1.0 (sharpening) still run at Render Scale 1.0 "because it still improves image quality". URP treats a Render Scale within 0.05 of 1.0 as 1.0. The Nearest-Neighbor filter does not work when post-processing is enabled. UI renders at display resolution. Scene view, preview and reflection cameras are never upscaled. FSR 1.0 needs shader model 4.5; STP needs compute shaders and is not supported on OpenGL ES 3.
- Mechanism: the upscaler pass runs whenever it is selected, not only when resolution differs.
- Conditions: a tier at Render Scale 1 that does not want the extra pass should pick Auto (bilinear) or Scaling Mode None. Integer pixel-art scaling needs post-processing off.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: Render Graph Viewer or Frame Debugger for the FSR or STP pass at Render Scale 1.
- Evidence: E1.
- Sources: manual/cameras/urp/change-resolution-scale-urp/upscaling-introduction; manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset
- Overlaps: urp-upscaling.md says STP forces TAA even at Render Scale 1: agrees. New: FSR 1.0 at 1.0, the 0.05 snap, Nearest-Neighbor with post.

### UDC-F15: Where upscalers sit in the post chain decides which effects run at render resolution
- Topics: upscaling, temporal, architecture, bloom-blur, dof, motion-blur
- Claim: Temporal upscalers run during post-processing in place of TAA: after Stop NaNs, SMAA and Depth of Field, before Motion Blur, Bloom and tonemapping. Spatial upscalers run in the final post pass after all other effects. Alpha Processing rebuilds alpha with TAA's temporal technique every frame (GPU cost) and needs a few frames to settle after a cut.
- Mechanism: effects after the upscaler work on display-resolution images, effects before it on render-resolution images.
- Conditions: inference (E0, to confirm in URR source): with a temporal upscaler, Bloom, Motion Blur and the uber pass cost scales with display resolution, so lowering Render Scale does not cut their cost; with a spatial upscaler every post effect runs at render resolution and shrinks with it. On a 4K output this decides whether Bloom's cost stays.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: Render Graph Viewer Size column of Bloom and Uber targets with STP versus FSR 1.0 at Render Scale 0.5.
- Evidence: E1 (order); E0 (cost consequence).
- Sources: manual/cameras/urp/change-resolution-scale-urp/upscaling-introduction
- Overlaps: urp-upscaling.md (temporal upscalers replace TAA, Alpha Processing cost): agrees. The chain position and resolution consequence are new.

## Rejected

## Open questions
- Full Screen Pass with Fetch Color Buffer on: does the "Copy Color Full Screen" blit merge with anything, and is a cheaper path (swap like the template) planned? URR to confirm in RecordRenderGraph context.
- Template bug candidate: `NewPostProcessRendererFeature.cs.txt` `Dispose` calls `m_FullScreenPass.Dispose()` without a null check, while `Create()` leaves `m_FullScreenPass` null when no material is assigned (lines 36-37, 68-72): likely NullReferenceException on dispose. Needs a probe before a bug draft.
- Store Actions (URP Asset) under Render Graph: does the setting still apply, or does the graph compute store actions? The manual text reads like the Compatibility Mode behaviour.

## Discovered sources
