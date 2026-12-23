# Directional highlights in URP: brushed metal, silk, velvet, hair

Unity 6.7 / URP 17.7. The URP Lit target has only a round highlight. These lobes run in a **Custom Function** node (Type File) of a Lit graph and go to **Emission**. HDRP has them built in: Lit with Material Type Anisotropy, Fabric, Hair, StackLit.

```hlsl
// G = unit direction of the scratches, threads or strands in world space
float3 StretchedSpecular(float3 N, float3 G, float3 V, float3 L, float3 F0, float roughness, float aniso)
{
    float3 T = normalize(cross(G, N)), B = cross(N, T), H = normalize(L + V);
    float rt, rb; ConvertAnisotropyToRoughness(roughness, aniso, rt, rb);
    float nl = saturate(dot(N, L)), nv = max(dot(N, V), 0.01);
    return F_Schlick(F0, saturate(dot(L, H))) * PI * nl * DV_SmithJointGGXAniso(dot(T, H), dot(B, H), dot(N, H),
        dot(T, V), dot(B, V), nv, dot(T, L), dot(B, L), nl, rt, rb);
}
float3 Sheen(float3 N, float3 V, float3 L, float3 color, float roughness)
{
    float nl = saturate(dot(N, L)), nh = saturate(dot(N, normalize(L + V)));
    return color * PI * nl * D_Charlie(nh, roughness) * V_Ashikhmin(nl, max(dot(N, V), 0.05));
}
float3 StrandSpecular(float3 N, float3 G, float3 V, float3 L, float3 tint, float jitter)
{
    float3 H = normalize(L + V);
    return saturate(dot(N, L) * 0.7 + 0.3) *
        (D_KajiyaKay(ShiftTangent(G, N, 0.1 + jitter), H, 120) * 0.04             // narrow, white
       + D_KajiyaKay(ShiftTangent(G, N, -0.1 + jitter), H, 20) * 0.25 * tint);    // wide, hair color
}
void Directional_float(float3 PositionWS, float3 N, float3 G, float3 V, float3 F0, float Roughness, float Aniso,
                       out float3 NormalWS, out float3 Glow)
{
    NormalWS = N; Glow = 0;
    #ifndef SHADERGRAPH_PREVIEW
        Light m = GetMainLight(TransformWorldToShadowCoord(PositionWS, false), true, false);
        Glow = StretchedSpecular(N, G, V, m.direction, F0, Roughness, Aniso) * m.color * m.shadowAttenuation;
        NormalWS = GetAnisotropicModifiedNormal(G, N, V, 0.7);    // stretches the reflected surroundings
    #endif
}
```

**Connect** (all vectors world space): Graph Settings, **Fragment Normal Space: World**. Position, Normal Vector, Normalize(View Direction) and G into the node; `NormalWS` → Normal, `Glow` → Emission. G along U is the **Tangent Vector**, along V the **Bitangent Vector**. With a normal map feed its world normal as N.

| Material | Lobe and start values |
| --- | --- |
| Brushed metal | StretchedSpecular × 0.6, F0 = metal color, roughness 0.35, aniso 0.85 |
| Silk, satin | StretchedSpecular, F0 = cloth color × 0.5, roughness 0.45, aniso 0.8, base Smoothness 0.4 |
| Velvet | Sheen, color = cloth color × 2, at most 1, roughness 0.35, base color dark, Smoothness 0.2, `NormalWS = N` |
| Hair | StrandSpecular, `NormalWS = N`; [hair and fur](hair-fur.md) |

`aniso` 0 = round, 0.85 = clear line; the line runs across G. For more lights repeat the call in the [additional light loop](../shader-authoring/custom-lighting.md).

**What goes wrong**
- Highlight turned by 90°: G is the direction of the threads, not across them.
- Highlight breaks at a UV seam: the tangents jump there; build G from the object axis, `normalize(axis - N * dot(axis, N))`.
- Undeclared `D_Charlie`: an Unlit graph has no lighting include; use Lit or include `Lighting.hlsl`.

Sources: core 17.7 `BSDF.hlsl`, `CommonMaterial.hlsl`, `ImageBasedLighting.hlsl`; URP `BRDF.hlsl`.
