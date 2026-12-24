## Shadow, reflection probe and Built-In light costs

Lights or shadows are slow: [what to change first](lighting-profiling.md).

URP shadow settings: [URP shadow cost](urp-shadows.md). Cameras and casters: [Cameras, lights and shadows](cameras-lights-shadows.md).

- **Realtime shadows** render every possible caster into the shadow map, then the receivers. Soft shadows cost more than hard shadows, but only on the GPU, with little extra CPU work.
- **Expensive casters**: if realtime shadows from complex geometry cost too much, cast them from low-LOD meshes or primitives.
- **Light bleeding** (Normal Bias can cause it): setting Cast Shadows to **Two Sided** can help but can add rendering overhead. Tune bias values by eye; a too-low Shadow Near Plane Offset shows holes in shadows.
- **Shadow pancaking** raises depth precision and reduces acne, but large triangles crossing the near plane get clamped and cast wrong shadows: raise Shadow Near Plane Offset or tessellate them.
- **Flicker far from the origin**: Project Settings > Graphics > Culling Settings > Camera-Relative Culling > Shadows.
- **Reflection Probe cost**: 6 cubemap faces per probe, rendered once per bounce level. Higher Resolution costs more render time: lower it where detail matters less (small or distant reflectors).
- **Realtime probe memory**: not compressed in memory, depends on Resolution and HDR; sampling is usually costlier than baked probes. Baked probes: Compression (Lighting window > Environmental Lighting > Reflections) cuts render time and GPU memory.
- **Realtime Refresh Mode**: Every Frame is the most expensive; On Awake for scenes built at runtime that then stay unchanged; Via Scripting skips updates for small or very distant objects.
- **Time Slicing** (with Every Frame): All Faces at Once takes 9 frames, Individual Faces 14 (lowest per-frame cost, visible lag on abrupt changes such as a lamp switching on), No Time Slicing 1 (reflections stay in sync, but the cost can be prohibitive).
- **[Built-In RP] Per-pixel lights**: lower Quality > Pixel Light Count or set a Light's Render Mode to Not Important to demote lights to per-vertex or SH; Important forces per-pixel. Prioritize lights that matter (driving game: car headlights per-pixel, not rear lights or distant lampposts).
- **[Built-In RP]** Combined meshes lit by different per-pixel lights pay for every light on every part. Custom shader Pass tag `OnlyDirectional` excludes per-vertex and SH lights.
- **[Built-In RP]** Forward lets only the brightest directional light cast shadows in some shaders; for more shadow-casting lights use Deferred Shading, or the `fullforwardshadows` surface shader directive in your own shaders.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/shadows/shadow-performance, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/reflections/ref-probe-performance, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting-optimize-builtin
