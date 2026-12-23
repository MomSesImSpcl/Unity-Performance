// Original isolated image math fixture; not a camera/XR integration template.
Shader "Hidden/PostProbe/Math"
{
 Properties { _MainTex("Source",2D)="white"{} _History("History",2D)="black"{} _Case("Case",Float)=0 }
 SubShader { Pass {
  Cull Off ZWrite Off ZTest Always
  HLSLPROGRAM
  #pragma vertex vert_img
  #pragma fragment Frag
  #pragma target 3.0
  #include "UnityCG.cginc"
  sampler2D _MainTex, _History; float _Case;
  float4 Frag(v2f_img i):SV_Target
  {
   float2 uv=i.uv;
   if(_Case<0.5) return tex2D(_MainTex,(floor(uv*4)+0.5)/4);
   if(_Case<1.5)
   {
    float2 p=uv-0.5; float r=length(p);
    float ring=1-smoothstep(0,0.04,abs(r-0.3));
    float2 direction=r>0.00001?p/r:0;
    return tex2D(_MainTex,uv+direction*ring*0.04);
   }
   if(_Case<2.5)
   {
    float2 cell=fmod(floor(uv*256),2);
    float rank=cell.y<0.5?(cell.x<0.5?0:2):(cell.x<0.5?3:1);
    float value=step((rank+0.5)/4,0.5); return float4(value,value,value,1);
   }
   return lerp(tex2D(_MainTex,uv),tex2D(_History,uv),0.5);
  }
  ENDHLSL
 } }
}
