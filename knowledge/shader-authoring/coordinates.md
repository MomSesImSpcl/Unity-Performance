# Coordinate spaces, normals and depth

Unity 6.7. Name intermediate values by space (`positionWS`, `viewTS`, `screenUV`). Convert once at an explicit boundary; adding values from different spaces does not become valid because their dimensions match.

| Space | Typical use / conversion |
| --- | --- |
| Object/local | Attached patterns, deformation, card-local masks; respect mesh pivot, scale and orientation |
| World | Aligned terrain/weather/noise; HDRP camera-relative values may need `GetAbsolutePositionWS` for a stable absolute pattern |
| View | Camera-aligned normals, depth and refraction offsets; directions have no translation |
| Clip | Homogeneous vertex position; keep float4 until rasterization, use the pipeline transform helpers |
| NDC/screen UV | Divide clip XY by W once, then apply the pipeline's convention/scale/stereo helpers; pixel SV_POSITION is already raster-space data |
| Tangent | Normal maps, anisotropy and card foil; basis includes normal, tangent and handedness, including mirrored transform signs |
| UV | Texture coordinates may be tiled or atlas subrects; they are not automatically sprite-local or aspect-correct |

URP examples: `TransformObjectToHClip`, `TransformObjectToWorld`, `TransformWorldToView`, `GetVertexPositionInputs`, `GetVertexNormalInputs`. Use normal transforms for normals, direction transforms for directions. Under non-uniform scale a normal needs inverse-transpose handling; simply multiplying it like a position tilts highlights incorrectly. Normalize after interpolation/normal blending as required by the shading model.

Construct a tangent basis consistently and compare vectors in that basis. A flat card's tangent-space view direction changes as it tilts; a world-space view direction also changes with the card's global orientation. Choose intentionally. Graph **Main Light Direction** in inspected URP 17.7 returns the opposite sign of HLSL `GetMainLight().direction`; [lighting](custom-lighting.md) states the conversion.

Raw scene depth is non-linear and API-dependent, often reversed-Z. Use the pipeline's `LinearEyeDepth`/world reconstruction helpers with its `_ZBufferParams` and inverse VP matrix. Orthographic cameras need their supported path too. Never subtract raw device depth from world Y. [Depth reconstruction](../shader-techniques/depth.md), [screen mapping](../shader-techniques/screen-mapping.md).

For all effects test perspective/orthographic, non-uniform and negative scale, camera motion, and the actual atlas/UI renderer. Existing [numerical constraints](../shaders/shader-numerics.md) cover large coordinates and degenerate normalization.

Sources: [URP source](https://github.com/Unity-Technologies/Graphics/tree/6000.7/staging/Packages/com.unity.render-pipelines.universal/ShaderLibrary), [SG Position](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Position-Node.html).
