# Separable Gaussian blur

Open when: writing or tuning a Gaussian blur or picking its tap count.

[Filters](downsample-upsample-filters.md). [Bloom](bloom.md). [Bandwidth](bandwidth-math.md). [Compute blur](postfx-compute.md). [Sampling](../shaders/texture-sampling.md).

- **Separate the axes**: an NxN Gaussian is an H pass and a V pass of N taps: fetches per pixel fall from N² to 2N. Cost: a second pass writes and rereads an intermediate, 4 x bytes per pixel per blur (theory). On tilers each pass is a store and reload, so a tiny kernel (3x3, a 4-tap tent) can move fewer bytes as one 2D pass. Bilateral weights do not separate. Unity: URP Gaussian bloom does it, folding the 2x downsample into the H pass; custom blurs need two raster passes. Verify: bytes per pass.
- **Bilinear pairing**: one bilinear fetch reads adjacent texels with weights w1, w2 at offsets o1, o2 as weight w1 + w2 at offset (o1·w1 + o2·w2) / (w1 + w2). A symmetric 2r+1 kernel needs r+1 fetches (odd r: split the centre weight to both sides). 9-tap binomial: offsets 0, ±1.3846153846, ±3.2307692308, weights 0.2270270270, 0.3162162162, 0.0702702703; about 60% faster than 9 discrete taps on a Radeon HD 5770 (OpenGL, resolution not stated). Helps fetch-bound passes only (same texels reach DRAM). URP: bloom V pass, SSAO blurs.
- **Pairing limits**: hardware quantizes the bilinear fraction (D3D11 at least 8 bits; Vulkan core 4, Roadmap 2022 and 1.4 profiles 8), so each pair's split is off by up to 0.2% at 8 bits, 3.1% at 4 (theory; energy kept). Only positive weights pair (not sharpen, Lanczos, Catmull-Rom); filterable formats only. On scaled or padded targets clamp paired UVs to the valid area, as URP's `ClampUVForBilinear` does. Verify: image diff paired vs discrete on device.
- **Sigma sets taps** [DEFAULT]: N ≈ 2⌈3σ⌉+1; ±3σ holds 99.7% of the mass, ±2σ 95.4%. Fewer taps truncate (dark unnormalized, boxy normalized); more waste fetches. Binomial row n has σ = √n/2. Chained blurs add variances: σ² = Σσᵢ². HDR tails matter (1000 nits x 1e-4 shows); 8-bit tails under 1/255 can go. Compute weights once on the CPU (exp(-x²/2σ²)), normalize over kept taps, pair, upload as constants.
- **Downsample before widening**: σ texels at half resolution equal 2σ at full, so a quarter of the pixels need half the taps. Intel, 127x127 on 2560x1600, R9-290X, OpenGL: about 3 ms full, 0.5 half, 0.17 quarter. Below about 7x7 half-res blurs look blocky: keep those full-res. Mobile: no wide kernels at full resolution (2% texture cache hits on Mali-T760). URP: Bloom Downscale.
- **Example** (H or V by `_Dir`, with `Blit.hlsl` and `#pragma vertex Vert`):

```hlsl
float2 _Dir;
#define TAP(o) SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, i.texcoord + (o), 0)
half4 Frag(Varyings i) : SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float2 d = _Dir * _BlitTexture_TexelSize.xy;
    float2 a = d * 1.3846153846, b = d * 3.2307692308;
    return TAP(0) * 0.2270270270 + (TAP(a) + TAP(-a)) * 0.3162162162
         + (TAP(b) + TAP(-b)) * 0.0702702703;
}
```

Sources: https://www.rastergrid.com/blog/2010/09/efficient-gaussian-blur-with-linear-sampling/, https://www.intel.com/content/www/us/en/developer/articles/technical/an-investigation-of-fast-real-time-gpu-based-image-blur-algorithms.html, https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm, https://raw.githubusercontent.com/KhronosGroup/Vulkan-Docs/main/chapters/limits.adoc, com.unity.render-pipelines.universal@17.7.0 Shaders/PostProcessing/Bloom.shader
