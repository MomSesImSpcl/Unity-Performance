// Flat characters and trees that stand upright in a 3D scene. Quad with the pivot at the feet, object scale = width, height, width.
// The shadow pass turns the card towards the light, so that light from the side does not see its edge.
Shader "Examples/UprightSprite"
{
    Properties
    {
        [MainTexture] [NoScaleOffset] _MainTex("Sheet", 2D) = "white" {}
        [MainColor] _Color("Color", Color) = (1, 1, 1, 1)
        _Grid("Columns, rows of the sheet", Vector) = (1, 1, 0, 0)
        _Cutoff("Alpha cutoff", Range(0.01, 1)) = 0.5
        _ShadowStep("Received shadow: meters towards the light", Range(0, 1)) = 0.3
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "IgnoreProjector" = "True" }
        Cull Off

        HLSLINCLUDE
        #pragma target 3.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            float4 _Grid;
            half _Cutoff;
            float _ShadowStep;
        CBUFFER_END

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);

        struct Attributes
        {
            float3 positionOS : POSITION;
            float2 uv         : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv         : TEXCOORD0;
            float3 axisWS     : TEXCOORD1;    // the point of the middle line at the height of this pixel
            float3 positionWS : TEXCOORD2;
            UNITY_VERTEX_OUTPUT_STEREO
        };

        float3 RootWS() { return GetObjectToWorldMatrix()._m03_m13_m23; }

        // Where the right side of the picture points. Camera that turns: return a global vector that C# sets once per frame.
        // Times GetOddNegativeScale(), or a card with a negative width looks the same way as the others.
        float3 CardRightWS() { return normalize(GetObjectToWorldMatrix()._m00_m10_m20); }

        // The card around its middle line, turned to any direction.
        float3 Place(float3 positionOS, float3 rightWS)
        {
            float4x4 object = GetObjectToWorldMatrix();
            return RootWS() + rightWS * (positionOS.x * length(object._m00_m10_m20)) + object._m01_m11_m21 * positionOS.y;
        }

        Varyings SharedVertex(Attributes input)
        {
            Varyings output;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            uint2 grid = max((uint2)_Grid.xy, 1);
            uint frame = unity_RendererUserValue;                      // SetShaderUserValue; 0 is the top left picture
            uint2 cell = uint2(frame % grid.x, grid.y - 1 - frame / grid.x % grid.y);
            output.uv = (input.uv + cell) / grid;
            output.positionWS = Place(input.positionOS, CardRightWS());
            output.positionCS = TransformWorldToHClip(output.positionWS);
            float3 root = RootWS();
            output.axisWS = float3(root.x, output.positionWS.y, root.z);
            return output;
        }

        half4 SpriteColor(float2 uv)
        {
            half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv) * _Color;
            clip(color.a - _Cutoff);
            return color;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForwardOnly" }

            HLSLPROGRAM
            #pragma vertex SharedVertex
            #pragma fragment ForwardFragment
            // No _MAIN_LIGHT_SHADOWS_SCREEN: that shadow belongs to the visible pixel, which lies in the shadow of its own card.
            #pragma multi_compile_fragment _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // Shadows are read a step in front of the middle line: the card that faces the light stands on that line and would hide it.
            float3 InFront(float3 axisWS, float3 toLight)
            {
                float2 level = toLight.xz / max(length(toLight.xz), 1e-3) * _ShadowStep;
                return axisWS + float3(level.x, 0, level.y);
            }

            half3 LampLight(uint index, float3 axisWS)
            {
                Light light = GetAdditionalLight(index, axisWS);
                light = GetAdditionalLight(index, InFront(axisWS, light.direction), half4(1, 1, 1, 1), true);
                return light.color * (light.distanceAttenuation * light.shadowAttenuation);
            }

            half4 ForwardFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half4 color = SpriteColor(input.uv);

                InputData inputData = (InputData)0;
                inputData.positionWS = input.axisWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

                GIParams gi = (GIParams)0;
                gi.positionWS = input.axisWS;
                gi.normalWS = float3(0, 1, 0);
                gi.viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                gi.positionSS = input.positionCS.xy;
                InitializeBakedGI(gi, inputData.bakedGI, inputData.shadowMask);
                half3 light = inputData.bakedGI;

                // No N dot L: a flat card would go dark as a whole as soon as the light stands behind it.
                float3 at = InFront(input.axisWS, GetMainLight().direction);
                Light sun = GetMainLight(TransformWorldToShadowCoord(at, false), at, half4(1, 1, 1, 1), true, false);
                light += sun.color * (sun.distanceAttenuation * sun.shadowAttenuation);

                #if defined(_ADDITIONAL_LIGHTS)
                uint count = GetAdditionalLightsCount();
                #if USE_CLUSTER_LIGHT_LOOP
                for (uint i = 0; i < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); i++) light += LampLight(i, input.axisWS);
                #endif
                LIGHT_LOOP_BEGIN(count)
                    light += LampLight(lightIndex, input.axisWS);
                LIGHT_LOOP_END
                #endif

                color.rgb = BlendDistanceFog(color.rgb * light, input.positionCS);
                return half4(ClampExposed(GetPreExposureMultiplier() * color.rgb), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowVertex
            #pragma fragment ShadowFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;    // to the light. Set by URP while it renders a shadow map
            float3 _LightPosition;

            // The right side of the card when it faces the light.
            float3 LitRightWS(float3 toLight)
            {
                float level = length(toLight.xz);
                if (level < 1e-3) return CardRightWS();                // light straight from above
                float3 right = float3(toLight.z, 0, -toLight.x) / level;
                return dot(right, CardRightWS()) < 0 ? -right : right; // otherwise the outline is mirrored
            }

            Varyings ShadowVertex(Attributes input)
            {
                Varyings output = SharedVertex(input);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - RootWS()); // from the root: every corner has to turn by the same angle
                #else
                float3 toLight = _LightDirection;
                #endif
                float3 positionWS = Place(input.positionOS, LitRightWS(toLight));
                output.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, toLight, toLight)));
                return output;
            }

            half4 ShadowFragment(Varyings input) : SV_Target
            {
                SpriteColor(input.uv);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex SharedVertex
            #pragma fragment DepthFragment

            float DepthFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                SpriteColor(input.uv);
                return input.positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormalsOnly" }

            HLSLPROGRAM
            #pragma vertex SharedVertex
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"

            half4 DepthNormalsFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                SpriteColor(input.uv);
                float3 normalWS = cross(CardRightWS(), float3(0, 1, 0));
                normalWS *= dot(normalWS, GetWorldSpaceViewDir(input.positionWS)) < 0 ? -1 : 1;
                return half4(PackNormalWSToTexture(normalWS), 0);
            }
            ENDHLSL
        }
    }
}
