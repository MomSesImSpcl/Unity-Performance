// Unlit transparent particle for URP 17.7: texture times vertex color, one slider from alpha to additive blending, soft
// fade where a particle meets the scene, flipbooks with optional blending between two frames.
// Replace: the function EffectColor and its properties. Add every new non-texture property to UnityPerMaterial too.
// Needs for the soft fade: Depth Texture on in the URP Asset and Depth Texture Mode After Opaques in the Universal
// Renderer (After Transparents, the default of a new one, comes too late); else Soft distance 0. Frame blending needs
// the custom vertex streams Position, Color, UV, UV2, AnimBlend, in this order, in the Renderer module.
Shader "Templates/UrpParticle"
{
    Properties
    {
        [MainTexture] _BaseMap("Base map", 2D) = "white" {}
        [MainColor] [HDR] _BaseColor("Tint", Color) = (1, 1, 1, 1)
        _Additive("Additive, 0 smoke, 1 glow", Range(0, 1)) = 0
        _SoftDistance("Soft distance, world units, 0 is off", Range(0, 5)) = 0.5
        [Toggle(_FLIPBOOKBLENDING_ON)] _FlipbookBlending("Blend flipbook frames", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
        }

        // Color arrives multiplied by alpha. An alpha of 0 with color above 0 therefore only adds light.
        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "ParticleUnlit"
            // Drawn by the Universal Renderer in every rendering path and by the 2D Renderer.
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _ _FLIPBOOKBLENDING_ON
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _Additive;
                float _SoftDistance;
                float _FlipbookBlending;
            CBUFFER_END

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color       : COLOR;
                #if defined(_FLIPBOOKBLENDING_ON)
                float4 uv         : TEXCOORD0; // xy this frame, zw next frame
                float blend       : TEXCOORD1;
                #else
                float2 uv         : TEXCOORD0;
                #endif
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
                #if defined(_FLIPBOOKBLENDING_ON)
                float3 nextFrame  : TEXCOORD1; // xy uv, z blend
                #endif
                UNITY_VERTEX_OUTPUT_STEREO
            };

            half4 SampleFrames(Varyings input)
            {
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                #if defined(_FLIPBOOKBLENDING_ON)
                color = lerp(color, SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.nextFrame.xy), input.nextFrame.z);
                #endif
                return color;
            }

            // ==== EFFECT: replace this function. ========================================================================
            // Returns straight color (not multiplied by alpha). input.color carries Start Color and Color over Lifetime. A
            // flipbook's uv covers one frame only, so do not scroll it: the neighbouring frames would come into view.
            half4 EffectColor(Varyings input)
            {
                return SampleFrames(input) * _BaseColor * input.color;
            }
            // ============================================================================================================

            // 0 where the particle touches the scene behind it, 1 from _SoftDistance on.
            half SoftFade(float4 positionCS)
            {
                if (_SoftDistance <= 0.0)
                    return 1;
                float sceneRaw = SampleSceneDepth(GetNormalizedScreenSpaceUV(positionCS));
                float distance = IsPerspectiveProjection()
                    ? LinearEyeDepth(sceneRaw, _ZBufferParams) - positionCS.w
                    : LinearDepthToEyeDepth(sceneRaw) - LinearDepthToEyeDepth(positionCS.z);
                return saturate(distance / _SoftDistance);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color;
                output.uv = TRANSFORM_TEX(input.uv.xy, _BaseMap);
                #if defined(_FLIPBOOKBLENDING_ON)
                output.nextFrame = float3(TRANSFORM_TEX(input.uv.zw, _BaseMap), input.blend);
                #endif
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half4 color = EffectColor(input);
                color.a = saturate(color.a) * SoftFade(input.positionCS);
                color.rgb *= color.a;
                color.a *= 1 - _Additive;

                // Fog color only for the part that covers the background: added light fades to black in fog.
                float3 fogColor = unity_FogColor.rgb * GetPreExposureMultiplier() * color.a;
                color.rgb = ClampExposed(BlendDistanceFogColor((float3)color.rgb, input.positionCS, fogColor));
                return color;
            }
            ENDHLSL
        }
    }
}
