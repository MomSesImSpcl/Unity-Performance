# Toon, cel and anime

Unity 6.7 / URP 17.7. Open for flat two-tone characters, anime faces, low-poly worlds.

**Start from**
- HLSL: UrpToon in [templates](../shader-authoring/templates.md): two tones, rim, outline of constant pixel width, shadows, all lights.
- Graph: Create > Shader Graph > From Template > **Custom Lighting Toon** (sample Custom Lighting). Its sub graph LightToon sends half-Lambert through Posterize, Steps 4; Steps 2 is the classic cel look. Own ramp: sub graph LightStylized with a Fixed gradient.
- Both light the surface themselves: Forward and Forward+, not the deferred light pass.

**Build in this order, look after each step**

```hlsl
// N, V, L unit length in world space, L toward the light; shadow = shadowAttenuation 0..1
float ndl  = dot(N, L);                                             // no saturate before the smoothstep
float lit  = smoothstep(-0.02, 0.02, ndl - 0.05) * shadow;          // 1. one hard edge
float high = smoothstep(-0.02, 0.02, ndl - 0.45) * shadow;          // 2. optional third tone
float3 col = lerp(albedo * float3(0.42, 0.36, 0.62), albedo * 0.85, lit);  // 3. shade is colored, not black
col = lerp(col, albedo * 1.1, high);
float spec = smoothstep(0, 0.01, dot(N, normalize(L + V)) - 0.985);  // 4. small round highlight
float rim  = smoothstep(0.68, 0.72, (1 - dot(N, V)) * pow(saturate(ndl), 0.2));  // 5. only on the lit side
col = (col + (spec * 0.7 + rim * 0.4) * lit) * lightColor;
```

6. [Outline](outlines-selection.md): 2 pixels at 1080, a dark version of the surface color.

Highlight: 0.985 gives 1/6 of a sphere's width, 0.95 a broad 1/3. Paint the base texture flat, without shading or fine detail; silhouette and the one shadow edge carry the picture.

**Anime face**: real face normals give ugly nose and cheek shadows. Copy the normals of a ball around the head to the face mesh, or use a gray map `_FaceMap`, painted for light that turns from the front to the character's right: white = lit to the end, black = dark first.

```hlsl
float2 h = normalize(float2(dot(L, _HeadRight), dot(L, _HeadForward)));   // from C#: head bone axes, world space
float2 fuv = h.x > 0 ? uv : float2(1 - uv.x, uv.y);                     // light from the left: needs symmetric UV
float turn = acos(clamp(h.y, -1, 1)) / 3.14159;                         // 0 light in front, 1 behind
float litFace = smoothstep(turn - 0.02, turn + 0.02, SAMPLE_TEXTURE2D(_FaceMap, sampler_FaceMap, fuv).r);
```

Import the map with sRGB off. Hair shine: hair strand row in [lighting models](../shader-techniques/lighting-models.md) through a smoothstep.

**Low-poly**: `n = normalize(cross(ddy(posWS), ddx(posWS))); n *= sign(dot(n, V));`, one flat normal per triangle. Graph: sub graph **Face Normal** of the Shader Graph package. 3 to 5 hues in the whole scene.

**What goes wrong**
- Shadow on the wrong side: the node Main Light Direction points away from the light, `Light.direction` does not. Negate only in the graph.
- Whole dark side gray: Saturate before Smoothstep.
- Bands washed out: ambient light too strong; use Neutral tone mapping.
- Restless picture: only hit flash and rim may pulse, never the shadow edge.

[Ink, halftone, paint](illustration.md), [values](../shader-authoring/look-values.md).

Sources: Shader Graph 17.7 sample Custom Lighting, `Face Normal.shadersubgraph`; formulas rendered with D3D11 outside Unity.
