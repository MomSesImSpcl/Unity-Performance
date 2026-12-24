// Unlit surface for URP 17.7: texture times color, distance fog, GPU instancing, casts shadows. Opaque or transparent.
// Replace: the function EffectColor and its properties. Add every new non-texture property to UnityPerMaterial too.
// The three companion passes are URP's own and know only the original mesh: as soon as the effect moves vertices or uses
// clip(), start from UrpLit.shader instead, whose passes share one vertex and one clip function.
// Transparent (glow, shield, hologram, portal): in the material Surface Transparent, Write depth off, Render Queue 3000;
// on the Renderer Cast Shadows Off.
Shader "Templates/UrpUnlit"
{
    Properties
    {
        [MainTexture] _BaseMap("Base map", 2D) = "white" {}
        [MainColor] [HDR] _BaseColor("Base color", Color) = (1, 1, 1, 1)
        [Enum(Opaque, 0, Transparent, 10)] _DstBlend("Surface", Float) = 0
        [Toggle] _ZWrite("Write depth", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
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
        #pragma target 3.0
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        // One buffer for all passes, with every property that is not a texture: required by the SRP Batcher.
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
        CBUFFER_END

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        ENDHLSL

        Pass
        {
            Name "Forward"
            // Drawn by the Universal Renderer in every rendering path and by the 2D Renderer.
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend One [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"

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
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // ==== EFFECT: replace this function. ========================================================================
            // N (surface) and V (to the camera) have length 1 and are in world space, like positionWS. Alpha counts only for a
            // transparent surface: rgb is the light that is added, alpha how much of the background it hides. So 0 is a pure
            // glow, and a texture with ordinary transparency needs rgb * alpha.
            half4 EffectColor(float2 uv, float3 positionWS, float3 N, float3 V)
            {
                return half4(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).rgb * _BaseColor.rgb, 1);
            }
            // ============================================================================================================

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half4 color = EffectColor(input.uv, input.positionWS, normalize(input.normalWS), V);
                // Fog color only for the part that hides the background: added light fades to black in fog.
                float3 fogColor = unity_FogColor.rgb * GetPreExposureMultiplier() * color.a;
                color.rgb = ClampExposed(BlendDistanceFogColor((float3)color.rgb, input.positionCS, fogColor));
                return color;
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

        // Without this pass the object is invisible when Depth Priming is on.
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

        // Without this pass the object is missing in the depth and normals textures when SSAO is on.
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

        // Without this pass a moving object smears with TAA or motion blur.
        UsePass "Hidden/Universal Render Pipeline/ObjectMotionVectorFallback/MOTIONVECTORS"
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
