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
- DXC `docs/SPIR-V.rst`: https://github.com/microsoft/DirectXShaderCompiler/blob/main/docs/SPIR-V.rst (sparse clone, commit 9c9779de3d7a60f9ff6bf7e3fdc566dd32de8956, 2026-12-18; NCSA; partial: optimization, types, layout, control flow, barriers, wave, options, unsupported features)
- HLSL specs site and proposals index: https://microsoft.github.io/hlsl-specs/ , https://microsoft.github.io/hlsl-specs/proposals/ (2026-12-22; no date on page; licence CC BY 4.0 per repo (not stated on page); done for status list)
- HLSL proposal 0009 Math Modes: https://microsoft.github.io/hlsl-specs/proposals/0009-math-modes/ (2026-12-22; status Under Review; done)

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
- Evidence: E1 (6000.7.1f1 `HLSLSupport.cginc` lines 219-295, Core RP 17.7.0 `Common.hlsl` lines 116-189, 6.7 manual Use 16-bit precision)
- Sources: https://docs.unity3d.com/6000.7/Documentation/Manual/SL-Use16BitPrecisionInShaders.html
- Overlaps: knowledge/platforms/mobile.md may state half guidance; check wording "half is faster" against this (it is only faster where honoured).

### HLC-F03: Minimum precision is a lower bound, not a type size
- Topics: precision, correctness
- Claim: Microsoft: drivers may implement `min16float`, `min10float`, `min16int` and `min12int` with any precision at or above the stated bits, and may ignore them entirely; shader constants stay 32-bit; the types in an expression decide the precision of the operation (C-like), not the destination; mixing precisions inside a shader costs conversions. WARP always runs 32-bit; the reference rasterizer quantizes each instruction and is the tool for finding code that silently needs more precision. DXC's SPIR-V back end maps the min types to 32-bit types with `RelaxedPrecision` unless `-enable-16bit-types` is set.
- Mechanism: precision is chosen per instruction by the driver compiler, so the same shader can round differently on two GPUs.
- Conditions: helps on GPUs with double-rate or packed FP16 and register files that hold two halves per register; no effect on GPUs that ignore it. Counterproductive when values bounce between float and half (conversion instructions).
- Applies to: D3D11.1+ (Windows 8+), Vulkan (RelaxedPrecision), GL ES (mediump); all stages
- Unity 6.7: available as is through `half` (F02)
- Implementation: keep a whole computation chain in one precision; convert once at the boundary.
- Correctness: never use min precision for values that need more than about 3 significant decimal digits or exceed 65504.
- Verify: compare output with `half` replaced by `float`; inspect conversion instructions in vendor disassembly.
- Evidence: E1 (Microsoft Learn minimum-precision page; DXC SPIR-V.rst "Minimal precision scalar types" table)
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
- Conditions: always applies to `cbuffer`/`CBUFFER_START` blocks and `$Globals` on D3D; Vulkan via DXC uses relaxed std140 (F07), via HLSLcc the DXBC offsets.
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
- Claim: Unity 6.7 manual: DXC returns pi/2 for `atan2(0,0)` where FXC returns NaN; DXC rounds `round(0.5)` to 0.0 while FXC gives 1.0 for constants and 0.0 otherwise. DXC wiki: DXC always lowers `pow` to the log-multiply-exp form, while FXC can expand small constant exponents into multiplies, so edge inputs differ (`-HV 2016` restores FXC behaviour); DXC errors on out-of-bounds constant array indexing and on `[unroll]` loops whose trip count is unknown or too large, where FXC warns and keeps the loop. DXC rejects writes to cbuffer values (copy to a local first), `COLOR`/`VFACE` semantics, implicit vector truncation, `Texture2DMS` without sample count, and resources as function parameters.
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

### HLC-F11: DXC-to-SPIR-V optimization is one spirv-opt `-O` recipe; FXC optimization levels map to Unity's Optimization Level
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

## Rejected

## Open questions
- Which `-fvk-*` layout flag (default relaxed std430, `-fvk-use-dx-layout`, scalar) does Unity 6.7 pass to DXC for Vulkan, and does HLSLcc convert DXBC structured-buffer offsets to std430 or emit scalar/explicit offsets?
- How do Unity's Optimization Level values map to FXC `/O0`-`/O3`, `/Gfp`/`/Gfa`, `/Gis` and DXC flags?
- DXC wiki says `QuadReadLaneAt` index need not be uniform; Microsoft Learn says the quad lane ID must be uniform across the quad. Which holds for portable code?

## Discovered sources
- DXC SPIR-V Cookbook: https://github.com/Microsoft/DirectXShaderCompiler/tree/main/docs/SPIRV-Cookbook.rst (resource legalization patterns)
- HLSL proposal 0050 Formalized Memory and Execution Model (Under Consideration): https://microsoft.github.io/hlsl-specs/proposals/ (no formal HLSL memory model yet)
