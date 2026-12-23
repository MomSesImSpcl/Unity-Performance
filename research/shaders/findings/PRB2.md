# PRB2: round-2 shader probes (Unity 6.7)

## Progress

- Done: F01-F08 (A: runA2 plus P1b; B: Editor D3D11/D3D12/Vulkan, Mono and IL2CPP D3D12 players; C: binary scan).
  F09 done 2026-12-23: headless Chrome WebGPU run, 6 of 2000 frames wrong (mips 2 and 3).
- In progress: nothing.
- Next: nothing.
- Scratch: `C:\Users\herdt\AppData\Local\Temp\claude\s\891347701769\scratchpad\prb2` (`Project`, `out`, `build`, `logs`,
  `spv.py` SPIR-V reader, `lock2.py` Lock v2 waiter).

## Method

- Unity 6000.7.1f1 (Windows 10, batch mode), project copied from the PRB project (URP, Core RP and Shader Graph
  17.7.0 from the Editor's built-in packages). Brief: `research/shaders/PROBE2_BRIEF.md`.
- Same compile API as PRB: public `ShaderData.Pass.CompileVariant` / `PreprocessVariant` for shaders, internal
  `ShaderUtil.CompileComputeShaderVariant(ComputeShader, kernel, keywords, GraphicsDeviceType, BuildTarget)` by
  reflection for compute kernels; DXIL disassembled with the Editor's `Tools/dxcompiler.dll`, DXBC with D3DCompiler_47.

## Findings

### PRB2-F01: `[WaveSize(32)]` needs SM 6.6, which `#pragma use_dxc` alone does not give; with `#pragma require int64bufferatomics` it compiles on D3D12 with wave-size metadata and is dropped on Vulkan (probe 1)
- Topics: wave-ops, compilation-variants, unity-compat
- Claim: Compute kernels with `[WaveSize(32)]`, `#pragma use_dxc`, keyword sets none, `UNITY_DEVICE_SUPPORTS_WAVE_ANY` and
  `UNITY_DEVICE_SUPPORTS_WAVE_32`. Every DXC compile (D3D12, Vulkan Windows/Android, Metal macOS/iOS) fails with
  `attribute wavesize requires shader model 6.6 or greater`; Unity's DXC profile is cs_6_0 (DXIL `!{!"cs", i32 6, i32 0}`
  in the other DXC kernels), wave keywords included. D3D11 (FXC) and WebGPU (HLSLcc) compile the no-keyword variant with
  the warning `unknown attribute WaveSize ... valid attributes are: numthreads, RootSignature` and return no wave-keyword
  variant. Adding `#pragma require int64bufferatomics` raises the profile to cs_6_6: D3D12 then compiles all variants with
  `; WaveSize=32` and entry property tag 11 = 32 (`!{i32 0, i64 524304, i32 4, !{i32 64, i32 1, i32 1}, i32 11, !{i32 32}}`),
  and the wave kernel uses `dx.op.waveGetLaneCount` and `waveActiveOp`; Vulkan compiles (SPIR-V 1.3, GroupNonUniform
  capabilities) with only `LocalSize 64 1 1` and no subgroup-size information; Metal, D3D11 and WebGPU get no variant.
- Mechanism: DXC takes the profile Unity passes; only `#pragma require` features that need SM 6.6 lift it (the
  `int64bufferatomics` side effect, PRB2-F04). SPIR-V has no wave-size execution mode for Vulkan 1.1; a fixed subgroup size
  would need `VK_EXT_subgroup_size_control` at pipeline creation, which Unity does not expose.
