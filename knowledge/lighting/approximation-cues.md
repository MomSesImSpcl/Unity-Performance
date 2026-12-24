# Low-cost bounce, volumes, reflections and distant lights

Use with [light replacements](lighting-approximations.md) when a cue matters more than fully dynamic physical interaction. Unity 6.7; techniques need pipeline-compatible materials.

| Approximation | Implementation and saved work | Preserve / avoid |
| --- | --- | --- |
| Fake bounce light | A small non-shadowed fill, vertex gradient or baked irradiance | Color/direction of spill; too many fills recreate the original many-light cost |
| Precomputed lighting texture | Bake diffuse response and sample with stable UV/world coordinates | Static form/contact; UV memory/seams and moving geometry break the approximation |
| Light/irradiance volume | Interpolate bounded low-frequency lighting in a spatial volume | Smooth diffuse transitions; grid/probe sampling and streaming still cost memory/work |
| Baked AO | Store static concavity term in texture/vertex data | Local grounding; avoid multiplying direct light/specular indiscriminately or double-darkening baked GI |
| Decal light pool | Receiver-masked patch of color/emission | Shape and placement of spill; doesn't supply true material-dependent specular or dynamic shadows |
| Simplified reflection | Baked low-resolution prefiltered cubemap, reduced probe set or authored highlight | Roughness/material response; parallax/local occlusion can be wrong |
| Camera-facing glow | Billboard around an emitter, distance/occlusion faded | Distant source readability; alpha overdraw/occlusion artifacts, no real illumination |
| Impostor | Pre-render distant lit geometry/silhouette into view-dependent sprites | Distant shape and shading; view transitions, lighting mismatch and atlas memory |

Separate the visible emitter, receiver illumination, shadow and reflection. Replace each only where its error is acceptable. For example, a distant streetlamp may retain emissive geometry and a baked pool, while a nearby headlight needs a cookie spot plus moving shadow. A glow billboard alone cannot represent that interaction.

Crossfade whole energy contributions coherently, with hysteresis and reserved pool capacity. Do not treat all renderer visibility tests as occlusion of the source's illumination; a hidden lamp can light a visible wall. Fade cheaper LOD cues by projected importance, not only emitter distance.

Avoid bespoke per-frame material instances and unique textures for every source; atlas/shared materials and stable parameters can reduce CPU/memory, but atlas size/UV bounds still need validation. Respect the project's SRP Batcher/instancing contract. URP/HDRP probes and APV are established options before a new irradiance-volume implementation.

Verify camera motion, silhouettes, contact, exposure changes, reflective receivers, occlusion and changing lighting. Compare draw/overdraw cost and texture residency against the original light. These are quality-dependent approximations, not measured interchangeable replacements.

Sources: [IBL/occlusion principles](https://google.github.io/filament/main/filament.html), [many-light patterns](many-light-scenes.md), [reflection cost](reflection-performance.md).
