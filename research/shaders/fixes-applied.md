# Fixes applied to existing topics (outside knowledge/shaders/)

One line per fix candidate from open-questions.md and audit.md section 4. Line numbers are those before the edit. "Verified" names the 6.7 manual page or 17.7.0 source re-read for this pass.

- rendering-engine/gpu-load.md L3 "biggest lever": fixed, now conditioned on fill-rate or bandwidth-bound; ranking word "frontier" dropped (audit 4; measurement/cpu-vs-gpu-bound.md L14).
- gpu-load.md L4 "number-one GPU killer": fixed, now "costs fill rate per layer" (MOB-F12).
- gpu-load.md L5 per vertex or LUT: fixed, now only when ALU-bound for long math; no link, 9 B left in the file (NUM-F32, NUM-F33).
- gpu-load.md L5 "Prefer shader_feature": fixed, `multi_compile` only for runtime-toggled keywords (U67-F14; authoring/shaders-shader-graph.md L18).
- gpu-load.md L13 "blend results instead of branching": fixed, now "a Branch node computes both inputs" (UGS-F20, verified BranchNode.cs and Branch-Node.md 17.7.0; HLC overlap note).
- gpu-load.md L15 async compute [console]: fixed, tagged [D3D12] [console], condition "load different units" replaces "wavefronts sit idle" (U67-F09, verified SystemInfo-supportsAsyncCompute 6.7; DSK-F27).
- gpu-load.md L6 "at most one realtime main light": left, no finding covers it.
- gpu-load.md L14 and platforms/console.md L28-29 tessellation, geometry: left, no finding gives a cost source (U67-F27 covers API support only).
- platforms/console.md L30 occupancy: fixed, raise only for memory-latency stalls, no help for ALU-bound work; link to desktop GPUs topic (DSK-F02).
- console.md L31 async compute: fixed, condition and "keep measured wins" added (DSK-F27).
- authoring/shaders-recipes.md L28 alpha clip: fixed, the draw loses its own early depth write and HSR, earlier opaques still reject it; link to tile-based shaders (MOB-F11, NUM-F29).
- rendering-engine/gpu-resident-drawer-conditions.md L7 depth priming: fixed, limited to non-tiled GPUs (MOB-F10; verified UniversalRendererRenderGraph.cs IsDepthPrimingEnabledRenderGraph 17.7.0: Auto off on Android, iOS, tvOS, Embedded Linux; never with MSAA, deferred, WebGL2).
- gpu-resident-drawer-conditions.md L13 bounding sphere: fixed, oriented box by default, sphere is the legacy Rendering Debugger option; line notes the manual still says sphere (UGS-F17; verified DebugDisplayGPUResidentDrawer.cs 17.7.0; 6.7 gpu-culling page fetched, still says sphere). To fit 3,584 B, L5, L6 and L9 were reworded (L9 points to the Prerequisites link instead of repeating it); no fact dropped.
- rendering-engine/startup-scene-transitions.md L22 marker: fixed, `Shader.CreateGPUProgram`, `CreateGraphicsGraphicsPipelineImpl` (U67-F13; verified 6.7 manual shader-prewarm).
- measurement/profiling-tools.md L26 Intel GPA: fixed, marked end of life, 2025.1 final (PRF-F20; vendor page not re-fetched).
- rendering-engine/shader-build-settings.md L9 DXC: fixed, link to the per-API compile path (FXC plus HLSLcc) topic; L7 and L8 reworded to fit (HLC-F01, U67-F02; verified 6.7 manual shader-compilation and shader-dxc-compiler).
- shader-build-settings.md L6 "30% to 70%": left, Unity's own measured figure, attributed and "varying by project".
- authoring/shaders-shader-graph.md L18: fixed, doubling only under Shader Feature or Multi Compile definitions, Dynamic Branch adds none; Branch node skips no work; link to Shader Graph performance (UGS-F20, UGS-F21; verified Keywords-reference.md 17.7.0).
- shaders-shader-graph.md L8 "Unlit ... cheapest": fixed, ranking removed, cost is the graph's own nodes (audit 4).
- rendering-engine/urp-settings.md L12 framebuffer fetch: fixed, DirectX 12 on Windows on Arm only (U67-F22; verified 6.7 manual UsingDX11GL3Features). No room for the extra source URL.
- urp-settings.md L7 "does not run on Deferred (Unity 6.0)": fixed, needs Forward+ or Deferred+ (U67-F15; verified 6.7 render-pipelines-feature-comparison).
- rendering-engine/urp-tile-vrs-depth-fetch.md L7 MSAA store: fixed, marked a Tile-Only limit, tilers otherwise resolve on tile; link to tile-based passes (MOB-F06; 6.7 on-tile-rendering page fetched, lists MSAA under features to avoid).
- platforms/mobile.md L33 "compute shaders, which many mobile GPUs lack": fixed, VFX Graph needs compute plus vertex-stage compute buffers and does not support OpenGL ES (U67-F17; verified com.unity.visualeffectgraph 17.7.0 Documentation~/System-Requirements.md).
- mobile.md L14 Forward+ for GPU Resident Drawer: left, already fixed on kn67-followup; editing here would conflict.
- platforms/xr-multiview-tiles.md L13 memoryless: fixed, Render Graph sets memoryless itself for graph-created, non-global textures within one native pass (MOB-F03; verified NativePassCompiler.cs DetectMemoryLessResources 17.7.0).
- xr-multiview-tiles.md L22 and xr-shaders.md L22 cite 6000.6: left, fixed on kn67-followup.
- platforms/xr-shaders.md L7 `UnityObjectToClipPos` vs authoring/shaders-urp-hlsl.md L19: fixed in xr-shaders (Built-In vs URP function); shaders-urp-hlsl.md already right (audit 4; verified 6.7 manual SinglePassInstancing: example is a Built-In CGPROGRAM shader).
- vfx/vfx-data-assets-hlsl.md L29 "Vulkan or GLES3": fixed, GLES3 removed, VFX Graph 17.7 has no OpenGL ES support; source URL added (U67-F17; System-Requirements.md 17.7.0).
- vfx/compute-particles-baked-vertex-animation.md L14 XorShift: fixed, hash the seed first; link to procedural math (NUM-F07, NUM-F08; Random.hlsl 17.7.0 has `Hash`, `XorShift`).
- compute-particles-baked-vertex-animation.md L25 power of two: fixed, holds only with masks and shifts; link to arithmetic (HLC-F14).
- ui/ui-gpu-cost.md L3, L5: left, no finding covers UI GPU cost.
- rendering-engine/render-bottleneck-causes.md L5: left, hedged ("usually") 6.7 manual statement.
- vfx/particles-vfx.md L25 "about four times cheaper": left, no finding covers it; needs an HDRP source.
- rendering-engine/draw-call-method-choice.md L12 "about 256 vertices": left, attributed to Unity with "depends on the GPU".
- Version labels (urp-features skeleton, raymarch-noise, gpu-load STP "Unity 6", VRS "6.1"): left, they mark the introducing version.
- Duplicates in audit 4 (half precision, VRS platforms, tessellation and async, Graphics Jobs Split, Falloff keyword, ASTC/ETC2): left, they agree.
- gpu-load.md L13 "Unified" vs manual "Uniform": left, the 6.7 Player settings page says Unified (reviewer, 4274c75).

