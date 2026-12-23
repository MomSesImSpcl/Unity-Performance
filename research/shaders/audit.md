# Audit: existing shader and GPU knowledge

Local reading only, 2026-12-22. Paths are under `knowledge/` unless noted. `*` = file is also edited by
`origin/kn67-followup` (`git diff --stat origin/main origin/kn67-followup -- knowledge`).
"6.7" = cites the 6000.7 manual or scripting reference.

## 1. Inventory

| File | Bytes | Shader/GPU claims | Sources |
| :- | -: | :- | :- |
| authoring/shaders-urp-hlsl | 2661 | URP pass skeleton, UnityPerMaterial, shadow/depth passes, falloff and GI keywords, Built-In port | ebook "urp p94-104"; 6.7 |
| authoring/shaders-shader-graph | 2381 | graph types, depth/stencil override, Custom Function, keywords | ebook page refs |
| authoring/shaders-recipes | 3308 | outline, toon, rim, dissolve (early depth), vertex motion (bounds) | ebook page refs |
| authoring/shaders-water-refraction | 2940 | refraction, depth fade, flow maps, noise ALU | ebook page refs |
| authoring/shaders-urp-features | 3567 | full-screen pass, stencil, render graph skeleton | ebook page refs |
| authoring/shaders-decals-materials | 3032 | decals, variants, MPB and SRP Batcher | ebook page refs |
| authoring/shaders-raymarch-noise | 3277 | ray-march loop cost, fBm, GLSL port | Unity ebook (Unity 6) |
| rendering-engine/gpu-load | 3582 | resolution, overdraw, variants, lighting, AA, half, tessellation, async, VRS | none |
| rendering-engine/gpu-resident-drawer-conditions | 3579 | GRD GPU cost, overdraw, occlusion culling, skip list | 6.7 |
| rendering-engine/gpu-resident-drawer-analysis* | 2458 | GRD coverage tools | 6.7 |
| rendering-engine/instancing-gpu-driven* | 3019 | procedural instancing, dispatch sizing, buffer sharing | 6.7 (grass figures: hardware named) |
| rendering-engine/shader-build-settings | 3562 | dynamic_branch, keyword types, Fast Build, opt level, DXC, stripping | 6.7 |
| rendering-engine/shader-graph-compile-log* | 2935 | graph tips, half/min16float, variant and memory log | ebook + 6.7 |
| rendering-engine/render-bottleneck-causes | 2104 | fill, bandwidth, vertex causes | 6.7 |
| rendering-engine/overdraw-render-queue | 1473 | queues, sort order, overdraw views | ebook |
| rendering-engine/urp-tile-vrs-depth-fetch | 3439 | Tile-Only, VRS, depth input attachment | 6.7 |
| rendering-engine/startup-scene-transitions | 3303 | shader warm-up, GraphicsStateCollection | 6.7 |
| rendering-engine/draw-call-method-choice | 3581 | SRP Batcher, instancing limits | 6.7 |
| rendering-engine/textures-meshes | 3121 | compression formats, mip streaming, mesh buffer targets | 6.7 |
| rendering-engine/render-graph-principles* | 3144 | pass merging, compute pass, blits | ebook + 6.7 |
| rendering-engine/urp-settings | 3562 | shader choice, pass merging, framebuffer fetch, AA | 6.7 |
| measurement/cpu-vs-gpu-bound | 3226 | bound split, resolution-halving test | none seen |
| measurement/rendering-profiler-gpu-tools | 3583 | counters, GPU module gaps, Frame Debugger, RenderDoc | 6.7 |
| measurement/frame-timing-manager | 3377 | GPU frame time and its limits | 6.7 |
| measurement/native-profilers | 2986 | CPU profilers only; no shader claims | none seen |
| measurement/profiling-tools | 3305 | tool matrix incl. GPU tools | none |
| measurement/diagnosis-tree* | 1808 | GPU-bound branch | none |
| vfx/vfx-data-assets-hlsl | 2701 | Custom HLSL contract, VFX compute platforms | ebook |
| vfx/compute-particles-baked-vertex-animation | 3028 | StructuredBuffer draw, indirect, vertex animation | ebook |
| vfx/particles-vfx | 3023 | particle geometry and overdraw | none seen |
| platforms/xr-shaders* | 3483 | SPI macros, foveated remap | 6000.6 (kn67 moves to 6.7) |
| platforms/xr-multiview-tiles* | 2729 | render regions, memoryless, Quest options | 6000.6 (kn67 moves to 6.7) |
| platforms/mobile* | 3128 | render path, compute availability | none |
| platforms/web-graphics | 2870 | WebGL2 no compute; WebGPU limits (no waves, no 16-bit) | 6.7 |
| platforms/console | 2414 | tessellation, geometry vs compute, occupancy, async | none |
| platforms/pc | 3503 | D3D12 filtering, GPU tools | none seen |
| platforms/android-graphics | 2047 | pre-rotation (SV_Position, ddx/ddy), device filtering | 6.7 |
| ui/ui-gpu-cost | 1602 | UI overdraw, Mask vs RectMask2D | none |
| workflows/perf-review-method* | 13661 | only "overdraw", "GPU Resident Drawer" in the engine-layer list (l.40) | n/a |
| workflows/finding-validation | 5866 | no shader content | n/a |

