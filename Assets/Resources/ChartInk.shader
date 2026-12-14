Shader "Summit/ChartInk"{
 Properties{_MainTex("Font",2D)="white"{}}
 SubShader{Tags{"Queue"="Transparent" "RenderPipeline"="UniversalPipeline"}
 Pass{
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
 V vert(float4 p:POSITION,float2 uv:TEXCOORD0,float4 c:COLOR){
   V v;v.pos=TransformObjectToHClip(p.xyz);v.uv=uv;v.col=c;return v;
 }
 sampler2D _MainTex;
 half4 frag(V i):SV_Target{return half4(i.col.rgb,i.col.a*tex2D(_MainTex,i.uv).a);}
 ENDHLSL
 }
 }
}
