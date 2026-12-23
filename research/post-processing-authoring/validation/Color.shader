// Original opaque source fixture; the camera's post pipeline performs the tested effects.
Shader "PostProbe/Color"
{
 SubShader { Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass { Tags { "LightMode"="SRPDefaultUnlit" }
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma target 3.0
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct A { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
   struct V { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; };
   V Vert(A i) { V o; o.positionCS=TransformObjectToHClip(i.positionOS.xyz); o.uv=i.uv; return o; }
   float4 Frag(V i):SV_Target { return float4(0.2+0.2*i.uv.x,0.3+0.2*i.uv.y,0.15,1); }
   ENDHLSL
  }
 }
}
