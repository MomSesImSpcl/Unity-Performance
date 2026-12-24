# Directional highlights in URP: brushed metal, silk, velvet, hair

Unity 6.7 / URP 17.7. URP Lit has only a round highlight. These lobes run in a **Custom Function** node (Type File) of a Lit graph and go to **Emission**, on top of the round one. HDRP: Lit with Material Type Anisotropy, Fabric, Hair.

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
        (D_KajiyaKay(ShiftTangent(G, N, 0.1 + jitter), H, 120) * 0.02             // narrow, white
       + D_KajiyaKay(ShiftTangent(G, N, -0.1 + jitter), H, 20) * 0.08 * tint);    // wide, hair color
}
void Directional_float(float3 PositionWS, float3 N, float3 G, float3 V, float3 F0, float Roughness, float Aniso,
                       out float3 NormalWS, out float3 Glow)
{
    NormalWS = N; Glow = 0;
    #ifndef SHADERGRAPH_PREVIEW
        Light m = GetMainLight(TransformWorldToShadowCoord(PositionWS, false), true, false);
        Glow = StretchedSpecular(N, G, V, m.direction, F0, Roughness, Aniso) * m.color * m.shadowAttenuation;
        NormalWS = GetAnisotropicModifiedNormal(G, N, V, 0.7);    // only for StretchedSpecular
    #endif
}
```

**Connect** (all vectors world space, V normalized): Graph Settings, **Fragment Normal Space: World**; `NormalWS` → Normal, `Glow` → Emission. G along U is the **Tangent Vector**, along V the **Bitangent Vector**. Velvet and hair: call `Sheen` or `StrandSpecular` in place of `StretchedSpecular`.

| Material | Lobe and start values |
| --- | --- |
| Brushed metal | StretchedSpecular × 0.6, F0 = metal color, roughness 0.35, aniso 0.85; Metallic 1, Smoothness 0.65; scratches |
| Silk, satin | StretchedSpecular, F0 = cloth color × 0.5, roughness 0.45, aniso 0.8, Smoothness 0.4 |
| Velvet | Sheen, color = cloth color × 4, at most 1, roughness 0.35; plus `color * SampleSH(N) * pow(1 - NdotV, 3)`; base color dark, Smoothness 0 |
| Hair | StrandSpecular, G from root to tip; [hair and fur](hair-fur.md) |

**Scratches** make it brushed metal instead of chrome. Before the call: `N = normalize(N + cross(G, N) * (ValueNoise(uv * float2(6, 150)) - 0.5) * 0.25)`; 6 along G (here U), 150 across; a scratch needs 2 pixels.

`aniso` 0 = round, 0.85 = clear line across G. For more lights repeat the call in the [additional light loop](../shader-authoring/custom-lighting.md).

**What goes wrong**
- Highlight turned by 90°: G is the direction of the threads, not across them.
- Highlight breaks at a UV seam: build G from an object axis, `normalize(axis - N * dot(axis, N))`.
- Undeclared `D_Charlie`: Unlit graph; use Lit or include `Lighting.hlsl`.

Sources: core 17.7 `BSDF.hlsl`, `ImageBasedLighting.hlsl`.
