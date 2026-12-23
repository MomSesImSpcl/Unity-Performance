# Filter neighborhoods, edges and source pixels

Unity 6.7. Define actual source dimensions/viewport, filter domain, kernel weights, boundary policy and output ownership. Offset normalized UV by `pixelOffset/sourceSize`; display size and reduced-resolution source size can differ.

**Graph:** Screen Position/default UV → Add each texel offset → URP Sample Buffer or owned input sample → Multiply weight → Add → Divide total weight → Base Color. **HLSL:** same weighted neighborhood using the pipeline's source sampler/scale/stereo conventions. Constant-color input must remain constant for a normalized smoothing filter.

Reuse the authoritative algorithms: [Gaussian](../post-processing/separable-gaussian.md), [box/Kawase/dual/pyramids](../post-processing/downsample-upsample-filters.md), [depth-aware upsampling](../post-processing/bilateral-upsampling.md). A blur pyramid needs explicit down/up filtering; automatic box mips are not identical to a Gaussian pyramid. Bloom extraction/composition is separate from the blur kernel.

**Edges:** Sobel X weights `[[-1,0,1],[-2,0,2],[-1,0,1]]`, transpose for Y; Scharr uses `[[-3,0,3],[-10,0,10],[-3,0,3]]` with deliberate normalization/thresholds. Magnitude from the gradients becomes a mask. Color edges include painted detail; depth/normal edges need matching representation/decoder. Threshold depth relative to distance where required. Object IDs separate coplanar objects that depth/normals cannot distinguish.

**Sharpen:** original + strength*(original-lowpass); guard overshoot/halos/negative-HDR handling. **Kuwahara-like illustration:** compare bounded local regions' mean/variance, choose/blend lower-variance regions; color domain and region size affect painterly appearance. Directional/anisotropic versions need an orientation field; don't call a simple box filter an oil-painting solver.

**Depth-aware:** multiply spatial weights by depth/normal similarity, renormalize; low weights need a safe fallback. This reduces cross-edge bleed but cannot reconstruct missing occluded/transparent content. Radius 0 returns identity; fixed/odd kernel bounds, subpixel radii and per-axis resolution need explicit policies.

For multipass blur read/write different graph textures and preserve descriptors/alpha as intended. A stable paused-menu capture can be reused; animated backgrounds need updates. [Menu recipe](../post-processing-recipes/menu-blur.md), [temporal](temporal-history.md).

Test constant, impulse, checker, thin silhouette, text, gradients and multiple resolutions; inspect minification/flicker during motion. Derivatives belong to fragment evaluation and are not an automatic compute/vertex antialiasing strategy. [Existing sampling](../shaders/texture-sampling.md).

Sources: [Roystan outlines](https://roystan.net/articles/outline-shader/), [existing screen-space algorithms](../post-processing/screen-space-effects.md), installed URP filter shaders.
