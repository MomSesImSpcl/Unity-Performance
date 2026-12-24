# NUM: Numerics and math: approximations, precision, special values, derivatives

Scope: instruction-level shader math, approximations, numerical correctness (task file 3.M, 3.N in part;
checklist 4.C, 4.L; from 4.I procedural noise, hashing, RNG, ray marching with adaptive steps). Builds on
HLC (compiler folding and mad fusion, D3D error bounds, `precise`, fast-math) and UGS (Unity's fast
functions and safe helpers); those facts are not repeated here.

## E2 measurement method (CPU emulation, not GPU hardware)

A Python 3.12 script written for this research (`num_check.py`, kept in the session scratchpad, not in the
repo; numpy was not installed, so it uses `struct`) re-implements Unity 17.7.0 functions and candidate
replacements operation by operation. Each add, mul, mad, sqrt, rcp, exp2, log2 or sin is computed in float64
and rounded to the target format: float32 via `struct 'f'` with denormals flushed to signed zero (D3D FP32
rule, HLC-F13), float16 via `struct 'e'` with denormals kept (FP16 rule). Constants are rounded to the same
format. Inputs: every finite half value in the range, or 20k to 200k float32 samples (log-spaced where the
range is wide). Reference: float64 `math` functions on the rounded input. "Format floor" is the error of the
exact function rounded to the format. Transcendentals are emulated as correctly rounded, so real GPUs can only
be worse (D3D allows 2^-21 relative for rcp/rsq/exp and 8e-4 absolute for sincos). `pow` is emulated as
`exp2(y * log2(x))`, the DXC lowering. Two small add-ons (`quad_and_quant.py`, `tchou.py`) reuse the same
helpers for F34-F36. Integer hashes are emulated with 32-bit masking and are bit-exact. Results below are labelled E2 and are CPU emulation, never GPU
measurements; no GPU, driver or Unity run was involved.

## Sources reviewed
- Unity Core RP 17.7.0 `ShaderLibrary/Common.hlsl` (FastACosPos, FastACos, FastASin, FastATanPos, FastATan, FastAtan2, FastSign), `Color.hlsl` (SRGBToLinear, FastSRGBToLinear, FastLinearToSRGB, FastTonemap*), `Random.hlsl` (Hash, JenkinsHash, ConstructFloat, XorShift, InterleavedGradientNoise), `CommonLighting.hlsl`, `MostRepresentativePoint.hlsl`, `Runtime/PostProcessing/Shaders/LensFlareCommon.hlsl`, `FSRCommon.hlsl`: `<Unity install>/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.render-pipelines.core/` (read 2026-12-22; revision 17.7.0 bundled with 6000.7.1f1; licence Unity Companion License; status done for the functions named)
- Unity URP 17.7.0 `Shaders/PostProcessing/Common.hlsl`, `ScalingSetup.shader`, `FinalPost.shader`, `FXAA3_11.hlsl`, `LutBuilderHdr.shader`, `Editor/UniversalRenderPipelineAsset/UniversalRenderPipelineAssetUI.Skin.cs`, `Runtime/Data/UniversalRenderPipelineAsset.cs`: same BuiltInPackages folder, `com.unity.render-pipelines.universal/` (read 2026-12-22; 17.7.0; Unity Companion License; status done for the fast sRGB and tonemap call sites)
- Sebastien Lagarde, Inverse trigonometric functions GPU optimization for AMD GCN architecture: https://seblagarde.wordpress.com/2014/12/01/inverse-trigonometric-functions-gpu-optimization-for-amd-gcn-architecture/ (retrieved 2026-12-22; first published 2014-12-01, "Version 2.0, living blog"; licence not stated; status done)
- Michal Drobot, ShaderFastLibs `ShaderFastMathLib.h`: https://github.com/michaldrobot/ShaderFastLibs (raw file retrieved 2026-12-22; header says v0.41; MIT licence, copyright 2014 Michal Drobot; status done)
- Michal Drobot, Low Level Optimizations for GCN, Digital Dragons 2014 slides: https://michaldrobot.com/wp-content/uploads/2014/05/gcn_alu_opt_digitaldragons2014.pdf (retrieved 2026-12-22 via the tool cache, text extracted with pdftotext; dated 2014-05-11; licence not stated; status done)
- Emil Persson, Low-level Shader Optimization for Next-Gen and DX11 (2014): https://www.slideshare.net/DevCentralAMD/lowlevel-shader-optimization-for-nextgen-and-dx11-by-emil-persson (slide transcript retrieved 2026-12-22; the humus.name original is behind a bot check and was not opened; licence not stated; status done from the transcript)
- Emil Persson, Low-level Thinking in High-level Shading Languages (GDC 2013): https://humus.name/Articles/Persson_LowLevelThinking.pdf (not retrieved: host serves a bot-check page; GDC Vault page has no free PDF; only its recap in the 2014 deck is used; status not read)
- Jarzynski and Olano, Hash Functions for GPU Rendering, JCGT 9(3), 2020: https://jcgt.org/published/0009/03/02/ (paper PDF retrieved 2026-12-22, text extracted; published 2020-10-17; licence CC BY-ND 3.0; status done for method, pcg3d/pcg4d, conclusions; supplemental code not read)
- Nathan Reed, Hash Functions for GPU Rendering (blog): https://www.reedbeta.com/blog/hash-functions-for-gpu-rendering/ (retrieved 2026-12-22; dated 2021-05-21; licence CC BY 4.0 per site footer; status done; used for the `pcg_hash` constants)
- Inigo Quilez articles: avoiding trigonometry https://iquilezles.org/articles/noacos/ , smooth minimum https://iquilezles.org/articles/smin/ , normals for an SDF https://iquilezles.org/articles/normalsSDF/ , more noise (analytic derivatives) https://iquilezles.org/articles/morenoise/ , raymarching SDFs https://iquilezles.org/articles/raymarchingdf/ (retrieved 2026-12-22; undated pages; licence not stated on the pages; status done for each; raymarchingdf is a history page with few loop details)
- Filament, Physically Based Rendering in Filament: https://google.github.io/filament/main/filament.html (retrieved 2026-12-22; no version on the page; licence not stated on the page, Filament repository is Apache-2.0; status partial: sections 4.4.1, 4.6, 4.8.3, 4.10, 4.12.1, punctual light attenuation, pre-exposed lights)
- Fabian Giesen, A trip through the Graphics Pipeline 2011, part 7 (Z/stencil) and part 8 (pixel processing): https://fgiesen.wordpress.com/2011/07/08/a-trip-through-the-graphics-pipeline-2011-part-7/ , https://fgiesen.wordpress.com/2011/07/10/a-trip-through-the-graphics-pipeline-2011-part-8/ (retrieved 2026-12-22; dated 2011-07-08 and 2011-07-10; licence not stated; status done)
- Sebastian Aaltonen, No Graphics API: https://www.sebastianaaltonen.com/blog/no-graphics-api/ (retrieved 2026-12-22; dated 2025-12-16; licence not stated; status partial: first 100k characters; the blog's only post)
- Unity Core RP 17.7.0 `ShaderLibrary/Hashes.hlsl` and com.unity.shadergraph 17.7.0 `Editor/Data/Nodes/Procedural/Noise/*.cs`: same BuiltInPackages folder (read 2026-12-22; 17.7.0; Unity Companion License; status done for Hash_Tchou_2_1 and the Gradient Noise node)
- Microsoft Learn, ddx: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-ddx (retrieved 2026-12-22; updated 2024-11-19; CC BY 4.0; done)
- D3D11.3 Functional Specification §3.2.3.6 (FLOAT to UNORM), deriv_rtx_coarse/fine instructions, §22.13 (utof, ftou): https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm (the HLC copy in the scratchpad, read 2026-12-22; CC BY 4.0 per repo; status partial: conversion instructions only)

## Findings

