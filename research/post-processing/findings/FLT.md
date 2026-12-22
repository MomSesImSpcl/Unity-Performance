# FLT: filtering, blur, downsampling and upsampling

## Sources reviewed
- Daniel Rákos, Efficient Gaussian blur with linear sampling: https://www.rastergrid.com/blog/2010/09/efficient-gaussian-blur-with-linear-sampling/ (retrieved 2026-12-22; revision posted 2010-09-07, updated 2021-01-26; licence all rights reserved, no code licence; status done)
- AMD FidelityFX Blur 1.1 manual: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/blur/ (retrieved 2026-12-22; revision Blur 1.1; licence not stated on page; status done)
- AMD FidelityFX SDK source, blur and SPD headers: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/tree/c6efa6bf7f2027b3ec94f28578bb5965eabb9e55/sdk/include/FidelityFX/gpu (retrieved 2026-12-22; revision v1.1.4, c6efa6b; licence MIT; status done for `blur/ffx_blur.h`, `blur/ffx_blur_callbacks_hlsl.h`, `spd/ffx_spd.h`, `spd/ffx_spd_downsample.h`, `spd/ffx_spd_callbacks_hlsl.h`)
- AMD FidelityFX SPD 2.2 manual and product page: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/single-pass-downsampler/ , https://gpuopen.com/fidelityfx-spd/ (retrieved 2026-12-22; revision SPD 2.2 manual, SDK v1.1.4 page; licence not stated on pages; status done)
- Intel, An Investigation of Fast Real-Time GPU-Based Image Blur Algorithms: https://www.intel.com/content/www/us/en/developer/articles/technical/an-investigation-of-fast-real-time-gpu-based-image-blur-algorithms.html (retrieved 2026-12-22; revision updated 2014-07-15; licence not stated; status done; figures are in images, only the text was read)
- Alexander Christensen, LearnOpenGL Physically Based Bloom: https://learnopengl.com/Guest-Articles/2022/Phys.-Based-Bloom (retrieved 2026-12-22; revision 2022 guest article; licence not stated on page; status done)
- Jorge Jimenez, Next Generation Post Processing in Call of Duty: Advanced Warfare, SIGGRAPH 2014 Advances course, deck v18: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx (retrieved 2026-12-22 by HTTP range reads of the slide and note XML only, 300 parts, into a new scratchpad folder; nothing executed; revision v18; licence not stated, © Jorge Jimenez / Activision; status done for bloom, fireflies, DoF half-res and temporal dithering)
- D3D11.3 functional specification: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm (retrieved 2026-12-22; revision archive; licence not stated; status partial: texture sampling precision, float formats)
- Vulkan specification, limits chapter source: https://raw.githubusercontent.com/KhronosGroup/Vulkan-Docs/main/chapters/limits.adoc (retrieved 2026-12-22; revision main; licence CC BY 4.0; status partial: subTexelPrecisionBits)
- URP 17.7.0 (sha1 247aa70): `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/` Shaders/PostProcessing/Bloom.shader, Runtime/Passes/PostProcess/BloomPostProcessPass.cs, Runtime/MipGen/MipGenerator.cs, Runtime/MipGen/Shaders/ColorPyramidPS.hlsl, ColorPyramid.compute, ShaderLibrary/SSAO.hlsl, Runtime/RendererFeatures/Fog/Passes/ScreenSpaceMultipleScatteringPass.cs (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done for the parts cited)
- Core RP 17.7.0 (sha1 a871c69): `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Filtering.hlsl` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done)

Web pages were read through a summarizing fetch tool; recheck exact figures before quoting. Theoretical traffic
in this file assumes each texel crosses DRAM once per pass (perfect cache reuse inside a pass) and no framebuffer
compression: it is a lower bound labelled theory, not a measurement.

## Findings

### FLT-F01: Separable kernels turn N² taps into 2N taps but add one full intermediate round trip per blur
- Topics: filtering, bloom-blur, bandwidth
- Claim: a 2D Gaussian is the product of two 1D Gaussians, so an NxN blur runs as a horizontal then a vertical pass of N taps each. RasterGrid's arithmetic at 1024²: 33x33 non-separable is about 1.14 billion fetches, separable about 69 million.
- Mechanism: fetches per pixel fall from N² to 2N; the price is a second full-screen pass that writes and rereads an intermediate texture. Theory per blur at full resolution: 2 passes x (read b + write b) = 4b bytes per pixel, b = bytes per texel. RGBA16F (b = 8): 1080p 66.4 MB, 1440p 118 MB, 4K 265 MB, 2400x1080 phone 82.9 MB; B10G11R11 halves it; half resolution quarters it.
- Conditions: always cheaper in fetches for N ≥ 3. On tile-based GPUs each pass is a full store and reload, so for small kernels (3x3, a single 4-tap bilinear tent, F07) one 2D pass can beat two 1D passes in DRAM traffic. Bilateral weights are not separable (F26).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in for URP Gaussian bloom (H pass that also downsamples, then V pass; URS-F08) and the color pyramid; custom passes need their own two Render Graph raster passes.
- Implementation: H pass writes a temp texture of the same size and format; V pass reads it. Fold the 2x downsample into the H pass (URP does) to halve the H pass output.
- Verify: Frame Debugger pass count; captured bytes per pass against 2·b·pixels.
- Evidence: E0 (theory traffic) and E2 (RasterGrid fetch arithmetic)
- Sources: https://www.rastergrid.com/blog/2010/09/efficient-gaussian-blur-with-linear-sampling/
- Overlaps: none in knowledge/; ARC domain may carry the general bytes-per-pixel tables.

