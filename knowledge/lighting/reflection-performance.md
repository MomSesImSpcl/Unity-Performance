# Reflection probes: update spikes, memory and sampling cost

Unity 6.7 / URP 17.7. Open when reflection probes make the game lag, load slowly or take memory. Capture, filtering and reading are three separate costs. Slicing details: [probe rules](shadows-reflections-birp-lights.md). Screen-space reflections: [AO and SSR](../rendering-engine/urp-ao-ssr.md).

| Problem | Change |
| --- | --- |
| Spike when a realtime probe updates | Type Baked if the surroundings stand still |
| It must be realtime | Refresh Mode **Via Scripting**, call `RenderProbe()` only when something changed; Time Slicing **Individual Faces** |
| Each update is expensive | Resolution 128, a Culling Mask with only the large objects, shorter Far, shadow distance 0 |
| Several probes at once | one after the other: wait for `IsFinishedRendering(id)` with the id that `RenderProbe()` returned |
| Memory of the reflection atlas | lower resolution or fewer visible probes (below) |

An update draws the scene six times, with culling and shadows, and then filters the mips for rough surfaces. Slicing spreads that work and does not remove it; faces from different moments show seams when the light changes fast.

**Memory**
- Uncompressed 16-bit cubemap with mips: about 64 × R² bytes, so 4 MiB at 256 and 16 MiB at 512. A baked, compressed cubemap is much smaller.
- **Forward+ and Deferred+ with Probe Blending on** (off by default) copy every visible probe **uncompressed** into an atlas, about 85 × R² bytes: 1.3 MiB at 128, 5.3 at 256, 21 at 512. Compressing the cubemap does not help there.

**Reading**
- Forward blends at most 2 probes per object. The clustered paths blend more, only with Probe Blending on.
- Box Projection fits a rectangular room and costs a little math; in a room of another shape it is wrong too.
- Rough surfaces hide a low resolution, a mirror does not: use one probe with a high resolution for the mirror and small ones elsewhere.

Do not multiply reflections with the diffuse ambient occlusion, and do not expect screen-space reflections to show what is outside the picture.

Check the update spike and the steady cost separately, with several changed probes, a walk through a door and a camera cut.

Sources: [Unity probe performance](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/reflections/ref-probe-performance); ReflectionProbeManager.cs; [findings](../../research/lighting-shadow-performance/findings.md). Atlas figures are calculated.
