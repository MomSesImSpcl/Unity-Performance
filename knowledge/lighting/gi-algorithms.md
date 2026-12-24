# GI algorithms: where work and error move

Research/custom rendering unless explicitly provided by the target pipeline. Start with established [Unity probe/GI options](probe-performance.md) and [GI systems](gi-systems-lightmap-formats.md); avoid a second active indirect-light solution unintentionally.

SH represents smooth angular diffuse irradiance with a small basis: order L2 uses nine coefficients per color; evaluate a polynomial of the surface normal. It loses high-frequency directional visibility and cannot encode sharp specular. Irradiance caches/probes reuse spatially sparse lighting and interpolate it; placement, validity/visibility and cache updates matter as much as evaluation ALU. Thin walls and abrupt lighting changes expose leaks.

DDGI traces rays from probes, stores directional irradiance/distance statistics, then interpolates with visibility weighting. Work scales with updated probes × rays/probe plus acceleration-structure changes, atlas updates and filtering. Stagger probes to bound work but report settling latency; moving occluders, probe relocation/invalidation and hysteresis need tests. RTXGI's reference architecture is not a stock URP mode or proof of cost on this PC.

Screen-space GI reuses camera-visible depth/color; off-screen and hidden lighting is absent, so it needs fallback and disocclusion handling. Voxel GI represents scene/radiance in a volume with mip/cone queries; voxelization, dynamic updates, memory and thin-geometry leakage limit scale. Radiance caches amortize expensive directional lighting queries over space/time; invalidation, storage and temporal lag remain. Surface Cache GI is Unity's separate surface-patch implementation, with its documented restrictions and existing measurements.

Hybrid ray-traced GI can combine raster visibility, screen traces, probes/caches and RT fallback. Budget acceleration structure build/update, trace count, spatial denoising and temporal histories; high-quality output can depend on latency and reconstructed samples. Spatial denoising needs depth/normal/visibility guidance to avoid crossing walls; temporal accumulation must reject stale history on cuts, disocclusion and lighting changes.

Ambient occlusion darkens missing indirect visibility; CACAO/XeGTAO do not provide full multi-bounce GI. Specular occlusion, diffuse irradiance and reflection fallback must be composed consistently, not multiplied together blindly. [Existing AO/SSR](../rendering-engine/urp-ao-ssr.md) owns Unity feature/cost detail.

Verify against reference lighting, then separate update, trace, resolve/filter and memory costs. Source/paper review and theoretical scaling are not native measurements or production readiness.

Sources: [RTXGI](https://github.com/NVIDIAGameWorks/RTXGI-DDGI), [Filament](https://google.github.io/filament/main/filament.html), [pinned studies](../../research/lighting-shadow-performance/repositories.md).
