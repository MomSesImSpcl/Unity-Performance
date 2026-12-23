# HLC: HLSL language, DXC, FXC, SPIR-V, cross-compilation, compiler optimizations

Path note: the brief names `<Unity install>/Editor/Data/CGIncludes`; in 6000.7.1f1 the built-in includes are at
`<Unity install>/Editor/Data/Resources/CGIncludes/`. The 6000.7.1f1 install also carries the offline 6.7 manual at
`<Unity install>/Editor/Data/Documentation/en/Manual/`, used below as the version-matched manual (URLs are the pages' own
canonical `docs.unity3d.com/6000.7` links, or the `docs.unity.com/en-us/engine/6000.7` path where already known).

## Sources reviewed
- Unity 6.7 CGIncludes `HLSLSupport.cginc`: `<Unity install>/Editor/Data/Resources/CGIncludes/` (read 2026-12-22; revision 6000.7.1f1; licence Unity Companion License (Unity source, read only); status done for compiler and precision macros)
- Unity Core RP 17.7.0 `ShaderLibrary/Common.hlsl` and `ShaderLibrary/API/*.hlsl`: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core/` (read 2026-12-22; revision 17.7.0 bundled with 6000.7.1f1; licence Unity Companion License; status done for API defines, wave and precision blocks)
- Unity Core RP 17.7.0 STP shaders (`Runtime/STP/StpCommon.hlsl`, `Stp.hlsl`, `StpSetup.compute`, `StpTaa.compute`) (read 2026-12-22; 17.7.0; Unity Companion License; status partial: precision, wave and platform-bug switches only)
- Unity 6.7 manual, Shader compilation: https://docs.unity3d.com/6000.7/Documentation/Manual/shader-compilation.html (read from the 6000.7.1f1 offline manual `shader-compilation.html`, 2026-12-22; licence Unity documentation terms; status done)
- Unity 6.7 manual, Compile shaders with the DirectX 12 compiler: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reducing/shader-dxc-compiler (offline `shader-dxc-compiler.html`, 2026-12-22; Unity documentation terms; done)
- Unity 6.7 manual, Use 16-bit precision in shaders (offline `SL-Use16BitPrecisionInShaders.html`, 2026-12-22; Unity documentation terms; done)
- Unity 6.7 manual, Shader compile targets / GPU feature keywords (offline `SL-ShaderCompileTargets.html`, 2026-12-22; done for the DX12/Vulkan/Metal keyword section) and pragma reference (offline `SL-PragmaDirectives.html`, `SL-Pragma-require.html`; partial: compiler-related rows)
- Microsoft, Optimizing HLSL Shaders: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-optimize (retrieved 2026-12-22; updated 2025-03-11; licence CC BY 4.0 (Microsoft Learn docs); done)
- Microsoft, Using HLSL minimum precision: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/using-hlsl-minimum-precision (2026-12-22; updated 2025-03-11; CC BY 4.0; done)
- Microsoft, Packing rules for constant variables: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-packing-rules (2026-12-22; updated 2025-03-11; CC BY 4.0; done)
- Microsoft, HLSL Shader Model 6.0: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/hlsl-shader-model-6-0-features-for-direct3d-12 (2026-12-22; updated 2026-08-28; CC BY 4.0; done)
- DXC wiki, 16 Bit Scalar Types: https://github.com/microsoft/DirectXShaderCompiler/wiki/16-Bit-Scalar-Types (2026-12-22; last edited 2024-10-10; DXC repo licence (University of Illinois/NCSA with LLVM exceptions); done)
- DXC wiki, Wave Intrinsics: https://github.com/microsoft/DirectXShaderCompiler/wiki/Wave-Intrinsics (2026-12-22; last edited 2026-06-22; NCSA; done)
- DXC wiki, Porting shaders from FXC to DXC: https://github.com/microsoft/DirectXShaderCompiler/wiki/Porting-shaders-from-FXC-to-DXC (2026-12-22; last edited 2021-01-30; NCSA; done)
- DXC `docs/DXIL.rst`: https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/DXIL.rst (same clone and commit; NCSA; partial: precise, denorm mode, FMad/Fma, Exp, Rsqrt)
- DXC `docs/SPIR-V.rst`: https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/SPIR-V.rst (sparse clone, commit 9c9779de3d7a60f9ff6bf7e3fdc566dd32de8956, 2026-12-18; NCSA; partial: optimization, types, layout, control flow, barriers, wave, options, unsupported features)
- HLSL specs site and proposals index: https://microsoft.github.io/hlsl-specs/ , https://microsoft.github.io/hlsl-specs/proposals/ (2026-12-22; no date on page; licence CC BY 4.0 per repo (not stated on page); done for status list)
- HLSL proposal 0009 Math Modes: https://microsoft.github.io/hlsl-specs/proposals/0009-math-modes/ (2026-12-22; status Under Review; done)
- Microsoft Learn Scalar data types: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-scalar (retrieved 2026-12-22; updated 2023-09-12; CC BY 4.0; done)
- Microsoft Learn if statement, for statement, Variable syntax: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-if (updated 2023-08-18), .../dx-graphics-hlsl-for (2021-06-30), .../dx-graphics-hlsl-variable-syntax (2025-04-15) (retrieved 2026-12-22; CC BY 4.0; done)
- D3D11.3 Functional Specification: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm (downloaded 2026-12-22 to scratchpad, archive copy, no revision stamp; licence CC BY 4.0 per DirectX-Specs repo (not stated in file); partial: §3.1 floating point, §7.3, §7.14, §11, §22.4, §22.10, §22.12)
- Vulkan Guide, Shader Memory Layout, Subgroups, HLSL in Vulkan: https://docs.vulkan.org/guide/latest/shader_memory_layout.html , .../subgroups.html , .../hlsl.html (retrieved 2026-12-22; "latest", no revision on page; licence CC BY 4.0 (Vulkan Guide repo; not stated on page); done)
- Unity HLSLcc (public): https://github.com/Unity-Technologies/HLSLcc (shallow clone, commit 3ea1fcd6bd0ac445bc078de0bf32f0950188577b, 2020-09-23; MIT (bstring BSD); partial: precision, precise, coherent, barrier translation)
- SPIRV-Cross README: https://github.com/KhronosGroup/SPIRV-Cross (retrieved 2026-12-22; Apache-2.0; partial: README only, little on semantic losses)
- Mesa NIR docs and source: https://docs.mesa3d.org/nir/index.html , https://docs.mesa3d.org/nir/alu.html , sparse clone of https://gitlab.freedesktop.org/mesa/mesa commit dda9bd997e49480f1cf7bbce4354b5796943f68e (2026-12-22) (MIT; partial: pass list, loop unroll, peephole select, preamble, uniform atomics, ALU integer division)
- LLVM DirectX backend usage: https://llvm.org/docs/DirectXUsage.html (retrieved 2026-12-22; "last updated 2026-12-22", LLVM 24 dev docs; Apache-2.0 with LLVM exception; done)
- LLVM AMDGPU usage: https://llvm.org/docs/AMDGPUUsage.html (retrieved 2026-12-22; LLVM 24 dev docs; Apache-2.0 with LLVM exception; partial: first 100k characters: private/scratch memory, wavefront size)
- Unity 6.7 manual, Writing compute shaders for multiple platforms: https://docs.unity3d.com/6000.7/Documentation/Manual/class-ComputeShader-crossplatform.html (offline copy, 2026-12-22; done) and ScriptReference Matrix4x4, ComputeBuffer constructor (offline copy; done)

## Findings

### HLC-F01: Unity 6.7 compiles HLSL with FXC for every API by default; DXC only on request
- Topics: compilation-variants, unity-compat, platform
- Claim: D3D11 uses FXC (DXBC). D3D12 uses FXC or DXC per the build profile's Shader Compiler Backend Selection. OpenGL Core/ES and Metal use FXC then HLSLcc bytecode translation (GLSL / MSL). Vulkan uses FXC, HLSLcc to GLSL, then glslang to SPIR-V. Consoles use their own compilers. `HLSLSupport.cginc` mirrors this: `UNITY_COMPILER_HLSL` for D3D11, plus `UNITY_COMPILER_HLSLCC` for GL, GLES, Metal, Vulkan, Switch, WebGPU; `UNITY_COMPILER_DXC` only when DXC runs.
- Mechanism: HLSLcc translates DXBC, so everything FXC cannot express (SM6 wave ops, native 16-bit, SM5.1+ syntax) is unavailable on the default path of every API, not only D3D11.
- Conditions: a technique that needs DXC (wave intrinsics, `float16_t`, templates, SM6.x) needs `#pragma use_dxc` or the GPU-feature keywords (F04, F05). DXC is production-supported only for D3D12 on Windows; on Vulkan and Metal the 6.7 manual calls it experimental, not ready for production.
- Applies to: all GPUs; all Unity graphics APIs; all stages; FXC SM5.0 max, DXC SM6.x
- Unity 6.7: available as is (`#pragma use_dxc [api]`, `#pragma never_use_dxc [api]`, build-profile backend selection)
- Implementation: guard DXC-only code with `#if defined(UNITY_COMPILER_DXC)`; keep an FXC path for D3D11/GL/mobile.
- Correctness: two compilers may give different results for the same source (F08). Building for D3D11 and D3D12 with DXC compiles two shader sets (manual).
- Verify: Compile and show code in the shader Inspector per API; check for `UNITY_COMPILER_DXC` in the preprocessed source.
- Evidence: E1 (Unity 6.7 manual pages shader-compilation and shader-dxc-compiler; 6000.7.1f1 `HLSLSupport.cginc` lines 12-20)
- Sources: https://docs.unity3d.com/6000.7/Documentation/Manual/shader-compilation.html , https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reducing/shader-dxc-compiler
- Overlaps: knowledge/rendering-engine/shader-build-settings.md (DXC bullet) agrees; it does not say that Vulkan/Metal/GL also go through FXC plus HLSLcc, nor that DXC there is experimental.

