# Notes for own renderers: light lists, shadow architectures, GI

General graphics knowledge, moved out of the knowledge base because it only helps someone who writes a renderer. Not tested in Unity, no measurements.

## Custom tiled, clustered and stochastic light assignment

General graphics research; distinguish it from URP's CPU clustering. Apply when measured assignment/evaluation work exceeds the stock path's design limits and a custom renderer is justified.

Tiled deferred groups pixels in 2D screen tiles; depth bounds tighten the tile frustum but a foreground/background discontinuity can include much empty space. Clustered shading adds depth slices, optionally normal cones, so lists can better bound 3D coverage. Forward shading can consume the same lists without a G-buffer; deferred separates material/geometry from light evaluation. Light-volume rendering instead rasterizes each light's bounded region with depth/stencil tests; large overlap repeats work.

A GPU builder reads depth or geometric bounds, conservatively tests light spheres/cones, and writes per-tile/cluster lists or bit masks. Bound capacity and define overflow fallback; silently dropping lights is a quality failure. Use count/prefix-sum/fill or bounded atomic allocation, avoiding global contention. Inspect occupancy, wave divergence and shared-memory usage: smaller clusters improve rejection but increase metadata/build work. Hierarchical light assignment/spatial trees help large counts; rebuilding them is not free.

Depth bounds and Hi-Z can reject work only when their depth convention, conservative reduction and screen coverage match the use. Transparent particles may lie outside opaque-depth bounds. Normal-cone rejection is invalid for two-sided/translucent receivers without a conservative policy. Near-plane intersections need robust bounds. Coherent light ordering can improve branch/cache behavior; no wave width or shared-memory size is universal.

Stochastic light selection estimates direct lighting from a subset with known selection probabilities; use correct PDF weights to avoid biased energy. ReSTIR/RTXDI resamples weighted candidates and spatial/temporal reservoirs; visibility, reuse compatibility, reservoir weight normalization and disocclusion are essential. Histories/denoising and acceleration structures add memory/work, and stale visibility can bias the result. It is not just choosing the nearest K lights or an available stock URP mode.

Verify against a brute-force/reference image on bounded scenes, including overflow, thin lights, cuts and motion. Measure assignment, shading, visibility and denoise separately; compare equal error/quality. Original paper/demo performance is not a prediction for Unity or mobile.

Sources: [clustered shading](https://www.cse.chalmers.se/~uffe/clustered_shading_preprint.pdf), [ReSTIR](https://research.nvidia.com/labs/rtr/publication/bitterli2020spatiotemporal/), [pinned code studies](repositories.md).

## Advanced shadow architectures and their adoption cost

Research/custom renderer guidance. These are not URP toggles or established wins for every Unity project. Start with caster reduction, cascades, and fixed PCF.

- **SDSM** analyzes receiver depth/distribution to fit cascades. Reductions, conservative bounds, camera-change handling and synchronization/indirect submission must be budgeted. Immediate GPU-to-CPU readback can erase the benefit; stale bounds can clip shadows.
- **Irregular Z-buffer shadows** place samples according to visible receivers rather than a uniform light image. They address perspective aliasing but need irregular data structures, scatter/visibility construction and bounded storage. Primitive/sample distribution and contention determine cost. This is a different renderer, not a texture-resolution setting.
- **Virtual shadow maps** allocate small pages of very high virtual-resolution maps where needed; page tables, request generation, physical pool management, invalidation and filtering across page boundaries replace a simple atlas. Static residency can save redraws, while moving lights/casters, foliage/deformation, camera cuts and overflow can thrash the cache. Unreal's implementation is an example, not a Unity package or comparable benchmark.
- **Ray-traced shadows** trace visibility to sampled area-light positions; samples × rays, acceleration-structure build/update, alpha-tested traversal, denoising and histories all contribute. Hardware RT and pipeline/API support are required for practical paths; compute emulation is a distinct workload. More accurate occlusion does not guarantee low noise or low latency. Stock URP raster shadows do not gain this by enabling a shader keyword.
- **Hybrid shadows** retain raster/cached distant visibility and trace important near/contact regions. Define transition ownership, matching light sizes, bias, temporal validity and fallback where RT is absent. Avoid double-darkening visibility at the seam.

Adopt only after a target capture shows the current map architecture cannot meet the required visual/budget constraints. Prototype one light/view, then pressure-test dynamic content and capacity. Include engineering cost, memory peak and worst-frame behavior in the decision, not just average receiver time.

Verification: compare silhouettes/contact, moving geometry, off-screen occlusion, cuts and worst-case residency; report source review, compile, visual and performance evidence separately. No production implementation or new native performance claim is supplied for these architectures.

Sources: [MJP/SDSM](https://therealmjp.github.io/posts/shadow-maps/), [virtual shadow maps](https://docs.unrealengine.com/5.6/en-US/virtual-shadow-maps-in-unreal-engine/), [source/research limits](findings.md).

## GI algorithms: where work and error move

Research/custom rendering unless explicitly provided by the target pipeline. Start with established Unity probe/GI options and GI systems; avoid a second active indirect-light solution unintentionally.

SH represents smooth angular diffuse irradiance with a small basis: order L2 uses nine coefficients per color; evaluate a polynomial of the surface normal. It loses high-frequency directional visibility and cannot encode sharp specular. Irradiance caches/probes reuse spatially sparse lighting and interpolate it; placement, validity/visibility and cache updates matter as much as evaluation ALU. Thin walls and abrupt lighting changes expose leaks.

DDGI traces rays from probes, stores directional irradiance/distance statistics, then interpolates with visibility weighting. Work scales with updated probes × rays/probe plus acceleration-structure changes, atlas updates and filtering. Stagger probes to bound work but report settling latency; moving occluders, probe relocation/invalidation and hysteresis need tests. RTXGI's reference architecture is not a stock URP mode or proof of cost on this PC.

Screen-space GI reuses camera-visible depth/color; off-screen and hidden lighting is absent, so it needs fallback and disocclusion handling. Voxel GI represents scene/radiance in a volume with mip/cone queries; voxelization, dynamic updates, memory and thin-geometry leakage limit scale. Radiance caches amortize expensive directional lighting queries over space/time; invalidation, storage and temporal lag remain. Surface Cache GI is Unity's separate surface-patch implementation, with its documented restrictions and existing measurements.

Hybrid ray-traced GI can combine raster visibility, screen traces, probes/caches and RT fallback. Budget acceleration structure build/update, trace count, spatial denoising and temporal histories; high-quality output can depend on latency and reconstructed samples. Spatial denoising needs depth/normal/visibility guidance to avoid crossing walls; temporal accumulation must reject stale history on cuts, disocclusion and lighting changes.

Ambient occlusion darkens missing indirect visibility; CACAO/XeGTAO do not provide full multi-bounce GI. Specular occlusion, diffuse irradiance and reflection fallback must be composed consistently, not multiplied together blindly. Existing AO/SSR owns Unity feature/cost detail.

Verify against reference lighting, then separate update, trace, resolve/filter and memory costs. Source/paper review and theoretical scaling are not native measurements or production readiness.

Sources: [RTXGI](https://github.com/NVIDIAGameWorks/RTXGI-DDGI), [Filament](https://google.github.io/filament/main/filament.html), [pinned studies](repositories.md).
