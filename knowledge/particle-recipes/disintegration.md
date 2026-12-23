# Disintegration, materialization and particle morphs

ID: fx.disintegration. Family: transformation. Keywords: dissolve, soul extraction, nanobots, sprite disintegration, morph. [Conventions](reading-recipes.md); suggested 2 m object over 1 s, camera 4–8 m. Assets: shared dissolve mask, source mesh/sprite, debris/mote mask; optional point cache.

Hierarchy `Object/DissolveMaterial,EdgeMotes,DetachedDust`. Share one normalized Progress parameter between surface shader and emission mask. Shader threshold erodes the object; a narrow edge band brightens or emits motes. Surface particles spawn near the advancing threshold, then leave in World space with small normal velocity and directional drift.

Suggested edge motes: 20–40/s only while front moves, life 0.3–0.8 s, size 0.02–0.06 m, fade/shrink; dark physical dust or emissive energy depending on style. A few coherent fragments can retain identity. Spawning randomly over the whole body at all times breaks the dissolving-front story.

CPU Shuriken route samples readable mesh/mask data during setup and uses cached data; VFX Graph can keep dense sampling/morph work on GPU. Shader fragment positions are not automatically available to a CPU emitter. Skinned attachment requires ongoing surface sampling, not Local space alone. [Surface/morph technique](../particle-techniques/surface-morph.md).

Materialization reverses surface progress and adds inward motes, but gameplay visibility/collision must have explicit timing. Morph source/destination clouds use stable point indices and matched transforms; do not resample every frame. Soul extraction = small object-aligned wisps traveling to a controlled target, not a gameplay pickup driven by particle noise.

Minimal/low: material dissolve + sparse edge sparks; high: point-cache/skinned GPU sampling, richer fragments. Pool resets progress, source references and hidden renderers. Particles far from dissolve front → debug identical mask coordinates and threshold in shader/emitter. [Quality](../particle-authoring/quality.md).

Sources: [Custom Data](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysCustomDataModule.html), [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html), [VFX Graph](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/index.html).
