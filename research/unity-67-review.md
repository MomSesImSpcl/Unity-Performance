# Unity 6.7 review: manual diff (P01-P10) and video transcripts (Q01, Q02, R01-R03)

Target: Unity 6.7 (6000.7). Release v2.16.0 stays the 6.6 snapshot, so every knowledge change must be correct for 6.7; 6.6-only facts need no caveat. Verifier lines (2026-12-21) override findings. Evidence levels per [README](README.md); `v` = verifier-checked against both installed Editors' binaries or package sources.

## 1. Usefulness by source

Apply = into knowledge/ (some after a probe); Drift = re-check only (section 3); No = nothing.

| Source | Use | Reason | Apply | Drift | No |
| --- | --- | --- | --- | --- | --- |
| P01 overview, upgrade guide, release notes | high | CoreCLR, Collections move, deprecations, defaults, Profiler tools | 36 | 3 | 0 |
| P02 scripting | medium | linker files, dictionary serialization, Properties costs | 9 | 0 | 0 |
| P03 analysis, profiling | high | Project Auditor and Profiler changes, allocator pages | 23 | 1 | 3 |
| P04 UI Toolkit, uGUI, TMP, input | high | Panel Renderer, TMP API removal, missing UITK cost rules | 26 | 0 | 1 |
| P05 platforms, settings | high | iOS minimum, Web levels, WebGPU, Android, XR | 34 | 0 | 2 |
| P06 URP | high | upscaler rework, dynamic batching gone, missing URP cost notes | 23 | 0 | 1 |
| P07 audio, physics, animation, loading | high | new audio cost model; physics and loading gaps | 32 | 0 | 1 |
| P08 packages | medium | version catalog, Burst LLVM 22, Performance Testing defects | 15 | 2 | 0 |
| P09 lighting, shaders | high | light cap and `half` errors, Surface Cache GI, variants | 29 | 0 | 0 |
| P10 2D, Physics Core 2D | medium | Physics Core 2D has no knowledge file; 2D gaps | 21 | 0 | 0 |
| Q01 git-amend part 00 | low | 12 of 91 videos; mostly E0-E3 claims needing probes | 7 | 0 | 5 |
| Q02 git-amend part 01 | medium | CullingGroup, NavWorld, Allocator.Domain, audio pooling | 9 | 0 | 2 |
| R01 Nick Chapsas part 1 | medium | four small C# rules (CoreCLR evidence) | 4 | 0 | 0 |
| R02 Nick Chapsas part 2 | low | 6 of 296 transcripts; CoreCLR timings | 3 | 0 | 3 |
| R03 Nick Chapsas part 3 | low | one async rule | 1 | 0 | 0 |
| **Total (296 findings)** | | | **272** | **6** | **18** |

## 2. Apply (correct for 6.7)

Kind: **fix** (wrong in 6.6 and 6.7), **update** (6.7 changed it), **add** (missing). Probe: section 4 row or section 5 question.

### compiler-runtime, csharp-rules, gc-allocation

| Knowledge line | Findings | Change | Kind | Ev | Probe |
| --- | --- | --- | --- | --- | --- |
| runtime-compatibility.md L6-L18; unity66-baseline.md L5, L7 | P01-F01, F02; P02-F08; P03-F02, F17; P05-F03, F18 | CoreCLR (Experimental) desktop player: tiered RyuJIT, generational non-incremental GC, .NET 10 library, still C# 9/.NET Standard 2.1, Play mode on Mono; iOS .NET Preview level (.NET 10 library on IL2CPP) | add | E1 | Q1, P22 |
| il2cpp-compile-time.md L4; mobile-build-size.md | P02-F02; P01-F08 | `link.substitutions.xml`, `link.attributes.xml`; string overload of `[StubBodyIfTypeNotUsed]` | add | E1 | - |
| function-pointers-interop.md L8 | P02-F03 | `__InternalDynamic`: runtime symbol lookup, slightly dearer than `__Internal` | add | E1 | - |
| bounds-check-elimination.md; unsafe.md | R02-F01 | `ref` walk for reference-type arrays where `fixed` cannot be used | add if timed | E2 | P13 |
| write-lifecycle.md L6 | P01-F04; P02-F09; Q02-F01 | `-createProject` projects default to Reload Scene Only; `OnCode*` attributes as runtime-agnostic init points | update | E1v | P3 |
| static-reset-no-domain-reload.md L6-L7 | P01-F04 | analyzer on whenever domain reload is off, `= false` opts out; UAL0010-13 are warnings; containing types `partial` | update | E1v | P3 |
| style-formatting-declarations.md L22 | R01-F03 | a computed `=>` getter re-runs per read | add | E2 | - |
| enum-text.md | R01-F04 | generated `GetValues`/`GetNames` allocate per call: cache | add | E1 | - |
| write-algorithms.md; coroutines-async.md | R03-F01 | exception or cancellation rethrown once per await level | add | E1, E0 cost | P13 |
| gc-allocation/linq-iterators.md | R01-F01; R02-F03 | concrete `List<T>`/`Array` predicate methods (Find, FindIndex, Exists, TrueForAll, RemoveAll) are the allocation-free middle ground | add | E2 | P13 |
| gc-allocation/unity-api-allocations.md | P01-F32, F09 | allocating `float[]` audio APIs are compile errors; several engine per-frame allocations gone | update | E1 | P24 |
| concurrency-async-costs.md | R02-F04 | elide async/await only in pure forwarders, never around `using`/`try` | add | E2 | - |