Content preservation: three hash-locked gpu-load.md lines changed (L3, L4, L5); evals/content-preservation.json updated 7d8092e9b7b85788 to b2db13adc10bcd5d, 264303ef8e21ce89 to e9690220a076daa3, ce226a7e050a2549 to 28a4252426e6250f.

## Probe and gap fold

One line per edit from findings/PRB.md (E4, Unity 6000.7.1f1) and findings/GAP.md. Line numbers are those before the edit. No hash-locked line changed; evals/content-preservation.json untouched.

- shaders/shader-graph-performance.md L7 Branch node: compiled D3D11 and GLES3 keep both fetches (PRB-F02).
- shader-graph-performance.md L8 Allow Definition Override: under Shader Feature or Multi Compile the keyword becomes a constant and FXC/HLSLcc drop the dead side, only compile time grows; turn it off to block Dynamic Branch overrides or for side-effecting nodes (PRB-F03). L5 link labels, L7 example, L11, L12 reworded to fit; no fact dropped.
- authoring/shaders-shader-graph.md L18: left, agrees (PRB-F02, PRB-F03).
- shaders/hlsl-precision.md L7: `half` mapped only by Core RP `Common.hlsl` or `HLSLSupport.cginc` (bare `HLSLPROGRAM` stays 32-bit), WebGPU `f32` under both models, D3D12 on FXC by default; WebGPU removed from the `min16float` list (PRB-F01). 16-bit manual URL replaced by the docs.unity3d.com form of the same page; L3, L5, L10 reworded to fit.
- shaders/gpu-desktop-architectures.md L14: Unified needs the Core RP include, never on WebGPU; D3D12 compiles with FXC by default (PRB-F01).
- shaders/gpu-tile-based-shaders.md L11: mobile `min16float` only via Core RP or HLSLSupport; bare `HLSLPROGRAM` and WebGPU 32-bit (PRB-F01).
- shaders/unity-shader-features.md Min precision row: via Core RP, all but WebGPU (PRB-F01); Wave ops bullet: a fragment wave variant was not sent to DXC (PRB-F06). Header links, Open when, wave row reworded to fit.
- rendering-engine/shader-graph-compile-log.md L10: WebGPU stays 32-bit under either model (PRB-F01).
- rendering-engine/gpu-load.md L13: left, Shader Graph includes Core RP, so the desktop statement holds (PRB-F01).
- shaders/hlsl-control-flow.md L8: FXC obeys `[branch]`/`[flatten]` (`[flatten]` gives `movc`), HLSLcc targets inherit it; DXC keeps the branch and passes `dx.controlflow.hints` (PRB-F04); replaces the "public HLSLcc source" attribution. L7, L9, L11, L13 reworded to fit.
- shaders/shader-correctness.md L7: `UNITY_OUT_OF_BOUNDS_BRANCH` keeps the read guarded on Metal and GLES3, Vulkan unverified (PRB-F05). L5 link labels shortened.
- shaders/wave-intrinsics.md L7: a fragment wave variant was not sent to DXC (PRB-F06). L3, L9, L12, Sources reworded to fit.
- shaders/unity-shader-compatibility.md L11: no on-variant on D3D11 or WebGPU; wave keywords reach DXC in compute only (PRB-F06). L5 link labels shortened.
- shaders/gpu-memory-layout.md L8: default HLSLcc path reads D3D offsets; `use_dxc` on GLES3 emits plain std430, `{float; float3}` takes 32 bytes (compiled only, no GPU read) (PRB-F07). L12 groupshared-bank clause moved to compute-groupshared.md; L3, L5 reworded.
- shaders/gpu-sorting.md L10 "pad, or test first": replaced by the confirmed condition (odd counts, non-power-of-two counts above 2048; GTX 1080 Ti, D3D12) and padding with key 0 plus the padded count (PRB-F08). L5, L11, L14 reworded.
- platforms/web-graphics.md: new bullet, known 6.7 issue: the GPU occlusion depth-pyramid kernel has no `workgroupBarrier()` in its WGSL; no workaround, compare against D3D12 (PRB-F09). Source added.
- shaders/compute-sync-atomics.md: split for room; groupshared and bank-conflict bullets moved to the new shaders/compute-groupshared.md (links both ways). `globallycoherent`: HLSLcc's Metal output has no coherence qualifier (GAP-F09); 64-bit atomics need DXC and `#pragma require`, none on WebGPU (GAP-F07). HLSLcc source added.
- shaders/compute-groupshared.md (new): groupshared limits per API (D3D 32 KB; Vulkan, WebGPU, A9/A10 16 KB; A8 16,352 B), no Unity query, 512 threads on A8 to A10 (GAP-F05).
- shaders/INDEX.md: compute-groupshared line added, sync line updated; five descriptions shortened to stay within 2,560 B.
- shaders/gpu-desktop-architectures.md L13: LDS link now points to compute-groupshared.md (split).
- shaders/shader-verification.md L9: OpenGL needs Player > OpenGL: Profiler GPU Recorders (GAP-F15). L5 labels, L9, L11, recorder URL (docs.unity3d.com form) shortened.
- measurement/frame-timing-manager.md L6: the OpenGL recorder setting turns off the GPU Profiler module (GAP-F15).
- shaders/wave-intrinsics.md L8 `computeSubGroupSize`: left, agrees (GAP-F06). compute-dispatch.md: left, no line states a PRB or GAP fact.
- Not edited (outside this commit's scope): README.md "425 topic files" (now 426) and MIGRATION.md "27 topics" (now 28) after the split; hooks/authoring-areas.cjs compute area does not list compute-groupshared.md.
