# PRF: verifying shader and GPU optimizations in Unity 6.7

Reading only: no Unity, GPU or compiler run. Anything "static" below is an estimate, never a runtime result.
"Core RP" = `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core` (17.7.0).

## Sources reviewed

All retrieved 2026-12-22. Unity docs and packages are under Unity's documentation terms or Unity Companion License.

- Unity 6000.7 scripting API: `Recorder`, `Recorder.gpuElapsedNanoseconds`, `SystemInfo.supportsGpuRecorder`, `CommandBuffer.BeginSample`, `ProfilerRecorder` under https://docs.unity.com/en-us/engine/6000.7/script-reference/ ; status done
- Unity 6000.7 manual: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/class-shader-importer , `.../materials-and-shaders/shaders/shader-troubleshooting/shader-debugging/{debugging-shaders-with-pix,sl-debugging-d3d11shaders-with-vs}` ; status done
- Core RP 17.7.0 `Runtime/Debugging/ProfilingScope.cs`, `Tests/Runtime/Debugging/ProfilingSamplerWithCommandBufferTests.cs`; `com.unity.shadergraph` docs; `com.unity.test-framework.performance` 6.7.0 docs; `com.unity.shaderanalysis` 1.0.0 readme; licence Unity Companion License; status partial
- NVIDIA Peak-Performance-Percentage (2019): https://developer.nvidia.com/blog/the-peak-performance-analysis-method-for-optimizing-any-gpu-workload/ ; licence not stated; done
- Nsight Graphics 2026.4.1 page and Shader Profiler guide: https://developer.nvidia.com/nsight-graphics , https://docs.nvidia.com/nsight-graphics/UserGuide/shader-profiler.html ; not stated; partial
- PIX GPU captures: https://learn.microsoft.com/en-us/windows/win32/direct3dtools/pix/articles/gpu-captures/pix-gpu-captures (updated 2025-07-10); not stated; done
- D3D11 floating-point rules: https://learn.microsoft.com/en-us/windows/win32/direct3d11/floating-point-rules (updated 2025-04-15); not stated; done
- RenderDoc docs: https://renderdoc.org/docs/window/performance_counter_viewer.html , https://renderdoc.org/docs/python_api/renderdoc/counters.html ; not stated; done
- RGA 2.15.1: https://gpuopen.com/rga/ , https://github.com/GPUOpen-Tools/radeon_gpu_analyzer (MIT); partial
- RGP: https://gpuopen.com/rgp/ (search summary only); not stated; partial
- Mali Offline Compiler User Guide 8.1 (101863_0801_00_en): https://documentation-service.arm.com/static/64d48d03d266282e0131d8f7 ; Arm non-confidential; partial
- Adreno Offline Compiler: https://www.qualcomm.com/developer/blog/2025/08/optimize-performance-and-graphics-for-adreno-gpu-low-power-gaming ; not stated; partial
- Xcode GPU performance: https://developer.apple.com/documentation/xcode/optimizing-gpu-performance ; not stated; partial (index page)
- Android: https://developer.android.com/agi , `/games/optimize/adpf/thermal`, `/games/optimize/adpf/fixed-performance-mode` ; CC BY 4.0 per site default (not checked); done
- Intel GPA: https://www.intel.com/content/www/us/en/developer/tools/graphics-performance-analyzers/overview.html ; not stated; done
- Shader Playground README: https://github.com/tgjones/shader-playground ; licence not checked; partial
- FLIP v1.7: https://github.com/NVlabs/flip (BSD-3-Clause); done
- Roofline: https://www2.eecs.berkeley.edu/Pubs/TechRpts/2008/EECS-2008-134.pdf (search summary only); partial

## Findings

