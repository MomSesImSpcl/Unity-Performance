# Normal detail, reconstruction and deformation

Unity 6.7. Open for bumps, embossing, ripples, brushed or cracked surfaces, facets. A changed normal changes only the light; the outline stays. [Coordinates](../shader-authoring/coordinates.md).

**Normal map to world** (import Texture Type Normal map)

```hlsl
// normalWS and tangentWS interpolated; tangentWS.w = tangentOS.w * GetOddNegativeScale()
float3 nTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _BumpScale);
float3 bitangent = tangentWS.w * cross(normalWS, tangentWS.xyz);
float3 N = normalize(nTS.x * tangentWS.xyz + nTS.y * bitangent + nTS.z * normalWS);
```

**Normal from any height function** (noise, distance, waves), no texture needed

```hlsl
float Height(float2 uv) { return ValueNoise(uv * 12); }        // your function, 0..1
float3 NormalFromHeight(float2 uv, float strength)             // tangent space
{
    float e = 0.004, h = Height(uv);
    float2 slope = float2(Height(uv + float2(e, 0)) - h, Height(uv + float2(0, e)) - h) / e;
    return normalize(float3(-slope * strength, 1));            // slope is large: start with strength 0.02 to 0.05
}
```

White = high. Dents instead of bumps: change the sign of strength.

- **Embossed shape or bevel**: height = `saturate(1 + d / bevel)` with a distance d. [Shapes](sdf-shapes.md).
- **Ripple** from a hit: height = `sin((r - time * speed) * 40) * exp(-r * 6) * exp(-age * 2)`.
- **Facets, low poly, crystal**: `n = normalize(cross(ddy(posWS), ddx(posWS))); n *= sign(dot(n, V));` one flat normal per triangle; the sign makes it independent of the graphics API.
- **Brushed metal**: noise stretched 1 : 50 along the brushing direction.

**Combine two normals**: `BlendNormalRNM(base, detail)`, both decoded and in tangent space (`CommonMaterial.hlsl` in the core package). Adding the xy parts and normalizing is enough for small details. Never mix the raw texture colors. Weaker: `normalize(float3(n.xy * s, n.z))`, not `n * s`.

**After moving vertices** calculate the normal again: neighbors in [vertex deformation](vertex-deformation.md); for a height field y = f(x, z): `normalize(float3(-dfdx, 1, -dfdz))`. Object to world: `TransformObjectToWorldNormal`, not the matrix for positions, otherwise a stretched ball is lit wrong.

**Back faces** (leaves, cloth): fragment input `FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC`, then `N *= IS_FRONT_VFACE(face, 1, -1)`. Graph: Render Face Both; the Lit target flips by itself, for Unlit use Is Front Face → Branch.

**Graph**
- Sample Texture 2D with Type **Normal**, Space Tangent → Normal (Tangent Space) block.
- **Normal From Height**: Strength starts at 0.01; it uses screen derivatives and shows 2 × 2 pixel steps close up. **Normal From Texture**: smoother, samples the height map three times; Offset 0.5, Strength 8.
- **Normal Blend**: Mode Reoriented for detail maps. **Normal Strength** 0 to 2.

**What goes wrong**
- Light comes from the wrong side vertically: green channel of the map made for the other convention; Flip Green Channel in the import settings.
- Seams or black spots: mesh without tangents, or a mirrored part without the sign in tangentWS.w.
- Surface looks flat: strength multiplied into all three components, or the map imported as Default.
- Sparkling at a distance: bumps finer than a pixel; lower strength and smoothness with distance.

[Triplanar normals](mapping.md), [lighting](lighting-models.md).

Sources: core 17.7 `Packing.hlsl`, `CommonMaterial.hlsl`; Shader Graph 17.7 `NormalFromTextureNode.cs`, `NormalFromHeightNode.cs`.
