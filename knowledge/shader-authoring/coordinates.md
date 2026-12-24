# Which coordinates for a pattern, and how to convert

Unity 6.7 / URP 17.7. Open when a pattern swims, stretches or sits on the wrong side, or when a direction is mixed up.

| The pattern should | Use | HLSL | Graph |
| --- | --- | --- | --- |
| follow the texture layout | UV | `input.uv` | UV |
| stick to the object, no UVs needed | object position | `positionOS` passed to the fragment | Position, Space Object |
| continue over neighboring objects | world position | `TransformObjectToWorld(positionOS)` | Position, Space Absolute World |
| stay fixed on the screen | screen UV | `GetNormalizedScreenSpaceUV(positionCS)` | Screen Position, Default |
| move when the object is tilted (foil, parallax) | view direction in tangent space | below | View Direction, Space Tangent |
| react to distance | eye depth | `positionCS.w` (perspective) | Screen Position Raw, W |

**Keep it undistorted**
- Object position grows with the mesh, not with Transform scale. For a constant density multiply by the scale: `positionOS * float3(length(UNITY_MATRIX_M._m00_m10_m20), length(UNITY_MATRIX_M._m01_m11_m21), length(UNITY_MATRIX_M._m02_m12_m22))`; in a graph the Object node, Scale.
- UV on a stretched quad: multiply x by width / height, then circles stay round.
- Screen UV: multiply x by `_ScreenParams.x / _ScreenParams.y`.
- Static batching merges meshes: object position and pivot are then those of the combined mesh. Turn batching off for the object, or use world position.

**Directions**: name every vector by its space (`normalWS`, `viewWS`, `viewTS`) and combine only equal endings.

```hlsl
float3 normalWS = normalize(input.normalWS);            // TransformObjectToWorldNormal in the vertex function
float3 viewWS = GetWorldSpaceNormalizeViewDir(input.positionWS); // surface to camera
float3 bitangentWS = cross(normalWS, input.tangentWS.xyz) * input.tangentWS.w;
float3 viewTS = float3(dot(viewWS, input.tangentWS.xyz), dot(viewWS, bitangentWS), dot(viewWS, normalWS));
```

- Normals use `TransformObjectToWorldNormal`, not the position matrix: with uneven scale the highlight tilts otherwise. Set `tangentWS.w` with `input.tangentOS.w * GetOddNegativeScale()`, else mirrored objects show dents instead of bumps.
- Normalize again in the fragment function.
- The graph node **Main Light Direction** points from the light to the surface: Negate it before the Dot Product. HLSL `GetMainLight().direction` already points to the light.
- A card facing the camera has `viewTS.xy` near 0. `viewTS.xy / viewTS.z` is the slope that [card foil](../shader-recipes/card-foil.md) and [parallax](../shader-techniques/parallax.md) use; limit it to about 1.

**Clip position**: in the fragment function `SV_POSITION.xy` is already the pixel, `.w` the eye depth. Do not divide by w again. Depth textures are not linear: [depth](../shader-techniques/depth.md), [screen UV](../shader-techniques/screen-mapping.md).

**HDRP**: world position is relative to the camera. Use `GetAbsolutePositionWS` or Absolute World, else patterns slide with the camera.

**Large worlds**: some kilometers from the origin small patterns begin to jitter. Take `frac` of the coordinate before multiplying, or use object position. [Numerics](../shaders/shader-numerics.md).

**Check**: return the coordinate as color, `half4(frac(p), 1)`. Smooth ramps that stick to the object are right; a jump at an edge is a seam.

Sources: URP `SpaceTransforms.hlsl`, `ShaderVariablesFunctions.hlsl`; Shader Graph `Position-Node`, `Object-Node`, `MainLightDirectionNode.cs`.
