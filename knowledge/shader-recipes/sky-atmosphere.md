# Sky: day and night, clouds, moon, aurora, fog

Unity 6.7 / URP 17.7. **HDRP** has all of it: Volume overrides Visual Environment, **Physically Based Sky**, **Cloud Layer**, **Volumetric Clouds**, **Fog**, plus Local Volumetric Fog. URP has only skybox materials and simple fog, so build the sky:

1. Unlit graph, opaque, one Custom Function. Assign it in Window > Rendering > Lighting > Environment > **Skybox Material**, the sun light as **Sun Source**.
2. `d` = **Negate**(Normalize(View Direction, World)); mesh UVs do not work. `sun` = Negate(Main Light Direction). Precision Single.
3. Order: gradient → sun → [stars, nebula](space-scenes.md) → moon → aurora → clouds.

```hlsl
float3 Sky(float3 d, float3 sun)
{
    float3 c = lerp(_Horizon.rgb, _Zenith.rgb, pow(saturate(d.y), 0.45));
    float s = dot(d, sun);
    c += _Glow.rgb * (0.1 * pow(saturate(s), 8) + 0.6 * pow(saturate(s), 200));
    return c + smoothstep(cos(0.028), cos(0.022), s) * _Glow.rgb * 20;                // disc radius 0.025 rad
}
float CloudNoise(float2 p) { return Fbm(p + 0.35 * Fbm(p * 2, 3, 0.5), 6, 0.5); }
float3 Clouds(float3 c, float3 d, float3 sun, float time)
{
    if (d.y < 0.01) return c;
    float2 p = d.xz / (d.y + 0.12) * 1.1 + time * float2(0.01, 0.004);                // flat layer, bent at the horizon
    float n = CloudNoise(p), cover = smoothstep(_Cover, _Cover + 0.16, n);
    float lit = saturate(0.5 + 3.2 * (n - CloudNoise(p + normalize(sun.xz + 1e-4) * 0.12)));
    float3 cloud = lerp(_CloudDark.rgb, _CloudLight.rgb, lit) + _Glow.rgb * 0.6 * pow(saturate(dot(d, sun)), 12) * (1 - cover);
    return lerp(c, cloud, cover * smoothstep(0.02, 0.18, d.y));
}
float3 Moon(float3 c, float3 d, float3 moon, float3 sun, float size)                  // size 0.04; phase follows the sun
{
    float3 u = normalize(cross(float3(0, 1, 0), moon)), w = cross(moon, u);
    float2 e = float2(dot(d, u), dot(d, w)) / size;
    float r = dot(e, e), spots = smoothstep(0.45, 0.6, Fbm(e * 2 + 4, 4, 0.5));
    if (dot(d, moon) < 0 || r > 1) return c;
    float light = saturate(3 * dot(u * e.x + w * e.y - moon * sqrt(1 - r), sun));
    return float3(0.95, 0.93, 0.86) * 1.3 * lerp(1, 0.55, spots) * light;
}
float3 Aurora(float3 d, float time)                                                   // add it
{
    float3 sum = 0;
    for (int i = 0; i < 40; i++)
    {
        float h = (i + 0.5) / 40;
        float2 x = d.xz * (1 + 1.1 * h) / max(d.y, 0.03) * 0.55;
        float fold = pow(1 - abs(2 * GradientNoise(x * 0.9 + 2.2 * Fbm(x * 0.55 + time * 0.02, 2, 0.5)) - 1), 22);
        sum += fold * (0.35 + 0.65 * ValueNoise(x * 14 + time * 0.3)) * smoothstep(0, 0.06, h) * exp(-3.2 * h)
             * lerp(float3(0.1, 1, 0.45), float3(0.55, 0.18, 0.9), smoothstep(0.15, 0.8, h));
    }
    return sum * 0.2 * smoothstep(0.04, 0.2, d.y);
}
```

| Linear color | Zenith | Horizon | Glow | Cloud light / dark |
| --- | --- | --- | --- | --- |
| Noon | 0.07 0.20 0.52 | 0.55 0.70 0.85 | 1 0.75 0.45 | 1 0.97 0.92 / 0.42 0.48 0.58 |
| Sunset | 0.10 0.12 0.32 | 1 0.42 0.14 | 1 0.35 0.08 | 1.2 0.45 0.22 / 0.16 0.10 0.16 |
| Night | 0.004 0.008 0.022 | 0.03 0.05 0.085 | 0 | 0.03 0.04 0.06 / 0.008 0.01 0.02 |

**Day to night**: one script value turns the sun, blends the rows by `sun.y` (night below -0.1, sunset at 0, noon above 0.35), light color and fog color with it, then `DynamicGI.UpdateEnvironment()` every few seconds. `_Cover` 0.55 few clouds, 0.47 half, 0.35 overcast.

**Height fog** in a [full-screen pass](../shader-authoring/fullscreen.md), scene position from [depth](../shader-techniques/depth.md):
```hlsl
float k = _Falloff * (p.y - cam.y);                                                   // 0.2 per meter
float amount = _Density * exp(-_Falloff * (cam.y - _Base)) * distance(cam, p);        // _Density 0.02
float fog = 1 - exp(-amount * (abs(k) > 0.001 ? (1 - exp(-k)) / k : 1));
```
Fog color = horizon color, otherwise objects do not sink into the sky. Fog in a box, clouds to fly through: [ray marching](../shader-techniques/raymarching.md).

**What goes wrong**: no sun disc (Half precision, or a threshold in radians instead of the cosine); clouds slide with the camera (position used instead of direction).

Sources: HDRP 17.7 `sky.md`, `clouds.md`, `fog.md`; URP `skybox-shaders.html`.
