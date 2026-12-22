# GAP: open gaps from open-questions.md, answered from documentation and source

Reading only: no Unity run, no GPU run, nothing executed from the Editor folder. Binary files were only scanned
for strings (`grep -a`, a UTF-16 string scan); a string shows that a component or argument is present in the
shipping binary, not that a given compile uses it.

## Gap status

| Gap (open-questions.md, "Gaps") | Status | Finding |
| :- | :- | :- |
| `[WaveSize]`; wave ops outside D3D12 | partly answered; WaveSize needs probe | F03, F04 |
| WebGPU shader compile path | answered | F01 |
| Groupshared limit; `SystemInfo.computeSubGroupSize` | answered (limits per API); per-API value needs probe | F05, F06 |
| int64 and 64-bit atomics per API; mesh shaders, bindless | answered from API docs; Unity per-device check needs probe | F07 |
| Xe2, RDNA4, RTX 50 game guides | no source (RDNA4: only WMMA/matrix-core notes, not exposed in Unity) | - |
| DSK figures from a summarizing fetch | process item, not answerable here | - |
| Vulkan layout flag; DXC to Metal; shipping vs public HLSLcc; DXC shader model | partly answered; layout flag needs probe | F02, F03, F09 |
| Core RP `WaveReadLaneFirst` identity | answered | F08 |
| Dependent texture chains, live ranges | no source | - |
| `shader-build-settings.md` DXC bullet | answered by the manual (fix belongs to the existing-topics agent) | F01 |
| GPU occlusion sphere vs OBB | answered: 6.7 manual still says sphere | F17 |
| GRD depth pyramid barriers on WebGPU | needs probe (done by PRB-F09, E4) | - |
| UGS coverage list; FastACos/FastSRGBToLinear | out of scope; bounds measured by NUM (skipped) | - |
| `shaders-recipes.md`, `urp-tile-vrs-depth-fetch.md`, depth priming | fix candidates for the existing-topics agent | - |
| MOB: unified memory | answered | F12 |
| MOB: half literals | needs probe (PRB-F01 covers `half`) | - |
| MOB: ASTC decode mode | answered (no Unity control); runtime use needs probe | F13 |
| MOB: GLES framebuffer fetch | answered | F14 |
| Intel GPA EOL | fix candidate for the existing-topics agent | - |
| PRF: GPU Recorder per platform and in release players | partly answered; per-platform list needs probe | F15 |
| PRF: merged-pass timing, DXIL listings, Streamline | no source / needs probe | - |
| `GPUSort` non-power-of-two | needs probe (done by PRB-F08, E4 run) | - |
| `globallycoherent` in HLSLcc and Metal; hidden counters | answered (public source) | F09, F10 |
| Decoupled Fallback (SPAA 2025) | answered | F11 |
| W1, W2, NUM fix candidates; NUM gaps | other agents / needs probe | - |
| Shader Precision Model "Unified" vs "Uniform" | answered: "Unified" | F16 |

