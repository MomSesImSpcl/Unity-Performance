# Diagnose particle appearance

Unity 6.7. Compare a fixed-seed effect with one layer active, a simple debug material, and the gameplay camera at intended distance. Each row gives cause → check → correction; restore disabled features after diagnosis.

| Symptom | Diagnostic and correction |
| --- | --- |
| Visible squares / dark borders | Inspect texture alpha, straight vs premultiplied blend and atlas mips. Use transparent edges with color dilation/padding, correct blend, test compression; don't solve it by adding particles |
| Pink / Player-only missing | Check shader compilation, pipeline target, included variants and serialized material references. Use the project's compatible shader; [build settings](../rendering-engine/shader-build-settings.md) |
| Gradients ignored | Set white Start Color/material tint, display vertex color in shader. Restore Color and correct custom-stream packing; check zero alpha and multiply chain |
| Glow disappears on white | Isolate additive material against bright background. Use a colored/alpha core or outline plus additive halo; more bloom will not supply contrast |
| Smoke flat / too thin | Check alpha blend, density mask, camera angles, lighting and layers. Use asymmetric flipbooks, varied size/age, lit/baked lighting when justified; overlapping more cards increases fill cost |
| Fire looks like circles | Hide glow layer; inspect silhouette. Use directional flame masks, upward acceleration, shortening/shrinking tops and broken edges; [fire recipe](../particle-recipes/campfire.md) |
| Weak impact / too noisy | View greyscale at distance and scrub timing. Align short flash with contact, delay low-contrast tails, remove competing layers; [composition](composition.md) |
| Repetitive motion | Inspect identical birth times, random seed, ranges and loop seams. Stagger lifetimes/phase and constrain noise to the intended flow; do not use unstable random jitter |
| Sparks move like smoke | Disable Noise and look at gravity/drag. Start directional, accelerate down, fade fast; use stretched geometry along velocity |
| Mesh rotated / invisible face | Check local axes, pivot, Shape alignment, 3D Rotation, negative scale and winding. Debug with one-sided material and axis markers; two-sided shading doubles some work |
| Sorting artifacts / clipping | Check depth test, soft depth fade, near clip, per-system vs per-particle sort. Separate opaque core and soft layers; sorting cannot fix all interpenetration. Avoid enabling ZWrite as a blanket repair |
| Pipeline/Editor/Player mismatch | Compare camera exposure, quality asset, renderer, color space, shader variants and texture platform import. Test a target Player; Editor appearance alone is insufficient |

More: [materials](materials.md), [textures](textures.md), [runtime diagnosis](troubleshooting-runtime.md). Every visual repair should be rechecked for screen coverage and shader cost: [quality](quality.md).

Sources: [Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRendererModule.html), [streams](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVertexStreams.html), [texture importer](https://docs.unity3d.com/6000.7/Documentation/Manual/class-TextureImporter.html).