### HLC-F02: `half` means different things per Unity target; it is only a hint unless native 16-bit is on
- Topics: precision, unity-compat, platform
- Claim: In 6000.7.1f1 `HLSLSupport.cginc`, with the default precision model `half` becomes `float` on desktop Metal/Vulkan/WebGPU and stays FXC `half` (32-bit) on D3D11/D3D12; on GLES, mobile Metal/Vulkan/WebGPU and Switch it becomes `min16float`. With Shader Precision Model = Uniform (`UNITY_UNIFIED_SHADER_PRECISION_MODEL`) `half` becomes `min16float` everywhere the HLSL or DXC compiler runs, and samplers stay 32-bit unless declared `_half`. The manual: `min16float` becomes `mediump` on GL, a `RelaxedPrecision` float on Vulkan, stays `min16float` on D3D, and on Metal a float that the GPU may run at 16 bits. SRP Core `Common.hlsl` defines `real` as `half` only on `SHADER_API_MOBILE`, Switch or the uniform model.
- Mechanism: `min16float`/`mediump`/`RelaxedPrecision` let the driver pick any precision of at least 16 bits per operation; desktop drivers usually run them at 32 bits.
- Conditions: `half` helps register pressure and ALU rate only where the driver honours relaxed precision (mainly mobile GPUs: see MOB). It can never be relied on for range: code must be correct at both 16 and 32 bits.
- Applies to: all; all APIs; all stages; FXC+HLSLcc and DXC
- Unity 6.7: available as is (`half`, `real`, Player > Shader Precision Model)
- Implementation: use `half` for colours, normals and unit vectors; `float` for positions, UVs on large textures, depth, time and accumulators.
- Correctness: precision artefacts appear only on devices that honour 16 bits, so desktop testing hides them. The manual: Unity ignores `h` literal suffixes (`2.0h` is `2.0f`); a `half` in a buffer has 32-bit size and alignment by default.
- Verify: run on a 16-bit-capable mobile GPU; inspect the generated GLSL (`mediump`) or SPIR-V (`RelaxedPrecision`).
- Evidence: E1 (6000.7.1f1 `HLSLSupport.cginc` lines 219-295, Core RP 17.7.0 `Common.hlsl` lines 116-189, 6.7 manual Use 16-bit precision; Microsoft Learn Scalar data types: D3D10+ targets map `half` to `float`)
- Sources: https://docs.unity3d.com/6000.7/Documentation/Manual/SL-Use16BitPrecisionInShaders.html
- Overlaps: knowledge/rendering-engine/gpu-load.md (Shader Graph bullet: desktop runs half as float unless Shader Precision Model is Unified) agrees; refinement: even with Uniform, `min16float` is only a hint that desktop drivers may run at 32 bits. The same bullet's "blend results instead of branching" is a conditional choice, not a rule (F16).

### HLC-F03: Minimum precision is a lower bound, not a type size
- Topics: precision, correctness
- Claim: Microsoft: drivers may implement `min16float`, `min10float`, `min16int` and `min12int` with any precision at or above the stated bits, and may ignore them entirely; shader constants stay 32-bit; the types in an expression decide the precision of the operation (C-like), not the destination; mixing precisions inside a shader costs conversions. WARP always runs 32-bit; the reference rasterizer quantizes each instruction and is the tool for finding code that silently needs more precision. DXC's SPIR-V back end maps the min types to 32-bit types with `RelaxedPrecision` unless `-enable-16bit-types` is set.
- Mechanism: precision is chosen per instruction by the driver compiler, so the same shader can round differently on two GPUs.
- Conditions: helps on GPUs with double-rate or packed FP16 and register files that hold two halves per register; no effect on GPUs that ignore it. Counterproductive when values bounce between float and half (conversion instructions).
- Applies to: D3D11.1+ (Windows 8+), Vulkan (RelaxedPrecision), GL ES (mediump); all stages
- Unity 6.7: available as is through `half` (F02)
- Implementation: keep a whole computation chain in one precision; convert once at the boundary.
- Correctness: never use min precision for values that need more than about 3 significant decimal digits or exceed 65504; Microsoft also advises against relying on clamping or wrapping that depends on the underlying precision.
- Verify: compare output with `half` replaced by `float`; inspect conversion instructions in vendor disassembly.
- Evidence: E1 (Microsoft Learn minimum-precision and Scalar data types pages; DXC SPIR-V.rst "Minimal precision scalar types" table)
- Sources: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/using-hlsl-minimum-precision , https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/SPIR-V.rst
- Overlaps: none found in knowledge/authoring/shaders-*.md.

### HLC-F04: Native 16-bit (`float16_t`) is SM6.2 + DXC + device support, reached in Unity only through a keyword
- Topics: precision, unity-compat, compilation-variants, memory-layout
- Claim: DXC `-enable-16bit-types` (SM6.2+, HLSL 2018+) makes `half` and `float16_t` true 16-bit and maps `min16float`/`min16int` to 16-bit with a warning; `int16_t`/`uint16_t` appear; FP16 denormals must be preserved; no FP16 atomics; cbuffer rows stay 16 bytes (8 halves per row) and structs use natural scalar alignment; SM6.2 adds templated `ByteAddressBuffer.Load<T>`. Unity 6.7: `#pragma multi_compile _ UNITY_DEVICE_SUPPORTS_NATIVE_16BIT` makes Unity compile the keyword-on variant with DXC and the 16-bit flags, and pick it at runtime when the GPU supports it (D3D12, Vulkan, Metal; Vulkan/Metal DXC is experimental). The manual warns buffer layouts may change because `half`/`min16float` become 16-bit. STP (Core RP 17.7.0) uses exactly this keyword and `float16_t` types.
- Mechanism: true 16-bit types are guaranteed 16-bit storage and math, unlike min precision, so packed FP16 ALUs and halved register use become reliable.
- Conditions: helps ALU- or register-bound kernels on GPUs with fast FP16; hurts or does nothing on GPUs without it, and buffer layouts shared with C# change.
- Applies to: D3D12 SM6.2 GPUs with native 16-bit ops; Vulkan with 16-bit storage/float16 features; Metal; compute and graphics stages
- Unity 6.7: available as is (`UNITY_DEVICE_SUPPORTS_NATIVE_16BIT` keyword, `#pragma require native16bit`)
- Implementation: `#pragma multi_compile _ UNITY_DEVICE_SUPPORTS_NATIVE_16BIT`, then `#if defined(UNITY_DEVICE_SUPPORTS_NATIVE_16BIT)` around `float16_t` code; keep a 32-bit path.
- Correctness: C#-side structs read by a 16-bit variant must match the 16-bit layout or use separate buffers per variant.
- Verify: Frame Debugger / PIX shows which variant ran; check DXIL `UseNativeBit16` flag.
- Evidence: E1 (DXC wiki 16 Bit Scalar Types; 6.7 manual SL-ShaderCompileTargets; Core RP 17.7.0 `StpCommon.hlsl` lines 36-56)
- Sources: https://github.com/microsoft/DirectXShaderCompiler/wiki/16-Bit-Scalar-Types , https://docs.unity3d.com/6000.7/Documentation/Manual/SL-ShaderCompileTargets.html
- Overlaps: none found.