### jobs-burst-dots, memory-layout

| Knowledge line | Findings | Change | Kind | Ev | Probe |
| --- | --- | --- | --- | --- | --- |
| native-containers.md L5-L7; job-system.md L32, L38; job-rules-and-scaling.md L12 | P01-F03; P03-F14; P08-F05 | containers, `NativeArray`, `UnsafeUtility`, `JobHandle` live in `UnityEngine.ManagedKernelModule`; `UNITY_DOTS_DEBUG` no longer adds player checks, the Checked/Debug code variant does; link.xml names the new module | update | E1v | P1 |
| native-containers.md L7 | P03-F15; Q02-F02 | Temp/TempJob limits, fallback, labels; `Allocator.Domain` (freed at domain unload, 262,144 cap) | add | E1 | - |
| job-system.md L36 | P07-F22 | `TransformHandle`: unmanaged, Burst-usable Transform API | add | E1 | P17 |
| batch-job-apis.md L8; npc-navigation.md | P01-F37; Q02-F06 | NavWorld: get once, reuse, dispose; one `NavQueryBuffer` per concurrent search; time-sliced path search; `AddDependency` | add | E1, E3 | - |
| burst-hpc-subset.md | P01-F05 | auto-layout structs (tuples) allowed when they stay native | update | E1v | - |
| burst-math.md L5-L7 | P02-F06 | Mathf-to-math porting changes results (Sign(0), ==, normalize, angle units, matrix `*`, Random); L6 stays | add | E1v | - |
| ecs-chunk-design.md L9; ecs-baking.md; ecs-dots.md | P01-F06, F07 | 8-byte packed `Entity`; per-world archetype/query budgets; single-playback ECBs; managed components are errors | update | E1 | P4 |
| job-scheduling.md; profiler-practice.md L10 | P01-F10; P03-F19 | CPU Usage New Timeline: scheduler, dependencies, wait, start latency per job | add | E1 | - |
| cost-model.md L13; memory-budgets.md | P03-F16; P05-F11 | Memory Settings, `-memorysetup-*`; background job allocator keeps up to 512 MB | add | E1 | - |
| heap-regions.md L7-L8; gc-modes-heap-behavior.md L8, L11 | P03-F17; P01-F01 | CoreCLR player: LOH/POH apply, no incremental GC or `GarbageCollector` API | add | E1 | Q1 |

### measurement

