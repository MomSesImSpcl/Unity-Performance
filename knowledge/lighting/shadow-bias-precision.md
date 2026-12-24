# Shadow acne, floating shadows, light leaking through walls: shadow bias

Unity 6.7 / URP 17.7. Open when walls show a striped pattern, a shadow floats above the ground or is detached or offset from the object, light leaks through a wall, or parts of a shadow are missing. Bias hides the error of a coarse shadow map; it adds no detail. First give the shadow more texels: shorter Max Distance, [cascades](shadow-cascades.md), [tier or atlas](shadow-atlas.md).

| You see | Change |
| --- | --- |
| Stripes or dots on lit surfaces (acne) | Depth Bias up a little, then Normal Bias |
| The shadow floats away from the feet (peter-panning) | both biases down; harder shadow or a finer map |
| Shadow thinner than the object, light through thin walls | Normal Bias down; thicker wall, or Cast Shadows: Two Sided |
| Holes in the sun shadow of very large triangles | Near Plane of the light up, or split that mesh |

**Depth Bias Mode** (Project Settings > Graphics > URP > Shadows, new in 6.7) changes what the number means:

| | Slope-Scale (new projects) | Legacy (upgraded projects) |
| --- | --- | --- |
| Depth Bias | 0–1, larger values do nothing; the default 1 is already the maximum | 0–10 |
| Start | 0.1, then Normal Bias for the acne that is left | the default 1 |

- Both biases count in shadow texels times the radius of the soft shadow (hard 1, Low 1.5, Medium 2.5, High 3.5). A smaller map, a longer distance or softer shadows push the shadow further away although the number stays: set the bias **last**.
- Normal Bias does nothing on point lights.
- Values per light count only with `UniversalAdditionalLightData.usePipelineSettings = false`.
- URP's shadow maps are always 16-bit. A shorter light range or depth range gives more precision.
- Two Sided costs more fill and can add wrong shadows inside.

**Own shaders**: apply the bias in the ShadowCaster pass, after the same vertex motion and cutout as the visible pass. Use URP's helper (`ApplyShadowBias`), not signs from an OpenGL article: Unity's depth is reversed on most APIs. Keep positions and depth in `float`; `half` loses far detail. Receiver-plane bias needs a fallback where the derivatives break off.

Check a thin wall, a surface at a flat angle, leaves, a low sun, a moving character and the borders between cascades. A hole in the map (caster missing) is another fault than a wrong comparison: look at the map in the Frame Debugger.

Sources: ShadowUtils.cs, URPShadowBiasSettings.cs, Shadows.hlsl; [Microsoft on shadow depth](https://learn.microsoft.com/en-us/windows/win32/dxtecharts/common-techniques-to-improve-shadow-depth-maps), [MJP](https://therealmjp.github.io/posts/shadow-maps/)
