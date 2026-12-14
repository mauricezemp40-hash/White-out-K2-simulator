Shader "Summit/Spindrift"{
 SubShader{
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
 Pass{
 Tags{"LightMode"="UniversalForward"}
 ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float _PolarNight,_Storm,_SpindriftPulse;
 float3 _LampAt,_LampDir;
 float _Lamp;
 struct A{float3 v:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
 struct V{float4 pos:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;float distance:TEXCOORD1;float3 posW:TEXCOORD2;};
 V vert(A i){
   V o;o.pos=TransformObjectToHClip(i.v);o.color=i.color;o.uv=i.uv*2-1;
   o.posW=TransformObjectToWorld(i.v);
   o.distance=distance(_WorldSpaceCameraPos,o.posW);
   return o;
 }
 float hash(float2 p){
  float3 a=frac(p.xyx*float3(.103,.117,.097));a+=dot(a,a.yxz+19.17);
  return frac((a.x+a.y)*a.z);
 }
 float band(float2 p){
  float2 t=floor(p),u=smoothstep(0,1,frac(p));
  return lerp(lerp(hash(t),hash(t+float2(1,0)),u.x),lerp(hash(t+float2(0,1)),hash(t+1),u.x),u.y);
 }
 half4 frag(V i):SV_Target{
   float2 uv=i.uv;
   float nearFade=smoothstep(1.1,3.4,i.distance);
   float fleck=step(.5,i.color.a);
   float taper=saturate(1-dot(uv,uv));
   float layer=band(uv*float2(3.7,5.6)+_Time.y*.086);
   // Shredded, wind-stretched wisps instead of uniform round billboards.
   float wisp=band(uv*float2(2.4,11.8)+layer*2.6+float2(-_Time.y*.36,0));
   float2 curl=uv+float2(.13,-.29)*(layer-.46);
   curl.y*=1.55+.44*_SpindriftPulse;
   float rim=saturate(1-dot(curl,curl));
   float broad=taper*rim*(.17+.47*layer+.94*wisp)*(.61+.54*band(uv*15+layer));
   float3 beam=i.posW-_LampAt;
   float lit=smoothstep(.86,.992,dot(SafeNormalize(beam),_LampDir))*_Lamp;
   float3 tint=lerp(float3(1,1,1),float3(.074,.113,.191),_PolarNight);
   tint+=float3(.27,.19,.12)*lit*_PolarNight;
   float edge=lerp(broad,smoothstep(.06,.47,taper),fleck);
   return half4(i.color.rgb*tint,edge*i.color.a*lerp(nearFade,smoothstep(.49,1.29,i.distance),fleck));
 }
 ENDHLSL
 }
 }
}
