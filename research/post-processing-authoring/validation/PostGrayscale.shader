// Original pre-post scene-linear example, not a complete display transform.
Shader "Hidden/PostAuthoring/Grayscale"
{
 Properties { _Blend("Blend",Range(0,1))=0 }
 SubShader { Tags { "RenderPipeline"="UniversalPipeline" }
  Pass {
   ZWrite Off ZTest Always Cull Off
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma target 3.0
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float _Blend;
   CBUFFER_END
   float4 Frag(Varyings input):SV_Target
   {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    float4 color=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,input.texcoord);
    float luminance=dot(color.rgb,float3(0.2126,0.7152,0.0722));
    return float4(lerp(color.rgb,luminance.xxx,saturate(_Blend)),color.a);
   }
   ENDHLSL
  }
 }
}
