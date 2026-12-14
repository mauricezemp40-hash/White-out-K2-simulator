Shader "Whiteout/Alpine" {
 Properties { _Rock("Gneis",2D)="gray"{} _Snow("Firn",2D)="white"{} }
 SubShader{
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
 Pass{
 Tags {"LightMode"="UniversalForward"}
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct A {float4 p:POSITION;float3 n:NORMAL;float4 c:COLOR;};
 struct V {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;};
 V vert(A a){ V v;v.p=TransformObjectToWorld(a.p.xyz);v.pos=TransformWorldToHClip(v.p);v.n=TransformObjectToWorldNormal(a.n);v.c=a.c;return v;}
 sampler2D _Rock,_Snow;
 float _Veil,_Dusk,_Head;
 float3 _Beam;
 float3 tri(sampler2D s,float3 p,float3 w){
   return tex2D(s,p.xz).rgb*w.y+tex2D(s,p.xy).rgb*w.z+tex2D(s,p.zy).rgb*w.x;
 }
 half4 frag(V v):SV_Target{
   float3 n=normalize(v.n),p=v.p; float3 eye=_WorldSpaceCameraPos-p;
   float d=length(eye); eye/=max(.01,d);
   float3 w=pow(abs(n),4);w/=max(.001,dot(w,1.0.xxx));
   float3 r=tri(_Rock,p*.21,w),s=tri(_Snow,p*.37,w);
   float detail=dot(r,float3(.23,.51,.26));
   float mass=tri(_Rock,p*.018,w).r;
   float rip=tex2D(_Rock,p.xz*.08+p.yy*.033).g;
   float shade=dot(s,float3(.23,.51,.26));
   float grit=(detail-.23)*.59+(mass-.24)*.53+(rip-.24)*.29;
   float snow=smoothstep(.49,.67,n.y+grit*.68+v.c.b*.33-v.c.r*.64+smoothstep(80,660,d)*.17);
   float3 rock=float3(.108,.106,.117)*(.25+detail*2.2+mass*.63);
   float3 firn=float3(.78,.86,.96)*clamp(.61+shade*.60+grit*.22,.45,1.15);
   float grain=tex2D(_Rock,p.xy*float2(.34,.052)+p.zy*float2(.21,.025)).x;
   float3 ice=lerp(float3(.035,.27,.37),float3(.39,.85,.94),saturate(.14+grain+grit*.62+n.y*.21));
   float3 base=lerp(rock,firn,snow);
   base=lerp(base,ice,v.c.g*saturate(1.43-snow*.54+grit));
   Light sun=GetMainLight(TransformWorldToShadowCoord(p));
   float3 dn=normalize(n+clamp(float3(ddx(grit),0,ddy(grit))*1.7,-.26,.26));
   float diffuse=saturate(dot(dn,sun.direction));
   float shadow=lerp(sun.shadowAttenuation,1,smoothstep(48,78,d));
   float3 amb=float3(.27,.41,.65)*(.63+.34*saturate(n.y));
   float3 rgb=base*(amb*lerp(1,.47,_Dusk)+sun.color*.75*shadow*diffuse)*v.c.a;
   rgb+=v.c.g*.5*pow(saturate(dot(reflect(-sun.direction,dn),eye)),34)*shadow;
   rgb+=base*float3(1,.83,.56)*_Head*smoothstep(.87,.992,dot(-eye,_Beam))*2.4/(1+.018*d*d);
   float fog=1-exp(-d*lerp(.000135,.053,_Veil));
   float3 mist=lerp(float3(.62,.76,.93),float3(.23,.23,.42),_Dusk);
   rgb=lerp(rgb,lerp(mist,float3(.73,.81,.86),_Veil),saturate(fog));
   return half4(rgb,1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