### PRF-F01: Per-pass GPU time in code: ProfilerMarker with SampleGPU, CommandBuffer.BeginSample, ProfilerRecorder with GpuRecorder
- Topics: measurement, unity-compat
- Claim: Unity's `ProfilingSampler` creates the marker with `MarkerFlags.SampleGPU`, brackets with `cmd.BeginSample(marker)`/`EndSample`, and reads a second `ProfilerRecorder` opened with `ProfilerRecorderOptions.GpuRecorder | SumAllSamplesInFrame`; value is in ns.
- Mechanism: GPU timestamps around the commands, resolved later by the engine.
- Conditions: verbosity-flagged samplers get no SampleGPU and `gpuElapsedTime` stays 0. In URP/HDRP read an existing sampler with `enableRecording = true`.
- Applies to: all GPUs/APIs where `SystemInfo.supportsGpuRecorder` is true; any work recorded in a command buffer.
- Unity 6.7: available.
- Implementation: see template PRF-F30.
- Correctness: `ProfilingSampler.Create` returns null in non-development players and `Begin`/`End` compile out without `ENABLE_PROFILER`.
- Verify: hardware. Check `recorder.Valid`, sample count above 0.
- Evidence: E1 (6.7 package source)
- Sources: Core RP ProfilingScope.cs; CommandBuffer.BeginSample page
- Overlaps: none; knowledge/measurement has only the Profiler UI and FrameTimingManager.

### PRF-F02: UnityEngine.Profiling.Recorder also gives GPU time, three frames late, Editor and development players only
- Topics: measurement, unity-compat
- Claim: `Recorder.gpuElapsedNanoseconds` and `gpuSampleBlockCount` report the frame three frames earlier; guard with `SystemInfo.supportsGpuRecorder` and `isValid`. Samplers exist only in the Editor and development players.
- Mechanism: asynchronous timestamp readback.
- Conditions: `Recorder.Get` takes internal labels and `CustomSampler` labels; the page says `Profiler.BeginSample` labels are unsupported.
- Applies to: platforms with GPU Recorder support (no published list found).
- Unity 6.7: available; `ProfilerRecorder` is what 17.7.0 packages use.
- Implementation: `var r = Recorder.Get("name"); r.enabled = true;`
- Correctness: never pair a value with the current frame's workload; zero can mean unsupported.
- Verify: hardware.
- Evidence: E1 (scripting API)
- Sources: https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/profiling/recorder
- Overlaps: none.

### PRF-F03: Treat Recorder GPU values as needing warm-up; Unity's own test waits at least 4 frames and skips Windows players
- Topics: measurement
- Claim: Core RP tests wait "at least 4 frames" for a GPU sample and run only on WindowsEditor, PS5 and Switch; the Windows standalone player is commented out as unstable (Unity issue UUM-138158).
- Mechanism: not stated.
- Conditions: any automated GPU-time assertion on a Windows player.
- Applies to: Windows standalone; API not stated.
- Unity 6.7: available, with this caveat.
- Implementation: discard warm-up frames; fail the run, not the check, when the sample count stays 0.
- Correctness: a silent 0 ns must not pass a regression gate.
- Verify: hardware.
- Evidence: E1 (comment in 6.7 package test source)
- Sources: Core RP ProfilingSamplerWithCommandBufferTests.cs
- Overlaps: rendering-profiler-gpu-tools.md (GPU module support list) does not cover Recorder.

### PRF-F04: FrameTimingManager and ProfilerRecorder GPU counters give whole-frame time only; use markers for one pass
- Topics: measurement
- Claim: whole-frame `gpuFrameTime` cannot attribute a change to a pass; per-pass needs F01 or an external tool. No built-in `ProfilerRecorder` hardware counter (occupancy, cache, bandwidth) was found; list what a platform offers with `ProfilerRecorderHandle.GetAvailable`.
- Mechanism: engine-level timers, not vendor counters.
- Conditions: whole-frame A/B is valid only when everything else is fixed.
- Applies to: all.
- Unity 6.7: available; details in frame-timing-manager.md (not repeated).
- Implementation: enumerate handles once in a development player.
- Correctness: TBDR frame GPU time can exceed frame time.
- Verify: hardware.
- Evidence: E0 for "no hardware counters" (absence in pages read)
- Sources: https://docs.unity.com/en-us/engine/6000.7/script-reference/unity/profiling/profilerrecorder
- Overlaps: frame-timing-manager.md, agrees.

### PRF-F05: Isolate one workload before comparing
- Topics: measurement
- Claim: fixed camera, content and render resolution (dynamic resolution off), `QualitySettings.vSyncCount = 0`, `Application.targetFrameRate = -1`, repeat the pass enough to dwarf timer noise, drop warm-up frames, report median and spread over many frames, record GPU name, API, driver version.
- Mechanism: VSync and frame caps let GPU clocks drop; first use compiles shaders/PSOs.
- Conditions: mobile enforces VSync (mobile.md), so compare GPU time, not FPS. Repeated full-screen draws with blending or depth change the workload (cache reuse, early-Z).
- Applies to: all.
- Unity 6.7: available.
- Implementation: template PRF-F30.
- Correctness: repeats measure a warm-cache case; say so.
- Verify: hardware; run A twice (A/A) to get the noise floor.
- Evidence: E0 (standard practice)
- Sources: none specific
- Overlaps: measurement/capture-procedure.md, measurement-traps.md (CPU side).