## Sources reviewed
- Unity 6000.7 offline manual and scripting API bundled with Editor 6000.7.1f1: `<Unity install>/Editor/Data/Documentation/en/Manual/` and `.../ScriptReference/` (pages: shader-compilation, shader-dxc-compiler, class-ShaderImporter, SL-ShaderCompileTargets, SL-Pragma-require, SL-Use16BitPrecisionInShaders, playersettings-windows and the other Player settings pages, WebGPU-limitations, web-graphics-apis-intro, webgpu-device-filter-limits-features, urp/render-graph-framebuffer-fetch, writing-shader-grabpass, shader-branching-platform, urp/gpu-culling, ProfilerGPU, frame-timing-manager-enable, texture-type-default; API: SystemInfo-computeSubGroupSize, SystemInfo-supportsGpuRecorder, Profiling.Recorder, ProfilerRecorderOptions.GpuRecorder, ShaderPrecisionModel, Rendering.BuiltinShaderDefine.UNITY_UNIFIED_SHADER_PRECISION_MODEL). Online equivalents under https://docs.unity3d.com/6000.7/Documentation/ (retrieved 2026-12-22; revision 6000.7; licence Unity terms, facts only; status done)
- Unity 6000.7.1f1 binaries, string scan only: `<Unity install>/Editor/Data/Tools/UnityShaderCompiler.exe`, `dxcompiler.dll` and `dxil.dll` (file version 1.10.0.1), `spirv-cross-c-shared.dll`, `D3DCompiler_47.dll` (10.0.18362.1); `Managed/UnityEngine/UnityEditor.CoreModule.dll`; Android player `PlaybackEngines/AndroidPlayer/Variations/il2cpp/Release/Libs/arm64-v8a/libunity.so` (retrieved 2026-12-22; proprietary, facts only; status done)
- com.unity.render-pipelines.core@17.7.0 `ShaderLibrary/Common.hlsl`, `Threading.hlsl`, `ThreadingSM6Impl.hlsl`, `ThreadingEmuImpl.hlsl`, `API/*.hlsl`; com.unity.render-pipelines.high-definition@17.7.0 `Runtime/ShaderLibrary/ShaderVariablesFunctions.hlsl`; `<Unity install>/Editor/Data/Resources/CGIncludes/HLSLSupport.cginc` (retrieved 2026-12-22; Unity Companion License; status done)
- Unity-Technologies/HLSLcc public repository: https://github.com/Unity-Technologies/HLSLcc (retrieved 2026-12-22; commit 3ea1fcd6bd0ac445bc078de0bf32f0950188577b, 2020-09-23; licence MIT; status partial: `toGLSLDeclaration.cpp`, `toGLSLInstruction.cpp`, `toMetalInstruction.cpp`, `decode.cpp`)
- DXC SPIR-V codegen doc: https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/SPIR-V.rst (retrieved 2026-12-22; commit 9c9779de; licence University of Illinois/NCSA; status partial: layout rules, flags)
- HLSL SM 6.6 Int64 and Float Atomics: https://microsoft.github.io/DirectX-Specs/d3d/HLSL_SM_6_6_Int64_and_Float_Atomics.html (retrieved 2026-12-22; licence not stated on page; status done)
- Vulkan specification, Limits chapter: https://docs.vulkan.org/spec/latest/chapters/limits.html (retrieved 2026-12-22; latest; licence Khronos CC BY 4.0; status partial: compute limits, subgroupSize)
- VK_EXT_astc_decode_mode: https://docs.vulkan.org/refpages/latest/refpages/source/VK_EXT_astc_decode_mode.html (retrieved 2026-12-22; revision 1; licence Khronos CC BY 4.0; status done)
- MDN GPUSupportedLimits: https://developer.mozilla.org/en-US/docs/Web/API/GPUSupportedLimits (retrieved 2026-12-22; licence CC BY-SA 2.5; status partial)
- Apple Metal Feature Set Tables (PDF): https://developer.apple.com/metal/Metal-Feature-Set-Tables.pdf (retrieved 2026-12-22; edition listing Apple10/M6; Apple proprietary, facts only; status partial: limits, 64-bit atomics)
- Apple, Choosing a resource storage mode for Apple GPUs: https://developer.apple.com/documentation/metal/choosing-a-resource-storage-mode-for-apple-gpus (retrieved 2026-12-22 via the page's JSON; Apple proprietary, facts only; status done)
- Smith, Levien, Owens, "Decoupled Fallback: A Portable Single-Pass GPU Scan", SPAA 2025, pp. 255-268, https://doi.org/10.1145/3694906.3743326, copy at https://escholarship.org/uc/item/0bk9z4bt (retrieved 2026-12-22; ACM notice: personal or classroom use permitted, copyright held by the authors; status done: abstract, sections 1, 4.2, 5)

## Findings

### GAP-F01: WebGPU shaders compile FXC, then HLSLcc, then Tint to WGSL
- Topics: compilation-variants, platform, unity-compat
- Claim: the 6.7 Shader Importer page lists WebGPU output as WGSL. `HLSLSupport.cginc` groups `SHADER_API_WEBGPU` with the HLSLcc APIs (`UNITY_COMPILER_HLSLCC`). The shipping `UnityShaderCompiler.exe` embeds Google's Tint with its SPIR-V reader (`reader@spirv@tint`, 24 symbols) and WGSL writer (no WGSL reader, no MSL/HLSL/GLSL writers), plus an `HLSLccReflectionWebGPU` class and `%s.wgsl` dump names. So HLSLcc output reaches WGSL through SPIR-V and Tint; that the SPIR-V comes from glslang, as on Vulkan, is inferred.
- Mechanism: WebGPU inherits FXC's limits (no SM6, no wave ops, no int64, no native 16-bit; the manual's WebGPU limitation list), plus Tint/WGSL rules (barriers only in uniform control flow).
- Conditions: wave keywords and `use_dxc` give no WebGPU benefit; DXC is not in this path.
- Applies to: WebGPU; all stages; FXC + HLSLcc + Tint.
- Unity 6.7: available as is; test `UNITY_COMPILER_HLSLCC`.
- Correctness: manual-listed WebGPU rules apply (no `RWBuffer`, limited storage formats, no sync readback).
- Verify: inspect compiled WGSL (PRB used `ShaderUtil.CompileComputeShaderVariant` with `GraphicsDeviceType.WebGPU`, PRB-F09).
- Evidence: E1 (manual pages class-ShaderImporter, WebGPU-limitations; binary strings). PRB-F01/F09 read compiled WGSL with HLSLcc names (E4 for "HLSLcc front end").
- Sources: <Unity install> manual class-ShaderImporter, shader-compilation, WebGPU-limitations; UnityShaderCompiler.exe strings.
- Overlaps: `knowledge/shaders/unity-shader-compatibility.md` said "WebGPU's path is undocumented": edited. The manual's compiler list (shader-compilation) still omits WebGPU.

