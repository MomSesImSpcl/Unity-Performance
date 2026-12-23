Shader "Validation/Particle"
{
    Properties
    {
        _MainTex("Mask", 2D) = "white" {}
        _NoiseTex("Erosion noise", 2D) = "white" {}
        _Color("Tint", Color) = (1,1,1,1)
        _Erosion("Erosion", Range(0,1.2)) = 0
        _Rim("Rim", Range(0,1)) = 0
        _Scroll("Flow", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" PIPELINE_TAG }
        Pass
        {
            Tags { "LightMode"="LIGHT_MODE" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            SHADER_INCLUDES
            sampler2D _MainTex, _NoiseTex;
            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float _Erosion, _Rim, _Scroll;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; float2 uv:TEXCOORD0; float4 color:COLOR; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; float3 positionWS:TEXCOORD1; float3 normalWS:TEXCOORD2; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TRANSFORM_POSITION;
                output.positionWS = TRANSFORM_WORLD;
                output.normalWS = TRANSFORM_NORMAL;
                output.uv = input.uv; output.color = input.color * _Color;
                return output;
            }
            float4 Frag(Varyings input):SV_Target
            {
                float2 uv = input.uv + float2(0, -_Time.y * _Scroll);
                float alpha = tex2D(_MainTex, uv).a * input.color.a;
                if (_Erosion > 0) { float density = tex2D(_NoiseTex, input.uv).a; alpha *= smoothstep(_Erosion - 0.05, _Erosion + 0.05, density); }
                if (_Rim > 0) { float3 view = normalize(_WorldSpaceCameraPos.xyz - input.positionWS); float rim = pow(saturate(1 - abs(dot(normalize(input.normalWS), view))), 2); alpha *= lerp(1, rim, _Rim); }
                return float4(input.color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
