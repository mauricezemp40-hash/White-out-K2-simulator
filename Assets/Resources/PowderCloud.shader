Shader "Summit/PowderCloud" {
 SubShader {
 Tags {"Queue"="Transparent-9" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
 Pass {
   Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma target 4.5
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Kamm.hlsl"
   struct A { float3 p:POSITION; float2 uv:TEXCOORD0; float4 field:COLOR; };
   struct V { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; float4 field:TEXCOORD1;};
   float _PolarNight,_Gloom,_Storm;
   float3 _WinterSun;
   V vert(A a){V o;o.vertex=TransformObjectToHClip(a.p);o.uv=a.uv;o.field=a.field;return o;}
   half4 frag(V i):SV_Target{
     float2 q=i.uv;
     float r2=dot(q,q);
     float red=step(.5,i.field.b);
     float a=i.field.g;
     float3 uvw=float3(q*.186+float2(i.field.r,.64*i.field.r-a*.172),.247*a+.56*i.field.r);
     float2 body=ShelfNoise(uvw);
     float2 filaments=ShelfNoise(uvw*2.54+.081*body.r+.47);
     float cloud=.72*body.r+.31*filaments.g;
     float bell=smoothstep(.06,.63,1-r2+.83*(cloud-.57))*(1-smoothstep(.63,1,r2));
     float3 lit=lerp(float3(.96,.99,1),float3(.99,.704,.59),_Gloom);
     float3 base=lerp(float3(.193,.308,.49),float3(.235,.246,.381),_Gloom);
     float lambert=.51+.26*q.y+.14*q.x*_WinterSun.x+.44*(cloud-.41)+.27*(filaments.r-.5);
     float3 rgb=lerp(base,lit,saturate(lambert))*(1-_PolarNight*.86);
     float3 smoke=lerp(float3(.42,.016,.012),float3(1,.178,.047),saturate(.45*lambert+.35*body.g+.15*q.y));
     return half4(lerp(rgb,smoke,red),i.field.a*bell*saturate(.4+cloud*.96));
   }
   ENDHLSL
 }
 }
}