### GAP-F02: Unity's DXC path to Metal is DXC to SPIR-V to SPIRV-Cross
- Topics: compilation-variants, platform
- Claim: the Editor ships `spirv-cross-c-shared.dll`; the compiler holds `spvc_*` calls and messages `DXC SPIRV-Cross error: %s`, `DXC: Metal %s stage input ...`, `DXC: 'outputtopology("point")' is not supported for Metal hull stage`. No Metal Shader Converter (`IRCompiler`, `metal_irconverter`) strings exist. The Metal DXC path therefore compiles HLSL to SPIR-V with DXC and converts it to MSL with SPIRV-Cross.
- Mechanism: semantics SPIR-V cannot carry or SPIRV-Cross cannot express in MSL are lost (see F09 for HLSLcc; DXC path behaviour of `globallycoherent` unverified).
- Conditions: only for the experimental DXC variants on Metal (device keywords, `use_dxc`).
- Applies to: Metal; DXC (experimental per manual).
- Unity 6.7: experimental, "not ready for production use" (manual shader-dxc-compiler).
- Correctness: PRB-F07 saw SPIRV-Cross emit `packed_float3` for structured buffers (layout kept).
- Verify: compiled MSL of a `use_dxc` pass (SPIRV-Cross header comments, `packed_` types).
- Evidence: E1 (binary strings; manual).
- Sources: UnityShaderCompiler.exe and Tools folder; manual shader-dxc-compiler.
- Overlaps: none; HLC open question answered.

### GAP-F03: DXC arguments present in the 6.7 compiler: HLSL 2018, SM 6.0 to 6.8 profiles, both Vulkan layout flags
- Topics: compilation-variants, memory-layout, precision
- Claim: UTF-16 argument strings in `UnityShaderCompiler.exe`: `-HV` with `2018` (no `2021`), `-Zpc`, `-enable-16bit-types`, `-spirv`, `-fspv-reflect`, `-fspv-target-env=vulkan1.0` and `vulkan1.1`, `-fvk-use-dx-layout` and `-fvk-use-gl-layout`, `-fvk-invert-y`, `-fvk-use-dx-position-w`, `-fvk-stage-io-order=decl`, `-fvk-auto-shift-bindings`, `-Oconfig=-O,--convert-relaxed-to-half`, `-Qstrip_reflect`. Profiles `vs/ps/cs/gs/hs/ds_6_0`, `_6_1`, `_6_2`, `_6_5`, `_6_6`, `_6_8` and `lib_6_3`, `lib_6_6`. `dxcompiler.dll` file version 1.10.0.1.
- Mechanism: HLSL 2018 means no templates or operator overloading and non-short-circuit `&&`/`||` (HLSL 2021 features), if `-HV 2018` is always passed. `--convert-relaxed-to-half` turns `RelaxedPrecision` (min16float) SPIR-V into real 16-bit ops, likely only for the native 16-bit variant. Which layout flag is used per API cannot be read from strings: both exist.
- Conditions: DXC variants only (D3D12 production; Vulkan, Metal experimental).
- Unity 6.7: unverified per compile.
- Correctness: PRB-F07: DXC Vulkan gave D3D-matching offsets for `{float3; float}` and `{float; float3}`; DXC's default vector-relaxed std430 and `-fvk-use-dx-layout` give the same result for both, so the flag stays open.
- Verify (needs probe): a struct that differs between relaxed std430 and DX layout (for example `float2` then `float3`), and an HLSL 2021 construct (template function) under `use_dxc`.
- Evidence: E1 (binary strings; DXC SPIR-V.rst layout rules).
- Sources: UnityShaderCompiler.exe; https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/SPIR-V.rst
- Overlaps: HLC open questions (layout flag, shader model) answered in part.