- Conditions: the workaround also filters the kernel to devices with 64-bit buffer atomics.
- Applies to: D3D12 (works with the workaround), Vulkan (attribute ignored); compute; DXC.
- Unity 6.7: unavailable as a documented feature; `#pragma require int64bufferatomics` makes it compile on D3D12.
- Implementation: do not rely on `[WaveSize]`; write code that works for any `WaveGetLaneCount()` or branch on it.
- Correctness: on Vulkan the kernel runs with whatever subgroup size the driver picks.
- Verify: DXIL disassembly `; WaveSize=` line and profile; SPIR-V execution modes.
- Evidence: E4 (`P1WaveSize.compute` and `P1bWaveSize66.compute`, 2 kernels x 3 keyword sets x 7 API/target pairs, internal
  `ShaderUtil.CompileComputeShaderVariant`; DXIL via the Editor's `dxcompiler.dll`).
- Sources: compiled output only; profile strings `cs_6_0` to `cs_6_8` in `UnityShaderCompiler.exe` (GAP-F03).
- Overlaps: answers GAP-F04's probe.

### PRB2-F02: DXC Vulkan uses DX layout (`-fvk-use-dx-layout`) for cbuffers and structured buffers, and runs HLSL 2018 (probe 2: confirmed)
- Topics: memory-layout, compilation-variants, platform
- Claim: Compute kernel with `#pragma use_dxc`, Vulkan (Windows and Android identical, SPIR-V 1.0, DXC generator 0x000E0000).
  cbuffer `{float2 a1; float3 b1;}`: Offset 0/16. `{float3 a2; float b2;}`: 0/12. `{float c3[4]; float d3;}`: ArrayStride 16,
  `d3` at 52. `{float a4; float3 b4;}`: 0/4. StructuredBuffer `{float2 a; float3 b;}`: Offset 0/8, ArrayStride 20;
  `{float a; float3 b;}`: 0/4, stride 16. `d3` at 52 (std140 gives 64) and stride 20 with `b` at 8 (relaxed std430 gives 16
  and 32) match only D3D packing, so Unity's arguments produce DX layout (`-fvk-use-dx-layout`), not DXC's default
  relaxed layout and not `-fvk-use-gl-layout`. Metal through the same DXC path (SPIRV-Cross MSL) keeps the offsets with
  `packed_float2`/`packed_float3` and writes `float c3[4]` as `float4 c3[3]; char _m1_pad[4]; float d3;`, so `c3[3]` is read
  through an out-of-range index into the padding (right bytes, formally out of the declared array).
  An HLSL 2021 template function under `use_dxc` fails on D3D12, Vulkan and Metal with `'template' is a reserved keyword in
  HLSL`, then `use of undeclared identifier 'PrbTwice'`; D3D11 (FXC) and WebGPU (HLSLcc) report `syntax error: unexpected
  token 'template'`.
- Mechanism: DX layout means C# structs laid out for D3D (packed structured buffers, 16-byte cbuffer rows, unpadded last
  array element) match on Vulkan too; DXC runs with HLSL version 2018 (GAP-F03 string `-HV 2018`), where `template` is reserved.
