# PRB: compile-only probes of Unity 6.7 generated shader code

## Progress

- Done: all nine claims written (F01-F09). Runs: create, run3 (claims 1-7, `-nographics`), run4 (`-prbPhase2`, GPU device for claim 8).
- In progress: nothing.
- Next: nothing; resume only to answer the open questions below. Scratch outputs: `prb\out\cc`, `prb\out\sg`, `prb\out\summary*.txt`.

## Method

- Unity 6000.7.1f1 (Windows 10, batch mode; `-nographics` except the F08 run, which used the default D3D12
  device on an NVIDIA GeForce GTX 1080 Ti), project created with `-batchmode -createProject`,
  URP, Core RP and Shader Graph 17.7.0 from the Editor's built-in packages. No downloads, no player builds.
- API: public `ShaderData.Pass.CompileVariant(ShaderType, string[] keywords, ShaderCompilerPlatform, BuildTarget,
  GraphicsTier.Tier1, forExternalTool: true)` and `PreprocessVariant(..., stripLineDirectives: true)`, called
  from an Editor script (`PrbProbe.Run`). Default platform keywords unless noted. `ShaderUtil.OpenCompiledShader`
  was not tried, to avoid launching an external editor from batch mode. Compute kernels: internal
  `ShaderUtil.CompileComputeShaderVariant(ComputeShader, kernel, keywords, GraphicsDeviceType, BuildTarget)` by reflection.