### GAP-F04: `[WaveSize]` is undocumented in Unity 6.7; only `UNITY_HW_WAVE_SIZE` is
- Topics: wave-ops, unity-compat
- Claim: neither the 6.7 manual nor Core RP mentions `WaveSize`; the compiler has no `WaveSize` string. `[WaveSize(n)]` needs SM 6.6, and the compiler holds `cs_6_6` and `cs_6_8` profiles (F03), so a `use_dxc` kernel may accept it if Unity picks a 6.6+ profile for it. The sized keywords `UNITY_DEVICE_SUPPORTS_WAVE_8` to `_128` define `UNITY_HW_WAVE_SIZE` (manual SL-ShaderCompileTargets, Core RP `Common.hlsl`), which selects code by wave size but does not force one. The compiler also knows `UNITY_PLATFORM_SUPPORTS_WAVE_32/64` (compile-time wave support), set by no public header; Core RP uses it only with DXC or PSSL.
- Conditions: code that needs a wave size for correctness must branch on `UNITY_HW_WAVE_SIZE` in a sized variant or use `Threading.hlsl` with `THREADING_WAVE_SIZE` (falls back to emulation on other sizes).
- Applies to: D3D12 (and experimental Vulkan, Metal); compute; DXC.
- Unity 6.7: `[WaveSize]` unverified; needs probe (compile a kernel with `[WaveSize(32)]` under `use_dxc`, check the DXIL profile and `dx.waveSize` metadata).
- Evidence: E1 (manual; Core RP source; binary strings).
- Sources: <Unity install> manual SL-ShaderCompileTargets; com.unity.render-pipelines.core@17.7.0 ShaderLibrary/Common.hlsl, Threading.hlsl.
- Overlaps: `knowledge/shaders/wave-intrinsics.md` agrees (no WaveSize claim).

### GAP-F05: Groupshared limits per API; Unity documents none and has no query
- Topics: compute, platform, memory-layout
- Claim: no 6.7 manual page or `SystemInfo` member gives a groupshared limit (only the WebGPU Device Filter lists `MaxComputeWorkgroupStorageSize` as a filter value). API minimums: D3D11/D3D12 32 KB per group (D3D11 functional spec, existing topic); Vulkan required `maxComputeSharedMemorySize` 16384 bytes (32768 in Vulkan Roadmap 2026); WebGPU default `maxComputeWorkgroupStorageSize` 16384 bytes; Metal "maximum total threadgroup memory allocation" 16,352 B on Apple2 (A8), 16 KB on Apple3 (A9, A10), 32 KB on Apple4 (A11) and later. Metal max threads per threadgroup is 512 on Apple2/3, 1024 later.
- Conditions: a kernel above 16 KB (Core RP `GPUSort`: 16 KB, 1024 threads) is not portable to A9/A10 iOS devices, minimum-spec Vulkan devices or default WebGPU. GLES 3.1 minimum not verified here.
- Applies to: all compute APIs.
- Unity 6.7: no query; check `SystemInfo.maxComputeWorkGroupSize` for thread counts only.
- Correctness: exceeding the device limit fails pipeline creation or kernel load; keep groupshared at 16 KB or less for portable kernels, or ship a smaller-tile variant.
- Verify: `ComputeShader.IsSupported(kernel)` on the lowest target device.
- Evidence: E1 (Vulkan spec limits table; MDN; Apple Metal Feature Set Tables; manual).
- Sources: https://docs.vulkan.org/spec/latest/chapters/limits.html, https://developer.mozilla.org/en-US/docs/Web/API/GPUSupportedLimits, https://developer.apple.com/metal/Metal-Feature-Set-Tables.pdf
- Overlaps: `knowledge/shaders/compute-sync-atomics.md` ("some mobile Vulkan devices 16 KB") agrees; not edited (file at 3,584 B). Fix candidate: "Vulkan and WebGPU guarantee only 16 KB, A9/A10 Metal 16 KB" with the Vulkan and Apple sources, after a trim.

### GAP-F06: `SystemInfo.computeSubGroupSize` is documented as the warp or wavefront size, one value per device
- Topics: wave-ops, compute
- Claim: the API page calls it the size of the thread group "that supports efficient memory sharing", "also known as a warp or a wavefront". Vulkan defines `subgroupSize` as the default subgroup size (power of two, at least 1), bracketed by `minSubgroupSize`/`maxSubgroupSize` when subgroup size control exists. Devices with variable widths run another width per shader (Smith et al. table 1: Intel HD 620 8-32, AMD RX 7900 XT 32-64; Mali-G78 16; Apple M1 Max, M3 32).
- Conditions: use it to size work (for example rows per group), never to assume `WaveGetLaneCount()` in a kernel.
- Unity 6.7: which native value it reports per API (D3D12 `WaveLaneCountMin`, Vulkan `subgroupSize`, Metal `threadExecutionWidth`) is not documented: needs probe (log it next to `WaveGetLaneCount()` written by a kernel).
- Evidence: E1 (Unity API page; Vulkan spec; paper table 1).
- Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/SystemInfo-computeSubGroupSize.html, https://docs.vulkan.org/spec/latest/chapters/limits.html
- Overlaps: `knowledge/shaders/wave-intrinsics.md` ("one device value") agrees.

