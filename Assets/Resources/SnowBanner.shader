Shader "Summit/SnowBanner" {
 Properties{_Density("Turbulence",3D)="white"{}}
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-45" "RenderType"="Transparent"}
 Pass{
 ZWrite Off ZTest LEqual Cull Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
 struct A{float3 p:POSITION;float2 uv:TEXCOORD0;float4 k:TEXCOORD1;};
 struct V{float4 clip:SV_POSITION;float3 uv:TEXCOORD0;float4 k:TEXCOORD1;};
 sampler3D _Density;
 float _Storm,_Gloom,_PolarNight;
 V vert(A a){
    V o;
    float r=a.k.x,l=a.k.y,seed=a.k.z;
    float age=frac(seed+_Time.y*clamp(21/l,.023,.145));
    float3 wind=float3(.963,.16+.052*sin(a.p.x*.017),-.27);
    float3 center=a.p+wind*(age*l);
    center.y+=r*(age*.28+sin(center.x*.023+seed*19)*.18);
    float3 eye=SafeNormalize(_WorldSpaceCameraPos-center);
    float3 v=SafeNormalize(cross(wind,eye)+float3(0,.0001,0));
    float3 u=cross(eye,v);
    float spread=r*(.46+.81*age);
    float3 pos=center+(a.uv.x*u*1.85+a.uv.y*v)*spread;
    o.clip=TransformWorldToHClip(pos);
    float farEye=distance(center,_WorldSpaceCameraPos);
    float opacity=a.k.w*smoothstep(.005,.16,age)*(1-smoothstep(.27,1,age))*smoothstep(2*r,4*r+18,farEye);
    o.k=float4(opacity,spread,center.y,-TransformWorldToView(pos).z);
    o.uv=float3(a.uv,seed+.001*a.p.x);
    return o;
 }
 half4 frag(V i):SV_Target{
    float2 p=i.uv.xy;
    float2 uv=i.clip.xy/_ScaledScreenParams.xy;
    float scene=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
    float soft=saturate((scene-i.k.w)/max(.05,i.k.y*.49));
    float3 coord=float3(p*float2(.056,.043),i.uv.z+_Time.y*.004);
    coord.x-=_Time.y*.004;
    float grain=.51*tex3D(_Density,coord).r+.29*tex3D(_Density,coord*2.57).r+
                .14*tex3D(_Density,coord*5.58).r+.06*tex3D(_Density,coord*13.2).r;
    float body=saturate(1-dot(p,p));
    float alpha=i.k.x*soft*body*smoothstep(.21,.68,grain+.143*body)*(1-_Storm);
    float3 light=lerp(float3(.456,.578,.763),float3(1,.846,.701),smoothstep(2050,3490,i.k.z)*_Gloom);
    return half4(saturate(light*(.61+.64*grain)*(1-.92*_PolarNight)),saturate(alpha));
 }
 ENDHLSL
 }
 }
}
