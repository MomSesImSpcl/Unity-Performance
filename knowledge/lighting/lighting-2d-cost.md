# 2D light/shadow work beyond light count

Unity 6.7 / URP 17.7. Reuse [2D batching/profiler rules](../2d/2d-lights-profiling.md); don't infer 2D cost from 3D Forward+ light counts.

A sorting-layer group can share light/shadow textures only with the same relevant light/caster set. Align Target Sorting Layers where visuals permit; a single differing caster/light can split groups. Each used blend style adds a light texture per group. Reduce styles, unnecessary overlap and texture Render Scale where acceptable. Increasing Max Light Render Textures can pre-render more groups together at higher memory, not eliminate their work.

Normal-mapped sprites require normal rendering and texture sampling; inspect Normal Textures and Normal Pass Time per group. Light resolution trades fill/bandwidth for smooth falloff detail; normal/shadow passes may have different extents, so inspect actual attachments rather than applying one scale formula to all textures. Orthographic/pixel-perfect rendering doesn't make light textures free; low resolution can shimmer or disagree with the sprite grid.

Shadow Caster 2D costs depend on affected lights and generated geometry, not only caster count. Composite Shadow Caster 2D groups children; verify the generated silhouettes/draws instead of assuming all children become one cheap draw. For tilemaps, static boundaries and simplified silhouettes avoid regenerating detailed geometry on every tile edit. Batch dirty edits and measure rebuild CPU separately from GPU shadow draws. Large conservative bounds can increase irrelevant light/caster tests.

Custom Light2D/Shadow2D materials add shader work and may alter batching; measure in the actual 17.7 renderer. Shadow materials are assigned to Light2D and require Enhanced geometry; switching that project setting rebuilds all casters, so do it in an isolated project first. Sprite masks, sorting layers and receiver masks affect visibility but aren't interchangeable with light/shadow batching. Keep blend styles and material variants bounded.

For inexpensive stylized 2D, compare baked gradients, vertex colors, emissive sprites, simple contact blobs and a small active light pool. Preserve silhouette, normal cues and sorting/occlusion; transparent quads can lose through overdraw.

Verify Light Batches, light/normal/shadow textures, caster DrawCount/triangles and pass times in the 2D Graphics Profiler, plus the Light Batching Debugger's differing sets. Test moving lights, tile edits, overlaps, pixel-grid motion and runtime-loaded variants. No new 2D native performance measurement is claimed here.

Sources: [Unity batching](https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/2d-urp/2d-index/2d-light-batching-debugger), [research limits](../../research/lighting-shadow-performance/benchmarks.md).