### GAP-F07: int64 and 64-bit atomics: DXC only, optional per API, absent on WebGPU
- Topics: compute, platform, unity-compat
- Claim: Unity exposes `#pragma require int64`, `int64bufferatomics`, `int64groupsharedatomics` (manual SL-Pragma-require) and no `SystemInfo` query. 64-bit integer types are SM6, so only DXC variants can use them (FXC, and with it HLSLcc on Vulkan, Metal, GL and WebGPU, cannot). D3D12: SM 6.6 requires 64-bit atomics on raw and structured buffers for devices reporting `Int64ShaderOps`; groupshared (`AtomicInt64OnGroupSharedSupported`) and typed resources (`AtomicInt64OnTypedResourceSupported`, OPTIONS9) are optional. Vulkan: `VK_KHR_shader_atomic_int64` (the Android player references it). Metal: Apple8 has 64-bit atomic min and max on `ulong` only on macOS; the full set from Apple9. WebGPU: no Int64 (manual). Mesh shaders and bindless resources appear nowhere in the 6.7 manual.
- Conditions: a portable kernel needs a 32-bit fallback (two 32-bit words, or packing as in F11).
- Unity 6.7: gating only; whether Unity's DXC-to-SPIR-V/SPIRV-Cross path emits 64-bit atomics on Vulkan and Metal needs probe.
- Correctness: gate with `#pragma require` plus a fallback variant or pass; check `ComputeShader.IsSupported`.
- Evidence: E1 (manual; Microsoft SM 6.6 spec; Apple tables; player strings).
- Sources: <Unity install> manual SL-Pragma-require, WebGPU-limitations; https://microsoft.github.io/DirectX-Specs/d3d/HLSL_SM_6_6_Int64_and_Float_Atomics.html; https://developer.apple.com/metal/Metal-Feature-Set-Tables.pdf
- Overlaps: `knowledge/shaders/unity-shader-features.md` row "int64 atomics: not WebGPU; others unverified": edited to "DXC only; D3D12 SM 6.6 (groupshared optional); not WebGPU" (Metal detail left out for size).

### GAP-F08: Core RP's `WaveReadLaneFirst` fallback is a uniformity hint, not a broadcast
- Topics: wave-ops, correctness, unity-compat
- Claim: `Common.hlsl` defines `WaveReadLaneFirst` (float, half, int overloads) returning its argument when `INTRINSIC_WAVEREADFIRSTLANE` is undefined, with the comment that the argument must already be wave-uniform. No public API header (D3D11, Metal, Vulkan, GLCore, GLES3, WebGPU, Switch) and no compiler built-in defines `INTRINSIC_WAVEREADFIRSTLANE` or `PLATFORM_SUPPORTS_WAVE_INTRINSICS`; only console headers can. HDRP calls it on values uniform by construction (shadow and light indices) and guards its real scalarization loops (`IsFastPath`, `ScalarizeElementIndex`) with `PLATFORM_SUPPORTS_WAVE_INTRINSICS`, so those loops are compiled out on PC and mobile.
- Mechanism: with the identity, `u = WaveReadLaneFirst(i); if (u == i)` is always true: each lane handles its own value (correct, no scalarization); code that uses the result as a wave-uniform index (resource arrays without `NonUniformResourceIndex`, a per-wave slot) is wrong when `i` diverges.
- Conditions: for a real broadcast in portable code use `Threading::Wave::ReadLaneFirst` (Core RP `Threading.hlsl`: SM6 intrinsic with `UNITY_HW_SUPPORTS_WAVE`, groupshared emulation otherwise) or guard native calls with `UNITY_HW_SUPPORTS_WAVE`.
- Unity 6.7: which overload DXC picks when wave keywords are on (Core RP's function or the intrinsic, same signature) needs probe.
- Evidence: E1 (Core RP and HDRP 17.7.0 source; compiler strings).
- Sources: com.unity.render-pipelines.core@17.7.0 ShaderLibrary/Common.hlsl, Threading.hlsl; com.unity.render-pipelines.high-definition@17.7.0 Runtime/ShaderLibrary/ShaderVariablesFunctions.hlsl
- Overlaps: `knowledge/shaders/wave-intrinsics.md` scalarization bullet agrees ("right only for uniform values"); edited to name the portable broadcast.

### GAP-F09: HLSLcc drops `globallycoherent` on Metal and turns fence-only barriers into execution barriers
- Topics: compute, correctness, platform
- Claim: public HLSLcc (3ea1fcd): GLSL output (GL, GLES, and Vulkan via glslang) writes `coherent` for a `globallycoherent` UAV; `DeviceMemoryBarrier` becomes `memoryBarrier()`, the group-sync forms add `barrier()`. Metal output writes no coherence qualifier; every sync becomes `threadgroup_barrier(mem_flags...)`, and a fence-only HLSL barrier (no group sync) becomes `simdgroup_barrier(...)` where available, else `threadgroup_barrier`. The 6.7 compiler binary contains the same format strings (`simdgroup_barrier(%s)`, `__HAVE_SIMDGROUP_BARRIER__`) and no `coherent(device)` (MSL 3.2), so the shipping translator matches the public code here.
- Mechanism: MSL `mem_device` orders device memory for threads of the same threadgroup only; nothing in the output makes one group's plain writes visible to another during the dispatch.
- Conditions: cross-group hand-off through plain loads and stores is unsafe on Unity's Metal path; use atomics for flag and data (Unity's BVH kernels do) or separate dispatches. A fence-only barrier in divergent flow, legal in HLSL, becomes a SIMD-group or threadgroup execution barrier on Metal: keep every barrier in uniform flow.
- Applies to: Metal (HLSLcc); GL, GLES, Vulkan (HLSLcc + glslang); compute.
- Unity 6.7: as shipped; DXC-on-Metal behaviour (F02) unverified.
- Evidence: E1 (HLSLcc source, MIT; shipping binary strings consistent).
- Sources: https://github.com/Unity-Technologies/HLSLcc (src/toMetalInstruction.cpp OPCODE_SYNC; src/toGLSLDeclaration.cpp; src/toGLSLInstruction.cpp)
- Overlaps: `knowledge/shaders/compute-sync-atomics.md` `globallycoherent` and barrier rules agree.

