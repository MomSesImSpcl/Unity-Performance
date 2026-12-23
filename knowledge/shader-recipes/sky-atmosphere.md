# Sky: day and night, clouds, moon, aurora, fog

Unity 6.7 / URP 17.7. **HDRP** has it built in: Volume overrides **Physically Based Sky**, **Cloud Layer**, **Volumetric Clouds**, **Fog**. In URP build a sky material:

1. Unlit graph, opaque, one Custom Function (Single precision). Assign: Window > Rendering > Lighting > Environment > **Skybox Material**.
2. `d` = **Negate**(Normalize(View Direction, World)), not the mesh UV. `sun` = Negate(Main Light Direction).
3. Order: gradient, sun, [stars, nebula](space-scenes.md), moon, aurora, clouds.

```hlsl
float3 Sky(float3 d, float3 sun)
{
    float3 c = lerp(_Horizon.rgb, _Zenith.rgb, pow(saturate(d.y), 0.45));
    float s = dot(d, sun);
    c += _Glow.rgb * (0.1 * pow(saturate(s), 8) + 0.6 * pow(saturate(s), 200));
    return c + smoothstep(cos(0.028), cos(0.022), s) * _Glow.rgb * 20; // radius 0.025 rad
}
float CloudNoise(float2 p) { return Fbm(p + 0.35 * Fbm(p * 2, 3, 0.5), 6, 0.5); }
float3 Clouds(float3 c, float3 d, float3 sun, float time)
{
    if (d.y < 0.01) return c;
    float2 p = d.xz / (d.y + 0.12) * 1.1 + time * float2(0.01, 0.004); // flat layer
    float n = CloudNoise(p), cover = smoothstep(_Cover, _Cover + 0.16, n);
    float lit = saturate(0.5 + 3.2 * (n - CloudNoise(p + normalize(sun.xz + 1e-4) * 0.12)));
    return lerp(c, lerp(_CloudDark.rgb, _CloudLight.rgb, lit), cover * smoothstep(0.02, 0.18, d.y));
}
float3 Moon(float3 c, float3 d, float3 moon, float3 sun)
{
    float3 q = (d - moon * dot(d, moon)) / 0.04; // size; phase follows the sun
    float r = dot(q, q);
    if (dot(d, moon) < 0 || r > 1) return c;
    float light = saturate(3 * dot(q - moon * sqrt(1 - r), sun));
    return light * lerp(1.2, 0.6, smoothstep(0.45, 0.6, Fbm(q * 2 + 4, 4, 0.5)));
}
float3 Aurora(float3 d, float time) // add it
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

| Linear | Zenith | Horizon | Glow | Cloud light / dark |
| --- | --- | --- | --- | --- |
| Noon | 0.07 0.20 0.52 | 0.55 0.70 0.85 | 1 0.75 0.45 | 1 0.97 0.92 / 0.42 0.48 0.58 |
| Sunset | 0.10 0.12 0.32 | 1 0.42 0.14 | 1 0.35 0.08 | 1.2 0.45 0.22 / 0.16 0.10 0.16 |
| Night | 0.004 0.008 0.022 | 0.03 0.05 0.085 | 0 | 0.03 0.04 0.06 / 0.01 0.01 0.02 |

**Day to night**: turn the sun and blend the rows by `sun.y`: night below -0.1, sunset 0, noon above 0.35. Light and fog color follow; `DynamicGI.UpdateEnvironment()` every few seconds. `_Cover`: 0.55 few clouds, 0.35 overcast.

**Height fog** in a [full-screen pass](../shader-authoring/fullscreen.md), scene point `p` from [depth](../shader-techniques/depth.md):
```hlsl
float k = 0.2 * (p.y - cam.y); // falloff per meter
float amount = 0.02 * exp(-0.2 * (cam.y - _Base)) * distance(cam, p); // density at the ground
float fog = 1 - exp(-amount * (abs(k) > 0.001 ? (1 - exp(-k)) / k : 1));
```
Fog color = horizon color. Clouds to fly through: [ray marching](../shader-techniques/raymarching.md).

**What goes wrong**: no sun disc (Half precision; the threshold is a cosine); sky slides with the camera (position used).

Sources: HDRP 17.7 `sky.md`; Manual `skybox-shaders.html`.