## 2. Coverage of task areas A-L

| Area | State | Where, and what is missing |
| :- | :- | :- |
| A ShaderLab and state | partly | urp-hlsl, draw-call-method-choice, overdraw-render-queue. Missing: cull, ZTest/ZWrite rules, early/late-Z, blending, ColorMask, MRT, motion-vector passes |
| B GPU architecture | missing | only scattered notes (console occupancy, TBDR in urp-tile). No SIMT, divergence, registers, occupancy, caches |
| C Arithmetic | missing | only half precision (gpu-load, compile-log) |
| D Control flow | partly | shader-build-settings (dynamic_branch), one line each in gpu-load and shader-graph. No loops, divergence, attributes |
| E Memory and layout | partly | cbuffer names only (urp-hlsl, draw-call); instancing struct. No packing, stride, coalescing, CPU/GPU match |
| F Texture sampling | partly | textures-meshes (formats, mips), gpu-load (channel packing). No Load/Sample/Gather, filtering cost, dependent reads |
| G Shader stages | partly | recipes (vertex motion), console (tessellation/geometry), xr-shaders. No interpolators, quads, derivatives, mesh/ray support |
| H Compute | partly | instancing (group size), compute-particles, web-graphics limits. No groupshared, barriers, atomics, waves, async readback, forward progress |
| I Algorithms | partly | effect recipes only (noise, ray march, flocking). No reduce, scan, compact, sort, histogram |
| J Compilation and variants | covered for Unity settings | shader-build-settings, compile-log, startup-scene-transitions, gpu-load. Missing: shader targets, keyword scope, bytecode/ISA inspection, HLSL cross-compilation |
| K Platforms | partly | web, xr, urp-tile, android-graphics, console. No per-vendor GPU guidance, no graphics API matrix |
| L Correctness | missing | only "ignore indices >= count" (instancing) and "keep world positions float" (compile-log) |

## 3. Mapping: link, do not repeat

