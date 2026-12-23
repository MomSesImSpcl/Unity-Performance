# URR: URP 17.7 runtime C# for post-processing

## Sources reviewed
- URP 17.7.0 runtime C# (post passes, renderer, frame setup): <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs, Runtime/Passes/PostProcess/*.cs, Runtime/Passes/ColorGradingLutPass.cs, CopyColorPass.cs, CopyDepthPass.cs, FinalBlitPass.cs, MotionVectorRenderPass.cs, ExposurePass.cs, DrawScreenSpaceUIPass.cs, Runtime/UniversalRenderer.cs, Runtime/UniversalRendererRenderGraph.cs, Runtime/UniversalRenderPipeline.cs, Runtime/UniversalRenderPipelineCore.cs, Runtime/FrameData/UniversalCameraData.cs, Runtime/PostProcessUtils.cs, Runtime/TemporalAA.cs, Runtime/History/TaaHistory.cs, Runtime/RendererFeatures/FullScreenPassRendererFeature.cs, Runtime/RendererFeatures/OnTilePostProcessFeature.cs, OnTilePostProcessPass.cs, Runtime/Overrides/*.cs, Runtime/Data/UniversalRenderPipelineAsset.cs (retrieved 2026-12-22; revision com.unity.render-pipelines.universal 17.7.0 sha1 247aa70, from Editor 6000.7.1f1; licence Unity Companion License; status done)
- Core 17.7.0 shared classes: <Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STP.cs, Runtime/STP/STPIUpscaler.cs, Runtime/RenderGraph/RenderGraphUtilsBlit.cs, Runtime/RenderGraph/Compiler/NativePassCompiler.cs, Runtime/Volume/VolumeComponent.cs, Runtime/Utilities/TextureCurve.cs (retrieved 2026-12-22; revision com.unity.render-pipelines.core 17.7.0 sha1 a871c69; licence Unity Companion License; status partial: only the parts post-processing touches)

Byte figures below use MB = 10^6 bytes, R11G11B10 = 4 B/px, RGBA16F = 8 B/px. Sizes follow directly from the source's allocation code; pixel-write and byte totals are theory computed from that code, not measurements.

## Findings

### URR-F01: URP 17.7 post order and which effects own a pass
- Topics: architecture, uber, render-graph
- Claim: `PostProcess.RenderPostProcessing` records, in order: optional upscaler color copy, StopNaN, SMAA, DoF Gaussian, DoF Bokeh, temporal upscaler (STP, DLSS, FSR2-4, MetalFX Temporal), TAA, Motion Blur, Panini, Bloom, Screen Space Lens Flare, Data-Driven Lens Flare, UberPost. `RenderFinalPostProcessing` then records ScalingSetup (FXAA or FSR1 prep), the spatial upscaler or FSR1 EASU, and FinalPost. Own passes: every name above. Inside UberPost: LUT grading (internal and user LUT), LDR tonemapping, Bloom composite and lens dirt, Lens Distortion, Chromatic Aberration, Vignette, Film Grain and dithering (only when no FinalPost), sRGB or HDR output encoding, linear or point upscale. Inside FinalPost: FXAA, TAA or FSR RCAS sharpening, film grain, dithering, point upscale, HDR encode.
- Mechanism: each pass reads `resourceData.cameraColor` and replaces it with its output; UberPost is the only pass that always runs.
- Conditions: the cheap "integrated" effects cost one shader path in UberPost; every effect in its own pass adds at least one full-screen read plus write.
- Applies to: URP; all GPUs; all APIs.
- Unity 6.7: built in.
- Implementation: none; for budgeting count passes, not effects.
- Verify: Render Graph Viewer or Frame Debugger pass list ("Blit Bloom Mipmaps", "UberPost", "Final Post Processing").
- Evidence: E4 (recording order in source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:133-240, :243-360; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UberPostProcessPass.cs:237-321; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/FinalPostProcessPass.cs:136-220
- Overlaps: knowledge/rendering-engine/post-processing.md (lists cheap effects; agrees, adds pass structure).

### URR-F02: Post-processing on with no active override still costs a LUT pass, an UberPost pass and an intermediate texture
- Topics: architecture, uber, cpu, bandwidth
- Claim: when the camera and renderer have post-processing on, URP records the color grading LUT pass every frame with culling disabled, and records UberPost with no IsActive gate. Post on also forces the intermediate color texture, so the frame renders into `_CameraTargetAttachment` and UberPost (or a final blit) copies to the backbuffer.
- Mechanism: `OnBeforeRendering` records the LUT pass whenever `cameraData.postProcessEnabled && postProcessEnabled`; the LUT pass calls `AllowPassCulling(false)`; UberPost always reads the internal LUT; `RequiresIntermediateColorTexture` returns true when `applyPostProcessing`.
- Conditions: a camera that shows no effect (UI camera, minimap, render-to-texture probe camera) pays a full-screen UberPost read and write plus the LUT bake. Turning the effect volume off does not remove this; only the camera's Post Processing toggle (or the renderer's) does.
- Applies to: URP Universal Renderer; all GPUs; all APIs.
- Unity 6.7: built in (Camera > Rendering > Post Processing; Universal Renderer > Post-processing).
- Implementation: `cameraData.renderPostProcessing = false` on cameras that need no grading.
- Verify: Render Graph Viewer shows "Blit Color LUT" and "UberPost" with an empty Volume; they vanish with the camera toggle off.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:1092-1096, :889; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ColorGradingLutPass.cs:308; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UberPostProcessPass.cs:100-103, :205; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderer.cs:921, :926
- Overlaps: knowledge/rendering-engine/post-processing.md ("use as few effects as possible"); not stated there; new.

### URR-F03: IsActive conditions per override, and what an inactive override still costs
- Topics: architecture, cpu, unity-compat
- Claim: own-pass effects skip when inactive: Bloom intensity > 0; Motion Blur intensity > 0 (also Play mode only, not Scene view); Panini distance > 0 (not Scene view); DoF mode not Off and shader level >= 3.5, Gaussian additionally needs more than one render target (MRT), not Scene view; Screen Space Lens Flare intensity > 0 and URP Asset support on. UberPost toggles keywords by Lens Distortion (|intensity| > 0 and a multiplier > 0, not Scene view), Chromatic Aberration (> 0), Film Grain (> 0 and texture valid), Bloom (texture valid). Vignette has no keyword and always uploads its parameters. Grading overrides (White Balance, Color Adjustments, Channel Mixer, Lift Gamma Gain, Shadows Midtones Highlights, Split Toning, Color Curves, Tonemapping in HDR mode) are baked into the LUT every frame whether active or not; Color Curves `IsActive()` is always true.
- Mechanism: per-pass early returns in `RecordRenderGraph`; the LUT builder reads all eight grading components unconditionally.
- Conditions: an inactive own-pass override costs only CPU (a `GetComponent` lookup). An inactive grading override costs nothing extra beyond the always-present LUT pass. An override left at a tiny non-zero intensity (for example a fade that ends at 0.001) keeps the full pass running.
- Applies to: URP; all GPUs; all APIs.
- Unity 6.7: built in.
- Implementation: drive fades to exactly 0; for Lens Distortion also any multiplier at 0 stops it.
- Verify: Frame Debugger: the pass disappears at intensity 0; UberPost keyword list in Frame Debugger shader keywords.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Overrides/Bloom.cs:245; MotionBlur.cs:172; PaniniProjection.cs:114; DepthOfField.cs:221-227; LensDistortion.cs:142-146; ChromaticAberration.cs:105; FilmGrain.cs:196; ColorCurves.cs:168; Vignette.cs:145; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/MotionBlurPostProcessPass.cs:42-51; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UberPostProcessPass.cs:258-273, :494; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ColorGradingLutPass.cs:117-210
- Overlaps: knowledge/authoring/post-processing-grading.md; agrees, adds exact gates.

