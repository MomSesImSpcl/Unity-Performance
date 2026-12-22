## Light baker choice, noise, GI cache, probe count

Open when: choosing a baker, fighting bake noise or bake time, placing Light Probe Groups.

Setup steps: [Lighting setup](lighting-setup.md). Costs: [GI systems and lightmap formats](../lighting/gi-systems-lightmap-formats.md).

**Baker** (Project Settings > Graphics > Light Baker > Default Light Baker; scene Lightmapper only when Progressive Light Baker)
- **Progressive CPU is deprecated**, and Unity 6.7's render pipeline feature comparison marks Progressive GPU deprecated too: use Unity Compute Light Baker in URP and HDRP, Progressive GPU in the Built-In RP (no Compute Light Baker there). Changing backend can change the look.
- **Progressive GPU**: OpenCL 1.2, 2 GB dedicated VRAM, SSE4.1 CPU. If the scene needs more VRAM than the GPU has, bake time can rise significantly.
- **Unity Compute Light Baker**: URP and HDRP only, opt-in. With emulated ray tracing (no hardware RT) it can be slower than Progressive GPU; no GPU choice; no interactive preview.
- It has no Environment or Anti-aliasing Samples: raise **Direct Samples** for noisy environment or emissive light. Bounces end by Russian roulette. For many large terrains it ray-marches the heightfield instead of triangulated terrain; LOD Groups pick the GI LOD.

**Noise**
- Direct Samples: noisy area-light soft shadows. Indirect Samples: noisy indirect areas and emissives. Environment Samples (Progressive only): noisy HDRI. Bake time grows linearly with samples.
- Debug with Filtering **None**. Gaussian blurs (large radius leaks). A-Trous keeps edges, suits high sample counts and denoising, not noisy HDR lightmaps. Denoisers: OIDN (Intel, any vendor, Windows/macOS/Linux), Optix (Nvidia GPUs only, Windows), RadeonPro (AMD, any vendor, Windows/Linux).

**GI cache**: shared by all projects on the machine; reuse needs similar content and the same backend; copy the GiCache folder to another machine to skip recomputing. Do not bake in several Editor instances at once (cache grows fast, bakes can fail). Clear only as a last resort, via GI Cache preferences.

**Light Probe Group placement**
- Few probes, enough to catch lighting changes: fewer means less data and compute. Dense where light is complex (near buildings, strong contrast), sparse where uniform (roads).
- A regular 3D grid is simple but likely wastes memory on redundant probes; where light barely changes, fewer spread-out probes are more efficient.
- Make it a 3D volume with at least two vertical layers, even for ground-plane play (a flat set forms no usable tetrahedra).
- Use a dedicated empty GameObject for the group.
- With Enlighten (deprecated in 6.7) and moving lights, go dense where lights move; few probes in static areas.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/choose-a-render-pipeline/feature-comparison, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmapping/baking-before-runtime/configure/progressive-lightmapper, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmapping/baking-before-runtime/configure/unity-compute-light-baker, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/troubleshooting-direct-indirect-noise, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmap-data/gicache, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/light-probes/class-light-probe-group