### HLC-F05: Wave intrinsics in Unity: compute only in SRP Core, keyword-gated, and size must not be assumed
- Topics: wave-ops, unity-compat, compute, correctness
- Claim: Unity 6.7 exposes wave ops through `#pragma multi_compile _ UNITY_DEVICE_SUPPORTS_WAVE_ANY` (or `_8` to `_128`), which compiles the on-variant with DXC and selects it at runtime; a size keyword also defines `UNITY_HW_WAVE_SIZE`. SRP Core `Common.hlsl` defines `UNITY_HW_SUPPORTS_WAVE` only for `SHADER_STAGE_COMPUTE`, on purpose, and replaces wave intrinsics by compile errors when no wave-capable compiler is active. Microsoft/DXC: `WaveGetLaneCount` is 4 to 128 and varies by vendor and generation; size work by the minimum; ballot bit counts are not portable. Unity's own STP compute shaders have wave reductions disabled because of platform-specific problems and DXC artefacts on some Qualcomm Android devices.
- Mechanism: wave ops replace groupshared round trips and barriers when the reduction fits in one wave.
- Conditions: helps reductions, compaction, scalarization of uniform values; only valid when lanes are active as expected (F17). Counterproductive when code assumes 32 or 64 lanes on hardware with other widths.
- Applies to: D3D12 SM6.0+, Vulkan 1.1 subgroups (SPIR-V 1.3), Metal SIMD-groups; compute (pixel shaders in HLSL, but Unity's SRP macros are compute-only)
- Unity 6.7: available as is (keywords above; `#pragma require wavebasic|wavevote|waveballot|wavemath|waveshuffle|wavemultiprefix|quadshuffle`)
- Implementation: write a groupshared fallback in the keyword-off variant; use `UNITY_HW_WAVE_SIZE` only with a size keyword.
- Correctness: never derive group size or loop counts from a fixed lane count without a size keyword.
- Verify: test both variants; force the fallback on a device without the feature.
- Evidence: E1 (6.7 manual SL-ShaderCompileTargets; Core RP 17.7.0 `Common.hlsl` lines 73-114 and 418-433; `StpSetup.compute` lines 9-13; DXC wiki Wave Intrinsics)
- Sources: https://github.com/microsoft/DirectXShaderCompiler/wiki/Wave-Intrinsics , https://docs.unity3d.com/6000.7/Documentation/Manual/SL-ShaderCompileTargets.html
- Overlaps: none found; ALG covers wave algorithms.

### HLC-F06: cbuffer packing: 16-byte rows, arrays padded to 16 bytes per element
- Topics: memory-layout, correctness
- Claim: HLSL packs cbuffer members with 4-byte alignment but never lets a member straddle a 16-byte row; each struct starts a new row and its size rounds up to 16 bytes; every array element starts a new row, so `float2 a[32]` takes 32 rows (512 bytes), not 16. Tight packing is possible by declaring `float4 p[16]` and reading through a cast, at the cost of address math.
- Mechanism: legacy constant-buffer addressing is in float4 registers.
- Conditions: always applies to `cbuffer`/`CBUFFER_START` blocks and `$Globals` on D3D; Vulkan via DXC uses relaxed std140 (F07); what HLSLcc emits for Vulkan/GL uniform blocks is unverified.
- Applies to: all; D3D11/12, and the cbuffer layout Unity mirrors on other APIs; all stages
- Unity 6.7: available as is; SRP Core `Common.hlsl` header comment: always use `float4` arrays in cbuffers to avoid packing issues between compute and pixel shaders, and avoid `SetGlobalFloatArray`/`SetComputeFloatParams`.
- Implementation: order members float4, then float3+float, then float2+float2; pack scalar arrays as `float4 arr[N/4]`.
- Correctness: a C# `SetFloats`/`SetComputeFloatParams` array of scalars does not match an HLSL `float[]` (each element padded to 16 bytes).
- Verify: shader Inspector "Compile and show code" lists cbuffer offsets; RenderDoc shows the buffer contents.
- Evidence: E1 (Microsoft Learn packing rules with examples; Core RP 17.7.0 `Common.hlsl` lines 60-64)
- Sources: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-packing-rules
- Overlaps: knowledge/authoring/shaders-urp-hlsl.md (UnityPerMaterial CBUFFER) agrees; packing rules not covered.

### HLC-F07: Structured buffer layout differs between D3D and Vulkan defaults; plain 4-byte members are portable
- Topics: memory-layout, platform, correctness
- Claim: DXC SPIR-V uses vector-relaxed std140 for uniform buffers and vector-relaxed std430 for storage buffers by default; `-fvk-use-dx-layout` (needs `VK_EXT_scalar_block_layout`) gives D3D offsets, `-fvk-use-scalar-layout` natural alignment, `-fvk-use-gl-layout` strict GL. The documented example shows identical offsets for leading scalars and `float3` but different ones once matrices and arrays appear (a `float2x3` after `float3`+struct sits at 32 in Vulkan std430 and 28 in D3D storage-buffer layout; a following `int[3]` at 96 versus 76). StructuredBuffer of `{float a; float3 b;}` has a 16-byte stride in both. ByteAddressBuffer is an array of 32-bit uints in SPIR-V.
- Mechanism: std430 aligns vectors and matrix columns more strictly than D3D's 4-byte structured-buffer packing.
- Conditions: matters for any StructuredBuffer whose struct contains matrices, arrays, or float3 followed by a vector.
- Applies to: Vulkan via DXC; D3D11/12 reference layout; all stages
- Unity 6.7: unverified which `-fvk-*` layout flag Unity passes for DXC-on-Vulkan; the default HLSLcc path translates DXBC (D3D offsets) to GLSL and is unverified for std430 conversion.
- Implementation: keep StructuredBuffer structs to scalars, float2 and float4 (or float3 + float), stride a multiple of 16 bytes; no matrices or arrays inside; mirror with `[StructLayout(LayoutKind.Sequential)]` in C#.
- Correctness: a mismatch silently reads wrong data on one API only.
- Verify: write a known pattern from C#, read back on D3D12 and Vulkan.
- Evidence: E1 (DXC SPIR-V.rst "Memory layout rules" table)
- Sources: https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/SPIR-V.rst
- Overlaps: none found.

### HLC-F08: FXC and DXC give different numeric results for some intrinsics
- Topics: correctness, compilation-variants, arithmetic
- Claim: Unity 6.7 manual: DXC returns pi/2 for `atan2(0,0)` where FXC returns NaN; DXC rounds `round(0.5)` to 0.0 while FXC gives 1.0 for constants and 0.0 otherwise. DXC wiki: DXC always lowers `pow` to the log-multiply-exp form, while FXC can expand small constant exponents into multiplies, so edge inputs differ: the wiki's example is `pow(x, 3)` at runtime `x = 0`, NaN on DXC and 0 on FXC, and negative bases give NaN through the log (`-HV 2016` restores FXC behaviour); DXC errors on out-of-bounds constant array indexing and on `[unroll]` loops whose trip count is unknown or too large, where FXC warns and keeps the loop. DXC rejects writes to cbuffer values (copy to a local first), `COLOR`/`VFACE` semantics, implicit vector truncation, `Texture2DMS` without sample count, and resources as function parameters.
- Mechanism: different front ends and lowering; FXC is frozen.
- Conditions: any shader built for both D3D11 (FXC) and D3D12-DXC, or using DXC keywords.
- Applies to: D3D11/12; DXC on Vulkan/Metal; all stages
- Unity 6.7: available as is (manual lists the required source changes)
- Implementation: avoid `pow` with negative bases and `atan2(0,0)`; use `round` only away from .5 ties or write `floor(x + 0.5)`.
- Correctness: visual differences between D3D11 and D3D12 builds can be compiler-, not driver-caused.
- Verify: compile both and diff outputs on test images.
- Evidence: E1 (6.7 manual shader-dxc-compiler; DXC wiki Porting shaders from FXC to DXC)
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reducing/shader-dxc-compiler , https://github.com/microsoft/DirectXShaderCompiler/wiki/Porting-shaders-from-FXC-to-DXC
- Overlaps: shader-build-settings.md says DXC compiles faster and smaller; agrees, adds nothing on semantics.

### HLC-F09: Guarded out-of-bounds buffer reads can be flattened; Unity's `UNITY_OUT_OF_BOUNDS_BRANCH`
- Topics: correctness, control-flow, unity-compat, platform
- Claim: Core RP 17.7.0 API headers for Vulkan, Metal, GLCore, GLES3, WebGPU and Switch define `UNITY_OUT_OF_BOUNDS_BRANCH` as `[branch]` with the note that Unity may flatten a bounds-checked buffer access so the out-of-bounds read happens anyway, which HLSL tolerates but MSL treats as undefined behaviour (issue UUM-126860). The D3D11 header does not define it here (Common.hlsl or other headers may). Unity's own Surface Cache and RadeonRays compute code use it.
- Mechanism: if-conversion turns `if (i < n) v = buf[i];` into an unconditional load plus select; D3D returns 0 for OOB reads on typed/structured views, Metal and Vulkan without robustness do not guarantee that.
- Conditions: any guarded read past the end of a buffer on Metal/Vulkan/GL/WebGPU.
- Applies to: Metal (UB), Vulkan without robust buffer access, GL; all stages
- Unity 6.7: available as is (`UNITY_OUT_OF_BOUNDS_BRANCH` from Core RP API headers)
- Implementation: `UNITY_OUT_OF_BOUNDS_BRANCH if (i < count) { v = _Buf[i]; }`, or clamp the index so the load is always in range.
- Correctness: mandatory for correctness on Metal when a guard protects an out-of-range index.
- Verify: Metal shader validation / Xcode GPU frame capture with validation; Vulkan robustness off.
- Evidence: E1 (Core RP 17.7.0 `API/Vulkan.hlsl` lines 30-36, `API/Metal.hlsl`, `API/GLES3.hlsl` lines 34-40)
- Sources: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/API/`
- Overlaps: none found.

### HLC-F10: Non-D3D Unity targets do not guarantee IEEE Inf/NaN arithmetic; `disable_fastmath` is Metal-only
- Topics: correctness, arithmetic, platform
- Claim: STP (Core RP 17.7.0) sets `STP_BUG_SAT_INF` on Vulkan, Metal, Switch, PlayStation and WebGPU with the comment that these platforms have no guaranteed Inf/NaN arithmetic (fast-math by default), and replaces `saturate(x * INF)` sign tricks with compares. The 6.7 pragma reference: `#pragma disable_fastmath` enables precise IEEE 754 NaN handling and currently only affects Metal. HLSL proposal 0009 (Under Review) states HLSL's default math mode is fast and describes `precise` as hard to implement and bug-prone.
- Mechanism: fast-math lets compilers assume no NaN/Inf and reassociate; `x * Inf` tricks and `isnan` tests can be folded away.
- Conditions: any code that depends on Inf/NaN propagation, `isnan`/`isinf`, or signed-zero.
- Applies to: all; most strongly Metal, Vulkan, consoles; all stages
- Unity 6.7: `#pragma disable_fastmath` (Metal only); `precise` keyword (HLSL) unverified per backend
- Implementation: sanitize inputs (`max(x, 0)`, `x != x` tests are not reliable under fast-math); write explicit compares instead of Inf arithmetic.
- Correctness: NaN from `normalize(0)`, `0/0` or `sqrt(-eps)` can spread to whole frames via TAA history; clamp before it enters.
- Verify: test on Metal and Vulkan with NaN injection; look for `isnan` removal in disassembly.
- Evidence: E1 (Core RP 17.7.0 `StpCommon.hlsl` lines 44-47 and `Stp.hlsl` lines 53-56; 6.7 SL-PragmaDirectives; hlsl-specs 0009)
- Sources: https://docs.unity3d.com/6000.7/Documentation/Manual/SL-PragmaDirectives.html , https://microsoft.github.io/hlsl-specs/proposals/0009-math-modes/
- Overlaps: none found; NUM covers special values.

### HLC-F11: DXC-to-SPIR-V optimization is one spirv-opt `-O` recipe at every level above zero
- Topics: compilation-variants
- Claim: DXC's SPIR-V back end delegates legalization, optimization and validation to SPIRV-Tools; all optimization levels above zero run the same `spirv-opt -O` recipe (constant propagation, dead-branch and aggressive dead-code elimination, local store elimination, SSA rewrite, scalar replacement, redundancy elimination, if-conversion, loop unroll of attributed loops, vector DCE and more); `-Oconfig=` runs a custom pass list. Legalization exists because HLSL allows local copies of resources that must resolve to unique globals.
- Mechanism: classic scalar optimizations are done before the driver sees the code; the driver compiler then repeats its own.
- Conditions: hand-applying CSE, constant folding or dead-code removal in source gives no gain on DXC/SPIR-V paths; readability first.
- Applies to: Vulkan via DXC; D3D12 DXC uses LLVM passes (not detailed here)
- Unity 6.7: Shader Build Settings Optimization Level (Default, Disabled, Low, Medium, High); unverified how each maps to FXC `/O0-/O3` and DXC flags
- Implementation: none; write clear code and let the compiler fold.
- Correctness: legalization fails (compile error) when a resource alias cannot be resolved statically.
- Verify: compare instruction counts with and without the manual change.
- Evidence: E1 (DXC SPIR-V.rst "Legalization, optimization, validation")
- Sources: https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/SPIR-V.rst
- Overlaps: shader-build-settings.md (Optimization Level bullet) agrees.

### HLC-F12: Barrier and loop attributes as DXC lowers them to SPIR-V
- Topics: compute, control-flow, correctness
- Claim: DXC maps `GroupMemoryBarrier` to a Workgroup-scope memory barrier on workgroup memory, `DeviceMemoryBarrier` to Device scope on image and uniform (buffer) memory, `AllMemoryBarrier` to Device scope on all three, all AcquireRelease; the `WithGroupSync` variants add a Workgroup execution barrier. `[unroll(x)]` becomes the SPIR-V `Unroll` hint, `[loop]` and `[fastopt]` become `DontUnroll`, `[allow_uav_condition]` is unimplemented; a `switch` with `[flatten]`, `[branch]` or `[call]` becomes an if-chain. Modulo `%` lowers to `OpSRem`/`OpFRem` (sign of the dividend); HLSL defines `%` only when both operands have the same sign.
- Mechanism: SPIR-V loop controls are hints the driver may ignore; only the HLSL-level `[unroll]` that DXC itself performs is binding.
- Conditions: `GroupMemoryBarrierWithGroupSync` orders groupshared only; buffer writes read by other threads in the group need `DeviceMemoryBarrierWithGroupSync` or `AllMemoryBarrierWithGroupSync`.
- Applies to: Vulkan via DXC; same HLSL semantics on D3D; compute
- Unity 6.7: available as is (HLSL intrinsics); on the default HLSLcc path the GLSL translation is unverified
- Implementation: use the narrowest barrier that covers the memory you share; `%` only on non-negative ints (or use `uint`).
- Correctness: negative `%` operands are undefined in HLSL and differ between back ends.
- Verify: SPIR-V disassembly (`spirv-dis`) of the DXC output.
- Evidence: E1 (DXC SPIR-V.rst "Synchronization intrinsics", "Loops", "Switch statement", "Arithmetic operators")
- Sources: https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/SPIR-V.rst
- Overlaps: none found.

### HLC-F13: D3D floating-point contract: FP32 denormals flush, rcp/rsq/exp/log are 2^-21 relative, sincos is 0.0008 absolute
- Topics: arithmetic, precision, correctness
- Claim: D3D11.3 functional spec (base for SM5 and the D3D12 FP32 rules): FP32 math flushes denormals to sign-preserved zero on input and output (moves, conditional moves and `ld` keep them; `x*1.0` flushes); add, sub, mul are 0.5 ULP; divide may be `x * rcp(y)`; `sqrt` 1 ULP; the `rcp` and `rsq` instructions allow 2^-21 maximum relative error (lax by design); `exp` 2^-21 relative; `log` 2^-21 absolute on [0.5, 2] and relative elsewhere; `sincos` 0.0008 maximum absolute error, only on [-100 pi, 100 pi]; `mad`/`dp` may be fused or not but must be at least as accurate as the worst unfused order; `min(x, NaN)` and `max(x, NaN)` return x; comparisons with NaN are false except `!=`. FP16 (D3D11.1 min precision / SM6.2): denormals preserved. DXIL (DXIL 1.2+) carries a per-function `fp32-denorm-mode` of `any`, `preserve` or `ftz`, and marks every float op 'fast' unless precise (DXC `docs/DXIL.rst`).
- Mechanism: hardware transcendental units are approximate; the spec sets the floor every vendor meets.
- Conditions: `sin(_Time.y * k)` and similar large arguments leave the specified range after long sessions; wrap the argument (`frac` of the phase) first. `rcp` is not a correctly rounded divide.
- Applies to: all D3D GPUs; other APIs have their own (often looser) bounds; all stages
- Unity 6.7: available as is (HLSL intrinsics); bounds on Vulkan/Metal/GL are not given by this spec
- Implementation: `sin(frac(t * f) * 6.2831853)` instead of `sin(t * 6.2831853 * f)` for long-running time.
- Correctness: do not rely on denormals in FP32 or on `max(x, 0)` to remove NaN on non-D3D targets (F10).
- Verify: plot `sin` of large arguments in a test shader; compare against CPU.
- Evidence: E1 (D3D11.3 functional spec §3.1 floating point rules, §22.10.6, 22.10.8, 22.10.18-20; DXC `docs/DXIL.rst` DXIL 1.2 changes and function attributes)
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: NUM domain (approximations); knowledge/authoring/shaders-raymarch-noise.md has no `sin`-based hash, so no conflict; no existing topic covers transcendental error bounds.

### HLC-F14: Integer division: SM5 has only unsigned divide; divide by zero is defined on D3D, `%` sign rules are not
- Topics: arithmetic, correctness
- Claim: the SM5 integer instruction set has `udiv` (quotient and remainder at once, divide by zero gives 0xFFFFFFFF for both) and no signed divide, so signed `int` `/` and `%` compile to extra sign handling around `udiv`. HLSL defines `%` only when both operands have the same sign; DXC lowers it to remainder (sign of the dividend) (F12).
- Mechanism: GPUs generally lack a single-cycle integer divider; division is a multi-instruction sequence (vendor detail: DSK).
- Conditions: hot loops that index with `i / w` and `i % w` for non-constant `w`; constant power-of-two divisors on `uint` become shifts and masks (standard strength reduction; on `int` the compiler must correct for negative values).
- Applies to: all; D3D bytecode stated, other back ends similar in principle; all stages
- Unity 6.7: available as is
- Implementation: use `uint` for indices; pass `1.0/w` or precomputed divisors from C#; for power-of-two sizes use `i >> s` and `i & (w - 1)`.
- Correctness: divide by zero gives 0xFFFFFFFF on D3D, but Mesa NIR defines `udiv`/`idiv` by zero as 0 plus a poison flag; never rely on either.
- Verify: count instructions in DXBC/DXIL with `int` versus `uint`.
- Evidence: E1 (D3D11.3 functional spec §22.12 integer instruction list, §22.12.9 udiv; Mesa NIR ALU docs idiv/udiv/imod); E0 for the exact expansion size
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: none found.

### HLC-F15: `precise` stops fusion, reordering and IEEE-unsafe folds only for the expressions feeding the marked variable
- Topics: arithmetic, correctness
- Claim: Microsoft: `precise` keeps operations separate (no mul+add into mad), keeps the written order, and respects NaN/Inf rules, but only for the computations that produce the value assigned to the precise variable, not for later uses; mark shader outputs (e.g. `out precise float4 pos : SV_Position`) for invariance, such as matching depth across passes or watertight tessellation seams. DXIL: all float ops are 'fast' by default; precise ops lose the fast flags and carry `dx.precise` metadata that forbids IEEE-unsafe driver optimizations; `/Gis` makes everything precise; precise may not touch min-precision values (validator rule `INSTR.MINPRECISIONNOTPRECISE`). HLSL proposal 0009 calls `precise` bug-prone and proposes replacing it with math-mode attributes (Under Review).
- Mechanism: fast-math is the default; contraction to mad/fma changes rounding, so two shaders computing the same position can produce different depth.
- Conditions: needed for multi-pass depth equality (depth prepass versus forward pass with different code paths) and for seams; costs a few instructions; pointless elsewhere.
- Applies to: all; D3D documented; SPIR-V maps to NoContraction (unverified in docs read); vertex and tessellation outputs
- Unity 6.7: unverified whether HLSLcc preserves `precise` into GLSL `precise`/`invariant` and MSL; Unity normally relies on identical code paths (same `TransformObjectToHClip`) for depth equality
- Implementation: share one position function across passes; add `precise` on the position output where passes differ.
- Correctness: z-fighting between a depth prepass and the colour pass is the typical symptom.
- Verify: depth-equal test with ZTest Equal; RenderDoc pixel history.
- Evidence: E1 (Microsoft Learn Variable syntax, precise row; DXC `docs/DXIL.rst` "Precise qualifier" and validation rules; hlsl-specs 0009)
- Sources: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-variable-syntax , https://microsoft.github.io/hlsl-specs/proposals/0009-math-modes/
- Overlaps: none found.

### HLC-F16: `[branch]`, `[flatten]`, `[unroll]`, `[loop]` are compiler requests; the driver has the last word
- Topics: control-flow, compilation-variants
- Claim: `[branch]` asks to evaluate one side only and may fail to compile when a side uses a gradient operation (implicit-LOD sampling); `[flatten]` evaluates both sides and selects, and may fail with side effects. Without attributes the compiler first tries a rolled loop and unrolls if that fails or helps; `[unroll(n)]` unrolls, `[loop]` keeps a real loop, `[fastopt]` skips loop simulation for compile time. DXC errors on `[unroll]` when the trip count is unknown or too large (FXC warns). In SPIR-V the attributes become loop-control hints (`Unroll`, `DontUnroll`) that the driver may ignore. Unity's `UNITY_BRANCH`, `UNITY_FLATTEN`, `UNITY_UNROLL`, `UNITY_UNROLLX(n)`, `UNITY_LOOP` map 1:1 to these on every Core RP API header.
- Mechanism: FXC/DXC decide the bytecode shape; the vendor compiler re-optimizes the bytecode and can re-flatten or re-loop.
- Conditions: `[branch]` pays off when one side is long and the condition is coherent across a wave; `[flatten]` when both sides are short or the condition is divergent; `[unroll]` on short constant loops, not on long ones (code size, register pressure).
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (`UNITY_BRANCH` etc. in Core RP `API/*.hlsl`; plain attributes also work)
- Implementation: `UNITY_BRANCH if (ndotl > 0) { ...costly lighting... }`; `UNITY_UNROLL for (int i = 0; i < 4; i++)`.
- Correctness: an implicit-LOD sample inside a `[branch]` with divergent condition has undefined derivatives (F17); use `SampleLevel`/`SampleGrad` or move the sample out.
- Verify: check the vendor disassembly (RGA, Mali Offline Compiler, Xcode) not only DXBC.
- Evidence: E1 (Microsoft Learn if and for statement pages; DXC wiki porting page; DXC SPIR-V.rst "Loops"; Core RP 17.7.0 `API/D3D11.hlsl` lines 32-36)
- Sources: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-if , https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-for
- Overlaps: knowledge/rendering-engine/shader-build-settings.md (dynamic_branch: GPU may execute both sides) agrees.

### HLC-F17: Wave ops and derivatives under divergence and helper lanes
- Topics: wave-ops, correctness, control-flow
- Claim: wave results cover only active lanes; broadcast or shuffle results for inactive or helper lanes are undefined; `WaveReadLaneAt` on an inactive lane is undefined; `WaveIsFirstLane` is false on helper lanes; most wave ops and all UAV writes are disabled on helper lanes, while quad ops read helper lanes in a defined way and assume the whole quad is active and control flow is uniform across the quad. In compute, SM6.0-6.5 quad layout is implementation-defined; SM6.6 defines it from the group shape. SM6.7 adds `[WaveOpsIncludeHelperLanes]`, which DXC maps to SPIR-V maximal reconvergence and quad control.
- Mechanism: derivatives are computed by quad differencing; a quad with a lane missing has no valid neighbour.
- Conditions: any wave op inside non-uniform `if`/loop; any implicit-LOD sample, `ddx`/`ddy` or `fwidth` after a `discard` or in divergent flow.
- Applies to: all; D3D12 SM6.x, Vulkan subgroups, Metal SIMD-groups; pixel and compute
- Unity 6.7: wave ops via DXC keywords only (F05); derivative rules apply on every API
- Implementation: compute derivatives or sample before the branch; use `SampleLevel` inside divergent loops (raymarching); do wave reductions in uniform flow.
- Correctness: mandatory: undefined results otherwise, often only on some vendors.
- Verify: test on two vendors; D3D12 debug layer / GPU-based validation.
- Evidence: E1 (DXC wiki Wave Intrinsics; Microsoft Learn SM6.0 page; DXC SPIR-V.rst "Helper Lane Support")
- Sources: https://github.com/microsoft/DirectXShaderCompiler/wiki/Wave-Intrinsics , https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/hlsl-shader-model-6-0-features-for-direct3d-12
- Overlaps: knowledge/authoring/shaders-raymarch-noise.md samples a 3D texture with implicit-LOD `SAMPLE_TEXTURE3D` inside a material-uniform loop: valid as written; it would need `SAMPLE_TEXTURE3D_LOD` if a per-pixel early exit were added. No contradiction.

### HLC-F18: D3D memory model: weak ordering, `globallycoherent` for cross-group loads, groupshared atomics are not atomic against plain stores
- Topics: compute, correctness
- Claim: D3D11.3 spec §7.14: the shader memory model is weak; atomics are serialized in undefined order and imply no fence; atomicity is per 32 bits. On groupshared memory, atomics are atomic against other atomics and loads but not against plain stores to the same address without a barrier between them (undefined result). A compute thread that loads data written by another thread group (non-atomically) must use a UAV declared `globallycoherent` plus barriers, otherwise results are undefined; atomics are always globally coherent. Microsoft discourages omitting group barriers on the assumption that a group fits in one wave (non-portable, small gain). HLSL proposal 0050 (formal memory and execution model) is still Under Consideration.
- Mechanism: per-group L1 caches are not snooped; `globallycoherent` makes loads bypass them.
- Conditions: needed for single-pass reductions/scans with cross-group handoff (decoupled look-back) and persistent-thread designs; unnecessary for atomics-only histograms. `globallycoherent` costs cache hits, so use it only on the UAV that needs it.
- Applies to: all; D3D documented; Vulkan equivalent is `Coherent`/memory-model semantics; compute and pixel
- Unity 6.7: `globallycoherent` HLSL keyword; unverified through HLSLcc on Vulkan/Metal/GL
- Implementation: `globallycoherent RWStructuredBuffer<uint> _Flags;` plus `DeviceMemoryBarrier()` between data write and flag write.
- Correctness: cross-group spin-waits can deadlock: no forward-progress guarantee across groups (ALG).
- Verify: stress test with many groups; compare with a two-pass version.
- Evidence: E1 (D3D11.3 functional spec §7.14.2-7.14.4; Microsoft Learn Variable syntax, groupshared note; hlsl-specs proposals index)
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm , https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-variable-syntax
- Overlaps: none found; ALG covers scans.

### HLC-F19: Out-of-bounds and uninitialized access: what D3D defines and what it does not
- Topics: correctness, memory-layout
- Claim: D3D11.3 spec: out-of-bounds reads from buffer SRVs/UAVs return 0 per 32-bit component; out-of-bounds UAV writes by element index are dropped, but an out-of-bounds byte offset inside a struct makes the whole UAV undefined; out-of-bounds groupshared reads are undefined and out-of-bounds groupshared writes make all shared memory undefined; out-of-bounds constant-buffer reads return 0; reads of unwritten temporaries are undefined; out-of-bounds indexing of local (indexable temp) arrays is undefined. Metal and Vulkan without robust buffer access give no such guarantees (F09).
- Mechanism: D3D views carry bounds; groupshared and registers do not.
- Conditions: tail threads of a dispatch whose size is not a multiple of the group size; neighbour reads at tile edges in groupshared.
- Applies to: all; D3D defined, other APIs undefined; all stages
- Unity 6.7: available as is; `ZERO_INITIALIZE` macro in Core RP API headers for structs
- Implementation: `if (id.x >= _Count) return;` early, before any groupshared write that others rely on (keep barriers uniform, see ALG); clamp groupshared indices.
- Correctness: mandatory on non-D3D targets; relying on D3D zero reads is a portability bug.
- Verify: D3D12 GPU-based validation; Metal shader validation; odd dispatch sizes in tests.
- Evidence: E1 (D3D11.3 functional spec §7.3, §7.5 constant buffers, §11 device memory writes, §22.4.10-11 ld_raw/store_raw)
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: none found.

### HLC-F20: Dynamically indexed local arrays become indexable temporaries
- Topics: memory-layout, arithmetic
- Claim: in DXBC, local arrays indexed with a runtime value are declared as indexable temporary arrays (`x#[n]`), separate from plain registers (`r#`), within a 4096-element budget; constant indices let the compiler keep elements in ordinary registers.
- Mechanism: GPUs cannot index the register file freely on every architecture; LLVM AMDGPU documents private memory as hardware scratch (per-wave memory, interleaved per lane), with allocas promoted into VGPRs only when the backend can; other vendors: DSK/MOB.
- Conditions: loops over small local arrays (kernels, light lists, sorting networks) with a non-unrolled index.
- Applies to: all; DXBC stated, DXIL/SPIR-V similar via private arrays; all stages
- Unity 6.7: available as is
- Implementation: unroll the loop so indices become constants (`UNITY_UNROLL`), or switch to `static const` tables in constant memory, or groupshared in compute.
- Correctness: out-of-bounds index into such an array is undefined (F19).
- Verify: look for `dcl_indexableTemp` in DXBC (Compile and show code) or scratch usage in RGA.
- Evidence: E1 (D3D11.3 functional spec §7.3 Temporary Storage; LLVM AMDGPUUsage, private address space and VGPR address space); E0 for the cost on non-AMD GPUs
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm , https://llvm.org/docs/AMDGPUUsage.html
- Overlaps: none found.

### HLC-F21: `mad` is the float multiply-add (fused or not); `fma` is double-only
- Topics: arithmetic, precision
- Claim: DXIL `FMad` computes `a*b+c` and is not fused for precise operations; DXIL `Fma` (HLSL `fma`) is defined only for double precision. The D3D spec lets `mad` be fused or unfused as long as it is at least as accurate as the worst unfused order. Compilers already contract `a*b+c` into mad under the default fast mode, so writing `mad()` by hand rarely changes code; it matters under `precise`, where Microsoft says to call `mad` explicitly to get the fused form.
- Mechanism: one mad/FMA instruction replaces two ALU ops; rounding differs between fused and unfused.
- Conditions: writing `x * a + b` in that shape (instead of `(x + b/a) * a`) lets the compiler fuse; manual `mad` is useful mainly inside precise code. `fma` on float forces double math: expensive or unsupported on many GPUs.
- Applies to: all; D3D/DXIL documented; all stages
- Unity 6.7: available as is (`mad`); the 6.7 `#pragma require` list has no double-precision value, so `fma` (double-only) support per platform is unverified; avoid it
- Implementation: arrange constants so expressions are `value * scale + bias` (e.g. pass `scale` and `bias` instead of `min` and `range`).
- Correctness: fused versus unfused rounding can break bit-exact comparisons across passes (F15).
- Verify: count `mad`/`fma` in DXBC or vendor ISA.
- Evidence: E1 (DXC `docs/DXIL.rst` FMad and Fma; D3D11.3 functional spec §3.1.3.2; Microsoft Learn Variable syntax precise row)
- Sources: https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/DXIL.rst , https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: NUM (approximations, Horner form).

### HLC-F22: What the HLSLcc path keeps and drops (public HLSLcc source)
- Topics: unity-compat, compilation-variants, correctness, precision
- Claim: the public Unity HLSLcc (MIT, last commit 2020-09-23) translates DXBC to GLSL/GLSL ES/Vulkan GLSL and MSL. In that snapshot: min-precision operands become `mediump` (or `lowp` for 2.8 fixed where allowed) in GLSL; `precise` becomes GLSL `precise` where the target supports it but is a TODO (dropped) in the Metal writer; `globallycoherent` UAVs become GLSL `coherent`; a group-sync barrier becomes `barrier()` plus `memoryBarrierShared()`/`memoryBarrier()` in GLSL and `threadgroup_barrier(mem_flags)` in MSL; fence-only barriers (`GroupMemoryBarrier`, `DeviceMemoryBarrier`, `AllMemoryBarrier` without sync) become GLSL memory barriers but `simdgroup_barrier` (falling back to `threadgroup_barrier`) in MSL.
- Mechanism: DXBC carries less intent than HLSL (no loop attributes beyond what FXC already applied, no 16-bit types), and each target language lacks some DXBC notions.
- Conditions: code that relies on `precise` for invariance, or on fence-only barriers for cross-SIMD-group ordering, may behave differently on Metal.
- Applies to: GL Core, GLES 3.x, Vulkan (default path), Metal; all stages
- Unity 6.7: unverified: Unity ships its own newer HLSLcc build; treat the public snapshot as indicative only.
- Implementation: prefer `GroupMemoryBarrierWithGroupSync` (full sync) for groupshared hand-offs; do not depend on `precise` on Metal; inspect generated code with Compile and show code (`#pragma hlslcc_bytecode_disassembly` embeds the DXBC listing).
- Correctness: when Metal output differs from D3D, compare the generated MSL for missing qualifiers.
- Verify: shader Inspector, Compile and show code for Metal/Vulkan/GLES; Xcode frame capture.
- Evidence: E1 (HLSLcc source commit 3ea1fcd6, `toGLSLDeclaration.cpp` 661-680 and 1066, `toGLSLInstruction.cpp` 3912-3937, `toMetalInstruction.cpp` 36-39 and 3088-3115)
- Sources: https://github.com/Unity-Technologies/HLSLcc
- Overlaps: none found.

### HLC-F23: Driver compilers re-run the classic optimizations; source tweaks for them are wasted
- Topics: compilation-variants, arithmetic, control-flow
- Claim: Mesa NIR (shared by RADV, ANV, Turnip, Panfrost and other Mesa drivers) includes constant folding, algebraic simplification, CSE, DCE, dead control-flow removal, global code motion, loop-invariant code motion, reassociation, integer division by constants, load/store vectorization, if-conversion of small ALU-only branches into selects (not for texturing), hoisting of draw-uniform work into a preamble, mediump lowering, divergence analysis, and subgroup coalescing of uniform-address atomics. DXC (LLVM) and spirv-opt run their own scalar optimizations first (F11).
- Mechanism: bytecode is re-optimized by the vendor JIT with knowledge of the hardware; source-level CSE, folding and invariant hoisting are found automatically.
- Conditions: manual work still pays where the compiler lacks facts: value ranges and precision choices, data layout and packing, moving work to vertex/CPU/compute, divergence and memory-access patterns, texture dependency chains, loop trip counts it cannot prove, and live ranges that it must keep (results needed after a loop). Measure; do not assume either way.
- Applies to: Mesa Vulkan/GL drivers (documented); proprietary drivers do similar but undocumented work; all stages
- Unity 6.7: applies to every backend Unity uses; no Unity setting
- Implementation: write readable code; spend effort on algorithmic and data changes.
- Correctness: if-conversion makes both sides execute, so guarded out-of-range reads become real (F09).
- Verify: vendor offline compilers (RGA, Mali Offline Compiler, Xcode) before and after a source change.
- Evidence: E1 (Mesa `src/compiler/nir/meson.build` pass list, `nir_opt_peephole_select.c`, `nir_opt_preamble.c`, `nir_opt_uniform_atomics.c` header comments, commit dda9bd99)
- Sources: https://gitlab.freedesktop.org/mesa/mesa/-/tree/main/src/compiler/nir
- Overlaps: knowledge/rendering-engine/shader-build-settings.md (Optimization Level) is consistent.

### HLC-F24: Loop unrolling is decided twice: by FXC/DXC, then by a driver heuristic
- Topics: control-flow, compilation-variants
- Claim: Mesa NIR unrolls a loop when the SPIR-V/NIR loop control says Unroll, never when it says DontUnroll, and otherwise only if the trip count is known (or guessed) and both trip count and body cost stay under per-driver limits (cost limit = max iterations times 26), with more aggressive limits when unrolling removes all control flow or lets loads be pipelined. FXC applies `[unroll]` itself before the bytecode exists, so on the HLSLcc paths the driver sees either an already-unrolled body or a plain loop without a hint.
- Mechanism: unrolling trades code size and registers for fewer branches and more independent loads.
- Conditions: short constant-trip loops (up to a few tens of cheap iterations) are unrolled by drivers anyway; forcing unroll of long or texture-heavy loops can raise register pressure and lower occupancy.
- Applies to: Mesa drivers documented; others similar; all stages
- Unity 6.7: `UNITY_UNROLL`/`UNITY_LOOP`; the hint survives only on DXC-to-SPIR-V and DXIL paths
- Implementation: leave short constant loops unattributed or `UNITY_UNROLL`; mark long or data-dependent loops `UNITY_LOOP`.
- Correctness: none beyond DXC's `[unroll]` compile error on unknown trip counts (F08).
- Verify: vendor offline compiler register and instruction counts.
- Evidence: E1 (Mesa `nir_opt_loop_unroll.c` lines 29-36 and 898-930, commit dda9bd99; Microsoft Learn for statement); E0 for the HLSLcc hint loss (inferred from FXC consuming the attribute and GLSL lacking loop hints)
- Sources: https://gitlab.freedesktop.org/mesa/mesa/-/blob/main/src/compiler/nir/nir_opt_loop_unroll.c , https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-for
- Overlaps: none found.

### HLC-F25: One atomic per wave: sometimes the driver does it for you
- Topics: wave-ops, compute, algorithms
- Claim: Mesa's `nir_opt_uniform_atomics` rewrites atomics whose address is uniform across a subgroup into one atomic by an elected lane, with the per-lane results rebuilt by an exclusive scan. The same pattern written by hand (`WaveActiveSum` + `WaveIsFirstLane` + `WaveReadLaneFirst` + `WavePrefixSum`) is the documented DXC wave-intrinsics use case.
- Mechanism: atomic contention on one address serializes lanes; reducing first cuts the atomic count by the wave width.
- Conditions: helps append counters and histogram bins hit by many lanes; useless when addresses differ per lane. In Unity the manual version needs the DXC wave keywords (F05); on the FXC path, pre-reduce in groupshared instead.
- Applies to: Mesa drivers (automatic); D3D12/Vulkan/Metal with wave ops (manual); compute and pixel
- Unity 6.7: manual form via `UNITY_DEVICE_SUPPORTS_WAVE_ANY`; groupshared pre-reduction works everywhere
- Implementation: groupshared counter per group, one global `InterlockedAdd` per group after a barrier.
- Correctness: order of appended elements becomes nondeterministic either way.
- Verify: compare dispatch time with and without pre-reduction on the target GPU.
- Evidence: E1 (Mesa `nir_opt_uniform_atomics.c` header; DXC wiki Wave Intrinsics performance notes)
- Sources: https://gitlab.freedesktop.org/mesa/mesa/-/blob/main/src/compiler/nir/nir_opt_uniform_atomics.c , https://github.com/microsoft/DirectXShaderCompiler/wiki/Wave-Intrinsics
- Overlaps: ALG (atomics, compaction).

### HLC-F26: Vulkan buffer layouts: std140, std430, scalar and the float3 gap
- Topics: memory-layout, platform
- Claim: Vulkan Guide: uniform blocks use std140 (array elements rounded to 16 bytes); storage blocks use std430 (no 16-byte rounding: `float[8]` stride 4, `float2[4]` stride 8); scalar layout (core in Vulkan 1.2 behind `scalarBlockLayout`) aligns everything to its scalar. A `float3` occupies 16 bytes in std140/std430 unless relaxed block layout (core since Vulkan 1.1, no feature bit) lets a following scalar use the gap. std430 in uniform buffers needs `uniformBufferStandardLayout` (core 1.2).
- Mechanism: the alignment rules differ by block type; HLSL cbuffer packing (scalar into a float3's `.w`) corresponds to relaxed std140, HLSL structured buffers to D3D 4-byte packing.
- Conditions: any buffer shared between HLSL and C# that targets Vulkan, especially with float3, scalar arrays or matrices.
- Applies to: Vulkan; all stages
- Unity 6.7: Unity hides the binding layer; which layout reaches the driver on the default path is unverified (open question)
- Implementation: same safe subset as F07: float4-aligned members, scalar arrays packed into float4, no float3 followed by float2.
- Correctness: layout mismatch only breaks on Vulkan, often silently.
- Verify: RenderDoc buffer view on Vulkan versus D3D.
- Evidence: E1 (Vulkan Guide Shader Memory Layout)
- Sources: https://docs.vulkan.org/guide/latest/shader_memory_layout.html
- Overlaps: none found.

### HLC-F27: Vulkan subgroups are only guaranteed in compute and their size can vary per pipeline
- Topics: wave-ops, platform, compute
- Claim: Vulkan Guide: the spec guarantees subgroup operations only in compute (Roadmap 2022 adds fragment); vertex, tessellation and geometry are the stages most likely to lack them, especially on tile-based mobile GPUs. Subgroup size comes from the hardware and can change per shader (RDNA runs 32 or 64); `VK_EXT_subgroup_size_control` (core 1.3) adds varying, required and full-subgroup modes. Helper invocations may be inactive for non-quad subgroup ops unless quad control is used; `VK_KHR_shader_maximal_reconvergence` guarantees reconvergence after branches.
- Mechanism: different SIMD widths per vendor and per compile.
- Conditions: explains Unity's compute-only wave macros (F05); any graphics-stage wave code is non-portable.
- Applies to: Vulkan; compute guaranteed, fragment common
- Unity 6.7: wave keywords are documented for compute; required-size control is not exposed (unverified beyond `UNITY_DEVICE_SUPPORTS_WAVE_<n>` variant selection)
- Implementation: size groupshared and loops from `WaveGetLaneCount()` at runtime or from `UNITY_HW_WAVE_SIZE` only in sized variants.
- Correctness: never assume the reported device subgroup size equals the size a given shader runs with.
- Verify: write `WaveGetLaneCount()` to a buffer on each target GPU.
- Evidence: E1 (Vulkan Guide Subgroups)
- Sources: https://docs.vulkan.org/guide/latest/subgroups.html
- Overlaps: knowledge/platforms/web-graphics.md (WebGPU: no wave intrinsics) agrees.

### HLC-F28: Unity's compute cross-platform rules: initialize, bind everything, match RWTexture types
- Topics: correctness, compute, unity-compat, platform
- Claim: Unity 6.7 manual: out-of-bounds access that D3D11 tolerates (zero reads) can crash GPUs on other platforms; new buffers and textures have undefined contents, possibly NaN; every declared resource must be bound even if a branch skips it; Metal has no texture atomics and no `GetDimensions` on buffers (pass sizes as constants); GLES 3.1 guarantees only 4 compute buffers; on GL and Vulkan a readable `RWTexture<T>` gets its image format qualifier from `T`, which must match the bound texture's format (table: `float4` rgba32f, `half4` rgba16f, `unorm float4` rgba8, and so on).
- Mechanism: HLSLcc derives GLSL image formats from the HLSL element type; Metal lacks some D3D features.
- Conditions: every compute shader that ships beyond Windows.
- Applies to: Metal, GLES 3.1, Vulkan, GL; compute (and pixel UAVs)
- Unity 6.7: available as is (manual rules)
- Implementation: `RWTexture2D<unorm float4>` for an R8G8B8A8_UNorm target; clear buffers with `SetData` or a clear kernel; pass `_Count` instead of `GetDimensions`.
- Correctness: mandatory.
- Verify: run on Metal and Vulkan with validation layers.
- Evidence: E1 (6.7 manual Writing compute shaders for multiple platforms)
- Sources: https://docs.unity3d.com/6000.7/Documentation/Manual/class-ComputeShader-crossplatform.html
- Overlaps: knowledge/platforms/web-graphics.md (WebGPU limits) complements.

### HLC-F29: Matrix layout: Unity `Matrix4x4` is column-major, matching HLSL's default packing
- Topics: memory-layout, correctness
- Claim: HLSL packs matrices `column_major` by default (Microsoft); Unity's scripting reference says Unity matrices are column-major, indexed `row + column*4`. So a `Matrix4x4` uploaded to a cbuffer or structured buffer arrives as the same mathematical matrix, used with `mul(M, v)`. DXC's SPIR-V back end represents HLSL matrices transposed internally and maps `row_major`/`column_major` to the opposite SPIR-V decoration; it ignores (with a warning) `row_major`/`column_major` on stand-alone matrices outside structs; `-fspv-use-legacy-buffer-matrix-order` exists for raw-buffer matrix loads.
- Mechanism: default packing and Unity's memory order agree, so no transpose is needed.
- Conditions: adding `row_major` (or DXC `-Zpr`) flips the meaning of uploaded data; on SPIR-V the qualifier on a stand-alone global is dropped, so behaviour can differ between D3D and Vulkan.
- Applies to: all; D3D, Vulkan via DXC; all stages
- Unity 6.7: available as is
- Implementation: keep the default; put matrices in structs or cbuffers rather than annotating globals; store float3x4 as three float4 rows when packing tightly.
- Correctness: a transposed matrix looks like inverted rotation or broken translation.
- Verify: upload a matrix with a known translation and read `M._m03_m13_m23`.
- Evidence: E1 (Microsoft Learn Variable syntax note on column_major default; Unity 6.7 ScriptReference Matrix4x4; DXC SPIR-V.rst "Vectors and matrices", "Unsupported HLSL Features", options)
- Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Matrix4x4.html , https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-variable-syntax
- Overlaps: none found.

### HLC-F30: Pack data with `f32tof16`/`f16tof32` and bit casts: works on the FXC path, no native 16-bit needed
- Topics: memory-layout, precision, arithmetic
- Claim: SM5 bytecode has `f32tof16` and `f16tof32` conversion instructions, and `asuint`/`asfloat` are free reinterpretations, so two halves can be stored in one `uint` (or 11/11/10-bit colours) on every Unity target that runs SM4.5+/5.0 HLSL through FXC and HLSLcc. SRP Core `Packing.hlsl` uses this for packed RGB.
- Mechanism: storage and bandwidth halve while arithmetic stays FP32; the conversion costs a few ALU instructions.
- Conditions: helps bandwidth- or memory-bound buffers (particles, G-buffer-like data); not worth it for data read once and computed heavily.
- Applies to: all; all Unity APIs; all stages
- Unity 6.7: available as is (HLSL intrinsics; Core RP `Packing.hlsl` helpers)
- Implementation: `uint p = f32tof16(a) | (f32tof16(b) << 16); float a2 = f16tof32(p & 0xFFFF), b2 = f16tof32(p >> 16);`
- Correctness: FP16 range 65504 and about 3 decimal digits; NaN/Inf and denormals per F13.
- Verify: round-trip test values on CPU (`Mathf.FloatToHalf`) and GPU.
- Evidence: E1 (D3D11.3 functional spec §22.13.1-2; Core RP 17.7.0 `ShaderLibrary/Packing.hlsl` lines 274-284)
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: none found.

### HLC-F31: Core RP `Threading.hlsl`: portable wave operations with a groupshared fallback
- Topics: wave-ops, compute, unity-compat
- Claim: SRP Core 17.7.0 ships `ShaderLibrary/Threading.hlsl`, a `Threading::Wave` (and group) API that resolves to native SM6 wave intrinsics when `UNITY_HW_SUPPORTS_WAVE` is set (and, if `THREADING_WAVE_SIZE` is defined, when `UNITY_HW_WAVE_SIZE` matches it), and otherwise to a groupshared emulation; `THREADING_BLOCK_SIZE` (flattened group size) is required, `THREADING_FORCE_WAVE_EMULATION` forces the fallback for testing. Unity's Surface Cache and STP compute shaders use it. Separately, HDRP's scalarized light loop is gated on `PLATFORM_SUPPORTS_WAVE_INTRINSICS`, which the public PC/mobile API headers do not define (console headers do), so it is off on the default PC path.
- Mechanism: one source, two implementations chosen by the wave keywords (F05).
- Conditions: compute only; emulation costs groupshared space and barriers, so it is slower than native but correct everywhere.
- Applies to: all Unity compute targets
- Unity 6.7: available as is (include `Packages/com.unity.render-pipelines.core/ShaderLibrary/Threading.hlsl`; needs the Core RP package)
- Implementation: `#define THREADING_BLOCK_SIZE 64`, `#pragma multi_compile _ UNITY_DEVICE_SUPPORTS_WAVE_ANY`, include `Threading.hlsl`, then use `Threading::Wave` methods (`Sum`, `PrefixSum`, `ReadLaneFirst`, ballots).
- Correctness: define `THREADING_WAVE_SIZE` whenever the algorithm depends on a specific width; test with forced emulation.
- Verify: run the keyword-on and forced-emulation variants and compare outputs.
- Evidence: E1 (Core RP 17.7.0 `ShaderLibrary/Threading.hlsl` lines 3-46, `ThreadingSM6Impl.hlsl`; HDRP 17.7.0 `LightLoop.hlsl` line 8)
- Sources: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Threading.hlsl`
- Overlaps: none found; UGS may report the same file.

### HLC-F32: Unity silences FXC warnings for narrowing and implicit vector truncation
- Topics: correctness, unity-compat
- Claim: `HLSLSupport.cginc` (6000.7.1f1) disables FXC warnings 3205 (conversion to a smaller type), 3206 (implicit vector truncation), 3568 (unknown pragma) and 3571 (`pow` of a possibly negative base) whenever the HLSL compiler is used. DXC instead requires explicit truncation (manual: replace `float a = uv.xy` style code).
- Mechanism: legacy shaders compile cleanly, but genuine precision-loss and swizzle mistakes stay silent on the FXC path.
- Conditions: shaders that include `HLSLSupport.cginc` (Built-In includes; URP/HDRP code includes it through Unity's shader preprocessing as well, unverified per pipeline).
- Applies to: all FXC-based targets
- Unity 6.7: available as is; re-enable locally with `#pragma warning (default : 3206)` (FXC syntax; unverified that Unity forwards it)
- Implementation: write explicit swizzles and casts (`(int)x`, `v.xy`); compile once with DXC (`#pragma use_dxc`) as a lint pass even if shipping FXC.
- Correctness: `float3 n = tex.Sample(...)` silently drops alpha; `int i = f` truncates toward zero.
- Verify: temporary `#pragma use_dxc` build of the shader and read its errors.
- Evidence: E1 (6000.7.1f1 `HLSLSupport.cginc` lines 122-128; 6.7 manual shader-dxc-compiler)
- Sources: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reducing/shader-dxc-compiler
- Overlaps: none found.

### HLC-F33: WaveSize: a shader that names a wave size fails to load where that size is unavailable
- Topics: wave-ops, compilation-variants, platform
- Claim: SM6.6 `[WaveSize(n)]` declares that a compute shader needs one wave size: it must run at that size where supported and fails to load elsewhere. SM6.8 adds `[WaveSize(min, max, preferred)]` (powers of two 4-128): the shader loads if any size in the range is supported, and the preferred size is a hint. SM6.6 also adds 64-bit atomics, `IsHelperLane()`, derivatives and defined quad layout in compute, packed 8-bit intrinsics and `ResourceDescriptorHeap` indexing.
- Mechanism: some algorithms (wave-sized reductions, ballots stored in 32 bits) are only correct at one width.
- Conditions: use only with a fallback path; GPUs differ (NVIDIA 32, AMD RDNA 32/64, GCN 64, Intel and mobile various: DSK/MOB).
- Applies to: D3D12 SM6.6/6.8; Vulkan via subgroup size control; compute
- Unity 6.7: Unity exposes wave width through `UNITY_DEVICE_SUPPORTS_WAVE_<n>` variants with runtime selection; whether Unity emits `[WaveSize]` for them, and which shader model its DXC targets, is unverified; `#pragma require int64bufferatomics` covers 64-bit atomics
- Implementation: prefer size-agnostic code (`WaveGetLaneCount`); if width matters, use a sized keyword plus a keyword-off fallback.
- Correctness: a missing fallback means a shader that does not load on some GPUs.
- Verify: test on GPUs with different native widths.
- Evidence: E1 (DirectX-Specs HLSL Shader Model 6.6; hlsl-specs proposal 0013 Wave Size Range, status Completed)
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/HLSL_ShaderModel6_6.html , https://microsoft.github.io/hlsl-specs/proposals/0013-wave-size-range/
- Overlaps: none found.

### HLC-F34: HLSL language status: what is standardized, what is still a proposal, and what Unity can use
- Topics: unity-compat, compilation-variants
- Claim: the HLSL proposals index (2026-12-22) lists Completed items such as Wave Size Range (0013), Expanded Comparison Sampling (0014), Conforming Literals (0017), DXIL Vectors (0030), SM69 Required Features (0044) and 16-bit isSpecialFloat (0038); Accepted but not necessarily shipped: Long Vectors (0026), Linear Algebra Matrix (0035), groupshared Arguments (0043), Group Wave Index (0048), Variable Group Shared Memory (0049); Under Review: Math Modes (0009); Under Consideration: Formalized Memory and Execution Model (0050), ByteAddressBuffer Alignment (0051), 8-bit integers (0055); Rejected: Cooperative Vectors (0029). The LLVM DirectX back end (Clang HLSL to DXIL, SM6.0+) is an official LLVM target focused on D3D12; DXC remains the production compiler.
- Mechanism: HLSL has no ratified memory model or math-mode spec; behaviour is defined by DXC, DXIL and D3D specs.
- Conditions: treat anything not Completed as future-facing; Unity 6.7 reaches only what its DXC integration exposes (F01, F04, F05), and FXC (SM5.0) for most targets.
- Applies to: reference knowledge
- Unity 6.7: FXC SM5 features everywhere; SM6 features only via DXC (production on D3D12, experimental on Vulkan/Metal); none of the Accepted/Under Review proposals
- Implementation: none.
- Correctness: do not rely on unformalized memory-ordering behaviour beyond D3D11.3 §7.14 (F18).
- Verify: re-check the proposals index when a newer Unity changes its DXC version.
- Evidence: E1 (hlsl-specs proposals index; LLVM DirectXUsage page)
- Sources: https://microsoft.github.io/hlsl-specs/proposals/ , https://llvm.org/docs/DirectXUsage.html
- Overlaps: none found.

## Rejected
- "Write `mad()` by hand for speed": compilers contract `a*b+c` under the default fast mode (DXIL fast flags); manual `mad` matters only inside `precise` code (F21).
- "Hoist loop invariants, fold constants and remove common subexpressions in shader source for speed": FXC/DXC, spirv-opt and driver compilers (Mesa NIR: LICM, CSE, GCM, constant folding) already do it; source changes help only where the compiler cannot prove the transformation (F11, F23).
- "`half` is faster": only where the driver honours min precision or native 16-bit is on; desktop D3D maps `half` to `float` (F02, F03).
- "`[unroll]` is always faster": drivers apply their own cost limits; forced unrolling of long loops raises register pressure (F16, F24).
- "Branchless / `[flatten]` is always faster": depends on branch coherence and side lengths; if-conversion also turns guarded reads into real ones (F09, F16).
- "Omit group barriers when the group fits in one wave": Microsoft discourages it as non-portable with minor gain (F18).
- "Replace `x / y` with `x * rcp(y)` for speed": under fast math DXIL already permits the reciprocal form, and `rcp` has a lax 2^-21 tolerance; no source shows a consistent gain; keep only as a measured, compiler-specific choice (F13).
- "Use `precise` everywhere to be safe": it blocks fusion and reordering for the marked chains only and costs instructions; use it for invariance needs (F15).
- Long vectors, Linear Algebra Matrix, cooperative vectors/matrix, work graphs, `ResourceDescriptorHeap`: not exposed by Unity 6.7 (proposal or D3D12-only features without a Unity API); kept only as status reference (F34).

## Open questions
- Which `-fvk-*` layout flag (default relaxed std430, `-fvk-use-dx-layout`, scalar) does Unity 6.7 pass to DXC for Vulkan, and does HLSLcc convert DXBC structured-buffer offsets to std430 or emit scalar/explicit offsets?
- How do Unity's Optimization Level values map to FXC `/O0`-`/O3`, `/Gfp`/`/Gfa`, `/Gis` and DXC flags?
- DXC wiki says `QuadReadLaneAt` index need not be uniform; Microsoft Learn says the quad lane ID must be uniform across the quad. Which holds for portable code?

- Core RP `Common.hlsl` defines `WaveReadLaneFirst` as an identity function when `INTRINSIC_WAVEREADFIRSTLANE` is not defined, and no public PC/mobile API header defines it. With DXC and wave keywords on, does DXC resolve calls to Unity's function (losing the scalarization hint) or to the native intrinsic?
- Which shader model does Unity's DXC integration target, and do the `UNITY_DEVICE_SUPPORTS_WAVE_<n>` variants carry `[WaveSize]`?
- On Metal with DXC (experimental), does Unity go DXC to SPIR-V to SPIRV-Cross, or through Metal Shader Converter, and which HLSL semantics (precise, globallycoherent, fence-only barriers) survive?
- How far does Unity's shipping HLSLcc differ from the public 2020 snapshot (precise on Metal, barrier mapping, structured-buffer layout)?
- Does `#pragma warning (default : 3206)` in a Unity shader re-enable the warnings that `HLSLSupport.cginc` disables?
- Dependent texture fetch chains and live ranges across loops: no compiler-side source read here quantifies them; left to DSK/MOB vendor guides.

## Discovered sources
- DXC SPIR-V.rst "Appendix A. Matrix Representation" and Packing section: https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/SPIR-V.rst (matrix transposition rationale)
- D3D11.3 spec §22.17.7 `sync` instruction (barrier scopes) in the same document as F18
- DXC SPIR-V Cookbook: https://github.com/Microsoft/DirectXShaderCompiler/tree/main/docs/SPIRV-Cookbook.rst (resource legalization patterns)
- HLSL proposal 0050 Formalized Memory and Execution Model (Under Consideration): https://microsoft.github.io/hlsl-specs/proposals/ (no formal HLSL memory model yet)