### GAP-F10: HLSLcc emulates Append/Consume counters with plain relaxed atomics, no clamp
- Topics: compute, correctness
- Claim: public HLSLcc: Metal `IncrementCounter`/Append uses `atomic_fetch_add_explicit(counter, 1, memory_order_relaxed)`, Consume `atomic_fetch_sub_explicit(...) - 1`; Vulkan and GLES (where atomic counters are avoided) use `atomicAdd(counter, 1)` and `atomicAdd(counter, 0xffffffff) + 0xffffffff`; GL can use `atomicCounterIncrement/Decrement`. The counter is a `uint` beside the buffer; nothing clamps it.
- Conditions: Consume on an empty buffer wraps to 0xFFFFFFFF and Append past capacity indexes past the end; bound both in the kernel (compare against capacity, or count with your own `InterlockedAdd` and a guard).
- Applies to: Metal, Vulkan, GL, GLES (HLSLcc); compute.
- Evidence: E1 (HLSLcc source, MIT).
- Sources: https://github.com/Unity-Technologies/HLSLcc (src/toMetalInstruction.cpp, src/toGLSLInstruction.cpp IMM_ATOMIC_ALLOC/CONSUME)
- Overlaps: none states the emulation; ALG open question answered for the public snapshot.

### GAP-F11: Decoupled Fallback makes single-pass chained scans safe without forward-progress guarantees
- Topics: algorithms, compute, correctness
- Claim: Smith, Levien and Owens (SPAA 2025): each group posts its tile reduction to a spine; during look-back it spins a bounded number of times (4 in their tests) on a predecessor still Not Ready, then the whole group recomputes that tile's reduction from the input and tries to post it. State and value share one atomic word: two high bits hold the state (Not Ready < Ready < Inclusive), the rest a 16-bit part of the value, split over two or four 32-bit words for 32- or 64-bit sums. `atomicMax` advances a state without regressing it, so no CAS, memory barrier or 64-bit atomic is needed. Subgroup ballot and shuffle join the parts (shared memory plus barriers is the stated alternative).
- Mechanism: the spinning group no longer depends on the blocked group being scheduled; Apple M-series and Arm GPUs lack forward-progress guarantees (per the paper, citing Sorensen et al.).
- Conditions: WebGPU/Dawn, 2^25 32-bit elements, 256 threads x 16 elements per tile: near memcpy speed (98.4% to 113.0% of memcpy) and 1.33x to 1.49x Reduce-then-Scan on Intel HD 620, Mali-G78 MP20, Apple M3, Apple M1 Max, RTX 2080 Super, RX 7900 XT; still faster than Reduce-then-Scan with up to 50% simulated blocking. Costs extra input reads per fallback.
- Unity 6.7: needs equivalent: `InterlockedMax` on `RWStructuredBuffer<uint>` exists on every compute API; the ballot/shuffle part needs wave keywords (DXC) or the shared-memory alternative. Untested in Unity: needs probe (output against a CPU scan on Metal and Android).
- Evidence: E2 (published measurements outside Unity).
- Sources: https://doi.org/10.1145/3694906.3743326, https://escholarship.org/uc/item/0bk9z4bt
- Overlaps: `knowledge/shaders/gpu-parallel-algorithms.md` called a bounded spin plus self-reduction "D3D12-only": edited. `compute-sync-atomics.md` (no unbounded inter-group waits) agrees.

