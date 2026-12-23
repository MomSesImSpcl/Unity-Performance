# Original URP fullscreen HLSL template

Unity 6.7 / URP 17.7. This original example preserves HDR values/alpha and applies a linear-Rec.709 grayscale blend. Use it **before built-in post** with the [Volume/Render Graph bridge](renderer-volume.md); its test scope is a single final Base camera, Windows D3D12. It is not a full HDR display transform.

```shaderlab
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
```

Blit.hlsl supplies vertex/Varyings/source declarations and scale/bias behavior; do not redeclare incompatible fullscreen attributes or bind `_MainTex` instead of `_BlitTexture`. Sampling uses stereo-aware macros, but macro presence alone is not XR acceptance. Keep coordinates/dimensions float; don't saturate HDR RGB merely to compute a bounded mask.

Set cached property IDs through the pass's parameter snapshot/property block. Shader properties alone do not request textures, schedule a pass or include the shader in a Player; serialize the reference. For multiple samples use source-aware texel size, boundary policy and [filter normalization](spatial-filters.md).

Opaque Texture sampling has different contents/timing; don't replace the blit source to fix a missing input. Never sample the attachment being written without a supported fetch path. Preserve the destination alpha contract deliberately. [Existing Render Graph integration](../post-processing/custom-postfx-render-graph.md), [validation](validation.md).

Sources: core 17.7 Blit.hlsl/RenderGraphUtilsBlit; [URP Full Screen Pass](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass).
