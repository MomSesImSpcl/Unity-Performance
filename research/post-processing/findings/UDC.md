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
- Depth of Field Volume Override and reference: manual/post-processing-and-full-screen-effects/urp/effect-list/depth-of-field-urp/volume-override, .../volume-override-reference (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Motion Blur, Film Grain, Panini Projection, Lens Distortion, Chromatic Aberration, Tonemapping, Color Adjustments overrides: manual/post-processing-and-full-screen-effects/urp/effect-list/{motion-blur,film-grain,panini-projection,lens-distortion,chromatic-aberration,tonemapping,color-adjustments} (retrieved 2026-12-22; 6000.7; Unity docs terms; done: Film Grain, Panini, Lens Distortion, CA and Color Adjustments state no cost)
- Tone mapping modes in URP: manual/post-processing-and-full-screen-effects/urp/tonemapping-modes (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Screen Space Lens Flare override and reference: manual/visual-effects/lens-flares/lens-flare/post-processing-screen-space, .../reference-screen-space (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Lens flare type comparison and Lens Flare (SRP) reference: manual/visual-effects/lens-flares/lens-flare/choose-a-lens-flare-type, .../srp-reference (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- URP anti-aliasing: manual/render-pipelines/universal-render-pipeline/anti-aliasing (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Camera component reference (URP): manual/cameras/urp/camera-components-reference/camera-component-reference (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Camera render order: manual/cameras/urp/advanced; Apply different post-processing to cameras: manual/cameras/urp/multiple/apply-different-post-proc-to (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Volumes: manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/{volumes,volumes-troubleshooting,volume-component-reference} (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Tile-based rendering in XR: manual/xr/graphics/on-tile-rendering (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- HDR output in URP, custom pass troubleshooting, custom overlay: manual/materials-and-shaders/graphics-color/hdr/hdr-in-urp/{hdr-output,troubleshoot-hdr-custom-pass,hdr-output-implement-custom-overlay} (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Optimize for untethered XR devices: manual/xr/graphics/untethered-device-optimization (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- Introduction to post-processing (pipelines, Built-in and PPv2 status): manual/post-processing-and-full-screen-effects/overview (retrieved 2026-12-22; 6000.7; Unity docs terms; done)
- HDRP 17.7.0 package docs (Bloom, Chromatic Aberration, Depth of Field, Motion Blur, custom post-processing scripts): `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Documentation~/` (read 2026-12-22; HDRP 17.7.0; Unity Companion License; partial: Frame Settings page has no post-processing lines, not followed further)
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
- Conditions: helps on tile-based GPUs when the effect set fits the five; Bloom, DoF, motion blur and other neighbour-reading effects are not offered. Inference (open question): Tile-Only Mode excludes HDR, so on-tile grading likely runs on LDR color.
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
- Conditions: Alpha Processing (UDC-F15) with HDR on needs HDR Precision 64 bit, so it brings the 64-bit bandwidth cost with it.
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

### UDC-F16: Any pass that forces an intermediate texture adds a final blit and leaves the tile
- Topics: architecture, bandwidth, mobile, xr
- Claim: Unity's XR on-tile page: features that create non-memoryless intermediate textures "result in an additional final blit pass" and cannot stay on tile; only memoryless intermediates (Vulkan or Metal, `RenderTexture.memorylessMode`) stay on tile. Its avoid list: intermediate textures, depth and opaque textures, upscalers, URP built-in post-processing, and features needing intermediates (Decal, Full Screen Pass with Fetch Color Buffer, SSAO). The goal graph renders one merged pass straight to the eye texture, with on-tile post reading `cameraTargetAttachment` through framebuffer fetch.
- Mechanism: the backbuffer cannot be sampled, so URP renders to its own color target and copies it out at the end; that target lives in memory unless memoryless.
- Conditions: custom passes that set `requiresIntermediateTexture` (UDC-F05) or Fetch Color Buffer (UDC-F01) pay this on every platform; on desktop the blit is one full-screen copy, on tile GPUs also a store and reload. Worth it when the effect needs neighbour reads.
- Applies to: URP; tile GPUs and XR most; all APIs. Unity 6.7: built in (behaviour).
- Verify: Render Graph Viewer: a final blit pass to the backbuffer, red Store on `_CameraTargetAttachment`, Memoryless column False.
- Evidence: E1.
- Sources: manual/xr/graphics/on-tile-rendering
- Overlaps: xr-multiview-tiles.md (only memoryless stays on tile, intermediates add a final blit, avoid FullScreenPass with FetchColorBuffer): agrees. New: the rule is not XR-specific; it explains UDC-F01 and F05 costs.

### UDC-F17: Camera Stop NaNs is costly; Unity says enable it only for NaNs you cannot fix
- Topics: architecture, cpu, unity-compat
- Claim: Camera > Rendering > Stop NaNs "is a resource-intensive process" with a "negative performance impact"; enable it only for NaN issues you cannot fix. It needs Post Processing on and exists on Base cameras only. It runs first in the post chain (upscaling page order: Stop NaNs, SMAA, DoF, then the temporal upscaler).
- Mechanism: inference (URR to confirm): an extra full-screen pass that replaces NaN and Inf pixels before any blur spreads them.
- Conditions: a NaN source (division by zero, negative pow in a custom shader) should be fixed at its shader; Stop NaNs is a fallback, not a default. Without it, Bloom and TAA spread one NaN pixel into black blocks.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: Render Graph Viewer or Frame Debugger: Stop NaNs pass present only when the camera flag is set.
- Evidence: E1.
- Sources: manual/cameras/urp/camera-components-reference/camera-component-reference; manual/cameras/urp/change-resolution-scale-urp/upscaling-introduction
- Overlaps: none in existing knowledge: new.

### UDC-F18: Camera anti-aliasing settings with stated cost and trade-offs
- Topics: antialiasing, temporal, mobile, unity-compat
- Claim: FXAA is a full-screen pass and the least resource-intensive AA in URP; Unity recommends it for mobile. SMAA quality Low, Medium, High: "the difference in resource intensity is fairly small between Low and High". TAA Quality Very Low to Very High; Mip Bias lower has "a negative impact on performance"; Base Blend Factor higher means more history and more ghosting; Variance Clamp Scale lower cuts ghosting but flickers more; Jitter Scale lower cuts flicker but weakens AA; Contrast Adaptive Sharpening is overridden when FSR or STP upscaling is on. TAA does not work with MSAA, camera stacking or dynamic resolution. MSAA is cheaper than the other methods only on a tiled GPU with no post-process AA and no custom renderer features; otherwise more costly on most hardware.
- Mechanism: inference (URS to confirm): SMAA presets change search work, not the pass count; a negative TAA mip bias selects finer mips, so texture fetches touch more memory.
- Conditions: on SMAA, lowering the preset saves little; switching method or resolution saves more. MSAA's tile advantage disappears with any feature that resolves or samples the target.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: GPU time per AA pass (Frame Debugger marker, GPU profiler) at each setting.
- Evidence: E1.
- Sources: manual/render-pipelines/universal-render-pipeline/anti-aliasing; manual/cameras/urp/camera-components-reference/camera-component-reference
- Overlaps: urp-settings.md (FXAA mobile, MSAA on tile, StoreAndResolve) and gpu-load.md (no fixed AA ranking) agree. New: SMAA preset cost is small, TAA Mip Bias cost, TAA incompatibilities, CAS override.

### UDC-F19: Camera stacks repeat work in full; post-processing runs once on the last camera
- Topics: architecture, cpu, bandwidth
- Claim: An Overlay camera used in several stacks (or twice in one) is culled and rendered again each time: Unity "does not reuse any element of the culling or rendering operation". Each camera in a stack that writes the same target draws its pixels again; overlapping base cameras redraw the overlap. Apply post-processing only on the last camera in the stack; URP then renders post once for the stack. Base cameras always clear depth; Background Type Uninitialized skips the color clear but only when the camera draws every pixel (contents undefined on TBDR GPUs). Stacks cannot mix 2D and Universal renderers.
- Mechanism: no culling or render-state sharing across cameras; each overlay is a full render loop.
- Conditions: prefer one camera plus Render Objects for weapon layers (existing topic); keep overlays disabled while empty.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: Frame Debugger per camera; Render Graph Viewer camera dropdown; overdraw view.
- Evidence: E1.
- Sources: manual/cameras/urp/multiple/camera-stacking-concepts; manual/cameras/urp/advanced; manual/cameras/urp/camera-components-reference/camera-component-reference
- Overlaps: cameras-stacking-capture.md (post on last camera, disable idle overlays, Render Objects alternative): agrees. New: repeated overlays are not deduplicated; Uninitialized background on TBDR. The "advanced" page says Overlay cameras do nothing with the 2D Renderer, while the concepts page only forbids mixing: see Open questions.

### UDC-F20: Volume framework cost and the default-profile cache
- Topics: cpu, unity-compat
- Claim: URP visits every enabled Volume on active GameObjects and interpolates values from all Volumes with non-zero contribution. Default volumes (Graphics settings, URP Asset profile) are computed once at scene load or quality change and cached. Script edits to a Default or Quality Volume Profile have no effect until `VolumeManager.instance.OnVolumeProfileChanged(profile)` recaches it, which "adds extra workload" and can decrease interpolation performance: use only when necessary; for runtime changes use a scene Global Volume (not cached). Camera > Environment > Update Mode: Every Frame, Via Scripting, or Use Pipeline Settings. In the Editor outside Play mode Volumes update every frame regardless.
- Mechanism: per-camera stack evaluation walks all Volumes; the default stack is precomputed.
- Conditions: many always-on Volumes cost every frame per camera; static grading belongs in the default profile; animated values in one scene Global Volume.
- Applies to: URP; CPU. Unity 6.7: built in.
- Verify: Profiler CPU marker for the Volume update per camera; compare Every Frame and Via Scripting.
- Evidence: E1.
- Sources: manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volumes; .../volumes-troubleshooting; manual/cameras/urp/camera-components-reference/camera-component-reference; manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset
- Overlaps: post-processing.md (default volumes cheap, Via Scripting plus `UpdateVolumeStack`) agrees. New: `OnVolumeProfileChanged` and its cost, per-camera Update Mode, Editor always updates.

### UDC-F21: Screen Space Lens Flare reuses Bloom's buffer; Samples and streak resolution set its cost
- Topics: bloom-blur, uber, unity-compat
- Claim: SSLF fetches bright areas from the same buffer as Bloom, so a Bloom override present with Intensity 0 hides the flares. Intensity 0 (default): nothing computed or rendered; each of Regular, Reversed, Warped and Streaks multipliers at 0 skips that flare type. Samples (1-3) "has a big impact on performance". Streak Resolution Half, Quarter or Eighth: lower renders faster. Bloom Mip Bias (0-5, default 1) picks a smaller Bloom mip (smaller, blurrier flares). GPU cost only; some flares need HDR for full intensity. The URP Asset Screen Space Lens Flare toggle must be on (UDC-F13).
- Mechanism: reads an existing Bloom mip instead of its own bright-pass chain; inference: each extra sample adds flare work per pixel.
- Conditions: cheapest when Bloom already runs; keep Samples 1, streaks at Quarter or Eighth on mobile, unused flare types at 0.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: Render Graph Viewer: SSLF pass size and count with each multiplier at 0.
- Evidence: E1.
- Sources: manual/visual-effects/lens-flares/lens-flare/post-processing-screen-space; manual/visual-effects/lens-flares/lens-flare/reference-screen-space
- Overlaps: post-processing-grading.md (setup, Intensity above 0): agrees. Cost levers are new.

### UDC-F22: Lens Flare (SRP) costs CPU and GPU; occlusion samples run on the CPU per the manual
- Topics: cpu, bloom-blur, unity-compat
- Claim: Unity's comparison: Lens Flare (SRP) uses CPU and GPU; Screen Space Lens Flare uses GPU only. SRP flares occlude from the depth buffer; occlusion Sample Count is "the number of random samples the CPU uses"; Allow Off Screen lets off-screen lights contribute; occlusion may fail at screen edges. Distance attenuation and scale curves exist per component. The URP Asset Data Driven Lens Flare toggle allocates its variants and memory.
- Mechanism: per-light occlusion and element setup each frame, then per-element draws.
- Conditions: few placed lights (sun, key lamps): SRP flares; many bright spots: SSLF. Keep occlusion Sample Count low and Allow Off Screen off unless needed.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: Profiler CPU marker for lens flares; GPU pass time.
- Evidence: E1 (the CPU-sampling claim is the manual's wording; CPU domain should confirm in core 17.7 LensFlareCommonSRP).
- Sources: manual/visual-effects/lens-flares/lens-flare/choose-a-lens-flare-type; manual/visual-effects/lens-flares/lens-flare/srp-reference
- Overlaps: post-processing-grading.md (setup, one asset for many lights): agrees. Cost split is new.

### UDC-F23: Tonemapping needs HDR; four modes, AgX new, one Adreno limit
- Topics: color, platform, unity-compat
- Claim: Tonemapping requires HDR on the URP Asset. Modes: None, Neutral, ACES, AgX (Contrast, Mid Grey; no saturation control). All modes work with both Grading Modes (HDR grades before tonemapping, LDR after). ACES HDR tone mapping is not supported on Android Adreno 300 series GPUs. No mode has a stated cost.
- Mechanism: in URP the tonemapper is part of the grading LUT pass (to confirm in URR/CLR); mode choice should not change the uber pass cost.
- Conditions: low-end LDR projects (HDR off) get no tonemapping at all; on-tile post (UDC-F07) lists tonemapping under Tile-Only Mode, which excludes HDR: see Open questions.
- Applies to: URP; all; Adreno 3xx limit. Unity 6.7: built in.
- Verify: Frame Debugger LUT builder pass and its keywords per mode.
- Evidence: E1.
- Sources: manual/post-processing-and-full-screen-effects/urp/effect-list/tonemapping; manual/post-processing-and-full-screen-effects/urp/tonemapping-modes
- Overlaps: no existing topic names AgX or the Adreno limit: new.

### UDC-F24: HDR output: inject custom passes before post-processing to avoid manual conversion
- Topics: color, architecture, unity-compat
- Claim: HDR output runs tonemapping, then the transfer function; linear color space only. Passes at or after After Rendering Post Processing (and overlays such as UI or other cameras' output) must tonemap and convert color space themselves when HDR output and post-processing are both on (`SetupHDROutput` pattern: `cameraData.isHDROutputActive`, `hdrDisplayInformation`, `HDROutputUtils.GetColorSpaceForGamut`, keyword `HDROutputUtils.ShaderKeywords.HDR_INPUT`, disabled otherwise "to reduce resource usage"). Passes at or before Before Rendering Post Processing need nothing. Offscreen cameras get no HDR output processing. Per-camera SDR forbids passes after post, upscaling, FXAA and HDR debug views; with the 2D Renderer post must be off. Platforms: Windows D3D11 (Player only), D3D12, Vulkan; macOS Metal; iOS 16+; consoles; HDR XR; Android Vulkan and GLES.
- Mechanism: after the final grading the image is in display gamut and nits, not scene-linear.
- Conditions: choose Before Rendering Post Processing for effects that do not need graded color; it keeps the shader variant count and math lower.
- Applies to: URP; HDR displays. Unity 6.7: built in.
- Verify: HDR Debug Views; keyword state in Frame Debugger.
- Evidence: E1.
- Sources: manual/materials-and-shaders/graphics-color/hdr/hdr-in-urp/hdr-output; .../troubleshoot-hdr-custom-pass
- Overlaps: none on HDR output in existing knowledge: new.

### UDC-F25: The HDR custom-overlay sample copies camera color for manual blending
- Topics: architecture, bandwidth, color
- Claim: Unity's HDR overlay sample adds two raster passes at After Rendering Post Processing: "Copy Camera" (full-size color copy, no depth, into `_CustomCameraColorCopy`) and "Blit Overlay" with `Blend Off`, blending in the fragment shader. It gates the feature on `cameraType == CameraType.Game` and `resolveFinalTarget` (last camera of the stack), re-allocates the overlay `RTHandle` only when the texture changes, sets a local `TONEMAPPING` keyword with `CoreUtils.SetKeyword`, and destroys its material in `Dispose`.
- Mechanism: manual blending needs the destination as a texture, hence the copy.
- Conditions: inference (E0): fixed-function alpha blending (`Blend SrcAlpha OneMinusSrcAlpha` on the overlay draw, tonemapping the overlay in the shader) gives the same over-composite without the copy pass and its bandwidth. Keep the sample's gating and handle reuse.
- Applies to: URP; all. Unity 6.7: built in (sample pattern).
- Verify: Render Graph Viewer pass count; image diff against the sample.
- Evidence: E1 (sample code); E0 (copy-free alternative).
- Sources: manual/materials-and-shaders/graphics-color/hdr/hdr-in-urp/hdr-output-implement-custom-overlay
- Overlaps: none: new.

### UDC-F26: Effect-level levers the manual states (Bloom, DoF, Motion Blur, Chromatic Aberration)
- Topics: bloom-blur, dof, motion-blur, mobile
- Claim: Bloom: Intensity default 0 (off); High Quality Filtering swaps bilinear for bicubic sampling ("more resource-intensive"); Max Iterations default 6, lower helps high-DPI mobile; Downscale Quarter cuts the initial cost; a lower-resolution Lens Dirt texture uses less memory. DoF: Gaussian blurs only the far field with a limited radius, "the fastest", for lower-end platforms; Bokeh does near and far plus hot-spot bokeh, slower, for console and desktop; Gaussian High Quality Sampling "can cause some performance cost"; Gaussian Max Radius above 1 (default) under-samples (noise). Motion Blur: higher Intensity "can cause lower performance, depending on the Clamp"; lower Clamp is cheaper; Camera Only skips motion vectors. Chromatic Aberration Intensity 0 disables it.
- Mechanism: blur cost follows pass resolution, iteration count and taps per pixel.
- Conditions: Max Radius above 1 is a quality trap, not a speed lever.
- Applies to: URP; all. Unity 6.7: built in.
- Verify: GPU pass time per setting; Render Graph Viewer Bloom mip sizes.
- Evidence: E1.
- Sources: manual/post-processing-and-full-screen-effects/urp/effect-list/bloom; .../depth-of-field-urp/volume-override; .../depth-of-field-urp/volume-override-reference; .../motion-blur; .../chromatic-aberration; manual/post-processing-and-full-screen-effects/urp/integration-with-post-processing
- Overlaps: post-processing.md and gpu-load.md hold the Bloom filter, Downscale, Max Iterations, DoF mode and motion blur levers: agree. New: HQ filtering is bicubic, Lens Dirt memory, Max Radius above 1, Intensity-Clamp coupling. The Motion Blur page also says "URP only blurs camera motions", which contradicts its own Camera and Objects mode.

### UDC-F27: Availability, compatibility and comfort statements across pipelines
- Topics: unity-compat, xr, mobile
- Claim: URP is not compatible with Post Processing Stack v2 and has no post-processing on OpenGL ES 2.0. URP lacks Auto Exposure and post-process Fog (HDRP and PPv2 have them); URP implements SSR as a lighting feature. The availability table lists URP AA as FXAA and SMAA only (stale: URP also has TAA and STP). Unity's "mobile-friendly" default set: Bloom without High Quality Filtering, Chromatic Aberration, Color Grading, Lens Distortion, Vignette. For VR comfort: Vignette is fine; avoid Lens Distortion, Chromatic Aberration and Motion Blur. Lens Distortion at high values breaks border pixels (they need off-screen data); Scale zooms to hide them. Panini Projection targets very wide FOV; no cost stated.
- Mechanism: n/a (policy and support statements).
- Conditions: VR advice is comfort, not cost; it also removes three passes' worth of uber work.
- Applies to: URP, HDRP, Built-in. Unity 6.7: built in.
- Verify: n/a.
- Evidence: E1.
- Sources: manual/post-processing-and-full-screen-effects/urp/integration-with-post-processing; manual/post-processing-and-full-screen-effects/effect-availability-reference; .../effect-list/lens-distortion; .../effect-list/panini-projection
- Overlaps: post-processing.md lists the same cheap set: agrees. New: VR avoid list, URP has no auto exposure, the stale AA column.

### UDC-F28: Untethered XR: on-tile post or no post; copies cost GMEM loads; foveation skip only pays without MSAA
- Topics: xr, mobile, bandwidth, antialiasing
- Claim: Unity recommends on-tile post-processing on untethered XR, "because post-processing is expensive" there without on-tile mode; before Unity 6.3 (no on-tile post), disable post-processing. Opaque and Depth Texture cause extra copies and GMEM loads; read depth through a depth input attachment (D3D12, Vulkan). 2x MSAA "provides a good balance" (Forward and Forward+ only). On Meta Quest (6.7+, OpenXR 1.19.0+) Unity skips foveation on post and final blit passes, which cuts GPU time only without MSAA: profile both. Disable HDR (most headsets cannot show it).
- Mechanism: each off-tile pass stores and reloads two eye-size targets.
- Conditions: if an effect outside the on-tile five is essential, budget it as off-tile work for both eyes.
- Applies to: URP; Quest-class and other tile-based standalone headsets; Vulkan. Unity 6.7: built in.
- Verify: Render Graph Viewer on device: one merged pass to the eye texture.
- Evidence: E1.
- Sources: manual/xr/graphics/untethered-device-optimization; manual/xr/graphics/on-tile-rendering
- Overlaps: xr-multiview-tiles.md and xr-resolution-foveation.md (foveation skip on post, memoryless, avoid list): agree. New: "post is expensive without on-tile" as Unity's stated reason, pre-6.3 advice.

### UDC-F29: HDRP post-processing cost levers stated in the 17.7 docs
- Topics: bloom-blur, dof, motion-blur, temporal
- Claim: Bloom Resolution Quarter or Half; Quarter is advised for very high resolutions such as 4K consoles as "less resource-intensive". High Quality Prefiltering uses 13 samples instead of 4 (less flicker from small bright objects, more cost); High Quality Filtering is bicubic instead of bilinear. Chromatic Aberration is computed after Bloom "for performance reasons"; its Quality picks Max Samples (HDRP Asset presets or Custom). DoF near and far Sample Count: lower is faster. Physically Based DoF runs a second TAA pass. Motion Blur, in order of effect: lower Sample Count (samples are clamped to at least a pixel apart, so slow movers barely change), higher Minimum Velocity (less screen blurred), lower Maximum Velocity and Camera Clamp ("more friendly to the GPU" access).
- Mechanism: tap counts and pass resolution; short blur vectors keep texture reads cache-local.
- Conditions: Quarter-resolution Bloom matters most at 4K output; at 1080p the saving and the softness both shrink.
- Applies to: HDRP; all. Unity 6.7: built in.
- Verify: Rendering Debugger or GPU profiler per pass.
- Evidence: E1.
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Documentation~/Post-Processing-Bloom.md` lines 42-46, 57; `Post-Processing-Chromatic-Aberration.md` lines 20-24; `Post-Processing-Depth-of-Field.md` lines 31, 40; `Post-Processing-Motion-Blur.md` lines 84-88; `custom-post-processing-scripts.md` line 74
- Overlaps: post-processing.md HDRP motion blur bullet: agrees. Bloom resolution, prefiltering taps, CA ordering, DoF sample counts and the second TAA pass are new. URP Bloom High Quality Filtering is also bicubic (UDC-F26).

### UDC-F30: HDRP custom post-process: IsActive gate, Setup/Cleanup material, pooled targets forbid blending
- Topics: cpu, architecture, unity-compat
- Claim: HDRP calls `IsActive()` before `Render`; false means the effect is not processed. Unity calls it good practice to check every configuration where the effect breaks or does nothing (sample: material found and intensity above 0). The sample creates its material in `Setup` (`new Material(Shader.Find(...))`) and releases it in `Cleanup` with `CoreUtils.Destroy`; the shader must be referenced by a scene, a Resources folder or Always Included Shaders or the effect fails in builds. Targets come from a pool, so the destination content is unknown: no transparency or blend modes. Injection points: AfterOpaqueAndSky, BeforeTAA, BeforePostProcess, AfterPostProcessBlurs, AfterPostProcess; TAA runs between BeforeTAA and BeforePostProcess.
- Mechanism: same gate idea as URP's template (UDC-F04), but with pipeline-owned scheduling.
- Conditions: `Shader.Find` belongs in `Setup`, never per frame.
- Applies to: HDRP; all. Unity 6.7: built in.
- Verify: effect at intensity 0 absent from the Frame Debugger.
- Evidence: E1.
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Documentation~/custom-post-processing-scripts.md` lines 31-53, 64-80, 178-186
- Overlaps: none: new.

### UDC-F31: Built-in pipeline post-processing in 6.7 is the PPv2 package on a deprecated pipeline
- Topics: unity-compat
- Claim: The Built-in Render Pipeline is deprecated, to become obsolete later, and supported through the full Unity 6.7 LTS lifecycle. It has no post-processing by default; post needs the Post Processing Version 2 package (`com.unity.postprocessing`). Post Processing Stack v1 is deprecated. URP is not compatible with PPv2; HDRP and URP ship their own. PPv2 lacks Panini Projection, Shadows Midtones Highlights and Split Toning; it has Auto Exposure and Deferred Fog, which URP lacks.
- Mechanism: n/a.
- Conditions: new post-processing knowledge should target URP and HDRP; Built-in only for maintenance.
- Applies to: Built-in. Unity 6.7: package (PPv2).
- Verify: n/a.
- Evidence: E1.
- Sources: manual/post-processing-and-full-screen-effects/overview; manual/post-processing-and-full-screen-effects/effect-availability-reference
- Overlaps: render-bottleneck-causes.md (Built-in deprecated, supported through 6.7 LTS): agrees.

## Rejected
- Effect availability table, URP anti-aliasing column ("FXAA/SMAA"): stale; the URP camera reference and anti-aliasing page list TAA, and STP exists.
- Motion Blur page "URP only blurs camera motions": contradicted by the same page's Camera and Objects mode.
- Depth input attachment page as a source for "avoids Copy Depth": that page does not say so; the Render Graph optimize page does (UDC-F10).
- Effect list, Color Lookup, Film Grain, Panini, Lens Distortion, Chromatic Aberration and Color Adjustments pages as cost sources: they state no cost (CA intensity 0 disables, nothing more).

## Open questions
- Full Screen Pass with Fetch Color Buffer on: does the "Copy Color Full Screen" blit merge with anything, and is a cheaper path (swap like the template) planned? URR to confirm in RecordRenderGraph context.
- Template bug candidate: `NewPostProcessRendererFeature.cs.txt` `Dispose` calls `m_FullScreenPass.Dispose()` without a null check, while `Create()` leaves `m_FullScreenPass` null when no material is assigned (lines 36-37, 68-72): likely NullReferenceException on dispose. Needs a probe before a bug draft.
- Store Actions (URP Asset) under Render Graph: does the setting still apply, or does the graph compute store actions? The manual text reads like the Compatibility Mode behaviour.
- On-tile post-processing lists tonemapping, yet Tile-Only Mode forbids HDR and the Tonemapping page requires HDR on the URP Asset. What does on-tile tonemapping operate on (LDR input, or HDR kept on tile)? URR to check OnTilePostProcess source.
- 2D Renderer and camera stacks: manual/cameras/urp/advanced says Overlay cameras do nothing with the 2D Renderer; camera-stacking-concepts only forbids mixing 2D and 3D renderers. Which is current in 17.7?
- With a temporal upscaler, do Bloom, Motion Blur and the uber pass run at display resolution (UDC-F15)? URR to confirm from the post pass order and target sizes.
- Is Bloom (and its passes) skipped entirely at Intensity 0, and Chromatic Aberration's uber branch removed by keyword at 0? URR/URS.
- Lens Flare (SRP) occlusion: the manual says the CPU takes the random samples; core 17.7 may sample depth on the GPU. CPU domain to confirm.

## Discovered sources
- Analyze a render graph and View the render graph for a built project: manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/view (how to read merges on a device; PRF domain)
- HDRP execution order: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Documentation~/rendering-execution-order.md` (where each HDRP post pass and injection point sits)
- HDRP custom post-processing with dynamic resolution and DLSS: `.../Documentation~/custom-post-processing-dynamic-resolution-dlss.md` (resolution of custom passes around the upscaler)
- Unity videos linked from the URP profiling landing page: "Graphics rendering: Getting the best performance with Unity 6" (https://www.youtube.com/watch?v=Oc6T4hh5gaI) and "Performance tips and tricks from a Unity consultant" (https://www.youtube.com/watch?v=CmD8MVGkDxQ) (not watched; may hold measured post-processing examples)
- URP 2D Renderer post-processing page: not found at manual/render-pipelines/universal-render-pipeline/2d/post-processing-2d (404); the 2D notes found are in HDR output (post off for SDR cameras), upscaling requirements (no temporal upscalers) and camera render order. A 2D-specific page is still a gap.