### FLT-F02: Bilinear pairing: a symmetric N-tap kernel needs (N+1)/2 fetches per pass
- Topics: filtering, bloom-blur
- Claim: two adjacent texels i, i+1 with weights w1, w2 are read by one bilinear fetch with weight w = w1 + w2 at offset o = (o1·w1 + o2·w2)/(w1 + w2). RasterGrid: the 9-tap binomial kernel becomes 5 fetches at offsets 0, ±1.3846153846, ±3.2307692308 with weights 0.2270270270, 0.3162162162, 0.0702702703; measured about 60% faster than discrete sampling on a Radeon HD 5770 (OpenGL, resolution not stated), roughly the fetch ratio.
- Mechanism: the texture unit's 2-texel lerp does the multiply-add for free. Derived count (theory): for N = 2r+1, keep the center as its own tap when r is even, split the center weight half to each side when r is odd; both give r+1 = (N+1)/2 fetches. Intel's 7x7 kernel takes 4 fetches (offsets ±0.53805, ±2.06278, weights 0.44908, 0.05092, no center tap), which URP's SSAO Medium blur copies.
- Conditions: helps when the pass is texture-fetch bound; no gain when bandwidth bound (same texels cross DRAM). Accuracy limits: F03.
- Applies to: all pipelines; all GPUs; all APIs; filterable formats only.
- Unity 6.7: built in where Unity uses it: URP bloom V pass (5 fetches, URS-F08), ColorPyramidPS (9-tap binomial 1-8-28-56-70 /256 in 5 fetches), SSAO Bilateral (5) and Gaussian (4). Custom passes: compute offsets and weights on the CPU or as constants.
- Implementation: `float o = (o1*w1 + o2*w2) / (w1 + w2); float w = w1 + w2;` per pair, `SAMPLE_TEXTURE2D_LOD(tex, sampler_LinearClamp, uv ± o*texel, 0) * w`.
- Verify: image diff against the discrete kernel; texture-unit counters.
- Evidence: E2 (RasterGrid measurement; Intel article) and E4 (URP 17.7.0 Bloom.shader, ColorPyramidPS.hlsl:38-56, SSAO.hlsl:456-570)
- Sources: https://www.rastergrid.com/blog/2010/09/efficient-gaussian-blur-with-linear-sampling/ ; https://www.intel.com/content/www/us/en/developer/articles/technical/an-investigation-of-fast-real-time-gpu-based-image-blur-algorithms.html ; URP 17.7.0 paths above
- Overlaps: shaders/texture-sampling.md (Gather for one-channel 2x2) agrees and does not cover pairing; URS-F08 lists URP's taps.

### FLT-F03: Bilinear pairing accuracy is bounded by sub-texel precision, positive weights and filterable formats
- Topics: filtering, formats, platform
- Claim: hardware snaps the bilinear fraction to a fixed grid: D3D11 requires at least 8 bits (256 steps; D3D10 required 6), Vulkan core requires only 4 bits of `subTexelPrecisionBits` (16 steps), Roadmap 2022 and Vulkan 1.4 profiles require 8. RasterGrid notes the paired result matches discrete sampling only up to the filter's rounding.
- Mechanism: the merged offset fraction w2/(w1+w2) is quantized, so each pair's weight split is off by up to half a step: 0.2% of the pair weight at 8 bits, 3.1% at 4 bits (theory). The total weight is unchanged, so energy is kept; the error is a slight kernel-shape change. Pairs with weights of opposite sign put the offset outside the two texels, so negative-lobe kernels (sharpen, Lanczos, Catmull-Rom) cannot pair this way. Integer formats do not filter; FP32 linear filtering is optional on GLES and costs 2x on Mali.
- Conditions: harmless for blur on 8-bit-precision hardware; check `subTexelPrecisionBits` before using pairing for exact kernels on Vulkan Android devices (unverified whether any shipping device reports 4). At render-target edges with dynamic resolution or RTHandle padding, a paired tap can read texels outside the viewport: URP clamps UVs to the valid area (`_SrcUvLimits` in ColorPyramidPS, `ClampUVForBilinear` in Bloom.shader), which shifts edge taps slightly.
- Applies to: all pipelines; all GPUs; D3D11+, Vulkan, Metal, GLES 3.
- Unity 6.7: no API exposes the device's sub-texel precision; unverified.
- Implementation: clamp each paired UV to `(viewportSize - 0.5) * texelSize` when sampling a scaled or padded target.
- Verify: image diff paired vs discrete on the target device; vulkaninfo or gpuinfo.org for `subTexelPrecisionBits`.
- Evidence: E1 (D3D11.3 spec §7.18 "at least 8-bits of fractional precision", §"Increased subtexel precision ... from 6 bits to 8 bits"; Vulkan limits table) and E4 (URP 17.7.0 ColorPyramidPS.hlsl:41-49, Bloom.shader:52)
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm ; https://raw.githubusercontent.com/KhronosGroup/Vulkan-Docs/main/chapters/limits.adoc ; URP 17.7.0 paths above
- Overlaps: shaders/texture-sampling.md mentions FP32 filtering cost on Mali: agrees.