### URR-F04: Screen Space Lens Flare runs the full Bloom pyramid even with Bloom intensity 0
- Topics: bloom-blur, architecture
- Claim: when Bloom is inactive but Screen Space Lens Flare is active, URP runs the Bloom pass "as a dependency" and composites it in UberPost at the flare intensity. The flare pass then renders streaks from a bloom mip into the bloom result in its own unsafe pass with up to three extra textures at bloom-mip size divided by the flare Resolution setting.
- Mechanism: `bloomRequiredByFlares = !bloom.IsActive() && LensFlareScreenSpacePostProcessPass.IsActive(...)`; `m_BloomPass.Setup(bloomRequiredByFlares)` bypasses the Bloom IsActive return.
- Conditions: turning Bloom off does not save its cost while screen space flares stay on. Hurts on bandwidth-bound mobile; a deliberate choice when flares are wanted.
- Applies to: URP; all GPUs; all APIs.
- Unity 6.7: built in (URP Asset > Post-processing > Screen Space Lens Flare support; Volume override).
- Implementation: disable Screen Space Lens Flare support in the URP Asset on tiers that drop Bloom.
- Verify: Render Graph Viewer shows "Blit Bloom Mipmaps" with Bloom intensity 0.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:177-208; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/BloomPostProcessPass.cs:73-77; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/LensFlareScreenSpacePostProcessPass.cs:57-95, :168-175
- Overlaps: none found; new.

### URR-F05: Which post effects force the camera depth texture
- Topics: architecture, bandwidth, screen-space
- Claim: `postProcessingRequiresDepthTexture` is true when the camera has post on and any of: TAA enabled on a Base camera, DoF active (Gaussian or Bokeh), Motion Blur active (either mode), or a Data-Driven Lens Flare is registered in the scene while the URP Asset supports it and the occlusion render target is compatible. The renderer then needs the depth texture by BeforeRenderingPostProcessing, which it satisfies with a Copy Depth after opaques or transparents (no prepass) unless depth copy is unsupported.
- Mechanism: `CheckPostProcessForDepth` feeds `AddRequirementsOfInternalFeatures`, which sets the earliest depth read to BeforeRenderingPostProcessing; `RequirePrepassForTextures` only forces a prepass for reads before AfterRenderingOpaques, normals, or `!CanCopyDepth`.
- Conditions: on tile GPUs the Copy Depth stores the depth attachment and breaks pass merging; the cost is paid even if the effect is weak. `CanCopyDepth` fails with MSAA on GLES3 or without multisampled texture support, which turns the copy into a full depth prepass.
- Applies to: URP; all GPUs; GLES3 MSAA case specific.
- Unity 6.7: built in.
- Implementation: keep DoF and Motion Blur off on tiers without the depth budget; disable Data Driven Lens Flare support in the URP Asset when no flares are used (it defaults to on).
- Verify: Render Graph Viewer shows "Copy Depth" with Depth Texture off in the URP Asset.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:1690-1717, :2151; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderer.cs:786-845, :948-962; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:1865-1877, :1209-1258; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Data/UniversalRenderPipelineAsset.cs:620
- Overlaps: knowledge/rendering-engine/urp-settings.md (Depth Texture Mode After Transparents; agrees); new for the effect list.

### URR-F06: Motion vector pass triggers and cost
- Topics: temporal, motion-blur, bandwidth
- Claim: the motion vector pass runs when TAA is enabled (which includes STP and temporal upscalers, since they force TAA), Motion Blur mode Camera And Objects is active, or a pass requests `ScriptableRenderPassInput.Motion` (for example Full Screen Pass Requirements Motion). Motion vectors imply the depth texture. The pass draws a full-screen camera-motion triangle plus the opaque renderers with a MotionVectors pass into an R16G16_SFloat target with its own depth attachment. Motion Blur Camera Only does not add the pass; it only sets `camera.depthTextureMode` so the engine tracks previous matrices.
- Mechanism: `AddRequirementsOfInternalFeatures` and `MotionVectorRenderPass`; texture created at camera size without MSAA.
- Conditions: at 1080p the color target alone is 8.3 MB, plus a full-res depth target and re-drawn moving objects. Camera Only motion blur avoids this but blurs only camera motion.
- Applies to: URP; all GPUs; APIs with motion vector support.
- Unity 6.7: built in.
- Implementation: choose Camera Only motion blur when object motion blur is not essential.
- Verify: Render Graph Viewer "Motion Vectors" pass; Frame Debugger draw count inside it.
- Evidence: E4 (source); size is theory from the format.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderer.cs:807-845; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/MotionVectorRenderPass.cs:12, :34-55, :150-182; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:2120-2131, :1270-1276
- Overlaps: knowledge/rendering-engine/post-processing.md (Camera Only cheaper; agrees, adds mechanism).

### URR-F07: Depth prepass versus Copy Depth versus depth-normals prepass
- Topics: architecture, bandwidth
- Claim: a normals request always produces a depth-normals prepass (forward passes cannot write normals). A depth request produces a prepass only if the earliest consumer runs before AfterRenderingOpaques, depth copy is unsupported, or a debug mode needs it; otherwise URP copies depth after the prepass, G-buffer, opaques, skybox or transparents, chosen from the earliest consumer's event. With depth priming the prepass draws into the camera depth and a copy follows.
- Mechanism: `RequirePrepassForTextures`, `CalculateDepthCopySchedule`, `IsDepthPrimingEnabledRenderGraph` (priming off by default on Android, iOS, tvOS, embedded Linux; off with MSAA, deferred, WebGL on GL).
- Conditions: a renderer feature at BeforeRenderingOpaques that asks for depth turns a cheap copy into a full geometry prepass; asking for normals at any event costs a full prepass. Post effects (BeforeRenderingPostProcessing) only ever need the copy.
- Applies to: URP Universal Renderer; all GPUs.
- Unity 6.7: built in.
- Implementation: inject custom depth readers at AfterRenderingOpaques or later; request Normal only when the shader samples normals.
- Verify: Render Graph Viewer: "DepthNormals Prepass" or "Depth Prepass" versus "Copy Depth".
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:1865-1929, :1209-1258, :1291-1300
- Overlaps: knowledge/rendering-engine/urp-settings.md (agrees); knowledge/rendering-engine/render-graph-principles.md.

### URR-F08: Copy Color is always the opaque texture at AfterRenderingSkybox
- Topics: architecture, bandwidth
- Claim: Copy Color runs when the camera's Opaque Texture is on or any active pass calls `ConfigureInput(ScriptableRenderPassInput.Color)`. It always runs at AfterRenderingSkybox, so it holds opaques and sky only, never transparents or post-processed color, whatever event the requesting pass uses. Its size follows Opaque Downsampling (None, 2x Bilinear, 4x Box, 4x Bilinear). Overlay cameras never get it.
- Mechanism: `renderPassInputs.requiresColorTexture` gates `m_CopyColorPass.Render` between skybox and transparents; `requiresOpaqueTexture` is forced false for Overlay cameras.
- Conditions: a full-screen effect at AfterRenderingPostProcessing that requests Color pays this copy and receives the wrong image; it should read the current color instead (Full Screen Pass Fetch Color Buffer, or `resourceData.cameraColor`).
- Applies to: URP; all GPUs.
- Unity 6.7: built in.
- Implementation: request Color only for refraction-style shaders that need the opaque scene.
- Verify: Render Graph Viewer "Copy Color" pass and its producer event.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:1556-1564; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderer.cs:429, :805; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:2161-2167; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/CopyColorPass.cs:52-84
- Overlaps: knowledge/rendering-engine/render-graph-principles.md ("reuse URP's Copy Color"); partial disagreement in spirit: reuse is right only when opaque-only color is wanted.

