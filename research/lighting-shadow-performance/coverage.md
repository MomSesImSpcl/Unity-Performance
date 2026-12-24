# Lighting and shadow performance: coverage

| Question | Pages in `knowledge/lighting/` |
| --- | --- |
| What to change first | `lighting-profiling` |
| Which rendering path, how many lights | `rendering-path-selection`, `light-assignment`, `many-lights`, `many-light-scenes` |
| Shadow settings, blocky or missing lamp shadows | `urp-shadows`, `shadow-atlas` |
| Too many casters | `shadow-casters` |
| Sun shadows, shimmer, acne, detached shadows | `shadow-cascades`, `shadow-bias-precision` |
| Soft shadows | `shadow-filtering-pcf`, `shadow-filtering-pcss`, `shadow-filtering-moments` |
| Shadows that need not be redrawn | `shadow-caching`, `shadow-architectures` |
| Screen-space, contact and temporal shadows | `shadow-temporal-contact` |
| Cheaper than a light | `lighting-approximations`, `approximation-cues`, `light-cookies-attenuation` |
| Lightmaps, baking | `lighting-lightmaps`, `lightmap-memory`, `lightmap-bake-cost` |
| Probes, APV, reflections, GI | `probe-performance`, `reflection-performance`, `gi-algorithms`, and the older Surface Cache pages |
| 2D lights | `2d/2d-lights-profiling` |
| Phones, tile-based GPUs, power | `lighting-hardware` (no measurement, no vendor source read) |

**Pages only for people who write their own renderer**: `many-light-algorithms`, `shadow-architectures`, `gi-algorithms`, `shadow-filtering-moments`.

**Not answered anywhere**: a ready shadow cache for lamps, creating simpler caster meshes at runtime, safe light counts for a named phone, HDRP settings beyond single remarks.
