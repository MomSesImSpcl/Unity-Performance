# Lighting and shadow performance: coverage

| Question | Pages in `knowledge/lighting/` |
| --- | --- |
| What to change first | `lighting-profiling` |
| Which rendering path, how many lights | `rendering-path-selection`, `light-assignment`, `many-lights` |
| Shadow settings, blocky or missing lamp shadows | `urp-shadows`, `shadow-atlas` |
| Too many casters | `shadow-casters` |
| Sun shadows, shimmer, acne, detached shadows | `shadow-cascades`, `shadow-bias-precision` |
| Soft shadows | `shadow-filtering-pcf`, `custom-shadows` |
| Shadows that need not be redrawn | `cached-lamp-shadows`, `custom-shadows` |
| Screen-space, contact and temporal shadows | `shadow-filtering-pcf`, `custom-shadows` |
| Cheaper than a light | `lighting-approximations`, `light-assignment` (cookies) |
| Lightmaps, baking | `lighting-lightmaps`, `lightmap-memory` |
| Probes, APV, reflections, GI | `probe-performance`, `reflection-performance` and the older Surface Cache pages |
| 2D lights | `2d/2d-lights-profiling` |
| Phones, tile-based GPUs, power | a paragraph in `lighting-profiling`, `shaders/gpu-tile-based` (no measurement, no vendor source read) |

Notes that only help people who write their own renderer (light lists, shadow architectures, GI algorithms) are in [custom-renderers.md](custom-renderers.md).

**Not answered anywhere**: a ready shadow cache for lamps, creating simpler caster meshes at runtime, safe light counts for a named phone, HDRP settings beyond single remarks.