| New topic | Link to |
| :- | :- |
| gpu-ladder | compiler-runtime/optimization-ladder (format, beside it); measurement/cpu-vs-gpu-bound; render-bottleneck-causes l.6-8 |
| compatibility | web-graphics l.6-7 (WebGL2/WebGPU); vfx-data-assets-hlsl l.29; urp-tile l.12,17 (VRS, depth attachment); shader-build-settings l.9 (DXC) |
| shaderlab-state | urp-hlsl (tags, CBUFFER, ShadowCaster/DepthOnly); shader-graph (depth/stencil override); urp-features (stencil); overdraw-render-queue; draw-call-method-choice l.9-11 |
| precision | shader-graph-compile-log l.10; gpu-load l.13; web-graphics l.7 |
| arithmetic | water-refraction l.32 (bake noise); raymarch-noise (loop cost, Simplex) |
| control-flow | shader-build-settings l.5-8; shader-graph l.18 (keyword cost) |
| memory-layout | draw-call-method-choice l.9-10; instancing l.13 (instance struct); compute-particles l.12,24 |
| texture-sampling | textures-meshes (formats, streaming); gpu-load channel packing; water-refraction (flow maps) |
| shader-stages | recipes (vertex animation, bounds); xr-shaders (stage macros); console l.28-29; android-graphics l.6 |
| compute-dispatch | instancing (GetKernelThreadGroupSizes); compute-particles (indirect); render-graph-principles (AddComputePass); web-graphics l.7 (no async compute) |
| compute-sync-atomics | web-graphics l.7 (uniform-flow barriers) |
| wave-ops | web-graphics l.7 (none on WebGPU); shader-build-settings l.9 (DXC, SM6) |
| gpu-algorithms | compute-particles (flocking); gpu-resident-drawer-conditions (occlusion culling) |
| correctness | instancing (dispatch overrun); decals-materials and urp-hlsl (runtime keyword/pass requirements) |
| platforms-desktop | console; pc (D3D12 filtering, tools); shader-build-settings DXC |
| platforms-mobile | urp-tile-vrs-depth-fetch; urp-settings l.11-14; mobile; android-graphics; xr-multiview-tiles |
| shader-graph | shaders-shader-graph; shader-graph-compile-log (tips, l.5-12); shader-build-settings |
| verification | rendering-profiler-gpu-tools; frame-timing-manager; profiling-tools; rendering-debug-tools |

gpu-load (3582 bytes) has no room for additions; new links there need a line removed or shortened.

## 4. Problem candidates (not edited on this branch)

Absolute rankings or unconditional rules:

- gpu-load:3 "Resolution is the biggest lever" - ranking; false when vertex, CPU or ALU-bound (cpu-vs-gpu-bound says so).
- gpu-load:4 "the number-one GPU killer on mobile" - ranking, no source.
- ui-gpu-cost:3 "Overdraw is the UI's main GPU cost" - ranking, no source.
- render-bottleneck-causes:5 "the biggest cost is usually sending commands" - ranking (hedged, 6.7 manual).
- gpu-load:5 "on mobile, avoid per-pixel recomputation" and "Prefer `shader_feature` over `multi_compile`" - no condition; runtime-toggled keywords need multi_compile (shader-graph:18, decals-materials).
- gpu-load:6 "at most one realtime main light, bake the rest" - universal.
- gpu-load:13 "blend results instead of branching" - contradicts shader-graph:18 (branch when it skips real work) and pays both sides.
- shader-graph:8 "Unlit: no lighting, cheapest" - cost depends on the nodes.
- ui-gpu-cost:5 "Use RectMask2D for list clipping (... cheap)" - no condition.
- console:28-29 and gpu-load:14 tessellation/geometry rules - no source.

Unsourced or hardware-unspecified:

- gpu-load: no Sources line at all; mobile, console, ui-gpu-cost, profiling-tools, diagnosis-tree* likewise.
- recipes:28 "Alpha clip disables early depth rejection on tile-based mobile GPUs" - no source, no vendor; effect differs between early test, early write and hidden surface removal.
- console:31 / gpu-load:15 async compute beside shadow maps "when wavefronts sit idle" - no hardware or source.
- compute-particles:25 "a power of two is more efficient" for frame count used as an index multiplier - ebook, mechanism doubtful.
- shader-build-settings:6 "30% to 70% shorter clean builds" and draw-call-method-choice:12 "about 256 vertices" - sourced to Unity, no hardware.
- particles-vfx:25 Low Res Transparency "about four times cheaper" - no source or hardware.

