# Lava, slime, oil, acid and liquid in a bottle

Unity 6.7 / URP 17.7. Water surfaces: [water](water.md). Thick liquids look right when they move slowly, have wide highlights and color that depends on thickness.

**Lava**: dark cooled plates, glowing gaps. Opaque Lit, Smoothness 0.35, `emission` → Emission

```hlsl
float2 p = uv * 3 + (Fbm(uv * 4.5, 3, 0.5) - 0.5) * 0.9;                 // uv 1 = 1 to 3 m
float3 v = Voronoi(p * 2.2 - _Flow.xy * time * 0.05, 1);
float n = Fbm(uv * 18, 4, 0.5);
float heat = 1 - smoothstep(0, 0.42, v.y - v.x + (n - 0.5) * 0.45);
heat *= heat;
float3 hot = lerp(float3(0.25, 0.01, 0), float3(1, 0.18, 0.01), smoothstep(0.05, 0.45, heat));
hot = lerp(hot, float3(1, 0.62, 0.16), smoothstep(0.45, 0.95, heat));
emission = hot * smoothstep(0.02, 0.15, heat) * (1 + 2.6 * heat);
baseColor = float3(0.035, 0.030, 0.028);
height = 0.05 * (0.5 * smoothstep(0.05, 0.3, v.y - v.x) + 0.3 * n);        // crust stands above the gaps
```

Two thirds must stay dark; all-orange lava looks like soup. A river follows a [flow map](../shader-techniques/flow.md) with a period of 6 s, hotter in the middle. Pulse the brightness by 10 % at 0.3 per second. Orange point lights and heat haze above it sell the temperature.

**Slime, gel, honey**: background (`Refracted()` in [refraction](../shader-techniques/reflection-refraction.md)) filtered by thickness, plus its own soft light. Transparent, Alpha 1, Smoothness 0.95 → Emission

```hlsl
float thick = saturate(dot(N, V)) * _Diameter;                           // solid round shape
float soft = pow(dot(N, L) * 0.5 + 0.5, 2);
color = refracted * exp(-_Density.rgb * thick) + _Glow.rgb * (0.25 + 0.55 * soft) * lightColor;
float3 v = Voronoi(uv * 5 + viewTS.xy * 0.2, 1);                         // bubbles inside
color += _Glow.rgb * step(0.6, v.z) * (1 - smoothstep(0.01, 0.03, abs(v.x - 0.13)));
```

| Liquid | _Density at diameter 1 | _Glow |
| --- | --- | --- |
| Green slime | 2.6 0.35 3.6 | 0.07 0.38 0.04 |
| Honey | 0.3 1.6 7 | 0.35 0.13 0.01 |
| Blood | 1 9 9 | 0.12 0.005 0.005 |
| Acid | 1.2 0.1 5 | 0.4 1.2 0.05, pulsing, with rising bubbles |
| Magic potion | 3 2.5 0.3 | 0.1 0.2 1.5, two swirling noise layers |

Oil: Base Color 0.01, Smoothness 0.97, on water a colored [film](iridescence.md).

**Liquid in a bottle**: a closed mesh slightly smaller than the bottle, Render Face **Both**, Alpha Clipping. Back faces seen through the cut are painted as the surface.

```hlsl
float3 rel = posWS - _Center.xyz;                                        // world axes: stays level when turned
float3 plane = normalize(float3(_Tilt.x, 1, _Tilt.y));
float level = dot(rel, plane) - _Fill + 0.01 * sin(rel.x * 30 + time * 8) * length(_Tilt.xy);
clip(-level);
color = isFront ? lerp(_Body.rgb, _Foam.rgb, smoothstep(-0.03, -0.02, level)) : _Surface.rgb;
```

```csharp
Vector3 v = (transform.position - lastPos) / dt, a = (v - lastV) / dt;   // dt > 0
Vector2 goal = Vector2.ClampMagnitude(new Vector2(a.x, a.z) / 9.81f, 0.6f);
speed += (120f * (goal - tilt) - 3f * speed) * dt;                        // spring: swings about 1.7 times a second
tilt += speed * dt; lastPos = transform.position; lastV = v;              // then SetVector _Tilt and _Center
```

**What goes wrong**: hole at the top (back faces culled); surface shaded like the inside of the wall (use `plane` as normal for back faces); lava without bloom looks painted.

Sources: spring and plane checked by calculation; Shader Graph 17.7 samples.