### URR-F09: When URP renders through an intermediate color texture
- Topics: architecture, bandwidth, render-graph
- Claim: the Base camera uses intermediate attachments if any of: a stacked Base camera (not last), deferred lighting (not Tile-Only), post-processing on, Opaque Texture or any Color request, MSAA on where an explicit resolve is needed (always in the Editor; on devices without MSAA auto-resolve or MSAA backbuffer), non-default viewport rect, raw color history requested, render scale active, ScalableBufferManager scaling, HDR on, non-2D backbuffer dimension, capture actions, manual sRGB conversion, depth texture via copy, raw depth history, UI Toolkit backdrop composition, any pass with `requiresIntermediateTexture`, or Intermediate Texture Always with any active renderer feature. Offscreen (RenderTexture) cameras skip the HDR, capture and sRGB conditions.
- Mechanism: `RequiresIntermediateAttachments` and `RequiresIntermediateColorTexture`; without them the frame draws straight to the backbuffer.
- Conditions: on tile GPUs the intermediate costs a store plus a final copy; Intermediate Texture Always forces it for a feature that never samples color. Auto only adds it when a pass asks.
- Applies to: URP Universal Renderer; all GPUs.
- Unity 6.7: built in (Universal Renderer > Intermediate Texture Auto | Always).
- Implementation: keep Auto; set `requiresIntermediateTexture` only on passes that sample the active color.
- Verify: Render Graph Viewer resource list shows `_CameraTargetAttachment` and a "Final Blit" pass.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:372-383, :931-937; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderer.cs:613-639, :866-928; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ScriptableRenderPass.cs:221-223
- Overlaps: knowledge/rendering-engine/urp-settings-checklist.md (Intermediate Texture Auto; agrees).

### URR-F10: When UberPost writes straight to the backbuffer and when a Final Blit is added
- Topics: architecture, bandwidth
- Claim: UberPost targets the backbuffer only if the camera is last in the stack, no FinalPost pass is needed, no pass is queued between AfterRenderingPostProcessing and AfterRendering, there are no capture actions, and UI Toolkit backdrop composition is off. Otherwise UberPost writes a new `_CameraColorAfterPostProcessing` texture (same format as camera color, HDR format even though values are graded) and a Final Blit (or FinalPost) copies to the backbuffer.
- Mechanism: `isTargetBackbuffer` test in `OnAfterRendering`; the Final Blit runs whenever the active target is not yet the backbuffer.
- Conditions: one renderer feature at AfterRenderingPostProcessing adds one full-screen copy and one extra full-screen intermediate even if the feature does little. Placing it at BeforeRenderingPostProcessing keeps UberPost writing to the backbuffer, but the effect then runs before grading.
- Applies to: URP; all GPUs.
- Unity 6.7: built in.
- Implementation: prefer BeforeRenderingPostProcessing for effects that tolerate pre-grading input; merge several after-post effects into one pass.
- Verify: Render Graph Viewer: "UberPost" writing `_CameraColorAfterPostProcessing` followed by "Final Blit".
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:1676, :1705-1728, :1747-1769; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UberPostProcessPass.cs:124-173
- Overlaps: knowledge/rendering-engine/render-graph-principles.md (fewer passes; agrees, adds the backbuffer rule).

### URR-F11: What adds the FinalPost pass, and which upscalers cost no extra pass
- Topics: antialiasing, upscaling, architecture
- Claim: FinalPost runs on the last camera when post is on and any of: FXAA, Upscaling with FSR1 or a non-embedded spatial upscaler (MetalFX Spatial), or TAA with Contrast Adaptive Sharpening > 0 and an upscaler that does not sharpen. With scaling active, FXAA or FSR1 also adds a ScalingSetup pass first. Auto, Bilinear and Point upscalers are embedded: UberPost upsamples directly (point via keyword) with no extra pass. Film grain and dithering move from UberPost to FinalPost when FinalPost runs.
- Mechanism: `applyFinalPostProcessing` and `requiresFinalPostUpscale`; FXAA needs to be the last shader so it runs in FinalPost.
- Conditions: FXAA without scaling costs one extra full-screen pass (UberPost to intermediate, then FinalPost to backbuffer) instead of UberPost to backbuffer; with scaling, two. TAA sharpening likewise adds FinalPost.
- Applies to: URP; all GPUs.
- Unity 6.7: built in.
- Implementation: budget FXAA as a pass, not a free toggle; keep TAA sharpening at 0 when the extra pass matters.
- Verify: Render Graph Viewer "Final Post Processing" and "Scaling Setup".
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:1657-1672; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:226-238, :265-358; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:47-88
- Overlaps: knowledge/rendering-engine/urp-settings.md (FXAA recommended for mobile; agrees but the pass cost is not stated there).

### URR-F12: FSR1 and other sharpening upscalers run their passes even at Render Scale 1
- Topics: upscaling, architecture
- Claim: with Scaling Mode Upscaling, a game camera whose active upscaler is temporal or supports sharpening (STP, FSR1, FSR 2-4) gets `ImageScalingMode.Upscaling` even at Render Scale 1. For FSR1 this adds ScalingSetup (render resolution, UNORM), EASU (output resolution) and FinalPost with RCAS, three full-screen passes with no resolution saving. Render Scale within 0.05 of 1 is treated as exactly 1; Scene, Preview and Reflection cameras ignore Render Scale.
- Mechanism: `imageScalingMode` set from `upscalerSupportsTemporalAntiAliasing || upscalerSupportsSharpening`; FSR1Upscaler reports `supportsSharpening => true`.
- Conditions: helps image sharpness at native resolution; wasteful on a tier that meant "no upscaling". Auto, Bilinear, Point and MetalFX Spatial do not trigger this.
- Applies to: URP; FSR1 on devices passing `FSRUtils.IsSupported()`.
- Unity 6.7: built in (URP Asset > Quality > Scaling Mode, Upscaler Priority).
- Implementation: on native-resolution tiers set Scaling Mode None or put Auto first.
- Verify: Render Graph Viewer at Render Scale 1 shows "Scaling Setup", FSR EASU and "Final Post Processing".
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:2031-2068, :72-82, :504-505; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:285-340
- Overlaps: knowledge/rendering-engine/urp-upscaling.md (states this for STP; agrees, extends to FSR1 and FSR 2-4).

### URR-F13: FSR1 pass chain and formats
- Topics: upscaling, formats, bandwidth
- Claim: FSR1 in URP is ScalingSetup (render resolution, A2B10G10R10_UNorm if supported else R8G8B8A8_UNorm, gamma-2 encoded, applies FXAA if on), then EASU as a raster pass to output resolution in the camera color format, then FinalPost with RCAS writing the backbuffer. HDR output keeps the HDR format for the setup target.
- Mechanism: `ScalingSetupPostProcessPass` swaps to `MakeUnormRenderTextureGraphicsFormat` because values are already tonemapped; `Fsr1UpscalePostProcessPass` uses the upscaled descriptor.
- Conditions: the output-resolution EASU target is HDR-format (R11G11B10 or RGBA16F) although its content is LDR; at 4K output that is 33 MB (4 B/px) of transient memory.
- Applies to: URP; FSR1-capable devices.
- Unity 6.7: built in.
- Implementation: none in URP; a custom pipeline could write EASU output to UNORM.
- Verify: Frame Debugger target formats of the FSR passes.
- Evidence: E4 (source); size is theory.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/ScalingSetupPostProcessPass.cs:58-114; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipelineCore.cs:1519-1527; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/Fsr1UpscalePostProcessPass.cs:58-87; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:306-339
- Overlaps: knowledge/rendering-engine/urp-upscaling.md (agrees; adds formats).

### URR-F14: The camera color format and why every post intermediate inherits it
- Topics: formats, bandwidth, render-graph
- Claim: with HDR on, the camera color is B10G11R11_UFloatPack32 (4 B/px) unless HDR Precision is 64 Bits or an alpha channel is needed (`Graphics.preserveFramebufferAlpha` or a transparent window), then R16G16B16A16_SFloat (8 B/px). HDR off uses the platform LDR default. A camera with a target RenderTexture uses that texture's format for the intermediate, ignoring HDR settings. StopNaN, SMAA output, DoF output and Gaussian ping-pong, Motion Blur, Panini, Bloom mips, TAA history and UberPost's non-backbuffer output all copy this format.
- Mechanism: `MakeRenderTextureGraphicsFormat`; `CreateRenderTextureDescriptor` uses `backbufferColor.format`; `PostProcessUtils.CreateCompatibleTexture` copies the source descriptor and only clears MSAA and mips.
- Conditions: 64-bit precision or alpha output doubles bytes in every post pass and every Bloom mip; keep it for banding-sensitive or composited output only.
- Applies to: URP; all GPUs.
- Unity 6.7: built in (URP Asset > Quality > HDR Precision 32 Bits | 64 Bits).
- Implementation: keep 32 Bits; avoid preserveFramebufferAlpha unless compositing.
- Verify: Frame Debugger or Render Graph Viewer resource formats.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipelineCore.cs:1499-1514, :1531-1571, :1610-1649; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:1933-1950; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcessUtils.cs:24-111; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/BloomPostProcessPass.cs:462
- Overlaps: knowledge/shaders (format topics on origin/shader-gpu-knowledge, not re-read); new for URP specifics.

