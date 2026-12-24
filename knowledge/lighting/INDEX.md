# Lighting

Lighting, GI, shadows and reflection cost. Open only the topics that match the task. Setup how-to: [authoring](../authoring/INDEX.md); scenes that look good: [recipes](../lighting-recipes/INDEX.md).

- [Cameras, lights and shadows](cameras-lights-shadows.md): camera cost, cull distances, render path, casters, reflection probes, Rendering Layers
- [Light probe updates](light-probe-updates.md): tetrahedralization after loads, sync and async cost, runtime probes
- [URP shadow cost](urp-shadows.md): cascades, additional-light atlas, soft shadows on tile GPUs
- [Lighting and lightmaps](lighting-lightmaps.md): mixed lighting modes, Shadowmask limits, lightmap size, APV, light caps per camera
- [GI systems, lightmap formats](gi-systems-lightmap-formats.md): one GI system, Light Mode cost, encoding, bits per pixel
- [Surface Cache GI](surface-cache-gi.md): URP runtime GI, requirements, limits, custom shaders
- [Surface Cache GI costs and tuning](surface-cache-gi-tuning.md): measured GPU and memory cost, cost halves, tuning order, State, toggling the feature
- [Shadow, probe, BiRP light cost](shadows-reflections-birp-lights.md): casters, time slicing, pixel lights
