## Ray-marched clouds, fBm noise, wood and terrain from noise

Open when: making a volumetric cloud or fog on a cube, a procedural wood or marble texture, porting ShaderToy code, or generating terrain heights from noise.

Noise nodes and baking: [Water and refraction](shaders-water-refraction.md). Graph basics: [Shader Graph basics](shaders-shader-graph.md).

**Ray-marched cloud** (unlit, Transparent Shader Graph on a cube; all in Object space)
1. Ray origin = Position (Object). Ray direction = Normalize(Position minus Camera Position transformed World to Object).
2. Custom Function loop: `numSteps` steps of `stepSize` along the ray, sample a 3D texture, add the red channel to `density`; output `density * densityScale` to Base Color and Alpha.
3. 3D texture: a Texture 3D material property; `SAMPLE_TEXTURE3D` needs a `UnitySamplerState` (Sampler State node, wrap Clamp). An `offset` input moves the texture inside the cube. Alternatives to a baked texture: layered Perlin noise or a pre-baked tileable noise texture. Make 3D textures in Houdini or Blender.
4. Lighting: from each sample, march `numLightSteps` toward the main light (`-lightDir * lightStepSize`) and add the density. `lightTransmission = exp(-lightAccumulation)`; `shadow = darknessThreshold + lightTransmission * (1 - darknessThreshold)`; `finalLight += density * transmittance * shadow`; `transmittance *= exp(-density * lightAbsorb)`.
5. Output `float3(finalLight, transmission, transmittance)`. Lerp(`shadowColor`, `color`, finalLight) to Base Color; Alpha = One Minus transmission, where `transmission = exp(-density)`.
- Cost: the light loop is nested, so each view step costs `numLightSteps` more samples. Unity says to keep `numLightSteps` as low as possible; measure on the target.

**fBm (Musgrave) noise in a Custom Function**
- Sum several octaves: each adds noise at `lacunarity` times the frequency with amplitude scaled by `lacunarity^-dimension`. More octaves add detail. `dimension` inversely controls contrast; higher `lacunarity` gives smaller, finer features.
- Wood: distort the position with fBm, stretch along one axis, layer a dirt and a grain term, then lerp `ColorA` (grain lines), `ColorB` (base) and a fixed third color.
- Stylised wood without code: V times `Frequency` plus Gradient Noise times `NoiseScale`, take **Fraction** for repeating grain lines, multiply it by its One Minus times `Contrast`, Power by `PatternIntensity`, Add U, Lerp `ColorA` to `ColorB`.

**Porting ShaderToy code** (GLSL to HLSL): `vec` to `float`, `fract` to `frac`, `mix` to `lerp`; other GLSL differences are not covered by the source. Put the code in a Custom Function ([naming](shaders-shader-graph.md)).

**Heightmap from noise** (C#)
- `Mathf.PerlinNoise(x / width * scale + offsetX, y / height * scale + offsetY)` per cell, then `terrainData.heightmapResolution = width + 1`, `terrainData.size`, `SetHeights(0, 0, heights)`.
- Random offsets give a different terrain each run (seeds: [Water and refraction](shaders-water-refraction.md)). Cap resolution and cache results: noise is costly in 3D or over large areas, and for 3D noise Unity says Simplex is less intensive than Perlin.

Sources: https://unity.com/resources/create-shaders-visual-effects-urp-unity-6 (p103-p113, p115-p127)
