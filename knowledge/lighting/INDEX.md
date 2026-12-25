# Lighting

Lighting, GI, shadows and reflection cost. Open only the topics that match the task. Setup how-to: [authoring](../authoring/INDEX.md); scenes that look good: [recipes](../lighting-recipes/INDEX.md). 2D lights: [2D](../2d/2d-lights-profiling.md).

- [**Slow lights or shadows: start here**](lighting-profiling.md)

Realtime lights
- [Choose a rendering path](rendering-path-selection.md)
- [Cost of a light: range, overlap, cookies](light-assignment.md)
- [Many lights: city, dungeon, headlights](many-lights.md)
- [Fake a light or shadow](lighting-approximations.md)
- [Cameras and light basics](cameras-lights-shadows.md)
- [Built-In lights, shadows, probes](shadows-reflections-birp-lights.md)

Shadows
- [URP shadow settings](urp-shadows.md)
- [Too many shadow casters](shadow-casters.md)
- [Blocky lamp shadows, shadow atlas](shadow-atlas.md)
- [Blocky sun shadows, cascades](shadow-cascades.md)
- [Stripes and floating shadows, bias](shadow-bias-precision.md)
- [Soft shadows and their cost](shadow-filtering-pcf.md)
- [Lamps that never move: draw shadows once (script)](cached-lamp-shadows.md)
- [Contact hardening, contact shadows, own shadow cache](custom-shadows.md)

Baked light, probes, reflections
- [Mixed modes and lightmaps](lighting-lightmaps.md)
- [Lightmap memory and bake time](lightmap-memory.md)
- [GI systems and formats](gi-systems-lightmap-formats.md)
- [Probe and APV cost](probe-performance.md)
- [Probe update measurements](light-probe-updates.md)
- [Reflection probes](reflection-performance.md)
- [Surface Cache GI](surface-cache-gi.md)
- [Surface Cache measured cost](surface-cache-gi-tuning.md)
