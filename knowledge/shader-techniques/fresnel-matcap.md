# Fresnel rims, matcaps and view-dependent masks

Unity 6.7. Open for glowing edges, force fields, ghosts, glass edges, velvet, and for painted metal or clay without lights. N = surface normal, V = surface to camera, both unit length in the same space.

```hlsl
float NdotV = saturate(dot(N, V));
float rim = pow(1 - NdotV, _RimPower);                         // glow: color * rim * intensity
float comic = smoothstep(0.62, 0.68, 1 - NdotV);               // hard band
float topRim = rim * saturate(N.y * 0.5 + 0.5);                // stronger from above: looks like sky light
float fresnel = _F0 + (1 - _F0) * pow(1 - NdotV, 5);           // reflection share, Schlick
```

**How wide a rim is**, on a ball of 400 pixels height, from the edge to half brightness:

| Power | 1 | 1.5 | 2 | 3 | 5 |
| --- | --- | --- | --- | --- | --- |
| Pixels | 27 | 14 | 9 | 4 | 2 |

Start: 1.5 to 2 for shields and ghosts, 3 for a subtle character rim, 5 only for reflections. The node **Fresnel Effect** starts at 1. Intensity 1 to 2 in HDR.

**F0** = reflection when looking straight on: `((ior - 1) / (ior + 1))^2`. Water 0.02, plastic and glass 0.04, gem 0.08 to 0.17; metals use their color. A Lit target contains this already.

**Limits**
- A flat face has nearly the same N·V everywhere: a cube, quad or card gets no rim but a uniform tint. Use an edge distance from UV instead: `d = min(min(uv.x, 1 - uv.x), min(uv.y, 1 - uv.y))`.
- The rim lies inside the outline. For a line outside: [outlines](../shader-recipes/outlines-selection.md).
- Both sides visible: use `abs(dot(N, V))`, otherwise back faces are full bright.
- Flat shaded or hard-edged meshes break the rim into facets.

**Matcap**: a picture of a lit ball replaces all lighting

```hlsl
// simple: correct in the middle of the screen and for orthographic cameras
float2 matcapUV = TransformWorldToViewNormal(N, true).xy * 0.49 + 0.5;
// perspective: no smearing towards the screen edges
float3 dirVS = normalize(TransformWorldToView(posWS));
float3 c = cross(dirVS, TransformWorldToViewNormal(N, true));
float2 matcapPersp = float2(-c.y, c.x) * 0.49 + 0.5;
float3 look = SAMPLE_TEXTURE2D(_MatCap, sampler_MatCap, matcapPersp).rgb;
```

Texture: a ball that touches all four borders, sRGB on, Wrap Clamp, 256 × 256. Several matcaps with a mask give metal, skin and cloth on one mesh; add a second one with a normal map for polish. The light turns with the camera and ignores scene lights and shadows; multiply with the main light's shadow to seat the object. Graph: Normal Vector View → Multiply 0.49 → Add 0.5 → Sample Texture 2D; the perspective version is the sub graph UVSphereMap (sample Feature Examples).

**Other uses of N·V**: velvet `pow(1 - NdotV, 3)`; thickness of a ball `NdotV`; X-ray body `alpha = lerp(0.05, 1, rim)`; [toon and light](lighting-models.md), [color change with angle](thin-film.md), [card foil](../shader-recipes/card-foil.md) with the tangent-space view direction instead of N·V.

**What goes wrong**
- Object is evenly bright or black: N in object space and V in world space, or V not normalized.
- Rim appears in the middle: `1 -` is missing, or V points the wrong way.
- Rim invisible in the thumbnail: power too high.

Sources: [Fresnel Effect](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Fresnel-Effect-Node.html), Shader Graph 17.7 `UVSphereMap.shadersubgraph`; rim width calculated for an orthographic sphere.
