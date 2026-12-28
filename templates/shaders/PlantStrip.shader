// Plants in a side view: every vertex knows the root of its plant, so a whole strip bends in one draw call.
// Drawn by the Universal Renderer and by the 2D Renderer, without light.
Shader "Examples/PlantStrip"
{
    Properties
    {
        [MainTexture] [NoScaleOffset] _MainTex("Atlas", 2D) = "white" {}
        [MainColor] _Color("Color", Color) = (1, 1, 1, 1)
        _Wind("Wind, radians at the tip", Range(0, 0.6)) = 0.12
        _Push("Bend under a character, radians at the tip", Range(0, 1.5)) = 0.9
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Wind;
                float _Push;
            CBUFFER_END

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D_FLOAT(_PlantField);           // global, 256 x 1: bend, height of the ground

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float4 plant      : TEXCOORD1;      // root x, root y, height, phase
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float CellBend(int cell, float groundY)
            {
                float2 value = LOAD_TEXTURE2D(_PlantField, int2(cell & 255, 0)).xy;
                return value.x * saturate(2 - abs(value.y - groundY)); // somebody on the floor above bends nothing here
            }

            // At the root of the plant, not at the vertex: all its vertices need the same angle.
            float TouchBend(float2 rootWS)
            {
                float x = rootWS.x / 0.125 - 0.5;
                int cell = (int)floor(x);
                return lerp(CellBend(cell, rootWS.y), CellBend(cell + 1, rootWS.y), x - cell);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                float2 root = input.plant.xy;
                float2 rootWS = TransformObjectToWorld(float3(root, 0)).xy;
                // Wind from the place inside the strip: a parallax layer that moves with the camera keeps its phase.
                float gust = 0.5 + 0.5 * sin(root.x * 0.4 - _Time.y * 1.3);
                float sway = sin(_Time.y * (2.2 + input.plant.w) + root.x * 0.8 + input.plant.w * 6.28);
                float tip = _Wind * (gust + 0.4 * sway) + _Push * TouchBend(rootWS);

                // Bend to a circle, the plant keeps its length. h = height above the root, a = angle reached there.
                float2 p = input.positionOS.xy - root;
                float a = tip * max(p.y, 0) / input.plant.z, s, c;
                sincos(a, s, c);
                float2 middle = abs(a) < 1e-3 ? float2(a * 0.5, 1) : float2(1 - c, s) / a;
                p = p.y * middle + p.x * float2(c, -s);

                output.positionCS = TransformObjectToHClip(float3(root + p, input.positionOS.z));
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * _Color;
                return half4(color.rgb * color.a, color.a);
            }
            ENDHLSL
        }
    }
}