### GAP-F12: Unified memory on Apple and mobile: GPU and CPU copies share one RAM pool
- Topics: platform, memory-layout
- Claim: Apple: CPU and GPU share system memory; shared mode is the default for buffers and textures, private mode is system memory only the GPU accesses (for GPU-written data: render targets, intermediates, streaming), memoryless is tile memory with no backing for single-pass attachments. Unity: a Read/Write texture keeps a script-accessible copy, which "doubles the amount of memory required"; a readable mesh does the same until `Mesh.UploadMeshData(true)`.
- Mechanism: with no separate video memory, a CPU-side copy competes with GPU resources for the same RAM and the same memory bandwidth (MOB: "bandwidth is shared", Arm).
- Conditions: on these devices, disable Read/Write and mesh readability unless scripts read the data; use memoryless attachments for per-pass depth or MSAA (existing topics).
- Unity 6.7: Unity picks Metal storage modes itself; no API sets them.
- Correctness: unified memory removes a copy over a bus, not CPU-GPU synchronization: synchronous readback still stalls (use `AsyncGPUReadback`).
- Evidence: E1 (Apple documentation; Unity manual). The last line is a principle (E0).
- Sources: https://developer.apple.com/documentation/metal/choosing-a-resource-storage-mode-for-apple-gpus; <Unity install> manual texture-type-default, static-batching-enable.
- Overlaps: MOB gap answered; no existing line contradicts.

### GAP-F13: Unity 6.7 offers no ASTC decode-mode control
- Topics: texture-sampling, platform
- Claim: no 6.7 manual or API page mentions an ASTC decode mode. `VK_EXT_astc_decode_mode` lets an app decode LDR ASTC to RGBA8 UNORM (or E5B9G9R9) instead of the default FP16 per component, "potentially improving texture cache performance and saving power"; it is image-view state. The Android Release player references `VK_EXT_astc_decode_mode`, `GL_EXT_texture_compression_astc_decode_mode` and `_rgb9e5`, so the engine may set it automatically.
- Conditions: helps texture-cache-bound shaders on LDR ASTC; no effect on HDR content beyond the rgb9e5 mode.
- Unity 6.7: unavailable to users; whether the player applies it needs probe (RenderDoc or AGI capture: `VkImageViewASTCDecodeModeEXT` in image-view `pNext`).
- Evidence: E1 (Khronos refpage; manual absence; player strings).
- Sources: https://docs.vulkan.org/refpages/latest/refpages/source/VK_EXT_astc_decode_mode.html
- Overlaps: MOB gap answered; no topic change.