### URR-F15: Alpha output adds keywords to every pass and an alpha history for temporal upscalers
- Topics: formats, temporal, upscaling
- Claim: `isAlphaOutputEnabled` is true only if the target format has alpha and post is off or the URP Asset's Alpha Processing (Allow Post Process Alpha Output) is on. Then Bloom, DoF, TAA, Motion Blur, UberPost and FinalPost enable `_ENABLE_ALPHA_OUTPUT`, and a temporal upscaler without native alpha (STP and others) runs an alpha upscale step with its own `AlphaUpscaleHistory`.
- Mechanism: flag computed at camera setup; alpha implies the RGBA16F path from URR-F14.
- Conditions: needed only for composited output (AR passthrough, video overlay). Otherwise it costs format width, keyword variants and extra passes.
- Applies to: URP; all GPUs.
- Unity 6.7: built in (URP Asset > Post-processing > Alpha Processing).
- Implementation: leave Alpha Processing off unless the alpha channel is consumed.
- Verify: Frame Debugger keywords; Render Graph Viewer alpha upscale passes.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:1947-1950, :2169-2172, :2531-2537; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/StpPostProcessPass.cs:82-89; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs:255-261
- Overlaps: knowledge/rendering-engine/urp-upscaling.md (Alpha Processing costs every frame; agrees).

### URR-F16: Bloom resolution, mip count and texture sizes
- Topics: bloom-blur, downsampling, bandwidth, formats
- Claim: Bloom starts at source >> 1 (Downscale Half, default) or >> 2 (Quarter). Mip count = clamp(floor(log2(max(w, h)) - 1), 1, Max Iterations); Max Iterations defaults to 6 (range 2-8). Each further mip halves width and height. Gaussian and Dual allocate a down and an up texture per mip; Kawase allocates two textures at the first mip size only. Format = camera color format (URR-F14). Theory from the formula, 6 mips: 1080p Half 960x540 to 30x16, 690,900 px per chain, Gaussian or Dual 5.5 MB (R11G11B10) or 11.1 MB (RGBA16F), Kawase 4.1 or 8.3 MB; 1080p Quarter 480x270 to 15x8, 1.4 or 2.8 MB; 4K Half 1920x1080 to 60x33, 22.1 or 44.2 MB (Kawase 16.6 or 33.2 MB); 4K Quarter equals 1080p Half.
- Mechanism: `CalcBloomResolution`, `CalcBloomMipCount`, `BloomMipPyramid.Update`.
- Conditions: at 1080p the log2 term is 8 or more, so Max Iterations always decides the count; lowering it removes the smallest (cheapest) mips and shortens the blur radius more than it cuts bytes. Quarter cuts memory about 4x and also widens the blur.
- Applies to: URP; all GPUs.
- Unity 6.7: built in (Bloom > Downscale, Max Iterations, advanced properties).
- Implementation: Quarter on high-DPI mobile and 4K.
- Verify: Render Graph Viewer resource list `_BloomMipDown*` and `_BloomMipUp*`.
- Evidence: E4 (formula and allocation); byte totals are theory.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/BloomPostProcessPass.cs:165-197, :455-483; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Overrides/Bloom.cs:220, :226
- Overlaps: knowledge/rendering-engine/post-processing.md (Downscale Quarter and lower Max Iterations cut cost; agrees, adds sizes).

### URR-F17: Bloom blit counts per filter, and why Kawase is not always cheaper
- Topics: bloom-blur, filtering, render-graph
- Claim: all three filters run inside one Render Graph unsafe pass. With n mips: Gaussian = prefilter + 2(n-1) separable blur blits (horizontal pass also downsamples 2x) + (n-1) upsample blits; Dual = prefilter + (n-1) downsample + (n-1) upsample; Kawase = prefilter + n blur blits, all at the first-mip resolution, ping-ponging two textures with a per-iteration offset. Theory at 1080p Half, n = 6: 16, 11 and 7 blits; pixels written about 1.55 M, 1.38 M and 3.63 M.
- Mechanism: `BloomGaussian`, `BloomDual`, `BloomKawase` command sequences; Kawase never shrinks the target.
- Conditions: Kawase saves memory and render target switches but writes about 2.3x the pixels of Gaussian at default iterations; it wins with few iterations or Quarter downscale, loses with many. Dual writes the fewest pixels. Per-pixel sample counts live in the shader (URS domain).
- Applies to: URP; all GPUs.
- Unity 6.7: built in (Bloom > Filter Gaussian | Dual | Kawase).
- Implementation: pair Kawase with Max Iterations 2-4.
- Verify: GPU time of "Blit Bloom Mipmaps", "(Dual)" or "(Kawase)" markers in the Profiler GPU module or a GPU capture.
- Evidence: E4 (pass structure); pixel counts are theory.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/BloomPostProcessPass.cs:199-402
- Overlaps: knowledge/rendering-engine/post-processing.md (Dual faster on mobile, Kawase least memory and fastest at low resolution; agrees and explains when).

### URR-F18: Bloom prefilter, High Quality Filtering and lens dirt
- Topics: bloom-blur, uber, filtering
- Claim: the prefilter blit reads the full source once and writes the first mip with threshold (gamma-space value converted to linear), a fixed soft knee of half the threshold, and Clamp. High Quality Filtering sets `_BLOOM_HQ` on all bloom materials (bicubic upsample) and selects the HQ bloom variant in UberPost, so it costs in both the upsample chain and the full-resolution UberPost read. Lens dirt adds a dirt texture sample in UberPost only when a dirt texture is set and intensity > 0. Bloom caches its parameters and only rewrites properties and keywords on change.
- Mechanism: `MaterialParams` cache; `BloomParams.Apply` picks one of BloomLQ, BloomLQDirt, BloomHQ, BloomHQDirt.
- Conditions: HQ removes blocky upsampling at low mip counts; on mobile the full-resolution bicubic tap in UberPost is the larger cost.
- Applies to: URP; all GPUs.
- Unity 6.7: built in (Bloom > High Quality Filtering, Lens Dirt).
- Implementation: HQ off on mobile tiers; no dirt texture unless used.
- Verify: Frame Debugger UberPost keywords; GPU time of UberPost with HQ toggled.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/BloomPostProcessPass.cs:98-146, :229-234; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UberPostProcessPass.cs:424-474
- Overlaps: knowledge/rendering-engine/post-processing.md (disable HQ filtering; agrees, adds the UberPost half of the cost).

### URR-F19: Gaussian Depth of Field passes, resolutions and formats
- Topics: dof, downsampling, formats
- Claim: one unsafe pass with five blits: full-resolution CoC (R16_UNorm, else R16_SFloat, else R8_UNorm), a half-resolution MRT downscale-prefilter writing half CoC and half color, horizontal and vertical blurs at half resolution (color in camera format), and a full-resolution composite into a new camera-format texture. Only the far field blurs (Start to End). Max radius = Max Radius x (half height / 1080), capped at 2. The mode is inactive where the GPU has a single render target (no MRT).
- Mechanism: `DepthOfFieldGaussianPostProcessPass`; `DepthOfField.IsActive` checks `supportedRenderTargetCount > 1`.
- Conditions: theory at 1080p with R11G11B10: full CoC 4.1 MB, half CoC 1.0 MB, ping and pong 4.1 MB, output 8.3 MB; plus the depth texture requirement (URR-F05). High Quality Sampling switches a keyword on both materials.
- Applies to: URP; GPUs with MRT and shader level 3.5.
- Unity 6.7: built in (Depth of Field > Gaussian).
- Implementation: Gaussian on low tiers; keep High Quality Sampling off there.
- Verify: Render Graph Viewer "Gaussian Depth Of Field" and its five scopes in a GPU capture.
- Evidence: E4 (source); sizes are theory.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/DepthOfFieldGaussianPostProcessPass.cs:31-36, :66-217; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Overrides/DepthOfField.cs:221-227
- Overlaps: knowledge/rendering-engine/post-processing.md (Gaussian faster than Bokeh; agrees).

