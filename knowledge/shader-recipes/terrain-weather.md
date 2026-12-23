# Terrain layers, snow, rain, puddles, dust

Unity 6.7 / URP 17.7. Sand, mud, asphalt: [ground](ground-masonry.md).

**Terrain**: Create > Shader Graph > URP > **Terrain Lit Shader Graph** (HDRP: TerrainLit), assign in Terrain Settings > Material. Nodes **Terrain Texture** and **Terrain Properties** read the painted layers. Copy from the sample **Terrain Shaders**: `CNM Simple Height` (height blend), `CNM Hex Height` (hides the tiling), `CSNOH Auto Material Simple` (grass, dirt, rock, snow by slope and altitude).

**By slope**: `rock = smoothstep(0.25, 0.4, 1 - N.y + 0.2 * (noise - 0.5))` starts at 41°. Without noise the border looks like a bathtub line. Join layers by [height blend](../shader-techniques/masks.md), width 0.1, not by a soft fade.

**Weather on any material**: sample Production Ready Shaders, folder Weather: `RainExample`, `RainFloorExample`, `RainRocksExample`, `SnowExample`; use their sub graphs (Puddles, RainRipples, Rain_Drips, Wet, Snow) in your own Lit graph. As HLSL:

```hlsl
float SnowCover(float3 N, float2 xz, float amount)              // amount 0..1; N with the normal map
{
    return smoothstep(0, 0.12, N.y - lerp(1.15, 0.1, amount) + 0.5 * (Fbm(xz * 1.5, 4, 0.5) - 0.5));
}
float2 Puddle(float2 xz, float amount)                          // x water, y damp ground around it
{
    float n = Fbm(xz * 0.5, 4, 0.5), level = lerp(0.25, 0.52, amount);
    return 1 - smoothstep(level - 0.06, level + float2(0, 0.12), n);
}
float2 RainRings(float2 p, float time, float amount)            // slope of the water; p = xz * 5
{
    float2 slope = 0;
    for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++)
    {
        int2 id = int2(floor(p)) + int2(x, y);
        float start = HashInt2(id).z, age = frac(time + start);
        float3 r = HashInt2(id + int(floor(time + start)) * 31);   // new place each time
        float2 d = p - (id + 0.5 + (r.xy - 0.5) * 0.6);
        float l = length(d), wave = sin(clamp((l - age * 0.75) * 32, -TWO_PI, 0));
        slope += step(r.z, amount) * d / max(l, 0.01) * wave * smoothstep(0, 0.05, l) * (1 - age) * (1 - age);
    }
    return slope;
}
```

**Rain**, in this order
1. Everything damp: Base Color × lerp(1, 0.4, w), Smoothness → 0.75; w = damp × porosity (concrete, soil 1; metal, glass 0). Color darker **and** smoother; only smoother looks like varnish.
2. Puddles on faces with `N.y > 0.95`: Smoothness 0.97, Base Color × 0.5, normal `normalize(float3(slope.x, 1, slope.y))` with slope = RainRings × 0.35, no ground normal map.
3. Streaks down walls (`Rain_Drips`), falling drops: [rain](../particle-recipes/rain.md).

**Snow**: Base Color (0.86 0.89 0.94), Smoothness 0.3, normal 75 % towards the mesh normal, blue light in the shadow edge: `(saturate((nl + 0.4) / 1.4) - saturate(nl)) * float3(0.10, 0.20, 0.40)` × light → Emission. Glitter: flakes from [glitter](card-metal-glitter.md), 1.5. Footprints: [interaction](../shader-techniques/interaction-fields.md).

**Ice crust**: same mask with a higher threshold, Base Color (0.55 0.68 0.75), Smoothness 0.9. **Dust**: mask N.y × noise × (1 - AO), Base Color → (0.35 0.30 0.24) at 0.5, Smoothness → 0.15.

**Change of weather**: global values (`Shader.SetGlobalFloat`) for all materials, sky and fog. Clouds first (30 s), then rain: damp in 20 s, puddles in 60 s. Drying takes three times as long. Snow 60 to 120 s.

**What goes wrong**: snow under roofs (needs a mask or depth from above); snow turns with the object (N in object space).

Sources: Shader Graph 17.7 samples Terrain Shaders, Production Ready Shaders.
