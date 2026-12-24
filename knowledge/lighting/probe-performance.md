# Probe, APV and changing-lighting cost

Unity 6.7. Preserve measured [tetrahedralization/runtime-probe results](light-probe-updates.md); don't substitute estimates for those figures. [Surface Cache GI tuning](surface-cache-gi-tuning.md) retains its original measured configuration.

Light Probe Groups store low-frequency diffuse SH sampled through tetrahedra; they don't replace view-dependent specular or moving direct shadows. Keep a volumetric layout, denser near lighting changes and sparse in uniform areas. Loading/unloading probe-bearing scenes requires the appropriate tetrahedralization update; batch scene changes and choose sync/async behavior using the existing evidence. Updating every object's probe topology each frame is a different and usually wasteful workload.

**APV memory** is set by Memory Budget (URP Asset > Lighting), whatever the scene loads: Low about 17 MiB, Medium (default) 68, High 272 for L1, twice that for L2 (calculated from the pool size). Scenario blending adds a second pool. Doubling a uniformly sampled region's density on all three axes can multiply probes by about eight. L1 versus L2 SH, per-vertex versus per-pixel evaluation and leak reduction trade directional/spatial detail for bandwidth/ALU. Leak Reduction **Quality** is the default and samples one to three times; Performance samples once: try it first.

Budget disk→CPU and CPU→GPU streaming separately; preload cells for expected movement, test cold storage/camera teleports and cap upload work. Scenario blending can hold extra data and process cells over multiple frames: fewer blended cells per frame reduces spikes while increasing transition latency. Scenarios need compatible bake layouts; they interpolate baked states, not arbitrary new geometry. Sky occlusion can support changing sky light, but adds bake/runtime data and has defined limitations.

For dynamic day/night, separate direct sun/shadows, diffuse indirect/scenario/sky, specular probes and exposure. Updating one doesn't update the others. Throttle expensive reflection/ambient updates with dirty tracking and maximum latency. Do not call DynamicGI/probe rebuild APIs per frame expecting free dynamic GI; Enlighten is deprecated in 6.7.

Surface Cache GI uses per-frame patch tracing and screen filtering, replaces opaque lightmap/APV indirect and has a significant scene-data memory footprint. Its override State Disabled stops work; intensity zero doesn't. Use the existing source/measurement limits before adopting it.

Verify CPU topology/update work, APV GPU sampling, loaded cells/scenarios, memory peak and p95 streaming spikes, alongside leaks, seams and transition latency.

Sources: [APV options](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/probevolumes/options-override-reference), [source findings](../../research/lighting-shadow-performance/findings.md).
