Shader "Summit/Sewn"{
 Properties { _Shell ("Shell",Float)=1 _Guest ("Partner",Float)=0 _Occlusion("Freie Sicht",Float)=0 _Linked("Seil",Float)=0 }
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass{
 Tags{"LightMode"="UniversalForward"}
 Cull Back
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct Input{float3 p:POSITION;float3 n:NORMAL;float4 c:COLOR;};
 struct V{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float3 local:TEXCOORD2;};
 float _PolarNight,_ShellSnow;
 float3 _WinterSun;
 float _Shell,_Guest,_Occlusion,_Linked,_Lamp,_Gloom,_Storm;
 V vert(Input a){
 if(a.c.a>.405&&a.c.a<.463){
   a.p.xy=lerp(a.p.xy,float2(-.074,.435),_Linked*float2(.22,.63));
   a.p.z+=_Linked*.012;
 }
 V o;o.p=TransformObjectToWorld(a.p);o.pos=TransformWorldToHClip(o.p);o.local=a.p;
 o.n=TransformObjectToWorldNormal(a.n);o.c=a.c;
 if(a.c.a>.88){ float3 shell=_Shell<.5?float3(.17,.68,.60)*a.c.r:_Shell>1.5?float3(.95,.225,.072)*a.c.r:a.c.rgb; o.c.rgb=lerp(shell,float3(.105,.365,.62)*a.c.r*1.28,_Guest); }
 return o;}
 float noise(float3 x){
 float3 v=frac(x*.1031);v+=dot(v,v.zyx+33.33);return frac((v.x+v.y)*v.z);
 }
 half4 frag(V i):SV_Target{
 if(_Occlusion>.0001)clip(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711056,.00583715))))-_Occlusion*.91);
 float3 n=normalize(i.n),view=normalize(_WorldSpaceCameraPos-i.p);
 Light sun=GetMainLight(TransformWorldToShadowCoord(i.p));
 float weave=noise(floor(i.local*523));
 float glass=step(.488,i.c.a)*(1-step(.585,i.c.a));
 float metal=step(.62,i.c.a)*(1-step(.83,i.c.a))+glass;
 float lamp=step(.326,i.c.a)*(1-step(.39,i.c.a));
 // Low-amplitude puckering in garment space follows flexed elbows
 // and knees. Fade fine threads before they become sub-pixel noise.
 float clothMask=(1-metal)*(1-lamp);
 float garment=step(.88,i.c.a);
 float foldPhase=i.local.y*151+2.13*sin(i.local.x*34+i.local.z*25)+.68*sin(i.local.y*73-i.local.z*31);
 float foldStrength=clothMask*(1-smoothstep(.85,3.24,fwidth(foldPhase)))*(.44+.56*garment);
 float wrinkle=sin(foldPhase);
 float3 ridgeNormal=TransformObjectToWorldDir(normalize(float3(.29,1,.19)));
 n=normalize(n+ridgeNormal*(.096*foldStrength*wrinkle));
 float nl=dot(n,sun.direction),nv=saturate(dot(n,view));
 float wrap=saturate(.07+nl*.93);
 float3 albedo=pow(max(i.c.rgb,.001),2.13);
 albedo*=1-foldStrength*(.036+.076*cos(foldPhase));
 albedo*=1+float3(.093,.055,-.04)*garment;
 // Darken contact folds under cuffs, webbing and down baffles.
 float concavity=saturate(-.84*dot(ddx(n),normalize(ddx(i.p)+.000001))-.84*dot(ddy(n),normalize(ddy(i.p)+.000001)));
 albedo*=1-.33*clothMask*concavity;
 float spec=pow(saturate(dot(n,normalize(sun.direction+view))),lerp(18,76,metal));
 float fres=pow(1-nv,3);
 float3 indirect=lerp(float3(.26,.32,.41),float3(.45,.57,.78),.5+n.y*.5);
 float3 col=albedo*(indirect*(1-.58*_Gloom)+wrap*sun.color*.77*sun.shadowAttenuation);
 col+=sun.color*spec*wrap*sun.shadowAttenuation*(metal*.56+.044);
 col+=garment*(.12*pow(saturate(1-nv),2.45))*float3(.95,.72,.50)*(.48+.52*wrap);
 col+=fres*(.021+.13*saturate(nl+.33))*float3(.88,.95,1);
 float3 ray=reflect(-view,n);
 float band=smoothstep(-.15,.37,ray.y+.13*sin(ray.x*19)+.08*cos(ray.z*32));
 col=lerp(col,lerp(float3(.132,.029,.024),float3(.97,.38,.062),band)+float3(.63,.87,.96)*fres,glass*.75);
 col+=lamp*_Lamp*(1-_Guest)*float3(1.61,1.43,.97);
 float ridge=noise(floor(i.local*float3(116,179,82)));
 float frost=step(.976-_Storm*.052,ridge)*smoothstep(.52,1,n.y)*(1-smoothstep(2.6,6,distance(i.p,_WorldSpaceCameraPos)));
 // Pack snow into the fleece and upward-facing seams. Object coordinates
 // anchor the deposit to moving clothing, while the sky controls its light.
 float fleecenoise=noise(floor(i.local*float3(43,57,46)));
 float flecks=saturate(.56*ridge+.28*fleecenoise+.16*weave);
 float packed=smoothstep(.82-.44*_ShellSnow,.96-.41*_ShellSnow,flecks)*smoothstep(.08,.86,n.y);
 float shelter=saturate(1-2.31*concavity);
 float weaveShadow=.75+.25*sun.shadowAttenuation;
 col=lerp(col,float3(.49,.617,.764)*weaveShadow*(.74+.22*wrap),packed*clothMask*_ShellSnow*.88);
 float amber=saturate(dot(-view,sun.direction));
 col+=float3(1,.56,.21)*pow(amber,3)*pow(1-nv,2.1)*.36*(1-_Storm)*(1-_PolarNight)*shelter;
 float thread=cos((i.local.x+i.local.y-i.local.z)*2247);
 col*=1+.07*(ridge-.5)+.09*(weave-.5)+.048*thread*saturate(1-6*fwidth(thread));
 col=lerp(col,float3(.78,.87,.96),frost*(.28+.41*weave)*(1-metal));
 float3 moonlight=lerp(float3(1,1,1),float3(.091,.157,.272),_PolarNight);
 col*=lerp(1,.81,_Storm)*moonlight;
 col+=lamp*_Lamp*(1-_Guest)*float3(.65,.53,.38)*_PolarNight;
 col=lerp(col,float3(.58,.703,.82)*moonlight,1-exp(-max(0,distance(i.p,_WorldSpaceCameraPos)-4.5)*.021f*_Storm));
 float bright=max(col.x,max(col.y,col.z));
 float spill=max(0,bright-.53);
 col*=min(1,(.53+.411*spill/(.411+spill))/max(.001,bright));
 return half4(col,1);
 }
 ENDHLSL
 }
 UsePass "Summit/Scree/MountainDepth"
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }}
