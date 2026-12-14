Shader "Summit/Trace" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" "RenderType"="Transparent"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha Offset -1,-1
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct A{float3 position:POSITION;float4 meta:COLOR;float2 uv:TEXCOORD0;};
 struct V{float4 pos:SV_POSITION;float4 meta:COLOR;float2 uv:TEXCOORD0;float3 p:TEXCOORD1;};
 V vert(A i){V o;o.pos=TransformObjectToHClip(i.position);o.uv=i.uv;o.meta=i.meta;o.p=i.position;return o;}
 float rand(float2 p){float3 x=frac(p.xyx*.103);x+=dot(x,x.yzx+33.3);return frac((x.x+x.y)*x.z);}
 float _Gloom;
 half4 frag(V i):SV_Target{
  float2 a=i.uv;
  float h=rand(floor(a*float2(21,41)));
  float g=rand(floor(a*float2(8,19)));
  float aged=1-i.meta.a;
  float width=1.04+.068*sin(a.y*5.6)-.116*exp(-25*(a.y+.14)*(a.y+.14));
  float2 v=abs(float2(a.x/width,a.y));
  float dist=pow(pow(v.x,3.3)+pow(v.y,3.3),.303)+.08*(h-.5)+(.09+.16*aged)*(g-.5);
  float center=1-smoothstep(.48,.61,v.x);
  float chevron=abs(frac(a.y*4.3+.38*v.x+.5)-.5);
  float block=abs(frac(a.y*5.7+.2*sign(a.x))-.5);
  float groove=(1-smoothstep(.105,.27,lerp(block,chevron,center)))*(1-smoothstep(.07,.2,abs(a.y+.22))*.18);
  groove*=1-smoothstep(.016,.12,fwidth(a.y));
  float sole=1-smoothstep(.83-aged*.22,1.06,dist);
  float rim=smoothstep(.84,1.09,dist)*(1-smoothstep(1.09,1.46,dist));
  float lum=dot(a,float2(i.meta.r*2-1,i.meta.g*2-1));
  float edge=smoothstep(.42,1.01,dist);
  float shade=saturate((.042+.266*groove+.112*h+.35*edge*lum));
  float3 snow=lerp(float3(.059,.135,.224),float3(.595,.702,.796),shade);
  float3 lip=lerp(float3(.176,.255,.352),float3(.91,.956,1),saturate(.47-lum*.63));
  float alpha=(sole*(.65-.2*aged)+rim*.32)*i.meta.a*(1-smoothstep(21,46,distance(_WorldSpaceCameraPos,i.p)));
  return half4(lerp(snow,lip,rim)*lerp(float3(1,1,1),float3(.11,.16,.235),_Gloom),alpha);
 }
 ENDHLSL
 }
 }
}
