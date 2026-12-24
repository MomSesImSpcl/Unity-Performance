# Shadow precision, bias and pancaking

Use when acne, detached contact, bleeding or clipping prevents reducing shadow resolution. Unity 6.7 / URP first. Bias hides finite resolution errors; it does not add geometric detail.

Reduce the light's depth range and useful shadow distance first; URP's shadow maps are always 16-bit. Orthographic directional depth and perspective punctual depth distribute precision differently. Reversed-Z changes comparison/bias conventions; use pipeline helpers rather than copying signs from an OpenGL paper. Keep world/light clip positions and depth arithmetic in float until the validated comparison; half may lose distant detail.

**Depth Bias Mode** (Project Settings > Graphics > URP > Shadows, new in 6.7) changes what the number means:

| | Slope-Scale (new projects) | Legacy (upgraded projects) |
| --- | --- | --- |
| Depth Bias | 0–1, larger values do nothing; the default 1 is already the maximum | 0–10 |
| Start | 0.1, then Normal Bias for the acne that is left | the default 1 |

Both biases are counted in shadow texels times the soft-shadow radius (hard 1, Low 1.5, Medium 2.5, High 3.5): a smaller map, a longer distance or softer shadows push shadows further away although the number stays. Normal Bias does nothing on point lights. Bias per light counts only with `UniversalAdditionalLightData.usePipelineSettings = false`.

- Constant/raster slope bias offsets stored/comparison depth to avoid self-shadow. High slopes need more protection, but large values detach shadows (peter-panning).
- URP Normal Bias offsets casters using normal/light angle and shadow texel size; excessive values narrow silhouettes or leak through thin walls. Tune at the final cascade/resolution/filter settings. Two-sided casting may fill holes but adds cost and can create incorrect interior shadows.
- Receiver-plane bias derives shadow-depth gradients from screen derivatives, adjusting each sample's expected depth. A custom shader must handle degenerate Jacobians and derivative discontinuities; clamp/fallback. One biased reference for a hardware bilinear comparison cannot independently bias its four underlying comparisons.
- Shadow pancaking clamps directional casters to the light near plane to retain off-screen occluders and depth precision. Very large triangles crossing that plane can deform; changing near-plane placement or tessellating only offending geometry is a quality/work trade-off, not a global fix.

Receiver-plane filtering and alternate depth projections require shader/renderer work. A custom normal offset belongs in the shadow caster path consistent with vertex deformation/alpha clipping, not only the visible pass.

Verify a thin wall, grazing surface, foliage, large triangle, low sun, moving character and cascade transition. Inspect the map and receiver independently: missing depth is different from a wrong comparison. Tune minimum stable bias, then inspect contact and light leaks while moving. Never optimize away off-screen casters solely because their meshes fail the main camera frustum.

Sources: ShadowUtils.cs, URPShadowBiasSettings.cs; [Microsoft shadow depth techniques](https://learn.microsoft.com/en-us/windows/win32/dxtecharts/common-techniques-to-improve-shadow-depth-maps), [MJP](https://therealmjp.github.io/posts/shadow-maps/), [source findings](../../research/lighting-shadow-performance/findings.md).
