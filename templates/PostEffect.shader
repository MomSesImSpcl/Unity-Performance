// Full-screen effect for PostEffectFeature.cs, URP 17.7. Copy the file, rename the shader and replace Effect().
// Every recipe in knowledge/post-processing-recipes with an HLSL block is written for this place.
Shader "Hidden/PostEffect"
{
    Properties { _Strength("Strength", Range(0, 1)) = 1 }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Post Effect"
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Random.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _Strength; // from the Volume, 0 to 1
            float4 _Event;   // Shader.SetGlobalVector: xy = viewport position or xyz = world position, w = seconds since the event

            // The picture, filtered and clamped at the border. Linear colors.
            float3 Source(float2 uv) { return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, saturate(uv), 0).rgb; }

            // Position from the center of the screen in screen heights: circles stay round.
            float2 Centered(float2 uv) { return (uv - 0.5) * float2(_ScreenSize.x / _ScreenSize.y, 1); }

            // Random value per whole cell, 0 to 1.
            float Hash(float2 cell) { return GenerateHashedRandomFloat(uint2(int2(floor(cell)) + 32768)); }

            // Smooth noise, one bump per unit, 0 to 1.
            float Noise(float2 p)
            {
                float2 i = floor(p), f = p - i;
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
            }

            // World position of the visible surface; needs Inputs = Depth on the feature. Returns false for the sky.
            bool WorldPosition(float2 uv, out float3 position)
            {
                float raw = SampleSceneDepth(uv);
                #if UNITY_REVERSED_Z
                bool hit = raw > 0;
                float depth = raw;
                #else
                bool hit = raw < 1;
                float depth = lerp(UNITY_NEAR_CLIP_VALUE, 1, raw);
                #endif
                position = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
                return hit;
            }

            // EFFECT START: replace this block. At _Strength 0 it must return the source.
            float3 Effect(float2 uv)
            {
                float3 color = Source(uv);
                return lerp(color, Luminance(color).xxx, _Strength);
            }
            // EFFECT END

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                return float4(Effect(uv), SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0).a);
            }
            ENDHLSL
        }
    }
}
