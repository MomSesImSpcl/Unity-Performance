# Lights and Trails modules

Unity 6.7; `ps.lights`, `ps.trails`, `ParticleSystemRenderer.trailMaterial`.

**Lights**: assign a Light prefab. Ratio selects the fraction of particles; Random Distribution makes it probabilistic instead of periodic. Use Particle Color tints light color; Size Affects Range and Alpha Affects Intensity tie illumination to particle evolution; Range/Intensity Multipliers give curves. Maximum Lights caps real lights. A single coordinated light often supplies a campfire/explosion's illumination more cheaply than per-particle lights. Emission/bloom alone does not light geometry. [Light and module cost](../vfx/particle-system-cost.md).

**Trails**: Particle mode leaves one trail behind each selected particle (Ratio); Ribbon connects particles ordered by age. Ribbon Count partitions connections; Split Sub Emitter Ribbons separates different parent-particle histories. Trail Lifetime is a multiplier of particle lifetime, not a fixed number of seconds. Minimum Vertex Distance controls sampling density; small values make smooth curves but more geometry. World Space can leave vertices behind even with local particle simulation.

Die With Particles off lets the tail drain after the head dies; root pooling must wait for the remaining trail. Size Affects Width/Lifetime changes meaning when particle size animates. Inherit Particle Color and Color over Lifetime color the trail; Width/Color over Trail shape its length. Texture modes Stretch, Tile, Repeat per Segment and Distribute per Segment need matching UV assumptions. Generate Lighting Data adds normals/tangents for lit materials; skip it for an unlit trail. Assign a Trail Material separately from the particle material; Renderer Mode None can render trails alone.

In the [6000.7.1f1 Player probe](../../research/particles/followup-validation.md), `GetParticles` retained four expired records while trail geometry and `IsAlive(true)` remained active. Do not equate `particleCount` with living heads; inspect remaining lifetime and actual tail completion.

For a sword sweep choose a Trail Renderer or explicit ribbon when a single moving edge is needed, not many particle trails. For a rocket's independent sparks use particle trails. Clear before teleport/reuse; never connect points from unrelated pooled instances. Tight curves need enough samples, while low frame rate can still leave large steps. [Trail technique](../particle-techniques/trails-ribbons.md), [lifecycle](lifecycle.md).

Sources: [Lights](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysLightsModule.html), [Trails](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTrailsModule.html).
