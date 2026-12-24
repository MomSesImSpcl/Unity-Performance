# How to read the recipes

Unity 6.7 / Shader Graph and URP 17.7. Open when a name, unit or value in a recipe is unclear.

**Use a recipe like this**
1. Take the start it names: a sample graph, a graph template or a file of the [templates](../shader-authoring/templates.md).
2. Paste the code where the template says "replace" and pass `_Time.y` as `t`. Arrays go into `UnityPerMaterial` too. In a graph: Custom Function node, Type File, same inputs and outputs. [Sub graphs and functions](../shader-authoring/subgraphs-functions.md).
3. Keep the start values for the first picture. Render, look, change one value at a time. [Render, look, fix](../shader-authoring/validation.md).

| Name | Meaning |
| --- | --- |
| `uv` | 0 to 1, (0, 0) bottom left |
| `p`, `r`, `a` | centered position, mostly -1 to 1 (`uv * 2 - 1`); `length(p)`; angle in turns or radians, as stated |
| `d` | signed distance: negative inside, 0 on the edge |
| `n`, `h` | noise value 0 to 1; random values 0 to 1 of a cell |
| `t`, `age` | seconds; 0 to 1 over the life of one effect |
| `N`, `V`, `L` | unit vectors: surface normal, surface to camera, surface to light; same space |
| `posOS`, `posWS`, `viewTS` | endings OS object, WS world, VS view, TS tangent space. In UrpUnlit: `posOS = TransformWorldToObject(positionWS)`, `screenUV = ComputeNormalizedDeviceCoordinates(positionWS, UNITY_MATRIX_VP)` |
| `hue` | saturated base color, brightest channel 1 |
| `mask`, `rim` | 0 to 1; `pow(1 - saturate(dot(N, V)), 3)` |

**Functions without a source** come from `ShaderNoise.hlsl` ([templates](../shader-authoring/templates.md)); input is position × number of cells.

| Call | Result |
| --- | --- |
| `ValueNoise`, `GradientNoise(p)` | 0 to 1, one blob per cell |
| `Fbm(p, octaves, 0.5)` | 0 to 1, but mostly 0.3 to 0.7: stretch with `saturate(x * 1.8 - 0.4)` |
| `Voronoi(p, 1)` | x nearest point, y second nearest, z random number of the cell; `y - x` = 0 on the borders |
| `HashInt1`, `HashInt2`, `HashInt3` | three random numbers 0 to 1 for a whole-number cell |
| `SdCircle`, `SdStar`, `SdSegment`, `SdfFill(d)` | distance; `SdfFill` turns it into an antialiased 0 to 1 |

**Colors** in code are linear, as in a Linear color space project. A hex value or a color marked sRGB belongs in a Color property, which converts it. "× 3" or "HDR 3" means brighter than white: it glows only with HDR on and Bloom in the Volume. Color textures: sRGB on. Masks, heights, flow maps, letters: sRGB off. Normal maps: type Normal map.

**Blend words**: Additive = `One One` or `SrcAlpha One`, light only. Alpha = `SrcAlpha OneMinusSrcAlpha`. Premultiplied = `One OneMinusSrcAlpha`, color already multiplied by alpha; glows and covers in one pass. [Transparency](../shader-techniques/transparency.md).

**Sizes**: "pixels" are pixels at 1080 lines; multiply by `_ScreenParams.y / 1080`. "Per second" is seconds, not frames: `floor(t * 12)` changes 12 times per second.

**Time**: `_Time.y` counts from the start of the game and gets coarse after hours. Loops: `frac(t * speed)`. A speed that changes while the effect runs jumps when it is multiplied with `t`: add up the phase in C#. One-shot effects get `age` from C# or the particle, so that pause and replay work. [Runtime control](../shader-authoring/runtime-control.md).

**Values** are artistic start values, not measurements. "Rendered outside Unity" means: the formula was compiled with the D3D compiler and looked at as a picture, without Unity's lighting. How facts and values were checked: [validation](../../research/shader-authoring/validation.md).
