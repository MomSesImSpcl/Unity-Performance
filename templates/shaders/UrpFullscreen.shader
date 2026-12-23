// Full-screen effect for the Full Screen Pass Renderer Feature of URP 17.7 (example: lens distortion and vignette).
// Replace: the function EffectColor and its properties.
// Needs: a material of this shader in the feature, Fetch Color Buffer on, and as Injection Point Before Rendering Post
// Processing for effects on scene light (HDR) or After Rendering Post Processing for effects on the final image.
// Preview and reflection cameras do not run the feature, so check the result in the Game view.
Shader "Templates/UrpFullscreen"
{
    Properties
    {
        [Header(Effect example)]
        _VignetteColor("Vignette, alpha is strength", Color) = (0, 0, 0, 0.6)
        _VignetteRadius("Clear radius, 1 reaches the corners", Range(0, 1)) = 0.55
        _VignetteSoftness("Vignette softness", Range(0.01, 1)) = 0.45
        _Distortion("Distortion, below 0 pinch, above 0 bulge", Range(-0.3, 0.3)) = 0.05
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            Name "Fullscreen"

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            // Declares Vert, Varyings with texcoord, _BlitTexture and _BlitTexture_TexelSize.
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _VignetteColor;
                float _VignetteRadius;
                float _VignetteSoftness;
                float _Distortion;
            CBUFFER_END

            // The camera image, filtered. Clamped to the centers of the border texels: an offset outside repeats the border.
            half4 SampleSource(float2 uv)
            {
                float2 halfTexel = 0.5 * _BlitTexture_TexelSize.xy;
                return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, clamp(uv, halfTexel, 1.0 - halfTexel), 0);
            }

            // ==== EFFECT: replace this function. uv: 0..1 over the screen. ==============================================
            half4 EffectColor(float2 uv)
            {
                // centered: -1..1. radius: 0 in the middle, 1 in the corners, for every aspect ratio.
                float2 centered = uv * 2.0 - 1.0;
                float radius = length(centered) * 0.70710678;

                // Scaled so that the sample position stays on the screen: corners stay put when it bulges, and the middle
                // of each side stays put when it pinches.
                float scale = (1.0 + _Distortion * 2.0 * radius * radius) / (1.0 + _Distortion * (_Distortion > 0.0 ? 2.0 : 1.0));
                half4 color = SampleSource(0.5 + 0.5 * centered * scale);

                half vignette = smoothstep(_VignetteRadius, _VignetteRadius + _VignetteSoftness, radius);
                color.rgb = lerp(color.rgb, _VignetteColor.rgb, vignette * _VignetteColor.a);
                return color;
            }
            // ============================================================================================================

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return EffectColor(input.texcoord);
            }
            ENDHLSL
        }
    }
}
