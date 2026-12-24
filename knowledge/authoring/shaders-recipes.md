## Shader recipes: outline, toon, rim, dissolve, vertex motion

Open when: making an outline, toon/cel, rim highlight, dissolve or vertex-animated (wind, flag, wobble) shader.

Graph basics: [Shader Graph basics](shaders-shader-graph.md). Water, refraction, flow, noise: [Water and refraction](shaders-water-refraction.md). Costs: [GPU load](../rendering-engine/gpu-load.md).

**Outline, back-face shift** (shadersvfx p36–37)
1. Unlit graph: Vertex Position = Position (Object) + Normal Vector (Object) × `Thickness` (~0.02); Base Color = `OutlineColor`.
2. Graph Settings > Render Face = Back.
3. Add it as a second material on the renderer (one more draw); with several submeshes it only wraps the last one. Or draw a layer with it through Render Objects: [URP features](shaders-urp-features.md).
- Hard-edged meshes split normals and crack: bake smoothed normals into a UV channel or vertex color and shift along those. Uneven width on complex meshes: use the full-screen edge outline instead.

**Toon / cel ramp** (shadersvfx p35–40)
1. Dot Product of Normal Vector (World) and Main Light Direction. The node points away from the light, so Remap -1..1 → 1..0.
2. Step it: Multiply by `Shades`, Round, Divide by `Shades`; or Sample Gradient (Fixed mode) / a ramp texture (Clamp wrap).
3. Multiply by light color and base texture → Base Color of an Unlit graph.
- Light color and shadows: Custom Function calling `GetMainLight(TransformWorldToShadowCoord(worldPos))`, using `color` and `shadowAttenuation`. In an Unlit graph add `_MAIN_LIGHT_SHADOWS`, `_MAIN_LIGHT_SHADOWS_CASCADE`, `_SHADOWS_SOFT` as global Multi Compile keywords, else shadows read as lit.

**Rim / Fresnel highlight for interactables**
- Fresnel Effect (Power 2–5) × `RimColor` (HDR) × `RimIntensity` → Emission (Lit) or added to Base Color.
- On hover, raise `RimIntensity` on that object's material (property ID cached). For one highlighted object at a time, swapping in a highlight material avoids instancing materials; see [Decals and materials](shaders-decals-materials.md).
- Flat faces show little Fresnel: add a Time-driven Sine pulse. Halo variant: Unlit Transparent, Alpha = Strength × (One Minus Fresnel)^Power (urp p140–144).

**Dissolve**
1. Gradient Noise or a noise texture → `n`. Enable Alpha Clipping; Alpha = `n`, Alpha Clip Threshold = `Cutoff`.
2. Edge glow: Step(`n`, `Cutoff` + `EdgeWidth`) − Step(`n`, `Cutoff`), × `EdgeColor` (HDR) → Emission.
3. Animate `Cutoff` 0 → 1 from code or Timeline. Shadows clip with it.
- Alpha clip delays the draw's own depth write and costs it hidden surface removal on mobile GPUs; earlier opaques still reject its fragments ([discard](../shaders/gpu-tile-based-shaders.md)). Swap the dissolve material in only while dissolving.
- Leave Alpha Clipping off on graphs whose Alpha and Alpha Clip Threshold are constant: Unity's URP graph reference warns of artifacts and needless MSAA cost.

**Vertex animation** (wind, flags, bobbing; vfx p118)
- Vertex Position = Position + offset, offset = Sine(Time × `Speed` + Position.x × `Frequency`) × `Amplitude` × mask. Mask from vertex color or UV.y keeps roots still.
- Use world position in the phase so neighbours don't move in sync; shadows follow automatically.
- Normals are not recomputed (lighting stays flat) and bounds don't grow: large offsets pop out of culling, so enlarge `Renderer.localBounds` or the mesh bounds.
