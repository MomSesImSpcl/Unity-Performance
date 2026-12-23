// Original mathematical fixtures; independent of renderer-specific sprite/UI vertex contracts.
Shader "Hidden/ShaderProbe/Mechanisms"
{
 Properties { _MainTex("Atlas",2D)="white"{} _Case("Case",Float)=0 _Phase("Phase",Float)=0 }
 SubShader { Pass {
  Cull Off ZWrite Off ZTest Always
  HLSLPROGRAM
  #pragma vertex vert_img
  #pragma fragment Frag
  #pragma target 3.0
  #include "UnityCG.cginc"
  sampler2D _MainTex;
  float _Case, _Phase;
  // Constrained, unrotated left atlas rect; outside samples are transparent.
  float4 Sprite(float2 uv)
  {
   if(any(uv<0)||any(uv>=1)) return 0;
   return tex2D(_MainTex,float2(uv.x*0.5,uv.y));
  }
  float4 Frag(v2f_img input):SV_Target
  {
   float2 uv=input.uv;
   if(_Case<0.5)
   {
    float d=uv.y-0.15; clip(d);
    float3 foil=0.5+0.5*cos(6.2831853*(uv.x*2+_Phase+float3(0,0.33333,0.66667)));
    float border=1-step(0.06,min(min(uv.x,1-uv.x),min(uv.y,1-uv.y)));
    float readable=step(0.2,uv.x)*step(uv.x,0.8)*step(0.4,uv.y)*step(uv.y,0.6);
    float3 color=lerp(foil,float3(1,0.6,0.05),border);
    color=lerp(color,0.8,readable);
    color+=float3(1,0.12,0)*(1-smoothstep(0,0.06,d));
    return float4(color,1);
   }
   if(_Case<1.5)
   {
    float4 center=Sprite(uv); float nearby=0;
    nearby=max(nearby,Sprite(uv+float2(1.0/16,0)).a);
    nearby=max(nearby,Sprite(uv-float2(1.0/16,0)).a);
    nearby=max(nearby,Sprite(uv+float2(0,1.0/16)).a);
    nearby=max(nearby,Sprite(uv-float2(0,1.0/16)).a);
    float outline=max(nearby-center.a,0);
    return float4(center.rgb*center.a+outline,center.a+outline);
   }
   if(_Case<2.5)
   {
    float index=min(floor(uv.x*4),3);
    float3 palette=index<0.5?float3(0,0,0):index<1.5?float3(1,0,0):index<2.5?float3(0,1,0):float3(0,0,1);
    return float4(palette,1);
   }
   float2 p=(uv-0.5)*float2(2,1), q=abs(p)-(float2(0.9,0.35)-0.12);
   float d=length(max(q,0))+min(max(q.x,q.y),0)-0.12;
   float fill=saturate(0.5-d/max(fwidth(d),0.00001));
   float progress=1-step(0.65,uv.x);
   return float4(lerp(float3(0.1,0.1,0.1),float3(0.1,0.8,0.2),progress)*fill,fill);
  }
  ENDHLSL
 } }
}
