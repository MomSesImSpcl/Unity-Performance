// Used by CachedLampShadows.cs. Pass 0 clears one tile of a shadow atlas, pass 1 copies it from the atlas with the static casters.
Shader "Hidden/CachedLampShadows"
{
    SubShader
    {
        ZTest Always ZWrite On Cull Off ColorMask 0

        HLSLINCLUDE
        #pragma target 3.5
        #pragma vertex Vert
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"

        Texture2D<float> _CachedLampShadowsStatic;

        // One triangle that covers the viewport, which is the tile.
        float4 Vert(uint id : SV_VertexID) : SV_POSITION { return float4(id == 1 ? 3 : -1, id == 2 ? 3 : -1, 0.5, 1); }
        ENDHLSL

        Pass
        {
            Name "Clear"
            HLSLPROGRAM
            #pragma fragment Frag
            float Frag() : SV_Depth { return UNITY_RAW_FAR_CLIP_VALUE; }
            ENDHLSL
        }

        Pass
        {
            Name "Restore"
            HLSLPROGRAM
            #pragma fragment Frag
            // Both atlases have the same layout, so the pixel position is the texel.
            float Frag(float4 position : SV_POSITION) : SV_Depth { return _CachedLampShadowsStatic.Load(int3(position.xy, 0)); }
            ENDHLSL
        }
    }
}
