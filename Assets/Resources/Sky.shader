Shader "Whiteout/Sky" {
 SubShader { Tags {"Queue"="Background" "RenderType"="Background" "RenderPipeline"="UniversalPipeline" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 pos:SV_POSITION; float3 ray:TEXCOORD0;};
 V vert(float4 p:POSITION){V v;v.pos=TransformObjectToHClip(p.xyz);v.ray=p.xyz;return v;}
 float _Veil,_Dusk;
 float hash(float2 v){float3 a=frac(v.xyx*float3(.1031,.103,.0973));a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
 float noise(float2 q){
 float2 a=floor(q),b=frac(q);b=b*b*(3-2*b);
 return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);}
 half4 frag(V v):SV_Target{
 float3 r=normalize(v.ray);float h=saturate(r.y);
 float u=pow(h,.53);
 float3 sky=lerp(lerp(float3(.84,.89,1),float3(.026,.19,.56),saturate(u*1.3)),lerp(float3(1,.39,.19),float3(.057,.061,.21),saturate(u*1.75)),_Dusk);
 float2 pos=r.xz*float2(2.1,4)/max(.037,h+.07)+_Time.y*.009;
 float cloud=0,amp=.52;
 for(int j=0;j<6;j++){cloud+=amp*noise(pos);pos=mul(float2x2(1.76,-1.04,1.04,1.76),pos);amp*=.51;}
 float3 light=lerp(float3(1,.91,.84),float3(1,.46,.32),_Dusk);
 sky=lerp(sky,light,smoothstep(.49,.79,cloud)*.76*saturate(1.32-h*1.5));
 float k=saturate(dot(r,normalize(float3(-.81,.53,-.31))));
 sky+=light*(.21*pow(k,12)+.7*pow(k,320)+2*pow(k,7000));
 return half4(lerp(sky,float3(.73,.81,.86),_Veil),1);
 }
 ENDHLSL
 }} }
