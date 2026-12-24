// Effect for one uGUI Graphic (Image, RawImage) with the complete Canvas contract: Mask, RectMask2D, CanvasGroup, tint.
// Replace: the function EffectColor and its properties. Keep everything else, or masking and fading break.
// Needs: ShaderNoise.hlsl in the same folder. _RectSize must hold the size of the rect: add UiEffectSize.cs to the object.
Shader "Templates/UguiEffect"
{
    Properties
    {
        [PerRendererData] _MainTex("Set by the Graphic", 2D) = "white" {}
        // Written by UiEffectSize.cs.
        _RectSize("Rect size in UI units", Vector) = (200, 200, 0, 0)
        [HideInInspector] _SpriteRect("Sprite rect in its texture, xy corner, zw size", Vector) = (0, 0, 1, 1)

        [Header(Effect example)]
        _FillColor("Fill", Color) = (0.20, 0.55, 0.95, 1)
        _TrackColor("Empty part", Color) = (0.08, 0.10, 0.16, 0.85)
        _BorderColor("Border", Color) = (0.90, 0.95, 1.00, 1)
        _Radius("Corner radius, UI units", Float) = 24
        _BorderWidth("Border width, UI units", Float) = 4
        _Fill("Fill amount", Range(0, 1)) = 0.7
        [HDR] _ShineColor("Shine, alpha is strength", Color) = (1, 1, 1, 0.6)
        _ShineWidth("Shine width, share of the rect", Range(0.01, 0.5)) = 0.12
        _ShineInterval("Seconds between two shines", Float) = 2.5

        [HideInInspector] _StencilComp("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask("Color Mask", Float) = 15
        [HideInInspector] [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        // The fragment multiplies color by alpha as its last step, like the built-in UI shader.
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #include "ShaderNoise.hlsl"

            sampler2D _MainTex;
            float4 _RectSize;
            float4 _SpriteRect;
            half4 _FillColor;
            half4 _TrackColor;
            half4 _BorderColor;
            half4 _ShineColor;
            float _Radius;
            float _BorderWidth;
            float _Fill;
            float _ShineWidth;
            float _ShineInterval;

            // Written by the Canvas.
            half4 _TextureSampleAdd;
            float4 _ClipRect;
            float _UIMaskSoftnessX;
            float _UIMaskSoftnessY;
            int _UIVertexColorAlwaysGammaSpace;

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 clipMask : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // ==== EFFECT: replace this function. ========================================================================
            // local: 0..1 over the rect, y up. image: color of the Graphic's sprite or texture, white without one.
            // Returns straight color (not multiplied by alpha). Do not use the vertex color here: Frag applies it once.
            half4 EffectColor(float2 local, half4 image)
            {
                float2 p = (local - 0.5) * _RectSize.xy;
                float pixel = max(max(fwidth(p.x), fwidth(p.y)), 1e-4);

                // One pixel smaller than the rect, so the antialiased edge is not cut off by the quad.
                float box = SdRoundedBox(p, 0.5 * _RectSize.xy - pixel, _Radius);
                half shape = saturate(0.5 - box / pixel);
                half border = shape * saturate(0.5 + (box + _BorderWidth) / pixel);

                // Runs one pixel past both ends, so 0 is completely empty and 1 completely full.
                float fillEdge = lerp(-pixel, _RectSize.x + pixel, saturate(_Fill));
                half filled = saturate(0.5 + (fillEdge - local.x * _RectSize.x) / pixel);
                half4 color = lerp(_TrackColor, _FillColor * image, filled);

                // A slanted streak crosses the rect during the first third of every interval.
                float slant = 0.35 * _RectSize.y / _RectSize.x;
                float travel = saturate(3.0 * frac(_Time.y / max(_ShineInterval, 0.01)));
                float streakCenter = lerp(-_ShineWidth - slant, 1.0 + _ShineWidth + slant, travel);
                half shine = saturate(1.0 - abs(local.x - (local.y - 0.5) * slant - streakCenter) / _ShineWidth);
                color.rgb += _ShineColor.rgb * (_ShineColor.a * shine * shine);

                color = lerp(color, _BorderColor, border);
                color.a *= shape;
                return color;
            }
            // ============================================================================================================

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = UnityObjectToClipPos(input.positionOS.xyz);
                output.uv = input.uv;

                // Rect clipping terms of Unity's own Canvas shaders.
                float2 pixelSize = output.positionCS.w;
                pixelSize /= abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                float4 clipRect = clamp(_ClipRect, -2e10, 2e10);
                float2 softness = float2(_UIMaskSoftnessX, _UIMaskSoftnessY);
                output.clipMask = float4(input.positionOS.xy * 2.0 - clipRect.xy - clipRect.zw,
                                         0.25 / (0.25 * softness + abs(pixelSize)));

                output.color = input.color;
                if (_UIVertexColorAlwaysGammaSpace && !IsGammaSpace())
                    output.color.rgb = UIGammaToLinear(output.color.rgb);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                // Vertex color carries the Graphic color and the CanvasGroup alpha. Alpha is snapped to 1/255 steps, because
                // the interpolator adds noise that shows up on HDR backgrounds.
                input.color.a = round(input.color.a * 255.0) / 255.0;

                float2 local = (input.uv - _SpriteRect.xy) / _SpriteRect.zw;
                half4 image = tex2D(_MainTex, input.uv) + _TextureSampleAdd;
                half4 color = EffectColor(local, image) * input.color;

                #ifdef UNITY_UI_CLIP_RECT
                float2 softness = float2(_UIMaskSoftnessX, _UIMaskSoftnessY);
                float2 halfPixelBias = 0.5 - 0.5 * softness * input.clipMask.zw;
                float2 inside = saturate((_ClipRect.zw - _ClipRect.xy - abs(input.clipMask.xy)) * input.clipMask.zw + halfPixelBias);
                float2 hardThreshold = 0.5 + 1e-3 * step(0.0, input.clipMask.xy);
                inside = lerp(inside, step(hardThreshold, inside), step(softness, 0.0));
                color.a *= inside.x * inside.y;
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                color.rgb *= color.a;
                return color;
            }
            ENDHLSL
        }
    }
}
