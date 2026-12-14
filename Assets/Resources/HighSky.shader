Shader "Summit/HighSky"{
 SubShader {Tags {"Queue"="Background" "RenderType"="Background" "RenderPipeline"="UniversalPipeline" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass{
 HLSLPROGRAM
 #pragma target 4.5
 #pragma vertex vert
 float _GlacierFilter;
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Kamm.hlsl"
 struct V{float4 pos:SV_POSITION;float3 ray:TEXCOORD0;};
 V vert(float4 p:POSITION){V v;v.pos=TransformObjectToHClip(p.xyz);v.ray=p.xyz;return v;}
 float _Gloom,_Storm,_PolarNight;
 float3 _WinterSun,_SnowFlow;
 float _SpindriftPulse;
 float hash(float2 p){float3 v=frac(p.xyx*.1031);v+=dot(v,v.yzx+33.33);return frac((v.x+v.y)*v.z);}
 float noise(float2 p){
 float2 a=floor(p),u=frac(p);u=u*u*(3-2*u);
 return lerp(lerp(hash(a),hash(a+float2(1,0)),u.x),lerp(hash(a+float2(0,1)),hash(a+1),u.x),u.y);}
 float fbm(float2 p){
 float value=0,amp=.52;
 for(int j=0;j<7;j++){value+=amp*noise(p);p=mul(float2x2(1.89,-.88,.88,1.89),p);amp*=.49;}return value;}
 half4 frag(V v):SV_Target{
 float3 ray=normalize(v.ray);
 float h=max(.002,ray.y),k=saturate(dot(_WinterSun,ray));
 float b=1-exp(-h*5.8);
 float3 sky=lerp(float3(.835,.695,.562),float3(.006,.056,.168),b);
 sky=lerp(sky,lerp(float3(.96,.41,.221),float3(.066,.097,.228),b),_Gloom);
 float2 st=ray.xz/(max(-.14,ray.y)+.31)*2.05+-_SnowFlow.xz*.00137;
 float vapor=fbm(st*float2(.88,1.25)+fbm(st*.94)*.92);
 float sheet=smoothstep(.486,.716,vapor)*(.84-.65*h);
 float3 high=lerp(float3(1,.877,.774),float3(.97,.519,.37),_Gloom);
 float3 dim=lerp(float3(.38,.491,.69),float3(.33,.253,.44),_Gloom);
 float shade=saturate(.46+(fbm(st+float2(.0,.08))-vapor)*1.86+.35*k);
 sky=lerp(sky,lerp(dim,high,shade),sheet);
 float filament=fbm(st*float2(1.76,3.4)+4.7);
 sky=lerp(sky,high,.26*smoothstep(.54,.84,filament));
 float3 dawn=float3(1,.636,.306);
 sky+=dawn*(.19*pow(k,7)+.39*pow(k,145)+.92*pow(k,1300));
 sky+=float3(4.1,3.53,2.98)*smoothstep(.999938,.999963,k)*(1-.96*sheet);
 sky+=dawn*(.32*pow(k,22)+.14)*sheet;
 float3 veil=lerp(float3(.674,.812,.951),float3(.96,.424,.258),_Gloom);
 float below=smoothstep(-.095,.042,ray.y);
 float cloudbank=fbm(ray.xz/(.35+abs(ray.y))*3.2+_Time.y*.009);
 sky=lerp(veil*(.81+.24*cloudbank),sky,below);
 float2 star=ray.xz/(.35+max(0,ray.y))*285;
 float key=hash(floor(star));
 float starCore=1-smoothstep(.025,.17,length(frac(star)-.5));
 float shimmer=starCore*step(.986,key)*smoothstep(.03,.29,h)*saturate(1.2-1.91*sheet);
 float moonAngle=dot(normalize(float3(.42,.32,.71)),ray);
 float3 moon=float3(.59,.72,.94)*(smoothstep(.99969,.99978,moonAngle)+.092*pow(saturate(moonAngle),74)+.18*pow(saturate(moonAngle),590));
 moon*=1-.89*sheet;
 float3 dark=lerp(float3(.023,.045,.091),float3(.001,.004,.016),b)+.035*sheet+shimmer+moon;
 // Preserve colour ratios in diffuse highlights, gently roll off ice and sun.
 float peak=max(sky.r,max(sky.g,sky.b));
 float excess=max(0,peak-.385);
 sky*=(min(peak,.385)+.458*excess/(.458+excess))/max(.00001,peak);
 sky*=1-_GlacierFilter*smoothstep(.084,.54,peak)*float3(.458,.417,.372);
 sky=ShelfLight(sky,ray,11400,_WinterSun,_Gloom,_Storm);
 float3 finalSky=lerp(sky,dark,_PolarNight);
 // A lower, faster ceiling in front of the cirrus. Keep a strip of
 // diffused light on the windward horizon even during a squall.
 float2 lowUV=ray.xz/(max(-.058,ray.y)+.218)*.93-_SnowFlow.xz*.0041;
 float ceiling=fbm(lowUV*float2(.84,1.71)+.32*cloudbank);
 float rimlight=pow(k,3)*(1-b)*(.48+.52*cloudbank);
 float roll=saturate(.15+.86*ceiling+.39*rimlight+.19*cloudbank-.33*b-.12*_SpindriftPulse);
 float3 overcast=lerp(float3(.106,.165,.274),float3(.604,.694,.772),roll);
 overcast+=float3(.11,.059,.014)*rimlight;
 return half4(lerp(finalSky,overcast*(1-.89*_PolarNight),_Storm),1);
 }
 ENDHLSL
 }} }