| Knowledge line | Findings | Change | Kind | Ev | Probe |
| --- | --- | --- | --- | --- | --- |
| project-auditor.md L3-L10; INDEX.md L30; profiling-tools.md L15; packages/profiling-testing.md L7 | P01-F15; P03-F01-F04, F07; P05-F09; P08-F08, F11 | Upgrade/URP/CoreCLR analyses; Domain Reload view gone (UAL in Code page, no Roslyn preference); Critical severity, rule IDs, suppression; rules 3.2.0 bundled (L7 `@1.0` to 3.2) | update | E1v | D6 |
| rendering-profiler-gpu-tools.md L6-L8, L18; profiling-tools.md L13, L34; profiler-marker.md L22 | P03-F10-F12, F24; P06-F12 | chart shows Draw Calls; per-path counters in release players; Rendering Debugger, render-graph markers, debug shaders need Debug/Checked/Instrumented variant | update | E1 | - |
| profiling-tools.md module table | P01-F14; P03-F20, F21; P04-F06, F07; P07-F31; P10-F09, F13, F17 | Web Requests, Physics Core 2D, Physics 2D, 2D Graphics, UI Toolkit, Asset Loading + `AsyncReadManagerMetrics`; script markers | add | E1 | - |
| memory-leak-snapshots.md; memory-budgets.md | P01-F12, F13; Q02-F08 | Roots & Impact view; `MemoryProfiler.TakeSnapshot` for automated checks; iOS/Web release counters report reserved memory, Android includes swap | add | E1 | - |
| unity-performance-testing.md L20-L21; test-allocation-checks.md | P05-F04; P08-F10 | headless Docker Editor has no GPU: test in players; start-delay/exit-hold test-player arguments | add | E1 | - |
| deep-profiling.md L13 | P03-F27 | buffer default: vendor pages disagree | fix after probe | E1v | P5 |
| five-iron-rules.md L5 | P01-F36 | `UnityScriptingBackend` export names a binary's backend | add | E1 | - |

### rendering-engine, lighting

| Knowledge line | Findings | Change | Kind | Ev | Probe |
| --- | --- | --- | --- | --- | --- |
| instancing-gpu-driven.md L5; 2d/2d-rendering.md L18; 2d/INDEX.md L5 | P06-F07 | dynamic batching gone (switches obsolete-as-error); delete the advice | fix | E1v | - |
| gpu-load.md L13; shader-graph-compile-log.md L10 | P09-F26 | `half` is 32-bit on desktop-class targets unless Shader Precision Model is Unified | fix | E1v | P15 |
| lighting-lightmaps.md L13 | P09-F05 | additional-light cap 32 on WebGL, WebGPU, OpenGL Core (16 mobile GLES 3.0) | fix | E1v | - |
| gi-systems-lightmap-formats.md L5-L8; gpu-resident-drawer-conditions.md L9; lighting-bake-backends.md L8, L24; lighting-setup.md L24 | P01-F19; P06-F10; P09-F01-F04, F29 | Enlighten and Progressive GPU deprecated; Surface Cache GI costs, prerequisites; Mixed costs about what Realtime costs (L8 fix) | update | E1v | P15 |
| gpu-load.md L5, L12 | P01-F20; P05-F06; P06-F12; P09-F11-F14, F20, F22 | `dynamic_branch` and overrides, Fast Build, Optimization Level, DXC, URP strip switches, shader chunk caps, GPU branch register cost | add | E1 | P15, P20 |
| gpu-load.md L3, L7, L11; post-processing.md L5-L10; urp-settings-checklist.md L7-L26; post-processing-grading.md L30 | P01-F22; P03-F13; P06-F01-F05, F09, F11, F14, F16, F19, F20, F22; P09-F06, F07 | Scaling Mode + Upscaler Priority (STP, DLSS 4, FSR 2-4, MetalFX); temporal-upscaler exclusions; reactive mask needs Opaque Downsampling None; GTAO Volume Override; URP SSR; Exposure; Bloom filters; tile AA | update | E1 | P15 |
| drawcalls-batching.md L9-L12; draw-call-method-choice.md L6-L7; gpu-resident-drawer-conditions.md L8-L14 | P01-F11, F17; P03-F08, F09; P06-F08 | Static batching off in new projects; GRD coverage modes and exclusion reasons; RSUV for per-renderer data | update | E1v | - |
| baked-occlusion-culling.md; render-bottleneck-causes.md L5 | P01-F18; P06-F06; P07-F24 | baked occlusion deprecated; use GPU occlusion culling | update | E1 | - |
| render-graph-principles.md L7, L10; urp-tile-vrs-depth-fetch.md L7 | P03-F23; P06-F15, F17 | unsafe passes and imported textures block merging; Deferred on-tile; on-tile post-processing | update | E1 | - |
| quality-tiers.md L3, L7; cameras-stacking-capture.md L9-L22 | P01-F21; P06-F05, F10, F18, F21, F23 | `SetUpscaler`; switch quality on loading screens only; empty-mask passes skipped; Render Objects shader override drops SRP Batcher | update | E1 | - |
| textures-meshes.md L5, L9 | P05-F17; P09-F24 | drop PVRTC fallback; streaming budget includes non-streamed textures | fix | E1v | - |
| instancing-gpu-driven.md; draw-call-method-choice.md L11 | Q01-F11 | `RenderMeshInstanced` struct; bypasses the SRP Batcher in URP | add | E1, E3 | P18 |
| startup-scene-transitions.md L3-L4; assets-memory.md L6-L8; mesh-compression-async-upload.md | P03-F06; P05-F07, F30; P07-F25-F28; P08-F07; P09-F15 | `backgroundLoadingPriority`; content directories; AssetBundle temp copies; TypeTrees; Build Analysis; Addressables 4.2; Raw mesh buffers | add | E1 | - |
| cameras-lights-shadows.md L8-L14; lighting-probes-gi.md L9; urp-settings.md L11 | P09-F08-F10, F19, F21, F25, F27, F28 | soft shadows on tile GPUs, rendering-layer channels, cascade draws; runtime LightProbes API, batch tetrahedralize; soft particles need Depth Texture | add | E1 | P25 |

