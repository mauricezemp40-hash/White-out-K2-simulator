Shader "Summit/Braid" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct A{float3 position:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;};
 struct V{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
 V vert(A i){V o;o.pos=TransformObjectToHClip(i.position);o.p=i.position;o.n=i.normal;o.uv=i.uv;return o;}
 half4 frag(V i):SV_Target{
  float3 n=normalize(i.n);
  Light l=GetMainLight(TransformWorldToShadowCoord(i.p));
  float t=i.uv.x+i.uv.y*.052;
  float ridges=sin(792*t+i.uv.y*12.566);
  float blend=1-smoothstep(.001,.012,fwidth(t));
  float3 color=lerp(float3(.79,.167,.023),float3(.073,.026,.018),smoothstep(.15,.2,frac(t*4))*(1-smoothstep(.3,.35,frac(t*4))));
  color*=1+.21*ridges*blend;
  float light=saturate(dot(n,l.direction));
  return half4(color*(.44+light*l.color*.62*l.shadowAttenuation),1);
 }
 ENDHLSL
 }
 UsePass "Summit/Scree/MountainDepth"
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