### FLT-F04: Pick the tap count from sigma: radius about 3σ, normalize the truncated kernel, add variances for chained blurs
- Topics: filtering, bloom-blur, formats
- Claim: RasterGrid builds weights from binomial rows and drops outer coefficients that a 32-bit color buffer cannot show, renormalizing by the kept sum (4070 instead of 4096); chained blurs equal one blur whose radius is the root of the sum of squares. FidelityFX Blur ships precomputed normalized weights for kernels 3 to 21 at σ 1.6, 2.8 or 4.0 and notes larger σ suits larger kernels.
- Mechanism (theory): binomial row n has σ = √n/2 (row 8, 9 taps: σ 1.41). A Gaussian truncated at ±3σ keeps 99.7% of its mass; at ±2σ, 95.4%, so un-normalized short kernels darken and normalized short kernels look boxy. σ_total² = Σσ_i². A blur of σ texels at half resolution equals 2σ at full resolution, so halving resolution halves the taps for the same look. In HDR, tails matter more: a 1000-nit highlight times a 1e-4 tail weight is still 0.1, so truncation that is invisible in LDR can cut visible halos in bloom.
- Conditions: N ≈ 2⌈3σ⌉+1 is enough; more taps waste fetches, fewer taps truncate. For 8-bit targets tails below 1/255 can go.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: custom; URP's bloom and pyramid kernels are fixed (9-tap binomial).
- Implementation: compute weights on the CPU once (`exp(-x*x/(2σ²))`, normalize over the kept taps), then pair them (F02).
- Verify: sum of weights = 1; image diff against a wide reference kernel on an HDR test card.
- Evidence: E2 (RasterGrid text; FidelityFX v1.1.4 ffx_blur_callbacks_hlsl.h:141-170) and E0 (σ formulas, HDR tail argument)
- Sources: https://www.rastergrid.com/blog/2010/09/efficient-gaussian-blur-with-linear-sampling/ ; FidelityFX-SDK c6efa6b sdk/include/FidelityFX/gpu/blur/ffx_blur_callbacks_hlsl.h
- Overlaps: none.

### FLT-F05: Downsample before blurring: fewer pixels and a narrower kernel multiply; blockiness below about 7x7
- Topics: downsampling, bloom-blur, bandwidth
- Claim: Intel measured a 127x127 Gaussian on a 2560x1600 image on an AMD R9-290X at about 3 ms at full resolution, 0.5 ms for the equivalent 63x63 at half resolution and 0.17 ms at quarter resolution (API OpenGL, kernel separable with linear sampling). It warns that half or quarter buffers can look blocky with small kernels and suggests them from about 7x7 up.
- Mechanism: half resolution has 1/4 of the pixels and needs half the kernel width for the same blur in screen space, so separable fetch work drops about 8x; DRAM traffic per pass drops 4x.
- Conditions: helps any wide blur (bloom, background blur, DoF far field). Hurts small radii: the upsample's bilinear footprint becomes visible (blocks, shimmering edges); use a good upsample filter (F11) or keep small blurs at full resolution.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in for Bloom (Downscale Half or Quarter, `BloomPostProcessPass.CalcBloomResolution`); custom elsewhere.
- Implementation: downsample with a filter that covers the skipped texels (F08, F17), blur at low resolution, upsample with bilinear or 4-tap bicubic.
- Verify: GPU time per pass; image diff at the smallest radius used.
- Evidence: E2 (Intel article, text figures)
- Sources: https://www.intel.com/content/www/us/en/developer/articles/technical/an-investigation-of-fast-real-time-gpu-based-image-blur-algorithms.html ; URP 17.7.0 BloomPostProcessPass.cs:165-197
- Overlaps: rendering-engine/post-processing.md (Downscale Quarter cuts more): agrees.

### FLT-F06: Kawase blur: 4 diagonal bilinear taps per pass, growing distance; cheaper than Gaussian at equal radius, more passes
- Topics: bloom-blur, filtering, bandwidth
- Claim: each pass averages 4 bilinear taps at diagonal offsets of (d + 0.5) texels, so 16 texels per pass; Intel found passes with d = 0, 1, 2, 2, 3 closely (not exactly) match a 35x35 Gaussian and measured Kawase at 1.5x to 3.0x less time than its optimized separable Gaussian across its GPUs (Intel HD 4400, GTX 650, Atom Z3770 and others; half-resolution buffers at 1920x1080 and 2560x1080; OpenGL and GLES). It found pass distances empirically.
- Mechanism (theory): a tap at ±(d+0.5) averages texels d and d+1, so one pass adds variance (d² + (d+1)²)/2 per axis; for 0,1,2,2,3 the sum is 28.5, σ ≈ 5.3 texels, close to a 35-tap kernel's σ ≈ 5.7. Cost per pass: 4 fetches and one read+write of the whole image (2b bytes per pixel), so P passes cost 2Pb per pixel against 4b for a two-pass separable blur.
- Conditions: wins when fetch-bound at moderate radii. Hurts in bandwidth-bound cases with many passes at one resolution (tile-based mobile) and gives a slightly diamond-shaped, not exactly Gaussian, kernel; few passes show diagonal artifacts.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in as Bloom Filter Kawase (ping-pong at base resolution, 5 taps when Scatter < 0.999, URS-F09) and SSAO Blur Quality Low (`KawaseBlurFilter`, one channel).
- Implementation: `d = (iteration + 0.5) * texel; c = 0.25 * (S(uv+float2(-d.x,d.y)) + S(uv+d) + S(uv-d) + S(uv+float2(d.x,-d.y)));`
- Verify: image diff against a Gaussian of the same σ; GPU time per pass.
- Evidence: E2 (Intel article) and E0 (variance derivation)
- Sources: https://www.intel.com/content/www/us/en/developer/articles/technical/an-investigation-of-fast-real-time-gpu-based-image-blur-algorithms.html ; URP 17.7.0 ShaderLibrary/SSAO.hlsl:604-640
- Overlaps: rendering-engine/post-processing.md ("Kawase uses the least memory and is fastest at low resolution") agrees on memory; "fastest" is Unity's claim without conditions.

