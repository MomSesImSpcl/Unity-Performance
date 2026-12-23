// Unlit transparent sprite for a SpriteRenderer, drawn by the 2D Renderer and by the Universal Renderer.
// Replace: the function EffectColor and its properties (example: hit flash, outline, dissolve).
// Needs: ShaderNoise.hlsl in the same folder. A sprite in an atlas or sheet needs SpriteUvRect.cs on the SpriteRenderer.
// The outline is drawn inside the sprite mesh: import with Mesh Type = Full Rect and leave transparent border texels.
Shader "Templates/UrpSprite"
{
    Properties
    {
        [MainTexture] [NoScaleOffset] _MainTex("Set by the SpriteRenderer", 2D) = "white" {}
        [MainColor] _Color("Tint", Color) = (1, 1, 1, 1)
        // Written by SpriteUvRect.cs. The default fits a sprite that fills its texture.
        [HideInInspector] _SpriteRect("Sprite rect in its texture, xy corner, zw size", Vector) = (0, 0, 1, 1)

        [Header(Effect example)]
        _FlashColor("Hit flash", Color) = (1, 1, 1, 1)
        _FlashAmount("Hit flash amount", Range(0, 1)) = 0
        _OutlineColor("Outline", Color) = (1, 0.85, 0.2, 1)
        _OutlineWidth("Outline width, texels", Range(0, 4)) = 0
        _Dissolve("Dissolve, 0 whole, 1 gone", Range(0, 1)) = 0
        _DissolveScale("Dissolve noise cells across the sprite", Float) = 8
        _DissolveEdge("Dissolve edge width", Range(0.001, 0.3)) = 0.08
        [HDR] _DissolveEdgeColor("Dissolve edge", Color) = (4, 1.2, 0.2, 1)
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
            "CanUseSpriteAtlas" = "True"
        }

        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        // No LightMode tag on purpose: both renderers draw untagged passes. Add a second tagged pass and it is drawn twice.
        Pass
        {
            Name "SpriteUnlit"

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "ShaderNoise.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _SpriteRect;
                half4 _Color;
                half4 _FlashColor;
                half4 _OutlineColor;
                half4 _DissolveEdgeColor;
                half _FlashAmount;
                float _OutlineWidth;
                float _Dissolve;
                float _DissolveScale;
                float _DissolveEdge;
            CBUFFER_END

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float3 positionOS : POSITION;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // The sprite with its color multiplied by alpha, and nothing outside its own rect: the neighbours in an atlas
            // stay invisible when an effect samples at an offset.
            half4 SampleSprite(float2 uv)
            {
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                float2 inside = step(_SpriteRect.xy, uv) * step(uv, _SpriteRect.xy + _SpriteRect.zw);
                color.a *= inside.x * inside.y;
                color.rgb *= color.a;
                return color;
            }

            // Largest alpha on a circle of 8 samples.
            half NeighbourAlpha(float2 uv, float2 radius)
            {
                half alpha = 0;
                [unroll]
                for (int i = 0; i < 8; i++)
                {
                    float angle = i * (TWO_PI / 8.0);
                    alpha = max(alpha, SampleSprite(uv + radius * float2(cos(angle), sin(angle))).a);
                }
                return alpha;
            }

            // ==== EFFECT: replace this function. ========================================================================
            // uv: position in the texture, only for sampling. local: 0..1 over the sprite, the same for every sprite in an
            // atlas. tint: color of the SpriteRenderer. Returns color multiplied by alpha; Frag applies the tint's alpha.
            half4 EffectColor(float2 uv, float2 local, half3 tint)
            {
                half4 color = SampleSprite(uv);
                color.rgb *= tint;
                color.rgb = lerp(color.rgb, _FlashColor.rgb * color.a, _FlashAmount);

                // Read from the texture, because a sprite's _MainTex_TexelSize is not reliable per renderer.
                float2 textureSize;
                _MainTex.GetDimensions(textureSize.x, textureSize.y);
                half outline = NeighbourAlpha(uv, _OutlineWidth / textureSize) * _OutlineColor.a * saturate(_OutlineWidth);
                color += half4(_OutlineColor.rgb, 1) * (outline * (1 - color.a));

                // At 0 nothing is cut and no edge glows; at 1 everything is gone.
                float noise = saturate(Fbm(local * _DissolveScale, 3, 0.5) * 1.8 - 0.4);
                float pixel = max(fwidth(noise), 1e-4);
                float rest = noise - lerp(-_DissolveEdge - pixel, 1.0, _Dissolve);
                color.rgb = lerp(color.rgb, _DissolveEdgeColor.rgb * color.a, 1.0 - saturate(rest / _DissolveEdge));
                return color * saturate(rest / pixel);
            }
            // ============================================================================================================

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                // Flip X/Y and the color of the SpriteRenderer arrive per renderer, not in the mesh.
                output.positionCS = TransformObjectToHClip(UnityFlipSprite(input.positionOS, unity_SpriteProps.xy));
                output.color = input.color * _Color * unity_SpriteColor;
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 local = (input.uv - _SpriteRect.xy) / _SpriteRect.zw;
                return EffectColor(input.uv, local, input.color.rgb) * input.color.a;
            }
            ENDHLSL
        }
    }
}
