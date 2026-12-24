# Light probes and APV: memory, streaming spikes, day and night

Unity 6.7 / URP. Open when probe volumes take too much memory or the game stutters while they load. Setup: [probes and GI](../authoring/lighting-probes-gi.md). Measured cost of moving and rebuilding probes: [probe updates](light-probe-updates.md).

| Problem | Change |
| --- | --- |
| APV takes too much memory | **Memory Budget** (URP Asset > Lighting): Low about 17 MiB, Medium (default) 68, High 272 with L1; twice that with L2 |
| Two baked lightings blended | Scenario Blending adds a second pool: switch it off if nothing blends |
| APV slow on the GPU | Leak Reduction **Performance** (one sample) instead of Quality (default, one to three); L1 instead of L2 |
| Spike when a region loads | load cells ahead of the movement; fewer cells per frame; test a teleport from a cold start |
| Spike when a scene with Light Probe Groups loads | the tetrahedra are rebuilt: load scenes together, then update once |
| Bake too large | density: twice as fine on all three axes is about eight times the probes |

The memory comes from the size of the pool, whatever the scene loads (calculated, not measured). Probes hold soft, diffuse light: no moving direct shadows and no reflections.

**Day and night** needs four parts, and changing one does not change the others:

1. sun and its shadows: realtime;
2. bounce light: APV scenarios (same probe layout, other light), or sky occlusion for a changing sky;
3. reflections: refresh in steps, see [reflections](reflection-performance.md);
4. sky, fog and exposure.

- Fewer blended cells per frame lower the spike and make the change take longer.
- A scenario blends baked states; it cannot follow moved walls.
- Do not rebuild probes or call `DynamicGI` every frame. Enlighten realtime GI is deprecated in 6.7.

**Surface Cache GI** gives bounce light without a bake, but needs compute shaders and a lot of memory, and replaces lightmaps and APV on opaque surfaces: [limits](surface-cache-gi.md), [measured cost](surface-cache-gi-tuning.md). Its State **Disabled** stops the work, intensity 0 does not.

Check loaded cells, the memory peak, the slowest frame while streaming, light leaks and the seams between regions.

Sources: ProbeReferenceVolume.cs, ProbeBrickPool.cs; [APV options](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/probevolumes/options-override-reference); [findings](../../research/lighting-shadow-performance/findings.md)
