# Build a handwritten URP shader

Unity 6.7 / URP 17.7. Start from a file in [templates](templates.md) and replace its effect function; type a shader from nothing only when none fits. Porting from Built-in: [URP HLSL porting](../authoring/shaders-urp-hlsl.md).

**Names to use** (includes from `Packages/com.unity.render-pipelines.universal/ShaderLibrary/`)

| Need | Name |
| --- | --- |
| Base include, always | `Core.hlsl` |
| Position | `TransformObjectToWorld`, `TransformObjectToHClip`, `TransformWorldToHClip` |
| Normal, tangent | `TransformObjectToWorldNormal`, `TransformObjectToWorldDir`, `GetOddNegativeScale()` for mirrored objects |
| View direction, surface to camera | `GetWorldSpaceNormalizeViewDir(positionWS)` |
| Screen UV 0 to 1 | `GetNormalizedScreenSpaceUV(input.positionCS)` in the fragment |
| Texture | `TEXTURE2D(_Map); SAMPLER(sampler_Map);` then `SAMPLE_TEXTURE2D(_Map, sampler_Map, uv)`; in the vertex stage `SAMPLE_TEXTURE2D_LOD` |
| Normal map | `UnpackNormalScale(sample, _BumpScale)` |
| Scene depth, color | `DeclareDepthTexture.hlsl`: `SampleSceneDepth(uv)`; `DeclareOpaqueTexture.hlsl`: `SampleSceneColor(uv)` |
| Light, shadow, PBR | `Lighting.hlsl` |
| Time in seconds | `_Time.y` |

**Order of work**: constant color → position and UV → pattern as gray → color → light → other passes. Render after each step ([render, look, fix](validation.md)); a wrong UV is visible as a gradient long before it is visible in the finished effect.

**Every new property** goes in three places with the same name: `Properties`, `UnityPerMaterial` (not for textures) and the code. Missing in the buffer: the shader leaves the SRP Batcher. Missing in `Properties`: the material cannot save it.

**Standard PBR light on your own surface values**, as in `UrpLit.shader`:

```hlsl
SurfaceData surface = (SurfaceData)0;      // set every field you use, the rest stays 0
surface.albedo = albedo;  surface.metallic = metallic;  surface.smoothness = smoothness;
surface.occlusion = 1;    surface.alpha = 1;            surface.emission = emission;

InputData inputData = (InputData)0;
inputData.positionWS = positionWS;
inputData.positionCS = input.positionCS;
inputData.normalWS = normalize(normalWS);
inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(positionWS);
inputData.shadowCoord = TransformWorldToShadowCoord(positionWS, false);
inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
inputData.bakedGI = SampleSH(inputData.normalWS); // light probes only; the template also reads probe volumes
inputData.shadowMask = half4(1, 1, 1, 1);
float3 color = UniversalFragmentPBR(inputData, surface, false, true, false, false, true, false, true).rgb;
```

The last seven arguments: specular setup, highlights, premultiplied alpha, clear coat, receive shadows, transparent surface, environment reflections. `occlusion` left at 0 gives a surface without ambient light. The pass needs the [light and shadow keywords](custom-lighting.md); the vertex function must pass normal and position in world space.

**Transparent**: `"Queue"="Transparent"`, `Blend`, `ZWrite Off` and the alpha math together, no depth or shadow pass: [transparency](../shader-techniques/transparency.md). **Holes**: `clip(alpha - _Cutoff)` in every pass and queue AlphaTest. Which passes and why: [complete URP shader](unlit-template.md).

Sources: URP `ShaderLibrary/ShaderVariablesFunctions.hlsl`, `Lighting.hlsl`, `SurfaceData.hlsl`, `Input.hlsl`.