- Conditions: DXC variants only; HLSLcc Vulkan output already emulates D3D layout with word arrays (PRB-F07).
- Applies to: all GPUs; Vulkan, D3D12, Metal (DXC); compute stage; DXC 1.10 in 6000.7.1f1.
- Unity 6.7: available as is (`#pragma use_dxc`); no templates, operator overloading or other HLSL 2021 syntax.
- Implementation: keep one C# layout for D3D and Vulkan; write overloads or macros instead of templates.
- Correctness: GLES3 through DXC is the exception (no member offsets, PRB-F07).
- Verify: SPIR-V `Offset`/`ArrayStride` decorations; compile a template under `use_dxc`.
- Evidence: E4 (`P2Layout.compute`, `P2Template.compute`, internal `ShaderUtil.CompileComputeShaderVariant`, 7 API/target pairs;
  decorations read with the probe's SPIR-V disassembler).
- Sources: compiled output only; DXC SPIR-V.rst layout rules (E1, cited in GAP-F03).
- Overlaps: answers the open layout-flag and HLSL-version questions of GAP-F03 and PRB-F07.

### PRB2-F03: With Core RP included, DXC resolves `WaveReadLaneFirst` to the wave intrinsic, not Core RP's identity function (probe 3: intrinsic)
- Topics: wave-ops, compilation-variants, unity-compat
- Claim: Compute kernel including Core RP `Common.hlsl`, `WaveReadLaneFirst` on a `uint` and a `float` buffer value.
  Wave keyword on (`UNITY_DEVICE_SUPPORTS_WAVE_ANY`, DXC): D3D12 DXIL `dx.op.waveReadLaneFirst.i32` and `.f32` (opcode 118),
  cs_6_0; Vulkan SPIR-V 1.3 `OpGroupNonUniformBroadcastFirst` twice, capability GroupNonUniformBallot; Metal
  `spvSubgroupBroadcastFirst` (`simd_broadcast_first`). Keyword off (FXC/HLSLcc): D3D11 is two `ld_structured`, `iadd`,
  `store_structured`, i.e. Core RP's identity function. `#pragma use_dxc` without the keyword: D3D12 still emits
  `waveReadLaneFirst`; Vulkan fails with `Vulkan 1.1 is required for Wave Operation but not permitted to use` and Metal
  with `DXC SPIRV-Cross error: Subgroups are only supported in Metal 2.0 and up.`; WebGPU and D3D11 stay on HLSLcc/FXC.
- Mechanism: Core RP 17.7.0 defines `WaveReadLaneFirst` overloads through `TEMPLATE_1_FLT_HALF`/`TEMPLATE_1_INT` whenever
  `INTRINSIC_WAVEREADFIRSTLANE` is undefined (no file defines it). FXC has no such intrinsic, so the user overload is used;
  DXC prefers its built-in intrinsic over the same-signature user function. The wave keyword also gives SPIR-V 1.3 (a
  Vulkan 1.1 target) and a Metal target with subgroups; plain `use_dxc` gives SPIR-V 1.0 and neither.
- Conditions: the identity is only valid when the value is already wave-uniform; the intrinsic is a real broadcast.
- Applies to: all GPUs; D3D12, Vulkan, Metal (DXC), D3D11/WebGPU (FXC/HLSLcc fallback); compute; DXC, FXC, HLSLcc.
- Unity 6.7: available as is; Core RP calls behave differently per compiler.
- Implementation: rely on `WaveReadLaneFirst` only as a scalarization hint unless the wave keyword variant is selected.
- Correctness: code that needs a true broadcast of a non-uniform value is wrong on the FXC/HLSLcc variant.
- Verify: DXIL `waveReadLaneFirst`, SPIR-V `OpGroupNonUniformBroadcastFirst`, MSL `simd_broadcast_first`.
- Evidence: E4 (`P3ReadFirst.compute`, keyword off/on, and `P3ReadFirstDxc.compute`, 7 API/target pairs).
- Sources: Core RP 17.7.0 `ShaderLibrary/Common.hlsl` (lines 418, 496-499).
- Overlaps: answers GAP-F08's open question.

### PRB2-F04: 64-bit atomics compile on D3D12 only with `#pragma require int64bufferatomics` (SM 6.6), on Vulkan for structured buffers only, never on Metal (probe 4)
- Topics: compute, compilation-variants, platform
- Claim: `InterlockedAdd`/`InterlockedMax` on `RWStructuredBuffer<uint64_t>` and `RWByteAddressBuffer.InterlockedAdd64`/
  `InterlockedMax64`, `#pragma use_dxc`. With `#pragma require int64bufferatomics`: D3D12 compiles both kernels as cs_6_6,
  `dx.op.atomicBinOp.i64` (atomicOp 0 add, 7 umax), "requires additional functionality: 64-Bit integer"; Vulkan compiles the
  structured kernel (SPIR-V 1.0, capabilities Int64 and Int64Atomics, 64-bit `OpAtomicIAdd` and `OpAtomicUMax`) but the
  byte-address kernel fails with `intrinsic 'InterlockedAdd64' method unimplemented`; Metal, D3D11 and WebGPU return no
  variant (success false, no message). Without the pragma: D3D12 fails validation (`opcode '64-bit atomic operations' should
  only be used in 'Shader Model 6.6+'`), Vulkan compiles the structured kernel anyway, Metal fails with `DXC SPIRV-Cross
  error: ulong types in buffers are only supported in MSL 2.3 and above.`, D3D11 and WebGPU fail on `uint64_t`.
- Mechanism: the require keyword raises the DXIL profile to 6.6 and filters out APIs without the feature; DXC's SPIR-V
  back end implements 64-bit atomics on structured buffers but not the byte-address `*64` methods.
- Conditions: runtime support still depends on the device (`VK_KHR_shader_atomic_int64`, D3D12 Int64 atomics cap).
- Applies to: D3D12, Vulkan (desktop and Android targets); compute; DXC.
- Unity 6.7: available as is on D3D12 and Vulkan; unavailable on Metal through Unity's DXC path, D3D11, WebGPU.
- Implementation: `#pragma require int64bufferatomics` plus `RWStructuredBuffer<uint64_t>` (not `RWByteAddressBuffer.*64`)
  and a 32-bit fallback in another kernel or pass.
- Correctness: without the pragma the Vulkan variant still builds, so nothing filters it on devices without 64-bit atomics (not run).
- Verify: DXIL profile and `atomicBinOp.i64`; SPIR-V capabilities 11/12.
- Evidence: E4 (`P4Atomic64.compute`, `P4Atomic64NoReq.compute`, 2 kernels x 7 API/target pairs).
- Sources: compiled output only; `INT64BUFFERATOMICS` string in `UnityShaderCompiler.exe`.
- Overlaps: GAP-F07 (API docs) now has Unity compile results.

### PRB2-F05: On Vulkan the guarded read stays inside the branch with `UNITY_OUT_OF_BOUNDS_BRANCH` (HLSLcc) and always with DXC (probe 5: confirmed)
- Topics: control-flow, correctness, platform
- Claim: `PRB/Oob` (from PRB-F05) and a `use_dxc` copy, Vulkan Windows and Android. Core RP `API/Vulkan.hlsl` line 36
  defines `UNITY_OUT_OF_BOUNDS_BRANCH` as `[branch]`. HLSLcc path (glslang generator 0x0008000A): with the macro the four
  `OpAccessChain`/`OpLoad` of `_Buf` sit in the true block after `OpSelectionMerge`/`OpBranchConditional`; without it the
  loads run before the branch for every pixel and the branch only picks the stored value. The selection control is None in
  both. DXC path (generator 0x000E0000): the load is inside the true block in both variants, with `OpPhi` at the merge; the
  macro adds selection control DontFlatten (2), no macro leaves None.
- Mechanism: FXC if-converts the unhinted guard before HLSLcc translates it (as on Metal, PRB-F05); DXC never if-converts
  (PRB-F04) and passes `[branch]` as a hint.
- Conditions: matters when the index can exceed the buffer; Vulkan robustness features may hide the bug on some drivers.
- Applies to: all GPUs; Vulkan; fragment stage; HLSLcc + glslang, DXC.
- Unity 6.7: available as is (Core RP API headers).
- Implementation: `UNITY_OUT_OF_BOUNDS_BRANCH if (i < count) { v = buf[i]; }` or clamp the index.
- Correctness: without the macro, HLSLcc Vulkan reads out of range; behaviour then depends on robust buffer access.
- Verify: SPIR-V: the buffer `OpLoad` must follow the true-branch `OpLabel`.
- Evidence: E4 (fragment SPIR-V of 4 variants per target, read with the probe's SPIR-V disassembler; `PreprocessVariant`
  returned empty text for the Vulkan fragment stage, so the expansion is taken from the header line).
- Sources: Core RP 17.7.0 `ShaderLibrary/API/Vulkan.hlsl`, `API/Validate.hlsl`.
- Overlaps: closes PRB-F05's open Vulkan question; agrees with HLC-F09.

### PRB2-F06: The three half literal forms compile identically on mobile: a 32-bit constant used in mediump/half math, no conversion added (probe 6)
- Topics: precision, platform
- Claim: Fragment shader with Core RP `Common.hlsl`, `half k = 0.3h;`, `half k = 0.3;` and `half k = (half)0.3;` as three
  keyword variants, default precision model. Each target produced byte-identical output for all three forms (same hash):
  GLES3 `SV_Target0 = u_xlat16_0 * vec4(0.300000012, ...)` with `mediump vec4 u_xlat16_0` and a `mediump` output under
  `precision highp float`; Vulkan Android (HLSLcc + glslang) one 32-bit float type, constant 0x3E99999A (0.3f, not the half
  value 0.30004883), `RelaxedPrecision` on the temporaries, no `OpFConvert`; Metal iOS `u_xlat16_0 * half4(0.300000012, ...)`
  with `half4 u_xlat16_0 = half4(input.TEXCOORD0.xxxx * FGlobals._Tint)`; D3D11 `mul o0, r0, l(0.3, 0.3, 0.3, 0.3)`.
- Mechanism: FXC folds all three to the same float immediate before HLSLcc; the precision comes from the declared
  `min16float` temporaries, not from the literal.
- Conditions: `(half)` casts on operands do not force half arithmetic: the Metal output multiplies `uv.x * _Tint` in float
  and converts once.
- Applies to: mobile GPUs; GLES3, Vulkan Android, Metal iOS (D3D11 for reference); fragment; FXC + HLSLcc.
- Unity 6.7: available as is.
- Implementation: write plain literals; the `h` suffix and casts change nothing in the compiled code.
- Correctness: none from the literal form; range limits of `half` still apply on Metal iOS.
- Verify: compare compiled variants (hash) per literal form.
- Evidence: E4 (`P6HalfLit.shader`, 3 variants x 4 targets).
- Sources: compiled output only.
- Overlaps: extends PRB-F01; answers the MOB half-literal question in GAP.

### PRB2-F07: GTX 1080 Ti reports `computeSubGroupSize` 32 on D3D11, D3D12 and Vulkan; GPU `Recorder` times in a development player and returns zero in a release player (probe 7)
- Topics: measurement, wave-ops, platform
- Claim: Unity 6000.7.1f1 Editor in batch mode with a device (`-force-d3d11`, `-force-d3d12`, `-force-vulkan`), NVIDIA
  GeForce GTX 1080 Ti (driver Vulkan version string 576.160.0):
  D3D11 (feature level 11.1): `computeSubGroupSize` 32, `supportsGpuRecorder` True, `supportsAsyncCompute` False,
  `supportsComputeShaders` True, `maxComputeWorkGroupSize` 1024; the kernel with `#pragma multi_compile _
  UNITY_DEVICE_SUPPORTS_WAVE_ANY` ran its off variant (no wave ops; readback 0xFFFFFFFF).
  D3D12 (12.1): 32, True, True, True, 1024; on variant ran, `WaveGetLaneCount()` = 32 in every lane.
  Vulkan 1.1.0: 32, True, False, True, 1536; on variant ran, `WaveGetLaneCount()` = 32.
  Windows D3D12 players (Mono, windowed): development player `supportsGpuRecorder` True, a `CustomSampler.Create(name,
  collectGpuData: true)` recorder around a 4096-group dispatch (`CommandBuffer.BeginSample`/`EndSample`) returned
  `gpuElapsedNanoseconds` 44,800-54,272 with `gpuSampleBlockCount` 1, non-zero in 236 of 240 frames (the first frames
  are zero while results lag). Release player: `supportsGpuRecorder` True and `Recorder.isValid` True, but
  `gpuElapsedNanoseconds`, `elapsedNanoseconds` and both sample counts stayed 0 for all 240 frames. These two players were
  Mono (built before the IL2CPP-only rule); rebuilt as IL2CPP: development player 43,008-43,776 ns, `gpuSampleBlockCount`
  1, non-zero in 236 of 240 frames, same caps and lane count; IL2CPP release player: all recorder values 0 for 240 frames,
  as with Mono.
- Mechanism: `computeSubGroupSize` reports the hardware warp width even where the API has no wave ops (D3D11); the device
  keyword picks the variant at runtime. Samplers are compiled out of release players, so the recorder exists but never
  receives samples; `supportsGpuRecorder` reports the device, not the build type.
- Conditions: one GPU and driver; values on AMD (64 or 32), Intel, mobile and Metal not measured.
- Applies to: NVIDIA Pascal; D3D11, D3D12, Vulkan (Windows); compute; Windows players Mono and IL2CPP.
- Unity 6.7: available as is (`SystemInfo`, `CustomSampler`, `Recorder`).
- Implementation: gate GPU-timing code on `Debug.isDebugBuild` as well as `SystemInfo.supportsGpuRecorder`; use
  `FrameTimingManager` for release builds (GAP-F15).
- Correctness: do not use `computeSubGroupSize` to decide whether wave intrinsics exist (D3D11 reports 32 with none).
- Verify: the probe's `Prb2Runtime` log (`out\b\editor_*.txt`, `player_dev.txt`, `player_rel.txt`).
- Evidence: E4 (runtime values read on this machine; GPU time values are recorder readings, not a benchmark).
- Sources: runtime output only.
- Overlaps: GAP-F06 and GAP-F15 (E1) now have measured values; agrees that release players give no recorder data.

### PRB2-F08: The 6.7 Android player carries ASTC decode-mode code for both Vulkan and GLES (probe 8: strings present; runtime use not shown)
- Topics: texture-sampling, platform
- Claim: Scan of `PlaybackEngines/AndroidPlayer/Variations/il2cpp` in 6000.7.1f1 (arm64-v8a). Release and Development
  `libunity.so` contain the extension names `VK_EXT_astc_decode_mode`, `GL_EXT_texture_compression_astc_decode_mode` and
  `GL_EXT_texture_compression_astc_decode_mode_rgb9e5`. The Development library and the Release `libunity.sym.so` export
  `ApiGLES::CreateTexture(..., GraphicsFormat, ..., gl::ASTCDecodeMode)`. The Release debug-info file `libunity.dbg.so` names
  `VkImageViewASTCDecodeModeEXT`, `VK_STRUCTURE_TYPE_IMAGE_VIEW_ASTC_DECODE_MODE_EXT`, `VkPhysicalDeviceASTCDecodeFeaturesEXT`
  (with an `InsertNextPtr<VkPhysicalDeviceASTCDecodeFeaturesEXT>` helper), `GL_TEXTURE_ASTC_DECODE_PRECISION_EXT`,
  `HasASTCDecodeMode`, `HasASTCDecodeModeRGB9E5`, fields `astcDecodeMode`, `decodeModeSharedExponent`, and an enum
  `kASTCDecodeMode_Default`, `_R8G8B8A8_UNorm`, `_R16G16B16_SFloat`, `_E5B9G9R9_UFloatPack32`.
- Mechanism: the names show code that queries the Vulkan feature, chains an image-view decode-mode struct and passes a
  decode mode to GLES texture creation; which mode the player picks per texture is not visible in strings.
- Conditions: LDR ASTC textures on devices with the extension; no Unity API or setting exposes it (GAP-F13).
- Applies to: Android; Vulkan, GLES3; texture sampling.
- Unity 6.7: present in the player; no user control found.
- Implementation: none needed; profile texture-bound shaders on device before assuming a decode-mode gain.
- Correctness: none.
- Verify: RenderDoc or AGI capture on an Android device: `VkImageViewASTCDecodeModeEXT` in `VkImageViewCreateInfo.pNext`,
  or `glTexParameteri(..., GL_TEXTURE_ASTC_DECODE_PRECISION_EXT, ...)` in a GLES trace.
- Evidence: E2-style (strings and debug symbols in the installed player binaries only; no device, no runtime call observed).
- Sources: `<Editor>/Data/PlaybackEngines/AndroidPlayer/Variations/il2cpp/{Release,Development}/Libs/arm64-v8a/libunity.so`,
  `Release/Symbols/arm64-v8a/libunity.sym.so`, `libunity.dbg.so`.
- Overlaps: strengthens GAP-F13 ("the engine may set it automatically") with symbol names; runtime use stays open.

### PRB2-F09: WebGPU depth-pyramid race shows: wrong texels in 6 of 2000 frames (probe 9: confirmed)
- Topics: compute, correctness, platform
- Claim: A copy of Core RP 17.7.0 `OccluderDepthPyramidKernels.compute` (kernel `OccluderDepthDownscale`, no keyword, so it
  reads mip 0 from `_DstDepth`) runs on a 128x64 `RFloat` UAV with mip 0 (64x64) filled with seeded random depths each
  frame and mips 1-4 at x = 64, 96, 112, 120; constants come from a raw 688-byte constant buffer
  (`OccluderDepthPyramidConstants`, `_MipCount` 5); `AsyncGPUReadback` compares every texel of mips 1-4 with a CPU
  reference (farthest of 2x2, `min` with reversed Z). On D3D12 (GTX 1080 Ti, Windows players) 200 frames gave 0 wrong
  texels, so the harness matches the kernel where the barriers exist. A Web player with WebGPU as the only graphics API
  built (`result=Succeeded`, 44.6 MB, 9 min 46 s) and the built-in browser reports `navigator.gpu` with an NVIDIA Pascal
  adapter. Run at 23:27Z (past the 60-minute box, after waiting for a build seat): the player started on WebGPU
  (`Unity WebGPU: Version WebGPU 1.0`, `revZ=True`, adapter string `ANGLE (NVIDIA, NVIDIA GeForce GTX 1080 Ti ...)`) and
  logged `P9 start`, but no frame followed: the Browser pane was hidden, `requestAnimationFrame` fired 0 times in 2 s, so
  Unity's main loop never ran `Update` and no dispatch or readback happened.
  Second run 2026-12-23 01:51-01:54Z (Unity slot and `cpu.lock` held; the Browser pane again fired no frames): the same
  build served from 127.0.0.1 in Chrome 159.0.8154.113 `--headless=new` (scratch profile, `--enable-unsafe-webgpu`), same
  PC: `P9 DONE: dispatches=2000 readbacks=2000 readbackErrors=0 badFrames=6 badTexels mip1=0 mip2=34 mip3=7 mip4=0`
  (per frame: mip1 1024, mip2 256, mip3 64, mip4 16 texels); first wrong frame 861. Mip 1 is written straight from each
  thread's 2x2 and was always right; mips 2 and 3 merge through `s_farDepth`, where `#if !defined(SHADER_API_WEBGPU)`
  removes both `GroupMemoryBarrierWithGroupSync()` calls. Mip 4 (16 texels a frame) showed no error in this run.
- Mechanism: PRB-F09: no `workgroupBarrier()` between the `s_farDepth` write and read on WebGPU; the cross-warp merges
  (threads 32 and 0 at the last level) are where a wrong mip 4 value would show on a 32-wide GPU.
- Conditions: one browser, one GPU (NVIDIA Pascal), one run; rate and affected mips may differ elsewhere. The D3D12
  contrast is 200 frames (about 0.6 wrong frames expected at this rate), so it shows the harness matches the kernel, not
  a measured D3D12 rate.
- Applies to: WebGPU; compute.
- Unity 6.7: as shipped in Core RP 17.7.0.
- Implementation: none.
- Correctness: wrong depth-pyramid values on WebGPU, so GPU occlusion culling there tests against wrong depths.
- Verify: serve `prb2\build\web` on 127.0.0.1, open `index.html` in a browser that runs frames (headless Chrome did), read
  `P9 DONE` (2000 frames).
- Evidence: E4 (one WebGPU device run; the missing barriers are E4 from PRB-F09).
- Sources: Core RP 17.7.0 `Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute`.
- Overlaps: PRB-F09.

## Rejected

## Open questions

- Which `#pragma require` features other than `int64bufferatomics` lift Unity's DXC profile to SM 6.6 (F01), without the
  64-bit atomics device filter?
- WebGPU depth-pyramid race (F09) on other GPUs (AMD, Intel, mobile, Apple) and browsers (Firefox, Safari).
- ASTC decode mode at runtime (F08): needs an Android device capture.

## Discovered sources