- Reading the bytecode: DXBC container parts decide FXC (`SHEX`) or DXC (`DXIL`). DXBC is disassembled with
  `D3DDisassemble` (D3DCompiler_47), DXIL with `IDxcCompiler::Disassemble` (the Editor's `Tools/dxcompiler.dll`).
  SPIR-V is decoded by a small reader (generator word, `RelaxedPrecision`, `Offset`, `ArrayStride`,
  `OpSelectionMerge` control bits, `OpSelect`). GLSL, MSL and WGSL are stored as text and read directly.
- Shader Graphs are built in code (`GraphData`, URP Unlit target, `FileUtilities.WriteShaderGraphToDisk`), imported,
  and their generated code read with `ShaderGraphImporter.GetShaderText` (the "View Generated Shader" text).
- Test shaders are original and minimal; excerpts below are from their compiled output only.

## Findings

### PRB-F01: `half` is 32-bit on desktop by default and min-precision with Unified, but only through Core RP or HLSLSupport (claim 1: confirmed, with a caveat)
- Topics: precision, platform, compilation-variants, unity-compat
- Claim: With the default Shader Precision Model, a fragment shader that includes Core RP `Common.hlsl` compiles
  `half` to 32-bit float on D3D11, D3D12, Vulkan (Windows), Metal (macOS) and WebGPU. With Unified it becomes
  min-precision on D3D11/D3D12 (`{min16f}` operands), Vulkan Windows (22 `RelaxedPrecision` decorations, was 0) and
  Metal macOS (`half3`, `half4` types). On mobile targets it is min-precision under both models: GLES3 `mediump`,
  Vulkan Android `RelaxedPrecision` (22), Metal iOS `half`. WebGPU stays `f32` under both models (no `f16` in the
  WGSL; only HLSLcc's `u_xlat16_*` names remain). The same shader with no include (a bare `HLSLPROGRAM`) keeps
  `half` 32-bit on every target, mobile and Unified included: `HLSLPROGRAM` does not auto-include `HLSLSupport.cginc`,
  so the mapping comes only from Core RP `Common.hlsl` (or `HLSLSupport.cginc` in `CGPROGRAM`).
- Mechanism: `Common.hlsl` defines `half` as `min16float` when `SHADER_API_MOBILE`, Switch or
  `UNITY_UNIFIED_SHADER_PRECISION_MODEL` is defined; HLSLcc lowers min16float to `mediump`, `RelaxedPrecision` or MSL
  `half`. The Player setting reaches the compiler only as the built-in define `UNITY_UNIFIED_SHADER_PRECISION_MODEL`:
  `GetShaderPlatformKeywordsForBuildTarget` lists it after `SetShaderPrecisionModel(Unified)`, and passing that
  define explicitly with the default model gives identical output.
- Conditions: affects ALU precision and register use only where the hardware honours the hint; uniforms stay 32-bit
  in the Metal output (`float4 _Tint` with `half(...)` conversions), GLES declares the uniform `mediump`.
- Applies to: all GPUs; D3D11, D3D12, Vulkan, Metal, GLES3, WebGPU; fragment stage tested; FXC + HLSLcc.
- Unity 6.7: available as is (Player > Shader Precision Model, `half`, `real`).
- Implementation: include Core RP (URP/HDRP shaders already do) or use `min16float` directly in hand-written
  `HLSLPROGRAM` code; do not expect bare `half` to change anything.
- Correctness: D3D12 compiled with FXC (DXBC, `SHEX` part) by default, so `half` is never true 16-bit there without
  DXC and `-enable-16bit-types` (see F06). Metal iOS `half` is a real 16-bit type: range limits apply.
- Verify: `CompileVariant` per platform, then count `min16f` (DXBC), `RelaxedPrecision` (SPIR-V), `mediump` (GLSL),
  `half` (MSL), `f16` (WGSL).
- Evidence: E4 (6000.7.1f1 compiled output of `PRB/HalfCore` and `PRB/HalfRaw`, 8 platform/target pairs x 2
  models; e.g. D3D11 Unified `dp3 r1.w {min16f}, r1.xyzx {min16f}, r1.xyzx {min16f}`, default `dp3 r0.w, r0.xyzx, r0.xyzx`;
  Vulkan SPIR-V generator 0x0008000A, i.e. glslang after HLSLcc).
- Sources: Core RP 17.7.0 `ShaderLibrary/Common.hlsl`; Editor `Data/Resources/CGIncludes/HLSLSupport.cginc`.
- Overlaps: HLC-F02 (HLSLSupport mapping) and U67-F06 agree for `CGPROGRAM`/Core RP shaders; new: bare
  `HLSLPROGRAM` gets no mapping, WebGPU ignores Unified, D3D12 defaults to FXC.

### PRB-F02: Shader Graph Branch node computes both inputs, and the compiled code keeps both texture samples (claim 2: confirmed)
- Topics: shader-graph, control-flow, texture-sampling
- Claim: A Branch node fed by two Sample Texture 2D nodes and a Boolean property generates both sample statements
  unconditionally, then calls `Unity_Branch_float4(Predicate, True, False, out Out)` whose body is
  `Out = Predicate ? True : False;`. The compiled variants keep both fetches: D3D11 `sample_b` on `t0` and `t1`, then
  `ne` on the property and `movc`; GLES3 two `texture()` calls and a `?:` select.
- Mechanism: node inputs are evaluated into locals before the function call (function arguments), so the compiler
  only sees a select of two already computed values; nothing it can turn into a branch.
- Conditions: costs every input on every pixel; cheap when the inputs are cheap, wasteful for texture fetches or long
  sub-graphs. A keyword (F03) or a Custom Function node with a real `if` avoids it.
- Applies to: all GPUs; D3D11 (FXC), GLES3 (HLSLcc) tested; fragment stage; URP Unlit target.
- Unity 6.7: available as is (Branch node); behaviour verified in Shader Graph 17.7.0.
- Implementation: for expensive alternatives use a Boolean keyword, or a Custom Function with `[branch] if`.
- Correctness: no divergence hazards; both inputs must be valid to evaluate (no out-of-range reads on the unused side).
- Verify: View Generated Shader, then `CompileVariant` and count sample instructions.
- Evidence: E4 (generated code of `G1_Branch.shadergraph`; compiled D3D11 body is exactly `sample_b`, `sample_b`, `ne`,
  `movc`, `mov`, `ret`; the HDR-decode `if` of each sample folds away because the texture struct passes zero `hdrDecode`).
- Sources: Shader Graph 17.7.0 `Editor/Data/Nodes/Utility/Logic/BranchNode.cs`.
- Overlaps: none found in knowledge/; agrees with the claim as stated in UGS.

### PRB-F03: "Allow Definition Override" keywords generate a ternary, but the compiler still removes the unused side (claim 3: half confirmed, half refuted)
- Topics: shader-graph, compilation-variants, control-flow
- Claim: A new Shader Graph keyword defaults to Definition Shader Feature, scope Local and Allow Definition Override on.
  With the override on, the Keyword node generates `float4 Out = _PRB_USE_A ? On : Off;` instead of `#if defined(...)`,
  and both input sub-graphs stay in the generated code of every variant (confirmed for the generated HLSL). The pragma
  is still `#pragma shader_feature_local _ _PRB_USE_A`, and Unity's preprocessor turns the keyword into a constant:
  `static const int _PRB_USE_A = 0;` in the off variant and the literal `1` in the on variant. FXC and HLSLcc then
  fold the ternary: the compiled D3D11 and GLES3 variants contain one texture fetch each (`t0`/`_TexB` off, `_TexA` on),
  the same as the `#if` form with the override off. So "both sides stay in every variant" holds for the HLSL text,
  not for the compiled variants, unless Shader Build Settings change the definition to Dynamic Branch (not tested).
- Mechanism: Shader Graph treats an overridable keyword as a possible dynamic branch at code-generation time
  (`KeywordNode.GenerateNodeCode`); the static definition makes the condition a compile-time constant, so dead-code
  elimination removes the unused side.
- Conditions: runtime cost is unchanged for static definitions; compile time grows a little (both sides parsed and
  optimised per variant). Inputs with side effects (UAV writes) would not be removed.
- Applies to: all GPUs; D3D11 (FXC) and GLES3 tested; URP Unlit target, fragment stage.
- Unity 6.7: available as is (Blackboard keyword option, Graphics settings > Shader Build Settings).
- Implementation: leave the default; switch it off only to get `#if` blocks in the generated code for readability.
- Correctness: graphs saved before keyword version 2 load with the option off (`ShaderKeyword` upgrade path).
- Verify: `PreprocessVariant` shows the constant; compiled variants show one fetch.
- Evidence: E4 (generated `G2_KeywordOverride` and `G3_KeywordNoOverride`; preprocessed and compiled kwoff/kwon
  variants for D3D11 and GLES3).
- Sources: Shader Graph 17.7.0 `Editor/Data/Nodes/Utility/KeywordNode.cs`, `Editor/Data/Graphs/ShaderKeyword.cs`,
  `Documentation~/Keywords-reference.md`.
- Overlaps: refines the UGS claim: the ternary is real, the runtime cost is not.

### PRB-F04: FXC acts on `[branch]`/`[flatten]`; DXC keeps the branch and passes the hint to the driver (claim 4: kept by both, in different ways)
- Topics: control-flow, compilation-variants, platform
- Claim: Test: per-pixel condition with a `SampleLevel` on each side. FXC (D3D11, and D3D12 by default): no hint and
  `[branch]` both give `if_nz ... else ... endif` with one fetch per side; `[flatten]` gives two unconditional
  `sample_l` and a `movc`. HLSLcc targets inherit FXC's choice: Vulkan (HLSLcc + glslang) `OpBranchConditional`
  vs one `OpSelect` for `[flatten]`, Metal and GLES3 `if` vs a select. DXC (`#pragma use_dxc`, D3D12 DXIL and Vulkan
  SPIR-V, generator 0x000E0000): all three variants keep a real branch; `[branch]` adds `!dx.controlflow.hints` value 1
  (DXIL) or SelectionControl DontFlatten (SPIR-V), `[flatten]` adds value 2 or Flatten, no hint adds nothing.
  `#pragma use_dxc` without an API list left D3D11 on FXC (DXBC `SHEX`).
- Mechanism: FXC if-converts itself; DXC leaves if-conversion to the driver compiler and records the request.
- Conditions: with DXC, `[flatten]` is a request the driver may ignore; with FXC it is final for every HLSLcc target.
- Applies to: D3D11, D3D12, Vulkan, Metal, GLES3; fragment stage; FXC, HLSLcc, DXC.
- Unity 6.7: available as is.
- Implementation: `[branch] if (cond) { expensive fetch }` where the condition is coherent; `[flatten]` only for short arms.
- Correctness: FXC `[flatten]` executes both fetches, so both must be safe (see F05).
- Verify: DXBC `if_nz`/`movc`; DXIL `dx.controlflow.hints`; SPIR-V `OpSelectionMerge` control mask.
- Evidence: E4 (`PRB/BranchHints` and `PRB/BranchHintsDxc`, 3 keyword variants x 8 platform/target pairs).
- Sources: DXIL metadata name `dx.controlflow.hints` as printed by the Editor's `dxcompiler.dll` disassembler.
- Overlaps: HLC-F16 and DSK-F25 agree (hints are requests); new: DXC never if-converts here, FXC does for `[flatten]`.

### PRB-F05: `UNITY_OUT_OF_BOUNDS_BRANCH` is empty on D3D and `[branch]` on Metal, and keeps Metal's guarded read inside an `if` (claim 5: confirmed)
- Topics: control-flow, memory-layout, correctness, platform
- Claim: Preprocessed with Core RP `Common.hlsl`, the macro expands to nothing on D3D11 (`if (idx < _Count)`; D3D11.hlsl
  does not define it, `Validate.hlsl` falls back to empty) and to `[branch]` on Metal (`[branch] if (idx < _Count)`).
  FXC flattens the unhinted guard: D3D11 runs `ld_structured` for every pixel and masks the result with `and`. Metal
  (macOS and iOS) with the macro keeps `if` around the `_Buf[...]` read; without it the MSL reads `_Buf[u_xlatu0]`
  unconditionally and selects. GLES3 behaves like Metal (`if` with the macro, a select without).
- Mechanism: FXC if-converts the cheap guarded load; HLSLcc translates that DXBC, so the read leaves the guard on every
  HLSLcc target. D3D returns zero for out-of-range structured reads; MSL out-of-range reads are undefined behaviour.
- Conditions: matters whenever the guard protects an index that can exceed the buffer; harmless on D3D.
- Applies to: Metal (both), GLES3; D3D11 as the source of the flattening; fragment stage; FXC + HLSLcc.
- Unity 6.7: available as is (Core RP API headers).
- Implementation: `UNITY_OUT_OF_BOUNDS_BRANCH if (i < count) { v = buf[i]; }` or clamp the index.
- Correctness: the Vulkan output kept one branch in both variants; my SPIR-V reader does not show whether the load is
  inside it, so Vulkan is unverified.
- Verify: MSL text: the buffer read must sit inside the `if`.
- Evidence: E4 (`PRB/Oob`, macro vs `PRB_NO_MACRO`, preprocessed and compiled for D3D11, Metal macOS/iOS, GLES3, Vulkan).
- Sources: Core RP 17.7.0 `ShaderLibrary/API/Metal.hlsl`, `API/Validate.hlsl` (UUM-126860 comment).
- Overlaps: HLC-F09 agrees and is now E4 for Metal and GLES3.

### PRB-F06: The device-feature keywords force DXC for their on-variant, but the wave keyword only did so in a compute kernel (claim 6: confirmed for compute and native 16-bit, refuted for a fragment wave op)
- Topics: compilation-variants, wave-ops, precision, unity-compat
- Claim: Compute kernel with `#pragma multi_compile _ UNITY_DEVICE_SUPPORTS_WAVE_ANY` and `WaveActiveSum` in the on
  branch: the off variant compiles with FXC/HLSLcc everywhere (D3D12 included); the on variant compiles with DXC on
  D3D12 (DXIL, `dx.op.waveActiveOp`), Vulkan (generator 0x000E0000, `GroupNonUniformArithmetic` capability) and Metal
  (SPIRV-Cross style MSL, `simd_sum`). D3D11 and WebGPU return no on-variant at all (success false, zero bytes, no
  message), so only the off path exists there. Fragment shader with `UNITY_DEVICE_SUPPORTS_NATIVE_16BIT` and
  `float16_t`: on-variant DXC on D3D12 (DXIL with `half`/`i16` types), Vulkan (DXC generator) and Metal (`half2`);
  no on-variant on D3D11, GLES3, WebGPU. Fragment shader with the wave keyword: the on-variant failed on all eight
  platform/target pairs with `undeclared identifier 'WaveActiveSum'`, i.e. it was not sent to DXC.
  Both keywords appear in the pass keyword list (global scope), so the build carries both variants where the
  platform supports the feature.
- Mechanism: Unity maps these predefined keywords to a DXC compile with the matching feature flags and selects the
  variant at runtime from device capabilities, like a tier keyword.
- Conditions: doubles variants per keyword; on D3D11, GLES3 and WebGPU only the fallback exists, so keep it correct.
- Applies to: D3D12, Vulkan, Metal (on-variants); compute for waves, fragment for native 16-bit; DXC.
- Unity 6.7: available as is (compute); fragment-stage wave ops need another route (unverified which).
- Implementation: `#pragma multi_compile _ UNITY_DEVICE_SUPPORTS_WAVE_ANY` in a `.compute` file; groupshared path in
  `#else`.
- Correctness: the off variant is what D3D11/WebGPU and non-capable devices run; test it separately.
- Verify: DXBC vs DXIL container part, SPIR-V generator word and capabilities.
- Evidence: E4 (`PrbWaveCS.compute` via internal `ShaderUtil.CompileComputeShaderVariant` (reflection), 5 APIs;
  `PRB/Wave`, `PRB/Native16` fragment shaders via `CompileVariant`, 8 platform/target pairs).
- Sources: Unity 6.7 manual `sl-shader-compile-targets` (as cited in U67-F05).
- Overlaps: U67-F05 agrees for compute and native 16-bit; it does not say the wave keyword fails in fragment shaders.

### PRB-F07: StructuredBuffer of `{float3; float}` has stride 16 and offsets 0/12 on D3D, Vulkan and Metal (claim 7: same layout everywhere; one DXC-to-GLES hazard)
- Topics: memory-layout, platform, correctness
- Claim: `struct S { float3 p; float w; }`: D3D11/D3D12 FXC `dcl_resource_structured t0, 16`, loads at byte 0 and 12.
  HLSLcc (default for Vulkan, Metal, GLES3, WebGPU) does not translate the struct: it declares each element as
  `uint value[4]` (WGSL `array<u32, 4u>`, Vulkan `ArrayStride 4` inside a 16-byte element) and reads words by byte
  offset, so the layout is D3D's by construction. With `#pragma use_dxc`: D3D12 DXIL `bufferLoad` offsets 0 and 12;
  Vulkan SPIR-V `Offset` 0/12, `ArrayStride 16`; Metal `packed_float3 p; float w;`. The reverse order
  `struct T { float w; float3 p; }` also stays 16 bytes with `p` at 4 on D3D, HLSLcc targets, DXC Vulkan (Offset 0/4,
  stride 16) and DXC Metal (`packed_float3`). Hazard: `use_dxc` also applied to GLES3 and emitted a plain
  `layout(std430) buffer { PrbT _m0[]; }` with `float w; vec3 p;` and no member offsets; under std430 rules `p` sits at
  16 and the stride is 32, so that buffer would no longer match a 16-byte C# struct (GPU read not run).
- Mechanism: HLSLcc emulates D3D structured buffers with raw word arrays; DXC SPIR-V uses D3D-compatible offsets;
  SPIRV-Cross uses `packed_float3` on Metal but cannot write member offsets in GLSL ES.
- Conditions: `{float3; float}` is safe everywhere tested; `{float; float3}` is safe except DXC on GLES3.
- Applies to: D3D11, D3D12, Vulkan, Metal, GLES3, WebGPU; fragment stage tested; FXC, HLSLcc, DXC.
- Unity 6.7: available as is.
- Implementation: order members large to small (`float3` first), or pad explicitly; match `Marshal.SizeOf`/stride 16.
- Correctness: avoid `use_dxc` on GLES for buffers with a scalar before a `float3`, or pad the struct.
- Verify: DXBC `dcl_resource_structured` stride; SPIR-V `Offset`/`ArrayStride`; MSL/GLSL struct text.
- Evidence: E4 (`PRB/Stride` and `PRB/StrideDxc`, 8 platform/target pairs each).
- Sources: compiled output only; std430 rules from the GLSL ES 3.1 specification (E1 for the stride consequence).
- Overlaps: none in knowledge/ that states this per compiler.

### PRB-F08: Core RP `GPUSort` mis-sorts non-power-of-two counts above one group and odd counts (claim 8: confirmed by a GPU run)
- Topics: algorithms, compute, correctness, measurement
- Claim: `GPUSort.Dispatch` with the HDRP 17.7.0 `GPUSort.compute` kernel (copied into the probe project), random
  unique `uint` keys, `maxDepth = uint.MaxValue`: n = 1000, 2048, 4096, 8192 sorted correctly (descending); n = 2047
  (779 keys out of place, first inversion at 2045), 2049 (1192), 3000 (2992, inversion at 2047) and 6000 (all 6000,
  inversion at 4095) came back wrong. Every result was still a permutation of the input with intact key/value pairs:
  the data is reordered wrongly, not lost.
- Mechanism: the merge loop runs `for (h = 4096; h <= min(n, maxDepth); h *= 2)`, so for n between powers of two the
  last merge level never runs (3000: only the 2048-element blocks get sorted); the in-group bounds test
  `t * 2 + 1 < _Total` uses the thread index without the group offset and skips the last pair when n is odd.
- Conditions: correct for powers of two and for even n up to 2048; anything else needs padding.
- Applies to: GPUs with 1024-thread groups; tested on NVIDIA GeForce GTX 1080 Ti, Direct3D 12 (feature level 12.1),
  Unity batch mode with a graphics device.
- Unity 6.7: available as is (`UnityEngine.Rendering.GPUSort`, kernel shipped in HDRP).
- Implementation: pad to the next power of two with key 0 (sorts last in descending order) and pass the padded count.
- Correctness: wrong order without any error; check results once per count range in tests.
- Verify: CPU reference sort and permutation check (the probe's `GpuSortTest`).
- Evidence: E4 (runtime result on one GPU; no timing measured).
- Sources: Core RP 17.7.0 `Runtime/Utilities/GPUSort/GPUSort.cs`; HDRP 17.7.0 `Runtime/Utilities/GPUSort/GPUSort.compute`.
- Overlaps: ALG-F07 (E0 caveat) is now confirmed.

### PRB-F09: The GPU Resident Drawer depth-pyramid kernel has no workgroup barriers in its WebGPU output (claim 9: confirmed)
- Topics: compute, correctness, platform
- Claim: `OccluderDepthPyramidKernels.compute`, kernel `OccluderDepthDownscale`, no keyword and `USE_SRC`: the WGSL
  output uses the groupshared array (`var<workgroup> TGSM0 : array<..., 32u>`, 13 references) but contains no
  `workgroupBarrier()`. The same kernel has 11 `sync_g_t` on D3D11/D3D12, 11 `OpControlBarrier` on Vulkan and 11
  `threadgroup_barrier` on Metal (six calls of two barriers in source, merged once by the compiler).
- Mechanism: the source wraps both `GroupMemoryBarrierWithGroupSync()` calls of `SubgroupMergeDepths` in
  `#if !defined(SHADER_API_WEBGPU)`, so the write to `s_farDepth` by one thread and the read by another are unordered.
- Conditions: affects GPU occlusion culling depth pyramids on WebGPU; the result can depend on scheduling.
- Applies to: WebGPU; compute; HLSLcc WGSL output.
- Unity 6.7: as shipped in Core RP 17.7.0.
- Implementation: not ours to change; treat GPU occlusion culling results on WebGPU as unverified.
- Correctness: data race by construction; no GPU run on WebGPU was made to show a wrong result.
- Verify: WebGPU player with occlusion culling and a depth-pyramid readback against D3D12.
- Evidence: E4 (compiled WGSL via internal `ShaderUtil.CompileComputeShaderVariant`, `GraphicsDeviceType.WebGPU`).
- Sources: Core RP 17.7.0 `Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute`.
- Overlaps: UGS open question answered: the barriers are absent in the generated code.

## Rejected

- "Allow Definition Override keeps both keyword sides in every compiled variant": refuted for static definitions (F03); only the generated HLSL keeps both.
- "`[branch]`/`[flatten]` are ignored by DXC": DXC keeps them as driver hints (F04), it just does not if-convert.

## Open questions

- Fragment-stage wave intrinsics: which Unity 6.7 route (pragma, `#pragma use_dxc`, `require`) makes `UNITY_DEVICE_SUPPORTS_WAVE_ANY` work outside compute (F06)?
- DXC-to-GLES3 struct layout (F07): confirm with a GPU readback on a GLES device before writing it into the knowledge base.
- Vulkan (HLSLcc) guarded buffer read (F05): is the load inside the branch? Needs a SPIR-V disassembler.
- Shader Build Settings override to Dynamic Branch for an overridable Shader Graph keyword (F03): not compiled here.

## Discovered sources

- None beyond the Editor-bundled packages and tools named above.
