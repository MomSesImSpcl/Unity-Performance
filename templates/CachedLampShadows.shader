// Used by CachedLampShadows.cs. Clears one tile of a shadow atlas: a triangle at the far plane that covers the viewport.
Shader "Hidden/CachedLampShadows"
{
    SubShader
    {
        Pass
        {
            ZTest Always ZWrite On Cull Off ColorMask 0

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"

            float4 Vert(uint id : SV_VertexID) : SV_POSITION { return float4(id == 1 ? 3 : -1, id == 2 ? 3 : -1, UNITY_RAW_FAR_CLIP_VALUE, 1); }
            void Frag() { }
            ENDHLSL
        }
    }
}