Possibly outdated or to verify for 6.7:

- urp-settings:7 "GPU Resident Drawer does not run on Deferred (Unity 6.0)" - version label; Deferred+ differs.
- mobile*:14 "Forward+ ... required by the GPU Resident Drawer" - contradicts gpu-resident-drawer-conditions:12 (Forward+ or Deferred+); fixed by kn67.
- vfx-data-assets-hlsl:29 "Vulkan or GLES3" for compute - compute needs ES 3.1, GRD excludes OpenGL ES; check against the 6.7 manual.
- shader-build-settings:9 DXC "Direct3D 12 only in production" - recheck per API at 6.7.
- urp-features skeleton "Unity 6"; raymarch-noise and gpu-load (STP "Unity 6", VRS "6.1") - version labels only.
- xr-shaders*:22, xr-multiview-tiles*:22 cite 6000.6 (fixed by kn67).

Contradictions:

- xr-shaders*:7 "Use `UnityObjectToClipPos`" vs urp-hlsl porting step: replace it with `TransformObjectToHClip`. kn67 changes only the sources line, as far as the diff shows.
- gpu-resident-drawer-conditions:7 "With Forward+, set Depth Priming Mode to Auto or Forced" vs urp-settings-checklist:41 (Disabled on mobile) and xr-urp-untethered:11 (Disabled).
- mobile*:33 "compute shaders, which many mobile GPUs lack" vs instancing and web-graphics (limit is the API); unquantified.

Duplicates:

- half precision: gpu-load:13 and compile-log*:10 (agree).
- VRS platforms: gpu-load:17 and urp-tile:12.
- tessellation, compute instead of geometry, async: gpu-load:14-15 and console:28-31.
- Graphics Jobs Split: instancing*, console:27, pc:8.
- Falloff keyword: urp-hlsl and urp-settings:15.
- ASTC/ETC2: textures-meshes:5 and mobile*:20.

## 5. Routing today

- `hooks/authoring-areas.cjs` (used by `prompt-route.cjs` on request words and `asset-route.cjs` on edited extensions):
  - `.shader .hlsl .cginc .shadergraph .shadersubgraph` and words `shader(s)`, `shader graph`, `hlsl`, `multi_compile`, ... -> only authoring/shaders-shader-graph and shaders-urp-hlsl (l.37-39). No cost topic is named directly.
  - `.compute` -> only vfx/compute-particles-baked-vertex-animation (l.236-238). Wrong target for general compute work.
  - `.raytrace` -> nothing.
  - words "compute shader" match only the generic `shaders?` area; no words for thread groups, waves, groupshared, barriers, overdraw, early-Z.
  - narrower areas: recipes, water, URP features, decals, XR shaders, compile/variants (l.227), VFX Custom HLSL, ray march.
- `hooks/doc-review.cjs` l.10 lists `.hlsl .cginc .shader .compute .glsl` as source files for its comment review; no knowledge routing.
- Indexes: INDEX.md has no shader category (rendering-engine says "GPU"); authoring/INDEX.md lists the how-to shader files; rendering-engine/INDEX.md lists GPU load, compile log, build settings. `skills/unity-performance` and `agents/` name no shader topics.

To add:

1. `knowledge/shaders/INDEX.md` and an optional-category line in `knowledge/INDEX.md`; back-links from rendering-engine/INDEX.md and authoring/INDEX.md.
2. In `authoring-areas.cjs`, a "shader performance" area (`shaders/...`) with `.shader .hlsl .cginc .shadergraph .shadersubgraph .raytrace`, and a "compute shaders" area with `.compute` and words `compute shader|numthreads|groupshared|dispatch|wave intrinsics`; keep the particles area for particle words.
3. unity-performance skill: GPU-bound path points to shaders/gpu-ladder.