### URR-F20: Bokeh Depth of Field passes, fixed pixel radius and formats
- Topics: dof, formats, downsampling
- Claim: one unsafe pass with five blits: full-resolution CoC (R8_UNorm), half-resolution prefilter into R16G16B16A16_SFloat (always 8 B/px, regardless of camera format), a 42-sample bokeh blur at half resolution, a half-resolution post-filter, and a full-resolution composite. Max blur radius = min(0.05, 14 / source height) of the height, which is 14 source pixels for heights above 280.
- Mechanism: `GetMaxBokehRadiusInPixels`, kernel of 3 rings x 7, 14, 21 points built on the CPU.
- Conditions: per-pixel blur cost is fixed, so GPU time scales with pixel count; at 4K the bokeh covers half the screen fraction it covers at 1080p. Rendering DoF at a lower render scale enlarges it on screen and cuts cost. Ping-pong at 1080p is 8.3 MB (theory).
- Applies to: URP; all GPUs with shader level 3.5.
- Unity 6.7: built in (Depth of Field > Bokeh).
- Implementation: prefer Gaussian on mobile and 4K tiers.
- Verify: GPU capture of "Bokeh Depth Of Field" scopes.
- Evidence: E4 (source); sizes are theory.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/DepthOfFieldBokehProcessPass.cs:56-201, :203-258
- Overlaps: knowledge/rendering-engine/post-processing.md (agrees).

### URR-F21: SMAA costs three separate raster passes and two extra full-size targets
- Topics: antialiasing, render-graph, formats
- Claim: SMAA records edge detection (into an edge texture plus a 24-bit depth-stencil used as the edge mask), blend-weight calculation (stencil-tested), and neighborhood blending into a new camera-format texture. The edge texture is R8G8_UNorm when the vendor string contains "arm", otherwise R8G8B8A8_UNorm; the blend texture is R8G8B8A8_UNorm. Each later pass samples the previous output, so the three never merge. Quality is a keyword (Low, Medium, High).
- Mechanism: `SmaaPostProcessPass`; the edge pass also declares a read of camera depth.
- Conditions: runs before DoF and Bloom on the HDR color. On tile GPUs it costs three stores; FXAA (folded into FinalPost) is cheaper in passes, TAA costs history.
- Applies to: URP; all GPUs.
- Unity 6.7: built in (Camera > Anti-aliasing SMAA, Quality).
- Implementation: none.
- Verify: Render Graph Viewer "Blit SMAA Edge Detection", "Blend Weights", "SMAA".
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/SmaaPostProcessPass.cs:35-38, :65-175, :177-204
- Overlaps: knowledge/rendering-engine/urp-settings.md (FXAA for mobile; agrees).

### URR-F22: Stop NaN is a full extra pass
- Topics: architecture, bandwidth
- Claim: the camera's Stop NaN option (shader level >= 3.5) adds a full-resolution raster pass that copies camera color through the NaN filter before all other post effects.
- Mechanism: `StopNanPostProcessPass` creates a compatible texture and blits.
- Conditions: a debugging and safety tool for shaders that emit NaN or Inf; on shipping tiers it costs a full read and write.
- Applies to: URP; all GPUs.
- Unity 6.7: built in (Camera > Rendering > Stop NaN).
- Implementation: fix the shader that produces NaN and turn Stop NaN off.
- Verify: Render Graph Viewer "Stop NaN".
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/StopNanPostProcessPass.cs:31-60; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:1989
- Overlaps: none found; new.

### URR-F23: TAA requirements, passes and history memory
- Topics: temporal, antialiasing, bandwidth
- Claim: TAA runs only if requested, post is on, history exists, MSAA is 1, the camera is not stacked (Overlay, or a Base with a stack), Allow Dynamic Resolution is off, the renderer supports motion vectors, and XR temporal pixel synthesis is off. It records two raster passes: the resolve into a new transient texture, then "Temporal Anti-aliasing Copy History", a full-screen copy into one persistent accumulation texture (two in XR multipass). History format = camera color format at camera target size; 1080p R11G11B10 is 8.3 MB, RGBA16F 16.6 MB, 4K R11G11B10 33.2 MB (theory). Quality selects the shader pass; Very High computes 9 filter weights on the CPU each frame; R11G11B10 or 8-bit history sets `TAA_LOW_PRECISION_SOURCE`.
- Mechanism: single-buffered history requires the copy pass; it also needs motion vectors and depth (URR-F05, F06).
- Conditions: each TAA frame costs resolve, copy, motion vector pass and depth copy; the copy is skipped on re-rendered or paused frames.
- Applies to: URP; all GPUs with motion vectors.
- Unity 6.7: built in (Camera > Anti-aliasing TAA).
- Implementation: none; budget the copy and motion vectors when choosing TAA.
- Verify: Render Graph Viewer "Temporal Anti-aliasing" and "Temporal Anti-aliasing Copy History".
- Evidence: E4 (source); sizes are theory.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/FrameData/UniversalCameraData.cs:477-490; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs:264-340, :411-537; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/History/TaaHistory.cs:91-100; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/TemporalAntiAliasingPostProcessPass.cs:29-63
- Overlaps: knowledge/rendering-engine/urp-upscaling.md (temporal restrictions; agrees).

### URR-F24: TAA history reset and reallocation conditions
- Topics: temporal, cpu
- Claim: the TAA history reallocates, and the next frame uses frame influence 1 (no history), when the history descriptor hash changes: camera target size (resolution or Render Scale change), format (HDR toggle, precision) or dimension. Disabling TAA releases the history; enabling it again reallocates. Preview cameras and render requests never reset it; re-rendered or paused frames use a black motion texture. `UniversalAdditionalCameraData.resetHistory` forces a reset (two frames in XR multipass).
- Mechanism: `TaaHistory.IsDirty` compares `Hash128` of the descriptor; `UpdateTemporalAATargets`.
- Conditions: changing Render Scale every frame for dynamic resolution resets TAA every frame and costs a GPU allocation each time; use hardware dynamic resolution only with spatial upscalers, and keep TAA on across quality changes rather than toggling.
- Applies to: URP; all GPUs.
- Unity 6.7: built in.
- Implementation: call `resetHistory = true` on camera cuts instead of toggling TAA.
- Verify: Memory Profiler "TaaAccumulationTex0" lifetime; visible one-frame aliasing on resize.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/History/TaaHistory.cs:39-127; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:2519-2582; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/TemporalAA.cs:420-443
- Overlaps: knowledge/rendering-engine/urp-upscaling.md (dynamic resolution notes; agrees).

### URR-F25: STP runs as three compute passes with two sets of history textures
- Topics: upscaling, temporal, compute, bandwidth
- Claim: STP is an `IUpscaler` (`STPIUpscaler`); the old `StpPostProcessPass` is obsolete and not constructed. It records three compute passes (STP Setup, STP Pre-TAA, STP TAA) and replaces the TAA pass (TAA is skipped when a temporal upscaler is active; the TAA history is released). It needs compute shaders and is unsupported on OpenGL ES 3. History is double-buffered: per set, DepthMotion R32_UInt and Luma R8G8_UNorm at render size, Convergence R8_UNorm at render size / 4, Feedback A2B10G10R10_UNorm at output size. Theory: 1080p output at scale 1 is 20.9 MB per set, 41.7 MB total; 4K output from 1080p is 45.8 MB per set, 91.5 MB total. Transients per frame: intermediate color A2B10G10R10 and R8 weights at render size, R8 convergence at render size / 4; output in the camera format with random write.
- Mechanism: `STP.HistoryContext.Update` reallocates when output size, render size (without hardware DRS) or texture-array mode change.
- Conditions: on mid mobile and integrated GPUs the fixed history memory and compute cost can exceed the saving from rendering fewer pixels at modest scale factors; profile against TAA plus bilinear.
- Applies to: URP and HDRP share core STP; GPUs with compute; not GLES3.
- Unity 6.7: built in (Upscaler Priority STP).
- Implementation: none.
- Verify: Render Graph Viewer compute passes "STP Setup", "STP Pre-TAA", "STP TAA"; Memory Profiler "STP Feedback".
- Evidence: E4 (source); sizes are theory.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STP.cs:20-34, :281-460, :1115-1338; <Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/STP/STPIUpscaler.cs:76-227; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/StpPostProcessPass.cs:7-8; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/TemporalAntiAliasingPostProcessPass.cs:33-34; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:2556-2564
- Overlaps: knowledge/rendering-engine/post-processing.md (STP needs SM5 compute, not GLES; agrees); urp-upscaling.md (agrees).

