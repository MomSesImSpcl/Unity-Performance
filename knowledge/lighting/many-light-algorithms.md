# Custom tiled, clustered and stochastic light assignment

General graphics research; distinguish it from [URP's CPU clustering](light-assignment.md). Apply when measured assignment/evaluation work exceeds the stock path's design limits and a custom renderer is justified.

Tiled deferred groups pixels in 2D screen tiles; depth bounds tighten the tile frustum but a foreground/background discontinuity can include much empty space. Clustered shading adds depth slices, optionally normal cones, so lists can better bound 3D coverage. Forward shading can consume the same lists without a G-buffer; deferred separates material/geometry from light evaluation. Light-volume rendering instead rasterizes each light's bounded region with depth/stencil tests; large overlap repeats work.

A GPU builder reads depth or geometric bounds, conservatively tests light spheres/cones, and writes per-tile/cluster lists or bit masks. Bound capacity and define overflow fallback; silently dropping lights is a quality failure. Use count/prefix-sum/fill or bounded atomic allocation, avoiding global contention. Inspect occupancy, wave divergence and shared-memory usage: smaller clusters improve rejection but increase metadata/build work. Hierarchical light assignment/spatial trees help large counts; rebuilding them is not free.

Depth bounds and Hi-Z can reject work only when their depth convention, conservative reduction and screen coverage match the use. Transparent particles may lie outside opaque-depth bounds. Normal-cone rejection is invalid for two-sided/translucent receivers without a conservative policy. Near-plane intersections need robust bounds. Coherent light ordering can improve branch/cache behavior; no wave width or shared-memory size is universal.

Stochastic light selection estimates direct lighting from a subset with known selection probabilities; use correct PDF weights to avoid biased energy. ReSTIR/RTXDI resamples weighted candidates and spatial/temporal reservoirs; visibility, reuse compatibility, reservoir weight normalization and disocclusion are essential. Histories/denoising and acceleration structures add memory/work, and stale visibility can bias the result. It is not just choosing the nearest K lights or an available stock URP mode.

Verify against a brute-force/reference image on bounded scenes, including overflow, thin lights, cuts and motion. Measure assignment, shading, visibility and denoise separately; compare equal error/quality. Original paper/demo performance is not a prediction for Unity or mobile.

Sources: [clustered shading](https://www.cse.chalmers.se/~uffe/clustered_shading_preprint.pdf), [ReSTIR](https://research.nvidia.com/labs/rtr/publication/bitterli2020spatiotemporal/), [pinned code studies](../../research/lighting-shadow-performance/repositories.md).
