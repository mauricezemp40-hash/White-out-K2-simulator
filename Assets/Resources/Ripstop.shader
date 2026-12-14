Shader "Summit/Ripstop"{
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass{
 Tags{"LightMode"="UniversalForward"}
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct A{float3 p:POSITION;float3 n:NORMAL;float4 c:COLOR;};
 struct V{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float3 local:TEXCOORD2;};
 float _Gloom,_Storm,_PolarNight;
 V vert(A a){
    V o;o.local=a.p;o.p=TransformObjectToWorld(a.p);
    if(a.c.a<.48){
       float span=saturate(1-a.c.a*2.1);
       o.p+=span*float3(.21,.12,.19)*sin(o.p.x*6+o.p.y*2+_Time.y*4.9);
       o.p.z+=span*(.16+.17*_Storm)*sin(_Time.y*7.1+o.p.x*2.5);
    }
    o.pos=TransformWorldToHClip(o.p);o.n=TransformObjectToWorldNormal(a.n);o.c=a.c;return o;
 }
 half4 frag(V i):SV_Target{
    float3 n=normalize(i.n),v=normalize(_WorldSpaceCameraPos-i.p);
    n*=dot(n,v)<0?-1:1;
    Light sun=GetMainLight(TransformWorldToShadowCoord(i.p));
    float nl=dot(n,sun.direction);
    float2 u=float2(i.local.x+i.local.z*.63,i.local.y+.12*i.local.x);
    float rib=sin(70*u.x+9*u.y+2*sin(u.y*10+13*u.x))*.5+.5;
    float weave=sin(670*u.x)*sin(601*u.y);
    float3 albedo=pow(max(i.c.rgb,.001),2.15);
    albedo=lerp(albedo,dot(albedo,float3(.3,.55,.15)).xxx,.083);
    float crinkle=sin(u.y*44+u.x*20+sin(u.x*7+u.y*21)*2.2);
    float fold=.935+.047*weave*saturate(1-length(_WorldSpaceCameraPos-i.p)*.31)-.105*pow(rib,6)+.043*crinkle;
    float shade=.57+.43*smoothstep(-.1,.61,i.local.y);
    float3 ambient=float3(.36,.46,.61)*(1-.58*_Gloom);
    float3 rgb=albedo*fold*shade*(ambient*.84+sun.color*(.71*saturate(nl)*sun.shadowAttenuation+.115*saturate(-nl)));
    rgb+=pow(1-saturate(dot(v,n)),4)*float3(.114,.121,.124)*(.38+saturate(nl));
    float lit=step(.5,i.c.a)*(1-step(.91,i.c.a));
    float inner=saturate(1-abs(i.local.y-.76)*.67);
    rgb+=lit*inner*(.026+.84*_Gloom)*float3(1,.51,.17)*(albedo+.17*albedo.rrr)*fold;
    float fog=1-exp(-max(0,length(_WorldSpaceCameraPos-i.p)-4)*(.00032+.021*_Storm*_Storm));
    rgb*=lerp(float3(1,1,1),float3(.13,.23,.43),_PolarNight);
    rgb+=lit*inner*_PolarNight*float3(.88,.36,.07)*(.12+albedo)*fold;
    float3 air=lerp(float3(.32,.417,.543),float3(.043,.068,.112),_PolarNight);
    return half4(lerp(rgb,air,fog),1);
 }
 ENDHLSL
 }
 UsePass "Summit/Scree/MountainDepth"
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
