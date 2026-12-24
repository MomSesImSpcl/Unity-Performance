# Prefilterable shadow maps: VSM, ESM, EVSM, MSM

Custom renderer/shaders, not stock URP quality settings. Apply when large filters/anisotropy justify prefiltering and extra storage. All need depth-to-statistics construction plus filtering/mips and a receiver reconstruction; a single final texture fetch excludes that producer cost.

| Method | Principle and base storage examples | Limits |
| --- | --- | --- |
| Variance (VSM) | Mean μ=E[z], second moment E[z²]; variance=max(E[z²]-μ²,ε). For t>μ, visibility bound σ²/(σ²+(t-μ)²); t≤μ lit. RG32F = 8 B/texel | Light bleeding, cancellation/precision; variance floor and remapping trade detail for stability |
| Exponential (ESM) | Filter exp(cz), estimate with the inverse receiver warp; one R32F = 4 B/texel | Exponential overflow/underflow; fails with mixed depth distributions; not a hard comparison |
| EVSM | Positive/negative exponential warps and variance bounds; 2/4 channels, RGBA32F = 16 B/texel | More bandwidth/filter work; FP16 exponent must keep squared moments representable |
| Four-moment (MSM) | E[z], E[z²], E[z³], E[z⁴] with a moment-problem bound; optimized RGBA16 UNORM = 8 B/texel or RGBA32F = 16 | Numerical conditioning, moment/depth bias, residual bleeding; use published optimized quantization and errata |

These are uncompressed format arithmetic, excluding mips, depth/MSAA surfaces, ping-pong buffers and alignment. A full mip chain adds about one third for large square maps. Capability/filterability differs by API and format. Blur each atlas tile with borders to avoid cross-light bleeding; constrain mip footprints. Moment values need defined depth domains and normalized filter weights.

VSM's bound is not exact shadow visibility. Clamping/remapping the result reduces bleeding while erasing some genuine soft detail. ESM/EVSM exponents depend on depth range/precision; copying a 32-bit exponent into half can overflow even if the first moment fits. MSM is not simply four PCF samples; it needs the reconstruction math and biases. Avoid reproducing an incomplete solver from a short snippet.

Prefer low PCF for small kernels or bandwidth-constrained devices. Verify lit/shadowed planes, multiple depth layers, extreme ranges, animated contact, atlas/mip edges and finite outputs. Measure construction, blur and receiver work plus peak memory at comparable quality. Paper/demo timings are not Unity measurements.

Sources: [GPU Gems VSM](https://developer.nvidia.com/gpugems/gpugems3/part-ii-light-and-shadows/chapter-8-summed-area-variance-shadow-maps), [MSM and errata](https://momentsingraphics.de/I3D2015.html), [MJP correction](https://therealmjp.github.io/posts/shadow-sample-update/).
