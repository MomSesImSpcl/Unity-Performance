# UGS: Unity Graphics source at the 6.7 revision

Version-matched source: the graphics packages bundled with Editor 6000.7.1f1 under
`<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/`, all at 17.7.0. Paths below are
relative to that folder. Licence of every package read: Unity Companion License ("for Unity-dependent
projects", per each package's LICENSE.md); no code is copied here, examples are original and tiny.
Evidence: reading 6.7 source shows what Unity ships and where; nothing was compiled or measured, so source
findings are E1 unless stated. Unity's own cost comments (VALU counts, "verified on Meta Quest") are quoted
as Unity's claims, not as measurements of ours.

## Sources reviewed
- com.unity.render-pipelines.core 17.7.0, ShaderLibrary (Common, Macros, Packing, Color, BSDF, API/*.hlsl, Threading*.hlsl), Runtime/STP: `<Unity install>/.../BuiltInPackages/com.unity.render-pipelines.core` (retrieved 2026-12-22; revision 17.7.0 bundled with 6000.7.1f1, package sha1 file a871c69355689c5384d71a68433948df8e9b3558; licence Unity Companion License; status partial)
- com.unity.render-pipelines.universal 17.7.0, ShaderLibrary (BRDF, Lighting, RealtimeLights, Clustering, Input, Core, ExposureFunctions, ShaderVariablesFunctions), Runtime/RenderingUtils.cs, Shaders/Lit.shader: `<Unity install>/.../BuiltInPackages/com.unity.render-pipelines.universal` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status partial)
- URP Shadows.hlsl, Shaders/Utils/SurfaceType.hlsl, ShadowCasterPass.hlsl, DepthOnlyPass.hlsl, LitForwardPass.hlsl, GBufferInput.hlsl, DeclareDepthTexture.hlsl, Runtime/MipGen/Shaders/DepthPyramid.compute and ColorPyramid.compute (MiniEngine-derived, MIT header), Editor/ShaderGraph/Targets/UniversalTarget.cs (same package and licence; status done for the parts cited)
- core Shadow/ShadowSamplingTent.hlsl, UnityDOTSInstancing.hlsl, SpaceTransforms.hlsl, Random.hlsl, Hashes.hlsl, Runtime/GPUDriven/Culling/*.hlsl, Runtime/RenderPipelineResources/GPUDriven/*.compute, Runtime/GPUDriven/Debug/DebugDisplayGPUResidentDrawer.cs, Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels (AMD copyright, MIT licence text) (same package; status done for the parts cited)
- com.unity.shadergraph 17.7.0: Editor/Data/Nodes/Utility/Logic/BranchNode.cs, SwitchNode.cs, KeywordNode.cs, CustomFunctionNode.cs, Data/Graphs/ShaderKeyword.cs, Data/Util/PrecisionUtil.cs, KeywordCollector.cs, Generation/Processors/Generator.cs and GenerationUtils.cs, Documentation~ (Branch-Node, Precision-Modes, Keywords-concepts, Keywords-reference, Custom-Interpolators, Shader-Graph-Asset, Sample-Texture-2D-Node): `<Unity install>/.../BuiltInPackages/com.unity.shadergraph` (retrieved 2026-12-22; revision 17.7.0, package sha1 file 1d84b66c6adcf7f5ff210498366a89c9ba2a847e; licence Unity Companion License; status partial)
- Cross-check: Unity Graphics repository, branch master at commit 09e812d2cbd497aa507fe67c07319cd9e384388c (2026-11-25), package.json version 17.7.0; confirmed the Meta Quest path in URP BRDF.hlsl and `IsOcclusionVisibleOBB` exist there: https://github.com/Unity-Technologies/Graphics (retrieved 2026-12-22; licence Unity Companion License per package; status partial). No 6000.7 release branch was listed in the first 100 branches, so the bundled packages remain the version-matched source.

## Findings

### UGS-F01: `real` resolves to half only on mobile, Switch or the Unified precision model
- Topics: precision, platform, unity-compat
- Claim: Core `Common.hlsl` sets `HAS_HALF` only when `SHADER_API_MOBILE`, `SHADER_API_SWITCH` or `UNITY_UNIFIED_SHADER_PRECISION_MODEL` is defined; with `PREFER_HALF` (default 1) `real` becomes `half`, and `half` is redefined to `min16float`. Everywhere else `real` is `float`. Switch 2 is excluded on purpose (a comment says `REAL_MIN` in `DV_SmithJointGGX` broke specular there).
- Mechanism: `min16float` is a minimum-precision hint; the driver may run it at 16 or 32 bits. Desktop targets without the Unified model never see half arithmetic from `real`.
- Conditions: helps ALU and register pressure only on GPUs with fast FP16; costs nothing elsewhere. Define `PREFER_HALF 0` before including Common.hlsl to force float in one shader.
- Applies to: all GPUs; all APIs; all stages; FXC and DXC.
- Unity 6.7: available as is (`real`, `REAL_IS_HALF`, `PREFER_HALF`, `HALF_IS_FLOAT`).
- Implementation: write library-style helpers in `real`; keep positions, depth and UV math for large textures in `float`.
- Correctness: `REAL_MIN/MAX/EPS` switch to `HALF_*` with `real`; code that divides by `REAL_MIN` can overflow in half.
- Verify: compiled code view per platform (half vs float types), banding test on a 16-bit device.
- Evidence: E1 (`com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl` lines defining HAS_HALF, REAL_IS_HALF).
- Sources: `com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl`, `ShaderLibrary/Macros.hlsl` (HALF_MIN 2^-14, HALF_EPS 2^-11, HALF_MAX 65504)
- Overlaps: `knowledge/rendering-engine/shader-graph-compile-log.md` (half is float on non-mobile unless Unified) agrees.

### UGS-F02: Native 16-bit is a per-device variant, not a global switch
- Topics: precision, compilation-variants, compute, unity-compat
- Claim: STP compute kernels (`StpSetup`, `StpPreTaa`, `StpTaa`) declare `#pragma multi_compile _ UNITY_DEVICE_SUPPORTS_NATIVE_16BIT`; `StpCommon.hlsl` then picks a true 16-bit path (`STP_16BIT`) or a 32-bit one, and a medium-precision path when `REAL_IS_HALF` or native 16-bit. HDRP's Shader Graph target declares the same keyword as a global multi_compile. With the keyword off, `HALF_IS_FLOAT` is true.
- Mechanism: Unity enables the keyword at runtime only on devices that report native 16-bit support, so one build carries both code paths.
- Conditions: worth it for ALU-heavy kernels (upscalers, TAA) on FP16-capable GPUs; doubles the kernel's variants and compile time.
- Applies to: FP16-capable GPUs; DXC targets (SM 6.2 16-bit types) and consoles; compute and fragment.
- Unity 6.7: available as is (keyword `UNITY_DEVICE_SUPPORTS_NATIVE_16BIT`); rules for enabling it belong to the U67 manual pages.
- Implementation: `#pragma multi_compile _ UNITY_DEVICE_SUPPORTS_NATIVE_16BIT` plus `#if` around the 16-bit typedefs.
- Correctness: STP also defines `STP_BUG_SAT_INF` on Vulkan, Metal, Switch, PlayStation and WebGPU because "no guaranteed INF/NaN arithmetic" (fast math) there.
- Verify: Frame Debugger keyword list for the dispatch; compare variant count in the build log.
- Evidence: E1 (`com.unity.render-pipelines.core/Runtime/STP/StpCommon.hlsl`, `StpTaa.compute`; `com.unity.render-pipelines.high-definition/Editor/Material/ShaderGraph/HDTarget.cs Native16Bit`).
- Sources: as above
- Overlaps: none found.

### UGS-F03: Wave intrinsics are compute-only in the ShaderLibrary and gated by `UNITY_HW_SUPPORTS_WAVE`
- Topics: wave-ops, platform, unity-compat, compute
- Claim: Common.hlsl enables wave support only under `SHADER_STAGE_COMPUTE`: either the platform declares `UNITY_PLATFORM_SUPPORTS_WAVE_32/64` and the compiler is DXC (or PSSL), or a device keyword `UNITY_DEVICE_SUPPORTS_WAVE_ANY/8/16/32/64/128` is set. It then defines `UNITY_HW_SUPPORTS_WAVE` and `UNITY_HW_WAVE_SIZE`. Without wave support and without DXC, calling `WaveActiveSum` and similar becomes a compile error via `ERROR_ON_UNSUPPORTED_FUNCTION`.
- Mechanism: wave ops need SM 6.0 (DXC) or console compilers; limiting them to compute widens hardware reach (Unity's comment).
- Conditions: use only behind `#if defined(UNITY_HW_SUPPORTS_WAVE)` with a groupshared fallback; STP's wave-reduction keyword is commented out as a TODO in 17.7.0, so even Unity ships its own kernels on the groupshared path by default.
- Applies to: DXC targets and consoles; compute stage only (per this library).
- Unity 6.7: available as is (macros above); pixel-stage wave use is outside the library's contract.
- Implementation: `#if defined(UNITY_HW_SUPPORTS_WAVE) ... WaveActiveSum(x) ... #else groupshared tree #endif`.
- Correctness: never assume a wave size; check `UNITY_HW_WAVE_SIZE` or use `WaveGetLaneCount()`.
- Verify: compile the kernel for each target in the Inspector and confirm which branch is taken.
- Evidence: E1 (`com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl` top block; `Runtime/STP/StpSetup.compute` lines 9 and 73).
- Sources: as above
- Overlaps: none found in existing knowledge.

### UGS-F04: `Threading.hlsl` gives portable wave and group ops with a groupshared fallback
- Topics: wave-ops, compute, algorithms, correctness
- Claim: `Threading::Wave` and `Threading::Group` (Sum, Min, Max, PrefixSum, Ballot, ReadLaneAt, CountBits) resolve to SM6 intrinsics when `UNITY_HW_SUPPORTS_WAVE` holds and, if `THREADING_WAVE_SIZE` is set, the hardware wave size matches; otherwise they run a groupshared tree reduction (log2 steps, a barrier each). `THREADING_BLOCK_SIZE` is required; `THREADING_FORCE_WAVE_EMULATION` forces the fallback for testing. Group-level ops always use groupshared, even on the SM6 path.
- Mechanism: emulation stores each lane's value to LDS, then halves the active range per step with `GroupMemoryBarrierWithGroupSync`.
- Conditions: emulation costs about 2 log2(N) barriers per call; batch several reductions into one pass where possible.
- Applies to: all compute-capable targets; compute stage.
- Unity 6.7: available as is (`com.unity.render-pipelines.core/ShaderLibrary/Threading.hlsl`); used by STP, Surface Cache defrag and HDRP line rendering.
- Implementation: `#define THREADING_BLOCK_SIZE 64` then include; `Threading::Group g` from `SV_GroupIndex` etc.
- Correctness: the emulation ignores the execution mask (wrong results with divergent lanes) and every call contains group barriers, so all threads of the group must reach it.
- Verify: run once with `THREADING_FORCE_WAVE_EMULATION` and compare outputs.
- Evidence: E1 (`ShaderLibrary/Threading.hlsl`, `ThreadingEmuImpl.hlsl`, `ThreadingSM6Impl.hlsl`).
- Sources: as above
- Overlaps: none found.

### UGS-F05: Intrinsic hooks fall back to plain HLSL on PC and mobile
- Topics: arithmetic, platform, wave-ops
- Claim: Common.hlsl defines portable versions of `BitFieldExtract`, `BitFieldExtractSignExtend`, `BitFieldInsert`, `Min3/Max3`, `Mul24/Mad24`, `WaveReadLaneFirst`, `CubeMapFaceID` and quad reads unless an API header defines `INTRINSIC_*`. None of the public API headers (D3D11, Vulkan, Metal, GLES3, GLCore, WebGPU, Switch) define them in 17.7.0; console headers live in separate platform packages. The fallback `WaveReadLaneFirst` returns its input unchanged; the fallback `QuadReadAcrossX/Y` uses `ddx_fine/ddy_fine`.
- Mechanism: native 3-operand min/max or bitfield ops exist on some ISAs; elsewhere the compiler may still fuse the plain form.
- Conditions: calling `Max3` costs nothing extra and may win where an intrinsic exists; the quad-read fallback works only in pixel shaders with fine derivatives.
- Applies to: all; quad reads pixel stage only.
- Unity 6.7: available as is.
- Implementation: prefer `Max3(a,b,c)` and `BitFieldExtract` over hand-rolled code so platform overrides apply.
- Correctness: fallback `WaveReadLaneFirst` is only correct when the value is already wave-uniform (Unity's warning).
- Verify: platform compiled code view.
- Evidence: E1 (`ShaderLibrary/Common.hlsl` INTRINSIC_ blocks; grep of `API/*.hlsl` finds no INTRINSIC_ defines).
- Sources: as above
- Overlaps: none.

### UGS-F06: Unity's fast inverse trig has stated costs, but only FastATan has a stated error bound
- Topics: arithmetic, precision, correctness
- Claim: `FastACosPos` (input [0,1]) is a degree-2 polynomial times `sqrt(1-x)`, commented "9 VALU"; `FastACos` adds a range fold, "12 VALU", citing Lagarde's GCN article. `FastASin` is `HALF_PI - FastACos`. `FastATanPos` is Eberly's degree-5 odd polynomial with a stated max absolute error of 1.3e-3; `FastAtan2` builds on `FastATan(y/x)`. No error bound is written for FastACos/FastASin in the source.
- Mechanism: replaces multi-instruction library `acos/atan` with a few MADs plus one `sqrt` or `rcp` (one transcendental each).
- Conditions: helps ALU- or SFU-bound shaders using many inverse trig calls; little gain when texture- or bandwidth-bound. VALU counts are GCN figures from the comments, not other architectures.
- Applies to: all GPUs; all APIs; all stages.
- Unity 6.7: available as is (`real` versions, so half on mobile).
- Implementation: `real a = FastACos(saturate(dot(n, l)));`
- Correctness: `FastAtan2(0,0)` divides 0/0 and returns NaN; `FastAtan2` also does no `x == 0` handling beyond IEEE inf. In half, the 1.3e-3 bound is near half's own ulp at 1.0 (about 1e-3).
- Verify: compare against `acos`/`atan2` over the input range in a test shader; measure with a GPU profiler.
- Evidence: E1 (`com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl FastACosPos, FastACos, FastASin, FastATanPos, FastATan, FastAtan2`).
- Sources: as above; the cited article is a NUM-domain source.
- Overlaps: none.

### UGS-F07: NaN and Inf tests are bit tests because `isnan` needs /Gic on FXC
- Topics: correctness, precision, platform
- Claim: Common.hlsl implements `IsNaN`, `IsInf`, `IsFinite`, `IsPositiveFinite`, `SanitizeFinite` with `asuint` masks, noting that intrinsic `isnan` requires FXC's /Gic flag, which Unity cannot set. STP notes Vulkan, Metal, Switch, PlayStation and WebGPU compile with fast math, without guaranteed INF/NaN arithmetic.
- Mechanism: under fast math the compiler may assume no NaN and fold `x != x` to false; integer bit tests survive.
- Conditions: use at boundaries (history buffers, reprojection, user data), not in every pixel of hot code.
- Applies to: all; matters most on fast-math APIs.
- Unity 6.7: available as is.
- Implementation: `color = AnyIsNaN(color) ? 0 : color;` before writing to a temporal history.
- Correctness: `IsPositiveFinite` also rejects negatives (single unsigned compare).
- Verify: inject a NaN in a test and confirm it is caught on Vulkan or Metal.
- Evidence: E1 (`ShaderLibrary/Common.hlsl IsNaN`, `Runtime/STP/StpCommon.hlsl STP_BUG_SAT_INF`).
- Sources: as above
- Overlaps: none.

### UGS-F08: Safe math helpers guard the usual GPU hazards at low cost
- Topics: correctness, precision, arithmetic
- Claim: `SafeNormalize` multiplies by `rsqrt(max(dot(v,v), FLT_MIN or HALF_MIN))` (one rsqrt, no division, zero vector gives zero); `SafeSqrt` clamps to 0; `SafeDiv` returns 1 for 0/0 and inf/inf; `PositivePow` adds `abs` to silence the negative-base warning; `SafePositivePow` clamps the base to EPS so `pow(0,0)` is 1, not NaN (the comment documents its deviation from `pow(0,y)=0` for small y); `ClampToFloat16Max` caps values at 65504.
- Mechanism: `pow` is usually `exp2(log2(x)*y)`, so `pow(0,0)` is `exp2(-inf*0)` = NaN; normalize of zero is 0*inf.
- Conditions: use where inputs can be degenerate; plain `normalize` is fine for vectors known non-zero.
- Applies to: all.
- Unity 6.7: available as is.
- Implementation: `half3 h = SafeNormalize(l + v);`
- Correctness: SafePositivePow(0, 0.1) is about 0.19, not 0 (Unity's own example values).
- Verify: unit test shader with edge inputs.
- Evidence: E1 (`ShaderLibrary/Common.hlsl SafeNormalize, SafeDiv, SafeSqrt, SafePositivePow, ClampToFloat16Max`).
- Sources: as above
- Overlaps: none.

### UGS-F09: URP's specular term is a mobile-shaped Cook-Torrance with float where half would cancel
- Topics: arithmetic, precision, algorithms
- Claim: `DirectBRDFSpecular` uses the "minimalist Cook-Torrance" (GGX D times a combined V*F of 1/(LoH^2 (r+0.5))), citing the SIGGRAPH 2015 "Optimizing PBR for Mobile" talk. Light-invariant terms are precomputed per pixel in `BRDFData` (`normalizationTerm = roughness*4+2` to fit one MAD, `roughness2MinusOne`). The `d` term and the half vector are float; roughness is clamped to `HALF_MIN_SQRT` and roughness^2 to `HALF_MIN`. When `REAL_IS_HALF`, the result is clamped to 1000 to stop FP16 overflow, after subtracting `HALF_MIN` because the DX compiler dropped the `max(0,..)` of a clamp it proved non-negative.
- Mechanism: `NoH^2 (r^2-1) + 1` cancels catastrophically near NoH=1 at low roughness; half cannot hold it.
- Conditions: hoisting light-invariant terms helps with many lights per pixel; the clamp costs two ops.
- Applies to: all; the clamp only on half targets.
- Unity 6.7: available as is (`com.unity.render-pipelines.universal/ShaderLibrary/BRDF.hlsl DirectBRDFSpecular`, `InitializeBRDFDataDirect`).
- Implementation: in custom lighting, compute per-material terms once outside the light loop and keep cancellation-prone sums in float.
- Correctness: the 1000 cap is derived in a comment from HALF_MAX / (32 lights * 2).
- Verify: compare highlights on a half device vs desktop; Frame Debugger.
- Evidence: E1 (source and comments; no figures).
- Sources: as above
- Overlaps: none.

### UGS-F10: Meta Quest gets a separate, cheaper URP light path
- Topics: arithmetic, platform, control-flow, compilation-variants
- Claim: under `UNITY_PLATFORM_META_QUEST`, URP 17.7.0 derives NoH^2 and LoH^2 from three scalar dot products instead of normalizing the half vector (saving an rsqrt), reuses `rsqrt(distanceSqr)` squared for 1/d^2 attenuation (saving an rcp), branches on `NdotL > 0` and on zero attenuation to skip lights, forces the main-light shadow coordinate outside the map for back-facing pixels, uses half for the environment surface reduction, and swaps the `unity_OrthoParams` read for a `META_QUEST_ORTHO_PROJ` keyword. A `META_QUEST_LIGHTUNROLL` keyword, set from C# when the asset allows one additional light, adds `[unroll(1)]` to the light loop. Comments say "performance verified on Meta Quest only".
- Mechanism: fewer transcendental (EFU) ops per light; uniform keyword replaces a uniform load and branch.
- Conditions: transferable principle: derive what you can from dot products already computed; it trades exactness (the LoH^2 clamp at 0.1 is approximated) for fewer special-function ops.
- Applies to: Quest (Adreno, Vulkan/GLES); fragment stage.
- Unity 6.7: available as is on Meta Quest builds; on other platforms needs equivalent hand-written code.
- Implementation: see `com.unity.render-pipelines.universal/ShaderLibrary/BRDF.hlsl DirectBRDFSpecular` and `RealtimeLights.hlsl DistanceAttenuation`.
- Correctness: sum `NdotL + NdotV` is clamped, not each term, to avoid a zero denominator with normal maps at grazing angles (source comment).
- Verify: GPU profiler counters on device; compare against the default path.
- Evidence: E1 (source; Unity claims device verification without figures).
- Sources: also `Lighting.hlsl`, `ShaderVariablesFunctions.hlsl IsPerspectiveProjection`, `Runtime/ForwardLights.cs`, `Shaders/Lit.shader`
- Overlaps: `knowledge/platforms/xr-shaders.md` not checked for Quest specifics; flag for the coordinator.

### UGS-F11: Light accumulation precision is chosen by the feature, not the platform
- Topics: precision, compilation-variants
- Claim: URP defines `URP_LIGHT_ACCUM3/4` as float only when `_EXPOSURE` (pre-exposure) is on, else half; the comment says content without pre-exposure pays no extra cost. On half targets without exposure the final lit color is clamped to `HALF_MAX` to turn +inf into a finite value.
- Mechanism: a bright HDR sum can exceed 65504 before exposure brings it back into range.
- Conditions: keep accumulators float only when values can exceed half range before a later scale.
- Applies to: all; matters on half targets.
- Unity 6.7: available as is (`com.unity.render-pipelines.universal/ShaderLibrary/ExposureFunctions.hlsl`, `Lighting.hlsl UniversalFragmentPBR`).
- Implementation: `#if defined(_EXPOSURE) float3 acc; #else half3 acc; #endif`.
- Correctness: inf in a render target spreads through bloom and TAA; clamp before output.
- Verify: very bright light test on a half device with and without exposure.
- Evidence: E1.
- Sources: as above
- Overlaps: none.

### UGS-F12: Forward+ iterates per-tile and per-depth-bin light bitmasks with `firstbitlow`
- Topics: algorithms, memory-layout, control-flow
- Claim: with `_CLUSTER_LIGHT_LOOP`, `ClusterInit` maps the pixel to a screen tile and a Z bin (log2 of view depth for perspective, linear for ortho), clamps both indices, and ANDs the tile word with the Z-bin word; `ClusterNext` pops lights with `firstbitlow` and XOR in a `[loop]`. With at most 32 lights per tile and no probe atlas the whole mask is one word read once. Directional lights are stored first in the light buffer and never binned.
- Mechanism: bitmask intersection gives per-pixel light lists without per-pixel culling; zero-bit words are skipped.
- Conditions: wins with many local lights spread over the screen; with few lights the plain loop is as cheap. Loop trip count differs per pixel, so divergence costs at light-cluster borders.
- Applies to: all URP targets; fragment stage.
- Unity 6.7: available as is (`com.unity.render-pipelines.universal/ShaderLibrary/Clustering.hlsl ClusterInit, ClusterNext`; `RealtimeLights.hlsl LIGHT_LOOP_BEGIN`).
- Implementation: custom lit shaders should use `LIGHT_LOOP_BEGIN/END` rather than their own loop.
- Correctness: index clamps prevent out-of-bounds reads at the far plane and screen edge.
- Verify: Rendering Debugger light-count overlay; GPU time with many lights.
- Evidence: E1.
- Sources: as above
- Overlaps: none found.

### UGS-F13: GLES3, GLCore and Switch read light data from constant buffers, with branch-free component select
- Topics: memory-layout, platform
- Claim: on those APIs (`API_PREFERS_UBO_OVER_SSBO`), Forward+ Z-bins and tiles live in `float4` cbuffer arrays (1024 or 4096 vec4) and a word is fetched with `Select4(asuint(arr[i/4]), i%4)`, a mask-and-or select that avoids dynamic indexing into a vector. The C# side (`RenderingUtils.useStructuredBuffer`) explains SSBOs can be slower than UBOs on GLES3 and Switch "even when the data access is non-uniform", and are absent on WebGL and GL below 4.3. DOTS instancing has a matching UBO mode with precomputed select masks.
- Mechanism: dynamic vector-component indexing may compile to local-memory arrays; masks keep it in registers.
- Conditions: UBO arrays are capped in size (Adreno `GL_MAX_FRAGMENT_UNIFORM_VECTORS` is small, per a GLES3.hlsl comment); SSBO is the default elsewhere.
- Applies to: GLES3, WebGL, GLCore, Switch; all stages.
- Unity 6.7: available as is (`Select4` in `com.unity.render-pipelines.universal/ShaderLibrary/ShaderVariablesFunctions.hlsl`; `com.unity.render-pipelines.core/ShaderLibrary/UnityDOTSInstancing.hlsl SetupDOTSInstanceSelectMasks`).
- Implementation: store uint data as `float4` arrays and pick lanes with masks, not `v[i % 4]`.
- Correctness: the DOTS mask code was rewritten "to avoid codegen correctness issues on GLES".
- Verify: compiled GLSL output; device profiler.
- Evidence: E1.
- Sources: also `com.unity.render-pipelines.core/ShaderLibrary/API/GLES3.hlsl`, `com.unity.render-pipelines.universal/Runtime/RenderingUtils.cs`
- Overlaps: none.

### UGS-F14: Normal and data packing helpers with known encodings
- Topics: memory-layout, precision, texture-sampling
- Claim: Packing.hlsl offers octahedral normal encoding (`PackNormalOctQuadEncode`, `PackNormalOctRectEncode`, hemi-oct), a note that tetrahedral 10:10+2 is similar to oct 11:11 so oct is preferred, `PackToR11G11B10f` via `f32tof16`, 10:10:10:2 and 8:8 packers, float+int packing, and normal-map unpack variants: BC5/DXT5nm (`UnpackNormalMapRGorAG`, z from sqrt), RGB, and ASTC (`UNITY_ASTC_NORMALMAP_ENCODING`, AG). The oct decoder avoids `abs()` because it miscompiled (UUM-62216, UUM-70600).
- Mechanism: two channels per normal halves storage and bandwidth; z rebuilt with one sqrt.
- Conditions: G-buffers, normal textures, compact buffers; oct encode is cheaper than tetra (Unity's comment).
- Applies to: all.
- Unity 6.7: available as is.
- Implementation: `UnpackNormalScale(SAMPLE_TEXTURE2D(...), scale)` respects the platform encoding define.
- Correctness: encoders assume unit input; `UnpackNormalAG` does not renormalize after scaling (comment).
- Verify: compare reconstructed normals visually and in a G-buffer debug view.
- Evidence: E1 (`com.unity.render-pipelines.core/ShaderLibrary/Packing.hlsl`).
- Sources: as above
- Overlaps: `knowledge/rendering-engine/textures-meshes.md` not checked for normal encodings.

### UGS-F15: Soft shadows use bilinear-PCF tent filters: 4, 9 or 16 hardware compares
- Topics: texture-sampling, algorithms
- Claim: URP soft shadows Low take 4 hardware comparison samples at fixed offsets; Medium (5x5 tent) and High (7x7 tent) move 9 and 16 bilinear PCF fetches so each 2x2 footprint carries the summed tent weight of its texels (`ShadowSamplingTent.hlsl`). A runtime-quality path builds separable per-axis weights once (`SampleShadow_TentAxis`) and accumulates rows in half. `ComputeCascadeIndex` picks the cascade branch-free from four squared distances and a dot product.
- Mechanism: a comparison sampler with linear filtering returns the weighted result of 4 depth tests per fetch, so an NxN tent needs about (N/2+1)^2 fetches instead of N^2.
- Conditions: helps when shadow filtering is texture-bound; High costs 4x Low in fetches. Needs a comparison sampler (`SAMPLER_CMP`) with bilinear filtering.
- Applies to: all URP targets; fragment stage.
- Unity 6.7: available as is (`com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl SampleShadowmapFiltered*`; `com.unity.render-pipelines.core/ShaderLibrary/Shadow/ShadowSamplingTent.hlsl SampleShadow_ComputeSamples_Tent_5x5/7x7`).
- Implementation: reuse `SampleShadowmap` from custom lit shaders instead of hand-written PCF loops.
- Correctness: `BEYOND_SHADOW_FAR` returns 1 outside [0,1] depth; a TODO notes a branch there could save work on some platforms.
- Verify: GPU time per soft-shadow quality in a profiler.
- Evidence: E1.
- Sources: as above
- Overlaps: none found.

### UGS-F16: URP shader code is written to work as variants or as dynamic branches from one source
- Topics: compilation-variants, control-flow, unity-compat
- Claim: URP 17.7.0 headers test `<KEYWORD>_KEYWORD_DECLARED & KEYWORD_TYPE_FLAG_RUNTIME_BRANCHING` or `KEYWORD_TYPE_FLAG_SPECIALIZED_VARIANTS` (Shadows, Lightmaps, SurfaceType, ClearCoat, DetailMap and other Utils headers). Undeclared keywords become `static const bool` 0, so plain `if (_KEYWORD)` compiles to nothing. For soft shadows in runtime-branching mode, all qualities share one variant and one loop-based filter (`SHADOWS_SOFT_DYNAMIC_BRANCH`); in variant mode, each quality gets its own unrolled filter.
- Mechanism: a keyword's declaration type decides whether `if (KW)` is a compile-time constant (dead code removed) or a uniform branch; Unity exposes the type to the preprocessor.
- Conditions: dynamic mode cuts variants and build time but keeps all code in one program (registers sized for the worst branch); variant mode is leaner per draw.
- Applies to: all; all stages.
- Unity 6.7: available as is in URP headers; how a keyword's type is chosen or overridden is a U67 (manual) question.
- Implementation: write `if (_MYFEATURE)` on keywords instead of `#ifdef`, so either declaration type works.
- Correctness: interpolators gated on `KEYWORD_TYPE_FLAG_SPECIALIZED_VARIANTS` only (e.g. `REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR`).
- Verify: compiled code for both declaration types; variant count in the build log.
- Evidence: E1 (`com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl` top, `Shaders/Utils/SurfaceType.hlsl`; `Macros.hlsl DEFINED_NONZERO`).
- Sources: as above
- Overlaps: `knowledge/rendering-engine/shader-build-settings.md` should be checked for keyword-type text.

### UGS-F17: GPU occlusion culling is two-pass, tests oriented boxes by default, and uses one Gather per test
- Topics: algorithms, compute, texture-sampling
- Claim: `CullInstances` (64 threads) tests each instance against the occluder depth pyramid. Pass one uses last frame's pyramid and appends failures with `InterlockedAdd` to a second list; `ResetDrawArgs` turns that count into indirect dispatch arguments for pass two, which tests against the current frame's pyramid. In 17.7.0 the default test projects the instance's oriented bounding box (8 corners, closest depth pulled 1/256 toward the camera so flat quads do not cull themselves); the bounding-sphere test is now a Rendering Debugger option labelled "legacy". The mip comes from `frexp` of the screen radius; one `GATHER_TEXTURE2D` reads a 2x2 footprint and the farthest of the four decides.
- Mechanism: conservative Hi-Z test with a bounded footprint: 1 fetch per view per instance.
- Conditions: pays with many occluded, small-on-screen instances; costs a pyramid build plus two dispatches every frame.
- Applies to: compute-capable targets (`only_renderers` list excludes GLES3 and GLCore for the pyramid kernel); compute stage.
- Unity 6.7: available as is (`com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceOcclusionCullingKernels.compute CullInstances`; `Runtime/GPUDriven/Culling/OcclusionCullingCommon.hlsl IsOcclusionVisibleOBB, IsOcclusionVisibleAtMip`).
- Implementation: for custom GPU culling, copy the idea: mip = exponent of the radius in pixels, one gather, compare with the farthest depth.
- Correctness: visible instances do one `InterlockedAdd` per draw-args slot; a TODO notes debug counters are not wave-aggregated.
- Verify: Rendering Debugger GPU Resident Drawer occlusion stats; compare sphere vs OBB toggle.
- Evidence: E1.
- Sources: also `Runtime/GPUDriven/Debug/DebugDisplayGPUResidentDrawer.cs` (tooltip naming the sphere test legacy)
- Overlaps: `knowledge/rendering-engine/gpu-resident-drawer-conditions.md` says each object "is tested as a bounding sphere": contradicted by the 17.7.0 source default (OBB). Check the 6.7 manual wording before changing it.

### UGS-F18: Depth pyramids build four mips per dispatch with a swizzled 8x8 tile and groupshared merges
- Topics: compute, algorithms, memory-layout
- Claim: `DepthDownsample` (URP) and `OccluderDepthDownscale` (GPU Resident Drawer) run 64 threads per 8x8 output tile; each thread reads a 2x2 source block, reduces it with `Min3/Max3`, writes mip N+1, then merges through a 32-entry groupshared array in pairs of steps to write mips N+2, N+3 and N+4 from threads whose low bits are zero. Thread-to-pixel mapping interleaves x and y bits (`CoordInTileByIndex`) so each 4- and 16-thread subgroup covers a square. Reads clamp to the source size; writes are bounds-checked.
- Mechanism: one dispatch per four mips instead of one per mip; source data stays in registers and LDS.
- Conditions: needs compute; for checkerboard depth URP also tracks the max depth.
- Applies to: compute-capable targets; compute stage.
- Unity 6.7: available as is (`com.unity.render-pipelines.universal/Runtime/MipGen/Shaders/DepthPyramid.compute DepthDownsample`; `com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute OccluderDepthDownscale`).
- Implementation: `uint2 xy = uint2((i & 1) | ((i >> 2) & 6), ((i >> 1) & 3) | ((i >> 3) & 4));` for a 64-thread 8x8 tile.
- Correctness: the occluder kernel omits its group barriers on WebGPU (see Open questions); the URP kernel keeps them.
- Verify: GPU capture of the dispatch count and time.
- Evidence: E1.
- Sources: as above
- Overlaps: none.

### UGS-F19: The color pyramid blur stores fp16-packed channels in separate LDS arrays to cut bank conflicts
- Topics: compute, memory-layout, precision
- Claim: URP's `ColorPyramid.compute` (adapted from Microsoft MiniEngine's BlurCS, MIT licence) loads a 16x16 region for an 8x8 output, stores two pixels per uint per channel with `f32tof16` in four separate groupshared arrays (R, G, B, A), blurs horizontally two pixels at a time to halve LDS reads, then vertically with a 9-tap binomial kernel. Source comment: separating channels reduces bank conflicts because a large stride makes more threads hit the same bank. Variants per target format (`TARGET_UNORM/HALF/FLOAT`).
- Mechanism: structure-of-arrays LDS layout gives unit-stride accesses; fp16 packing halves LDS footprint.
- Conditions: fits HDR color whose precision fp16 already bounds; not for float32 data that needs full precision.
- Applies to: compute-capable targets including GLES3; compute stage.
- Unity 6.7: available as is (`com.unity.render-pipelines.universal/Runtime/MipGen/Shaders/ColorPyramid.compute`).
- Implementation: `gs_r[i] = f32tof16(a.r) | (f32tof16(b.r) << 16);` per channel array.
- Correctness: fp16 range clamps values above 65504.
- Verify: GPU profiler LDS bank-conflict counters where the vendor exposes them.
- Evidence: E1 (source comment; MiniEngine origin).
- Sources: as above; MiniEngine: https://github.com/Microsoft/DirectX-Graphics-Samples (MIT)
- Overlaps: none.

### UGS-F20: Shader Graph Branch and Switch nodes compute every input; they only select
- Topics: shader-graph, control-flow
- Claim: the Branch node generates a function whose body is `Out = Predicate ? True : False;`, and the 17.7.0 docs state both sides are evaluated. The Switch node emits `[branch] if / else if` chains, but its case values arrive as function arguments that the caller has already computed. Upstream node code is emitted in order before the call, so no logic node skips work. Branch On Input Connection is different: it resolves at compile time in Sub Graphs.
- Mechanism: generated node code is straight-line; the branch sits inside a helper after all inputs exist. The HLSL compiler may still sink or remove code, but nothing guarantees it.
- Conditions: to skip expensive work per pixel, put both the condition and the costly code inside one Custom Function with an `if`, or use a keyword (variant) instead.
- Applies to: all targets; all stages.
- Unity 6.7: available as is (com.unity.shadergraph 17.7.0).
- Implementation: Custom Function body `if (mask > 0) { result = Expensive(uv); } else { result = 0; }`.
- Correctness: a dynamic `if` around texture sampling with implicit derivatives needs uniform control flow or `SAMPLE_TEXTURE2D_LOD/GRAD`.
- Verify: View Generated Shader on the asset; GPU profiler.
- Evidence: E1 (`com.unity.shadergraph/Editor/Data/Nodes/Utility/Logic/BranchNode.cs Unity_Branch`, `SwitchNode.cs`; `Documentation~/Branch-Node.md`, `Branch-On-Input-Connection-Node.md`).
- Sources: as above
- Overlaps: `knowledge/authoring/shaders-shader-graph.md` ("Prefer a float plus Lerp unless the branch skips real work") is compatible but should say the Branch node never skips work.

### UGS-F21: New Shader Graph keywords generate `if`, not `#if`, so both sides are emitted
- Topics: shader-graph, compilation-variants
- Claim: a keyword's "Allow Definition Override" flag (`IsShaderBuildSettingsCompatible`) defaults to true for keywords created in current graphs; graphs serialized before keyword version 2 are upgraded with it false. When true (or when the definition is Dynamic Branch), the keyword is not permutable: the Keyword node emits `x = KW ? on : off` (enum: `if/else if`), and the nodes feeding every entry are generated for every variant. When false, the node emits `#if defined(KW)` and the generator wraps each upstream node in `#if` for the permutations that use it.
- Mechanism: with a variant definition the keyword is a compile-time constant and the compiler drops the dead side; with Dynamic Branch (or a Shader Build Settings override to it) both sides stay in one program.
- Conditions: harmless for pure math under variants; a dynamic-branch override keeps both subgraphs' cost and registers. Turn the flag off for keywords that guard heavy or side-effecting nodes (UAV writes, discard in Custom Functions) and must never be overridden.
- Applies to: all; all stages.
- Unity 6.7: available as is (Blackboard keyword > Allow Definition Override).
- Implementation: check the generated code for `#if defined(KW)` vs `KW ?`.
- Correctness: stripped variants still turn pink at runtime (docs).
- Verify: View Generated Shader; build log variant counts.
- Evidence: E1 (`com.unity.shadergraph/Editor/Data/Graphs/ShaderKeyword.cs m_IsShaderBuildSettingsCompatible, IsPermutable`; `Data/Nodes/Utility/KeywordNode.cs GenerateNodeCode`; `Generation/Processors/GenerationUtils.cs GetPermutationsForNodes`; `Documentation~/Keywords-reference.md`).
- Sources: as above
- Overlaps: `knowledge/rendering-engine/shader-build-settings.md` (Keyword Declaration Overrides) agrees and lacks this codegen detail; `knowledge/authoring/shaders-shader-graph.md` (each Boolean keyword doubles variants) is true only for variant definitions.

### UGS-F22: Shader Graph precision is a text token; "Half" is float on desktop
- Topics: shader-graph, precision
- Claim: each node's code is generated with a `$precision` token replaced by `float` or `half` from the node's resolved precision (inherit rules: any Single input wins; Switchable beats Half; nodes without inputs take the graph precision). The output is plain HLSL `half`, so the platform rules of UGS-F01 apply: half only on mobile, Switch or the Unified precision model, float elsewhere. Library helpers exist in `_float`/`_half` pairs for this token (`SafePositivePow_float/_half`, `Eps_half`).
- Mechanism: text substitution at generation; no per-node precision exists at runtime beyond what the compiler does with `half`/`min16float`.
- Conditions: setting graph precision to Half pays only on FP16 hardware; keep position, UV and depth nodes Single.
- Applies to: all; all stages.
- Unity 6.7: available as is (Graph Settings > Precision; Node Settings; Color Mode > Precision to visualize).
- Implementation: Graph precision Half, then force Single on world-position and large-UV nodes.
- Correctness: switching a Sub Graph to Switchable lets the caller decide.
- Verify: View Generated Shader (look for half/float in node functions); banding check on a mobile device.
- Evidence: E1 (`com.unity.shadergraph/Editor/Data/Util/PrecisionUtil.cs`, `Generation/Processors/GenerationUtils.cs GenerateDescriptionForNode`; `Documentation~/Precision-Modes.md`; core `Common.hlsl` `_float/_half` helpers).
- Sources: as above
- Overlaps: `knowledge/rendering-engine/shader-graph-compile-log.md` agrees.

### UGS-F23: Custom Function nodes call `Name_$precision`; files are included, strings are wrapped
- Topics: shader-graph, unity-compat
- Claim: the generated call is `FunctionName_float(...)` or `FunctionName_half(...)` depending on the node's precision; outputs are declared as locals first and passed as `out`. File mode adds an include (with pragmas by default) once per graph; String mode generates the function body inline between `// unity-custom-func-begin/end` markers so analytic-derivative codegen skips it. Bare texture and sampler slots pass `.tex` and `.samplerstate`.
- Mechanism: the suffix lets one HLSL file provide both precisions; a missing `_half` variant fails only when a node resolves to Half.
- Conditions: always provide both `_float` and `_half` (or a `$precision`-agnostic macro) in shared files.
- Applies to: all.
- Unity 6.7: available as is.
- Implementation: `void Fresnel_float(float3 n, float3 v, out float f) {...}` plus a `_half` twin.
- Correctness: use `#ifdef SHADERGRAPH_PREVIEW` fallbacks for preview-only gaps (existing knowledge).
- Verify: switch the node to Half and recompile.
- Evidence: E1 (`com.unity.shadergraph/Editor/Data/Nodes/Utility/CustomFunctionNode.cs hlslFunctionName, GenerateNodeCode, GenerateNodeFunction`).
- Sources: as above
- Overlaps: `knowledge/authoring/shaders-shader-graph.md` (Name_float / Name_half) agrees.

### UGS-F24: Shader Graph prunes nodes per pass; depth and shadow passes compute only alpha and vertex blocks
- Topics: shader-graph, shader-stages, compilation-variants
- Claim: for each pass the generator collects only nodes upstream of that pass's valid and active blocks (depth-first from each block). URP's masks give ShadowCaster and DepthOnly passes only Alpha and AlphaClipThreshold in the fragment stage plus Position, Normal and Tangent in the vertex stage, so color, normal-map and emission nodes never reach them. Nodes are not shared across passes or stages: a node feeding both a vertex and a fragment block is generated in both functions, and identical nodes are not merged by the generator.
- Mechanism: block masks per pass (`CoreBlockMasks.FragmentAlphaOnly`, `Vertex`) drive `NodeUtils.DepthFirstCollectNodesFromNode`.
- Conditions: keep alpha computation cheap (it runs in every depth and shadow pass when alpha clip is on); reuse one node output instead of duplicating nodes.
- Applies to: all URP targets.
- Unity 6.7: available as is.
- Implementation: drive Alpha from one texture channel, not from the full color chain.
- Correctness: none.
- Verify: View Generated Shader, compare the ShadowCaster pass's surface function with the forward one.
- Evidence: E1 (`com.unity.shadergraph/Editor/Generation/Processors/Generator.cs ProcessStackForPass`; `com.unity.render-pipelines.universal/Editor/ShaderGraph/Targets/UniversalTarget.cs CoreBlockMasks`).
- Sources: as above
- Overlaps: `knowledge/rendering-engine/shader-graph-compile-log.md` ("graph not connected to the master node is removed") agrees.

### UGS-F25: Shader Graph packs varyings into float vectors, losing half interpolators
- Topics: shader-graph, shader-stages, precision, memory-layout
- Claim: the generated `PackedVaryings` struct groups fields by interpolation modifier and bin-packs them first-fit by size into `float4` slots (splitting across slots if needed); every packed field is declared `float{n}` whatever its precision. Fields with system semantics, instancing or fragment-only preprocessor guards are left unpacked. Hand-written URP Lit keeps `half4 tangentWS`, `half fogFactor`, `half3 viewDirTS` in its Varyings. Custom interpolators are capped at 32 channels with project-set warning and error thresholds.
- Mechanism: varyings cost per-vertex output storage and fragment input bandwidth; on tile-based GPUs that storage is a known cost (MOB domain).
- Conditions: matters for vertex-heavy mobile content; moving math to the vertex stage via custom interpolators trades ALU for more varyings.
- Applies to: all Shader Graph targets; vertex and fragment stages.
- Unity 6.7: available as is; half varyings need hand-written HLSL.
- Implementation: inspect `PackedVaryings` in generated code; prefer fewer custom interpolators.
- Correctness: packing never splits a field across interpolation modifiers.
- Verify: generated code; vendor profiler varying counts.
- Evidence: E1 (`com.unity.shadergraph/Editor/Generation/Processors/GenerationUtils.cs GeneratePackingLayout`; `com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl Varyings`; `Documentation~/Custom-Interpolators.md`).
- Sources: as above
- Overlaps: none.

### UGS-F26: URP depth and shadow passes carry the minimum: no color, UV only with alpha test
- Topics: shaderlab-state, shader-stages
- Claim: Lit's ShadowCaster pass uses `ColorMask 0`, `ZWrite On`, `ZTest LEqual`; its Varyings hold `positionCS` and a UV only under `_ALPHATEST_ON`; normal bias is applied in the vertex shader; directional shadows clamp z to the near plane ("pancaking", `ApplyShadowClamping`) to keep casters behind the near plane. DepthOnly uses `ColorMask R` and returns `positionCS.z`; DepthNormals and MotionVectors (`ColorMask RG`) are separate passes. Alpha clip runs through `AlphaClip`, which with alpha-to-coverage still clips zero-alpha pixels early.
- Mechanism: no colour writes and no texture fetch for opaque casters keep these passes vertex- and depth-bound.
- Conditions: custom shaders that add these passes should copy the minimal pattern; an alpha-tested caster adds a texture fetch and loses early depth benefits from `clip`.
- Applies to: all URP targets.
- Unity 6.7: available as is (`com.unity.render-pipelines.universal/Shaders/Lit.shader`, `ShadowCasterPass.hlsl`, `DepthOnlyPass.hlsl`; `ShaderLibrary/Shadows.hlsl ApplyShadowClamping`; `ShaderVariablesFunctions.hlsl AlphaClip`).
- Implementation: `UsePass` or include URP's pass files rather than writing new ones.
- Correctness: every pass must declare the same `UnityPerMaterial` cbuffer for SRP Batcher compatibility (existing knowledge).
- Verify: Frame Debugger per pass.
- Evidence: E1.
- Sources: as above
- Overlaps: `knowledge/authoring/shaders-urp-hlsl.md` (add ShadowCaster and DepthOnly/DepthNormals passes) agrees.

### UGS-F27: DOTS instancing reads per-instance data through one metadata word and branch-free addressing
- Topics: memory-layout, unity-compat, shaderlab-state
- Claim: each DOTS-instanced property has a 32-bit metadata value: the high bit marks per-instance data, the rest is a byte address. `ComputeDOTSInstanceDataAddress` sign-extends that bit into a mask and ANDs it with `instanceIndex * stride`, so material-wide and per-instance values share one code path without a branch. Data comes from a `ByteAddressBuffer`, or in `UNITY_DOTS_INSTANCING_UNIFORM_BUFFER` mode from a float4 cbuffer with precomputed select masks. Half-typed per-instance loads are commented out; float3 loads that straddle 16 bytes take a switch ("likely to be slow").
- Mechanism: the stride is a literal, so the multiply becomes shifts; the mask avoids divergence when some properties are overridden.
- Conditions: keep per-instance properties 4- or 16-byte aligned types (float, float4, float4x4); avoid packed float3 overrides.
- Applies to: BatchRendererGroup, GPU Resident Drawer, Entities Graphics; vertex and fragment stages.
- Unity 6.7: available as is (`com.unity.render-pipelines.core/ShaderLibrary/UnityDOTSInstancing.hlsl ComputeDOTSInstanceDataAddress, DOTSInstanceData_Load3`).
- Implementation: declare overrides with the `UNITY_DOTS_INSTANCED_PROP` macros inside the DOTS instancing cbuffer.
- Correctness: the instancing cbuffer name must start with `UnityInstancing` and wrap a struct (platform string matching, per comments).
- Verify: Frame Debugger shows the draw as a BRG/Hybrid batch; generated code for the load sequence.
- Evidence: E1.
- Sources: as above
- Overlaps: `knowledge/rendering-engine/gpu-resident-drawer-conditions.md` ("shader must support DOTS instancing") agrees.

### UGS-F28: Space transforms avoid a per-vertex matrix product and the inverse-transpose when allowed
- Topics: arithmetic, shader-stages
- Claim: `TransformObjectToHClip` multiplies the position by the object-to-world matrix and then by view-projection (two matrix-vector products), with a comment that this is cheaper than building M*VP per vertex. `TransformObjectToWorldNormal` uses the world-to-object matrix as inverse-transpose, or the plain direction transform when `UNITY_ASSUME_UNIFORM_SCALING` is defined, and normalizes with `SafeNormalize`.
- Mechanism: a matrix-matrix product is 64 multiply-adds against 16 per extra matrix-vector product.
- Conditions: define `UNITY_ASSUME_UNIFORM_SCALING` only when no renderer using the shader has non-uniform scale.
- Applies to: all; vertex stage mostly.
- Unity 6.7: available as is (`com.unity.render-pipelines.core/ShaderLibrary/SpaceTransforms.hlsl`).
- Implementation: `float3 ws = TransformObjectToWorld(p); float4 cs = TransformWorldToHClip(ws);` when world position is needed anyway.
- Correctness: wrong normals under non-uniform scale with the uniform-scaling define.
- Verify: compiled instruction count in the shader Inspector.
- Evidence: E1.
- Sources: as above
- Overlaps: none.

### UGS-F29: Unity's hashes and noise are integer-based with stated op counts
- Topics: arithmetic, algorithms, precision
- Claim: `Random.hlsl` offers a multiply-xorshift `Hash(uint)`, Jenkins one-at-a-time `JenkinsHash` (uint to uint4 compounds), `ConstructFloat` (23 mantissa bits OR 1.0, minus 1, giving [0,1) without a divide), `GenerateHashedRandomFloat`, and Jimenez's interleaved gradient noise. `Hashes.hlsl` provides `Hash_Tchou_*` variants with comments such as "~6 alu (2 mul)" and `_float/_half` wrappers for Shader Graph. LOD cross-fade dithering uses `GenerateHashedRandomFloat` on screen position and deliberately does not vary with time because that confused TAA.
- Mechanism: integer mul/xor/shift hashes avoid `sin`-based hashes, which lose precision on large inputs and vary by GPU.
- Conditions: integer ops are full rate on most modern GPUs but not all (GPU-specific; DSK/MOB domains).
- Applies to: SM 4+ targets with integer support; all stages.
- Unity 6.7: available as is.
- Implementation: `float r = GenerateHashedRandomFloat(uint2(positionSS.xy));`
- Correctness: the `_half` hash wrappers compute in uint and float, only the output is half.
- Verify: histogram test in a debug view.
- Evidence: E1 (`com.unity.render-pipelines.core/ShaderLibrary/Random.hlsl`, `Hashes.hlsl`, `Common.hlsl LODDitheringTransition`).
- Sources: as above
- Overlaps: `knowledge/authoring/shaders-raymarch-noise.md` not checked for hash advice.

### UGS-F30: Framebuffer fetch macros fall back to texture loads per API
- Topics: texture-sampling, platform, shader-stages, unity-compat
- Claim: `FRAMEBUFFER_INPUT_FLOAT/HALF/INT/UINT(idx)` and `LOAD_FRAMEBUFFER_INPUT(idx, positionCS)` compile to Vulkan/Metal subpass inputs under DXC (dummy resources in non-fragment stages keep bindings aligned), to hlslcc framebuffer-fetch cbuffers elsewhere with native render passes, to a runtime `[branch]` between fetch and a bound copy texture on desktop Metal (Apple silicon vs Intel), and to a plain `Texture2D.Load` when native render passes are off. URP's deferred G-buffer reads (`GBufferInput.hlsl`, `GBUFFER_FBFETCH_AVAILABLE`) and `FetchSceneDepth` (`_DEPTH_AS_INPUT_ATTACHMENT`) use them.
- Mechanism: on tile-based GPUs the attachment stays in tile memory, avoiding a store and a texture read from main memory.
- Conditions: reads only the current pixel (no neighbours, no filtering); worthwhile only when the render graph actually merges the passes into one native render pass.
- Applies to: tile-based GPUs with Vulkan or Metal; desktop runs the fallback; fragment stage only.
- Unity 6.7: available as is (`com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl FRAMEBUFFER_INPUT_*`).
- Implementation: declare `FRAMEBUFFER_INPUT_HALF(0);` and read `LOAD_FRAMEBUFFER_INPUT(0, input.positionCS.xy)`; the render-graph pass must set the input attachment.
- Correctness: half inputs are `half4` on fetch paths and float4 textures on the fallback.
- Verify: Render Graph Viewer shows merged passes; Frame Debugger.
- Evidence: E1.
- Sources: also `com.unity.render-pipelines.universal/ShaderLibrary/GBufferInput.hlsl`, `DeclareDepthTexture.hlsl`
- Overlaps: `knowledge/rendering-engine/urp-tile-vrs-depth-fetch.md` (depth input attachment, DX12 and Vulkan) agrees; the source also shows Metal paths for color inputs.

### UGS-F31: Unity's shipped radix sort and scan use groupshared trees; their wave paths are not enabled
- Topics: algorithms, compute, wave-ops
- Claim: the Unified Ray Tracing compute BVH builder (RadeonRays kernels, AMD copyright, MIT licence text in the file headers) sorts with a 4-bit radix: `BitHistogram` (256 threads, 4 keys per thread, 16-bin LDS histogram with LDS `InterlockedAdd`, one global write per bin per group) and `BlockScanAdd` (Blelloch up-sweep/down-sweep in LDS). A wave-intrinsic version (`WavePrefixSum` per wave, then a scan of per-wave sums) sits behind `USE_WAVE_INTRINSICS`, which nothing in the 17.7.0 package defines. `block_scan` excludes WebGPU over its "extremely strict uniformity requirements".
- Mechanism: per-group privatized histograms turn global atomics into LDS atomics plus 16 writes per group.
- Conditions: LDS atomics contend when keys cluster in few bins; groupshared scans cost log2(256) barrier steps each way.
- Applies to: compute-capable targets except WebGPU for these kernels.
- Unity 6.7: available as is (internal kernels); pattern reusable in custom compute.
- Implementation: privatize counters in groupshared, merge once per group.
- Correctness: wave version assumes the group size is a multiple of the wave size and that one wave can scan all per-wave sums.
- Verify: GPU capture of dispatch timings.
- Evidence: E1 (`com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/bit_histogram.compute BitHistogram`, `block_scan.compute BlockScanAdd`).
- Sources: as above
- Overlaps: none.

### UGS-F32: Out-of-bounds guards need `UNITY_OUT_OF_BOUNDS_BRANCH` on Metal and GL paths
- Topics: correctness, control-flow, platform
- Claim: API headers define `UNITY_OUT_OF_BOUNDS_BRANCH` as `[branch]`, with a comment (UUM-126860): Unity's compilers may flatten a correctly guarded buffer access so the out-of-bounds read happens anyway, which HLSL tolerates but MSL treats as undefined behaviour. The macro forces a real branch. `UNITY_BRANCH/FLATTEN/UNROLL/LOOP` map to HLSL attributes on all public APIs.
- Mechanism: flattening evaluates both sides; bounds checks then no longer protect the load.
- Conditions: put it on `if (i < count)` guards around buffer or texture reads; costs a real branch where the compiler would have used a select.
- Applies to: Metal most of all; Vulkan, GLES3, GLCore headers define it too.
- Unity 6.7: available as is (`com.unity.render-pipelines.core/ShaderLibrary/API/Metal.hlsl`, `Vulkan.hlsl`, `GLES3.hlsl`).
- Implementation: `UNITY_OUT_OF_BOUNDS_BRANCH if (idx < _Count) v = _Buf[idx];`
- Correctness: this is a mandatory correctness rule candidate for guarded reads on Metal.
- Verify: Metal shader validation; inspect compiled MSL for the branch.
- Evidence: E1.
- Sources: as above
- Overlaps: none.

### UGS-F33: Error bounds Unity documents, and where it documents none
- Topics: arithmetic, precision, correctness
- Claim: documented: `FastATanPos` max abs error 1.3e-3; `V_SmithJointGGXApprox` exact at roughness 0 and 1 and at cos 0 or 1, worst-case relative error about 10%; commented-out `CosCriticalAngle` polynomials list max errors 0.0269, 0.0053, 0.0013 for IOR 1 to 4 (exact sqrt version is used); `SafePositivePow` gives sample deviations. Undocumented: `FastACos/FastASin` (only a reference), `FastSRGBToLinear` (marked "TODO: To verify and refit!"), `FastTonemap` (reversible by construction, no error needed), the Meta Quest LoH^2 approximation (exact above 0.1, clamped below).
- Mechanism: n/a (inventory).
- Conditions: prefer exact functions where error is undocumented and the result feeds colour output visible to users (sRGB).
- Applies to: all.
- Unity 6.7: available as is.
- Implementation: before using an undocumented approximation, compare it against the exact function over the input range in a test shader.
- Correctness: see each item.
- Verify: NUM domain can measure the missing bounds.
- Evidence: E1 (`com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl`, `BSDF.hlsl GetSmithJointGGXPartLambdaVApprox, CosCriticalAngle`, `Color.hlsl FastSRGBToLinear`).
- Sources: as above
- Overlaps: none.

### UGS-F34: Full-screen passes draw one triangle from `SV_VertexID`
- Topics: shader-stages, algorithms
- Claim: `GetFullScreenTriangleVertexPosition/TexCoord` build a single oversized triangle from the vertex ID (no vertex buffer), handling `UNITY_UV_STARTS_AT_TOP` and display pre-rotation; core `Blit.hlsl`, `BlitColorAndDepth.hlsl` and URP motion-vector, motion-blur and SMAA shaders use them.
- Mechanism: one triangle has no diagonal seam, so no pixel quads are shaded twice along it, and no vertex fetch.
- Conditions: always for full-screen work; a quad (`GetQuadVertexPosition`) only when a sub-rectangle is needed.
- Applies to: all; vertex stage.
- Unity 6.7: available as is (`com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl`).
- Implementation: `output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);` with `Blitter` on the C# side.
- Correctness: pre-rotation is applied only with `UNITY_PRETRANSFORM_TO_DISPLAY_ORIENTATION`.
- Verify: Frame Debugger shows 3 vertices per blit.
- Evidence: E1.
- Sources: as above
- Overlaps: none.

## Rejected
- "Shader Graph's Switch node avoids evaluating unused cases because it emits `[branch]`": rejected, cases are computed before the call (UGS-F20).
- "Unity ships wave-intrinsic reductions in its URP/core kernels by default": rejected for 17.7.0; STP's wave keyword is a TODO and RadeonRays' `USE_WAVE_INTRINSICS` is never defined (UGS-F03, F31).
- Copying Meta Quest-only light math as a general rule: rejected; Unity marks it verified only on Quest, kept as a conditional principle (UGS-F10).

## Open questions
- `OccluderDepthPyramidKernels.compute SubgroupMergeDepths` drops both `GroupMemoryBarrierWithGroupSync` calls under `SHADER_API_WEBGPU` (probably because WGSL rejects barriers inside the `if (n <= _MipCount)` blocks). Without them the groupshared exchange looks racy on WebGPU. Bug or intended? Needs a WebGPU capture or a Unity answer.
- URP `ShaderVariablesFunctions.hlsl IsPerspectiveProjection` evaluates `if (META_QUEST_ORTHO_PROJ)` on a multi_compile keyword: does Unity 6.7 define declared keywords as 0/1 values (with `_KEYWORD_DECLARED`)? U67 should confirm from the manual.
- Does the 6.7 manual page on GPU occlusion culling still say "bounding sphere"? The 17.7.0 default is the OBB test (UGS-F17).
- Not covered in this pass: HDRP compute (histogram exposure, light-list build), VFX Graph sorting, GTAO.compute internals, light cookies, Shader Graph subgraph inlining and texture-sampling node codegen, EntityLighting/SH evaluation, GeometricTools. A follow-up UGS pass can take them.
- Shader Graph keyword flag default: are keywords created by duplicating or by Sub Graphs also defaulted to Allow Definition Override on? Only the serialized default and the version-2 upgrade were read.

## Discovered sources
- Lagarde, "Inverse trigonometric functions GPU optimization for AMD GCN architecture": https://seblagarde.wordpress.com/2014/12/01/inverse-trigonometric-functions-gpu-optimization-for-amd-gcn-architecture/ (cited by FastACos; NUM can extract its error bounds)
- "Optimizing PBR for Mobile", SIGGRAPH 2015 Moving Mobile Graphics course (cited by URP DirectBRDFSpecular; MOB/NUM)
- Microsoft MiniEngine BlurCS: https://github.com/Microsoft/DirectX-Graphics-Samples (MIT; LDS layout source of ColorPyramid)
- Jimenez 2014, "Next Generation Post Processing in Call of Duty: Advanced Warfare": http://advances.realtimerendering.com/s2014/index.html (interleaved gradient noise)
- GPUOpen, optimized reversible tonemapper for resolve: http://gpuopen.com/optimized-reversible-tonemapper-for-resolve/ (FastTonemap)
- Cigolle et al., "A Survey of Efficient Representations for Independent Unit Vectors": http://jcgt.org/published/0003/02/01/paper.pdf (octahedral encoding)