### URR-F26: Temporal upscaler reactive mask adds a full color copy
- Topics: upscaling, temporal, bandwidth
- Claim: when a temporal upscaler is active and its reactive mask is enabled, URP copies camera color before any post pass ("Copy cameraColor for Upscalers") and renders a reactive mask pass; both need the Opaque Texture, otherwise the mask is skipped with a warning and the unread copy is culled by Render Graph.
- Mechanism: `PostProcess.RenderPostProcessing` start; `UpscalerPostProcessPass.RequiresReactiveMaskPass`.
- Conditions: the mask trades a full-screen copy, Copy Color and a mask pass for less ghosting on transparents.
- Applies to: URP; STP, FSR 2-3, MetalFX Temporal per upscaling docs.
- Unity 6.7: built in (Upscaler options Reactive Mask).
- Implementation: enable only where transparent ghosting shows.
- Verify: Render Graph Viewer copy pass name above.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:146-152; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs:228-240, :317-321
- Overlaps: knowledge/rendering-engine/urp-upscaling.md (Reactive Mask needs Opaque Texture; agrees, adds the copy).

### URR-F27: Motion Blur is one full-resolution pass; quality picks the shader pass
- Topics: motion-blur, bandwidth
- Claim: Motion Blur records a single raster pass at full resolution into a new camera-format texture. Quality (Low, Medium, High) and mode select one of six shader passes; the C# side changes nothing else. Camera Only reads the depth texture and reconstructs motion from the current and previous view-projection matrices; Camera And Objects also reads the motion vector texture and is skipped with a warning when motion vectors are missing. It never runs in Edit mode or Scene view.
- Mechanism: `passIndex = quality + mode offset`.
- Conditions: GPU cost differences between qualities come from the shader sample count (URS domain); the mode decides whether the motion vector pass exists (URR-F06).
- Applies to: URP; all GPUs.
- Unity 6.7: built in.
- Implementation: Camera Only plus Low on mobile.
- Verify: Render Graph Viewer "Motion Blur".
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/MotionBlurPostProcessPass.cs:37-123, :176-184
- Overlaps: knowledge/rendering-engine/post-processing.md (agrees).

### URR-F28: Color grading LUT pass is rebuilt every frame per camera
- Topics: color, cpu, formats
- Claim: the LUT bake is not cached: every camera with post on records it every frame. Size = LUT Size squared by LUT Size (default 32: 1024 x 32 px; clamp 16 to 65). LDR grading uses R8G8B8A8_UNorm; HDR grading uses R16G16B16A16_SFloat, else B10G11R11, else R8G8B8A8 (banding warning). HDR grading bakes tonemapping (Neutral, ACES, AgX) into the LUT; LDR grading applies tonemapping in UberPost via keyword. HDR output forces HDR grading; an asset without HDR forces LDR. XR uses one LUT for both eyes, and Quad Views reuse it between passes.
- Mechanism: `ColorGradingLutPass.Render`, `ConfigureDescriptor`; the On-Tile feature adds its own LUT pass at BeforeRenderingPrePasses.
- Conditions: the bake is small (32: 32,768 px, about 1.6% of a 1080p pass; 65: 274,625 px, about 13%; theory) but it is one more render pass per camera per frame and a CPU setup of about 25 material properties. LUT Size above 32 matters mostly in HDR grading.
- Applies to: URP; all GPUs.
- Unity 6.7: built in (URP Asset > Post-processing > Grading Mode, LUT Size).
- Implementation: LDR and 32 on mobile unless HDR output is used.
- Verify: Render Graph Viewer "Blit Color LUT" per camera.
- Evidence: E4 (source); pixel ratios are theory.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ColorGradingLutPass.cs:35-62, :92-101, :117-248, :260-310; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Data/UniversalRenderPipelineAsset.cs:610-611, :658-670; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:2443-2452
- Overlaps: knowledge/rendering-engine/urp-settings-checklist.md (Grading Mode LDR, LUT size lowest acceptable; agrees, adds magnitude and per-frame rebuild).

### URR-F29: UberPost and several passes rebuild their keyword set every frame
- Topics: cpu, uber, unity-compat
- Claim: UberPost, SMAA, FinalPost, ScalingSetup, the HDR LUT builder and the Data-Driven Lens Flare pass assign `material.shaderKeywords = null` and re-enable their keywords in every frame's render function, then set all their properties again. UberPost's variant is the combination of point sampling, Bloom LQ/HQ with or without dirt, Distortion, Chromatic Aberration, Film Grain, Dither, sRGB conversion, fast sRGB, alpha output, HDR grading or one of three tonemappers, and HDR output encoding. Bloom alone caches its parameters to avoid keyword churn ("setting keywords can be somewhat expensive on low-end platforms").
- Mechanism: keyword state lives on the shared pass material, so it is rewritten per camera per frame.
- Conditions: each distinct combination reached at runtime is a separate variant; toggling an effect (for example Chromatic Aberration from 0 to 0.1 in a hit effect) switches variant, which can cause a first-use shader compile or PSO creation if not prewarmed. CPU cost scales with camera count.
- Applies to: URP; all platforms.
- Unity 6.7: built in; prewarm needs a shader variant collection or PSO tracing (CPU domain).
- Implementation: keep effect sets per quality tier stable; record variants with the effects in their "on" state.
- Verify: Frame Debugger keyword list per frame; Profiler "Shader.CreateGPUProgram" spikes on first toggle.
- Evidence: E4 (source); variant compile stalls are E0 here (not measured).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UberPostProcessPass.cs:237-321; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/SmaaPostProcessPass.cs:177-204; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/FinalPostProcessPass.cs:136-219; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/ScalingSetupPostProcessPass.cs:86-110; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ColorGradingLutPass.cs:211-213; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/LensFlareDataDrivenPostProcessPass.cs:54-55; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/BloomPostProcessPass.cs:115-146
- Overlaps: CPU domain; knowledge/authoring/shaders-urp-features.md (not re-read).