### PRF-F06: A/B by keyword or second material in the same build, interleaved
- Topics: measurement, compilation-variants
- Claim: switch `LocalKeyword` or material per block (ABBA), so thermal and clock drift hit both sides. Confirm in Frame Debugger or a capture which variant ran.
- Mechanism: drift is time-correlated.
- Conditions: a `shader_feature` variant absent from the build silently falls back; use `multi_compile` or keep both materials in the build. `dynamic_branch` measures a branch, not two specialized programs.
- Applies to: all.
- Unity 6.7: available.
- Implementation: `material.SetKeyword(kw, on)`.
- Correctness: compare images too (F27).
- Verify: hardware.
- Evidence: E0
- Sources: none specific
- Overlaps: U67-F14 (keyword types).

### PRF-F07: Shader Inspector "Compile and show code" is the static view per API
- Topics: compilation-variants, measurement, unity-compat
- Claim: targets D3D (DXBC), GLES3x and OpenGLCore (GLSL), Metal (MSL), Vulkan (SPIR-V), WebGPU (WGSL); choices are current device, current build platform, all, custom; variant count/list and "Skip unused shader_features"; "Preprocess only" and "Strip #line directives". Code shaders only.
- Mechanism: runs Unity's per-API compiler path.
- Conditions: output is intermediate code, not the GPU's machine code; the driver compiles it again.
- Applies to: all listed APIs.
- Unity 6.7: available. DXIL (D3D12 with DXC) is not listed: whether it can be shown is unverified.
- Implementation: Inspector button; for compute shaders see open questions.
- Correctness: check the keyword set you ship.
- Verify: static.
- Evidence: E1 (manual)
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/class-shader-importer
- Overlaps: U67-F01, HLC findings use it; consistent.

### PRF-F08: Shader Graph: use "View Generated Shader", then compile that
- Topics: shader-graph, measurement
- Claim: the asset button opens generated code with all passes and targets; "Compile and show code" does not apply to graphs.
- Mechanism: graph importer generates ShaderLab/HLSL.
- Conditions: the text is HLSL source, not compiled code; save it as a `.shader` to compile it.
- Applies to: URP/HDRP graphs.
- Unity 6.7: available.
- Implementation: Inspector on the `.shadergraph` asset.
- Correctness: edits to a saved copy drift from the graph.
- Verify: static.
- Evidence: E1 (6.7 package docs)
- Sources: com.unity.shadergraph `Documentation~/Shader-Graph-Asset.md`
- Overlaps: authoring shader topics; knowledge/rendering-engine/shader-graph-compile-log.md not checked.

### PRF-F09: Debug symbols for captures: `#pragma enable_debug_symbols`, remove before release
- Topics: compilation-variants, measurement
- Claim: 6.7 PIX and Visual Studio pages use `enable_debug_symbols`; it can hurt performance and make compiles non-deterministic. Package sources still contain the older `enable_d3d11_debug_symbols`.
- Mechanism: keeps names and source in the bytecode (DXC `/Zi` is what Nsight needs for source correlation).
- Conditions: use for attribution; take final timings without it.
- Applies to: D3D11/D3D12 documented.
- Unity 6.7: available.
- Implementation: add to the pass while profiling.
- Correctness: never ship it.
- Verify: hardware (source appears in the capture).
- Evidence: E1 (manual)
- Sources: the two shader-debugging manual pages; Nsight Shader Profiler guide
- Overlaps: rendering-profiler-gpu-tools.md (RenderDoc line) agrees.

