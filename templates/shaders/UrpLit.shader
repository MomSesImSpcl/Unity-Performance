// Lit (PBR) opaque surface for URP 17.7 that may change its shape: deform, sway, dissolve, cut out.
// Replace: EffectVertex and EffectClip (every pass calls them, so shadows and depth follow the shape) and the lines
// marked EFFECT in ForwardFragment.
// Needs: ShaderNoise.hlsl in the same folder. Property names match URP Lit, so its textures survive a shader switch.
// Both sides visible (leaf, cloth, inside of a dissolved shell): "Cull Off" below the SubShader Tags. Back faces need a
// turned normal: fragment input "FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC", normal *= IS_FRONT_VFACE(face, 1, -1).
// Water, glass (paints the bent background itself): Queue Transparent, isSurfaceTypeTransparent true, Cast Shadows Off.
// Real alpha, in addition: in ForwardLit "Blend One OneMinusSrcAlpha" and "ZWrite Off", useAlphaPremultiply true, set
// surface.alpha and return it in place of the 1.
Shader "Templates/UrpLit"
{
    Properties
    {
        [MainTexture] _BaseMap("Base map, alpha is cutout", 2D) = "white" {}
        [MainColor] _BaseColor("Base color", Color) = (1, 1, 1, 1)
        _Cutoff("Alpha cutoff, 0 is off", Range(0, 1)) = 0
        [Normal] _BumpMap("Normal map", 2D) = "bump" {}
        _BumpScale("Normal scale", Float) = 1
        _MetallicGlossMap("R metallic, A smoothness", 2D) = "white" {}
        _Metallic("Metallic", Range(0, 1)) = 0
        _Smoothness("Smoothness", Range(0, 1)) = 0.5
        _EmissionMap("Emission map", 2D) = "white" {}
        [HDR] _EmissionColor("Emission", Color) = (0, 0, 0, 1)

        [Header(Effect example)]
        _WaveHeight("Wave height, object units", Range(0, 0.2)) = 0
        _WaveCount("Waves per object unit", Float) = 2
        _WaveSpeed("Waves per second", Float) = 0.5
        _Dissolve("Dissolve, 0 whole, 1 gone", Range(0, 1)) = 0
        _DissolveScale("Dissolve noise cells per object unit", Float) = 6
        _DissolveEdge("Dissolve edge width", Range(0.001, 0.3)) = 0.06
        [HDR] _DissolveEdgeColor("Dissolve edge", Color) = (4, 1.2, 0.2, 1)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "UniversalMaterialType" = "Lit"
            "IgnoreProjector" = "True"
        }

        HLSLINCLUDE
        #pragma target 3.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "ShaderNoise.hlsl"

        // One buffer for all passes, with every property that is not a texture: required by the SRP Batcher.
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _EmissionColor;
            half4 _DissolveEdgeColor;
            half _Cutoff;
            half _BumpScale;
            half _Metallic;
            half _Smoothness;
            float _WaveHeight;
            float _WaveCount;
            float _WaveSpeed;
            float _Dissolve;
            float _DissolveScale;
            float _DissolveEdge;
        CBUFFER_END

        TEXTURE2D(_BaseMap);          SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap);          SAMPLER(sampler_BumpMap);
        TEXTURE2D(_MetallicGlossMap); SAMPLER(sampler_MetallicGlossMap);
        TEXTURE2D(_EmissionMap);      SAMPLER(sampler_EmissionMap);

        // ==== EFFECT 1 of 2: moves a vertex in object space and turns its normal with the new slope. ====================
        void EffectVertex(inout float3 positionOS, inout float3 normalOS)
        {
            float phase = TWO_PI * (positionOS.y * _WaveCount - _Time.y * _WaveSpeed);
            // Gradient of the height field; without it a moved surface keeps its old shading.
            float3 slope = float3(0.0, TWO_PI * _WaveCount * _WaveHeight * cos(phase), 0.0);
            positionOS += normalOS * (_WaveHeight * sin(phase));
            normalOS = normalize(normalOS - (slope - normalOS * dot(slope, normalOS)));
        }

        // ==== EFFECT 2 of 2: cuts holes with clip() and returns the glow of the cut edge, 0..1. =========================
        // positionOS is the position before EffectVertex, so the pattern sticks to the surface.
        half EffectClip(float3 positionOS, float2 uv, half alpha)
        {
            clip(alpha - _Cutoff);
            // Stretched, because fractal noise rarely comes near 0 or 1.
            float noise = saturate(Fbm(positionOS * _DissolveScale, 3, 0.5) * 1.6 - 0.3);
            // At 0 nothing is cut and no edge glows; at 1 everything is gone.
            float rest = noise - lerp(-_DissolveEdge, 1.001, _Dissolve);
            clip(rest);
            return 1.0 - saturate(rest / _DissolveEdge);
        }
        // ================================================================================================================

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS   : NORMAL;
            float4 tangentOS  : TANGENT;
            float2 uv         : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv         : TEXCOORD0;
            float3 positionOS : TEXCOORD1;
            float3 positionWS : TEXCOORD2;
            float3 normalWS   : TEXCOORD3;
            float4 tangentWS  : TEXCOORD4;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };

        // Used by every pass: identical positions are required for depth priming and correct shadows.
        Varyings SharedVertex(Attributes input)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

            float3 positionOS = input.positionOS.xyz;
            float3 normalOS = input.normalOS;
            EffectVertex(positionOS, normalOS);

            output.positionOS = input.positionOS.xyz;
            output.positionWS = TransformObjectToWorld(positionOS);
            output.positionCS = TransformWorldToHClip(output.positionWS);
            output.normalWS = TransformObjectToWorldNormal(normalOS);
            output.tangentWS = float4(TransformObjectToWorldDir(input.tangentOS.xyz), input.tangentOS.w * GetOddNegativeScale());
            output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
            return output;
        }

        half4 SampleBase(float2 uv)
        {
            return SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv) * _BaseColor;
        }

        float3 SurfaceNormalWS(Varyings input)
        {
            half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv), _BumpScale);
            float3 bitangentWS = cross(input.normalWS, input.tangentWS.xyz) * input.tangentWS.w;
            return normalize(mul(normalTS, float3x3(input.tangentWS.xyz, bitangentWS, input.normalWS)));
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            // ForwardOnly is also drawn, with this lighting, when the renderer is set to Deferred.
            Tags { "LightMode" = "UniversalForwardOnly" }

            HLSLPROGRAM
            #pragma vertex SharedVertex
            #pragma fragment ForwardFragment

            // URP sets these. A missing line fails silently: no shadow, no additional light, no reflection.
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _LIGHT_LAYERS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SCREEN_SPACE_IRRADIANCE
            #pragma multi_compile_fragment _ _SCREEN_SPACE_REFLECTION
            #pragma multi_compile_fragment _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            half4 ForwardFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 base = SampleBase(input.uv);
                half edge = EffectClip(input.positionOS, input.uv, base.a);
                half4 mask = SAMPLE_TEXTURE2D(_MetallicGlossMap, sampler_MetallicGlossMap, input.uv);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = base.rgb;
                surface.metallic = mask.r * _Metallic;
                surface.smoothness = mask.a * _Smoothness;
                surface.normalTS = half3(0, 0, 1);
                surface.occlusion = 1;
                surface.alpha = 1;
                surface.emission = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, input.uv).rgb * _EmissionColor.rgb;

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.positionCS = input.positionCS;
                inputData.normalWS = SurfaceNormalWS(input);
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.shadowCoord = MainLightShadowsAvailable() ? TransformWorldToShadowCoord(input.positionWS, false) : float4(0, 0, 0, 0);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                inputData.preExposureMultiplier = GetPreExposureMultiplier();

                // EFFECT: change the surface values here. Ready to use: input.uv, input.positionWS, inputData.normalWS and
                // inputData.viewDirectionWS (unit length, to the camera). Own normal: write it to inputData.normalWS.
                surface.emission += _DissolveEdgeColor.rgb * edge;

                // Ambient light from light probes, probe volumes or screen space GI.
                GIParams giParams = (GIParams)0;
                giParams.positionWS = input.positionWS;
                giParams.normalWS = inputData.normalWS;
                giParams.viewDirWS = inputData.viewDirectionWS;
                giParams.positionSS = input.positionCS.xy;
                InitializeBakedGI(giParams, inputData.bakedGI, inputData.shadowMask);

                URP_LIGHT_ACCUM4 color = UniversalFragmentPBR(inputData, surface,
                    /* isSpecularSetup */ false, /* useSpecularHighlights */ true, /* useAlphaPremultiply */ false,
                    /* useClearCoat */ false, /* receiveShadows */ true, /* isSurfaceTypeTransparent */ false,
                    /* useEnvironmentReflections */ true);
                color.rgb = ClampExposed(inputData.preExposureMultiplier * BlendDistanceFog(color.rgb, input.positionCS));
                return half4(color.rgb, 1);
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
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            // Set by URP while it renders a shadow map.
            float3 _LightDirection;
            float3 _LightPosition;

            Varyings ShadowVertex(Attributes input)
            {
                Varyings output = SharedVertex(input);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 lightDirectionWS = normalize(_LightPosition - output.positionWS);
                #else
                float3 lightDirectionWS = _LightDirection;
                #endif
                float3 biasedWS = ApplyShadowBias(output.positionWS, output.normalWS, lightDirectionWS);
                output.positionCS = ApplyShadowClamping(TransformWorldToHClip(biasedWS));
                return output;
            }

            half4 ShadowFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                EffectClip(input.positionOS, input.uv, SampleBase(input.uv).a);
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
            #pragma multi_compile_instancing

            float DepthFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                EffectClip(input.positionOS, input.uv, SampleBase(input.uv).a);
                return input.positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            // DepthNormalsOnly belongs to UniversalForwardOnly: also drawn in Deferred.
            Tags { "LightMode" = "DepthNormalsOnly" }

            HLSLPROGRAM
            #pragma vertex SharedVertex
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"

            half4 DepthNormalsFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                EffectClip(input.positionOS, input.uv, SampleBase(input.uv).a);
                return half4(PackNormalWSToTexture(SurfaceNormalWS(input)), 0);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