### ui, audio

| Knowledge line | Findings | Change | Kind | Ev | Probe |
| --- | --- | --- | --- | --- | --- |
| textmeshpro.md L5-L6 | P01-F25; P04-F17-F19 | `textWrappingMode` (`enableWordWrapping` is a compile error in 6.6, removed in 6.7); `isTextObjectScaleStatic`; batched atlas uploads | fix | E1v | - |
| ui-toolkit-binding.md L5, L10, L16, L49-L52; ui-toolkit.md L40 | P02-F07; P04-F01, F02, F14; Q01-F02, F06 | Panel Renderer as runtime component (root not ready in OnEnable); property bags need assembly attribute and `partial`; dotted `PropertyPath` allocates; CustomBinding updates each frame | update | E1v | P7, P11 |
| ui-toolkit.md; ui-toolkit-styling.md; ui-toolkit-runtime-atlas-profiling.md; ui-toolkit-hiding-pooling.md | P01-F24; P04-F03-F05, F08-F11, F15, F23-F26 | box-shadow over drop-shadow; filter batching, Filter Texture Budget; theme precedence; usage hints before panel join; jobified custom geometry; ListView, UQuery, masking, PickingMode | add | E1 | P11 |
| ui-toolkit-text-localization.md L6-L8, L19-L25 | P01-F26, F27; P02-F05; P04-F12, F13, F22; P08-F12 | built-in Localization and Smart Strings (parse once, `FormatInto`); font subsetting; Dynamic Data persistence | update | E1 | P14 |
| rebuild-triggers.md L8 | P01-F25; P04-F16 | `IsLayoutRebuildPending`/`WaitForLayoutAsync` over forced rebuilds | update | E1 | - |
| canvas-splitting.md L18 | Q01-F01 | CanvasGroup alpha 0 may keep draw calls | fix if confirmed | E0 | P6 |
| audio.md L5-L15; audio-profiler-memory.md L12-L13 | P05-F29; P07-F01-F10, F12, F32; Q02-F09 | Enhanced Audio Foundation; pool sources (no PlayClipAtPoint); paused and muted sources still update; Streaming seek stalls, per-instance cost; DSP and voice defaults; whole-mixer suspension; `IAudioEffect` | update | E1v | P8 |
| audio.md L7 | P07-F11 | "no effect on Vorbis or MP3" not backed by importer code | fix after probe | E1v | P9 |

### physics, 2d, animation

