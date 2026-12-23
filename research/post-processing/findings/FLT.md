# FLT: filtering, blur, downsampling and upsampling

## Sources reviewed
- Daniel Rákos, Efficient Gaussian blur with linear sampling: https://www.rastergrid.com/blog/2010/09/efficient-gaussian-blur-with-linear-sampling/ (retrieved 2026-12-22; revision posted 2010-09-07, updated 2021-01-26; licence all rights reserved, no code licence; status done)
- AMD FidelityFX Blur 1.1 manual: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/blur/ (retrieved 2026-12-22; revision Blur 1.1; licence not stated on page; status done)
- AMD FidelityFX SDK source, blur and SPD headers: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/tree/c6efa6bf7f2027b3ec94f28578bb5965eabb9e55/sdk/include/FidelityFX/gpu (retrieved 2026-12-22; revision v1.1.4, c6efa6b; licence MIT; status done for `blur/ffx_blur.h`, `blur/ffx_blur_callbacks_hlsl.h`, `spd/ffx_spd.h`, `spd/ffx_spd_downsample.h`, `spd/ffx_spd_callbacks_hlsl.h`)
- AMD FidelityFX SPD 2.2 manual and product page: https://gpuopen.com/manuals/fidelityfx_sdk/techniques/single-pass-downsampler/ , https://gpuopen.com/fidelityfx-spd/ (retrieved 2026-12-22; revision SPD 2.2 manual, SDK v1.1.4 page; licence not stated on pages; status done)
- Intel, An Investigation of Fast Real-Time GPU-Based Image Blur Algorithms: https://www.intel.com/content/www/us/en/developer/articles/technical/an-investigation-of-fast-real-time-gpu-based-image-blur-algorithms.html (retrieved 2026-12-22; revision updated 2014-07-15; licence not stated; status done; figures are in images, only the text was read)
- Alexander Christensen, LearnOpenGL Physically Based Bloom: https://learnopengl.com/Guest-Articles/2022/Phys.-Based-Bloom (retrieved 2026-12-22; revision 2022 guest article; licence not stated on page; status done)
- Jorge Jimenez, Next Generation Post Processing in Call of Duty: Advanced Warfare, SIGGRAPH 2014 Advances course, deck v18: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx (retrieved 2026-12-22 by HTTP range reads of the slide and note XML only, 300 parts, into a new scratchpad folder; nothing executed; revision v18; licence not stated, © Jorge Jimenez / Activision; status done for bloom, fireflies, DoF half-res and temporal dithering)
- Marius Bjørge (Arm), Bandwidth-Efficient Rendering, SIGGRAPH 2015 Moving Mobile Graphics course, notes and slides: https://community.arm.com/cfs-file/__key/communityserver-blogs-components-weblogfiles/00-00-00-20-66/siggraph2015_2D00_mmg_2D00_marius_2D00_notes.pdf , ..._slides.pdf (retrieved 2026-12-22 into a new scratchpad folder, text via pdftotext; revision 2015; licence not stated, © ARM; status done)
- Masaki Kawase, Frame Buffer Postprocessing Effects in DOUBLE-S.T.E.A.L (Wreckless), GDC 2003: http://www.daionet.gr.jp/~masa/archives/GDC2003_DSTEAL.ppt (retrieved 2026-12-22 from the author's site into a new scratchpad folder, slide text read from the binary by an original string extractor, nothing executed; revision last saved 2003-03-17; licence not stated; status partial: glare, streak and DoF slides, figures not seen)
- Kopf, Cohen, Lischinski, Uyttendaele, Joint Bilateral Upsampling, SIGGRAPH 2007: https://johanneskopf.de/publications/jbu/paper/FinalPaper_0185.pdf (retrieved 2026-12-22; revision final paper; licence © ACM, author copy; status done)
- Jansen and Bavoil, Fast rendering of opacity-mapped particles using DirectX 11 tessellation and mixed resolutions, NVIDIA whitepaper: https://developer.download.nvidia.com/assets/gamedev/files/sdk/11/OpacityMappingSDKWhitePaper.pdf (retrieved 2026-12-22; revision February 2011; licence © NVIDIA, all rights reserved; status done)
- Iain Cantlay, High-Speed, Off-Screen Particles, GPU Gems 3 ch. 23: https://developer.nvidia.com/gpugems/gpugems3/part-iv-image-effects/chapter-23-high-speed-screen-particles (retrieved 2026-12-22; revision online edition; licence not stated; status done)
- D3D11.3 functional specification: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm (retrieved 2026-12-22; revision archive; licence not stated; status partial: texture sampling precision, float formats)
- Vulkan specification, limits chapter source: https://raw.githubusercontent.com/KhronosGroup/Vulkan-Docs/main/chapters/limits.adoc (retrieved 2026-12-22; revision main; licence CC BY 4.0; status partial: subTexelPrecisionBits)
- URP 17.7.0 (sha1 247aa70): `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/` Shaders/PostProcessing/Bloom.shader, Runtime/Passes/PostProcess/BloomPostProcessPass.cs, Runtime/MipGen/MipGenerator.cs, Runtime/MipGen/Shaders/ColorPyramidPS.hlsl, ColorPyramid.compute, ShaderLibrary/SSAO.hlsl, Runtime/RendererFeatures/Fog/Passes/ScreenSpaceMultipleScatteringPass.cs, ShaderLibrary/ComputeScreenSpaceReflection.hlsl, Shaders/Utils/GTAO.compute, Runtime/RendererFeatures/SurfaceCacheGIRendererFeature/ScreenResolveUpsampling.compute (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done for the parts cited)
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