### PRF-F10: Mali Offline Compiler: registers, spilling, cycles per pipe from ESSL or SPIR-V
- Topics: measurement, gpu-architecture, precision
- Claim: reports work and uniform registers, stack spilling, 16-bit arithmetic share, total/shortest/longest path cycles per unit with a bound unit, and properties such as late ZS test/update, modifiable coverage (discard), side effects, uniform computation. Thread capacity halves above 32 work registers (Bifrost/Valhall tables), above 4 on Midgard.
- Mechanism: compiles for a chosen Mali core offline.
- Conditions: knows no uniform values, sampler state or cache misses; longest path can be N/A (uniform loop bound).
- Applies to: Mali/Immortalis; GLES, Vulkan, OpenCL.
- Unity 6.7: needs equivalent: split Unity's GLES3x output into one `.vert`/`.frag`/`.comp` per stage, or take a binary `.spv` (e.g. from a capture); Unity's Vulkan listing is text.
- Implementation: `malioc -c Mali-G72 shader.frag`; `malioc --vulkan --spirv x.spv`.
- Correctness: cycles are per thread per core, not milliseconds.
- Verify: static; confirm with Streamline or timers.
- Evidence: E1 (user guide 8.1); Unity feeding steps E0 (not run)
- Sources: https://documentation-service.arm.com/static/64d48d03d266282e0131d8f7
- Overlaps: none in knowledge/.

### PRF-F11: RGA: AMD ISA, VGPR pressure, scratch use without AMD hardware for Vulkan offline and D3D11 paths
- Topics: measurement, gpu-architecture
- Claim: CLI modes `dx11`, `dx12`, `vulkan`, `vk-offline`, `vk-offline-spv`, `vk-offline-spv-txt`; gives ISA, register and LDS/scratch usage, live VGPR analysis. Vulkan offline needs no AMD driver; DX12 and live Vulkan do. The README says live-driver Vulkan matches real behaviour better. `dx11` compiles via `D3DCompiler_47.dll`.
- Mechanism: AMD compiler backends.
- Conditions: offline results can differ from the shipped driver.
- Applies to: GCN, RDNA.
- Unity 6.7: needs equivalent: feed SPIR-V from Unity's Vulkan build, or preprocessed HLSL for DX modes (include paths, unverified).
- Implementation: `rga -s <mode> -h`.
- Correctness: scratch above 0 suggests spilling or indexed temporaries.
- Verify: static.
- Evidence: E1
- Sources: https://gpuopen.com/rga/ , RGA README
- Overlaps: none.

### PRF-F12: Adreno Offline Compiler: instruction counts, registers, memory access from SPIR-V, GLSL or HLSL
- Topics: measurement
- Claim: command-line tool (via Qualcomm Package Manager, account needed); Snapdragon Profiler uses the same analysis for captured shaders.
- Mechanism: Adreno compiler.
- Conditions: match version to the target driver family.
- Applies to: Adreno; Vulkan, GLES.
- Unity 6.7: needs equivalent (export SPIR-V or GLSL as in F10).
- Implementation: see the tool's OfflineCompiler.html.
- Correctness: static numbers only.
- Verify: static.
- Evidence: E1 (vendor blog)
- Sources: Qualcomm blog
- Overlaps: none.

### PRF-F13: Shader Playground is for comparing compiler outputs, not for Unity verification
- Topics: measurement, compilation-variants
- Claim: web front end to DXC, FXC, glslang, SPIRV-Cross, HLSLcc, Mali and PowerVR compilers, RGA and more.
- Mechanism: runs hosted compilers.
- Conditions: compiler versions and flags differ from Unity's; no Unity includes or macros. Uploading project shader source sends it to a third party.
- Applies to: all.
- Unity 6.7: not a Unity tool.
- Implementation: tiny original snippets only.
- Correctness: never quote its numbers as Unity's.
- Verify: static.
- Evidence: E1 (README)
- Sources: https://github.com/tgjones/shader-playground
- Overlaps: none.

### PRF-F14: Core RP's com.unity.shaderanalysis automates report diffs, but platform support is unverified
- Topics: measurement, unity-compat
- Claim: package 1.0.0 builds per-pass/per-kernel, per-variant compiler performance reports, exports CSV, diffs against a stored reference.
- Mechanism: calls platform shader compilers.
- Conditions: readme's file example is a console platform; needs that platform's tools.
- Applies to: unknown.
- Unity 6.7: bundled; which targets work is unverified.
- Implementation: "Build Report", "Diff with ref".
- Correctness: static reports only.
- Verify: static.
- Evidence: E1 (package readme)
- Sources: com.unity.shaderanalysis Readme.md
- Overlaps: none.

