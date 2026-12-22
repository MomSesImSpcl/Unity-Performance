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