### GAP-F14: GLES gets no on-tile framebuffer fetch through Render Graph
- Topics: platform, texture-sampling
- Claim: the manual supports `SetInputAttachment` on Vulkan and Metal only; elsewhere Unity copies the texture through memory. Core RP: `PLATFORM_SUPPORTS_NATIVE_RENDERPASS` is defined in `API/Vulkan.hlsl` and `API/Metal.hlsl` (commented out in `WebGPU.hlsl`, absent in `GLES3.hlsl`), so on GLES `FRAMEBUFFER_INPUT_*` declares a texture `_UnityFBInputN` and `LOAD_FRAMEBUFFER_INPUT` is a `Load`. The legacy route, an `inout half4 : SV_Target` fragment argument with `#pragma only_renderers framebufferfetch`, uses `EXT_shader_framebuffer_fetch` on GLES and Metal (manual); the Android player references `GL_EXT_shader_framebuffer_fetch` (not the ARM variant). `UNITY_FRAMEBUFFER_FETCH_AVAILABLE` marks platforms where it can exist.
- Conditions: on GLES, merged-pass bandwidth savings need Vulkan; hand-written `inout` shaders work only on devices exposing the extension.
- Unity 6.7: as above; device behaviour of the `inout` path needs probe.
- Evidence: E1 (manual; Core RP source; player strings).
- Sources: <Unity install> manual urp/render-graph-framebuffer-fetch, writing-shader-grabpass, shader-branching-platform; com.unity.render-pipelines.core@17.7.0 ShaderLibrary/Common.hlsl, API/*.hlsl
- Overlaps: `knowledge/shaders/gpu-tile-based.md` and `unity-shader-features.md` (Vulkan, Metal; copy elsewhere) agree.

### GAP-F15: GPU Recorder: Editor and development players only; OpenGL needs a Player setting
- Topics: measurement
- Claim: `Recorder` samplers exist only in the Editor and development players (`Recorder.isValid` reports it); `SystemInfo.supportsGpuRecorder` is the runtime check, with no per-platform list in the docs; `gpuElapsedNanoseconds` lags three frames; a `ProfilerRecorder` with `ProfilerRecorderOptions.GpuRecorder` needs a marker with `MarkerFlags.SampleGPU`. On OpenGL, Player > "OpenGL: Profiler GPU Recorders" enables recorders and disables the GPU Profiler (OpenGL cannot run both). Release players get whole-frame GPU time from `FrameTimingManager` with Frame Timing Stats on. The GPU Usage Profiler module table (not the recorder) lists Vulkan and Metal as unsupported and Graphics Jobs as unsupported.
- Unity 6.7: per-platform `supportsGpuRecorder` values need probe (log on each target).
- Evidence: E1 (scripting API; Player settings and Profiler manual pages).
- Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/SystemInfo-supportsGpuRecorder.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Profiling.Recorder.html, <Unity install> manual playersettings-windows, ProfilerGPU, frame-timing-manager-enable
- Overlaps: `knowledge/shaders/shader-verification.md` agrees; the OpenGL setting is not added (file at 3,580 B): fix candidate.

### GAP-F16: The Shader Precision Model value is "Unified"; the 16-bit page's "Uniform" is a typo
- Topics: precision, unity-compat
- Claim: every 6.7 Player settings page (Windows, macOS, Linux, Android, iOS, UWP, Web, dedicated server) lists "Platform default" and "Unified"; the enum is `ShaderPrecisionModel.Unified`, the define `UNITY_UNIFIED_SHADER_PRECISION_MODEL`; the Editor UI strings in `UnityEditor.CoreModule.dll` are `Shader Precision Model*`, `Platform Default`, `Unified`. Only SL-Use16BitPrecisionInShaders says "Uniform".
- Evidence: E1 (manual; scripting API; Editor DLL strings).
- Sources: <Unity install> manual playersettings-windows, SL-Use16BitPrecisionInShaders; https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ShaderPrecisionModel.html
- Overlaps: topics use "Unified": correct, no change.

### GAP-F17: The 6.7 URP manual still says GPU occlusion tests bounding spheres
- Topics: algorithms, unity-compat
- Claim: urp/gpu-culling lists "Bounding sphere approximation" as a limitation and picks the depth-pyramid level from the projected sphere; Core RP 17.7.0 defaults to an oriented-box test (UGS-F17), so the manual lags the source.
- Evidence: E1 (manual; source per UGS-F17).
- Sources: <Unity install> manual urp/gpu-culling; com.unity.render-pipelines.core@17.7.0 GPU culling (UGS-F17).
- Overlaps: `rendering-engine/gpu-resident-drawer-conditions.md` follows the manual; state both if edited (existing-topics agent).

## Rejected
- "Unity uses Metal Shader Converter for DXC on Metal": no converter strings in the 6.7 compiler; SPIRV-Cross is used (F02).
- A GLES 3.1 groupshared minimum: the Khronos reference page fetch did not reach the entry; left out.

## Open questions
- Probe: `[WaveSize(32)]` under `use_dxc` (profile, `dx.waveSize`); HLSL 2021 syntax under `use_dxc`; a struct that separates relaxed std430 from DX layout on DXC Vulkan.
- Probe: which `WaveReadLaneFirst` DXC resolves to with wave keywords on (Core RP function or intrinsic).
- Probe: `SystemInfo.computeSubGroupSize` and `supportsGpuRecorder` per API on real devices.
- Probe: ASTC decode mode in Vulkan image views (capture); GLES `inout` framebuffer fetch on a device.
- Probe: Decoupled Fallback in Unity (`InterlockedMax` packing) on Metal and Android against a CPU scan.

## Discovered sources
- Decoupled Fallback artifact repository: https://github.com/b0nes164/Decoupled-Fallback-Paper (per-API requirements; licence unread).
- AMD RDNA4 WMMA and matrix-core notes on GPUOpen: https://gpuopen.com/learn/using_matrix_core_amd_rdna4/ (not exposed in Unity; not a game-shader guide).
