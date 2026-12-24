# Sun shadows: blocky near the camera, shimmering or expensive (cascades)

Unity 6.7 / URP 17.7. Open when sun shadows look blocky or pixelated, flicker, jump or shimmer while the camera moves, pop in close to the camera, or disappear after some metres. Shadows of lamps: [atlas](shadow-atlas.md).

| You see | Change | API on the URP Asset |
| --- | --- | --- |
| Blocky near the camera | shorter Max Distance first, then 2 or more cascades, then a larger map | `shadowDistance`, `shadowCascadeCount`, `mainLightShadowmapResolution` |
| Sharp only right at the camera | move the first split outwards | `cascade2Split`, `cascade3Split`, `cascade4Split` (0–1 of Max Distance) |
| A line where shadows end | wider Last Border | `cascadeBorder` |
| Too many shadow casters | fewer cascades; end the last one at the last caster | `shadowCascadeCount` |
| Edges crawl while the camera moves | see below | |

- **One cascade uses the full map; 2, 3 and 4 all get tiles of half the edge.** So 4 costs no resolution over 2, only caster draws: every cascade draws its casters again (1 → 4 in a test: 369 → 719 casters, GPU +0.13 ms).
- A small scene, a view from above or a fixed camera distance often needs one cascade.
- **Max Distance is the strongest setting**: 200, 80 and 30 m gave 1,184, 719 and 123 casters ([conditions](../../research/lighting-shadow-performance/measurements.md)).

**Crawling edges.** URP fits each cascade to a sphere, so its size does not change when the camera turns. Look for these causes: the sun turns every frame (turn it in steps, or fade between steps), Max Distance or the field of view is animated, leaves move in the wind, the map is simply too coarse.

**Conservative Enclosing Sphere** (URP Asset > Shadows, `conservativeEnclosingSphere`; on in new assets, may be off in old ones) draws fewer casters twice. Turn it on, then check the split borders: the distances shift.

**Own cascades** (custom renderer only): bound each slice with a sphere, fit the light projection to it, then snap its origin to whole texels: `worldTexel = extent / resolution`, `snapped = round(center / worldTexel) * worldTexel`. Leave a border for the filter and for casters outside the view. Fitting cascades to the visible depth needs a GPU readback or indirect draws; there is no such switch in URP.

Check a slow walk, a turn, a low sun, the borders between cascades and a camera cut.

Sources: UniversalRenderPipelineAsset.cs, ShadowUtils.cs; [Microsoft on cascades](https://learn.microsoft.com/en-us/windows/win32/dxtecharts/cascaded-shadow-maps); [measurements](../../research/lighting-shadow-performance/measurements.md)
