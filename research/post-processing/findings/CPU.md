# CPU: CPU-side cost of post-processing in Unity 6.7 (Volume framework, custom-effect lifecycle, engine costs)

Paths below: `<Unity install>` = `Editor/Data/Resources/PackageManager` of Editor 6000.7.1f1; core 17.7.0 (sha1 a871c69),
URP 17.7.0 (sha1 247aa70), HDRP 17.7.0. URP pass internals (Uber setup, Bloom, LUT pass shader work) belong to URR;
this file covers the Volume framework, the custom-effect lifecycle and engine-level CPU costs.

## Sources reviewed
- core 17.7 Volume framework: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/{VolumeManager,VolumeCollection,VolumeStack,Volume,VolumeProfile,VolumeComponent,VolumeParameter,KeyframeUtility}.cs` (retrieved 2026-12-22; revision core 17.7.0 sha1 a871c69; licence Unity Companion License; status done)
- core 17.7 utilities: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Utilities/{CoreUtils,TextureCurve,HashFNV1A32}.cs` (retrieved 2026-12-22; core 17.7.0; Unity Companion License; status done for the cited methods)
- core 17.7 Render Graph (pass registration and compilation cache only): `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/RenderGraph/{RenderGraph,RenderGraphPass,RenderGraphCompilationCache,RenderGraphGlobalSettings}.cs` (retrieved 2026-12-22; core 17.7.0; Unity Companion License; status partial)
- URP 17.7 lifecycle and volume plumbing: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/{ScriptableRendererFeature,ScriptableRenderer,UniversalRenderPipeline,UniversalAdditionalCameraData,UniversalRenderer,UniversalRendererRenderGraph}.cs`, `Runtime/Passes/{ScriptableRenderPass,ColorGradingLutPass}.cs`, `Runtime/Passes/PostProcess/UberPostProcessPass.cs`, `Runtime/RendererFeatures/{FullScreenPassRendererFeature,ScreenSpaceAmbientOcclusion}.cs`, `Runtime/Overrides/{ScreenSpaceAmbientOcclusionVolumeOverride,ColorLookup}.cs`, `Editor/BuildProcessors/URPPreprocessBuild.cs` (retrieved 2026-12-22; URP 17.7.0 sha1 247aa70; Unity Companion License; status done for the cited parts)
- URP 17.7 post-process script template and build/stripping code: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Editor/RendererFeatures/{NewPostProcessRendererFeature,NewPostProcessVolumeComponent}.cs.txt`, `Editor/{ShaderBuildPreprocessor,ShaderScriptableStripper}.cs`, `Runtime/Settings/URPShaderStrippingSetting.cs`, `Runtime/{ScriptableRendererData,Data/UniversalRenderPipelineAsset}.cs` (retrieved 2026-12-22; URP 17.7.0; Unity Companion License; status done for the cited parts)
- Unity 6.7 manual: Volumes, Volumes troubleshooting, Custom post-processing with Volume support, Quality settings through code, Shader loading, PSO trace, PSO warm-up, Other warm-up methods, Toggle shader keywords in a script, Declare shader keywords, How Unity compiles branching shaders (https://docs.unity.com/en-us/engine/6000.7/manual/..., URLs in findings; retrieved 2026-12-22; revision 6000.7 docs; licence Unity documentation terms, not stated per page; status done)
- Unity 6.7 scripting API: GraphicsStateCollection, LocalKeyword, Material.SetKeyword, Shader.PropertyToID (https://docs.unity.com/en-us/engine/6000.7/script-reference/...; retrieved 2026-12-22; licence not stated; status done)
- HDRP 17.7 LUT caching (comparison only): `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs` (retrieved 2026-12-22; HDRP 17.7.0; Unity Companion License; status partial)

## Findings

### CPU-F01: VolumeManager.Update runs once per camera per frame and its cost is cameras x (stack reset + volumes x overridden parameters + local collider queries)
- Topics: cpu, unity-compat
- Claim: Each call resets the stack, grabs the priority-sorted Volume list for the camera's Volume Mask, then for every enabled Volume with weight above 0 blends each active component of its profile into the stack. Global Volumes always blend; local ones first query their colliders.
- Mechanism: `ReplaceData` walks every parameter of every component type in the stack but only resets those overridden last frame (or all after a default-state change). `OverrideData` does one `Dictionary<Type,VolumeComponent>` lookup per active profile component, then `VolumeComponent.Override` walks all its parameters and calls `Interp` on the overridden ones. No per-frame managed allocation in steady state (a new List only on the first use of a new layer mask).
- Conditions: cost grows linearly with cameras that update, Volumes in the mask, active components per profile and overridden parameters per component; overlapping Volumes that override the same component repeat its blend. Few Volumes: negligible next to rendering. Many local Volumes or many cameras: visible under the `VolumeManager.Update` marker.
- Applies to: URP, HDRP (shared core); all GPUs; all APIs
- Unity 6.7: built in (`VolumeManager.Update`, Profiler markers `VolumeManager.Update`, `VolumeManager.ReplaceData`, URP sampler `UpdateVolumeFramework`)
- Implementation: keep Volumes few, give each profile only the overrides it needs, untick unused parameter overrides.
- Verify: Profiler CPU timeline, markers `UpdateVolumeFramework` > `VolumeManager.Update` > `VolumeManager.ReplaceData`, in a Player build.
- Evidence: E4 (read in core 17.7 source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeManager.cs:635-662` (OverrideData), `:667-691` (ReplaceData), `:773-881` (Update); `.../Runtime/Volume/VolumeComponent.cs:280-295` (Override)
- Overlaps: `knowledge/rendering-engine/post-processing.md` line 5 ("evaluating each Volume costs CPU; keep their number low"): agrees, this adds the scaling terms.

### CPU-F02: With zero registered Volumes Update exits early; with any Volume it re-blends every frame even when nothing changed
- Topics: cpu
- Claim: `CheckUpdateRequired` returns false when the Volume collection is empty (after one final reset frame). As soon as one Volume is registered, every update resets and re-blends the whole stack; there is no dirty tracking of weights, profiles or camera position.
- Mechanism: `stack.requiresReset = true` is set every frame whenever any Volume exists, so the reset-and-blend path always runs.
- Conditions: a project whose look is fully defined by the default profiles (Graphics settings and URP Asset) and has no scene Volume pays almost nothing per frame. A single "global look" Volume in every scene turns on full per-frame evaluation for every updating camera. Static looks belong in the default profiles; dynamic ones need a Volume or Via Scripting mode.
- Applies to: URP, HDRP; all GPUs; all APIs
- Unity 6.7: built in
- Implementation: move constant scene-independent settings to the URP Asset Volume Profile or the Graphics Default Volume Profile; keep scene Volumes only for local or animated changes.
- Verify: `VolumeManager.Update` marker drops to near zero with no Volume in the scene (Player build).
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeManager.cs:731-749`, `:785-786`
- Overlaps: `knowledge/rendering-engine/post-processing.md` line 5 (default volumes are cheapest for settings that never change): agrees.

### CPU-F03: Local Volumes cost one Collider.ClosestPoint per enabled collider per camera per frame, whether or not the camera is near
- Topics: cpu
- Claim: For every non-global Volume in the camera's mask, Update calls `Collider.ClosestPoint(triggerPos)` on each enabled collider, then compares the squared distance with Blend Distance squared. Volumes far away are rejected only after this query.
- Mechanism: there is no spatial culling or broad phase in the Volume loop; Blend Distance changes the acceptance threshold and the blend factor (1 - d²/blend²), not the number of queries. Local Volumes need the Physics module and are skipped entirely when the physics integration is the fallback ("None") backend; a local Volume without colliders is skipped.
- Conditions: tens of local Volumes x several cameras add up; Mesh colliders cost more per query than box or sphere (convex mesh required for ClosestPoint). A camera without a trigger (null) blends only global Volumes.
- Applies to: URP, HDRP; all GPUs; all APIs
- Unity 6.7: built in
- Implementation: prefer box or sphere colliders on local Volumes; put local Volumes on a dedicated layer and exclude that layer from cameras that do not need them (see CPU-F04); disable Volumes in distant areas (streaming sections) rather than leaving them registered.
- Verify: Profiler deep profile or custom marker around `VolumeManager.Update` while adding local Volumes; compare counts.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeManager.cs:804-806`, `:833-879`
- Overlaps: `knowledge/authoring/post-processing-grading.md` line 11 (Blend Distance behaviour): agrees; it does not mention the per-frame query cost.

### CPU-F04: The camera Volume Mask is the cheap filter: each distinct mask gets its own cached, lazily sorted Volume list
- Topics: cpu
- Claim: `GrabVolumes(mask)` returns a cached list per distinct LayerMask; Volumes on layers outside the camera's Volume Mask are never visited. The list is insertion-sorted by priority only when marked dirty (register, unregister, layer change, priority change).
- Mechanism: `Volume.Update` polls its layer and priority every frame and marks the affected masks dirty on change; enabling or disabling a Volume does `List.Contains`/`Remove` (O(n)) plus a re-sort on next use. Volumes with `weight <= 0` stay registered but are skipped before any blending.
- Conditions: use masks to keep UI, minimap, portrait and other secondary cameras off scene Volumes. For frequent on/off of an effect, animating `weight` to 0 avoids re-registration but still costs one check per frame; disabling removes the Volume from the loop.
- Applies to: URP, HDRP; all GPUs; all APIs
- Unity 6.7: built in (camera Environment > Volume Mask; `UniversalAdditionalCameraData.volumeLayerMask`)
- Implementation: dedicated "PostFX" layer for local Volumes; secondary cameras use a mask without it.
- Verify: Rendering Debugger > Volume panel lists the Volumes a camera blends.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeCollection.cs:23-64`, `:78-128`; `.../Runtime/Volume/Volume.cs:142-193`; `.../Runtime/Volume/VolumeManager.cs:823`
- Overlaps: `knowledge/authoring/post-processing-grading.md` line 12 (camera sees only Volumes in its Volume Mask): agrees.

### CPU-F05: In Every Frame mode URP runs the Volume update for every rendered camera, including overlay, Scene view, reflection-probe and preview cameras, and per XR pass
- Topics: cpu, xr
- Claim: URP calls `UpdateVolumeFramework` for each base camera, for each overlay camera in a stack, and for non-game cameras (Scene view, preview, reflection) before rendering them. The base-camera call sits inside the loop over XR passes, so multi-pass XR evaluates the stack once per pass.
- Mechanism: all Every Frame cameras write into the shared main stack (`ResetMainStack` then `Update`), so each camera pays a full reset and blend. The Scene view camera always updates and mirrors the Main Camera's mask and trigger; in the Editor outside Play mode every camera updates.
- Conditions: camera stacks with several overlays and realtime reflection probes multiply the cost. Single-pass instanced XR is one pass; multi-pass and quad-view layouts repeat it.
- Applies to: URP; all GPUs; all APIs; XR multi-pass
- Unity 6.7: built in
- Implementation: set overlay and secondary cameras to Via Scripting (CPU-F06) when their Volume result does not change; avoid realtime reflection probes that render every frame.
- Verify: count `UpdateVolumeFramework` samples per frame in the Profiler hierarchy (one per camera per XR pass).
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:743-760`, `:1357`, `:1387`, `:1489`, `:1640-1688`
- Overlaps: `knowledge/authoring/cameras-stacking-capture.md` (overlay setup steps): no Volume-cost claim there; nothing contradicts.

### CPU-F06: Via Scripting gives each camera its own VolumeStack, evaluated once on creation and then only on UpdateVolumeStack
- Topics: cpu
- Claim: When a camera resolves to Via Scripting (camera option, or Use Pipeline Settings with the URP Asset on Via Scripting), URP creates a per-camera stack on first render, evaluates it once and reuses it every frame; later changes to Volumes, weights or camera position have no effect until `camera.UpdateVolumeStack()` is called. Switching a camera from Every Frame to Via Scripting through `SetVolumeFrameworkUpdateMode` evaluates once immediately.
- Mechanism: a per-camera stack is created with `ScriptableObject.CreateInstance` for every component type (each instance runs reflection in `OnEnable`); destroyed stacks return to a static pool for reuse. `UpdateVolumeStack` logs an error and returns if called before the pipeline initialised the VolumeManager (for example from `Awake`); use `RenderPipelineManager.activeRenderPipelineCreated`.
- Conditions: helps cameras whose look is static or changes on events (menus, cutscene cuts, entering a zone). Hurts correctness for local-Volume blending that should follow camera movement. Editor outside Play mode and the Scene view keep updating every frame, so Editor views do not show the frozen state.
- Applies to: URP; all GPUs; all APIs
- Unity 6.7: built in (URP Asset > Volumes > Volume Update Mode; Camera > Environment > Volume Update Mode; `CameraExtensions.SetVolumeFrameworkUpdateMode`, `UpdateVolumeStack`, `DestroyVolumeStack`)
- Implementation: on a zone trigger or setting change call `cam.UpdateVolumeStack()` once (per camera that uses the stack).
- Verify: `UpdateVolumeFramework` sample present but `VolumeManager.Update` absent on frames without a call.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalAdditionalCameraData.cs:217-232`, `:257-280`, `:309-315`, `:763-773`, `:794-835`; `.../Runtime/UniversalRenderPipeline.cs:1640-1672`
- Overlaps: `knowledge/rendering-engine/post-processing.md` line 5 (Via Scripting stops per-frame update; call UpdateVolumeStack): agrees; adds per-camera stack memory, the init-order error and the Editor caveat.

### CPU-F07: Default profiles are folded into a baseline once (pipeline creation or when changed), so their per-frame cost is only the reset of overridden parameters
- Topics: cpu
- Claim: The Graphics Default Volume Profile, the URP Asset's Volume Profile (quality default) and optional custom default profiles are applied in that order to freshly created components in `EvaluateVolumeDefaultState`, which runs in `Initialize` (pipeline constructor) and in `SetGlobalDefaultProfile`, `SetQualityDefaultProfile`, `SetCustomDefaultProfiles`.
- Mechanism: the result is flattened to `m_ParametersDefaultState`; each frame `ReplaceData` copies a default value back only into parameters a scene Volume overrode. Calling a Set*DefaultProfile or `OnVolumeProfileChanged(profile)` with a default profile re-creates every component (CreateInstance + reflection) and forces a full reset of all stacks. Hence the manual: script edits to a Default or Quality Volume Profile have no effect until `VolumeManager.instance.OnVolumeProfileChanged(profile)`, which "adds extra workload".
- Conditions: ideal for the project-wide look and per-quality-tier settings (one URP Asset per tier). Do not edit default profiles from script per frame or for animation; use a scene Volume (weight) for runtime changes.
- Applies to: URP, HDRP; all GPUs; all APIs
- Unity 6.7: built in (Project Settings > Graphics > Default Volume Profile; URP Asset > Volumes > Volume Profile; `VolumeManager.SetCustomDefaultProfiles`)
- Implementation: put per-tier effect settings (bloom off on low, etc.) in each tier's URP Asset Volume Profile.
- Verify: `VolumeManager.EvaluateVolumeDefaultState` marker appears only at load or on the Set call.
- Evidence: E4 (source); E1 (manual: default volumes cached, script edits need OnVolumeProfileChanged)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeManager.cs:260-297`, `:321-367`, `:515-582`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:440-441`; manual https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volumes and https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volumes-troubleshooting
- Overlaps: `knowledge/rendering-engine/post-processing.md` line 5 ("default volumes are evaluated only at scene load or quality-level change"): agrees in substance; source shows the trigger is pipeline construction (which a quality change with a different URP Asset causes) or an explicit Set call, not scene load as such. Flag the wording.

### CPU-F08: In a Player the stack holds exactly the component types found in the Default Volume Profile; URP's build step adds every type
- Topics: cpu, unity-compat
- Claim: Player builds cannot use reflection to list Volume component types, so the stack is built from the components present in the global default profile. URP's build preprocessor creates that profile if missing and adds all overrides, logging when it modified it.
- Mechanism: the stack therefore contains every component type (built-in and custom) and `ReplaceData` walks all their parameters each update; `stack.GetComponent<T>()` is one dictionary lookup. If a script replaces the global default profile at runtime with one lacking a type, `GetComponent<T>()` returns null for that type.
- Conditions: custom components added after the last build appear automatically if the build step runs; null-check stack components in custom passes regardless.
- Applies to: URP (HDRP has its own equivalent); all platforms
- Unity 6.7: built in
- Implementation: `var c = VolumeManager.instance.stack.GetComponent<MyEffect>(); if (c == null || !c.IsActive()) return;`
- Verify: build log message from `URPPreprocessBuild.EnsureVolumeProfile`.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeManager.cs:439-494`; `.../Runtime/Volume/VolumeStack.cs:67-112`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Editor/BuildProcessors/URPPreprocessBuild.cs:34-50`
- Overlaps: none found.

### CPU-F09: Reading volume.profile clones the profile and every component with reflection, and the Volume never destroys the clone
- Topics: cpu
- Claim: The first `volume.profile` access creates a new VolumeProfile and `Instantiate`s each component of `sharedProfile`; each clone's `OnEnable` collects its parameters by reflection (`GetFields` plus LINQ `OrderBy`). The Volume class has no `OnDestroy`, so the clone and its components live until you destroy them or an unused-asset unload collects them.
- Mechanism: managed and native allocations proportional to component count at first access; repeated Volume spawn and destroy without cleanup accumulates ScriptableObjects. `sharedProfile` edits the asset itself (persists in the Editor) and affects every Volume sharing it.
- Conditions: touch `volume.profile` once at load, never in Update; for transient effects prefer a dedicated Volume with its own small profile asset and animate `weight`.
- Applies to: URP, HDRP; all platforms
- Unity 6.7: built in (`Volume.profile`, `Volume.sharedProfile`, `Volume.HasInstantiatedProfile`)
- Implementation: in `OnDestroy` of the owning script: `if (vol.HasInstantiatedProfile()) { foreach (var c in vol.profile.components) Destroy(c); Destroy(vol.profile); }`
- Verify: Memory Profiler, count of VolumeProfile and VolumeComponent objects before and after spawning Volumes.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/Volume.cs:63-100`, `:114-122` (no OnDestroy in file); `.../Runtime/Volume/VolumeComponent.cs:181-230`
- Overlaps: `knowledge/authoring/post-processing-grading.md` line 20 (profile clones per Volume, destroy the clone; sharedProfile edits the asset): agrees; adds that the component clones also need destroying and that cloning uses reflection.

### CPU-F10: VolumeProfile.TryGet is a linear GetType scan; cache the component and set values with Override
- Topics: cpu
- Claim: `TryGet<T>`, `Has<T>` and `Remove<T>` loop over the profile's component list comparing `GetType()`; `Remove` does not destroy the removed component. Setting `parameter.value` changes the stored value but blending reads it only when `overrideState` is true; `parameter.Override(x)` sets both.
- Mechanism: per-call cost grows with profile size; repeated `TryGet` each frame from several scripts is wasted work. The blend itself re-reads the cached component every frame anyway, so writing a value once is enough.
- Conditions: always.
- Applies to: URP, HDRP; all platforms
- Unity 6.7: built in
- Implementation: `profile.TryGet(out m_Vignette)` in `Start`; later `m_Vignette.intensity.Override(v)`.
- Verify: code review; Profiler shows no `TryGet` in per-frame scripts.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeProfile.cs:147-165`, `:249-262`; `.../Runtime/Volume/VolumeParameter.cs:225-238`; `.../Runtime/Volume/VolumeComponent.cs:280-295`
- Overlaps: `knowledge/authoring/post-processing-grading.md` line 19 (cache the override; set .value only on an overridden property): agrees.

### CPU-F11: Blending only interpolates numeric types; textures, curves and enums snap, so Blend Distance and weight fades cannot crossfade a LUT texture
- Topics: cpu, color
- Claim: The base `Interp` snaps (takes the target value when the factor is above 0). Float, int, color and vector parameters lerp; `TextureParameter` has no interpolation ("TODO"), `TextureCurveParameter` snaps by reference, `AnimationCurveParameter` merges keyframes using temporary native arrays.
- Mechanism: per overridden parameter the CPU cost is a virtual call and a lerp or a reference copy; curve blending allocates only `Allocator.Temp` native memory (no GC). Visual consequence: a texture-valued override switches at any non-zero weight; URP blends LUT contributions through ColorLookup's numeric `contribution` instead.
- Conditions: blend costs scale with overlapping Volumes overriding the same components; most effects have under 20 parameters, so this is small next to collider queries.
- Applies to: URP, HDRP; all platforms
- Unity 6.7: built in
- Implementation: for texture-driven looks, blend a numeric weight or contribution, not the texture.
- Verify: Rendering Debugger > Volume shows the per-parameter result while moving through a Blend Distance.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeParameter.cs:208-228`, `:1513-1560` (TODO at `:1540`), `:1869-1924`; `.../Runtime/Utilities/TextureCurve.cs:129-154`; `.../Runtime/Volume/KeyframeUtility.cs:207-241`
- Overlaps: `knowledge/authoring/post-processing-grading.md` line 24 (Volumes blend LUTs only if sizes match): not contradicted; the source shows the texture itself is not interpolated.

### CPU-F12: Editor-only overhead inflates Volume costs; profile the Volume framework in a Player
- Topics: cpu, measurement
- Claim: In the Editor every Volume refreshes its collider list each frame (`GetComponents`), each Volume is tested against the camera's stage (`StageUtility.IsGameObjectRenderedByCamera`), the stack and default state are validated each update, and every camera updates every frame outside Play mode.
- Mechanism: these blocks are `#if UNITY_EDITOR` or `[Conditional("UNITY_EDITOR")]` and do not exist in a Player. Consequence for runtime: a collider added to a local Volume at runtime in a Player is ignored until `Volume.UpdateColliders()` is called.
- Conditions: always when judging Volume cost.
- Applies to: URP, HDRP; all platforms
- Unity 6.7: built in
- Implementation: call `volume.UpdateColliders()` after adding or removing colliders at runtime.
- Verify: compare `VolumeManager.Update` in Editor Play mode and in a Development Player.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/Volume.cs:142-165`; `.../Runtime/Volume/VolumeManager.cs:697-728`, `:797-820`, `:900-911`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:1652-1654`
- Overlaps: none found.

### CPU-F13: A custom effect must read its component from the stack and skip EnqueuePass when IsActive is false, because enqueued passes alone trigger depth, normal, motion and color work
- Topics: cpu, render-graph
- Claim: URP collects `ConfigureInput` flags and `requiresIntermediateTexture` from every pass in the active queue to decide depth and normal prepasses or copies, motion vectors, color copies and intermediate textures; a pass at AfterRenderingPostProcessing also changes how the final post and blit passes are recorded. A pass that is enqueued but returns early in `RecordRenderGraph` still causes those costs.
- Mechanism: `GetRenderPassInputs` and `HasPassesRequiringIntermediateTexture` iterate `activeRenderPassQueue`; nothing checks whether the pass will draw.
- Conditions: always gate in `AddRenderPasses`: no component, inactive component, or camera filtered out (CPU-F15) means no `EnqueuePass` and no `ConfigureInput`.
- Applies to: URP; all GPUs; all APIs
- Unity 6.7: custom implementation needed (pattern; URP's SSAO feature does it)
- Implementation: `var fx = VolumeManager.instance.stack.GetComponent<MyFx>(); if (fx == null || !fx.IsActive()) return; m_Pass.ConfigureInput(ScriptableRenderPassInput.Depth); renderer.EnqueuePass(m_Pass);`
- Verify: Frame Debugger or Render Graph Viewer with the effect at intensity 0: no extra Copy Depth, DepthNormals prepass or intermediate color texture.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderer.cs:627-640`, `:758-783`; `.../Runtime/UniversalRendererRenderGraph.cs:375`, `:894`, `:1676`; `.../Runtime/RendererFeatures/ScreenSpaceAmbientOcclusion.cs:233-290`
- Overlaps: `knowledge/rendering-engine/render-graph-principles.md` line 7 (unused passes are culled at compile): agrees; culling does not undo prepasses or intermediate textures requested through pass inputs, so gating must happen before EnqueuePass.

### CPU-F14: Default parameter values decide whether an effect runs with no Volume at all; URP's SSAO override defaults to active
- Topics: cpu
- Claim: The stack starts from default-constructed components plus default profiles, so `IsActive()` evaluates on those values when no scene Volume overrides them. URP's SSAO override defaults to Intensity 0.4, Radius 0.3, Falloff 100, so `IsActive()` is true and GTAO runs whenever the renderer feature is present, even without a Volume or with the override unticked.
- Mechanism: GTAOPass.Setup returns `ssaoVolume.IsActive()` = intensity > 0 and radius > 0 and falloff > 0.
- Conditions: custom components should default to an inactive value (intensity 0) so that adding the feature costs nothing until a Volume enables it. The 6.7 template from Assets > Create > Scripting > URP Post-process Volume Scripts declares `intensity = new ClampedFloatParameter(1f, 0f, 1f)` with `IsActive() => intensity > 0`, and the URP build step copies that default into the Default Volume Profile, so a template effect runs on every camera with no Volume despite the template's "outside the custom volume" skip comment. Change the default to 0. To disable SSAO on a tier, set its intensity to 0 in that tier's URP Asset Volume Profile or remove the feature from that tier's renderer.
- Applies to: URP; all GPUs
- Unity 6.7: built in (SSAO feature + volume override); custom pattern for own effects
- Implementation: `public ClampedFloatParameter intensity = new(0f, 0f, 1f); public bool IsActive() => intensity.value > 0f;`
- Verify: Frame Debugger shows no SSAO or custom passes with intensity 0 in the default profile and no scene Volume.
- Evidence: E4 (source and package template)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Overrides/ScreenSpaceAmbientOcclusionVolumeOverride.cs:247`, `:259`, `:283`, `:583`; `.../Runtime/Passes/ScreenSpaceAmbientOcclusion/GTAOPass.cs:324-329`; `.../Editor/RendererFeatures/NewPostProcessVolumeComponent.cs.txt:28-34`; `.../Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt:47-54`; manual https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/with-volume
- Overlaps: `knowledge/authoring/post-processing-grading.md` line 30 ("an inactive override still runs GTAO"): agrees; source gives the reason (default values make it active).

### CPU-F15: URP calls AddRenderPasses for every camera; per-camera filtering is the feature's job
- Topics: cpu
- Claim: `ScriptableRenderer.AddRenderPasses` calls every active feature for every camera the renderer draws: base, overlay, Scene view, preview and reflection cameras, and offscreen depth-only cameras. URP's own Full Screen Pass feature returns early for `CameraType.Preview`, `CameraType.Reflection` and offscreen depth textures; SSAO returns early for offscreen depth.
- Mechanism: only `ScriptableRendererFeature.isActive` is checked by the renderer. The camera's Post Processing toggle (`cameraData.postProcessEnabled`) is not applied to custom features automatically.
- Conditions: filter by `cameraData.cameraType`, `cameraData.renderType == CameraRenderType.Overlay` (when the effect should run once per stack), `cameraData.postProcessEnabled`, and `UniversalRenderer.IsOffscreenDepthTexture`. Keep Scene view if artists need to see the effect.
- Applies to: URP; all GPUs; all APIs
- Unity 6.7: custom implementation needed
- Implementation: `var cd = renderingData.cameraData; if (cd.cameraType is CameraType.Preview or CameraType.Reflection || !cd.postProcessEnabled) return;`
- Verify: Frame Debugger on a reflection probe bake or material preview shows no custom pass.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/ScriptableRenderer.cs:1201-1223`; `.../Runtime/RendererFeatures/FullScreenPassRendererFeature.cs:98-104`; `.../Runtime/FrameData/UniversalCameraData.cs:178`, `:231`, `:298-303`, `:541`
- Overlaps: none found.

### CPU-F16: ScriptableRendererFeature.Create runs on OnEnable, OnValidate and every renderer construction, while Dispose runs only on renderer disposal: Create must be idempotent
- Topics: cpu
- Claim: `Create()` is called from the feature's `OnEnable` and `OnValidate` (when URP is the active pipeline) and from the `ScriptableRenderer` constructor; `Dispose(bool)` is called from `ScriptableRenderer.Dispose`. Several Create calls can happen without a Dispose in between (asset load plus renderer build; each Inspector edit).
- Mechanism: a Create that does `m_Mat = CoreUtils.CreateEngineMaterial(shader)` unconditionally leaks the previous material (HideAndDontSave, CPU-F17) on every call; `new` pass objects only create garbage.
- Conditions: always.
- Applies to: URP; all platforms
- Unity 6.7: built in lifecycle; custom code must handle it
- Implementation: `public override void Create() { if (m_Mat == null) m_Mat = CoreUtils.CreateEngineMaterial(m_Shader); m_Pass ??= new MyPass(); }` and `protected override void Dispose(bool d) { CoreUtils.Destroy(m_Mat); m_Mat = null; }`
- Verify: Memory Profiler: material count stays constant after editing the feature in the Inspector repeatedly and switching quality levels.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/ScriptableRendererFeature.cs:50`, `:66-81`, `:122`; `.../Runtime/ScriptableRenderer.cs:517-560`
- Overlaps: none found.

### CPU-F17: CoreUtils.CreateEngineMaterial creates HideAndDontSave materials that only explicit destruction frees; the string overload needs the shader in the build
- Topics: cpu
- Claim: `CreateEngineMaterial(Shader)` returns `new Material(shader)` with `HideFlags.HideAndDontSave`; the string overload calls `Shader.Find` and logs an error and returns null when the shader is missing. `CoreUtils.Destroy` uses `Destroy` in Play mode and `DestroyImmediate` in Edit mode or when paused.
- Mechanism: HideAndDontSave objects survive scene unloads and are not collected by `Resources.UnloadUnusedAssets`. `Shader.Find` only finds shaders referenced by built content or in Always Included Shaders.
- Conditions: always pair creation with `CoreUtils.Destroy` in the feature's or pass's Dispose; serialize a `Shader` reference on the feature so the build includes it, instead of a string lookup.
- Applies to: URP, HDRP, custom SRP; all platforms
- Unity 6.7: built in (`CoreUtils.CreateEngineMaterial`, `CoreUtils.Destroy`)
- Implementation: `[SerializeField] Shader m_Shader;` on the feature; create in Create, destroy in Dispose.
- Verify: Memory Profiler, Material objects named after the shader with HideAndDontSave flags.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Utilities/CoreUtils.cs:1182-1216`, `:1336-1350`
- Overlaps: none found.

### CPU-F18: Create passes once: the ScriptableRenderPass constructor allocates a ProfilingSampler, and AddRenderPasses runs per camera per frame
- Topics: cpu
- Claim: The base `ScriptableRenderPass()` constructor creates `new ProfilingSampler(GetType().Name)`. A feature that constructs its pass in `AddRenderPasses` allocates a pass object, a sampler and a type-name string per camera per frame.
- Mechanism: managed allocations drive GC; samplers also register native profiler markers. URP's own features build passes in `Create`.
- Conditions: always; also avoid LINQ, string formatting and new lists in `AddRenderPasses`.
- Applies to: URP; all platforms
- Unity 6.7: built in
- Implementation: pass instance as a feature field created in Create; per-frame setup through a method that copies values.
- Verify: Profiler GC Alloc column under `AddRenderPasses` (URP sampler) is 0 B.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ScriptableRenderPass.cs:282-286`; `.../Runtime/ScriptableRenderer.cs:1201-1223`; `.../Runtime/RendererFeatures/FullScreenPassRendererFeature.cs:73-76`
- Overlaps: none found.

### CPU-F19: URP 17.7 has no SetupRenderPasses; the lifecycle is Create, OnCameraPreCull, AddRenderPasses, RecordRenderGraph, Dispose
- Topics: cpu, unity-compat
- Claim: `ScriptableRendererFeature` in URP 17.7 declares `Create`, `OnCameraPreCull`, `AddRenderPasses`, `SetActive`, `Dispose(bool)`; `SetupRenderPasses` (added in 2022 for Compatibility Mode render targets) no longer exists in the package. `ScriptableRenderPass` exposes `RecordRenderGraph`, `ConfigureInput`, `requiresIntermediateTexture` and `OnCameraCleanup`.
- Mechanism: Compatibility Mode was removed; render-target setup happens in `RecordRenderGraph`.
- Conditions: tutorials that override `SetupRenderPasses`, `Execute`, `OnCameraSetup` or `Configure` do not compile on 6.7; port the work into `RecordRenderGraph`.
- Applies to: URP 17.7
- Unity 6.7: built in
- Implementation: none.
- Verify: compile.
- Evidence: E4 (source and CHANGELOG grep: only the historical entry mentions SetupRenderPasses)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/ScriptableRendererFeature.cs:50-122`; `.../Runtime/Passes/ScriptableRenderPass.cs:207-315`; `.../CHANGELOG.md:874`
- Overlaps: `knowledge/rendering-engine/render-graph-principles.md`: no Compatibility Mode or SetupRenderPasses claim; nothing contradicts.

### CPU-F20: Render Graph reuses PassData and caches compilation by graph hash; use static render-function lambdas
- Topics: cpu, render-graph
- Claim: `AddRasterRenderPass<PassData>` takes pass objects and PassData from `RenderGraphObjectPool`, so PassData is reused across frames (fields not set every frame keep old values). With compilation caching (Graphics settings, on by default, recreates the pipeline when changed) the graph is hashed every frame and a cached compilation is reused when the hash matches; the cache keeps 20 graphs (least recently used replaced).
- Mechanism: the hash covers pass type, flags, attachments, resource descriptors and the render function's method (plus its target unless it is a compiler-generated closure or static). A capturing lambda or a method group (static or instance) passed to `SetRenderFunc` allocates a delegate every call (C# 9 in Unity; method-group caching arrived in C# 11); a non-capturing lambda is cached by the compiler, and the `static` modifier makes the compiler reject accidental captures.
- Conditions: alternating graph shapes (effect toggling every frame between several states) cycle through cache entries; more than 20 distinct shapes recompiles. Validity checks run in Editor and Development builds only, so profile Release.
- Applies to: URP, HDRP, custom SRP on Render Graph
- Unity 6.7: built in (Graphics > Render Graph > Enable Compilation Caching, Enable Validity Checks)
- Implementation: `builder.SetRenderFunc(static (PassData d, RasterGraphContext c) => Blitter.BlitTexture(c.cmd, d.src, Vector2.one, d.mat, 0));`
- Verify: Profiler GC Alloc under the pass's recording marker is 0 B; `ComputeHashRenderGraph` marker present, compile marker absent on steady frames.
- Evidence: E4 (source; delegate allocation behaviour is C# language behaviour, E1)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/RenderGraph/RenderGraph.cs:449-461`, `:1256`, `:1517`, `:1636-1646`; `.../Runtime/RenderGraph/RenderGraphPass.cs:453-520`, `:623-653`; `.../Runtime/RenderGraph/RenderGraphCompilationCache.cs:31-93`; `.../Runtime/RenderGraph/RenderGraphGlobalSettings.cs:52-68`; `.../Runtime/Utilities/HashFNV1A32.cs:158-185`; `.../Runtime/RenderGraph/IRenderGraphPassData.cs:5-30`
- Overlaps: `knowledge/rendering-engine/render-graph-principles.md` line 7 (compile step, culling): agrees; it does not mention compilation caching, PassData pooling or delegate allocation.

### CPU-F21: URP rebuilds the color-grading LUT every frame for every post-processing camera; HDRP skips the rebuild when a grading state hash is unchanged
- Topics: cpu, color
- Claim: URP records the LUT builder pass whenever the camera and renderer have post-processing on, into a transient Render Graph texture with pass culling disabled; only XR quad-view inner passes reuse the outer pass's LUT. HDRP hashes the grading components with `VolumeComponent.GetStateHash()` and rebuilds only on change.
- Mechanism: per frame per camera: one LUT pass recording (CPU) and one small LUT render (GPU: lutSize² x lutSize texels). `GetStateHash` is public, so a custom effect can cache derived data (curves, kernels, LUTs) the same way.
- Conditions: URP cost multiplies with cameras that have Post Processing enabled; disable it on cameras that do not need grading. A URP-side cache needs a custom pipeline change; not available as a setting.
- Applies to: URP (rebuild every frame), HDRP (hash cache); all GPUs
- Unity 6.7: URP unavailable as setting; HDRP built in; custom effects can use `GetStateHash`
- Implementation: custom effect: `int h = fx.GetStateHash(); if (h != m_LastHash) { Rebuild(); m_LastHash = h; }`
- Verify: Frame Debugger / Render Graph Viewer shows `ColorGradingLUT` per camera per frame (URP).
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/ColorGradingLutPass.cs:252-327`; `.../Runtime/UniversalRendererRenderGraph.cs:1092-1095`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs:431-452`, `:5466-5471`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeComponent.cs:357-362`
- Overlaps: URR covers the LUT pass internals; no existing knowledge claim.

### CPU-F22: URP's uber pass resets and re-enables string keywords on its material every frame; the expensive part of keyword changes is new variants, not the call
- Topics: cpu, uber
- Claim: Inside its render function UberPost sets `material.shaderKeywords = null` and re-enables the needed keywords with string `EnableKeyword` calls every frame; property IDs are cached as `static readonly int` from `Shader.PropertyToID`.
- Mechanism: the per-frame keyword calls are small CPU work on one material; a keyword set the build or session has not used yet needs a variant load and, on Vulkan, Metal and Direct3D 12, a pipeline state creation at first draw (CPU-F26, CPU-F27).
- Conditions: custom effects can follow the same pattern but should prefer `LocalKeyword` or `Material.SetKeyword` with cached keywords (CPU-F28), and must make sure every keyword combination they can reach is in the build (CPU-F23, CPU-F29) and warmed (CPU-F27).
- Applies to: URP; all APIs
- Unity 6.7: built in (URP code); pattern for custom code
- Implementation: cache `static readonly int k_Intensity = Shader.PropertyToID("_Intensity");`.
- Verify: Profiler `Shader.CreateGPUProgram` / `GraphicsPipelineImpl` markers on first enable of an effect.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Passes/PostProcess/UberPostProcessPass.cs:236-295`, `:733-745`
- Overlaps: URR covers Uber keywords; `knowledge/rendering-engine/shader-build-settings.md` (variant types): consistent.

### CPU-F23: "Strip Unused Post Processing Variants And Resources" decides from Volume Profile assets under Assets/, so effects enabled only at runtime lose their Uber variants
- Topics: cpu, uber, unity-compat
- Claim: With the setting on (off by default; Project Settings > Graphics > URP; URP's own Project Auditor analyzer recommends turning it on), the build scans every VolumeProfile asset whose path starts with `Assets` and keeps the Uber and effect-shader variants only for components whose `IsActive()` is true in some asset (lens distortion, chromatic aberration, bloom LQ/HQ with or without dirt, tonemapping, film grain, depth of field, camera motion blur, Panini). Scene usage is not considered; film-grain textures are stripped too.
- Mechanism: profiles created or populated by script, profiles in packages, or overrides whose asset value is inactive (intensity 0) and raised only at runtime (damage chromatic aberration, pause-menu DoF) leave their keyword variants stripped; at runtime Unity falls back to the closest variant, so the effect silently does not render.
- Conditions: helps build time and shader memory when the profile assets fully describe what can ever run. Hurts any runtime-driven effect. Keep it off, or keep one "capability" profile asset in Assets with every runtime effect active.
- Applies to: URP; all platforms
- Unity 6.7: built in (`URPShaderStrippingSetting.stripUnusedPostProcessingVariants`)
- Implementation: a never-used `PostFxCapabilities.asset` profile with each runtime effect set to a non-zero value.
- Verify: build with "Log shader compilation" or the shader stripping report; check `_CHROMATIC_ABERRATION`, `_BLOOM_*`, `_FILM_GRAIN` Uber variants exist; test the runtime trigger in a Player.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Editor/ShaderBuildPreprocessor.cs:86-103`, `:298-304`, `:422-492`; `.../Editor/ShaderScriptableStripper.cs:377-440`; `.../Runtime/Settings/URPShaderStrippingSetting.cs:57-59`; `.../Editor/Tools/Project Auditor/ShaderStrippingSettingsAnalyzer.cs:18`
- Overlaps: URS covers the Uber keyword list; `knowledge/rendering-engine/shader-build-settings.md`: no mention of this setting.

### CPU-F24: Switching to a quality level with another URP Asset rebuilds the whole pipeline; changing values on the active asset does not
- Topics: cpu, unity-compat
- Claim: `UniversalRenderPipelineAsset.CreatePipeline` destroys the asset's renderers, constructs a new `UniversalRenderPipeline` (which calls `VolumeManager.Initialize`) and creates every renderer in the asset's renderer list, each of which calls `Create()` on all its features; the old pipeline's Dispose deinitialises the VolumeManager and disposes all stacks. The manual: Quality and URP Asset changes at runtime "cause a temporary but significant performance impact" and belong on loading screens or static menus.
- Mechanism: costs include CreateInstance plus reflection for every Volume component type twice (default state and default stack), all renderer internal passes and materials, feature materials, render-target reallocation and possibly first-use variant and PSO work for the new tier's keyword set. Via Scripting camera stacks become invalid and URP rebuilds and re-evaluates them on the next render.
- Conditions: a settings menu that applies a tier change should do it behind a fade; repeated toggling leaks materials if features are not idempotent (CPU-F16).
- Applies to: URP; all platforms
- Unity 6.7: built in (`QualitySettings.SetQualityLevel`, `QualitySettings.renderPipeline`)
- Implementation: apply tier changes once at startup or behind a loading overlay; warm PSOs per tier (CPU-F27).
- Verify: Profiler frame of the switch: `VolumeManager.Initialize`, renderer creation, `Shader.CreateGPUProgram`.
- Evidence: E4 (source); E1 (manual statement)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/Data/UniversalRenderPipelineAsset.cs:823-847`, `:849-899`; `.../Runtime/UniversalRenderPipeline.cs:440-441`, `:539-579`, `:1658-1668`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Volume/VolumeManager.cs:260-315`; manual https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/urp-quality-settings/quality-settings-through-code
- Overlaps: `knowledge/rendering-engine/quality-tiers.md` line 3 (SetQualityLevel with a tier table): agrees; it does not mention the rebuild cost or loading-screen timing.

### CPU-F25: Toggle a renderer feature at runtime with SetActive (a per-frame flag), not by editing the renderer data, which rebuilds the renderer
- Topics: cpu
- Claim: `ScriptableRendererFeature.SetActive(false)` makes the renderer skip `OnCameraPreCull` and `AddRenderPasses` for it from the next camera on. `ScriptableRendererData.SetDirty()` (also triggered by `OnEnable`/`OnValidate` of the data) marks the renderer invalid; the next `GetRenderer` disposes it and constructs a new one, re-running Create on every feature and recreating URP's internal passes.
- Mechanism: SetActive writes a serialized field on the feature asset, so in the Editor the change persists after Play mode. Gating inside `AddRenderPasses` on the Volume component (CPU-F13) achieves the same skip without touching assets.
- Conditions: SetActive suits tier or settings toggles; Volume gating suits gameplay-driven effects; never call SetDirty per frame.
- Applies to: URP; all platforms
- Unity 6.7: built in
- Implementation: `if (data.TryGetRendererFeature(out MyFeature f)) f.SetActive(enabled);` once on a settings change.
- Verify: Profiler: no renderer construction or feature Create markers on frames after a toggle.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/ScriptableRendererFeature.cs:102-105`; `.../Runtime/ScriptableRenderer.cs:1183-1215`; `.../Runtime/ScriptableRendererData.cs:59-68`, `:73-75`, `:113-116`; `.../Runtime/Data/UniversalRenderPipelineAsset.cs:934-960`
- Overlaps: none found.

### CPU-F26: A post effect first enabled mid-game pays variant upload and PSO creation on that frame
- Topics: cpu, platform
- Claim: Unity loads compiled variants into CPU memory with the scene, but the driver builds the GPU version the first time a variant is drawn; on Vulkan, Direct3D 12 and Metal the shader is compiled as part of PSO creation, so each new variant plus render state combination stalls once. Post effects that switch on later (hit flash keyword, pause DoF, cutscene film grain) and keyword combinations of the Uber shader hit this on first use.
- Mechanism: per new Uber keyword combination a new variant; per new target format, MSAA or blend state a new PSO. The driver caches PSOs to disk afterwards, but driver or OS updates invalidate that cache.
- Conditions: worst on mobile and on first run after install; invisible on a warmed development machine.
- Applies to: URP, HDRP, Built-in; Vulkan, Direct3D 12, Metal (PSO); all APIs (variant upload)
- Unity 6.7: built in markers; warm-up needed (CPU-F27)
- Implementation: enable each runtime effect once during loading behind a fade, or warm traced PSOs.
- Verify: Profiler markers `Shader.CreateGPUProgram` and `CreateGraphicsGraphicsPipelineImpl` on the first frame the effect turns on.
- Evidence: E1 (Unity 6.7 manual)
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-loading ; https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-pso-trace-warming/shader-prewarm
- Overlaps: `knowledge/rendering-engine/startup-scene-transitions.md` line 22 (PSO tracing; marker `GraphicsPipelineImpl`): agrees; the 6.7 manual names the marker `CreateGraphicsGraphicsPipelineImpl`, so search for the substring.

### CPU-F27: Warm post-processing PSOs with a GraphicsStateCollection traced per graphics API, platform and quality level, exercising every effect state
- Topics: cpu, platform, measurement
- Claim: Trace in a Development build (`BeginTrace` at startup, `EndTrace` at shutdown, `SaveToFile` or `SendToEditor`), one collection per graphics API and build platform; collections record `qualityLevelName`. Warm during loading with `WarmUp` or `WarmUpProgressively` (returns a JobHandle); `traceCacheMisses` records what the warm-up missed into `cacheMissCollection`. Graphics settings can trace or warm automatically around the first scene. On Direct3D 11, OpenGL, GLES and WebGL, `WarmUp` falls back to ShaderVariantCollection warm-up; `ShaderVariantCollection.WarmUp`, `Shader.WarmupAllShaders` and `ShaderWarmup` are not recommended on Vulkan, Direct3D 12 and Metal because they can create wrong PSOs.
- Mechanism: a PSO is variant plus graphics state, so a trace only contains the post states it saw: each tier's URP Asset (HDR precision, MSAA, render scale and upscaler change formats and passes), each runtime effect on and off, and each camera configuration must be played during the trace. Release builds cannot trace; `VariantsUploadedToGpuLastFrame` lists variants uploaded per frame there.
- Conditions: re-trace after changing post shaders or URP settings (the manual warns collections can miss new PSOs after shader changes).
- Applies to: URP, HDRP, Built-in; Vulkan, Direct3D 12, Metal (full PSO warm-up); legacy APIs (variant warm-up only)
- Unity 6.7: built in (`GraphicsStateCollection`, Graphics settings > Shader loading)
- Implementation: a trace scene or test route that toggles every runtime effect and every tier; warm progressively on the loading screen.
- Verify: no `CreateGraphicsGraphicsPipelineImpl` during gameplay in a fresh-install Player; `cacheMissCollection` empty.
- Evidence: E1 (Unity 6.7 manual and API reference)
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-pso-trace-warming/shader-pso-trace ; https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-pso-trace-warming/shader-prewarm ; https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-prewarm-other ; https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/rendering/graphicsstatecollection
- Overlaps: `knowledge/rendering-engine/startup-scene-transitions.md` lines 20 and 22: agrees on PSO tracing; line 20 recommends `ShaderVariantCollection.WarmUp`, which the 6.7 manual advises against on Vulkan, Direct3D 12 and Metal. Flag for an update.

### CPU-F28: Cache shader property IDs and LocalKeywords; create global keywords during loading
- Topics: cpu
- Claim: `Shader.PropertyToID` IDs are stable for the whole run (not across runs) and are more efficient than strings for material and MaterialPropertyBlock setters. Creating a new GlobalKeyword updates the global-to-local keyword mapping of all loaded shaders, which the manual calls CPU-intensive; create them while loading. A `LocalKeyword` belongs to one Shader instance; `Material.SetKeyword` with a keyword absent from the shader's keyword space does nothing.
- Mechanism: string setters hash the name per call. `CoreUtils.SetKeyword(CommandBuffer, ComputeShader, string, bool)` constructs a `LocalKeyword` from the string on every call, so per-frame compute keywords should use a cached `LocalKeyword` with `cmd.EnableKeyword`/`DisableKeyword`.
- Conditions: always for per-frame code; one-off setup code may use strings.
- Applies to: URP, HDRP, Built-in; all platforms
- Unity 6.7: built in (`Shader.PropertyToID`, `LocalKeyword`, `Material.SetKeyword`, `GlobalKeyword.Create`)
- Implementation: `static readonly int k_Params = Shader.PropertyToID("_Params"); LocalKeyword m_Hq; void Init(Material m) => m_Hq = new LocalKeyword(m.shader, "_HQ");`
- Verify: Profiler deep profile of the pass setup; no string hashing per frame.
- Evidence: E1 (API reference and manual); E4 for CoreUtils
- Sources: https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/shader/propertytoid ; https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom/shader-writing/sl-multiple-program-variants/shader-keywords-scripts ; https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/rendering/localkeyword ; https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/material/setkeyword ; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Utilities/CoreUtils.cs:1264-1271`
- Overlaps: `knowledge/` code-standards rules may already require cached IDs; consistent.

### CPU-F29: Keywords a custom post shader toggles from C# must be multi_compile or dynamic_branch, not shader_feature; per-frame toggles fit a uniform or a skipped pass better than a keyword
- Topics: cpu, uber
- Claim: The 6.7 manual: `shader_feature` compiles only keyword combinations used by materials in the build; "If you need to use a C# script to make the shader branch at runtime, use `multi_compile`"; `dynamic_branch` keeps one program and sends each keyword's 0/1 state per draw. Post materials made with `CoreUtils.CreateEngineMaterial` at runtime are not build materials, so their `shader_feature` combinations other than the default are stripped and Unity picks the closest variant.
- Mechanism: a keyword switch selects another variant (first use stalls, CPU-F26); a float property change does not. A full-screen pass is one or a few draws, so the per-draw keyword uniform of `dynamic_branch` is negligible on the CPU, and the branch is uniform across all pixels; the GPU still reserves registers for the costlier side.
- Conditions: tier choices fixed at load: keywords (strip what a tier never uses). Gameplay toggles several times per second: a uniform intensity, or skip the pass entirely when inactive (CPU-F13). `dynamic_branch` suits fast GPUs with symmetric branches; test on mobile.
- Applies to: URP, HDRP, Built-in; all GPUs (dynamic branching cost varies)
- Unity 6.7: built in (pragmas `multi_compile_local`, `shader_feature_local`, `dynamic_branch_local`)
- Implementation: `#pragma multi_compile_local_fragment _ _MYFX_HQ` for a keyword set from C#.
- Verify: Player test of every keyword path; Frame Debugger shows the expected keywords on the draw.
- Evidence: E1 (Unity 6.7 manual)
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom/shader-writing/sl-multiple-program-variants/shader-conditionals-choose-a-type ; https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom/shader-writing/sl-multiple-program-variants/declare ; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/Runtime/Utilities/CoreUtils.cs:1203-1216`
- Overlaps: `knowledge/rendering-engine/shader-build-settings.md` line 5 (dynamic_branch and shader_feature behaviour): agrees; adds the runtime-material implication. Shader-level branch cost: `origin/shader-gpu-knowledge:knowledge/shaders/` topics.

### CPU-F30: Turning off a camera's Post Processing skips URP's post and LUT passes but not its Volume update; the stack also drives SSAO, SSR, fog and lighting
- Topics: cpu
- Claim: `UpdateVolumeFramework` runs for every rendered camera regardless of the camera's Post Processing toggle; only the post passes and the LUT pass check `cameraData.postProcessEnabled`. In URP 17.7 the same stack is read by SSAO, SSR, volumetric fog, Surface Cache GI, forward lights and exposure, not only by post-processing.
- Mechanism: the update decision depends only on camera type and Volume Update Mode.
- Conditions: a secondary camera with post off still pays the Volume update; set it to Via Scripting, or give it a Volume Mask with no Volumes (it then still resets and blends globals on its layers only). Freezing a camera's stack with Via Scripting also freezes SSAO, fog and the other stack-driven features for it.
- Applies to: URP; all platforms
- Unity 6.7: built in
- Implementation: secondary camera: Volume Update Mode Via Scripting, call `UpdateVolumeStack()` when its look must change.
- Verify: Profiler `UpdateVolumeFramework` count versus number of cameras with post on.
- Evidence: E4 (source)
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipeline.cs:1640-1688`; `.../Runtime/UniversalRendererRenderGraph.cs:1092`; `.../Runtime/RendererFeatures/ScreenSpaceAmbientOcclusion.cs:247`; `.../Runtime/RendererFeatures/Fog/VolumetricFogRendererFeature.cs:61`; `.../Runtime/RendererFeatures/ScreenSpaceReflectionRendererFeature/ScreenSpaceReflectionRendererFeature.cs:63`; `.../Runtime/ForwardLights.cs:659`, `:767`; `.../Runtime/Passes/ExposurePass.cs:45`
- Overlaps: none found.

## Rejected
- "Override `SetupRenderPasses` to set up render targets for a post effect" (task prompt and older tutorials): the method does not exist in URP 17.7 (CPU-F19).
- "Changing parameters is cheaper than animating Volume weight" (and the reverse): both cost the same per frame because the stack is fully re-blended every frame anyway (CPU-F02); the real difference is that weight on a dedicated Volume avoids cloning a profile (CPU-F09).
- "Default volumes are evaluated at scene load" (6.7 manual wording): source shows evaluation at pipeline construction and on explicit Set*/OnVolumeProfileChanged calls, not on scene load as such (CPU-F07); kept as a wording flag, not a contradiction of the cost advice.
- "Blend Distance costs extra per frame": rejected; the per-frame cost comes from the collider query that runs for every local Volume in the mask, whatever the Blend Distance (CPU-F03).

## Open questions
- Does a Player release variants and PSOs of a post shader when its HideAndDontSave material is destroyed during a quality switch, causing a second first-use stall afterwards? The manual says variants unload when no object references them; not measured.
- Real per-camera cost of `VolumeManager.Update` with N local Volumes on mobile CPUs: no measurement available (needs E5 probe: Volumes x cameras x colliders).
- Per-frame CPU cost of URP's string-keyword reset in UberPost versus a cached-LocalKeyword path: unmeasured.
- `VolumeManager.OnVolumeComponentChanged` builds its default-profile list as `{ globalDefaultProfile, globalDefaultProfile }` (core 17.7 `VolumeManager.cs:375`), so edits to a component of the quality default profile in the Editor do not trigger `EvaluateVolumeDefaultState` through this path (the profile-level `OnVolumeProfileChanged` still checks the quality profile). Editor-only; candidate bug report, unverified in the Editor.

- The 6.7 URP post-process template's `Dispose(bool)` calls `m_FullScreenPass.Dispose()` without a null check although `Create` leaves the pass null when no material is set (`NewPostProcessRendererFeature.cs.txt:36-37`, `:68-72`); `ScriptableRenderer.Dispose` catches and logs the exception. Candidate bug report together with the template's active-by-default intensity (CPU-F14).
- Manual page "Custom post-processing with Volume support" (6.7) shows an inverted snippet (`if (myVolume == null || !myVolume.IsActive()) s_SharedPropertyBlock.SetFloat(...)`), which dereferences null; the generated template has the correct early return. Candidate docs report.

## Discovered sources
- Manual, Introduction to PSO tracing and warming: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-pso-trace-warming/shader-pso-introduction (not read; PRF or a later pass)
- Manual, PSO tracing and warming example: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter/shader-pso-trace-warming/shader-pso-example (not read)
- Manual, Change URP Asset settings at runtime (6.7 section of urp-quality-settings): which asset properties are cheap to change (not read)
- Unity Discussions, GraphicsStateCollection tracing and warmup in Unity 6: https://discussions.unity.com/t/prevent-shader-compilation-stutters-with-pso-tracing-in-unity-6/951031 (community; not read)
