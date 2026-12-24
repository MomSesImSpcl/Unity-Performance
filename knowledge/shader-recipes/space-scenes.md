# Stars, nebula, galaxy, planet

Unity 6.7. Open for space backgrounds, star skies, planets, spiral galaxies. Comets, dust: [particle cosmic](../particle-recipes/cosmic.md). [Black hole, warp](black-hole-warp.md).

**Start from**: stars and nebula in a [sky material](sky-atmosphere.md) (`dir` = normalized view direction), galaxy on a quad (Unlit, Additive), planet on a sphere (Unlit with the light below). Shipped: `SkyPlanet` graph, URP Package Samples, 3D Skybox. Fixed sky: `Camera.RenderToCubemap` once, then Skybox/Cubemap.

**Stars**: few large, many small, big empty areas

```hlsl
float Stars(float3 dir, float scale, float density)                      // 3D cells: no poles, no seam
{
    float3 p = dir * scale, c = floor(p), h = HashInt3((int3)c), q = p - c - 0.2 - 0.6 * h;
    float light = lerp(0.4, 5, pow(frac(h.z * 61), 8));                  // few are really bright
    return (frac(h.x * 37) < density) * exp(-dot(q, q) / 0.012) * light;
}
float3 SpaceSky(float3 dir)
{
    float3 w = float3(Fbm(dir * 1.3 + 7, 4, 0.5), Fbm(dir * 1.3 + 19, 4, 0.5), 0.5) - 0.5;
    float gas = saturate(Fbm(dir * 1.6 + 3 * w, 5, 0.55) * 2.6 - 1.2);   // covers about half of the sky
    float dust = saturate(Fbm(dir * 2.5 + 31, 4, 0.55) * 3 - 1.2) * (1 - gas);
    float3 neb = lerp(float3(0.01, 0.03, 0.16), float3(0.45, 0.05, 0.28), gas) * gas + float3(1, 0.6, 0.3) * pow(gas, 4) * 0.5;
    return neb * (1 - 0.85 * dust) + (Stars(dir, 45, 0.5) + 1.5 * Stars(dir, 22, 0.25)) * float3(0.8, 0.9, 1);
}
```

Gas mostly under 0.3, stars up to 5: that contrast makes depth. Two hues at most.

**Planet**

```hlsl
// N world normal, q object normal (turns with the planet), L to the sun
float h = Fbm(q * 2 + 11, 5, 0.5) + 0.25 * (Fbm(q * 7, 3, 0.5) - 0.5), land = smoothstep(0.5, 0.52, h);
float3 ground = lerp(float3(0.06, 0.16, 0.04), float3(0.35, 0.25, 0.13), saturate((h - 0.54) * 9));
ground = lerp(ground, 0.8, smoothstep(0.72, 0.8, abs(q.y) + 0.35 * (h - 0.5)));                // polar ice
float3 sea = lerp(float3(0.01, 0.05, 0.16), float3(0.02, 0.18, 0.25), saturate((h - 0.4) * 9));
float cloud = saturate(Fbm(q * float3(3, 5, 3) + 2 * Fbm(q * 2 + t * 0.02, 3, 0.5) + 40, 4, 0.55) * 4 - 2.1);
float day = smoothstep(-0.12, 0.35, dot(N, L)), glint = pow(saturate(dot(N, normalize(L + V))), 90) * (1 - land) * (1 - cloud);
float3 col = lerp(lerp(sea, ground, land), 0.85, cloud) * day * 1.6 + glint * 1.2
           + float3(0.25, 0.5, 1) * pow(1 - saturate(dot(N, V)), 3) * smoothstep(-0.35, 0.4, dot(N, L)) * 1.6;   // air
```

Air outside the disc: second sphere × 1.06, Cull Front, additive, `pow(saturate(dot(-N, V)) * 2.8, 3)` on the day side. Light from the side. City lights: `ValueNoise(q * 40) > 0.85` × night. Gas giant: `Fbm(q * float3(1, 9, 1), 5, 0.5)` through a ramp. Ring: flat disc, `ValueNoise(r * 40)`.

**Galaxy** on a tilted quad, p = -1 to 1, a = angle, r = length

```hlsl
float ph = 2 * a + 7 * log(r + 0.05 + 0.3 * (Fbm(p * 3, 3, 0.5) - 0.5)), arm = pow(0.5 + 0.5 * cos(ph), 2.5);   // 2 arms
float disk = exp(-r * 2.6) * smoothstep(1, 0.7, r), clumps = saturate(Fbm(p * 8, 4, 0.55) * 2 - 0.5);
float3 col = lerp(float3(0.25, 0.4, 1), float3(1, 0.75, 0.45), exp(-r * 4)) * disk * (0.3 + 3 * arm * clumps);
col *= 1 - 0.6 * pow(0.5 + 0.5 * cos(ph + 1.1), 6);   // dust lane
col += float3(1, 0.4, 0.55) * arm * disk * pow(clumps, 6) * 1.5 + float3(1, 0.85, 0.6) * exp(-r * r * 60) * 2.2;
```

**What goes wrong**: stars flicker (smaller than 1.5 pixels: raise the 0.012); gray milk (gas everywhere: raise 1.2).

Code rendered outside Unity.