### PRF-F15: RenderDoc: per-event GPU duration, pipeline statistics, vendor counters
- Topics: measurement
- Claim: generic counters include EventGPUDuration (two timestamps), VS/PS/CS invocations, rasterized primitives, SamplesPassed; AMD counters need a supported AMD GPU, NVIDIA libraries are added by hand; results export to CSV.
- Mechanism: replays the capture per event.
- Conditions: replay timing is not the live frame; on tile-based GPUs per-draw time is not meaningful (Meta's note on its fork).
- Applies to: D3D11, D3D12, Vulkan, GL.
- Unity 6.7: available (integration covered elsewhere).
- Implementation: PSInvocations vs SamplesPassed vs pixels of the target for overdraw/early-Z.
- Correctness: use relative ranking, confirm totals with in-game timers.
- Verify: hardware.
- Evidence: E1
- Sources: renderdoc.org counters pages; https://developers.meta.com/horizon/blog/renderdoc-for-oculus/ (search summary)
- Overlaps: rendering-profiler-gpu-tools.md has loading only.

### PRF-F16: PIX: two different durations; D3D12 captures only
- Topics: measurement
- Claim: Execution Duration (start to end of pipe) inflates work that overlaps others; EOP Duration (between end-of-pipe stamps) can be near zero for overlapped work. Vendor counters via IHV plugin; occupancy on some GPUs. GPU captures run async-compute work serially.
- Mechanism: pipelined, parallel GPU.
- Conditions: isolate the event or compare pass totals.
- Applies to: Direct3D 12 on Windows/Xbox.
- Unity 6.7: available with a D3D12 player; switching a D3D11 project to D3D12 changes what you measure.
- Implementation: Collect Timing Data, then counters.
- Correctness: replay needs the same GPU and driver.
- Verify: hardware.
- Evidence: E1
- Sources: PIX GPU captures page
- Overlaps: profiling-tools.md agrees (PIX = DirectX 12).

### PRF-F17: Nsight Graphics: GPU Trace for unit throughput and cache rates, Shader Profiler for stall reasons
- Topics: measurement, gpu-architecture
- Claim: GPU Trace shows per-unit % of peak, cache hit rates, memory throughput; Shader Profiler shows registers per thread, warp stall reasons (e.g. TEX throttle, long scoreboard, barrier, math pipe throttle), source and assembly correlation, divergence cost.
- Mechanism: NVIDIA hardware sampling.
- Conditions: D3D12 and Vulkan only for the Shader Profiler; needs debug info.
- Applies to: NVIDIA.
- Unity 6.7: available on D3D12/Vulkan players.
- Implementation: enable Real-Time Shader Profiling in the trace.
- Correctness: not applicable.
- Verify: hardware.
- Evidence: E1
- Sources: Nsight page and Shader Profiler guide
- Overlaps: profiling-tools.md names Nsight only.

### PRF-F18: RGP (wavefront occupancy, barriers, per-instruction timing) needs D3D12 or Vulkan and RDNA or newer
- Topics: measurement, gpu-architecture, wave-ops
- Claim: captured through Radeon Developer Panel.
- Mechanism: AMD thread tracing.
- Conditions: D3D11 Unity players cannot be captured.
- Applies to: AMD RDNA+.
- Unity 6.7: available on D3D12/Vulkan players.
- Implementation: capture, then Instruction Timing on the pass.
- Correctness: not applicable.
- Verify: hardware.
- Evidence: E1 (vendor page, via search summary)
- Sources: https://gpuopen.com/rgp/
- Overlaps: none.

### PRF-F19: Mobile and Apple: AGI, Streamline/Frame Advisor, Xcode Metal debugger
- Topics: measurement, platform
- Claim: AGI does system counter profiling (Adreno, Mali, PowerVR) and Vulkan/GLES frame profiling. Xcode gives per-pass and per-line shader cost, occupancy, limiter and bandwidth counters, serial or concurrent GPU mode and a set performance state; heat maps and cost graph need A17 Pro/M3 or later.
- Mechanism: platform counters.
- Conditions: device-specific.
- Applies to: as listed; Metal for Xcode.
- Unity 6.7: available with device builds.
- Implementation: fix the Xcode performance state before comparing.
- Correctness: tile-based GPUs overlap vertex and fragment work; compare pass totals.
- Verify: hardware.
- Evidence: E1
- Sources: AGI and Apple pages
- Overlaps: profiling-tools.md, mobile-profiling.md (tool names, System Metrics Mali), agrees.

### PRF-F20: Intel GPA is end-of-life (2025.1 final)
- Topics: measurement, platform
- Claim: Intel states no further fixes, support ended, discontinued in 2026. APIs were DirectX, OpenGL, Vulkan.
- Mechanism: not applicable.
- Conditions: on Intel GPUs use PIX counters (D3D12) or RenderDoc; VTune for hotspots not checked here.
- Applies to: Intel.
- Unity 6.7: not a Unity feature.
- Implementation: drop it from the tool matrix or mark it retired.
- Correctness: not applicable.
- Verify: static (vendor page).
- Evidence: E1
- Sources: Intel GPA overview page
- Overlaps: profiling-tools.md lists "Intel GPA (Intel only)" as current: outdated.

### PRF-F21: NVIDIA Peak-Performance-Percentage: find the unit nearest its peak, then act by threshold
- Topics: measurement, gpu-architecture
- Claim: for one expensive range read top unit SOL%: above 80% remove work from that unit; below 60% fix inefficiency to raise it; between, both. If the SM is top, its throughput for active cycles above 80% means issue-limited (more occupancy will not help), below 60% means raise occupancy/reduce stalls. Cache hit below 70% is poor.
- Mechanism: achieved over theoretical throughput per unit.
- Conditions: thresholds are NVIDIA's (2019, Kepler to Turing metrics); the article's Range Profiler is superseded by GPU Trace.
- Applies to: NVIDIA; the "name the bound unit first" principle transfers.
- Unity 6.7: available as method.
- Implementation: F17.
- Correctness: not applicable.
- Verify: hardware.
- Evidence: E1
- Sources: NVIDIA PPP article
- Overlaps: cpu-vs-gpu-bound.md stops at CPU vs GPU.

### PRF-F22: Roofline: attainable GFLOP/s = min(peak compute, peak bandwidth x intensity)
- Topics: measurement, algorithms
- Claim: intensity = arithmetic ops per byte moved to DRAM. Below the ridge (peak compute / peak bandwidth) the kernel is bandwidth-bound, above it compute-bound.
- Mechanism: two hardware ceilings.
- Conditions: needs measured ceilings and bytes; caches, texture units and fixed function break the simple form. Counting bytes from source is an estimate.
- Applies to: mainly compute shaders.
- Unity 6.7: method only; counters from F15-F19.
- Implementation: microbenchmark both ceilings per device.
- Correctness: not applicable.
- Verify: hardware.
- Evidence: E2
- Sources: Williams, Waterman, Patterson TR EECS-2008-134
- Overlaps: none.

### PRF-F23: Quick bound-unit tests by changing one input
- Topics: measurement, texture-sampling
- Claim: change one thing and watch GPU ms: resolution (pixel/bandwidth), texture mip or a 1x1 texture (texture bandwidth/cache), render-target format or MSAA (ROP/bandwidth), arithmetic removed but fetches kept (ALU), vertex count (geometry), dispatch size (compute scaling).
- Mechanism: only the bound resource moves the time.
- Conditions: the compiler may delete work whose result is unused; check compiled code. Overlapping passes hide changes.
- Applies to: all.
- Unity 6.7: available.
- Implementation: keyword or material variants (F06).
- Correctness: diagnostic builds only.
- Verify: hardware.
- Evidence: E0
- Sources: none specific
- Overlaps: cpu-vs-gpu-bound.md (resolution test), agrees; render-bottleneck-causes.md not read.

### PRF-F24: Overdraw and early-Z: visual view for where, counters for how much
- Topics: measurement, shaderlab-state
- Claim: URP Rendering Debugger overdraw modes show layers (a Unity issue report says only URP's own shaders are supported); count PSInvocations/SamplesPassed (F15); malioc flags discard and depth writes that force late ZS (F10).
- Mechanism: early depth rejection stops shading.
- Conditions: the overdraw view is not a count of shaded pixels after early-Z or hidden surface removal.
- Applies to: all; HSR GPUs differ.
- Unity 6.7: available.
- Implementation: compare with and without depth prepass/sorting.
- Correctness: custom shaders may be missing from the view.
- Verify: hardware (counters); static (late-ZS properties).
- Evidence: E1; issue-report limit not checked on 6.7
- Sources: malioc guide; RenderDoc counters
- Overlaps: overdraw-render-queue.md, urp-tile-vrs-depth-fetch.md not re-read; rendering-debug-tools.md covers the debugger.

### PRF-F25: Sustained mobile runs: start cool, log thermal headroom, fix clocks for A/B
- Topics: measurement, platform
- Claim: Android `cmd power set-fixed-performance-mode-enabled true` bounds CPU and GPU clocks (API 30+, device-dependent, not maximum speed, can still overheat). `getThermalHeadroom` 1.0 = severe throttling; poll at most every 10 s or it returns NaN; some devices lack it.
- Mechanism: DVFS and thermal throttling.
- Conditions: fixed mode for comparisons; a separate long uncapped-mode soak for what players get.
- Applies to: Android; iOS has no equivalent found here.
- Unity 6.7: Adaptive Performance exposes thermal state (mobile.md).
- Implementation: log time, frame time, thermal state together.
- Correctness: results in fixed mode are not shipping performance.
- Verify: hardware.
- Evidence: E1
- Sources: Android ADPF thermal and fixed-performance pages
- Overlaps: mobile.md, mobile-profiling.md (cool 10-15 min), agrees.

### PRF-F26: Energy needs its own measurement
- Topics: measurement, platform, precision
- Claim: fewer ms at capped frame rate does not prove less energy; use platform energy/power counters (AGI battery/power rails, Xcode). Arm says 16-bit arithmetic improves energy efficiency even where speed is unchanged.
- Mechanism: clocks, bandwidth and unit activity set power.
- Conditions: compare at equal frame rate, resolution and thermal start.
- Applies to: mobile.
- Unity 6.7: external tools.
- Implementation: long run, unplugged.
- Correctness: not applicable.
- Verify: hardware.
- Evidence: E1 (Arm statement), E0 (method)
- Sources: malioc guide; AGI page
- Overlaps: mobile.md (frame-time margin for heat).

### PRF-F27: Compare quality and numbers, not just time: FLIP for images, max error for compute
- Topics: correctness, precision, measurement
- Claim: render both variants at a fixed frame and seed to the same target; FLIP (LDR or HDR) for perceptual error, PSNR = 10 log10(peak^2 / MSE) as a scalar; for numeric kernels read back buffers and report max abs and max relative error plus NaN/Inf count against a float32 reference on inputs covering the range ends.
- Mechanism: PSNR averages away local artefacts; max error exposes them.
- Conditions: float32 is a reference, not ground truth; use an offline double reference for accumulations.
- Applies to: all; run on the target GPU, since desktop `half` is 32-bit by default (U67-F06).
- Unity 6.7: `AsyncGPUReadback`; FLIP is external (BSD-3).
- Implementation: `pip install flip-evaluator`; `flip -r ref.png -t test.png`.
- Correctness: compare in linear or in the space FLIP expects (PNG = display-referred); EXR for HDR.
- Verify: hardware.
- Evidence: E2 (FLIP), E0 (protocol)
- Sources: https://github.com/NVlabs/flip
- Overlaps: none.

### PRF-F28: Do not expect bit-identical results across GPUs or compilers
- Topics: correctness, precision
- Claim: D3D11 rules bound error (add/mul within 0.5 ULP with truncation allowed, sqrt/rcp 1 ULP, fused mad/dot only as accurate as the worst unfused order), flush 32-bit denormals, and keep NaN propagation but not NaN bits.
- Mechanism: rounding freedom, fusion, compiler reassociation.
- Conditions: determinism tests: same GPU+driver+build may assert exact equality; across devices assert a tolerance. `precise` limits reassociation/fusion, not per-operation precision. Atomics and wave-op order add nondeterminism in float reductions.
- Applies to: D3D11 rules; other APIs have their own.
- Unity 6.7: available (`precise`; see HLC on Metal).
- Implementation: tolerance per output, set from measured spread.
- Correctness: CPU-GPU lockstep on float results is unsafe.
- Verify: hardware, several vendors.
- Evidence: E1
- Sources: D3D11 floating-point rules
- Overlaps: U67-F21 (fast-math differs), agrees.

### PRF-F29: Regression check: stored per-device baseline of GPU ns, registers and variant count
- Topics: measurement
- Claim: two gates: static (compiler report: registers, spilling, cycles, variant count) on every change; runtime median GPU ns on a fixed device, failing above baseline plus the measured A/A noise.
- Mechanism: static catches compile regressions cheaply; only hardware catches time.
- Conditions: key baselines by device, driver, API, resolution; re-baseline on upgrades. Batch-mode `-nographics` runs have no GPU.
- Applies to: all.
- Unity 6.7: Performance Testing package 6.7.0 (`Measure.Custom` with the recorder value, or `Measure.Frames` with warm-up and measurement counts). Whether its `ProfilerMarkers` collects GPU time: unverified, so do not rely on it.
- Implementation: PlayMode test around F30.
- Correctness: never gate on static estimates as if they were time.
- Verify: both.
- Evidence: E1 (package docs), E0 (gate design)
- Sources: com.unity.test-framework.performance docs
- Overlaps: unity-performance-testing.md, perf-regression-guardrails.md (not re-read).

### PRF-F30: Minimal original benchmark template (not run)
- Topics: measurement, compute
- Claim: one dispatch repeated, one GPU marker, median after warm-up.
- Mechanism: F01, F05.
- Conditions: compute kernel here; for a fragment pass draw a full-screen triangle into a fixed `RenderTexture` instead. TBDR: give the pass its own render pass.
- Applies to: devices with compute and `supportsGpuRecorder`.
- Unity 6.7: available APIs; not compiled.
- Implementation:
```csharp
// Start:  QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
var marker = new ProfilerMarker(ProfilerCategory.Render, "Bench", MarkerFlags.SampleGPU);
var rec = new ProfilerRecorder(marker, 1, ProfilerRecorderOptions.GpuRecorder |
    ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.WrapAroundWhenCapacityReached);
rec.Start();
var cmd = new CommandBuffer();
cmd.BeginSample(marker);
for (int i = 0; i < repeats; i++) cmd.DispatchCompute(cs, kernel, gx, gy, 1);
cmd.EndSample(marker);
// Update: Graphics.ExecuteCommandBuffer(cmd); after warm-up, add rec.LastValue if > 0.
// End:    sort, report median and p95, SystemInfo GPU/API/driver; dispose rec and cmd.
```
- Correctness: LastValue lags several frames; keep the workload constant for the whole run.
- Verify: hardware; A/A first.
- Evidence: E0 (assembled from 6.7 source usage)
- Sources: Core RP ProfilingScope.cs
- Overlaps: none.

## Rejected
- "Compile and show code gives the instruction count the GPU runs": DXBC/SPIR-V is recompiled by the driver.
- Lower malioc/RGA cycle or instruction count means faster frame: ignores bound unit, caches, overdraw, clocks.
- FPS as the A/B metric: non-linear, capped by VSync; use GPU ms.
- Intel GPA as a current recommendation: end-of-life (F20).
- Higher occupancy always better: NVIDIA's own method says it does not help an issue-limited SM.

## Open questions
- Which Unity 6.7 platform/API pairs report `supportsGpuRecorder` (Vulkan, Metal, GLES), and does it work with Graphics Jobs (the GPU Profiler module does not)?
- Does the GpuRecorder option work in release players? Docs only promise samplers in Editor and development players.
- Meaning of per-marker timings inside Render Graph merged native passes on TBDR GPUs.
- Compute shader "Compile and show code" output per API, and DXIL/DXC output for D3D12: not read in 6.7 docs.
- Exact layout of Unity's GLES3x/Vulkan listing for feeding malioc/AOC (needs one Editor run).
- Arm Streamline counter names (early-ZS, bandwidth) not fetched.
- Recorder delay: docs say 3 frames, `ProfilingSampler` comments say previous frame.

## Discovered sources
- RenderDoc for Oculus / Meta fork docs: https://developers.meta.com/horizon/blog/renderdoc-for-oculus/ (tile timing on Quest)
- Live VGPR analysis with RGA: https://gpuopen.com/learn/live-vgpr-analysis-radeon-gpu-analyzer/
- Instruction Roofline / hierarchical GPU roofline: https://escholarship.org/content/qt6vm033sj/qt6vm033sj.pdf
- Unity Graphics Test Framework (image asserts), not bundled in the Editor; not reviewed