### FLT-F13: Dual filtering: 5-tap downsample, 8-tap upsample, fixed half-texel distance; fastest bloom blur in Arm's Mali test
- Topics: bloom-blur, downsampling, mobile, bandwidth
- Claim: Bjørge derived the dual filter from Kawase: instead of ping-ponging equal-size textures it walks down and up a halving chain. Downsample: center x4 plus 4 diagonal half-pixel taps, /8; upsample: 4 diagonal taps x2 plus 4 axial taps at 2 half-pixels, /12; distance can be scaled. For a 97x97-equivalent blur on a Mali-T760 MP8 (1080p input; 720p in brackets): linear-sampled Gaussian 41.9 ms (19.2), box 21.4 (9.9), 5x5 Gaussian over 4 down/up levels 23.5 (7.0), Kawase from 1/16 resolution with 9 passes 4.5 (2.8), dual with 4 down and 4 up passes 2.8 (1.7). PSNR against the Gaussian: dual 49.78 dB, Kawase 50.02 dB. Bandwidth as share of the linear-sampling Gaussian: dual 5% reads and 2% writes, Kawase 12% and 4%; texture cache hit rate 71% dual, 63% Kawase, 2% wide Gaussian. Naive `glGenerateMipmap` blur was blocky and unstable.
- Mechanism: each pass is small-footprint (cache-resident) and runs on a shrinking image, so total work and DRAM traffic are dominated by the first and last levels (F14); the 5-tap downsample covers all parent texels, which keeps it stable under sub-pixel motion.
- Conditions: best fit for tile-based mobile and any bandwidth-bound target; quality is close to Kawase; the separable 5x5 per level lost because 16 render-target switches cost on Mali.
- Applies to: all pipelines; measured on Mali (OpenGL ES); principle holds on other GPUs, timing unverified.
- Unity 6.7: built in as Bloom Filter Dual (URS-F10; Unity's upsample distance is lerp(0.3, 1.3, Scatter)).
- Implementation: as above; one Render Graph raster pass per level each way.
- Verify: GPU time and bytes per level; flicker plot (F08).
- Evidence: E2 (Arm SIGGRAPH 2015 course notes and slides, Mali-T760 MP8 measurements; resolution of the blur buffers and API version not stated beyond OpenGL ES extensions)
- Sources: https://community.arm.com/cfs-file/__key/communityserver-blogs-components-weblogfiles/00-00-00-20-66/siggraph2015_2D00_mmg_2D00_marius_2D00_notes.pdf ; ..._slides.pdf (same path)
- Overlaps: rendering-engine/post-processing.md ("Dual is faster on mobile"): agrees, now with Arm's measurement.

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

### FLT-F16: Kawase 2003: glare from a 1/16 buffer by repeated small blurs; streaks reach 4^n pixels in n passes
- Topics: bloom-blur, filtering
- Claim: DOUBLE-S.T.E.A.L (Xbox, ps.1.1, 4 texture stages) downsamples the frame buffer to 1/16 of its area, takes brightness as RGB x alpha (alpha written by materials as a fake-HDR channel), and builds bloom by repeatedly applying small blur filters. Light streaks take 4 taps per pass along one direction; pass n reads the previous result at spacing 4^(n-1) texels with weights a^(4^(n-1)·s), a ≈ 0.9 to 0.95, so n passes give a 4^n-pixel streak (n = 2 or 3 suffices), repeated for 4 directions.
- Mechanism: chaining a k-tap filter whose spacing multiplies by k each pass reaches k^n texels in n·k fetches; the same idea underlies Kawase blur's growing distances (F06).
- Conditions: cheap for long streaks and star filters at low resolution; the sparse taps alias unless the buffer is already low-pass (it is: 1/16 size).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: custom (URP has no streak or star filter; screen-space lens flares are separate, URS-F29).
- Implementation: per direction, 2 or 3 passes of 4 taps with spacing 1, 4, 16 texels and exponential weights.
- Verify: impulse test (single bright texel) shows a straight streak of the expected length.
- Evidence: E2 (Kawase GDC 2003 deck, slide text read from the .ppt binary)
- Sources: http://www.daionet.gr.jp/~masa/archives/GDC2003_DSTEAL.ppt
- Overlaps: none.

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

### FLT-F23: Moving-average and summed-area box blurs cost O(1) per pixel at any radius but carry a high fixed cost
- Topics: compute, bloom-blur, filtering
- Claim: Intel's compute moving average keeps a running sum along each row then each column, so cost does not grow with the kernel; 2 passes approximate a Gaussian, 3 look noticeably better. It became competitive only at about 127x127, mainly on Intel HD 4400; smaller kernels lose to its fixed cost; it needs GLES 3.1 compute; AMD and NVIDIA results were unreliable (driver barrier issue, dispatch sizes).
- Mechanism (theory): one thread walks a whole row, so parallelism is only H (or W) threads per pass, which underfills large GPUs at low resolution. k repeated boxes of odd width w give σ² = k(w² - 1)/12. A summed-area table gives any box (also per-pixel variable size) in 4 fetches, but needs a prefix-sum build (log-step passes or compute scans) and precision: an HDR image summed over 2 Mpx exceeds FP32's 24-bit mantissa, so subtract a mean or use 32-bit integers.
- Conditions: use for very large uniform radii on compute-capable desktop GPUs; prefer the pyramid filters (F13, F14) for bloom-sized blurs and on mobile.
- Applies to: all pipelines with compute; desktop first.
- Unity 6.7: custom; no SAT or moving-average helper in URP or Core 17.7.
- Implementation: one thread per row, `sum += in[x + r] - in[x - r - 1]; out[x] = sum / (2r + 1);`, then columns.
- Verify: A/B GPU time against Dual or Kawase at the radius you need; error of the SAT result vs a float64 reference.
- Evidence: E2 (Intel article) and E0 (box variance, SAT precision)
- Sources: https://www.intel.com/content/www/us/en/developer/articles/technical/an-investigation-of-fast-real-time-gpu-based-image-blur-algorithms.html
- Overlaps: shaders/compute-dispatch.md (group sizing, occupancy): agrees.

### FLT-F24: Wide single-pass kernels thrash small mobile texture caches; many small-footprint passes win there
- Topics: mobile, bandwidth, bloom-blur
- Claim: in Arm's test the linear-sampled wide Gaussian hit the texture cache 2% of the time and spent 98% of its bandwidth on reads; dual filtering hit 71% and needed 7% of its total bandwidth. Bjørge concludes that multiple passes with small kernels and cache locality are "a huge performance win" on mobile, where die-area limits make texture caches small.
- Mechanism: when a kernel's footprint per warp exceeds the cache, neighbouring pixels stop sharing fetched lines, so each tap becomes a DRAM read; per-pass DRAM traffic then scales with taps, not with image size.
- Conditions: holds when the kernel spans many texels at the working resolution; desktop caches are larger, so the crossover moves but the rule (shrink resolution first, keep footprints small) holds. The theory figures in F01 and F14 assume the opposite (perfect reuse) and are lower bounds.
- Applies to: all pipelines; Mali measured, other tilers likely (unverified); OpenGL ES, Vulkan.
- Unity 6.7: choose Bloom Filter Dual or Kawase on mobile; custom blurs should downsample before widening.
- Implementation: no wide (over about 9 texel) kernels at full resolution on mobile.
- Verify: texture cache hit rate and external read bytes in Arm Performance Studio (Streamline) or Snapdragon Profiler.
- Evidence: E2 (Arm SIGGRAPH 2015 slides 31-33 and notes, Mali-T760 MP8)
- Sources: Bjørge 2015 notes and slides (see F13)
- Overlaps: shaders topics "post: fragment first" on Mali and Adreno: consistent.

### FLT-F25: Variable-radius blur: blend fixed blurred images or pyramid levels by a per-pixel radius instead of scaling a gather kernel
- Topics: dof, bloom-blur, downsampling
- Claim: Kawase's DoF blends the frame buffer with two pre-blurred images (256x192 slightly, 160x120 strongly) by a per-pixel blurriness read from a 256-entry 1D table indexed by W depth, and says three images beat two. Jimenez's DoF scales the gather radius by the tile-maximum CoC (tile max and neighbourhood passes) and fights undersampling with a median and temporal dithering. URP Gaussian DoF scales 3 paired taps by the center CoC (URS-F11).
- Mechanism: blending precomputed levels costs 2 or 3 fetches per pixel whatever the radius, at the price of a piecewise-linear blur profile (radius steps can show as halos or ghosting at level transitions); scaling a fixed-tap gather keeps cost constant but undersamples at large radii (banding, ringing). A Gaussian pyramid (F22) makes level blending smoother than a box mip chain.
- Conditions: level blending suits smooth, depth-driven blur (DoF far field, UI backdrop strength); gather scaling suits small radius ranges; per-pixel exact radii need SAT (F23) or many taps.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: custom; URP's `MipGenerator` Gaussian pyramid is internal (F22); `SampleLevel` at a fractional LOD on a mip-chained texture blends two levels in hardware (trilinear).
- Implementation: `SAMPLE_TEXTURE2D_LOD(pyramid, sampler_LinearClamp, uv, log2(radiusInTexels))` on a Gaussian (not box) pyramid.
- Verify: radius ramp test image; look for steps and box shapes at level boundaries.
- Evidence: E2 (Kawase GDC 2003 deck; Jimenez 2014 slides 98-119) and E4 (URP 17.7.0 MipGenerator)
- Sources: http://www.daionet.gr.jp/~masa/archives/GDC2003_DSTEAL.ppt ; Jimenez deck ; URP 17.7.0 Runtime/MipGen/MipGenerator.cs
- Overlaps: DMR domain owns DoF; this records only the filtering choice.

### FLT-F26: Bilateral blur: weights depend on the guide, so separable H+V is an approximation and paired taps leak
- Topics: filtering, screen-space
- Claim: URP 17.7 SSAO "Bilateral" runs H and V passes of 5 taps at the bilinear-paired offsets 1.3846 and 3.2308 and multiplies each tap's Gaussian weight by a normal-similarity term read from the same RGBA8 texture (AO in R, packed normal in GBA), then a final 5-tap diagonal pass; GTAO has compute `BilateralBlurH`/`BilateralBlurV` kernels.
- Mechanism (theory): a bilateral weight changes with the center pixel, so the 2D filter is not the product of two 1D filters: H+V leaks around corners and shows cross-shaped streaks along edges. A paired bilinear tap averages two texels' AO and normals before the weight is computed, so a tap straddling an edge passes half of the far side's AO with a blended normal: less edge preservation than discrete taps. Packing the guide with the signal halves fetches (one RGBA8 read per tap).
- Conditions: fine for low-frequency signals (AO, SSR, fog) at half resolution; use discrete taps (no pairing) where edge leaks show; the guide (depth, normals) must exist (a depth or normals prepass if not already rendered).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in for SSAO (Blur Quality High = Bilateral, Medium = Gaussian, Low = Kawase) and GTAO; custom elsewhere.
- Implementation: `w_i = g_i * saturate(dot(n0, n_i))^k * exp(-abs(z0 - z_i) * s)`; normalize by the weight sum.
- Verify: image diff at depth and normal edges against a brute-force 2D bilateral.
- Evidence: E4 (URP 17.7.0 ShaderLibrary/SSAO.hlsl:451-534, Shaders/Utils/GTAO.compute:10-11, 98, 210-240) and E0 (leak argument)
- Sources: URP 17.7.0 paths above
- Overlaps: rendering-engine/urp-ao-ssr.md (AO presets): does not cover blur modes; DMR domain owns AO.

### FLT-F27: Joint bilateral upsampling: cost follows the output size; Unity uses 2x2 normal-weighted versions
- Topics: upsampling, screen-space, filtering
- Claim: Kopf et al. upsample a low-resolution solution with a spatial Gaussian on the low-res grid and a range Gaussian on the full-resolution guide image; complexity O(N·r²) with N output pixels, "proportional to the output size and not to the upsampling factor"; they used a 5x5 domain kernel, σ_d 0.5, σ_r 0.1 for [0,1] colors (CPU, about 2 s per megapixel). URP 17.7 SSR's `BilateralUpscale` takes the 2x2 low-res texels of the bilinear footprint (4 Loads plus 4 normal samples), multiplies bilinear weights by smoothstep(0.8, 1, dot(n_ref, n_i)) with a 0.01 floor; the surface-cache GI upsample (compute, 8x8, LDS cache of low-res data) uses bilinear x normal x plane-distance weights plus 0.01 x bilinear.
- Mechanism: the guide stops low-res values from crossing edges that the full-res image shows; the weight floor keeps a valid result when no neighbour matches.
- Conditions: the upsample pass runs at full resolution, so its fetches (4 signal + 4 guide at least) can rival the saved low-res work for cheap effects; larger supports (Kopf's 5x5 = 25) are rarely affordable per frame. Thin features smaller than a low-res texel are still lost.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in for URP SSR and surface-cache GI; custom for other half-resolution effects.
- Implementation: copy the 2x2 pattern; pack depth or normal with the low-res signal to save fetches.
- Verify: image diff against full-resolution rendering at silhouettes.
- Evidence: E2 (Kopf et al. 2007, CPU timings) and E4 (URP 17.7.0 ShaderLibrary/ComputeScreenSpaceReflection.hlsl:605-656; Runtime/RendererFeatures/SurfaceCacheGIRendererFeature/ScreenResolveUpsampling.compute:31-190)
- Sources: https://johanneskopf.de/publications/jbu/paper/FinalPaper_0185.pdf ; URP 17.7.0 paths above
- Overlaps: none in knowledge/.

### FLT-F28: Nearest-depth upsampling: one Gather of 2x2 depths, bilinear where depths agree, nearest texel at edges
- Topics: upsampling, screen-space, compute
- Claim: NVIDIA's mixed-resolution particles fetch the 2x2 low-res depths in the bilinear footprint (one `GatherRed` in D3D11), compare them with the full-res depth, and return the color of the nearest-depth texel; where all four differences are under a threshold they use plain bilinear instead, to avoid blocks; plain point-filtered depth downsampling worked well with it; shipped in Batman: Arkham Asylum at quarter or half resolution. Cantlay (GPU Gems 3) found point-sampled depth downsampling gives halos and used the max of four as an "expedient hack"; his edge pass re-renders particles at full resolution under a stencil mask (GeForce 8800 GTX, 1600x1200: full res 25 FPS, mixed 4x4 scale 51 FPS, low res max-z 4x4 61 FPS). Jimenez picks the furthest depth of each 2x2 block for half-res DoF to reduce haloing.
- Mechanism: choosing one sample instead of averaging cannot blend foreground into background; the threshold test doubles as edge detection.
- Conditions: cheap (1 Gather + 1 or 2 color fetches per full-res pixel); blocky on non-edge pixels if the threshold is too tight; fails on features thinner than a low-res texel. Which depth to keep when downsampling (min, max, point, checkerboard) changes halos and must match the upsample.
- Applies to: all pipelines; all GPUs; Gather needs `PLATFORM_SUPPORT_GATHER` (Core API headers: D3D11, GLCore, GLES3 among others; `GATHER_RED_TEXTURE2D` in API/D3D11.hlsl:161), else 4 point fetches.
- Unity 6.7: custom; URP's `PackedMipChainInfo` has a checkerboard mip option for depth (MipGenerator.cs:8-120), not used by an upsampler in 17.7 (unverified beyond grep).
- Implementation: `float4 z = GATHER_RED_TEXTURE2D(_LowDepth, sampler_PointClamp, uv);` pick argmin |z - zFull|, or bilinear if max |z - zFull| < threshold.
- Verify: image diff at particle and opaque intersections; GPU time vs full-res rendering.
- Evidence: E2 (NVIDIA whitepaper 2011; GPU Gems 3 ch. 23 measurements; Jimenez slide 118)
- Sources: https://developer.download.nvidia.com/assets/gamedev/files/sdk/11/OpacityMappingSDKWhitePaper.pdf ; https://developer.nvidia.com/gpugems/gpugems3/part-iv-image-effects/chapter-23-high-speed-screen-particles ; Jimenez deck
- Overlaps: shaders/texture-sampling.md (Gather for depth 2x2): agrees.

### FLT-F29: Stochastic kernels plus temporal accumulation halve taps; without a temporal resolve they only add noise
- Topics: temporal, filtering, bloom-blur
- Claim: Jimenez rotates and offsets sample patterns per pixel with interleaved gradient noise; with temporal supersampling (SMAA T2x) he dithers the noise per frame (`frameTick.x * IGN(pos) + frameTick.y`, frameTick.x = 0.5, frameTick.y alternating 0 and 0.5) to double the effective sample count; his DoF upsample's 9-tap full-res filter runs with temporal dithering at 5 taps. At 60 fps, flipping patterns without blending ("flicker very fast") may be enough for some filters, but filter radii must be conservative.
- Mechanism: each frame evaluates a different subset of the kernel; the temporal filter integrates the subsets, so per-frame cost falls while the converged kernel stays wide.
- Conditions: needs a temporal resolve (TAA, STP or the effect's own history with reprojection) after the stochastic pass; ghosting and disocclusion noise follow the history's quality; without accumulation the result shimmers. Bloom and blur passes before TAA in URP's order see unresolved noise (pass order: URR domain).
- Applies to: all pipelines with a temporal pass; all GPUs; all APIs.
- Unity 6.7: custom; URP motion blur already uses interleaved gradient noise per pixel (URS-F13); Core has `InterleavedGradientNoise(float2 pixCoord, int frameCount)` in `ShaderLibrary/Random.hlsl:93`, which already varies per frame.
- Implementation: offset or rotate taps by `IGN(pixel + frameIndex * 5.588238)`-style noise; halve the tap count; keep the radius.
- Verify: still-frame vs moving-frame comparison with TAA on and off; temporal variance per pixel.
- Evidence: E2 (Jimenez 2014 slides 119, 134)
- Sources: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx
- Overlaps: TMP domain owns TAA and history; consistent.

### FLT-F30: What Unity 6.7 ships for filtering, and what a custom effect must bring
- Topics: unity-compat, bloom-blur, downsampling
- Claim: built in: URP Bloom filters Gaussian, Dual, Kawase with Downscale Half/Quarter, High Quality Filtering, Max Iterations, Clamp (URS-F08..F10; F10, F14, F17 here); SSAO and GTAO blurs (Bilateral, Gaussian, Kawase; F26); SSR and surface-cache GI 2x2 bilateral upsampling (F27); Opaque Texture downsampling (2x bilinear, 4x box, rendering-engine/urp-settings.md); Core `Filtering.hlsl` B-spline bicubic sampling (F11). Internal only: `MipGenerator` Gaussian color pyramid and depth pyramid (F22). Not shipped: a public blur or pyramid API, Karis average, 36-texel 13-tap downsample, SPD, single-pass compute blur, SAT, nearest-depth upsampling, streak filters.
- Mechanism: URP's filters are fixed passes inside its post stack; a custom renderer feature has to add its own Render Graph raster or compute passes and shaders.
- Conditions: prefer the built-in Bloom when its filter fits; write custom passes only for effects URP lacks (UI or background blur, custom bloom quality, depth-aware half-res effects).
- Applies to: URP 17.7 (HDRP has its own compute post, URS-F30).
- Unity 6.7: as listed.
- Implementation: custom passes: `RenderGraph.AddRasterRenderPass` with `Blitter.BlitTexture` and a material per filter pass, or `AddComputePass`.
- Verify: Render Graph Viewer pass list; Frame Debugger.
- Evidence: E4 (URP and Core 17.7.0 sources cited in F02, F10, F11, F22, F26, F27; grep of both packages for blur, pyramid, bilateral, upsample)
- Sources: URP 17.7.0 and Core RP 17.7.0 paths above
- Overlaps: rendering-engine/post-processing.md and authoring/shaders-urp-features.md (Full Screen Pass, Render Graph skeleton): consistent.

## Rejected
- "Kawase is the fastest blur" without conditions (implied by Unity's Bloom manual wording in rendering-engine/post-processing.md): Arm measured Dual ahead of Kawase on Mali (F13); Intel's 1.5-3x Kawase win is against a same-resolution separable Gaussian, not against a pyramid (F06). Keep only conditioned statements.
- "SPD for bloom mips": SPD's 2x2-only reduce reproduces the box chain that pulsates (F19).
- Jimenez's slides as a source of bloom timing per resolution: the 0.35 ms Xbox One figure has no stated resolution; keep it only as an order of magnitude with that caveat.

## Open questions
- Does Unity 6.7's shader compiler keep `globallycoherent` on Vulkan (SPIR-V `Coherent`) and Metal (`coherent(device)`), as SPD and similar single-pass reductions require? Needs a compile check on the probe machine.
- Does any shipping Vulkan Android device report `subTexelPrecisionBits` = 4? (gpuinfo.org lookup or device query.)

## Discovered sources
- Kraus and Strengert, Pyramid Filters Based on Bilinear Interpolation (2007): cited by Jimenez for the B-spline equivalence of progressive upsampling.
- Masaki Kawase, Anti-Downsized Buffer Artifacts (CEDEC 2011): cited by Jimenez on resampling filters for bloom.
- Martin Mittring, The Technology Behind the Unreal Engine 4 Elemental Demo (SIGGRAPH 2012): 4-fetch downsample and sum-while-upsampling.
- Jordan Logan (AMD), GDC 2019 "A blend of GCN optimisation and colour processing": https://gpuopen.com/gdc-presentations/2019/gdc-2019-s5-blend-of-gcn-optimization-and-color-processing.pdf (cited in FidelityFX Blur source for the ring-buffer tile count).