### FLT-F07: One bilinear tap is a 2x2 box, four diagonal half-texel taps are a 3x3 tent, four ±1 taps are a 4x4 box
- Topics: filtering, downsampling
- Claim: the common pyramid filters are combinations of bilinear fetches at texel corners: 1 fetch at a texel corner averages a 2x2 block; 4 fetches at (±0.5, ±0.5) texels from a texel center sum to the separable tent [1 2 1]⊗[1 2 1]/16; 4 fetches at ±1 texel from a corner cover a 4x4 block with equal weights (Jimenez's "4 fetches, 16 texels", used in UE4 per Mittring 2012).
- Mechanism (theory): each corner fetch weights its 2x2 block 1/4 each; overlapping blocks add. Kawase pass 0 (d = 0) is therefore exactly the 3x3 tent, and the Dual filter's upsample is a radius-scaled relative of it.
- Conditions: use the 4-fetch tent instead of a 9-fetch 3x3 tent when the radius is exactly one texel; Jimenez's tent has a radius parameter and leaves "holes", which needs 9 fetches.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: custom; URP's Dual and Kawase paths use these patterns (URS-F09, F10).
- Implementation: `0.25 * (S(uv + t*float2(-.5,-.5)) + S(uv + t*float2(.5,-.5)) + S(uv + t*float2(-.5,.5)) + S(uv + t*.5))` with `t` = source texel size.
- Verify: render a single bright texel and read back the 3x3 weights.
- Evidence: E0 (derived) and E2 (Jimenez 2014 slides 149-150 on the 1- and 4-fetch downsamples)
- Sources: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx (slides 149-150)
- Overlaps: none.

### FLT-F08: A 2x2-box mip chain pulsates and flickers; a wider downsample filter is the fix
- Topics: downsampling, bloom-blur, temporal
- Claim: Jimenez: averaging 4 texels per level (1 bilinear fetch, the usual mip generation) "creates pulsating artifacts and temporal stability issues", and infinitely many such downsamples equal a discontinuous box filter; the 16-texel 4-fetch filter mitigates but does not fix them unless the radius is wide. He lists filtering on both downsample and upsample as the key, citing Mittring 2012 and Kraus 2007.
- Mechanism: a box downsample is a poor low-pass filter: a small bright object that moves by one texel switches which 2x2 block it falls into, so its energy jumps between low-mip texels and the bloom halo pulses.
- Conditions: matters for bloom and other effects that sample low mips of HDR content with small bright features; for depth min/max pyramids (Hi-Z) the box structure is exactly what is wanted.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: `CommandBuffer.GenerateMips` and auto mips are box filters (driver choice; unverified per API). URP bloom does not use them.
- Implementation: use the 13-tap filter (F09) or Dual downsample for HDR color chains; keep 2x2 reduce for min/max chains.
- Verify: move a 1-texel highlight by sub-texel steps and plot the bloom energy over frames.
- Evidence: E2 (Jimenez 2014 slides 147-150)
- Sources: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx
- Overlaps: none.

### FLT-F09: Jimenez's bloom: 13 bilinear fetches over 36 texels down, 3x3 tent up, 6 R11G11B10 mips, 0.35 ms on Xbox One
- Topics: bloom-blur, downsampling, formats
- Claim: downsample = 13 bilinear fetches covering 36 texels (6x6): a central 4-fetch box weighted 0.5 plus four overlapping 2x2-fetch boxes weighted 0.125 each ("one-pixel shifts"); it "eliminates the pulsating artifacts". Upsample progressively with a 3x3 tent scaled by a radius and sum each level into the next. Six R11G11B10 mips; non-thresholded input. Veil (bloom) cost 0.35 ms on Xbox One (resolution not stated on the slide).
- Mechanism: overlapping, offset boxes break the pyramid's grid alignment, giving a smoother effective kernel; the tent upsample repeated per level converges to a Gaussian.
- Conditions: costs 13 fetches per output texel per level down and 9 up (F14); worth it where bloom flicker shows (HDR, small highlights). LearnOpenGL's port uses offsets of ±1 and ±2 source texels, 5 mips and an additive blend for the upsample.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: partly built in: URP Gaussian bloom uses a 13-tap pattern only in the HQ prefilter and only at half scale (F10); the tent upsample and per-level 13-tap are custom.
- Implementation: weights per fetch 0.125 for center and the four inner ±1 taps (0.5/4), 0.03125 for corners at ±2, 0.0625 for edges at ±2 (sum 1).
- Verify: energy-over-time plot (F08); GPU time per level.
- Evidence: E2 (Jimenez 2014 slides 152-161, 170, 137; LearnOpenGL code)
- Sources: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx ; https://learnopengl.com/Guest-Articles/2022/Phys.-Based-Bloom
- Overlaps: URS-F08 (URP Gaussian bloom taps): consistent; see F10 for the footprint difference.

### FLT-F10: URP's HQ 13-tap prefilter uses half-size offsets: a 16-texel footprint with 78% of the weight on the center 2x2
- Topics: bloom-blur, downsampling, unity-compat
- Claim: URP 17.7 `FragPrefilter` under `_BLOOM_HQ` samples at ±0.5 and ±1 source texels (`_BlitTexture_TexelSize`), not at ±1 and ±2 as in Jimenez and LearnOpenGL. Without HQ it takes 1 bilinear tap.
- Mechanism (theory, computed for a 2x downsample where the output center lies on a source texel corner): the ±0.5 taps land on texel centers and read single texels, the ±1 taps read 2x2 blocks, so the 13 fetches cover a 4x4 block with weights (x/256) 2 6 6 2 / 6 50 50 6 / 6 50 50 6 / 2 6 6 2. Jimenez's offsets cover 6x6 = 36 texels with the central 2x2 at 16/256 each. URP's HQ prefilter is thus close to a 2x2 box with a soft rim: it cuts aliasing less than the original while costing the same 13 fetches.
- Conditions: affects bloom flicker on small HDR highlights at Downscale Half; at Downscale Quarter the 4x4 footprint exactly covers each 4x4 source block, so it is a reasonable 4x downsample there.
- Applies to: URP 17.7; all GPUs; all APIs.
- Unity 6.7: built in (Bloom High Quality Filtering); a 36-texel version needs a custom bloom.
- Implementation: in a custom prefilter scale the offsets by 2 for a 2x downsample.
- Verify: single-texel impulse test through the prefilter (RenderDoc pixel history); flicker plot with HQ on vs a 2x-offset copy.
- Evidence: E4 (URP 17.7.0 Bloom.shader:55-100) and E0 (footprint computed with an original script)
- Sources: URP 17.7.0 Shaders/PostProcessing/Bloom.shader:55-100
- Overlaps: URS-F08 calls it "the 4+4x4 13-tap box pattern": consistent on taps; the footprint size is new. rendering-engine/post-processing.md "Disable Bloom High Quality Filtering" stays a cost statement; this finding adds that HQ's anti-flicker gain is smaller than the original filter's.

### FLT-F11: Upsample progressively, one level at a time, and sum as you go; never stretch a small mip straight to full resolution
- Topics: bloom-blur, upsampling, filtering
- Claim: Jimenez (citing Kraus 2007, Kawase 2011, Mittring 2012): progressive bilinear upsampling (mip6 to mip5 to ... mip0) yields the best results; "natural" bilinear upsampling step by step equals biquadratic B-spline filtering, and a box blur per step gives a higher-order B-spline; summing with the next level while upsampling reduces fetches at high resolutions. Bicubic with negative lobes does not suit bloom; Gaussian is the likely best shape.
- Mechanism: each level's 2x bilinear step smooths the previous one, so the composite kernel of the chain is smooth; one bilinear stretch from 1/64 resolution shows the low mip's grid as blocks and diamonds.
- Conditions: progressive chains cost one pass per level at growing size (the last levels dominate, F14). URP's HQ upsample uses a 4-tap B-spline bicubic per level and in UberPost (URS-F08).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in for URP bloom; Core RP `Filtering.hlsl` has `SampleTexture2DBicubic` (B-spline, 4 bilinear fetches via `BicubicFilter`) for custom upsampling.
- Implementation: `up_k = blur(up_{k+1}) + down_k` from the smallest level up; the 3x3 tent of F07 is a cheap blur.
- Verify: image diff of a chain vs a direct stretch; look for blocks in smooth gradients.
- Evidence: E2 (Jimenez 2014 slides 148, 159-161) and E4 (Core RP 17.7.0 Filtering.hlsl:62-158)
- Sources: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx ; Core RP 17.7.0 ShaderLibrary/Filtering.hlsl
- Overlaps: URS-F08: consistent.

### FLT-F12: Fireflies: Karis average on the first downsample only, per 2x2 group; URP clamps instead
- Topics: bloom-blur, temporal, downsampling
- Claim: HDR undersampling makes flickering bright pixels. Jimenez applies Karis's weighted average (weight 1/(1 + luma)) only on the mip0-to-mip1 downsample, and per group of 4 samples ("partial Karis"), because a full-kernel non-linear weighting makes small moving objects pulse; his DoF prefilter uses a tunable 1/(1 + (1 - k)·luma). LearnOpenGL notes Karis averaging lowers dynamic range (weaker bloom), costs time, and that exact-zero pixels after it need `max(x, 1e-4)` against black boxes.
- Mechanism: weighting by 1/(1 + luma) bounds any single texel's contribution, so a sub-pixel highlight cannot dominate a low-res texel; doing it per group keeps the linear relation between sub-pixel motion and output.
- Conditions: use when bloom or DoF flickers on specular sparkles; it darkens bloom slightly; not needed after a TAA-resolved input that already removed fireflies (unverified, depends on pass order).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: not in URP bloom; URP offers `Bloom.clamp` (`ClampMax`, applied before the threshold) as the only firefly control (Bloom.shader:105). Karis averaging needs a custom prefilter.
- Implementation: `float w = 1 / (1 + Luminance(c)); sum += c*w; wsum += w;` per 2x2 group, then the group weights of F09.
- Verify: flicker plot on a scene with specular sparkles; bloom energy with and without.
- Evidence: E2 (Jimenez 2014 slides 164-168, 480; LearnOpenGL) and E4 (URP 17.7.0 Bloom.shader:105)
- Sources: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx ; https://learnopengl.com/Guest-Articles/2022/Phys.-Based-Bloom ; URP 17.7.0 Shaders/PostProcessing/Bloom.shader
- Overlaps: URS-F21 (NaN guards in bloom prefilter): consistent.

### FLT-F14: Pyramid cost theory: the first level and the last upsample dominate; per-level fetches decide less than pass count
- Topics: bloom-blur, bandwidth, downsampling
- Claim (theory, derived): with levels shrinking 4x, total work over a pyramid is 4/3 of its largest level. Fetches per base-level pixel (base = first pyramid level, prefilter excluded, tap counts from URS-F08 to F10 and F09): Dual 5 down, 8 up: 5/3 + 32/3 ≈ 12.3; Jimenez 13 down, 9 up: 13/3 + 12 ≈ 16.3; URP Gaussian 9+5 down, 2 up (LQ): 14/3 + 8/3 ≈ 7.3, HQ (1+4 up) ≈ 11.3; Kawase P passes at base size: 4P to 5P. DRAM bytes per base pixel (b = bytes per texel): Dual ≈ 3.3b, URP Gaussian (two passes per level, upsample reads both levels) ≈ 5.3b, Kawase 2Pb.
- Mechanism: the upsample chain writes at the base level, so its tap count weighs 4x more than the first downsample level's; the prefilter reads the full-resolution source once (S·b_src bytes), usually the biggest single read.
- Conditions: example, 1080p source, half-res base (518,400 px), RGBA16F (b = 8): prefilter 16.6 MB read + 4.1 MB write; chain Dual 13.8 MB, Gaussian 22.1 MB, Kawase with P = 5 41.5 MB (B10G11R11 halves the chain). Lower bounds only: wide footprints miss caches, and compression changes real bytes. Pass count also costs per-pass fixed overhead and, on tilers, a store and load each.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: URP mip count = clamp(floor(log2(max(w, h)) - 1), 1, Max Iterations) of the bloom base (BloomPostProcessPass.cs:190-197); Kawase allocates only two base-size textures, the others two pyramids (`_BloomMipDown`, `_BloomMipUp`) in the camera color format.
- Implementation: cut cost first at the prefilter (Downscale Quarter, B10G11R11 camera color) and the top upsample levels, not by trimming taps on tiny levels.
- Verify: per-pass GPU time and bytes in RenderDoc or a vendor tool; PRB probes planned for Unity.
- Evidence: E0 (derived arithmetic) and E4 (URP 17.7.0 BloomPostProcessPass.cs:165-197, 450-480)
- Sources: URP 17.7.0 Runtime/Passes/PostProcess/BloomPostProcessPass.cs ; tap counts from URS-F08..F10 and FLT-F09
- Overlaps: rendering-engine/post-processing.md ("Dual is faster on mobile, Kawase uses the least memory"): consistent with the arithmetic on memory; Kawase's DRAM traffic grows with passes.

### FLT-F15: R11G11B10 halves bloom bytes but has 6/6/5 mantissa bits and no sign
- Topics: formats, bloom-blur, bandwidth
- Claim: Jimenez stores six bloom mips and the DoF color in R11G11B10; LearnOpenGL picks `GL_R11F_G11F_B10F` because bloom needs no alpha. D3D11 defines the 11-bit float with 6 fraction bits and the 10-bit with 5, plus a hidden bit, no sign.
- Mechanism: 4 bytes per texel instead of 8 for RGBA16F halves every pass's DRAM traffic (F01, F14); 6-bit mantissas step 1/64 per octave, so very smooth dark bloom gradients can band and the blue channel's coarser step can tint them; negative values cannot be stored.
- Conditions: good default for bloom chains; use RGBA16F if alpha output matters (URP `_ENABLE_ALPHA_OUTPUT` premultiplies color in the prefilter) or if banding shows in dark scenes.
- Applies to: all pipelines; desktop, console, most mobile (format support varies on GLES).
- Unity 6.7: URP bloom textures inherit the camera color format (HDR Precision 32-bit gives B10G11R11); there is no separate bloom format setting.
- Implementation: `GraphicsFormat.B10G11R11_UFloatPack32` for custom chains; check `SystemInfo.IsFormatSupported(..., GraphicsFormatUsage.Render)`.
- Verify: gradient test card through the bloom chain; captured bytes per pass.
- Evidence: E1 (D3D11.3 spec float formats) and E2 (Jimenez slides 118, 170; LearnOpenGL)
- Sources: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm ; Jimenez deck ; LearnOpenGL ; URP 17.7.0 BloomPostProcessPass.cs:450-480
- Overlaps: shaders/texture-sampling.md and rendering-engine/urp-settings.md (HDR 32-bit vs 64-bit): agree.

### FLT-F17: A 1-tap prefilter at Downscale Quarter skips three quarters of the source texels
- Topics: downsampling, bloom-blur, temporal
- Claim: URP's non-HQ prefilter takes one bilinear tap per output texel (Bloom.shader:102). At Downscale Quarter one output texel stands for a 4x4 source block, and a single tap at its center reads only the central 2x2.
- Mechanism (theory): 12 of 16 texels never contribute, so a highlight smaller than about 2 source pixels appears or vanishes as it moves: bloom flicker and crawling. At Downscale Half the same tap covers the full 2x2 block.
- Conditions: the cheapest setting (Quarter, HQ off) is also the least stable; acceptable where highlights are large or TAA has already stabilized the input. Enabling HQ at Quarter covers the 4x4 block (F10).
- Applies to: URP 17.7; all GPUs; all APIs.
- Unity 6.7: built in (Bloom Downscale, High Quality Filtering).
- Implementation: for a custom quarter-resolution prefilter take 4 bilinear taps at ±1 source texel (4x4 box, F07).
- Verify: flicker plot (F08) with Quarter and HQ off vs on.
- Evidence: E4 (URP 17.7.0 Bloom.shader:55-102, BloomPostProcessPass.cs:165-187) and E0 (coverage argument)
- Sources: URP 17.7.0 Shaders/PostProcessing/Bloom.shader ; Runtime/Passes/PostProcess/BloomPostProcessPass.cs
- Overlaps: rendering-engine/post-processing.md recommends Downscale Quarter for cost: agrees on cost; add the flicker condition.

### FLT-F18: SPD builds up to 12 mips in one dispatch with one atomic and a globallycoherent mid mip
- Topics: compute, downsampling
- Claim: each 256-thread group reduces a 64x64 tile to 1x1 (mips 1 to 6) through LDS and optional quad operations; it bumps a global atomic counter, and only the last group to finish builds the remaining mips from the globallycoherent mip 6. Requirements: CS_6_0 (HLSL) or GLSL 450; wave or quad ops optional (`FFX_SPD_OPTION_WAVE_INTEROP_LDS`, `FFX_SPD_NO_WAVE_OPERATIONS` path); one zeroed uint counter per slice (SPD resets it); one UAV per output mip; mip count min(floor(log2(max(w, h))), 12); texture arrays and cubemaps as slices; sub-rectangles. LDS: 16x16 per channel, 4 KB in FP32 or 2 KB packed FP16. Odd sizes drop the last row or column (pad to a power of two or multiple of 64).
- Mechanism: no GPU-wide barrier between mips and no reread of each mip from DRAM; AMD says this makes it suitable for async compute.
- Conditions: pays for long chains (depth Hi-Z, luminance, full color mips); little for 1 to 3 mips. AMD publishes no timing for it.
- Applies to: custom SRP, URP or HDRP via compute; desktop and console D3D12, Vulkan; Metal and mobile unverified.
- Unity 6.7: custom implementation needed; whether Unity's HLSL path keeps `globallycoherent` on Vulkan and Metal is unverified (open question). URP's `DepthPyramid.compute` builds 4 mips per dispatch instead.
- Implementation: port from the MIT source; bind `RWTexture2D` per mip; clear the counter once.
- Verify: compare mips with a per-level reference chain; barrier and dispatch count in RenderDoc or PIX.
- Evidence: E2 (FidelityFX v1.1.4 MIT source ffx_spd.h:38-140, ffx_spd_downsample.h:56-158, ffx_spd_callbacks_hlsl.h:115-118; SPD 2.2 manual)
- Sources: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/tree/c6efa6bf7f2027b3ec94f28578bb5965eabb9e55/sdk/include/FidelityFX/gpu/spd ; https://gpuopen.com/manuals/fidelityfx_sdk/techniques/single-pass-downsampler/
- Overlaps: research/shaders DSK-F16 (same source, consistent); UGS-F18 (Unity depth pyramid); shaders/compute-groupshared.md (16 KB portable LDS: SPD fits).

### FLT-F19: SPD only reduces 2x2 (mean, min, max): right for Hi-Z and luminance, wrong for bloom-quality chains
- Topics: compute, downsampling, bloom-blur
- Claim: SPD's `SpdReduce4` supports only min, max or the 2x2 mean; the manual says "only 2x2 kernels". A 2x2 mean chain is the box chain that pulsates in bloom (F08).
- Mechanism (theory): the 13-tap or tent filters read a 1-texel halo around each 2x2 block at every level, so a group's 64x64 tile would need neighbouring tiles' intermediate mips, which breaks SPD's independent-tile design (it would need halos that grow per level, or a barrier per level, which is what SPD removes).
- Conditions: use SPD (or Unity's depth pyramid kernel) for min/max depth, average luminance for exposure, and box mips for cone tracing or roughness blurs where some pulsing is acceptable; use per-level passes for bloom.
- Applies to: all pipelines; compute-capable GPUs.
- Unity 6.7: custom.
- Implementation: none beyond F18.
- Verify: flicker plot (F08) of a bloom built on SPD mips vs a 13-tap chain.
- Evidence: E2 (FidelityFX v1.1.4 ffx_spd_downsample.h:149-158; SPD 2.2 manual) and E0 (halo argument)
- Sources: as F18
- Overlaps: none.

### FLT-F20: FidelityFX Blur: one compute dispatch for a separable Gaussian, horizontal results kept in an LDS ring buffer
- Topics: compute, bloom-blur, bandwidth
- Claim: 8x8 groups; the dispatch is ceil(W/8) x 8 groups, each walking down one 8-pixel-wide column strip of H/8 rows. It horizontally blurs a row of tiles from the texture into a ring buffer of 4 tiles (kernels up to 7) or 8 tiles (larger) in LDS, then blurs vertically from LDS and writes the UAV. Kernels 3x3 to 21x21, σ 1.6/2.8/4.0, RGB only, FP16 or FP32, CS_6_0 or GLSL 450, no wave ops. LDS packs RG as two FP16 in one uint and keeps B as FP32 "to avoid bank conflicts"; an optional input cache for the horizontal halo is off because it "currently only slows the algorithm".
- Mechanism: no intermediate texture: the H result never leaves the chip, saving one full write and read (2b bytes per pixel, theory); the vertical halo is loaded once per strip instead of once per tile. Texture reads per pixel are K Loads (no bilinear pairing), LDS reads K.
- Conditions: pays where the intermediate round trip dominates (large images, bandwidth-bound desktop); parallelism is limited to ceil(W/8) x 8 groups, so at low resolutions few groups run (theory: 480x270 gives 480 groups of 64 threads). Not a tile-based mobile choice by default (fragment passes there keep compression and tile writes; see the shader topics).
- Applies to: custom SRP, URP, HDRP via compute; D3D12, Vulkan; others unverified.
- Unity 6.7: custom implementation needed (MIT source).
- Implementation: port the loop structure; dispatch `(ceil(W/8), 8, 1)`.
- Verify: A/B against a two-pass fragment blur of the same kernel on each target: GPU time and bytes.
- Evidence: E2 (FidelityFX v1.1.4 MIT source ffx_blur.h:52-208, 795-930; Blur 1.1 manual; no published timings)
- Sources: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/tree/c6efa6bf7f2027b3ec94f28578bb5965eabb9e55/sdk/include/FidelityFX/gpu/blur ; https://gpuopen.com/manuals/fidelityfx_sdk/techniques/blur/
- Overlaps: shaders/compute-groupshared.md ("the texture cache already serves small footprints"): the disabled input cache agrees; bank-conflict note agrees.

### FLT-F21: Compute halo tiles: global loads per pixel are (T+2r)²/T²; LDS budget caps the radius
- Topics: compute, filtering, bandwidth
- Claim (theory, derived): a group producing a TxT tile of a radius-r kernel must load (T+2r)² texels. Load overhead per output pixel: T = 8, r = 4: 2.25x; r = 8: 9x; T = 16, r = 8: 4x. A separable blur inside LDS then costs 2(2r+1) LDS reads per pixel. At 8 bytes per texel (RGBA16F packed as two uints), the portable 16 KB LDS limit holds (T+2r)² ≤ 2048, so T + 2r ≤ 45: about r ≤ 18 at T = 8.
- Mechanism: halo texels are fetched by several groups; larger tiles amortize the halo but use more LDS and fewer resident groups. Unity examples: URP `ColorPyramid.compute` loads 16x16 for an 8x8 output of a 2x-downsampling 9-tap blur; HDRP bloom caches an 8x8 tile (URS-F30); FidelityFX avoids the vertical halo by streaming down strips (F20).
- Conditions: compute tiles pay when the kernel is wide enough that fetch count, not DRAM, limits a fragment pass, and when the target keeps compute writes compressed; for small kernels the texture cache does the same job with no barriers.
- Applies to: all pipelines with compute; desktop and console first; mobile per [shader topics].
- Unity 6.7: custom (Render Graph `AddComputePass`).
- Implementation: load the halo with a strided loop over `(T+2r)²` by all threads, `GroupMemoryBarrierWithGroupSync()`, blur H into LDS, barrier, blur V.
- Verify: A/B vs fragment passes; LDS usage and occupancy in RGP or Nsight.
- Evidence: E0 (derived) and E4 (URP 17.7.0 Runtime/MipGen/Shaders/ColorPyramid.compute; UGS-F19)
- Sources: URP 17.7.0 ColorPyramid.compute ; FidelityFX blur source
- Overlaps: shaders/compute-groupshared.md (16 KB limit, banks) agrees; this adds the halo arithmetic.

### FLT-F22: URP ships a Gaussian color pyramid (compute or fragment), but only as an internal class used by fog
- Topics: unity-compat, downsampling, compute
- Claim: `MipGenerator` (internal) has `RenderColorGaussianPyramid`: copy mip 0, then per level a 2x downsample and a 9-tap binomial Gaussian, in compute (`ColorPyramid.compute`, kernels `ColorDownsample` and `ColorGaussian`, 8x8, variants `TARGET_UNORM/HALF/FLOAT`) when `SystemInfo.supportsComputeShaders` and the kernels exist and `preferCompute` (default true), else a fragment path (`ColorPyramidPS`, 5 paired taps with UV clamping). It stops below 8 pixels. In URP 17.7 its only caller is the fog's `ScreenSpaceMultipleScatteringPass`.
- Mechanism: a Gaussian pyramid gives cheap variable-radius blur by mip selection (F25).
- Conditions: custom features cannot call it (internal); copy the pattern. The compute path runs on GLES3 and WebGPU per its `only_renderers` list.
- Applies to: URP 17.7; all compute-capable targets, fragment fallback elsewhere.
- Unity 6.7: built in internally; custom features need their own copy.
- Implementation: see the source; keep the fragment fallback for devices without compute.
- Verify: Render Graph Viewer shows the passes when the fog multiple scattering is on.
- Evidence: E4 (URP 17.7.0 MipGenerator.cs:126-200, 325-365; ColorPyramidPS.hlsl:34-56; ColorPyramid.compute:22-28; ScreenSpaceMultipleScatteringPass.cs:40-78)
- Sources: URP 17.7.0 Runtime/MipGen/*, Runtime/RendererFeatures/Fog/Passes/ScreenSpaceMultipleScatteringPass.cs
- Overlaps: research/shaders UGS-F19 (LDS layout of the same compute shader): consistent.

## Rejected

## Open questions
- Does Unity 6.7's shader compiler keep `globallycoherent` on Vulkan (SPIR-V `Coherent`) and Metal (`coherent(device)`), as SPD and similar single-pass reductions require? Needs a compile check on the probe machine.
- Does any shipping Vulkan Android device report `subTexelPrecisionBits` = 4? (gpuinfo.org lookup or device query.)

## Discovered sources
- Kraus and Strengert, Pyramid Filters Based on Bilinear Interpolation (2007): cited by Jimenez for the B-spline equivalence of progressive upsampling.
- Masaki Kawase, Anti-Downsized Buffer Artifacts (CEDEC 2011): cited by Jimenez on resampling filters for bloom.
- Martin Mittring, The Technology Behind the Unreal Engine 4 Elemental Demo (SIGGRAPH 2012): 4-fetch downsample and sum-while-upsampling.
- Jordan Logan (AMD), GDC 2019 "A blend of GCN optimisation and colour processing": https://gpuopen.com/gdc-presentations/2019/gdc-2019-s5-blend-of-gcn-optimization-and-color-processing.pdf (cited in FidelityFX Blur source for the ring-buffer tile count).
