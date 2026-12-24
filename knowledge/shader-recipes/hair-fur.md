# Hair, beard and fur

Unity 6.7 / URP 17.7. Hair needs a highlight **across** the strands, fur needs depth between them.

**Start**: HDRP: Create > Shader Graph > From Template > **Hair Approximate** (cards) or **Hair Physical**; blocks Hair Strand Direction, Specular Tint, Specular Shift, Secondary Specular Shift. Examples: sample Material Samples, scene Hair. URP: Lit graph plus `StrandSpecular` from [directional highlights](directional-highlights.md).

**Hair on cards, URP**
1. Alpha Clipping with threshold 0.4, Render Face **Both**. In the texture import turn on **Preserve Coverage** for the mipmaps, otherwise the hair gets thin far away. Softer edges: MSAA; URP then uses Alpha To Coverage by itself.
2. Strand direction G along the card, root to tip: usually the Bitangent Vector; if the highlight runs lengthwise, use the Tangent Vector.
3. Variation per strand in color and highlight, roots darker:
```hlsl
float strand = ValueNoise(uv * float2(240, 4));                     // or a strand mask in the texture
baseColor = hairColor * lerp(0.6, 1.2, strand) * lerp(0.4, 1, smoothstep(0, 0.3, uv.y));    // v 0 = root
float jitter = (strand - 0.5) * 0.25;                               // breaks the highlight into a jagged band
```
4. `StrandSpecular(N, G, V, L, tint, jitter) * lightColor * shadow` to Emission, Smoothness 0.3, Metallic 0.

| Hair | hairColor | tint of the wide highlight |
| --- | --- | --- |
| Black | 0.02 0.015 0.012 | 0.30 0.30 0.35 |
| Brown | 0.16 0.07 0.03 | 0.75 0.45 0.20 |
| Red | 0.35 0.08 0.02 | 1.00 0.45 0.15 |
| Blond | 0.75 0.50 0.22 | 1.00 0.80 0.50 |

Put the normals of a simple head shape on the cards: the hair is then lit as one mass.

**Fur as shells**: the mesh is drawn 24 to 48 times, each copy a little larger, and each copy cuts out round dots that get smaller towards the tip. Opaque with Alpha Clipping, so nothing needs sorting. Copies: one combined mesh with the height `h` (0 to 1) in UV2 (TEXCOORD1), or one instanced draw with `h = (instanceID + 1.0) / count`.

```hlsl
float3 FurOffset(float3 normalWS, float h, float3 push)             // vertex: add to the world position
{
    float3 bend = float3(0, -0.8, 0) + push;                        // gravity, plus wind or minus the velocity
    return normalize(normalWS + bend * h * h) * h * _FurLength;     // 0.05 to 0.15 of the object width
}
float FurCut(float2 uv, float h, out float id)                      // in all passes
{
    float3 v = Voronoi(uv * 76, 0.8);                               // 76 hairs across the object
    id = v.z;
    float len = lerp(0.55, 1, v.z) * (0.75 + 0.5 * ValueNoise(uv * 6));
    return 0.62 * (1 - h / len) - v.x;                              // cone: wide root, thin tip
}
```
```hlsl
// fragment, unlit frame
float id; clip(FurCut(uv, h, id));
color = lerp(rootColor, tipColor, h) * lerp(0.75, 1.15, id) * lerp(0.18, 1, h);     // last factor: dark roots = depth
color *= lightColor * shadow * saturate((dot(N, L) + 0.4) / 1.4) + SampleSH(N);     // light wraps by 0.4
```

Brown fur: root (0.16 0.07 0.03), tip (0.70 0.42 0.18). Without dark roots it is fog. Draw the unmodified mesh in the root color below.

**What goes wrong**
- Rings at the silhouette: too few shells for the length; shorter fur or more copies.
- Fur stretched at the UV seams: use evenly scaled UVs or triplanar.

Whiskers and lashes: cards. Wind: [vertex work](../shader-techniques/vertex-deformation.md). Functions: [templates](../shader-authoring/templates.md).

Sources: HDRP 17.7 `hair-master-stack-reference.md`; core 17.7 `BSDF.hlsl`.
