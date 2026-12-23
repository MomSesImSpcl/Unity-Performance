# Car paint, rust, worn paint and carbon fiber

Unity 6.7 / URP 17.7. Open for vehicles, machines, weathered props: several layers on one surface.

**Start**: URP **Lit** graph with **Clear Coat** on in the Graph Settings (blocks **Coat Mask**, **Coat Smoothness**); no graph: shader **Complex Lit**. HDRP: Create > Shader Graph > From Template > **Car Paint**, and in the sample Material Samples `CoatedCarbonFiber_Stacklit`.

**Car paint** = metallic body + flakes + sharp coat
1. Body: Metallic 1, Smoothness 0.5, Base Color dark at the edge: `lerp(float3(0.45, 0.02, 0.02), float3(0.10, 0, 0.02), pow(1 - NdotV, 1.5))`. This color change makes the paint, not the red.
2. Flakes: a random lean per cell, 150 cells per object width.
```hlsl
float3 r = HashInt2(int2(floor(uv * 150)));
float3 flakeN = normalize(N + (r * 2 - 1) * 0.35);
float3 flakes = pow(saturate(dot(flakeN, normalize(L + V))), 60) * r.z * flakeColor * 0.8;    // to Emission
flakes *= saturate(1.5 - 2 * fwidth(uv.x * 150));                                             // gone far away
```
3. Coat: Coat Mask 1, Coat Smoothness 0.95. Solid color paint: Metallic 0, no flakes. Matte paint: Coat Smoothness 0.4. Pearl: [iridescence](iridescence.md).

**Rust through paint**: noise with a threshold, plus a dark raised rim. Without the rim it looks like a color stain.
```hlsl
float n = Fbm(uv * 5, 5, 0.5) + _Amount - 0.5;                       // _Amount 0.5: half rusted
float rust = smoothstep(0.5, 0.525, n);
float rim = smoothstep(0.45, 0.5, n) * (1 - rust);
float grain = smoothstep(0.3, 0.65, Fbm(uv * 21, 3, 0.5));
float3 rustColor = lerp(float3(0.06, 0.02, 0.01), float3(0.40, 0.14, 0.035), grain);
baseColor = lerp(paint * (1 - 0.6 * rim), rustColor, rust);
smoothness = lerp(0.75, 0.12, rust);  metallic = 0;
height = 0.006 * (rim - 0.7 * rust + rust * grain);                  // to the normal
```
Drive `_Amount` higher at edges, joints and below screws; pull streaks down with a second noise stretched 1:8 in Y. **Chipped paint**: same threshold, bare steel (Metallic 1, 0.56 0.57 0.58, Smoothness 0.6) inside, rust only as a thin ring. Metallic is 0 or 1; values between only in the transition pixels.

**Carbon fiber**: twill 2 × 2, bundles that light up in turn
```hlsl
float2 p = uv * 20, cell = floor(p), f = frac(p) - 0.5;              // 20 bundles per object width
bool warp = frac((cell.x + cell.y) / 4 + 0.001) < 0.5;
float a = warp ? f.x : f.y;
float bundle = sqrt(saturate(1 - 3.6 * a * a));                      // each bundle is a small cylinder
float3 G = warp ? B : T;                                             // fiber direction (world tangents)
N = normalize(N + (warp ? T : B) * a * 0.5);
```
Base Color 0.02 to 0.04, Metallic 0, stretched highlight along `G` (F0 0.25, roughness 0.45, aniso 0.8) × `bundle` from [directional highlights](directional-highlights.md), then coat 1 / 0.97. A checker of two grays without the changing highlight looks like cloth.

**What goes wrong**
- Rust shines: smoothness map inverted, or Metallic 1 in the rust.
- Paint looks like plastic: no flakes and no edge darkening, or nothing to reflect.
- Coat has no effect: Clear Coat off in the Graph Settings.

Dirt, wetness, snow on top: [weathering](terrain-weather.md). Normal from height: [normals](../shader-techniques/normals.md).

Sources: URP 17.7 `UniversalLitSubTarget.cs`, `ComplexLit.shader`; HDRP 17.7 sample Material Samples.
