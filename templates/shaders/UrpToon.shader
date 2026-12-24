// Toon surface for URP 17.7 with its own light loop: two tones with a sharp antialiased edge, rim, outline with constant
// pixel width. Handles main light, shadows and additional lights in Forward and Forward+, and draws in Deferred too.
// Replace: SurfaceColor and Tone, marked EFFECT. Add every new non-texture property to UnityPerMaterial too.
// Needs: a mesh with smooth normals (hard edges split the outline) and Depth Priming off (it hides the outline).
// The depth and shadow passes are URP's own: to deform or dissolve, move this look into the structure of UrpLit.shader.
Shader "Templates/UrpToon"
{
    Properties
    {
        [MainTexture] _BaseMap("Base map", 2D) = "white" {}
        [MainColor] _BaseColor("Base color", Color) = (1, 1, 1, 1)
        _ShadeColor("Shade tint, multiplies the base color", Color) = (0.45, 0.42, 0.62, 1)
        _ToneEdge("Edge between light and shade", Range(-1, 1)) = 0
        _ToneSoftness("Softness of the edge, 0 is one pixel", Range(0, 0.5)) = 0
        [HDR] _RimColor("Rim", Color) = (0.6, 0.6, 0.6, 1)
        _RimWidth("Rim width", Range(0, 1)) = 0.25
        _OutlineColor("Outline", Color) = (0.08, 0.06, 0.10, 1)
        _OutlineWidth("Outline width, pixels", Range(0, 10)) = 2
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "IgnoreProjector" = "True"
        }

        HLSLINCLUDE
        #pragma target 3.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        // One buffer for all passes, with every property that is not a texture: required by the SRP Batcher.
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _ShadeColor;
            half4 _RimColor;
            half4 _OutlineColor;
            half _ToneEdge;
            half _ToneSoftness;
            half _RimWidth;
            float _OutlineWidth;
        CBUFFER_END

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        ENDHLSL

        Pass
        {
            Name "ForwardToon"
            // ForwardOnly is also drawn, with this lighting, when the renderer is set to Deferred.
            Tags { "LightMode" = "UniversalForwardOnly" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // URP sets these. A missing line fails silently: no shadow or no additional light.
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _LIGHT_LAYERS
            #pragma multi_compile_fragment _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS   : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // ==== EFFECT 1 of 2: color of the surface before light. =====================================================
            half3 SurfaceColor(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).rgb * _BaseColor.rgb;
            }

            // ==== EFFECT 2 of 2: turns the angle to a light, -1..1, into a tone: 0 shade, 1 light. ======================
            // pixel: change of ndotl over one screen pixel. fwidth is not allowed here, because lights run in a loop.
            half Tone(float ndotl, float pixel)
            {
                float width = max(_ToneSoftness, max(pixel, 1e-4));
                return smoothstep(_ToneEdge - width, _ToneEdge + width, ndotl);
            }
            // ============================================================================================================

            half3 AdditionalLight(Light light, float3 normalWS, float3 normalDdx, float3 normalDdy)
            {
                #if defined(_LIGHT_LAYERS)
                if (!IsMatchingLightLayer(light.layerMask, GetMeshRenderingLayer()))
                    return 0;
                #endif
                float pixel = abs(dot(normalDdx, light.direction)) + abs(dot(normalDdy, light.direction));
                half tone = Tone(dot(normalWS, light.direction), pixel);
                return light.color * (light.distanceAttenuation * light.shadowAttenuation * tone);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                // URP's light loop macros read a variable with exactly this name.
                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.positionCS = input.positionCS;
                inputData.normalWS = normalize(input.normalWS);
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.shadowCoord = MainLightShadowsAvailable() ? TransformWorldToShadowCoord(input.positionWS, false) : float4(0, 0, 0, 0);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

                GIParams giParams = (GIParams)0;
                giParams.positionWS = input.positionWS;
                giParams.normalWS = inputData.normalWS;
                giParams.viewDirWS = inputData.viewDirectionWS;
                giParams.positionSS = input.positionCS.xy;
                InitializeBakedGI(giParams, inputData.bakedGI, inputData.shadowMask);
                half4 shadowMask = CalculateShadowMask(inputData);

                float3 normalDdx = ddx(inputData.normalWS);
                float3 normalDdy = ddy(inputData.normalWS);
                half3 light = inputData.bakedGI;

                // Main light: the only one with a shade color. Its shadow joins the shade tone.
                Light mainLight = GetMainLight(inputData.shadowCoord, input.positionWS, shadowMask, true, false);
                #if defined(_LIGHT_LAYERS)
                if (IsMatchingLightLayer(mainLight.layerMask, GetMeshRenderingLayer()))
                #endif
                {
                    float pixel = abs(dot(normalDdx, mainLight.direction)) + abs(dot(normalDdy, mainLight.direction));
                    half tone = Tone(dot(inputData.normalWS, mainLight.direction), pixel) * mainLight.shadowAttenuation;
                    light += mainLight.color * mainLight.distanceAttenuation * lerp(_ShadeColor.rgb, 1.0, tone);
                }

                #if defined(_ADDITIONAL_LIGHTS)
                uint pixelLightCount = GetAdditionalLightsCount();

                // Forward+ keeps further directional lights outside the cluster loop.
                #if USE_CLUSTER_LIGHT_LOOP
                [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
                {
                    CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK
                    light += AdditionalLight(GetAdditionalLight(lightIndex, input.positionWS, shadowMask, true),
                                             inputData.normalWS, normalDdx, normalDdy);
                }
                #endif

                LIGHT_LOOP_BEGIN(pixelLightCount)
                    light += AdditionalLight(GetAdditionalLight(lightIndex, input.positionWS, shadowMask, true),
                                             inputData.normalWS, normalDdx, normalDdy);
                LIGHT_LOOP_END
                #endif

                float facing = saturate(dot(inputData.normalWS, inputData.viewDirectionWS));
                half rim = saturate(0.5 + (_RimWidth - facing) / max(fwidth(facing), 1e-4)) * step(1e-4, _RimWidth);
                half3 color = (SurfaceColor(input.uv) + _RimColor.rgb * rim) * light;
                return half4(ClampExposed(GetPreExposureMultiplier() * BlendDistanceFog(color, input.positionCS)), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Outline"
            // Inverted hull: the back faces, pushed outward. URP draws SRPDefaultUnlit in addition to the forward tag, in every
            // rendering path; a pass with a tag name of your own is never drawn.
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Front

            HLSLPROGRAM
            #pragma vertex OutlineVert
            #pragma fragment OutlineFrag
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings OutlineVert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float4 position = TransformObjectToHClip(input.positionOS.xyz);
                float4 normal = mul(UNITY_MATRIX_VP, float4(TransformObjectToWorldNormal(input.normalOS), 0.0));
                // Direction in which the vertex moves on screen, in pixels, when it is pushed along its normal.
                float2 direction = (normal.xy * position.w - position.xy * normal.w) * _ScreenParams.xy;
                direction /= max(length(direction), 1e-6);
                // Clip space is 2 wide; the factor w cancels the perspective divide.
                position.xy += direction * (_OutlineWidth * 2.0 / _ScreenParams.xy) * position.w;
                output.positionCS = position;
                return output;
            }

            half4 OutlineFrag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                clip(_OutlineWidth - 1e-3);
                return half4(ClampExposed(BlendDistanceFogExposed(_OutlineColor.rgb, input.positionCS, GetPreExposureMultiplier())), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormalsOnly"
            Tags { "LightMode" = "DepthNormalsOnly" }

            HLSLPROGRAM
            #pragma vertex DepthNormalsVertex
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/UnlitDepthNormalsPass.hlsl"
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
