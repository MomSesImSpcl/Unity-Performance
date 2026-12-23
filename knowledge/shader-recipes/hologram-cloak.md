# Hologram, scan, wireframe, cloak, X-ray

Unity 6.7 / URP 17.7. Open for projections, scanners, digital glitches, invisibility, seeing through walls, heat vision of one object.

**Start from**: UrpUnlit in [templates](../shader-authoring/templates.md) or an Unlit graph, Transparent, Additive. First draw the mesh once with ColorMask 0 and ZWrite On (extra pass or material), otherwise arms shine through the chest.

**Hologram**: bright outline, nearly empty inside, fine lines, one bar that travels up

```hlsl
// pos: world position with y in units of the object height (0 foot, 1 head); hue 0.05, 0.75, 1
float rim = pow(1 - saturate(dot(N, V)), 2);
float lines = lerp(0.35, 1, smoothstep(0.35, 0.65, abs(frac(pos.y * 40 - t * 1.6) * 2 - 1)));   // 40 lines per height
float bar = exp(-(1 - frac(pos.y * 0.8 - t * 0.35)) * 9);                // sharp top edge, tail below, moves up
float flicker = 0.92 + 0.08 * HashInt1((int)floor(t * 24)).x;
float alpha = ((0.12 + 0.9 * rim) * lines * flicker + bar * 0.45) * smoothstep(0, 0.15, pos.y);  // fades out at the foot
float3 col = lerp(hue, 1, bar * 0.5) * alpha * 2;
```

Lines need at least 4 screen pixels each, or they turn into moiré: fade them with `saturate(2 - fwidth(pos.y * 40) * 4)`. Faces and text: multiply the base map's brightness into alpha, lines at 0.7 instead of 0.35. Add a cone of light below (additive, alpha 0.1).

**Glitch**: rows jump sideways for 0.1 s, in 40 % of the time slots

```hlsl
int slot = (int)floor(t * 10), row = (int)floor(pos.y * 24);
float3 h = HashInt2(int2(row, slot));
float jump = (HashInt1(slot).x > 0.6) * (h.x > 0.85) * (h.y - 0.5) * 0.25;   // vertex stage: posWS.x += jump
```

In the vertex stage it moves the outline too, but only as finely as the mesh; on a flat picture shift the UV per pixel. Color split: read red with jump × 1.5, blue with × 0.5. Whole screen: GlitchEffect in the URP Package Samples.

**Scan pulse through the world**: full-screen pass, `d = distance(worldPos, origin) - t * 20; exp(-max(-d, 0) * 0.6) * step(d, 0)` plus a thin line at d = 0; world position from [depth](../shader-techniques/depth.md).

**Wireframe**: needs a corner number per vertex. In an editor script split all triangles (no shared vertices), write (1,0,0), (0,1,0), (0,0,1) into the vertex color; then `float3 e = smoothstep(0, 1, b / fwidth(b) / 1.5); wire = 1 - min(e.x, min(e.y, e.z));`. Hide a diagonal of a quad: add 1 to the corner value opposite of it on all three vertices.

**Cloak** (Transparent queue, Alpha 1, Opaque Texture on)

```hlsl
float d = n * 0.6 + 0.4 * height - lerp(-0.1, 1.05, _Cloak);             // n noise 0..1, solid where d > 0
float2 wave = float2(GradientNoise(uv * 8 + t), GradientNoise(uv * 8 + 9 - t)) - 0.5;
float3 hidden = SampleSceneColor(screenUV - normalVS.xy * 0.05 + wave * 0.02) * 0.97
              + pow(1 - saturate(dot(N, V)), 4) * float3(0.1, 0.18, 0.2);
float3 col = lerp(hidden, body, smoothstep(0, 0.02, d)) + exp(-abs(d) * 45) * float3(0.1, 0.8, 1) * 3;
```

Standing still: wave × 0.3; moving or hit: × 2 and more rim, so that the player can see it. Other transparent objects behind it vanish: they are not in the opaque texture. Graph: Scene Color node.

**X-ray, see through walls**: Render Objects with Depth Test Greater, steps in [outlines](outlines-selection.md); use the hologram material as override. HDRP ships `SG_GummyBear_Xray` (Transparent Samples).

**Heat of one object**: `heat = 0.35 + 0.65 * dot(N, V)`, hot spots from a painted mask, then the thermal ramp in [screen looks](fullscreen-stylization.md).

[Shield](energy.md), [dissolve in cells](dissolve-burning.md).

Sources: URP 17.7 samples, Shader Graph 17.7 `Scene-Color-Node.md`; code rendered outside Unity.