| Knowledge line | Findings | Change | Kind | Ev | Probe |
| --- | --- | --- | --- | --- | --- |
| physics-colliders-2d.md L6 | P07-F15 | non-default cooking needs a Read/Write mesh; meant for runtime cooking | fix | E1v | P10 |
| physics-colliders-2d.md L11-L13; physics-stepping-diagnosis.md L12 | P10-F11-F14, F19 | Rigidbody2D cost rules; 2D counters; Delaunay regeneration cost; Custom Physics Outline rename | update | E1v | P16 |
| physics.md L11, L13; physics-collider-choice.md L10; animator-binding.md L26; scenes-lifetime.md | P01-F33; P07-F13, F14, F16-F18, F23; Q01-F12; Q02-F10 | threading choice; `PhysicsSceneLoadScope`; GameObject SDK None; no OnTriggerExit on disable (pools); Friction Type; `Rigidbody.Move`; `ComputePenetration`; ContactModifyEvent | add | E1 | P16 |
| new topic: Physics Core 2D | P10-F01-F10, F21 | world settings, callbacks, presizing, `in` definitions, job lock, event grouping, in-place shape updates | add | E1 | Q3 |
| 2d-rendering.md L9-L25; 2d-renderer-asset-atlases.md; 2d-art-pipeline.md L20, L34 | P01-F34; P08-F14; P10-F15-F20 | Chunk mode not SRP Batcher compatible; 2D light batch breakers; masks drop SRP Batcher and GPU deformation; atlas packing | add | E1 | - |
| animator-cost.md L11, L17; skinned-character-budget.md | P01-F23; P07-F20, F21, F33 | Optimize Game Objects; default-value curves not written; mask at import; `meshDeformation` | add | E1 | - |

### platforms, packages, other