### NUM-F01: Unity `FastACos`/`FastASin` measured error: 8.2e-4 rad in float, 2.6e-3 in half; clamp the input
- Topics: arithmetic, precision, correctness
- Claim: `FastACosPos` is Lagarde's table entry "P2 Eberly" (coefficients 0.0468878, -0.203471, 1.570796 times `sqrt(1-x)`), which Lagarde lists at 8.2e-4 max absolute error. E2 measured: float32 max abs 8.18e-4 rad (at x = 0.17), max rel 6.3e-4; half max abs 2.6e-3 (format floor 9.8e-4). `FastASin` = `HALF_PI - FastACos`: same absolute error, but relative error 1.1e-2 near 0 in float and 0.6 in half, and `FastASin(0)` = 3.6e-7, not 0. `FastACos(1.0000001)` is NaN (sqrt of a negative), as is exact `acos`.
- Mechanism: replaces the compiler's acos macro (Lagarde, PS4 compiler v2.00: 48 instructions, 40 full rate + 2 quarter rate, 12 VGPR) with 2 MADs, one `sqrt` and a select.
- Conditions: helps only ALU- or transcendental-bound shaders with several inverse-trig calls (Unity calls it in `CommonLighting.hlsl` lines 301-303 and `MostRepresentativePoint.hlsl` lines 18-19); no gain when texture- or bandwidth-bound. Hurts where a caller needs small-angle relative accuracy from `FastASin`.
- Applies to: all GPUs; all APIs; all stages; any compiler (plain HLSL)
- Unity 6.7: available as is (`real` versions: half on mobile)
- Implementation: `real a = FastACos(saturate(dot(n, l)));` (or `clamp(x, -1, 1)` for signed input); `saturate` is a free output modifier on GCN (F14).
- Correctness: a dot product of two normalized vectors can exceed 1 by an ulp; unclamped input gives NaN that can spread through TAA history (HLC-F10).
- Verify: plot `FastACos(x) - acos(x)` over [-1,1] in a debug view; check NaN with `AnyIsNaN`.
- Evidence: E2 (CPU emulation above, not GPU); E1 for the coefficient origin and macro cost (Lagarde's table, his compiler output)
- Sources: Core RP 17.7.0 `ShaderLibrary/Common.hlsl`; https://seblagarde.wordpress.com/2014/12/01/inverse-trigonometric-functions-gpu-optimization-for-amd-gcn-architecture/
- Overlaps: completes UGS-F06 and UGS-F33 (no bound documented for FastACos): bound now measured. No knowledge/ topic covers it.

### NUM-F02: Choose an approximation's degree by the format's error floor: in half, beyond about 1e-3 is wasted
- Topics: arithmetic, precision
- Claim: E2, acos over [-1,1]: float32 max abs error P1 (Eberly, 12 FR on GCN per Lagarde) 9.0e-3, P2 (Unity, 14 FR) 8.2e-4, P3 (Eberly, 16 FR) 8.8e-5, Drobot `acosFast4` (Abramowitz-Stegun 4.4.45 coefficients) 6.8e-5. In half the same four give 1.1e-2, 2.6e-3, 2.6e-3 and 2.6e-3: P3 and the 4th-order form buy nothing over P2 because half's own floor (9.8e-4 near pi) dominates. Lagarde's cost model: each extra polynomial degree costs about 2 full-rate ops because a MAD with two literal constants cannot be one GCN instruction.
- Mechanism: rounding at every half op adds about 0.5 ulp per step; a polynomial more accurate than the format cannot show its accuracy.
- Conditions: pick the lowest degree whose error is below what the result feeds (8-bit colour, an angle threshold, a half output); raise it only for float paths that need it.
- Applies to: all GPUs; all APIs; all stages
- Unity 6.7: needs equivalent: Unity ships only P2 (`FastACos`); write P1/P3 as a local function if needed
- Implementation: `float AcosP3(float x){ float a = abs(x); float r = ((-0.0188236*a + 0.0747737)*a - 0.2125329)*a + 1.570796; r *= sqrt(1 - a); return x >= 0 ? r : PI - r; }` (coefficients from Lagarde's table)
- Correctness: Lagarde notes approximations that do not respect the boundary values (acos(0) = pi/2, acos(1) = 0) can be refit to respect them at about twice the error; the Eberly rows above respect them.
- Verify: same plot as F01 at the precision the shader really runs (half device or Uniform precision model).
- Evidence: E2 (CPU emulation, not GPU); E1 for costs (Lagarde, GCN PS4 compiler counts)
- Sources: https://seblagarde.wordpress.com/2014/12/01/inverse-trigonometric-functions-gpu-optimization-for-amd-gcn-architecture/ ; https://github.com/michaldrobot/ShaderFastLibs
- Overlaps: DSK-F22 (transcendental rates) points to NUM for approximations: consistent.

### NUM-F03: `FastATan` is 1.35e-3 rad in float (comment says 1.3e-3); `FastAtan2` breaks at x = -0 and (0,0)
- Topics: arithmetic, precision, correctness
- Claim: E2: `FastATan` float32 max abs 1.35e-3 (at |x| = 1.11), half 2.7e-3; Unity's comment states 1.3e-3 and Lagarde's table lists the same Eberly OP5 at 1.4e-3, so the comment rounds down. `FastAtan2(y, x)` = `FastATan(y/x)` plus a pi correction when `x < 0`: E2 special values: (0,0) gives NaN (IEEE atan2 0; FXC NaN, DXC pi/2 per HLC-F08); (1, -0) gives -pi/2 instead of +pi/2 and (-1, -0) gives +pi/2, because `y/-0` is -inf while `-0 < 0` is false; (inf, inf) gives NaN. An octant-reduced form with the same polynomial (min/max ratio, swap, mirror, sign from y) measured the same 1.35e-3 and returns the IEEE results for all these cases except (inf, inf).
- Mechanism: the ratio `y/x` loses the sign of a zero x and overflows; reducing by `min/max` keeps the polynomial input in [0,1].
- Conditions: matters for angles from vectors that can be axis-aligned or zero (lens flare angle in `LensFlareCommon.hlsl` uses `FastAtan2(pos.y, pos.x)`; at the exact centre the angle is NaN).
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (`FastAtan2`); robust form needs a local function
- Implementation: `float t = min(ax, ay) / max(max(ax, ay), 1e-30); float p = FastATanPos(t); p = ay > ax ? HALF_PI - p : p; p = x < 0 ? PI - p : p; return y < 0 ? -p : p;` (`ax = abs(x)`, `ay = abs(y)`; for -0 test `asuint(x) >> 31` instead of `x < 0`)
- Correctness: under fast math (Vulkan, Metal, consoles: HLC-F10) the compiler may treat -0 as 0 anyway; guard the zero vector explicitly where it can occur.
- Verify: debug view of the angle around the screen centre or along an axis; NaN check.
- Evidence: E2 (CPU emulation, not GPU); E1 for the source (Common.hlsl, Lagarde)
- Sources: Core RP 17.7.0 `Common.hlsl`, `Runtime/PostProcessing/Shaders/LensFlareCommon.hlsl` line 507
- Overlaps: refines UGS-F06 (its "1.3e-3" is the comment's figure) and HLC-F08.

### NUM-F04: URP "Fast sRGB/Linear conversions" is off by up to 5 sRGB 8-bit codes in dark tones
- Topics: precision, correctness, unity-compat
- Claim: `FastSRGBToLinear` is a cubic (0.305306011, 0.682171111, 0.012522878; source comment "TODO: To verify and refit!"). E2 over [0,1]: max abs error 1.7e-3 (at c = 0.08), relative error 47% at c = 0.0405 and up to 84% near 0; expressed after exact re-encoding, up to 4.98 sRGB 8-bit codes; 55 of 256 8-bit codes do not round-trip. `FastLinearToSRGB` (`1.055 * pow(c, 1/2.4) - 0.055`, saturated, no linear segment) is off by up to 2.7 codes near c = 0.0008 and changes 6 of 256 codes; a fast encode then fast decode (URP's LDR LUT path) is off by up to 5 codes. Results are the same in half. The cubic is also wrong above 1 (5.20 at c = 2 versus exact 4.95), and the fast encoder saturates.
- Mechanism: one cubic cannot follow the linear toe of the sRGB curve below 0.04045.
- Conditions: the URP Asset toggle (tooltip "faster, but less accurate", default off) adds `_USE_FAST_SRGB_LINEAR_CONVERSION` for UberPost, Bokeh depth of field and on-tile UberPost; worth it only when those passes are ALU-bound (it replaces `pow` and a select); visible as crushed or banded shadows.
- Applies to: all; all APIs; fragment stage
- Unity 6.7: available as is (URP Asset > Post-processing > Fast sRGB/Linear conversions)
- Implementation: keep it off unless a GPU capture shows the uber pass ALU-bound; URP's own HDR dithering path already calls the exact functions because the fast ones clamp.
- Correctness: never use the fast pair for data that must round-trip (LUT indices, stored colours).
- Verify: grey ramp 0 to 32/255 with the toggle on and off; compare captures.
- Evidence: E2 (CPU emulation, not GPU); E1 for the toggle and call sites (URP 17.7.0 source)
- Sources: Core RP 17.7.0 `Color.hlsl`; URP 17.7.0 `Shaders/PostProcessing/Common.hlsl` lines 51-82 and 213, `UniversalRenderPipelineAssetUI.Skin.cs` line 125, `UniversalRenderPipelineAsset.cs` line 619
- Overlaps: UGS-F33 lists the function as undocumented: now measured. knowledge/rendering-engine/post-processing.md not checked for this toggle.

### NUM-F05: `FastTonemap` round-trips only up to about 49 in half; `FastTonemapInvert(1)` is inf
- Topics: precision, correctness
- Claim: `FastTonemap(c) = c * rcp(c + 1)` and its inverse `c * rcp(1 - c)` are exact inverses in real arithmetic. E2: in float32 the round trip stays within 1% up to at least 2^17; in half it first exceeds 1% at c = 49.3, because c/(c+1) near 1 has only 2^-11 resolution; `FastTonemap(65504)` = 0.9995 and `FastTonemapInvert(1.0)` = inf.
- Mechanism: the inverse divides by `1 - t`, so half's spacing below 1 sets the largest recoverable value.
- Conditions: Unity applies it to HDR colours scaled by 1/paper-white (FXAA HDR path, FSR EASU with `AH3` half types, `ScalingSetup`, `LutBuilderHdr`), which keeps most inputs small; inputs far above paper white come back clipped in half.
- Applies to: all; all APIs; fragment and compute
- Unity 6.7: available as is (`Color.hlsl`)
- Implementation: pre-scale by 1/paper-white as Unity does; keep the tonemapped value in float when inputs can exceed about 50 times the scale; clamp the tonemapped value to `1 - 2^-11` before inverting in half.
- Correctness: an inf from the inverse turns into NaN at the next multiply by 0.
- Verify: HDR ramp through the round trip on a half device.
- Evidence: E2 (CPU emulation, not GPU); E1 for the call sites (URP and Core RP 17.7.0)
- Sources: Core RP 17.7.0 `Color.hlsl` lines 495-545, `Runtime/PostProcessing/Shaders/FSRCommon.hlsl` lines 101-104; URP 17.7.0 `FXAA3_11.hlsl`, `ScalingSetup.shader`, `FinalPost.shader`
- Overlaps: none.

### NUM-F06: Unity's `Hash(uint)` can return exactly 1.0; `ConstructFloat` cannot
- Topics: correctness, precision, algorithms
- Claim: `Random.hlsl` `Hash(uint s)` returns `float(s) * rcp(2^32)`. E2: under round-to-nearest-even uint-to-float conversion, the 128 largest uint values round to 2^32, so the result is exactly 1.0 for 128 of 2^32 inputs (range [0,1], not [0,1)). The D3D11.3 spec makes round-to-nearest-even for `utof` "strongly recommended but not required", so the exact count is GPU-dependent. `ConstructFloat` (23 mantissa bits OR 1.0, minus 1) has maximum 1 - 2^-23 and is exactly [0,1). `InitRandom` multiplies by `UINT_MAX` and casts to uint; `ftou` clamps out-of-range values on D3D.
- Mechanism: float32 has 24 significant bits; 32-bit integers above 2^24 are rounded.
- Conditions: harmless for blending; breaks `floor(Hash(s) * N)` used as an index (index N, out of range) or `log(1 - u)` sampling (log 0). Probability per call is 3e-8, so a 1080p full-screen pass hits it in about 6% of frames.
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is
- Implementation: prefer `GenerateHashedRandomFloat`/`ConstructFloat(h)`, or `(h >> 8) * (1.0 / 16777216.0)` for [0,1) with 24 bits; or `min(u, 0.99999994)`.
- Correctness: index guards on Metal must be real branches (HLC-F09); an out-of-range index from u = 1 is undefined there.
- Verify: unit test with `s = 0xFFFFFFFF` after the final multiply (feed a value that hashes to it, or test the conversion line alone).
- Evidence: E2 (CPU emulation of the conversion, not GPU); E1 (D3D11.3 spec §22.13.6 utof, §22.13.4 ftou; Core RP 17.7.0 `Random.hlsl` lines 4-13, 44-53, 82-88)
- Sources: Core RP 17.7.0 `ShaderLibrary/Random.hlsl`; https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: refines UGS-F29 (it lists `Hash` without the range caveat).

### NUM-F07: Pick integer hashes from the JCGT Pareto set; nest, do not linearly combine, multi-dimensional inputs
- Topics: algorithms, arithmetic
- Claim: Jarzynski and Olano tested over 100 hashes for quality (TestU01 BigCrush failures out of 160) and speed (UE4.19 GPU profiler, full-screen 1280x720 quad, 10,000 chained calls per pixel, median of five runs, Windows 10, GeForce GTX 1080). Recommended spanning set, fastest to best: 1D to 1D iqint1, pcg, xxhash32, pcg3d, pcg4d; 2D to 1D iqint3, xxhash32 (2 inputs), pcg3d, pcg4d; 3D to 1D pcg3d16, xxhash32 (3 inputs), pcg3d, pcg4d; N to N pcg3d, pcg4d. Linear combination `hash(aX + bY + cZ)` "destroys" quality for every hash tested; nesting `hash(X + hash(Y))` keeps it, at one hash per dimension; lcg and xorshift are fastest but not recommended without extra scrambling.
- Mechanism: integer mul/xor/shift hashes are bit-exact on every GPU; quality comes from the permutation steps.
- Conditions: the speed ranking was measured on one NVIDIA Pascal GPU; the authors expect it to carry over. On GCN a 32-bit integer multiply is quarter rate (F13), so multiply-heavy hashes (pcg3d: 9 32-bit multiplies) cost more there than on Pascal; measure on the target if a hash dominates.
- Applies to: all GPUs with 32-bit integers (SM4+); all APIs; all stages
- Unity 6.7: needs equivalent: Unity ships Jenkins, a multiply-xorshift `Hash` and `XorShift` (UGS-F29), not pcg/pcg3d; they are a few lines of plain HLSL
- Implementation: `uint pcg(uint v){ uint s = v * 747796405u + 2891336453u; uint w = ((s >> ((s >> 28u) + 4u)) ^ s) * 277803737u; return (w >> 22u) ^ w; }`; 2D: `pcg(x + pcg(y))`.
- Correctness: see F06 for the float conversion; seeds from pixel position plus frame index give per-frame noise.
- Verify: histogram and visual tiling test in a debug view.
- Evidence: E1 (JCGT paper: method, Figure 2-9, conclusions; constants from Reed's blog, which reproduces O'Neill's PCG RXS-M-XS)
- Sources: https://jcgt.org/published/0009/03/02/ ; https://www.reedbeta.com/blog/hash-functions-for-gpu-rendering/
- Overlaps: knowledge/vfx/compute-particles-baked-vertex-animation.md ("fast random function (XorShift)") is fine as a sequential generator per particle, but a single xorshift step seeded with neighbouring particle indices is a weak hash (F08); seed it through a hash first.

### NUM-F08: Avalanche test of hashes Unity ships or users write (E2)
- Topics: algorithms, correctness
- Claim: E2 avalanche test (1,500 random 32-bit inputs, flip each input bit, count output-bit flips; ideal mean 0.5 and bias 0 per input-output bit pair; sampling noise about 0.04): pcg mean 0.500, worst pair bias 0.082 (0.041 for input bits 0-15); Unity `Hash` before float conversion 0.500, worst 0.398 (0.041 for bits 0-15); one round of Unity `JenkinsHash` 0.472, worst 0.500 (0.393 for bits 0-15); one `XorShift` step 0.148, worst 0.500; `pcg3d` reading only `.x` with y = z = 0: 0.441, worst 0.500 (0.183 for bits 0-15; `.y` 0.232, `.z` 0.126); nested 2D pcg 0.500 (0.037 for bits 0-15).
- Mechanism: multiply-based mixing moves information only upward; low output bits of one round depend weakly on high input bits.
- Conditions: avalanche is one metric, weaker than BigCrush; JCGT rates pcg3d highly when all three outputs are used. Pixel-coordinate inputs use low bits, where pcg and Unity `Hash` look clean; single-round Jenkins and xorshift do not.
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (Unity hashes); pcg needs a local function
- Implementation: for per-pixel or per-particle randomness from neighbouring seeds use pcg or Unity `Hash`, not one `XorShift` step or one Jenkins round; use all components of pcg3d, or pcg per component.
- Correctness: visible as diagonal or banded patterns when seeds are neighbouring integers.
- Verify: render `hash(uint2(pos))` as greyscale and look for structure; compare FFT if available.
- Evidence: E2 (CPU integer emulation; integer hashes are bit-exact, so the GPU result is identical)
- Sources: Core RP 17.7.0 `Random.hlsl`; https://jcgt.org/published/0009/03/02/
- Overlaps: same note as F07 for the compute-particles XorShift line.

### NUM-F09: `frac(sin(dot(p, k)) * 43758.5453)` hashes are not portable: compiler fusion alone changes 7-9% of outputs
- Topics: correctness, precision, algorithms
- Claim: E2 on integer pixel coordinates 0-256 and 4096-4352: computing the dot product with a fused mad instead of mul + add changes 8.9% and 6.8% of hash outputs by more than 0.01; a 1-ulp difference in the `sin` result changes 60% of outputs by more than 0.001. The D3D spec allows `sin` 8e-4 absolute error (HLC-F13), and the multiply by 43758 scales any error by 4.4e4, so the hash depends on the GPU, driver and compiler. JCGT lists this "trig" hash near the low-quality end of its Figure 2.
- Mechanism: the hash amplifies the low bits of `sin`, which are exactly what implementations differ in.
- Conditions: always prefer an integer hash for anything that must match across platforms, frames or CPU/GPU (procedural placement, deterministic noise); acceptable only for throwaway dither where per-GPU differences do not matter.
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (integer ops on SM4.5+ targets; Unity's own hashes are integer: UGS-F29)
- Implementation: `float h = (pcg(asuint(p.x) ^ pcg(asuint(p.y))) >> 8) * (1.0 / 16777216.0);` or `GenerateHashedRandomFloat(uint2(p))` for integer coordinates.
- Correctness: `asuint` of float coordinates differs for +0 and -0 and for values that are equal only after rounding; quantize first (`uint2(floor(p))`).
- Verify: render the hash on two GPUs or D3D11 vs D3D12-DXC and diff.
- Evidence: E2 (CPU emulation, not GPU: shows sensitivity, not any GPU's actual output); E1 (D3D sincos bound; JCGT Figure 2)
- Sources: https://jcgt.org/published/0009/03/02/ ; https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: knowledge/authoring/shaders-raymarch-noise.md has no sin hash; HLC-F13 agrees.

### NUM-F10: Bit-trick `rcp`/`rsqrt`/`sqrt` trade a quarter-rate op for full-rate integer ops, with large error and garbage special values
- Topics: arithmetic, precision, correctness
- Claim: Drobot's ShaderFastLibs: `rsqrt ~ asfloat(K - (asint(x) >> 1))`, `sqrt ~ asfloat(K + (asint(x) >> 1))`, `rcp ~ asfloat(K - asint(x))`, optionally refined by Newton-Raphson steps. E2 max relative error over [2^-20, 2^20]: rsqrt NR0 3.4e-2, NR1 1.8e-3, NR2 4.7e-6 (header: ~3.4%, ~0.2%, 4.6e-4%: matches); sqrt NR0 4.5e-2 (header "< 0.7%"); rcp NR0 5.1e-2, NR1 2.6e-3, NR2 6.6e-6 (header "< 0.4%", "< 0.02%", "< 5e-5%"): the rcp and sqrt header figures are 6-13x below the measured maxima; mean errors (rcp NR0 3.2e-2, sqrt NR0 1.5e-2) match the slides' RMSE figures (2.9-3.2% rcp, 1.4% sqrt). Special values: x = 0 gives rsqrt 1.3e19 and rcp 1.6e38 (not inf); inf, NaN and negative inputs give finite garbage. The slides report a 13% total time gain for SSAO plus bilateral filter on consoles (GCN) with "no visible difference".
- Mechanism: GCN runs rcp/sqrt/rsqrt at quarter rate (16 cycles); integer subtract and shift are full rate.
- Conditions: only for SFU-bound loops (SSAO, filters) on known-positive, finite inputs, where 2-5% error is invisible; counterproductive once Newton steps make it as long as the hardware op, and on GPUs whose transcendental throughput is not the limit (Aaltonen: most shaders today are not ALU-bound).
- Applies to: measured gain on GCN consoles only; all APIs; all stages
- Unity 6.7: needs equivalent: plain HLSL with `asint`/`asfloat` (MIT code; write your own)
- Implementation: `float RsqrtFast(float x){ return asfloat(0x5f3759df - (asint(x) >> 1)); }` for x > 0 only.
- Correctness: never feed it zero, NaN or negative values; it does not produce inf, so `normalize(0)` does not NaN, but results are meaningless.
- Verify: GPU profiler before and after on the target; error plot.
- Evidence: E2 (CPU emulation, not GPU, for errors and special values); E1 (Drobot's slides and header for constants, costs and the 13% console claim)
- Sources: https://github.com/michaldrobot/ShaderFastLibs ; https://michaldrobot.com/wp-content/uploads/2014/05/gcn_alu_opt_digitaldragons2014.pdf
- Overlaps: none.

### NUM-F11: Published approximation error figures need checking: Drobot's `atanFast4` is 20x worse than stated
- Topics: arithmetic, precision
- Claim: `atanFast4(x) = x * (-0.1784|x| - 0.0663x^2 + 1.0301)` (Rajan et al. 2006, via ShaderFastLibs) is stated as about 7e-5 rad. E2 over [-1,1]: max abs error 1.5e-3 at |x| = 0.48 (relative 3% near 0). Lagarde had already noted the stated error is wrong. Together with F03 (Unity comment 1.3e-3, measured 1.35e-3) and F10 (rcp/sqrt headers), comments in shader libraries are not reliable error bounds.
- Mechanism: n/a (verification).
- Conditions: any approximation copied from a library or blog.
- Applies to: all
- Unity 6.7: n/a
- Implementation: before adopting an approximation, measure max abs and rel error over the real input range at the precision the shader runs (CPU emulation as in this file, or a GPU test view).
- Correctness: also test the endpoints and special values (0, 1, -0, inf, NaN, out-of-range).
- Verify: as above.
- Evidence: E2 (CPU emulation, not GPU); E1 (Lagarde's remark)
- Sources: https://github.com/michaldrobot/ShaderFastLibs ; https://seblagarde.wordpress.com/2014/12/01/inverse-trigonometric-functions-gpu-optimization-for-amd-gcn-architecture/
- Overlaps: none.

### NUM-F12: Share one `rsqrt` between length and normalize; `length = d * rsqrt(d)` is NaN at zero
- Topics: arithmetic, correctness
- Claim: Drobot shows that compilers expand `length` to `sqrt(dot)` and `normalize` to `v * rsqrt(dot)` in the best case, and that "some compilers are not aggressive enough" to share work when both are used; computing `r = rsqrt(d)`, `len = d * r`, `n = v * r` uses one quarter-rate op instead of two (sqrt and rsqrt). `rcp(x) = rsqrt(x)^2` holds only for positive x. For a zero vector `d * rsqrt(d)` = 0 * inf = NaN, whereas `sqrt(0)` = 0.
- Mechanism: rsqrt and sqrt are both quarter-rate transcendentals on GCN.
- Conditions: helps in loops that need both (lights, SSAO samples); check the ISA first, a modern compiler may already share them.
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (`rsqrt`); Unity's `SafeNormalize` clamps `dot` to `FLT_MIN` first (UGS-F08)
- Implementation: `float d = max(dot(v, v), 1e-20); float r = rsqrt(d); float len = d * r; float3 n = v * r;`
- Correctness: the `max` removes the NaN and keeps `d` above the FP32 denormal flush (1.2e-38); in half, 1e-20 is 0, so use `HALF_MIN` (6.1e-5) there.
- Verify: count `v_sqrt`/`v_rsq` in RGA or vendor disassembly.
- Evidence: E1 (Drobot slides, GCN ISA listings in the slides); E0 for whether current FXC/DXC/drivers already share them
- Sources: https://michaldrobot.com/wp-content/uploads/2014/05/gcn_alu_opt_digitaldragons2014.pdf
- Overlaps: UGS-F08 (SafeNormalize) agrees.

### NUM-F13: GCN cost model: what is full rate, quarter rate and "very expensive"
- Topics: gpu-architecture, arithmetic
- Claim: Persson 2014 and Drobot 2014 (GCN: HD 7xxx, R7/R9, PS4, Xbox One): full rate: float add/mul/mad/fma, integer add/sub/logic, mul24/mad24, conversions, floor/ceil/round, packing ops, cubemap ops; quarter rate: rcp, rsqrt, sqrt, exp, log, sin, cos (16 cycles), 32-bit integer mul/mad, double mul; macro expansions: tan, div, atan, acos, asin, smoothstep, length, normalize; integer divide about 40 (unsigned) or 48 (signed) cycles; a branch costs at least about 16 full-rate cycles. Persson: "instruction count is no longer indicative of performance". Aaltonen (2025): NVIDIA and AMD recently doubled ALU rate and most shaders today are not ALU-bound.
- Mechanism: one SFU per SIMD runs transcendentals at a quarter of FMA throughput; integer multiply uses the same narrow path.
- Conditions: GCN figures only; RDNA, Intel and mobile rates differ (DSK-F22, MOB). Approximations and strength reduction matter only when a GPU capture shows the shader ALU- or SFU-bound.
- Applies to: AMD GCN (stated); other architectures: see DSK/MOB; all APIs; all stages
- Unity 6.7: n/a (hardware); no `mul24` intrinsic in HLSL, the driver picks it when it can prove 24-bit ranges
- Implementation: keep indices and hash inputs in ranges the compiler can see; divide by constants with multiply-high or shifts (Persson: division by 3 as `mul_hi(i, 0xAAAAAAB) >> 1`).
- Correctness: n/a.
- Verify: RGA ISA listing; GPU profiler ALU vs memory counters (PRF domain).
- Evidence: E1 (Persson 2014 slides 22-24, 34-37; Drobot 2014 slides "Basic OP Performance", "Special OP Performance", "Macro OP Performance"; Aaltonen post)
- Sources: https://www.slideshare.net/DevCentralAMD/lowlevel-shader-optimization-for-nextgen-and-dx11-by-emil-persson ; https://michaldrobot.com/wp-content/uploads/2014/05/gcn_alu_opt_digitaldragons2014.pdf ; https://www.sebastianaaltonen.com/blog/no-graphics-api/
- Overlaps: DSK-F22 (RDNA, Intel rates) and HLC-F14 (integer division) agree; knowledge/rendering-engine/gpu-load.md has no rate claims.

### NUM-F14: Free modifiers and inline constants: `abs`/negate on inputs, `saturate`/x2/x4/x0.5 on outputs
- Topics: arithmetic, gpu-architecture
- Claim: on GCN, VOP3 instructions carry input modifiers `abs()` and negate and output modifiers `saturate`, x2, x4, x8 (Drobot) or 0.5, 2, 4 (Persson), at no cost when IEEE-strict mode is off (the default fast mode). Inline constants: 0.5, 1, 2, 4 and negatives, and integers -64 to 64 (Persson); others need a literal or register, and a MAD cannot take a VGPR, an SGPR and a literal in every combination, which can add moves (Drobot's example: a uniform-driven `x * a + b` emitted `v_mov` instructions that disappeared with literal constants). Persson notes fxc sometimes rewrites these patterns badly (`x*2` to `x+x`, `saturate(a*a)` to `min(a*a,1)`).
- Mechanism: the modifier bits are part of the instruction encoding.
- Conditions: lets `saturate` and `abs` be written freely where they are correct; does not make `clamp(x, a, b)` with arbitrary bounds free (that is `med3` or min+max).
- Applies to: AMD GCN (stated); other GPUs have similar modifiers but this research did not verify them; all APIs; all stages
- Unity 6.7: available as is (HLSL `saturate`, `abs`)
- Implementation: write `saturate(dot(n, l))` rather than `max(dot(n, l), 0)` when the upper clamp is harmless; put `abs`/negate on operands, not on results.
- Correctness: `saturate(NaN)` is 0 on D3D, so it also scrubs NaN there; not guaranteed under other APIs' fast math (HLC-F10).
- Verify: RGA disassembly (`clamp` or `abs()` on the instruction).
- Evidence: E1 (Drobot slides "VOP3"; Persson 2014 slides 4, 15-16, 52-54)
- Sources: https://michaldrobot.com/wp-content/uploads/2014/05/gcn_alu_opt_digitaldragons2014.pdf ; https://www.slideshare.net/DevCentralAMD/lowlevel-shader-optimization-for-nextgen-and-dx11-by-emil-persson
- Overlaps: HLC-F21 (MAD form) agrees.

### NUM-F15: Avoid `sign()` and `step()` as selectors; use a compare-select or `FastSign`
- Topics: arithmetic, control-flow
- Claim: Persson 2014 calls `sign()` "horribly poorly implemented" and `step()` suboptimal for typical uses, and recommends conditional assignment (`x ? a : b` becomes one `v_cndmask`, 2 full-rate ops per Lagarde's model). Unity's `FastSign(s)` returns +-1 through `CopySign(1, s)` and treats -0 as +0 by default, whereas HLSL `sign()` returns 0 for 0.
- Mechanism: `sign` must produce three results (-1, 0, 1) and handle NaN; a select is one compare plus one cndmask.
- Conditions: use `sign` only when the 0 case matters; most flips (`n * sign(d)`) want +-1.
- Applies to: GCN stated; principle general; all APIs; all stages
- Unity 6.7: available as is (`FastSign`, `CopySign` in Core RP `Common.hlsl`)
- Implementation: `float s = FastSign(d);` or `n = d >= 0 ? n : -n;`
- Correctness: `n * sign(d)` zeroes `n` when d is exactly 0, a common source of black pixels.
- Verify: disassembly instruction count.
- Evidence: E1 (Persson 2014 slide 41; Core RP 17.7.0 `Common.hlsl` FastSign comment; Lagarde cost model)
- Sources: https://www.slideshare.net/DevCentralAMD/lowlevel-shader-optimization-for-nextgen-and-dx11-by-emil-persson
- Overlaps: none.

### NUM-F16: Avoid inverse-trig round trips: build rotations from dot and cross products
- Topics: arithmetic, precision
- Claim: Quilez: aligning one unit vector to another through `axis = normalize(cross(z, d))`, `angle = acos(dot(z, d))`, then `cos(angle)` and `sin(angle)` in a rotation matrix is a wasted round trip; cos is `dot(z, d)`, sin times the axis is `cross(z, d)`, and the matrix needs only `1/(1 + c)`, removing acos, cos, sin, clamp, normalize and sqrt. The same applies to `sin(acos(x))`, which equals `sqrt(1 - x*x)`; for x near 1 compute `1 - x*x` as `(1 - x) * (1 + x)` or from a cross product (F17).
- Mechanism: removes three transcendental or macro sequences and the clamp; the dot and cross products carry the information exactly.
- Conditions: always cheaper and at least as accurate; the remaining singularity is at c = -1 (opposite vectors, 1/(1+c) unbounded), where any single rotation is ill-defined; the page's text places it at identical vectors, which looks like a slip.
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (plain HLSL)
- Implementation: `float3 v = cross(z, d); float c = dot(z, d); float k = 1.0 / (1.0 + c); float3x3 R = float3x3(v.x*v.x*k + c, v.x*v.y*k - v.z, v.x*v.z*k + v.y, v.y*v.x*k + v.z, v.y*v.y*k + c, v.y*v.z*k - v.x, v.z*v.x*k - v.y, v.z*v.y*k + v.x, v.z*v.z*k + c);`
- Correctness: guard c near -1 (pick any perpendicular axis and rotate by pi).
- Verify: compare against the angle-axis version on random unit vectors.
- Evidence: E1 (Quilez article, derivation)
- Sources: https://iquilezles.org/articles/noacos/
- Overlaps: none.

### NUM-F17: `1 - NoH^2` cancels in half; compute `sin^2` as `|cross(n, h)|^2` (Filament's mediump GGX)
- Topics: precision, arithmetic
- Claim: Filament computes `1 - (n.h)^2` as `dot(cross(n, h), cross(n, h))` (Lagrange's identity) in its mediump GGX because `n.h` near 1 has too little precision in half and the subtraction cancels. E2 with random orientations: in half, max relative error of `sin^2` at a 0.05 rad half-angle is 61% for `1 - NoH^2` versus 2.2% for the cross form, and GGX D at perceptual roughness 0.089 is off by 506% versus 4.3%; at 0.01 rad, 2,050% versus 13%. In float32 the direct form reaches 19% error at 0.001 rad, but GGX D stays within 0.6% at roughness 0.089 because the roughness term dominates.
- Mechanism: catastrophic cancellation: the information about a small angle is lost when `n.h` is rounded near 1.
- Conditions: matters for sharp highlights (low roughness) computed in half; costs a cross product (about 6 extra ALU ops); unnecessary in float unless roughness is far below 0.089.
- Applies to: all; all APIs; fragment stage; half (mobile or Uniform precision model)
- Unity 6.7: URP keeps the GGX `d` term and the half vector in float instead (UGS-F09); custom half lighting needs this form
- Implementation: `half3 nxh = cross(n, h); half oneMinusNoH2 = dot(nxh, nxh); half a = NoH * roughness; half k = roughness / (oneMinusNoH2 + a * a); half D = min(k * k * (1.0 / PI), 65504.0);`
- Correctness: clamp the result to 65504 (Filament's `saturateMediump`) to keep inf out of half accumulation.
- Verify: highlight on a smooth sphere on a half-precision device versus desktop.
- Evidence: E1 (Filament section 4.4.1); E2 (CPU emulation, not GPU)
- Sources: https://google.github.io/filament/main/filament.html
- Overlaps: UGS-F09 (URP's float choice for the same cancellation) agrees.

### NUM-F18: fp16 limits that break shaders: squared lengths above 256, UVs of large textures, time, integers above 2048
- Topics: precision, correctness
- Claim: E2 and arithmetic facts for IEEE half: max 65504 (65520 rounds to inf); min normal 6.1e-5; min subnormal 6.0e-8; spacing 9.8e-4 at 1; integers exact only to 2048 (2049 becomes 2048). `dot(v, v)` overflows for |v| >= 256 (255.9^2 = 65472, 256^2 = inf), so `normalize` of a half vector longer than 256 returns 0 (`rsqrt(inf)` = 0) or NaN. UV spacing in [0.5, 1) is 4.9e-4: 0.125 texel on a 256 texture, 1 texel on 2048, 2 texels on 4096. `exp(x)` overflows above 11.09 (`exp2` above 16). Filament adds that denormals can cost performance and caps mediump values with `saturateMediump` = `min(x, 65504)`.
- Mechanism: 10 mantissa bits and 5 exponent bits.
- Conditions: affects only devices and paths that really run 16-bit (mobile `half`, Uniform precision model, native 16-bit variants: HLC-F02, F04); desktop testing hides it.
- Applies to: fp16-capable GPUs; GLES/Vulkan/Metal mediump and min16float paths; all stages
- Unity 6.7: available as is (`half`, `real`, `ClampToFloat16Max` in Core RP)
- Implementation: keep positions, view vectors before normalization, UVs of textures above 1024, time and accumulators in `float`; normalize in float and convert after; clamp half results with `min(x, 65504)` before they are accumulated.
- Correctness: a half view vector from world positions (camera to vertex) exceeds 256 units in most outdoor scenes.
- Verify: Uniform precision model on desktop D3D12-DXC with native 16-bit, or a mobile device; RenderDoc NaN/inf overlay.
- Evidence: E2 (CPU emulation, not GPU); E1 (Filament sections 4.4.1, 4.8.3)
- Sources: https://google.github.io/filament/main/filament.html
- Overlaps: knowledge/rendering-engine/shader-graph-compile-log.md (keep world positions float) agrees and is extended with the concrete thresholds; DSK-F21 agrees.

### NUM-F19: Clamp roughness and denominators for half: perceptual roughness >= 0.089, distance^2 >= 1e-4, `abs(NoV) + 1e-5`
- Topics: precision, correctness
- Claim: Filament clamps mediump perceptual roughness to 0.089 so that roughness^4 (about 6.27e-5) stays above half's min normal 2^-14 and 1/roughness^4 stays finite on GPUs without denormals; it uses `abs(dot(n, v)) + 1e-5` for NoV, clamps punctual-light `distance^2` to at least 1e-4 (lights treated as 1 cm spheres), and clamps cloth `sin^2` to 2^-7 so its fourth power stays positive in fp16. E2 confirms the threshold: r^4 >= 2^-14 requires r >= 0.0884. Unity's URP clamps alpha (roughness^2) to `HALF_MIN_SQRT` = 2^-7 and alpha^2 to `HALF_MIN` (UGS-F09), the same bound expressed one square earlier (perceptual 0.0884).
- Mechanism: underflow to 0 turns `a / b` into inf or NaN; on FTZ hardware even values below 2^-14 vanish.
- Conditions: required for half lighting; in float, 0.045 is Frostbite's analytic-light clamp (Filament notes it is fp32-only and also reduces specular aliasing).
- Applies to: all; all APIs; fragment stage
- Unity 6.7: available as is in URP's BRDF; custom lighting must add it
- Implementation: `perceptualRoughness = max(perceptualRoughness, 0.089); float invD2 = 1.0 / max(dot(L, L), 1e-4); half NoV = abs(dot(n, v)) + 1e-5;`
- Correctness: without them, a mirror-like material on a half device shows black or white speckles.
- Verify: roughness-0 sphere on a half device.
- Evidence: E1 (Filament sections 4.6, 4.8.3, 4.12.1, punctual light attenuation); E2 (threshold arithmetic)
- Sources: https://google.github.io/filament/main/filament.html
- Overlaps: UGS-F09 agrees.

### NUM-F20: Pre-expose light intensities so lighting stays inside fp16 range
- Topics: precision
- Claim: Filament pre-exposes the lights themselves (punctual lights and emissive on the GPU, directional lights and IBL on the CPU) rather than the lighting result, because physical luminance spans about 1e-5 to 1e9 cd/m^2 and sun values exceed half range; inputs stay highp for range and exposure precision, outputs are mediump.
- Mechanism: multiplying by exposure first maps intensities into the [0, 65504] range where half lighting math is safe.
- Conditions: needed when lighting accumulates in half with physical light units (HDRP-style intensities); unnecessary when intensities are artist-scaled near 1 (typical URP).
- Applies to: all; all APIs; fragment stage
- Unity 6.7: HDRP has an exposure system (not checked here); URP: unverified, intensities are usually small
- Implementation: `half3 L = (half3)(lightColor * exposure) * attenuation;` with `exposure` folded into the light constant on the CPU.
- Correctness: overflow to inf in half accumulation turns into NaN in later passes.
- Verify: debug view of accumulated light on a half device with a sun-strength light.
- Evidence: E1 (Filament, pre-exposed lights section, Listing 25)
- Sources: https://google.github.io/filament/main/filament.html
- Overlaps: none.

### NUM-F21: Long-running time: float32 `_Time` loses phase; `frac` before `2*pi` keeps `sin` in range but cannot restore lost bits
- Topics: precision, correctness
- Claim: E2: float32 time spacing is 6.1e-5 s at 1,000 s, 7.8e-3 s at one day and 0.0625 s at one week (half: 0.5 s at 1,000 s, inf above 65,504 s). For `sin(2*pi*f*t)` with f = 3.3 Hz, max error against exact math on the same float32 t: naive `sin(t * 2pi * f)` 2.2e-3 at about 1,000 s, 2.4e-2 at 1e4 s, 0.26 at 1e5 s; `sin(frac(t * f) * 2pi)` 1.3e-3, 1.2e-2 and 7.1e-2: about half the error, because the product `t * f` is itself rounded before `frac`. Emulated `sin` is exact for any argument; GPU `sin` is only specified within [-100 pi, 100 pi] on D3D (HLC-F13), so `frac` wrapping still matters on real hardware.
- Mechanism: a float32 value near T has spacing about T * 2^-23; any product with t inherits it.
- Conditions: effects that run for hours (idle screens, servers, kiosks, long sessions).
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (`_Time`, `_TimeParameters` are float); a wrapped time needs a C# global
- Implementation: C#: `Shader.SetGlobalFloat(id, (float)(Time.timeAsDouble % period));` with `period` a common multiple of the effect periods; shader: `sin(frac(_WrappedTime * f) * 6.2831853)`.
- Correctness: the wrap causes a visible jump unless `period * f` is an integer for every frequency used.
- Verify: set the clock forward (or add a large offset to time in the shader) and watch for stepping.
- Evidence: E2 (CPU emulation, not GPU)
- Sources: this research's emulation; D3D11.3 spec sincos range
- Overlaps: refines HLC-F13 ("frac first" is necessary for GPU accuracy but not sufficient for long sessions).

### NUM-F22: Procedural noise on large world coordinates quantizes: 128 values per unit at 1e5
- Topics: precision, algorithms
- Claim: E2 arithmetic: float32 spacing at magnitude p is 2^(floor(log2 p) - 23): 6.1e-5 at 1e3 (16,384 distinct fractional positions per noise cell), 9.8e-4 at 1e4 (1,024), 7.8e-3 at 1e5 (128), 6.25e-2 at 1e6 (16). Noise evaluated at `worldPos * frequency` steps visibly once `|worldPos * frequency|` reaches about 1e4 to 1e5.
- Mechanism: `frac` and lattice interpolation only see the bits left after the integer part.
- Conditions: large open worlds, high noise frequencies, terrain detail far from the origin.
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is; HDRP uses camera-relative rendering (not checked here), URP world positions are absolute
- Implementation: wrap the coordinate by the noise period before scaling (`p = fmod(worldPos, period)` with period a multiple of the cell size, or pass a CPU-side origin offset); for periodic noise use the tiling period.
- Correctness: wrapping a non-periodic noise creates seams at the wrap boundary.
- Verify: move the camera to 1e5 units and inspect the noise.
- Evidence: E2 (float32 format arithmetic)
- Sources: this research's emulation
- Overlaps: knowledge/authoring/shaders-raymarch-noise.md does not mention coordinate precision; complements it.

### NUM-F23: `pow` is `exp2(y * log2(x))`: NaN at (0,0) and for negative bases; integer powers by multiplication cost less but lose more in half
- Topics: arithmetic, precision, correctness
- Claim: E2 with the DXC lowering: `pow(0, 0)` = NaN, `pow(-2, 2)` = NaN, `pow(0, 3)` = 0. Max relative error of x^64 for x in [0.5, 1): float32 1.4e-6 (exp2/log2) versus 3.0e-6 (6 squarings); half 2.9e-3 versus 1.7e-2: repeated squaring doubles the relative error each step. So multiplication chains are a cost choice (full-rate MADs instead of two quarter-rate ops on GCN), not a precision choice; in half the exp2/log2 form is more accurate when those ops are correctly rounded (unverified on real fp16 hardware). Persson: `pow(color, 2.2)` is not sRGB.
- Mechanism: log2 has an infinite slope at 0; relative error doubles under squaring.
- Conditions: replace `pow(x, 2..5)` with multiplications in ALU-bound float code (compilers may already do so for constant exponents: HLC-F08 notes FXC does and DXC does not); keep `pow` for large exponents in half.
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is; `PositivePow` and `SafePositivePow` in Core RP (UGS-F08) handle the base sign and zero
- Implementation: `float x2 = x * x; float x5 = x2 * x2 * x;` (Schlick); `SafePositivePow(x, e)` for large or variable exponents.
- Correctness: DXC and FXC differ at x = 0 for constant integer exponents (HLC-F08); use `SafePositivePow` or explicit multiplication for bit-stable results.
- Verify: error plot at the precision used; disassembly for `exp`/`log`.
- Evidence: E2 (CPU emulation, not GPU); E1 (Persson 2014 slide 51)
- Sources: https://www.slideshare.net/DevCentralAMD/lowlevel-shader-optimization-for-nextgen-and-dx11-by-emil-persson
- Overlaps: HLC-F08 and UGS-F08 agree.

### NUM-F24: Smooth minimum: polynomial forms are bounded and rigid; the exponential form underflows to inf
- Topics: algorithms, precision, correctness
- Claim: Quilez's smooth-min family: quadratic, cubic, quartic and circular polynomial forms are rigid (exactly `min` outside the blend band) and local; in his current normalization k equals the maximum deviation from `min`. E2 with the unnormalized forms (k = 1) confirms the maximum deviation k/4 (quadratic) and k/6 (cubic) at a = b. The exponential form `-k * log2(exp2(-a/k) + exp2(-b/k))` (associative, not rigid) underflows: both terms become 0 when a/k and b/k exceed 126 in float32 with FTZ or 24 in half, and the result is +inf (E2: half, k = 0.1 already fails at a = 3). Shifting by m = min(a, b), `m - k * log2(exp2((m - a)/k) + exp2((m - b)/k))`, keeps one term at 1 and stayed correct in every case tested.
- Mechanism: exp2 of a large negative number flushes to zero; log2(0) = -inf.
- Conditions: raymarching SDF scenes (an inf distance ends the march at the far plane); polynomial forms cost a few MADs and no transcendental.
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (plain HLSL; MIT licence on Quilez's Shadertoy code is not stated on the article page, so write your own)
- Implementation: `float SminQuad(float a, float b, float k){ k *= 4.0; float h = max(k - abs(a - b), 0.0) / k; return min(a, b) - h * h * k * 0.25; }`
- Correctness: smooth-min results are not exact distance bounds; step sizes may need a safety factor (F27).
- Verify: plot the blended SDF along a line through the blend region at the precision used.
- Evidence: E1 (Quilez article table and formulas); E2 (CPU emulation, not GPU)
- Sources: https://iquilezles.org/articles/smin/
- Overlaps: none.

### NUM-F25: Analytic noise derivatives reuse the lattice work; Quilez puts finite differences at about 5x the cost
- Topics: algorithms, arithmetic
- Claim: Quilez's `noised()` returns value noise and its gradient from the same 8 corner hashes and interpolation weights `u` and `du`; he states central differences are about 5 times slower and less accurate. The quintic fade `6x^5 - 15x^4 + 10x^3` (derivative `30x^2(x - 1)^2`) gives continuous second derivatives; the cubic `3x^2 - 2x^3` shows creases in derivative-based shading. Summing octave derivatives and damping amplitude by `1/(1 + |d|^2)` gives erosion-like terrain.
- Mechanism: the gradient is a linear combination of terms already computed for the value.
- Conditions: helps whenever a normal or slope is needed from procedural noise (terrain, bump, raymarched heightfields); 3D central differences need 6 extra noise evaluations, forward differences 3.
- Applies to: all; all APIs; all stages
- Unity 6.7: needs equivalent: Shader Graph noise nodes return only values; write a Custom Function
- Implementation: return `float4(value, dvalue_dx, dvalue_dy, dvalue_dz)` from one function; chain-rule the frequency (`d *= freq`) per octave.
- Correctness: derivative of a fade applied after `abs()` (ridged noise) is discontinuous; handle per Quilez's note.
- Verify: compare against central differences in a debug view; GPU timing.
- Evidence: E1 (Quilez article; the 5x is his statement, no hardware given)
- Sources: https://iquilezles.org/articles/morenoise/
- Overlaps: knowledge/authoring/shaders-raymarch-noise.md (fBm) does not cover derivatives; complements it.

### NUM-F26: SDF normals: 4-tap tetrahedron, epsilon scaled with distance, and a non-unrolled loop for compile time
- Topics: algorithms, compilation-variants
- Claim: Quilez: central differences need 6 SDF evaluations, forward differences 4 (3 if f(p) is assumed 0, which is inexact), the tetrahedron technique 4 without directional bias. The epsilon should follow the pixel footprint (proportional to ray distance t), which also band-limits detail; a constant 0.001 gives worse distant normals. Some compilers inline all four SDF calls; for long SDFs this can exceed instruction limits or crash compilers (WebGL); a loop with a bound the compiler cannot know (his `ZERO = min(frame, 0)`) prevents unrolling and "significantly" reduces compile time.
- Mechanism: one SDF body in the code instead of four reduces code size, compile time and instruction-cache pressure.
- Conditions: long SDFs; for short SDFs inlining is fine.
- Applies to: all; all APIs; fragment and compute
- Unity 6.7: available as is; FXC honours `[loop]` (`UNITY_LOOP`); whether the driver keeps the loop is driver-dependent (HLC-F24)
- Implementation: `static const float3 kTet[4] = { float3(1,-1,-1), float3(-1,-1,1), float3(-1,1,-1), float3(1,1,1) }; float3 n = 0; UNITY_LOOP for (int i = _Zero; i < 4; i++) n += kTet[i] * Map(p + kTet[i] * h); n = normalize(n);` with `h = t * pixelAngle` and `_Zero` a uniform set to 0.
- Correctness: too small an epsilon amplifies float error in the SDF; too large blurs detail.
- Verify: compile-time and instruction count with and without the loop (Compile and show code).
- Evidence: E1 (Quilez article); E0 for the Unity compile-time effect
- Sources: https://iquilezles.org/articles/normalsSDF/
- Overlaps: none.

### NUM-F27: Sphere tracing: distance-scaled hit epsilon, step caps, explicit LOD sampling, and safe over-relaxation
- Topics: algorithms, control-flow, correctness
- Claim: Quilez scales the hit test and normal epsilon with the pixel footprint (F26) and, for heightfield terrain whose distance bound is not exact, makes the step smaller where the slope is larger (Lipschitz bound). Keinert et al. (STAG 2014, abstract only, full text not retrieved) describe an over-relaxed sphere tracing that remains safe through a fallback, a faster test for convex objects and a screen-space fallback when tracing does not converge. Inside a per-pixel loop with early exit, implicit-LOD sampling has undefined derivatives (HLC-F17): use `SampleLevel`/`SAMPLE_TEXTURE3D_LOD`.
- Mechanism: per-pixel loops diverge; a wave runs as long as its slowest lane, so step count caps and early exit together set the cost.
- Conditions: the distance bound must not overestimate (smooth-min blends, domain warps and non-uniform scales do), else the ray skips thin features; scale the step by a factor below 1 where it does.
- Applies to: all; all APIs; fragment and compute
- Unity 6.7: available as is (`UNITY_LOOP`, `SAMPLE_TEXTURE3D_LOD`)
- Implementation: `UNITY_LOOP for (int i = 0; i < MAX_STEPS && t < tMax; i++) { float d = Map(ro + rd * t); if (d < t * pixelAngle) break; t += d * stepScale; }`
- Correctness: an inf or NaN distance (F24) ends the loop at once or never; clamp `d`.
- Verify: heat-map of iteration count per pixel; compare with a reference at stepScale 0.5.
- Evidence: E1 (Quilez articles; Keinert et al. abstract via search listing); E0 for any speed-up figure (none recorded)
- Sources: https://iquilezles.org/articles/normalsSDF/ ; https://iquilezles.org/articles/raymarchingdf/ ; https://doi.org/10.2312/stag.20141233
- Overlaps: knowledge/authoring/shaders-raymarch-noise.md uses a fixed-step loop with implicit-LOD sampling and no early exit: valid as written (HLC-F17 note); adding early exit needs the LOD form.

### NUM-F28: Pixel shaders run in 2x2 quads: small triangles waste 25-75% of edge-quad work, and derivatives come from neighbours
- Topics: gpu-architecture, shader-stages, correctness
- Claim: Giesen: pixels are shaded in 2x2 quads so derivatives (texture LOD, `ddx`/`ddy`) can be formed by differencing neighbours; all four pixels of a touched quad are shaded, including "helper pixels" outside the triangle; for quads on triangle edges 25-75% of the work is wasted, and for small triangles most shaded pixels are helpers. A `discard` ends work early only if every pixel in the batch is discarded. HLC-F17 lists the D3D rules: wave ops are undefined on helper lanes, quad ops read them.
- Mechanism: derivative hardware needs all four lanes alive; the rasterizer cannot merge quads across triangles under current API rules.
- Conditions: dense meshes far from the camera (sub-pixel triangles), thin geometry (grass, wires) multiply fragment cost; LODs and impostors reduce it.
- Applies to: all desktop and mobile GPUs (quad shading is universal); all APIs; fragment stage
- Unity 6.7: n/a (hardware); LOD Group and mesh simplification are the levers
- Implementation: compute derivatives (`ddx`, `fwidth`) and implicit-LOD samples before any `discard` or divergent branch; inside divergent flow use `SampleGrad` with derivatives taken outside.
- Correctness: after a `discard`, helper lanes still run, so derivative math stays defined only if taken before the divergent part.
- Verify: GPU quad overdraw or helper-lane counters (PRF domain); RenderDoc overdraw.
- Evidence: E1 (Giesen part 8, 2011; architecture description, not a measurement)
- Sources: https://fgiesen.wordpress.com/2011/07/10/a-trip-through-the-graphics-pipeline-2011-part-8/
- Overlaps: none found for quad overshading in knowledge/; HLC-F17 agrees.

### NUM-F29: Shader depth output disables early Z entirely; discard and alpha-to-coverage only restrict early Z writes
- Topics: shader-stages, gpu-architecture
- Claim: Giesen: writing depth from the pixel shader is the only case that prevents early Z testing altogether; `discard`, alpha test and alpha-to-coverage can still test early but must defer Z/stencil writes; DX11 adds forced early Z and conservative depth output so depth-writing shaders keep early rejection. Hierarchical Z stores per-tile max (or min) depth, works conservatively, and is turned off until the next clear if the depth test direction flips mid-frame.
- Mechanism: early writes would be wrong if the shader later kills the pixel or changes its depth.
- Conditions: desktop immediate-mode GPUs (2011 description); tile-based GPUs with hidden-surface removal behave differently (MOB domain).
- Applies to: desktop GPUs; D3D11+ concepts, other APIs have equivalents; fragment stage
- Unity 6.7: `SV_DepthGreaterEqual`/`SV_DepthLessEqual` conservative depth semantics are HLSL SM5 features; Unity support not verified here (U67 domain)
- Implementation: avoid `SV_Depth` output in opaque shaders; if needed, prefer a conservative depth semantic where the platform supports it; do not flip `ZTest` direction mid-frame.
- Correctness: n/a (performance only).
- Verify: GPU counters for early-Z rejection (PRF).
- Evidence: E1 (Giesen part 7, 2011)
- Sources: https://fgiesen.wordpress.com/2011/07/08/a-trip-through-the-graphics-pipeline-2011-part-7/
- Overlaps: knowledge/authoring/shaders-recipes.md ("Alpha clip disables early depth rejection on tile-based mobile GPUs") is consistent for tile-based HSR; on immediate-mode GPUs Giesen says early testing survives and only early writes are lost.

### NUM-F30: Default fast-math division is `rcp` then multiply; IEEE-accurate division costs extra fix-up instructions
- Topics: arithmetic, correctness
- Claim: Drobot's GCN listings: without IEEE-strict mode, `x / y` compiles to `v_rcp_f32` plus `v_mul_f32` (the reciprocal "might produce NaN" and denormals, QNaN and division by zero are not handled; transcendentals about 1 ulp); an IEEE-safe fast variant adds a `med3` clamp to scrub NaN; an accurate variant adds `v_div_fixup`, and with denormal support `v_div_scale`/`v_div_fmas` plus wait states. Persson: explicit `x * rcp(y)` is cheaper than `a / b` for doubles too, and 0.5-ulp division is much more expensive.
- Mechanism: GPUs have no divider; division is reciprocal plus multiply, optionally refined.
- Conditions: hoist reciprocals of uniforms to the CPU (pass `1/w`); in loops divide once and multiply.
- Applies to: GCN listings; D3D allows divide as `x * rcp(y)` (HLC-F13); all stages
- Unity 6.7: available as is
- Implementation: `float invW = _InvWidth; float u = x * invW;` instead of `x / _Width`.
- Correctness: `x / y` and `x * rcp(y)` can differ by a few ulp; do not use either for exact integer reconstruction (`floor(i / 3.0)` may round below an integer; add 0.5 or use integer ops).
- Verify: disassembly.
- Evidence: E1 (Drobot slides, bonus "IEEE Strict vs Non-Strict"; Persson 2014 slides 38-39)
- Sources: https://michaldrobot.com/wp-content/uploads/2014/05/gcn_alu_opt_digitaldragons2014.pdf ; https://www.slideshare.net/DevCentralAMD/lowlevel-shader-optimization-for-nextgen-and-dx11-by-emil-persson
- Overlaps: HLC-F13 agrees.

### NUM-F31: Reconstructing z = sqrt(1 - x^2 - y^2) loses precision near the equator; Drobot's major-axis store cut large errors from 5.4% to 0.022% of normals
- Topics: precision, memory-layout
- Claim: Drobot: storing x and y of a unit normal and rebuilding z makes z's error grow without bound as z approaches 0 (derivative of sqrt(1 - r^2) at r = 1); with 7-bit SNORM x, y plus a sign bit, 5.4% of normals had an error above 1/1024; storing the two smallest components and a 2.5-bit axis/sign index (using `v_cubeid`/`v_cubema`, full rate on GCN) dropped that to 0.022%. Unity's `Packing.hlsl` prefers octahedral encoding (UGS-F14), which also avoids the equator problem.
- Mechanism: catastrophic loss in `1 - x^2 - y^2` when x^2 + y^2 is near 1.
- Conditions: any two-channel normal storage (G-buffer, BC5 normal maps reconstruct z this way but only for tangent-space normals with z >= 0, where the loss is near grazing tangents).
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is: octahedral packers in Core RP `Packing.hlsl`
- Implementation: prefer `PackNormalOctQuadEncode`/`UnpackNormalOctQuadEncode` over storing xy and rebuilding z for world-space normals.
- Correctness: clamp `1 - dot(xy, xy)` at 0 before `sqrt` (quantization can push it negative: NaN).
- Verify: error heat-map of reconstructed normals.
- Evidence: E1 (Drobot slides "Normal Storage Precision", his measurement, hardware not relevant)
- Sources: https://michaldrobot.com/wp-content/uploads/2014/05/gcn_alu_opt_digitaldragons2014.pdf
- Overlaps: UGS-F14 agrees.

### NUM-F32: Replace math with a lookup texture only when the shader is ALU-bound and the table stays in cache
- Topics: arithmetic, texture-sampling, memory-layout
- Claim: Aaltonen (2025): NVIDIA and AMD recently doubled ALU rates and "most shaders today are not ALU bound"; GPU memory loads are slow relative to ALU, and wide raw loads beat texel loads in throughput and registers. DSK-F22: a table lookup trades ALU for memory and can lose when bandwidth-bound. Persson 2014: prefer `Load` over `Sample` when filtering is not needed. Lagarde's cost model treats VGPR count as more important than instruction count; a texture fetch also holds registers while it waits.
- Mechanism: a LUT replaces a few full-rate MADs or one quarter-rate op with a texture instruction whose latency must be hidden by other waves.
- Conditions: helps for genuinely expensive functions (multi-term BRDF integrals, scattering tables, 2D functions of two smooth parameters) on ALU-bound shaders; hurts for short polynomials or single transcendentals, on bandwidth-bound passes, and when the LUT lookup depends on a prior fetch (dependent read).
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (Texture2D LUTs; Unity's own pre-integrated FGD/DFG tables in Core RP/HDRP are examples of the "expensive function" case, not checked here)
- Implementation: keep `FastACos`-class approximations in ALU; bake only functions that cost tens of instructions, at the smallest resolution that meets the error target, sampled with `SampleLevel(..., 0)` or `Load`.
- Correctness: LUT resolution and bilinear filtering add their own error; measure it like an approximation (F11).
- Verify: GPU capture: ALU vs texture-unit utilization before and after (PRF domain).
- Evidence: E1 (Aaltonen post; Persson 2014 slide 42; Lagarde cost-model notes); E0 for the general crossover (no measurement)
- Sources: https://www.sebastianaaltonen.com/blog/no-graphics-api/ ; https://www.slideshare.net/DevCentralAMD/lowlevel-shader-optimization-for-nextgen-and-dx11-by-emil-persson
- Overlaps: knowledge/rendering-engine/gpu-load.md ("avoid per-pixel recomputation (do it per vertex or via a LUT where possible)") states a condition-free rule; these sources make it conditional on the shader being ALU-bound. Flag for the coordinator.

### NUM-F33: Moving math to the vertex shader is not free: interpolation costs ALU per float
- Topics: shader-stages, arithmetic
- Claim: Persson 2014 (GCN): attribute interpolation is done by the pixel shader at 2 ALU per float (`nointerpolation` 1 ALU), packing varyings "does nothing" on GCN, `SV_Position` comes preloaded, and an FP32-to-FP16 conversion costs 1 ALU per 2 floats. So moving a computation that is cheaper than about 2 ALU per output component from the pixel to the vertex shader saves nothing on GCN, and adds a varying.
- Mechanism: GCN reads vertex attributes from LDS and interpolates with barycentrics in the pixel shader (Drobot's "manual interpolation" slides say the same).
- Conditions: per-vertex work pays when the per-pixel computation is long (lighting terms, several transcendentals) and varies linearly enough across the triangle; it loses for one or two MADs, and on dense meshes where vertices approach pixels.
- Applies to: AMD GCN (stated); other GPUs interpolate in fixed-function or similar ways (not verified here); all APIs; vertex and fragment stages
- Unity 6.7: available as is (`nointerpolation` modifier in HLSL; Shader Graph custom interpolators, which pack into float vectors: UGS-F25)
- Implementation: keep short math per pixel; pass `nointerpolation` for flat per-triangle values.
- Correctness: per-vertex results interpolate linearly; non-linear functions (normalize, pow, specular) differ visibly from per-pixel evaluation.
- Verify: RGA ISA counts of `v_interp_*` instructions; GPU timing.
- Evidence: E1 (Persson 2014 slides 11, 17, 18; Drobot 2014 interpolation slides)
- Sources: https://www.slideshare.net/DevCentralAMD/lowlevel-shader-optimization-for-nextgen-and-dx11-by-emil-persson ; https://michaldrobot.com/wp-content/uploads/2014/05/gcn_alu_opt_digitaldragons2014.pdf
- Overlaps: knowledge/rendering-engine/gpu-load.md "do it per vertex": conditional, same flag as F32.

### NUM-F34: Manual UNORM quantization must round: `uint(x * 255)` truncates with -0.5 LSB bias
- Topics: precision, memory-layout, correctness
- Claim: D3D11.3 §3.2.3.6: the hardware FLOAT to UNORM conversion (render target or typed UAV write) clamps (NaN to 0), scales by 2^n - 1, adds 0.5 and truncates, with 0.6 ULP tolerance; but shader `ftou`/`ftoi` (the `uint()` cast) always rounds toward zero (§22.13.4). E2: packing with `uint(x * 255)` gives max error 1.0 LSB and mean bias -0.5 LSB, and only x = 1.0 reaches 255 (0.99999994 gives 254); `uint(x * 255 + 0.5)` gives 0.5 LSB max and no bias.
- Mechanism: the cast truncates; the hardware format conversion rounds.
- Conditions: any manual bit packing (`PackFloatToR8G8B8`-style code, G-buffer packing into `uint`, compute writes to `RWByteAddressBuffer`), and any comparison of manually packed data with hardware-converted data.
- Applies to: all; D3D documented, `uint()` truncation is C semantics on every API; all stages
- Unity 6.7: available as is; Core RP `Packing.hlsl` packers (UGS-F14) should be preferred over hand-written ones (their rounding not re-checked here)
- Implementation: `uint q = (uint)(saturate(x) * 255.0 + 0.5);` and unpack with `q * (1.0 / 255.0)`.
- Correctness: `saturate` first: NaN becomes 0 on D3D and negative inputs would wrap; values above 1 would overflow into the next field.
- Verify: round-trip all 256 codes through pack and unpack in a test compute shader.
- Evidence: E1 (D3D11.3 spec §3.2.3.6, §22.13.4); E2 (CPU emulation, not GPU)
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm
- Overlaps: HLC-F30 (f32tof16 packing) does not cover UNORM rounding; complements it.

### NUM-F35: Coarse vs fine derivatives, and Unity's quad-read fallback built on `ddx_fine`
- Topics: shader-stages, wave-ops, precision
- Claim: D3D11.3: `deriv_rtx_coarse` computes one x/y derivative pair per 2x2 quad, with vendor-chosen rows and columns; `deriv_rtx_fine` gives each pixel the delta of its own row and column; the quad alignment over a primitive is unspecified. Microsoft's `ddx` page does not say whether plain `ddx` is coarse or fine. Core RP `Common.hlsl` emulates `QuadReadAcrossX/Y/Diagonal` without SM6 quad intrinsics as `value - ddx_fine(value) * (+-1)`. E2: that reconstruction is exact for 83% of same-magnitude [0,1) pairs and has error up to about 1.2e-7 times the larger magnitude; for a value near 1 next to one near 1e4 it is almost never exact (error up to 7e-4 absolute). Integer-valued floats below 2^24 come back exactly.
- Mechanism: `a + (b - a)` rounds once in the subtraction and once in the addition.
- Conditions: the fallback is a cheap neighbour exchange for pixel shaders on targets without wave/quad intrinsics; use it for similar-magnitude data or integer IDs; it needs all four quad lanes and uniform control flow, like any derivative (F28).
- Applies to: all GPUs; SM5 `ddx_fine` (D3D11+, Vulkan, Metal equivalents); pixel stage only
- Unity 6.7: available as is (`QuadReadAcrossX` etc. in Core RP `Common.hlsl`, native on platforms defining `INTRINSIC_QUAD_SHUFFLE`)
- Implementation: `float n = QuadReadAcrossX(v, uint2(positionCS.xy));` in uniform flow, before any `discard`.
- Correctness: use `ddx_fine` when the result must belong to the current pixel's row (edge detection, quad exchange); `ddx_coarse` or plain `ddx` may use another row.
- Verify: debug view comparing the exchanged value with a neighbour fetched from a full-screen buffer.
- Evidence: E1 (D3D11.3 spec deriv_rtx_coarse/fine; Microsoft Learn ddx, updated 2024-11-19; Core RP 17.7.0 `Common.hlsl` lines 525-542); E2 (CPU emulation of the arithmetic, not GPU)
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm ; https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-ddx
- Overlaps: HLC-F17 (helper lanes and quad ops) agrees.

### NUM-F36: Shader Graph's noise hashes (`Hash_Tchou_*`) are cheap but weakly mixed, reach 1.0, and collide in half above 2048
- Topics: algorithms, precision, shader-graph
- Claim: Core RP `Hashes.hlsl` `Hash_Tchou_2_1_uint` (comment "~6 alu (2 mul)") is used by Shader Graph's Gradient Noise, Simple Noise and Voronoi nodes. E2 avalanche on the 24 bits the float wrappers keep: mean flip probability 0.38-0.40 (ideal 0.5), and some input/output bit pairs never or always flip, even for low input bits (pcg: 0.500, worst 0.08). The float wrappers return `(r >> 8) / 0xFFFFFF`, so 1.0 is reachable (once per 2^24 calls). The Gradient Noise node computes `p = UV * Scale`, `floor(p)` and `frac(p)` in `$precision`; in real half, `frac(p)` has only 16 positions per cell at p >= 64, 2 at p >= 512 and none at p >= 1024 (the noise turns constant), and the `_half` hash wrappers see only every second integer above 2048 (E2: 1,025 distinct of 2,048 in [2048, 4096)).
- Mechanism: one multiply-xorshift-multiply round; half has 11 significant bits.
- Conditions: adequate for decorrelated noise gradients at small coordinates, where Unity chose speed; not for statistically sensitive sampling (stochastic effects, Monte Carlo); in half, keep `UV * Scale` well below 64 or switch the node to Single.
- Applies to: all; all APIs; all stages
- Unity 6.7: available as is (Shader Graph noise nodes; Graph precision Half selects the `_half` wrapper on mobile: UGS-F22)
- Implementation: set noise nodes (or the graph) to Single precision when UV times Scale can exceed about 64 on half devices; for quality-critical randomness use a Custom Function with pcg (F07).
- Correctness: same [0,1] caveat as F06 if the value indexes an array.
- Verify: noise at UV x scale above 2048 on a half device; histogram test.
- Evidence: E2 (CPU integer emulation; bit-exact on GPUs); E1 (source and node usage)
- Sources: Core RP 17.7.0 `ShaderLibrary/Hashes.hlsl`; com.unity.shadergraph 17.7.0 `Editor/Data/Nodes/Procedural/Noise/GradientNoiseNode.cs` (lines 83-102), `SimpleNoiseNode.cs`, `VoronoiNode.cs`
- Overlaps: refines UGS-F29 (lists the op count, not the quality); knowledge/authoring/shaders-water-refraction.md and shaders-raymarch-noise.md use these nodes without precision notes.

## Rejected
- "Polynomial approximations are always faster than the intrinsic": rejected. Lagarde's own counts show `atan` native at 23 instructions versus 14-16 for approximations, a modest gain, and Aaltonen states most shaders are not ALU-bound; gains exist only when a capture shows ALU or SFU limits (F13).
- Drobot header error figures for `fastRcpNR0-2` and `fastSqrtNR0` (< 0.4%, < 0.02%, < 5e-5%, < 0.7%): rejected as maximum bounds; E2 measured maxima 6-13x larger (F10). The rsqrt figures stand.
- Drobot `atanFast4` "about 7e-5 rad": rejected; E2 1.5e-3 (F11), also flagged by Lagarde.
- Unity `FastATanPos` comment "max absolute error 1.3x10^-3": kept only as approximate; E2 1.35e-3, Lagarde's table 1.4e-3 (F03).
- "frac(t * f) fixes long-running time precision" (HLC-F13 implementation line read as a full fix): partially rejected; it keeps `sin` inside the specified range but does not recover bits lost in `t * f` (F21).
- "Repeated squaring is more precise than pow": rejected for half; E2 shows the opposite at y = 64 (F23); keep the cost argument only.
- Persson 2013 deck contents beyond its recap in the 2014 deck: not used, the host serves a bot-check page and it was not opened.

## Open questions
- Real fp16 hardware rounding of `exp2`/`log2`/`rcp`: the half results above assume correctly rounded transcendentals; the error of a GPU's fp16 SFU is not documented in the sources read.
- Do current FXC/DXC plus drivers already share one `rsqrt` between `length` and `normalize` (F12)? Needs RGA or vendor disassembly.
- Does HLSLcc or DXC-SPIR-V preserve `-0` semantics and NaN for `FastAtan2` on Vulkan/Metal, or does fast math fold them (F03)?
- How much do integer hashes cost on GCN/RDNA where 32-bit integer multiply is slower than float FMA, versus the GTX 1080 ranking in JCGT (F07)?
- Horner versus Estrin evaluation for degree 4+ polynomials: no source read gives GPU data; latency hiding by many waves likely makes the dependency chain irrelevant except at low occupancy (E0).
- Is Unity's `InterleavedGradientNoise` precise enough for large `frameCount` offsets (`pixCoord += frameCount * float2(2.083, 4.867)`), or is the frame index wrapped by the caller? Not checked.

## Discovered sources
- Keinert et al., Enhanced Sphere Tracing, STAG 2014: https://doi.org/10.2312/stag.20141233 (over-relaxation with safe fallback; full text behind bot protection on the authors' site, 403 on the Eurographics library)
- Keinert et al., Improved Ray Casting of Procedural Distance Bounds, Journal of Graphics Tools 17(4), 2015: https://doi.org/10.1080/2165347X.2015.1033069 (evaluation of over-relaxation variants)
- O'Neill, PCG: A Family of Simple Fast Space-Efficient Statistically Good Algorithms for Random Number Generation, 2014: https://www.pcg-random.org/ (origin of pcg_hash)
- Jimenez, Next Generation Post Processing in Call of Duty: Advanced Warfare, SIGGRAPH 2014: http://advances.realtimerendering.com/s2014/index.html (interleaved gradient noise used by Unity)
- JCGT supplemental document with code for all 100+ hashes: https://jcgt.org/published/0009/03/02/ (not read; xxhash32, iqint variants)
