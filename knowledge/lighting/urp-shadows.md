## URP shadow settings

Which one to change first: [diagnosis](lighting-profiling.md). Setup steps: [Lighting setup](../authoring/lighting-setup.md). Cameras and probes: [Cameras, lights and shadows](cameras-lights-shadows.md). Shadowmask: [Lighting and lightmaps](lighting-lightmaps.md).

Unity 6.7 / URP 17.7. "Script" can be set at runtime on the URP Asset; "Inspector" cannot: use one URP Asset per quality level.

| Setting | API | Default | Start |
| --- | --- | --- | --- |
| Max Distance | `shadowDistance` (script) | 50 | what the player really sees; larger values spread the map thin |
| Cascade Count | `shadowCascadeCount` (script) | 1 | 1 in small scenes, 2–3 for a long distance; 2, 3 and 4 give the same tile size |
| Main Shadow Resolution | `mainLightShadowmapResolution` (script) | 2048 | 1024–2048 |
| Additional Lights | Inspector | Per Pixel | **Per Pixel in every path** |
| Additional Cast Shadows | Inspector | **off** | on only if lamps need shadows |
| Additional Shadow Atlas | `additionalLightsShadowmapResolution` (script) | 2048 | see below |
| Tier per light | `additionalLightsShadowResolutionTier` on `UniversalAdditionalLightData` (script) | High | High = 1024, Medium 512, Low 256 |
| Soft quality per light | `softShadowQuality`, same component (script) | asset: Medium | Low = 4 comparisons, Medium 9, High 16, hard 1 |
| Shadows per camera | `renderShadows` on `UniversalAdditionalCameraData` (script) | | off for minimaps, mirrors |

- **Light mode**: Per Vertex turns the shadows of additional lights off, Disabled turns those lights off, in Forward+ too. The manual says Forward+ ignores the setting; it ignores only per-vertex shading and the Per Object Limit (source, and seen in a player).
- **Atlas size** for lights of one tier: tier × 1 for 1 map, × 2 for 2–4, × 4 for 5–16. A spot needs 1 map, a point 6; additional directional lights cast none. If it does not fit, URP halves all maps and in the end drops lights: [atlas](shadow-atlas.md).
- **[mobile]** Avoid shadows of additional lights or keep them to very few, no point lights; suggest them with [light cookies](light-assignment.md). Soft Shadows may cost much on tile-based GPUs (mobile, untethered XR): profile there.
- **End the last cascade at the last caster.** Each cascade draws its casters again.
- **Shadow-casting lights by distance**: turn realtime lights off from script (`Light.enabled`) when far from the camera, and fade `intensity` to hide the pop.

Details: [cascades](shadow-cascades.md), [casters](shadow-casters.md), [filtering](shadow-filtering-pcf.md), [bias](shadow-bias-precision.md), [lamps that never move](cached-lamp-shadows.md), [contact shadows](custom-shadows.md).

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/shadows/shadow-realtime/shadow-cascades/performance, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/light-limits-in-urp