### URR-F30: Post materials are created once per renderer; stripped shaders silently disable passes
- Topics: cpu, unity-compat
- Claim: `PostProcess` constructs every pass with its materials when the Universal Renderer is created (only if the renderer's Post-processing is on); `PostProcessMaterial` creates the material eagerly if the shader is supported and destroys it on dispose. Bloom holds 17 materials (one plus one per possible mip, up to 16) because command buffers keep material references until execution. There is no per-frame material allocation. A shader missing or fully stripped makes `Validate()` fail and the pass skips with one log message.
- Mechanism: `PostProcessMaterial.Validate`, `m_LoggedFailure`.
- Conditions: renderer creation (pipeline asset change, quality level switch) pays all material creations at once; a stripped post shader hides an effect in the build without an error dialog.
- Applies to: URP; all platforms.
- Unity 6.7: built in.
- Implementation: check Player logs for "This post-processing pass will not execute".
- Verify: Player log; Memory Profiler material count.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcess.cs:44-95; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcessUtils.cs:386-431; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/BloomPostProcessPass.cs:10, :32-48; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderer.cs:350, :447-452
- Overlaps: none found; new.

### URR-F31: Per-camera CPU work in post setup
- Topics: cpu
- Claim: per camera and frame, URP updates the Volume stack (reset plus full update) unless the camera or asset uses Volume Update Mode Via Scripting, then each pass looks up its components with `VolumeStack.GetComponent<T>()` (a `Dictionary<Type>` lookup; about 30 per camera with grading, Bloom and Uber). `IsTemporalAAEnabled()` calls `camera.TryGetComponent` each time and is called from several places per frame. Allocation-free paths: static render lambdas, cached property IDs, cached jitter delegate, Bokeh kernel array reused. A Color Curves texture is rebuilt (new 128-entry array plus `Texture2D.Apply`) only when the curve is edited.
- Mechanism: `UpdateVolumeFramework`; per-pass `volumeStack.GetComponent`.
- Conditions: cost grows with camera count (split screen, render-texture cameras); the GPU-side passes per camera (URR-F02) usually matter more.
- Applies to: URP; all platforms.
- Unity 6.7: built in.
- Implementation: Via Scripting for cameras whose volumes never change; fewer post-enabled cameras.
- Verify: Profiler CPU markers "UpdateVolumeFramework" and the "Setup" scopes (BloomSetup, UberPostSetupBloomPass).
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:1650-1688; <Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeStack.cs:94-112; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/FrameData/UniversalCameraData.cs:477-490; <Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Utilities/TextureCurve.cs:129-155
- Overlaps: knowledge/rendering-engine/post-processing.md (Volumes and Via Scripting; agrees); CPU domain.

### URR-F32: On Tile Post Processing feature: what runs and when it falls back
- Topics: mobile, architecture, bandwidth, color
- Claim: the feature enqueues a LUT bake (BeforeRenderingPrePasses, every frame) and one raster pass that reads the camera color as an input attachment and writes the backbuffer with WriteAll, applying LUT grading (internal and user LUT), tonemapping, vignette, film grain, dithering and sRGB conversion. It then marks the backbuffer active so no Final Blit is added. It is not added if the camera has post off or the renderer's own Post-processing is on (error logged). Without Tile-Only Mode it uses a texture-sampling fallback pass (same image, intermediate stored). MSAA 8x logs an error and skips the pass; MSAA 2x and 4x use a software-resolve variant, and hardware shader resolve is used when the build defines the XR module and the device supports it. Shader level below 3.0 skips it. Bloom, DoF, Motion Blur, Panini, lens flares, AA passes and upscalers do not run on this path.
- Mechanism: `OnTilePostProcessFeature.AddRenderPasses`, `OnTilePostProcessPass.RecordRenderGraph` (`SetInputAttachment` versus `UseTexture`).
- Conditions: helps on tile GPUs when the frame can stay in one native render pass; any feature needing a stored color (Opaque Texture, depth copy, MSAA store) removes the saving.
- Applies to: URP Universal Renderer; tile-based GPUs (Mali, Adreno, Apple, PowerVR); APIs with native render passes.
- Unity 6.7: built in (Renderer Feature "On Tile Post Processing"; Universal Renderer > Tile-Only Mode).
- Implementation: renderer Post-processing off, feature on, Tile-Only Mode on, MSAA at most 4x.
- Verify: Render Graph Viewer pass name "On Tile Post Processing" versus "On Tile Post Processing (sampling fallback)"; merged native pass with the opaque pass.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/OnTilePostProcessFeature.cs:53-109; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/OnTilePostProcessPass.cs:74-262
- Overlaps: knowledge/rendering-engine/post-processing.md (agrees; adds MSAA 8x skip, LUT still per frame, effect list); urp-tile-vrs-depth-fetch.md (agrees).

### URR-F33: Full Screen Pass Renderer Feature: copy then draw, and what each Requirement adds
- Topics: architecture, render-graph, bandwidth
- Claim: with Fetch Color Buffer on (default), the feature copies camera color into `_CameraColorFullScreenPass` and then draws its material into the active color, sampling the copy as `_BlitTexture`: two passes per feature, never a swap. The copy uses Render Graph's copy pass (framebuffer fetch input attachment) when sizes and MSAA match, so it can merge into the previous native pass, but the draw samples the copy and starts a new one. Fetch Color Buffer also sets `requiresIntermediateTexture`. The default injection point AfterRenderingPostProcessing also adds a Final Blit (URR-F10). Requirements: Color adds the opaque Copy Color at AfterRenderingSkybox (URR-F08), Depth the depth texture (copy or prepass), Normal a depth-normals prepass, Motion the motion vector pass plus depth. Bind Depth-Stencil binds the active depth as a read-write attachment. Preview and Reflection cameras skip the feature.
- Mechanism: `FullScreenRenderPass.RecordRenderGraph`; `AddBlitPass` falls back to `AddCopyPass` when `CanAddCopyPass`.
- Conditions: a shader that only reads `_BlitTexture` needs Requirements None; with Fetch Color Buffer off and an additive or blend-only shader, the copy and intermediate disappear.
- Applies to: URP; all GPUs; copy merging needs framebuffer fetch or its emulation.
- Unity 6.7: built in.
- Implementation: one feature with a combined shader instead of a chain of features; Fetch Color Buffer off for overlays such as vignette-style tints that blend.
- Verify: Render Graph Viewer "Copy Color Full Screen" plus the feature pass; "F" marker on the copy input.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/FullScreenPassRendererFeature.cs:98-262; <Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/RenderGraph/RenderGraphUtilsBlit.cs:97-127, :155-203, :418-424
- Overlaps: knowledge/rendering-engine/render-graph-principles.md (each Requirements entry adds its pass; agrees, adds that Color is the opaque copy and Fetch Color Buffer is a copy plus intermediate).

### URR-F34: MSAA camera color is resolved before post; an unsafe post pass also stores all samples
- Topics: bandwidth, render-graph, mobile
- Claim: every post texture is created without MSAA, except the intermediate UberPost creates from its source's descriptor (corrected by PRB-F13). The MSAA camera color is resolved at the end of the native pass that last wrote it: a raster reader (UberPost, SMAA, Motion Blur, StopNaN) gets store action Resolve, so the samples are discarded; if the first reader is an unsafe pass (Bloom, either DoF, Data-Driven Lens Flare), Render Graph cannot see its use and picks StoreAndResolve, storing all samples as well. TAA and temporal upscalers refuse to run with MSAA.
- Mechanism: `NativePassCompiler` store-action logic; `PostProcessUtils.MakeCompatible` sets `msaaSamples = None`.
- Conditions: on tile GPUs with 4x MSAA plus Bloom (and no earlier raster post pass), the stored sample data is about four times the color bytes per frame (theory). An earlier raster pass such as StopNaN or SMAA avoids it but costs its own pass.
- Applies to: URP; tile GPUs most; all APIs with native render passes.
- Unity 6.7: built in.
- Implementation: none in URP; a custom Bloom as a raster prefilter pass first would restore the Resolve-only store.
- Verify: Render Graph Viewer attachment store actions on the opaque/transparent native pass (StoreAndResolve versus Resolve).
- Evidence: E4 (compiler and pass types in source); store actions seen in a Render Graph dump on D3D12 (PRB-F13); stored bytes not measured.
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/RenderGraph/Compiler/NativePassCompiler.cs:1700-1770; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/PostProcessUtils.cs:104-111; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/BloomPostProcessPass.cs:201, :285, :339; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/DepthOfFieldGaussianPostProcessPass.cs:101
- Overlaps: shader-gpu-knowledge MSAA resolve topic (not re-read); knowledge/rendering-engine/urp-settings.md (MSAA and Opaque Texture on mobile; consistent).

### URR-F35: Render Graph pass types in URP post, and why built-in post passes never merge
- Topics: render-graph, architecture, compute
- Claim: raster passes: LUT bake, StopNaN, SMAA (3), TAA (2), Motion Blur, Panini, UberPost, ScalingSetup, FSR1 EASU, FinalPost, On-Tile pass, Final Blit. Unsafe passes: Bloom (whole pyramid), Gaussian DoF, Bokeh DoF, Screen Space Lens Flare, Data-Driven Lens Flare (occlusion and draw), "Update Camera Resolution". Compute: STP (3). Every built-in post pass samples the previous output with `UseTexture`, so each starts a new native render pass and stores its target; only the On-Tile pass reads through an input attachment. All post textures are transient (`renderGraph.CreateTexture`, pooled and aliased by lifetime); persistent ones are TAA and STP history, the user LUT RTHandle and the camera-stack A/B attachments.
- Mechanism: pass types as recorded; an unsafe pass holds all its declared textures alive for its whole duration (all Bloom mips at once).
- Conditions: shader-level fusion (UberPost) removes passes; Render Graph merging cannot help between post passes. Unsafe passes also block merging and force conservative store actions (URR-F34).
- Applies to: URP; all GPUs.
- Unity 6.7: built in.
- Implementation: custom post effects that sample neighbors must be separate passes; per-pixel effects can use `SetInputAttachment` (framebuffer fetch) to merge.
- Verify: Render Graph Viewer native pass grouping and "Failed to merge" reasons.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/*.cs (Add*Pass calls cited above); <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UpscalerPostProcessPass.cs:284-314; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/OnTilePostProcessPass.cs:165-172
- Overlaps: knowledge/rendering-engine/render-graph-principles.md (only raster passes merge; agrees).

### URR-F36: Camera stacking repeats post per camera and disables temporal AA
- Topics: architecture, cpu, temporal
- Claim: each camera in a stack with Post Processing on records its own LUT bake and full post chain on the stack image composited so far; FinalPost and the backbuffer write happen only on the last camera. The Base camera of a stack always renders to intermediate A/B attachments, imported as persistent textures so later cameras continue on them. TAA (and so STP and temporal upscalers) is disabled on Overlay cameras and on a Base camera that has a stack. Overlay cameras never get the Opaque Texture.
- Mechanism: per-camera `postProcessEnabled`; `RequiresIntermediateColorTexture` stack case; `IsTemporalAAEnabled` stack check.
- Conditions: post on two stacked cameras grades and tonemaps twice (visual double grading and double cost); keep post on one camera, usually the last.
- Applies to: URP; all GPUs.
- Unity 6.7: built in.
- Implementation: post on only the camera that should be graded; UI overlay cameras with post off.
- Verify: Render Graph Viewer per camera; "Disabling TAA ... because camera is stacked" warning.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:1092-1096, :1705-1724; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderer.cs:884-887; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/FrameData/UniversalCameraData.cs:486; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:2122, :2163-2167
- Overlaps: knowledge/authoring/cameras-stacking-capture.md (not re-read in full); urp-upscaling.md (stacking blocks temporal upscalers; agrees).

### URR-F37: Data-Driven Lens Flares cost whenever one exists in the scene
- Topics: architecture, screen-space
- Claim: the Data-Driven Lens Flare passes run on every post-enabled camera whenever any Lens Flare (SRP) component is registered and the URP Asset's Data Driven Lens Flare support is on (default on); no Volume override gates them. With occlusion supported they add an occlusion unsafe pass and force the depth texture (URR-F05); the flares draw directly into camera color in an unsafe pass.
- Mechanism: `LensFlareCommonSRP.Instance.IsEmpty()` check.
- Conditions: a single forgotten flare component in a mobile scene keeps a depth copy and two unsafe passes alive.
- Applies to: URP; all GPUs.
- Unity 6.7: built in (URP Asset > Post-processing > Data Driven Lens Flare).
- Implementation: turn support off in tiers or projects without flares.
- Verify: Render Graph Viewer "Lens Flare Data Driven" passes.
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/LensFlareDataDrivenPostProcessPass.cs:39-65; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:1711-1714; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Data/UniversalRenderPipelineAsset.cs:620
- Overlaps: none found; new.

### URR-F38: UI Toolkit backdrop filters force intermediate textures and a composite blit
- Topics: architecture, bloom-blur, bandwidth
- Claim: if any overlay UI Toolkit panel uses a backdrop filter (and output is not HDR), URP forces intermediate attachments, keeps UberPost off the backbuffer, and blits camera color into an overlay composite buffer before final post.
- Mechanism: `DrawScreenSpaceUIPass.Setup` sets `m_RequiresComposition` from `AnyOverlayPanelHasBackdropFilter`; used by `RequiresIntermediateAttachments` and `isTargetBackbuffer`.
- Conditions: a background-blur UI costs at least the intermediate, an extra copy and the blur itself on every frame the panel exists.
- Applies to: URP; UI Toolkit runtime panels.
- Unity 6.7: built in.
- Implementation: remove backdrop filters from panels that are hidden, not just transparent.
- Verify: Render Graph Viewer composite blit before "Final Post Processing" or "Final Blit".
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/DrawScreenSpaceUIPass.cs:45-56; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:377, :1707, :1747-1751
- Overlaps: knowledge/ui/ui-gpu-cost.md (not re-read); new for URP mechanism.

### URR-F39: Bokeh kernel rebuild check uses the object hash, not the parameter state
- Topics: dof, cpu, unity-compat
- Claim: Bokeh DoF rebuilds its kernel when `depthOfField.GetHashCode()`, the max radius or the aspect changes. In core 17.7 `VolumeComponent` no longer overrides `GetHashCode`; parameter-state hashing moved to `GetStateHash()`. `GetHashCode` is therefore the identity hash of the stack component, so changing Blade Count, Curvature or Rotation at runtime may not rebuild the kernel until resolution or aspect changes; with several cameras using separate volume stacks the kernel may rebuild every frame instead.
- Mechanism: `UnityEngine.Object.GetHashCode` is instance-based.
- Conditions: correctness bug candidate with a small CPU side effect; not verified at runtime.
- Applies to: URP 17.7.
- Unity 6.7: unverified at runtime.
- Implementation: none (bug report candidate); workaround is a resolution or aspect change.
- Verify: animate Blade Count in Play mode and watch bokeh shape.
- Evidence: E4 (source read only; behaviour not run).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/DepthOfFieldBokehProcessPass.cs:99-110; <Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeComponent.cs:345-363
- Overlaps: none; flag for bug-reports.md.

### URR-F40: Use Exposure adds a small per-camera pass
- Topics: exposure, cpu
- Claim: with Use Exposure on (URP Global Settings, default on) and the Exposure override in Fixed mode (the only mode), every camera records "Set Fixed Exposure", a raster pass that clears a 1x1 R32G32_SFloat texture to the multiplier and its reciprocal, and binds it globally; reflection probe captures store the EV.
- Mechanism: `ExposurePass.RecordRenderGraph`.
- Conditions: the pass is tiny; the measurable cost, if any, is in shaders sampling the exposure texture (URS and UDC domains) and one extra render pass per camera.
- Applies to: URP; all GPUs.
- Unity 6.7: built in (Graphics > URP > Lighting > Use Exposure).
- Implementation: turn Use Exposure off for LDR scenes, per existing guidance.
- Verify: Render Graph Viewer "Set Fixed Exposure".
- Evidence: E4 (source).
- Sources: <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ExposurePass.cs:17-69; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Settings/URPExposureSettings.cs:19; <Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRendererRenderGraph.cs:943
- Overlaps: knowledge/rendering-engine/post-processing.md (Use Exposure may cost on low-end; agrees, adds mechanism).

## Rejected
- "STP runs in `StpPostProcessPass`": the class is marked obsolete since 6000.3 and `PostProcess` never constructs it; STP runs through `STPIUpscaler` and `UpscalerPostProcessPass`.
- "Kawase bloom is always the cheapest filter": it allocates the least memory but writes about 2.3x the pixels of Gaussian at the default 6 iterations (URR-F17); only cheaper with few iterations.
- "An effect volume with every override inactive makes post-processing free": UberPost, the LUT bake and the intermediate texture remain (URR-F02).
- "Color Curves or other grading overrides cost extra GPU when active": grading is always baked into the same LUT pass; activity changes no pass count (URR-F03). Only the Color Lookup user LUT adds a texture sample.

## Open questions
- Does assigning `material.shaderKeywords = null` per frame allocate managed memory in 6000.7? Needs a Profiler GC Alloc check.
- MSAA plus Bloom gives StoreAndResolve on the main color attachment on D3D12 (PRB-F13); the bandwidth on a tile GPU is not measured (URR-F34).
- Runtime confirmation of the Bokeh kernel hash issue (URR-F39) before filing.
- Real GPU cost of the per-frame LUT bake at sizes 32 and 65, LDR versus HDR, on a Mali or Adreno device.
- Whether Render Graph allocates the never-written last `_BloomMipUp` texture in Dual mode (declared ReadWrite but unused); negligible size, not followed up.

## Discovered sources
- None new (no PDFs or decks needed for this domain).
