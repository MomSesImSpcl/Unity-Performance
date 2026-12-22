# PRB: compile-only probes of Unity 6.7 generated shader code

## Progress

- Done: project created, harness run 3 OK (all claims 1-7 compiled, outputs in `prb\out`). Claim 1 written (F01).
- In progress: claims 2-7 from `prb\out\cc` and `prb\out\sg`.
- Next: write F02 onward; then optional claims 8 (GPU run) and 9 (WebGPU compute compile).

## Method

- Unity 6000.7.1f1 (Windows 10, batch mode, `-nographics`), project created with `-batchmode -createProject`,
  URP, Core RP and Shader Graph 17.7.0 from the Editor's built-in packages. No downloads, no player builds.
- API: public `ShaderData.Pass.CompileVariant(ShaderType, string[] keywords, ShaderCompilerPlatform, BuildTarget,
  GraphicsTier.Tier1, forExternalTool: true)` and `PreprocessVariant(..., stripLineDirectives: true)`, called
  from an Editor script (`PrbProbe.Run`). Default platform keywords unless noted. `ShaderUtil.OpenCompiledShader`
  was not used because it opens the result in an external editor.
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

## Rejected

## Open questions

## Discovered sources
