## Shader recipes: refraction, water, flow maps, noise

Open when: making glass, heat-haze or water shaders, refraction, flowing/scrolling surfaces (rivers, lava), or procedural noise patterns.

Graph basics: [Shader Graph basics](shaders-shader-graph.md). Other effects: [Shader recipes](shaders-recipes.md). Opaque/Depth Texture cost and mobile pass merging: [URP settings](../rendering-engine/urp-settings.md).

**Screen-space refraction** (shadersvfx p93–101)
1. URP Asset: Opaque Texture on. Opaque Downsampling is cheaper and slightly blurs, but on mobile it blocks pass merging.
2. Lit graph, Surface Type Transparent (Scene Color only works on transparent materials).
3. Offset UV: Refract(Negate(Normalize(View Direction World)), Normalize(Normal World), `IOR`; Refract wants the direction from the camera to the surface, View Direction points the other way) → Transform World → Tangent (Direction); Add Screen Position → Scene Color UV.
4. Add a normal map (Sample Texture 2D, Type Normal → Normal Strength) to the offset; a flat plane otherwise just shows a shifted image.
5. Tint: Lerp(Scene Color, `Color`, `Opacity`) → Base Color.
- Shows only opaque objects; transparent ones behind vanish. Objects in front can bleed in at edges: compare Scene Depth at the offset UV and fall back to the unshifted UV when closer.

**Water** (shadersvfx p56–63)
1. URP Asset: Depth Texture on (Opaque Texture only if refracting). Lit graph, Transparent; dense plane mesh if it swells.
2. Depth fade Sub Graph: Scene Depth (Eye) − Screen Position (Raw).w, ÷ `Depth`, Saturate.
3. Color: Lerp(`ShallowColor`, `DeepColor`, fade) → Base Color; its alpha → Alpha (shallow more transparent).
4. Wavelets: a panner Sub Graph (Time × `Speed` → Tiling And Offset). Sample one normal map twice with different speed and direction, add, scale strength by an edge fade so it calms near shores → Normal. Smoothness from a property.
5. Swell: Gradient Noise on panned UV × `Displacement` → Position Y (Object), X and Z unchanged → Vertex Position.
- Foam: Step or Smoothstep on the depth fade near 0 → white in Base Color.

**Flow maps** (rivers, lava, swirls)
1. Flow texture RG = direction; import with sRGB off, decode `flow = tex.rg × 2 − 1`.
2. Phases `p0 = frac(Time × Speed)`, `p1 = frac(Time × Speed + 0.5)`; sample the main texture at `uv − flow × p0 × Strength` and at the same with `p1`.
3. Blend `lerp(a, b, abs(1 − 2 × p0))`: each sample is hidden as it resets, so no visible jump.
- Use for normal maps too (water). Paint flow maps in an external tool or derive from a spline.

**Noise**
- Nodes: Gradient Noise (Perlin-like, smooth), Simple Noise (value), Voronoi (cells, cracks, caustics). Layer 2–3 scales (octaves) for detail.
- C#: `Mathf.PerlinNoise(x, y)` is roughly 0..1 and may slightly overshoot; same input, same output, so a seed offset gives reproducible terrain (shadersvfx p115–118).
- Per-pixel noise costs ALU every frame: on mobile bake it into a tiling texture once the look is final.
