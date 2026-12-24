# Select a lighting path by work and image quality

Unity 6.7 / URP 17.7. Start here when changing the light architecture; retain [URP settings](../rendering-engine/urp-settings.md) for pipeline configuration.

| Path | Work to test | Constraints |
| --- | --- | --- |
| Forward | Per-object assignment, geometry and pixel light loops | Main + up to 8 additional/object; excess lights change the image. Vertex lighting is available. |
| Forward+ | CPU clustering/upload and per-pixel local lists | No per-object cap, still a per-camera cap. Main/Additional Light mode and Per Object Limit settings are ignored. MSAA supported. |
| Deferred | G-buffer writes, light volumes/overdraw and reads | Opaque many-light shading; transparency/forward-only materials need a forward path. No MSAA. |
| Deferred+ | G-buffer plus CPU cluster construction and clustered evaluation | Same bandwidth/material caveats as deferred; verify actual path and fallback on device. |

Few small lights can favor Forward; many visible, tightly bounded lights can favor a clustered path. Broad overlap still produces long lists. Deferred moves material evaluation out of repeated light evaluation, but pays G-buffer bandwidth even with few lights. These are reasons to compare, not universal rankings. Tile-only/on-chip paths depend on API, attachments and feature compatibility: [tile/VRS](../rendering-engine/urp-tile-vrs-depth-fetch.md).

Rendering Layers filter contribution; they do not prove that light assignment or shadow rendering disappeared. Deferred can need another G-buffer target. Mixed Subtractive/Shadowmask lights are optimized for Forward; compare their deferred cost and appearance. Per-vertex lighting loses small specular/normal-map detail and can miss lights on large triangles.

Verify a Player on target hardware: fixed camera, material set, coverage, light/shadow settings, resolution and AA; inspect CPU culling/list completion, GPU geometry/lighting and attachments. Include transparent particles and Overlay cameras. Compare equal *visible lighting*: a Forward result dropping lights is a different quality tier. [Measurement protocol](../../research/lighting-shadow-performance/benchmarks.md).

Sources: [Unity path comparison](https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/introduction/urp-concepts/rendering-paths/comparison), [source findings](../../research/lighting-shadow-performance/findings.md).
