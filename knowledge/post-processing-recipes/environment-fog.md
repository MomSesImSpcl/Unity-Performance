# Fog, mist, depth haze

Unity 6.7 / URP 17.7. Fog is the cheapest way to depth: near, middle and far must have three clearly different brightnesses. URP has no usable [volumetric fog](../post-processing/screen-space-effects.md).

| Wish | Use |
| --- | --- |
| Air with distance | Lighting window > Fog, Exponential Squared; density 0.006 clear day, 0.02 mist, 0.05 thick |
| Mist on the ground, valley under clouds | height fog below |
| Beams, moving clouds of mist | [light shafts](screen-space-lighting.md), or large [soft particles](../shader-techniques/depth.md) |
| Fog in one room only | local Volume that raises the strength of the height fog |

**Color**: take it from the sky just above the horizon, or the far edge shows a line. Warmer toward the sun, cooler away from it. Fog in the color of the shadows makes a scene dark, in the color of the light it makes it bright.

**Height fog** in the [PostEffect template](conventions.md):

```hlsl
// Before post, Inputs: Depth
static const float DENSITY = 0.09, FALLOFF = 0.55, GROUND = 0, START = 3;   // per meter, per meter, height, meters
float3 Effect(float2 uv)
{
    float3 color = Source(uv), eye = GetCameraPositionWS(), position;
    bool surface = WorldPosition(uv, position);
    float3 ray = position - eye;
    float meters = length(ray);
    if (!surface) { ray *= 150 / meters; meters = 150; }                    // the sky counts as 150 m
    float x = clamp(FALLOFF * ray.y, -60, 60);
    float layer = abs(x) < 1e-3 ? 1 : (1 - exp(-x)) / x;
    float fog = 1 - exp(-DENSITY * exp(-FALLOFF * (eye.y - GROUND)) * layer * max(meters - START, 0));
    float sunward = pow(saturate(dot(ray / meters, _MainLightPosition.xyz)), 6);
    float3 fogColor = lerp(float3(0.20, 0.25, 0.33), float3(0.95, 0.62, 0.36), sunward);
    return lerp(color, fogColor, min(fog, 0.95) * _Strength);
}
```
FALLOFF 0.55 = a layer about 2 m high; 0.1 = 10 m. START keeps the hero clear. Colors are linear, not sRGB. 0.95 leaves a trace of the farthest shapes.

- Everything gray: too dense near the camera; raise START, not the color.
- Moving mist: multiply DENSITY by `0.6 + 0.8 * Noise(position.xz * 0.15 + _Time.y * 0.2)`.
- Glass, particles and sprites are not in the depth and get the fog of what is behind them; use scene fog for them.
- Orthographic camera: the ray does not start at the camera position; use the height alone: `fog = saturate((top - position.y) / thickness)`.
- Night: fog darker than the lamps, never lighter than the sky.

Look values with fog: [dark fantasy](style-fantasy.md), [horror](style-horror.md), [desert, arctic, toxic](style-environment.md).