| Knowledge line | Findings | Change | Kind | Ev | Probe |
| --- | --- | --- | --- | --- | --- |
| mobile.md L20 | P05-F17 | remove PVRTC/A7 fallback (minimum iOS 16, A9) | fix | E1v | - |
| android-runtime.md L8, L13-L14; android-graphics.md L7; mobile-build-size.md L13 | P01-F31; P05-F01, F02, F16, F26, F31; P07-F14; P08-F17 | cluster classification; `ApplicationStartInfoProvider`; ThinLTO with Strip Engine Code; JNI; Vulkan hardware profiles; disabled packages strip code | update | E1 | P20 |
| web.md L12-L26; web-simd-threads.md L8-L12; web-memory-loading.md | P01-F28; P05-F05, F21-F24, F32, F35, F36 | Maximum Size Reduction (vendor: about 28.5% less code, 5-6% frame time); WASM 2023 off deprecated; WebGPU; `Threading.Timer` and CTS timeouts never fire; Power Preference; Wasm64 Burst | update | E1 | P19 |
| pc.md | P01-F29, F30; P05-F27, F28 | `/MD` CRT DLLs; DirectStorage on in new projects; D3D12 device filters | add | E1 | P23 |
| xr-urp-untethered.md L9-L22; xr-resolution-foveation.md; packages/xr.md | P01-F39; P05-F12-F15, F20 | Deferred on-tile; foveation skips final blit; TPS; URP-in-XR limits; versions | update | E1 | - |
| build-profiles.md L15-L19; asset-pipeline-prefabs.md L14, L31 | P01-F35; P05-F08, F25; P07-F30 | Dedicated Server auto-stripping; `OnProcessScene` caching; out-of-process importers | add | E1 | - |
| packages/*.md (38 links to 6000.6 docs); networking/; netcode-choice.md | P01-F38; P06-F02; P08-F01-F04, F13, F15, F16 | links and versions to 6000.7; Netcode 7.x registry, NGO 3.x; MetalFX; removed packages | update | E1v | Q5 |
| input-system.md L7, L13-L19 | P04-F20, F21 | core package; update mode, event merging, precompiled layouts | update | E1 | - |
| update-architecture.md L11; serialization.md; code-hygiene-logging-async.md; antipatterns | P02-F01; P05-F19; P06-F24; P07-F28; Q01-F05; Q02-F07; R01-F02 | CullingGroup; Dictionary serialization; Regex match timeout; caller-info logging; `Application.genuine` cost | add | E1-E3 | - |
| particles-vfx.md; level-tools.md L30; shaders-recipes.md L28; shaders-shader-graph.md | P07-F17; P09-F03, F16-F18, F23 | Particle System levers; terrain levers; constant alpha clip; graph stencil splits batches | add | E1 | - |
| data-structure-costs.md L10; data-structure-selection.md; npc-navigation.md L26 | Q01-F03; Q02-F03, F11 | small-N scan vs hash map, prefix vs alias; grid-snapped runtime NavMesh bake | add if timed | E3 | P12 |

## 3. 6.6-measured lines 6.7 may shift (drift check)

Grep: 324 knowledge lines name 6000.6, 6.6, LLVM 21 or the i7-5930K (53 files hold machine-tagged figures). Same machine, new Editor: re-measure only these groups in 6000.7.1f1 and relabel what was re-run.

| # | 6.7 change | Lines at risk | Re-check |
| --- | --- | --- | --- |
| D1 | Burst defaults to LLVM 22 (P08-F06) | vectorization-diagnostics.md L3; burst-autovec, -intrinsics, -aliasing, -build-settings, -targets, -math; simd*.md; loop-transforms; bit-operations; branch-layout; concurrency-memory-model.md L5 (ARM64 volatile, P01-F05) | B-batch Burst Inspector probes on SSE4, AVX2, ARMV8A; diff asm |
| D2 | IL2CPP generics, interface-cast fix, `ldind`/`stind` without memcpy, write barriers; `/MD` CRT (P01-F08, F29) | boxing.md L36; unsafe.md; incremental-gc-costs.md; il2cpp-*.md; devirtualization; bounds-check-elimination; copy-clear-fill; mobile-build-size.md L13 | regenerate K04/K08/H01 C++ and diff; re-time IL2CPP Master |
| D3 | lower Mono JIT overhead (P01-F08) | inlining-mono-il2cpp.md; first-call lines | re-time Mono first call and steady state |
| D4 | Collections in ManagedKernelModule; Entities 6.7 (P01-F03, F07; P08-F05) | native figures in data-structure-costs, collection-lookup-costs, dots-performance, ecs-*.md, job-scheduling | re-time in a Release IL2CPP player |
| D5 | Performance Testing 6.7.0, Test Framework 1.9 (P01-F16; P08-F09) | unity-performance-testing.md L15, L22; test-allocation-checks; ci-allocation-* | verifier found no figure relying on 6.6 defects; re-baseline, do not compare across versions |
| D6 | Project Auditor module, rules 3.2.0 (P03-F05, F07) | project-auditor.md L5-L6; analyzer-severity.md | re-scan the KB test project |
| D7 | engine allocations removed (P01-F09) | unity-api-allocations.md; measurement-traps-gc.md; allocation-inventory.md | P24 |
| D8 | class library branch (unity-6000.6-mbe in 6.6) | collection-internals, collection-lookup-costs, string-parsing, span-family, linq-iterators, float-text, concurrency-locks, Regex lines, unity66-baseline.md | hash unityjit/unityaot assemblies of both Editors; re-time changed types only |
| D9 | Editor defaults | write-lifecycle.md L6 (6.6 Hub templates) | read EditorSettings of a 6.7 template project |

## 4. Probes worth running

All on the local 6000.7.1f1 Editor (Windows x64, i7-5930K) unless tagged **[Android]**, **[iOS]**, **[Web]** or **[ARM64]**: hardware this machine lacks (a local desktop browser covers functional Web checks only).

| # | Settles | Setup |
| --- | --- | --- |
| P1 | container checks per code variant | Release/Checked/Debug IL2CPP players: check call sites in output ManagedKernelModule; out-of-range `NativeArray` index |
| P2 | Burst ARM64 volatile (D1) | Burst Inspector ARMV8A_AARCH64 asm of `Volatile.Read/Write` (ldar/stlr or dmb); running it **[ARM64]** |
| P3 | play-mode default, analyzer | `-createProject`, read `m_EnterPlayModeOptionsEnabled`; reload off with an unannotated static and a non-partial `[AutoStaticsCleanup]` type |
| P4 | Entity layout | `UnsafeUtility.SizeOf/AlignOf` of `{Entity; int}`, chunk capacity |
| P5 | Profiler buffer default | log `Profiler.maxUsedMemory` in Editor and Development player |
| P6 | CanvasGroup vs Canvas.enabled | 200 Images; Frame Debugger draws, UI batch markers in a player |
| P7 | UITK binding boxing | 20 labels bound to int/float, EveryUpdate; GC.Alloc per frame, Mono and IL2CPP |
| P8 | audio | 200 paused vs stopped sources; 50 PlayOneShot vs pooled; seek at 90% of a stream |
| P9 | Vorbis sample rate | 44.1 kHz WAV as Vorbis, Override 22,050 Hz vs Preserve, compare size |
| P10 | cooking memory | 50k-triangle collider, default vs cleaning off, Memory Profiler |
| P11 | UIDocument, MeshModifierOptions | Add Component and `AddComponent<UIDocument>()`; search UIElementsModule.dll for the type |
| P12 | small-N lookups | Burst `Run()`, safety off: hash maps vs scan, N 4-64; prefix vs alias, N 5-256, Mono/IL2CPP/Burst |
| P13 | C# micro rules | Mono and IL2CPP Master: predicate methods vs LINQ; `ref` walk vs indexed loop; async rethrow at depth 1, 5, 20 |
| P14 | Smart Strings | GC.Alloc and time: Smart.Format, cached Format, FormatInto, string.Format |
| P15 | GPU rules | local desktop GPU: Mixed vs Realtime lights; Precision Model; Fast Build; Surface Cache GI time and VRAM; GTAO vs SSAO. Mobile half **[Android]** |
| P16 | physics | IL2CPP player: Move vs MovePosition+MoveRotation (1,000 kinematic); Friction Type (1,000 boxes); Delaunay regeneration on edits; GameObject SDK None size |
| P17 | TransformHandle | 10k objects, Burst handle loop vs Transform copy-in/out |
| P18 | RenderMeshInstanced | URP Frame Debugger instances per draw for 64-, 68-, 132-byte structs |
| P19 | Web | wasm size and CPU time per Code Optimization level; Timer and CTS timeout **[Web]** |
| P20 | Android | ThinLTO + Strip Engine Code size; start records; Fast Build on 2018-era Mali/Adreno; energy API **[Android]** |
| P21 | iOS .NET Preview library | string hash, Dictionary, span overloads in an IL2CPP player **[iOS]** |
| P22 | CoreCLR rules (if Q1 = yes) | Windows CoreCLR player: `Vector.IsHardwareAccelerated`, devirtualization, contended lock, string hash, tier timing, GC pause vs Boehm |
| P23 | DirectStorage | load times on and off; needs NVMe (drive type here unknown) |
| P24 | engine baseline allocations | GC Allocated In Frame: empty scene Mono Development player with Input System; empty-systems ECS player |
| P25 | light probe updates | `LightProbes.Tetrahedralize` with 1k, 10k, 50k probes |

## 5. Open questions for Mark

- **Q1 CoreCLR player**: write CoreCLR rules now (backend column plus P22), or a one-line "experimental, not covered" note until it leaves preview?
- **Q2 iOS .NET Preview level**: note only, or measure (needs an iOS device)?
- **Q3 new topics**: Physics Core 2D (P10, 11 findings), video playback (P07-F19), Surface Cache GI: new files, or lines in physics-colliders-2d.md and gi-systems-lightmap-formats.md?
- **Q4 baseline file**: rename compiler-runtime/unity66-baseline.md for 6.7 (skill and index links change), or keep the name?
- **Q5 package versions**: catalogs name the Editor-bundled version or the latest released for 6000.7 (P08-F11)?
- **Q6 re-run budget**: re-measure all drift groups now, or only lines a change touches?
- **Q7 libraries**: research PrimeTween (source-available, not MIT), ObservableCollections, DI containers (Q01-F07, F10; Q02-F04), or skip?
- **Q8 UI choice**: 6.7 docs recommend UI Toolkit for runtime (P04-F27): add a choice line, or stay neutral?
- **Q9 devices**: borrow Android/iOS devices for P20, P21 and the mobile half of P15, or keep vendor wording there?

## 6. Not useful

- Editor workflow: in-scene UI authoring, Animation editor, Graph Toolkit, toolbar, hierarchy icons, prefab format.
- Services and tooling: Docker, package security, diagnostics collection, build destination, Package Manager UI.
- Look-only rendering: AgX tone mapping, exposure override, BiRP-to-URP migration, 2D light/shadow graphs, P06-F13.
- Covered or no cost: update-order and math pages, P05-F33, F34, P03-F18, F25, P07-F29, collider link changes, removed Physics Core pages.
- Not performance: Q01-F04 (multicast exceptions), Q01-F08 (Unity CLI), Q01-F09 (Shader Graph HLSL), R02-F05 (async lambda to Action), R02-F02 (LINQ already banned), R02-F06 (ImmutableCollectionsMarshal), Q02-F05 (jobsprofiler package, superseded by the 6.7 timeline), P04-F27 (moved to Q8).
- Transcripts: git-amend gameplay and architecture videos (Q01: 55 low or none); Nick Chapsas web, cloud and career videos (R02: 225 of 296).
