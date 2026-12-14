Shader "Summit/Scree" {
 Properties {
 _Rock ("Slate",2D)="gray"{} _Snow("Snow",2D)="white"{}
 _FirnNormal ("Firn Relief",2D)="gray"{} _GneisNormal("Rock Relief",2D)="gray"{}
 _Karakoram("Survey",Float)=0
 _WindCrust("Scoured firn",2D)="gray"{}
 _Moraine("Shale",2D)="gray"{}
 _Serac("Icefall",Float)=0
 _Wall("Headwall",Float)=0
 _Rift("Crevasse wall",Float)=0
 _Vault("Blue vault",Float)=0
 _IceContact("Skylight",2D)="black"{}
 _Ridgelines("Horizon",2D)="white"{}
 _CragColor("Granite",2D)="gray"{} _CragRelief("Fracture normals",2D)="gray"{}
 _CragOcclusion("AO roughness",2D)="white"{} _CragHeight("Erosion",2D)="gray"{}
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags {"LightMode"="UniversalForward"}
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 float _GlacierFilter;
 #pragma target 4.5
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 #include "Kamm.hlsl"
 struct A {float3 p:POSITION;float3 n:NORMAL;float4 c:COLOR;};
 struct V {float4 pos:SV_POSITION;centroid float3 p:TEXCOORD0;centroid float3 n:TEXCOORD1;centroid float4 c:COLOR;};
 V vert(A a){V o;o.p=TransformObjectToWorld(a.p);o.pos=TransformWorldToHClip(o.p);o.n=TransformObjectToWorldNormal(a.n);o.c=saturate(a.c);return o;}
 sampler2D _Rock,_Snow,_GneisNormal,_FirnNormal;
 sampler2D _CragColor,_CragRelief,_CragHeight,_CragOcclusion;
 float4 _Shelter[24];
 float4 _Supplies[3];
 float4 _ShelterHeight[24];
 int _ShelterCount;
 // Each projection contributes slopes in its own world-space tangent axes.
 float3 surfaceSlope(float3 q,float3 w,float3 n){
    float2 x=tex2D(_CragRelief,q.zy).xy*2-1;
    float2 y=tex2D(_CragRelief,q.xz).xy*2-1;
    float2 z=tex2D(_CragRelief,q.xy).xy*2-1;
    float3 v=float3(0,x.y,x.x)*w.x+float3(y.x,0,y.y)*w.y+float3(z.x,z.y,0)*w.z;
    return v-n*dot(n,v);
 }
 float _Rift,_SpindriftPulse,_Vault;
 float3 _VaultCenter;
 float4 _RadioAt;
 sampler2D _BlueIce;
 float3 _SnowFlow;
 float _Gloom,_Lamp,_Storm,_Karakoram,_PolarNight,_Serac,_Wall;
 sampler2D _Ridgelines,_IceContact,_WindCrust,_Moraine;
 float4 _BootL,_BootR;
 float4 _IceBounds;
 float4 _SurveyBounds;
 float3 _PlayerAt,_GuestAt,_LampDir,_LampAt;
 float4 _Fault0,_Fault1,_Fault2;
 float hash(float2 p){
 float3 q=frac(p.xyx*float3(.1097,.1138,.0973));q+=dot(q,q.yzx+19.19);return frac((q.x+q.y)*q.z);}
 float clouds(float2 p){
 float2 a=floor(p),f=frac(p);f=f*f*(3-2*f);
 return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);}
 float3 tri(sampler2D tex,float3 p,float3 w){
 return tex2D(tex,p.xz).rgb*w.y+tex2D(tex,p.zy).rgb*w.x+tex2D(tex,p.xy).rgb*w.z;
 }
 float ao(float3 p,float3 actor){
 float3 d=(p-actor)*float3(1.42,1.6,1.21);
 return 1-.37*exp(-4*dot(d,d));
 }
 float fracture(float3 p,float4 band){
 float2 d=(p.xy-band.xy)/max(abs(band.zw),.0001);
 d.x+=.10*sin(p.y*21)+.38*d.y;
 return 1-smoothstep(.74,1.08,length(d));
 }
 half4 frag(V i):SV_Target {
 i.c=saturate(i.c);
 float3 p=i.p,n=SafeNormalize(i.n),eye=_WorldSpaceCameraPos-p;float d=length(eye);eye/=max(.001,d);
 float3 w=pow(abs(n),4);w/=max(.001,dot(w,float3(1,1,1)));
 float far=smoothstep(64,560,d);
 float far2=smoothstep(420,3260,d);
 float2 plane=float2(p.x+.57*p.z,p.y-.13*p.x+.12*p.z);
 float longwave=clouds(plane*.043+clouds(plane*.009)*.41);
 float rockVein=tri(_Rock,p*.113,w).r;
 float damp=tri(_Rock,p*.023,w).g;
 float3 scaleP=p*float3(.0027,.0044,.0022);
 float rockMass=tri(_Rock,scaleP,w).g;
 float strata=tri(_Rock,(p+float3(0,(p.x+p.z)*.27,0))*float3(.009,.031,.009),w).g;
 float weather=lerp(rockVein*.37+damp*.5+longwave*.13,rockMass*.63+strata*.37,far);
 float3 layers=tri(_Rock,p*float3(.34,.48,.37),w);
 float grains=layers.r;
 float frost=tex2D(_Snow,p.xz*.52).r;
 float swirl=clouds(p.xz*.81+float2(p.z*.42,0));
 float wind=clouds(p.xz*float2(.28,1.7)+p.xx*.27);
 float3 stoneN=tri(_GneisNormal,p*.45,w)*2-1;
 float3 snowN=tex2D(_FirnNormal,p.xz*.55).rgb*2-1;
 float3 micro=stoneN.x*float3(n.y+n.z,n.x,0)+stoneN.y*float3(0,n.z,n.x+n.y);
 float flakes=saturate(1-d*.019);
 float3 dn=SafeNormalize(n+micro*(.32+.12*flakes));
 float ledge=n.y+.095*dn.y+.053*dot(n,float3(-.87,.22,.4));
 float crust=(i.c.b-.32)*.44-i.c.r*.49;
 float seam=(weather-.24)*.72+(grains-.22)*.17+(strata-.24)*.52;
 float altitude=lerp(smoothstep(24,102,p.y),smoothstep(140,3200,p.y),_Karakoram);
 float driftNoise=clouds(plane*.26+float2(1.1,1.7)*longwave);
 float cornice=altitude*(.136+.16*(longwave-.42))+.088*(driftNoise-.5);
 float snow=smoothstep(.49,.71,ledge+crust+seam-.095*far+.16*far2+cornice);
 float3 snowNormals=SafeNormalize(n+float3(snowN.x,0,snowN.y)*.43*flakes);
 float3 normal=SafeNormalize(lerp(dn,snowNormals,snow)+float3(0,0,(wind-.5)*.087));
 float3 rock=float3(.067,.071,.079)*(.06+grains*1.36+weather*1.32+rockVein*.6);
 float2 bedding=float2(p.x+p.z*.31+.08*p.y,p.y-.43*p.x-.27*p.z);
 float warp=clouds(bedding*.33+1.71);
 float shelves=clouds(bedding*float2(.34,2.44)+grains*.64+1.26*warp);
 float cut=abs(clouds(bedding*float2(.61,3.82)+float2(warp,warp*.87+grains*.44))-.51);
 float splitStone=smoothstep(.01,.102,cut);
 rock*=lerp(lerp(.82,1.19,splitStone)*(.54+.68*shelves+.86*rockVein),1.05,smoothstep(14,61,d));
 rock*=lerp(.73,1.084,smoothstep(.14,.39,weather));
 float2 fold=float2(p.x*.53+p.z*.62,p.y-.31*p.z-.22*p.x);
 float beddingPhase=fold.y*3.77+2.36*warp+grains*1.91+longwave*4.23;
 float lamina=smoothstep(.08,.39,abs(sin(beddingPhase)));
 float fractureLine=abs(clouds(fold*float2(.81,.291)+.48*warp+grains*.16)-.48);
 float cutLine=smoothstep(.01,.039,fractureLine);
 float reliefFade=1-smoothstep(18,120,d);
 rock*=lerp(1,(.75+.32*lamina)*(.43+.61*cutLine)*(.68+.61*driftNoise),reliefFade);
 rock+=float3(.072,.064,.059)*smoothstep(.71,.86,shelves)*lamina*reliefFade;
 rock*=lerp(1,.54+1.7*weather+.33*driftNoise,far);
 snow=saturate(snow+smoothstep(.36,.72,shelves+warp*.13)*smoothstep(.23,.83,n.y)*.15*splitStone);
 float spill=smoothstep(220,760,d)*smoothstep(.46,.67,n.y+(rockMass-.24)*.86+(strata-.22)*.63+(longwave-.5)*.22);
 snow=max(snow,spill);
 rock*=lerp(float3(.86,.88,.91),float3(1.14,1.035,.99),longwave);
 // Pale recrystallized quartz along a folded band and isolated iron staining.
 float stain=smoothstep(.41,.71,warp*.5+.27*shelves+.23*driftNoise);
 float veinWidth=max(.003,fwidth(fractureLine));
 float quartz=(1-smoothstep(.005,.009+veinWidth,fractureLine))*.012/(.012+veinWidth);
 rock*=lerp(float3(.93,.98,1.03),float3(1.51,1.127,.85),stain*reliefFade);
 rock+=float3(.169,.166,.154)*quartz*reliefFade*smoothstep(.22,.76,warp)*(.35+grains);
 float ripple=sin(.65*p.x+9*p.z+5*wind+1.7*swirl);
 float3 firn=float3(.804,.884,.965)*clamp(.674+frost*.33+wind*.062+swirl*.074+seam*.14+.026*ripple*flakes,.58,1.15);
 float crystals=tex2D(_Rock,p.xy*float2(.66,.088)+p.zy*.09).r;
 float split=abs(clouds(float2(p.x*1.33+p.y*.48,p.y*.291+p.z*.45)+weather*.53+crystals*.122)-.52);
 float vein=1-smoothstep(.002,.019,split);
 float3 glacial=lerp(float3(.143,.297,.42),float3(.66,.811,.879),saturate(.06+crystals*.56+weather*.84+n.y*.55));
 glacial*=.75+.39*grains+.074*vein+.167*warp;
 float2 sheetUV=float2(.81*p.x+.64*p.z,p.y+.24*p.z-.06*p.x);
 float wash=clouds(sheetUV*float2(.83,.46)+1.73*warp);
 float striation=clouds(sheetUV*float2(3.86,.36)+float2(.83*wash,.39*grains));
 float splitIce=abs(clouds(sheetUV*float2(.87,1.26)+float2(wash*.42+grains*.13,crystals*.47))-.466);
 float iceClose=(1-smoothstep(18,82,d))*(1-smoothstep(.55,.9,n.y));
 float lineIce=1-smoothstep(.003,.022+fwidth(splitIce),splitIce);
 glacial*=lerp(1,.53+.46*wash+.54*striation+.11*layers.b-.23*lineIce,iceClose);
 glacial+=iceClose*float3(.092,.14,.161)*smoothstep(.54,.82,striation)*(.62+vein);
 float ice=i.c.g*saturate(1.37-snow*.84+weather*.21);
 // Weathered bedding and a finer, differently pitched layer break up tiling.
 float3 cragBed=float3(p.x+.095*p.y,p.y-.255*p.x+.122*p.z,p.z+.07*p.x);
 float3 fq=cragBed*.265+float3(.21,.44,.12);
 float3 cq=float3(p.x+.17*p.z,p.y+.22*p.x,p.z-.24*p.y)*.073;
 float nearStone=1-smoothstep(81,365,d);
 float3 scan=tri(_CragColor,fq,w);
 float3 mass=tri(_CragColor,cq,w);
 float2 cavity=tri(_CragOcclusion,fq,w).rg;
 float depth=tri(_CragHeight,fq,w).r;
 float pits=saturate(cavity.r*1.16-.13);
 float3 detail=surfaceSlope(fq,w,n);
 float3 macro=surfaceSlope(cq,w,n);
 float3 facets=SafeNormalize(cross(ddy(p),ddx(p))+float3(.0000001,0,0));
 facets*=dot(facets,n)<0?-1:1;
 float chipped=_Karakoram*nearStone*smoothstep(.41,.84,i.c.r)*(1-i.c.g);
 float3 roughNormal=SafeNormalize(lerp(n,facets,.48*chipped)+detail*1.25+macro*.79);
 float fine=dot(scan,float3(.33,.48,.19));
 float value=dot(mass,float3(.31,.51,.18));
 float mineral=saturate(.19+warp*.43+driftNoise*.36+.92*(scan.r-scan.b));
 float3 tint=lerp(float3(.57,.72,.87),float3(1.12,.94,.77),mineral);
 float3 gneiss=tint*pow(max(.001,fine),.85)*.82*(.34+3.1*value)*(.65+.69*driftNoise);
 gneiss*=.28+.89*pits*pits;
 float mica=smoothstep(.54,.72,depth+.27*(value-.1)+.12*detail.y)*nearStone;
 gneiss+=float3(.024,.028,.032)*mica*(.32+.68*pits);
 float faultZone=abs(clouds(float2(bedding.x*.147,bedding.y*.83)+.39*driftNoise)-.535);
 float seamShadow=1-smoothstep(.014,.074+fwidth(faultZone),faultZone);
 float lamellae=smoothstep(.11,.24,abs(frac(bedding.y*.486+.126*warp+.073*grains)-.49));
 gneiss*=.61+.55*lamellae;
 gneiss*=1-.43*seamShadow;
 gneiss+=float3(.103,.095,.082)*quartz*stain*reliefFade;
 rock=lerp(rock,gneiss+.16*rock,nearStone);
 float load=saturate(.37*i.c.r+.9*(1-smoothstep(.48,.83,n.y)));
 float bank=ledge+crust+seam+cornice+.30*(depth-.5)+.23*dot(detail,float3(.2,1,.1))+.2*(value-.22);
 snow=lerp(snow,smoothstep(.515,.645,bank),nearStone*load);
 float rime=(1-snow)*load*nearStone*smoothstep(.36,.65,roughNormal.y)*smoothstep(.28,.64,driftNoise+.24*depth)*.22;
 snow=saturate(snow+rime);
 ice=i.c.g*saturate(1.37-snow*.84+weather*.21);
 glacial*=lerp(1,.54+.44*pits+.61*fine+.33*value,nearStone*.83);
 glacial+=float3(.08,.14,.17)*smoothstep(.37,.68,depth)*saturate(detail.y*2.3)*nearStone;
 normal=SafeNormalize(lerp(normal,roughNormal,nearStone*(1-snow)));
 if(_Karakoram>.5){
   float flute=clouds(float2(.052*p.x+.032*p.z,.005*p.y+.006*p.z)+float2(3.2*longwave,0));
   float gulley=clouds(float2(.011*p.x+.007*p.z,.001*p.y-.002*p.z)+.8*flute);
   float slopeSnow=smoothstep(.49,.81,n.y+(.38*gulley+.24*flute-.35)+.15*altitude+.15*(driftNoise-.5));
   snow=lerp(snow,slopeSnow,.69*far);
   snow=max(snow,smoothstep(.52,.87,n.y+.34*altitude-.32*i.c.r+.22*(driftNoise-.42))*.94);
   rock*=lerp(1.31,.57+1.18*flute,far);
   rock+=float3(.048,.056,.071)*(1-.65*far)*(.27+.93*pits);
 }
 // Sastrugi aligned with the prevailing wind. Filter the lee edges at distance.
 if(_Karakoram>.5){
   float2 blown=float2(p.x*.32+p.z*.91,p.x*.94-p.z*.34);
   float drift=clouds(blown*float2(.119,.038));
   float channel=clouds(blown*float2(.56,.124)+float2(drift*1.71,drift*.7));
   float driftPhase=blown.x*4.04+drift*12.7+channel*3.6+swirl*.91;
   float amplitude=(1-smoothstep(.12,1.56,fwidth(driftPhase)))*smoothstep(.16,.64,channel);
   float whorl=sin(driftPhase);
   float scour=saturate(.38+1.61*(channel-.53)+.78*(drift-.5));
   float exposed=smoothstep(.18,.74,n.y)*snow;
   float3 rib=float3(.32,0,.91)*cos(driftPhase)*(.18+.19*whorl);
   normal=SafeNormalize(normal+exposed*(rib*amplitude+.18*float3(snowN.x,0,snowN.y)*flakes));
   firn*=lerp(float3(.69,.78,.88),float3(1.08,1.08,1.09),.27+.67*scour);
   firn*=1+amplitude*(.061*whorl-.12*smoothstep(.48,1,-whorl));
   // Shaded, wind-scoured schist faces intermittently break through the snow mantle.
   float mantle=smoothstep(.12,.53,.43*warp+.29*longwave+.28*shelves-.19);
   float bare=smoothstep(.31,.62,i.c.r)*(1-smoothstep(.56,.91,n.y))*(1-ice);
   float exposedFace=(1-smoothstep(.45,.77,n.y))*smoothstep(.16,.6,i.c.r)*_Karakoram;
   snow*=1-.96*max(bare,exposedFace)*(.41+.59*mantle);
   snow*=1-.63*exposedFace*smoothstep(.42,.78,channel+.33*drift);
   rock*=1-.29*exposedFace*seamShadow;
   rock*=lerp(1,.61+.48*stain+.31*depth,bare);
 }
 // Wave trains on the debris-covered Godwin-Austen glacier. Broken seams
 // expose darker, older ice below shallower streaks of windblown snow.
 float2 flow=float2(.8*p.x-.6*p.z,.6*p.x+.8*p.z);
 float scourBand=clouds(flow*float2(.071,.026)+longwave*.89);
 float2 threadUV=flow*float2(.27,.072)+float2(scourBand*1.53,wind*.21);
 float thread=clouds(threadUV);
 float fineCut=abs(clouds(flow*float2(.117,.36)+scourBand*.92+thread*.43+grains*.041)-.51);
 float crackSize=max(.0002,fwidth(fineCut));
 float crack=(1-smoothstep(.003,.012+crackSize,fineCut))*.026/(.026+crackSize);
 float toe=1-smoothstep(430,733,p.y);
 float patchIce=_Karakoram*toe*smoothstep(.84,.97,n.y)*snow*(1-smoothstep(.19,.48,i.c.r));
 float bareIce=patchIce*smoothstep(.48,.64,.44*thread+.39*scourBand+.24*longwave+.064*(swirl-.5)+.16*(fine-.21));
 float3 exposedIce=lerp(float3(.052,.136,.245),float3(.466,.693,.795),saturate(.14+.55*scourBand+.52*wind-.42*crack));
 exposedIce*=.67+.54*thread+.69*grains+.17*pits;
 firn*=1+patchIce*(.33*(thread-.5)+.18*(scourBand-.5)-.44*crack*smoothstep(.47,.73,thread));
 float scab=saturate(.36+.64*pits+.5*(depth-.48)+.39*(value-.21));
 exposedIce*=.61+.47*scab+.67*grains;
 firn=lerp(firn,exposedIce,bareIce*.93);
 firn*=1+patchIce*(.24*(scab-.63)+.081*(pits-.51))*nearStone;
 normal=SafeNormalize(normal+bareIce*(.42*detail+.24*macro));
 // Alpine gneiss. Project bedding across the full face, then break it
 // with joints at a much steeper angle. Maintain contrast at kilometre scale.
 float massif=_Karakoram*(1-_Serac)*smoothstep(290,570,p.y);
 float2 jointUV=float2(p.x*.79-p.z*.61+.095*p.y,p.y-.29*p.x-.17*p.z);
 float heave=clouds(jointUV*float2(.009,.006));
 float joint=clouds(jointUV*float2(.042,.012)+float2(1.42*heave,.82*longwave));
 float fiss=clouds(jointUV*float2(.092,.043)+float2(1.24*joint,.31*heave));
 float3 bandP=float3(p.x+.164*p.z,p.y+.106*p.z-.27*p.x,p.z-.25*p.x);
 float3 coarse=tri(_CragColor,bandP*float3(.0087,.0141,.0089),w);
 float foldStone=dot(coarse,float3(.39,.45,.16));
 float3 cliff=surfaceSlope(bandP*float3(.0091,.014,.011),w,n);
 float3 face=surfaceSlope(bandP*float3(.039,.057,.043),w,n);
 float3 gneissN=SafeNormalize(lerp(n,facets,.37+.35*_Wall)+cliff*.86+face*1.21+detail*1.28*nearStone);
 float crushed=.28*joint+.19*heave+.22*fiss+.11*longwave+.12*wash+.26*foldStone;
 float splitSlope=lerp(n.y,gneissN.y,.52);
 // Diagonal joints and a second, nearly vertical set of chutes break up
 // horizontal contours on the surveyed cliffs.
 float2 cliffUV=float2(.652*p.x-.745*p.z+p.y*.237,p.y+.51*p.x);
 float spur=clouds(cliffUV*float2(.014,.0047)+float2(heave*1.29,joint*.47));
 float chute=clouds(cliffUV*float2(.063,.019)+float2(spur*2.39+fiss*.47,joint));
 float shelf=clouds(cliffUV*float2(.26,.11)+float2(.72*chute,.41*wash));
 float windSlab=.31*(chute-.5)+.16*(shelf-.5)+.27*(spur-.5);
 splitSlope+=windSlab;
 
 float rift=smoothstep(.36,.68,joint*.52+heave*.38+fiss*.31);
 float deposit=.28*(rift-.5)+.17*(fiss-.48);
 float driftLip=.119*(i.c.b-.38)+.38*(crushed-.497)+.26*(depth-.43)+deposit;
 float shelfSnow=smoothstep(.557,.735,splitSlope+driftLip-.048*_Wall+.163*smoothstep(2140,3340,p.y));
 float dust=smoothstep(.35,.74,gneissN.y)*smoothstep(.53,.71,crushed+.29*(fine-.31));
 float alpineSnow=saturate(shelfSnow+.56*dust*(1-shelfSnow));
 // Wind-scoured seams follow the bedding at the camps and break up long
 // snowfields without exposing rock through vertical blue ice.
 float gully=clouds(jointUV*float2(.032,.113)+.78*joint+.23*driftNoise);
 float rib=clouds(bedding*float2(.094,.49)+.7*rift+.23*depth);
 float flank=_Karakoram*smoothstep(530,870,p.y)*(1-smoothstep(3180,3660,p.y))*(1-_Serac);
 float stripped=smoothstep(.54,.75,.58*gully+.29*rib+.13*crushed+.06*(depth-.49));
 alpineSnow*=1-flank*stripped*(1-smoothstep(.56,.87,n.y))*.93;
 float3 slate=lerp(float3(.027,.038,.06),float3(.147,.158,.174),smoothstep(.29,.71,crushed));
 slate*=clamp(.23+2.65*foldStone+1.43*value+.34*(fiss-.5),.29,1.85);
 slate*=lerp(1,.41+3.4*fine+.42*depth,nearStone);
 slate*=lerp(.52,1.19,smoothstep(.16,.97,cavity.x));
 slate*=lerp(1,.66+1.83*depth-.24*seamShadow,.67*nearStone);
 slate*=lerp(float3(.89,.95,1.05),float3(1.14,1.04,.98),stain);
 float strataCut=abs(clouds(jointUV*float2(.025,.19)+.66*joint+.28*fiss+.13*depth)-.52);
 slate*=.62+.43*smoothstep(.004,.061+fwidth(strataCut),strataCut);
 float mantle=massif*(1-saturate(ice*.94));
 float3 fracturedFirn=firn*(.62+.29*fiss+.16*joint+.18*(pits-.43)+.25*chute+.12*shelf);
 fracturedFirn*=lerp(1,.84+.29*scab+.123*(swirl-.5),nearStone);
 slate*=.61+.36*chute+.39*shelf+.24*value;
 rock=lerp(rock,slate,mantle);
 firn=lerp(firn,fracturedFirn,mantle);
 snow=lerp(snow,alpineSnow,mantle);
 // Fluttering sheets of crushed ice expose coarse faceted stone beneath.
 // Weight rock joints with actual albedo, even when the far-face blend takes over.
 float closeCliff=nearStone*massif*(1-snow)*(1-ice);
 float2 crackAxis=float2(.82*p.x+.44*p.z-.27*p.y,.21*p.x-.77*p.z-.88*p.y);
 float2 rockWarp=float2(swirl+wash*.41,grains-.26+depth*.24+driftNoise*.31);
 float thinSeam=abs(clouds(crackAxis*float2(.92,1.86)+rockWarp*.36+float2(.42*heave,.61*swirl))-.48);
 float rockLedge=1-smoothstep(.009,.048+min(.21,fwidth(thinSeam)),thinSeam);
 float rubble=clouds(crackAxis*float2(4.7,7.9)+rockWarp*1.34);
 float scarification=saturate(.55*warp+.39*driftNoise+.37*grains);
 float lineWeight=rockLedge*smoothstep(.31,.62,scarification);
 rock*=lerp(1,(1-.45*lineWeight)*(.69+.23*wash+.29*rubble+.16*striation),closeCliff);
 rock=lerp(rock,gneiss*(.7+.48*grains+.29*depth),closeCliff*.41);
 float localIce=patchIce*smoothstep(.43,.72,.38*scourBand+.62*thread+.12*(longwave-.5));
 float abrasion=abs(clouds(float2(.21*p.x-.13*p.z,.78*p.z+.32*p.x)+.54*swirl+.26*warp)-.48);
 float stressIce=(1-smoothstep(.025,.065+min(.34,fwidth(abrasion)),abrasion))*localIce*nearStone;
 firn*=1-.24*stressIce;
 firn=lerp(firn,firn*float3(.57,.78,.88),localIce*(.43+.39*swirl));
 float3 albedo=lerp(lerp(rock,firn,snow),glacial,ice);
 if(_Karakoram>.5){
   float2 local=(p.xz-float2(10154.16,1686.92))*float2(.82,1);
   float patch=clouds(p.xz*.081+.82*driftNoise);
   float gravel=(1-smoothstep(32,95,length(local)+29*(longwave-.43)+14*(patch-.5)))*smoothstep(.53,.84,n.y);
   float frostMud=smoothstep(.22,.6,.71*patch-.38*driftNoise+.56*(depth-.32)+.18*ice);
   float coverage=gravel*(1-.9*frostMud)*(1-.92*ice);
   float textureValue=tex2D(_CragColor,p.xz*1.42+float2(.2,.1)*wind).g;
   float3 soil=lerp(float3(.113,.088,.061),float3(.288,.28,.27),patch)*(.46+2.86*fine+1.29*textureValue)*(.33+.76*pits);
   albedo=lerp(albedo,soil,coverage);
   normal=SafeNormalize(lerp(normal,SafeNormalize(n+detail*1.87+macro),coverage));
   snow*=1-coverage;
 }
 if(_Serac>.5){
    // The vertex channels store lip frost, groove exposure and depth within
    // the block. Laminae cut across adjacent splinters in world space.
    float lift=i.c.b;
    float bedY=p.y+.083*p.z-.106*p.x+longwave*1.74+.24*wash;
    float ash=clouds(float2(.044*(p.x+p.z),bedY*.64+grains*.48));
    float chip=saturate(.49+.87*(value-.215)+.47*(pits-.55)+1.63*(fine-.21));
    float3 scar=tri(_CragHeight,p*float3(.09,.044,.086),w);
    float scrape=saturate(scar.r*.82+.62*grains+chip*.53-.14);
    float shine=.48*lift+.33*scrape+.12*ash+.21*chip+.13*(i.c.g-.85)+.16*(wash-.5);
    float3 blueIce=lerp(float3(.017,.088,.164),float3(.223,.509,.667),smoothstep(.31,.91,shine));
    float compressedIce=smoothstep(.46,.86,.52*lift+.28*scrape+.25*chip+.18*ash+.26*(i.c.g-.86));
    blueIce=lerp(blueIce,float3(.68,.788,.852),compressedIce*.78);
    blueIce*=.56+.41*pits+.39*grains+.25*chip+.18*scrape;
    float cap=smoothstep(.38,.87,.65*n.y+.48*i.c.r+.37*(scrape-.5)+.21*(ash-.5)+.27*lift+.29*(chip-.5));
    albedo=lerp(blueIce,firn*(.84+.23*pits+.16*(chip-.5)),cap);
    normal=SafeNormalize(lerp(n,facets,.51)+nearStone*(detail*.81+macro*.49));
    ice=1-cap;snow=cap;
 }
 float fault=max(fracture(p,_Fault0),max(fracture(p,_Fault1),fracture(p,_Fault2)));
 fault*=ice*step(88,p.z)*step(p.z,111);
 float broken=clouds(p.xy*float2(4.5,3.25)+grains*.87)+.31*crystals+.29*vein;
 float frostEdge=pow(saturate(1-abs(.45-fault)*2),2)*ice;
 float3 shards=lerp(float3(.036,.111,.189),float3(.66,.82,.93),smoothstep(.63,.79,broken));
 albedo=lerp(albedo,shards,fault*.98);
 albedo+=frostEdge*(.15+.26*vein);
 normal=SafeNormalize(lerp(normal,dn+nearStone*(.43*detail+.28*macro),ice*.95*(1-_Serac))+float3(1e-5,0,0));
 // The microrelief is a pair of tiled metric height derivatives. Bend
 // the long snow waves across the slope and layer finer grains on top.
 float nearField=(1-smoothstep(24,116,d))*_Karakoram*(1-_Serac);
 float2 crossWind=float2(.798*p.x+.602*p.z,-.602*p.x+.798*p.z);
 float2 snowUV=crossWind*float2(.077,.164)+float2(.126*longwave+.04*thread,.145*scourBand+.027*swirl);
 float4 driftMap=tex2D(_WindCrust,snowUV);
 float4 fineDrift=tex2D(_WindCrust,crossWind*float2(.389,.283)+.16*thread);
 float4 screeMap=tex2D(_Moraine,p.xz/1.86+float2(.22*scourBand,.17*thread));
 float4 silt=tex2D(_Moraine,float2(.69*p.x-.72*p.z,.72*p.x+.69*p.z)*1.137);
 float snowFloor=smoothstep(.51,.88,n.y)*saturate(snow+.76*ice);
 float onRock=(1-smoothstep(.19,.61,snow+ice))*(1-smoothstep(61,176,p.y));
 float fresh=nearField*snowFloor;
 float scrapeIce=saturate(.21+.97*bareIce+.52*ice+.84*(.51-driftMap.b));
 float crackCoverage=smoothstep(.435,.616,.64*thread+.24*scourBand+.12*driftMap.b);
 float fractureMask=driftMap.a*scrapeIce*crackCoverage*(.25+.68*fineDrift.b);
 float gravelSize=smoothstep(.29,.73,.49*thread+.31*grains+.24*swirl);
 float2 driftSlope=(driftMap.rg-.5)*1.94+(fineDrift.rg-.5)*.67;
 float3 driftN=float3(.798*driftSlope.x-.602*driftSlope.y,0,.602*driftSlope.x+.798*driftSlope.y);
 float3 slateN=float3(screeMap.r-.5,0,screeMap.g-.5)+.42*float3(silt.r-.5,0,silt.g-.5);
 float3 relief=lerp(driftN,slateN*1.52,onRock);
 // Scoured snow ridges lie across the fall line on the upper slopes.
 // Use a second, world-height projection here so steep walls do not stretch.
 float slopeRange=nearField*smoothstep(148,510,p.y)*(1-smoothstep(.86,.985,n.y));
 float2 windBed=float2(p.x*.047+p.z*.088,p.y*.38+.071*p.x-.047*p.z);
 float4 scoured=tex2D(_WindCrust,windBed+float2(.031*thread,.128*scourBand));
 float strataFine=clouds(float2(.66*p.x-.52*p.z,.103*p.y)+.41*swirl);
 float facetStone=smoothstep(.38,.64,.54*strataFine+.22*thread+.32*scoured.b);
 float cliffSnow=saturate(.3+snow*.69);
 float wear=slopeRange*(1-smoothstep(.67,.994,n.y));
 float3 strataSlope=float3(scoured.r-.5,scoured.g-.5,-.43*(scoured.r-.5));
 float3 slopeDetail=normal+(.81*strataSlope+(1-cliffSnow)*.8*detail)*slopeRange;
 normal=SafeNormalize(slopeDetail);
 albedo*=1+slopeRange*(.41*(scoured.b-.5)+.24*(strataFine-.49)+.23*(facetStone-.51));
 albedo=lerp(albedo,albedo*float3(.44,.61,.76),wear*(1-facetStone)*.34*cliffSnow);
 float crustShade=.60*(driftMap.b-.5)+.23*(fineDrift.b-.5)+.38*driftSlope.x;
 float granular=lerp(.69*(silt.b-.48)-.28*silt.a,.83*(screeMap.b-.48)-.29*screeMap.a,gravelSize)+.16*(swirl-.5);
 albedo=lerp(albedo,albedo*float3(.17,.46,.66),fresh*fractureMask*.97);
 albedo*=1+nearField*lerp((crustShade+.133*(thread-.51)+.079*(driftMap.b-.5))*snowFloor,granular*1.31,onRock);
 float glint=pow(saturate(dot(SafeNormalize(n+driftN*.79),SafeNormalize(eye+_MainLightPosition.xyz))),18);
 albedo+=float3(.074,.135,.162)*fresh*glint*scrapeIce;
 float3 plateNormal=SafeNormalize(lerp(normal,gneissN,1-.74*alpineSnow));
 normal=SafeNormalize(lerp(normal,plateNormal,mantle));
 normal=SafeNormalize(normal+relief*nearField*smoothstep(.43,.9,n.y)*.84);
 // Folded layers and blue absorption track the wall of the actual slot.
 float splitDepth=1-saturate(i.c.a);
 float cutMask=_Rift*smoothstep(.078,.76,i.c.g+.19*(1-n.y));
 float frozenBand=p.y+.104*p.x+.083*p.z+.17*sin(.41*p.x)+.106*thread+.135*swirl+.038*striation;
 float glassFilm=.5+.5*sin(frozenBand*12.4+.38*sin(frozenBand*8.4));
 float washBand=clouds(float2(.51*p.x,.23*frozenBand));
 float verticalCut=clouds(float2(p.x*3.91+.21*p.y+.32*washBand,.19*p.y));
 float frozenVein=1-smoothstep(.038,.12+min(.3,fwidth(frozenBand)),abs(frac(frozenBand*1.29+.17*washBand)-.5));
 float blueLayer=saturate(.24+.28*washBand+.32*verticalCut+.072*glassFilm+.125*frozenVein+.25*(grains-.48));
 float3 cleft=lerp(float3(.008,.071,.165),float3(.265,.592,.731),blueLayer);
 cleft=lerp(cleft,float3(.016,.067,.166),smoothstep(.12,.93,splitDepth));
 cleft*=.85+.32*verticalCut+.32*(thread-.5);
 albedo=lerp(albedo,cleft,cutMask);
 normal=SafeNormalize(lerp(normal,n+detail*.54+float3(.27*(verticalCut-.5),.088*glassFilm,0),cutMask));
 // Folds aligned with the glacial trough. Separate dark debris trains,
 // translucent wind-stripped plates and windward islands of white neve.
 float2 rel=p.xz-_VaultCenter.xz;
 float2 streamUV=float2(rel.x*.84+rel.y*.54,rel.x*-.54+rel.y*.84);
 float bend=clouds(streamUV*float2(.004,.009))-.5;
 float2 runnels=streamUV+float2(0,38*bend+4*(scourBand-.5)+1.18*longwave);
 float sand=clouds(runnels*float2(.0037,.035));
 float coarseIce=clouds(runnels*float2(.009,.041)+.32*thread);
 float bed=smoothstep(.56,.92,n.y)*_Karakoram*(1-_Serac)*(1-_Rift)*(1-smoothstep(380,710,p.y));
 bed*=smoothstep(39,71,length(p.xz-float2(10154.16,1686.92)));
 float tunnel=(1-smoothstep(7,25,length(rel*float2(.83,1))))*bed;
 float vicinity=1-smoothstep(55,113,d);
 float rubbleFlow=smoothstep(.51,.69,sand+.21*(driftMap.b-.51)+.14*(swirl-.5)+.21*(screeMap.b-.5));
 float moraine=bed*rubbleFlow*(1-tunnel)*smoothstep(25,154,length(rel));
 float2 plates=runnels*float2(.074,.115)+float2(.029,-.013)*thread;
 float2 incidence=eye.xz/(.54+abs(eye.y));
 float4 inclusions=tex2D(_BlueIce,plates+.009*incidence);
 float4 glaze=tex2D(_BlueIce,plates);
 float4 lace=tex2D(_BlueIce,mul(float2x2(.67,.74,-.74,.67),plates)*2.13);
 float siltRibbon=saturate(.34*sand+.52*glaze.a+.14*scourBand);
 float melt=saturate(.39*coarseIce+.34*thread+.19*glaze.a+.16*scourBand+.13*(silt.b-.52)+.12*(swirl-.5));
 float pan=bed*smoothstep(.41,.64,melt+.21*tunnel)*(1-moraine);
 float3 plate_mineral=lerp(float3(.086,.063,.051),float3(.283,.268,.244),saturate(.62*stain+.34*wash+.45*depth));
 plate_mineral*=.26+.93*clamp(screeMap.b*1.41-screeMap.a*.9,.04,1)+.55*grains;
 albedo=lerp(albedo,plate_mineral,moraine*(.74+.25*vicinity));
 normal=SafeNormalize(normal+moraine*(slateN*1.63+detail*.56)*vicinity);
 float3 lake=lerp(float3(.019,.105,.162),float3(.155,.431,.523),saturate(.62*siltRibbon+.16*driftMap.b+.14*wind+.14*longwave));
 lake*=.55+.48*glaze.a+.31*grains+.22*thread;
 lake*=1-.61*inclusions.r*vicinity;
 float iceGap=smoothstep(.345,.635,.47*glaze.a+.28*thread+.25*coarseIce);
 float fissures=(glaze.r+.52*glaze.g+.42*lace.g)*(.19+.81*iceGap)+.23*inclusions.b;
 lake+=float3(.358,.516,.612)*saturate(fissures)*vicinity;
 float loam=(1-smoothstep(.18,.36,siltRibbon));
 lake=lerp(lake,plate_mineral,.42*loam);
 albedo=lerp(albedo,lake,.89*pan);
 albedo+=float3(.21,.25,.26)*bed*(.16+.31*pan)*vicinity*max(0,fissures-.12);
 normal=SafeNormalize(lerp(normal,n+driftN*.21+detail*.112,pan*.91));
 float3 faultUV=float3(p.x*.91-p.z*.42,p.y+.092*p.x+.07*p.z,p.x*.42+p.z*.91);
 float2 section=float2(faultUV.x+.42*faultUV.z,faultUV.y+thread*.18+.28*wash+.05*grains);
 float4 splinter=tex2D(_BlueIce,section*float2(.095,.056));
 float4 chips=tex2D(_BlueIce,p.zy*float2(.039,.14)+float2(.15,.16)*p.x*.12);
 float opticalIce=saturate(_Serac*(1-.93*snow)+cutMask*.67);
 float shear=.5+.5*sin(section.y*5.37+2.64*sin(section.y*1.76)+4.55*splinter.a+.83*swirl+1.27*sin(faultUV.x*.49));
 float compression=smoothstep(.52,.87,.34*shear+.43*splinter.a+.28*coarseIce+.18*chips.a);
 float3 clearIce=lerp(float3(.013,.041,.091),float3(.172,.39,.472),saturate(.46*compression+.18*shear+.21*wash+.41*i.c.b+.15*swirl));
 clearIce*=.58+.61*chips.a+.33*glaze.a+.18*swirl;
 float veinGap=smoothstep(.37,.68,.42*chips.a+.29*wash+.29*swirl);
 clearIce+=float3(.39,.49,.51)*saturate(splinter.r+.58*chips.r+.57*splinter.g+.27*splinter.b)*vicinity*(.25+.75*veinGap);
 float chipside=clouds(section*float2(1.81,.29)+.75*splinter.a+.27*wash);
 float faults=abs(clouds(section*float2(.57,.126)+.13*chipside+.29*swirl)-.47);
 float cutgrain=(1-smoothstep(.017,.071+min(.12,fwidth(faults)),faults))*smoothstep(.29,.57,.5*chipside+.32*wind+.24*wash);
 clearIce*=.53+.33*splinter.a+.19*wind+.15*grains+.31*chipside-.31*cutgrain*vicinity;
 clearIce=lerp(clearIce,float3(.461,.668,.739),.34*smoothstep(.59,.79,.44*chipside+.42*shear+.29*chips.b+.12*swirl)*vicinity);
 normal=SafeNormalize(normal+opticalIce*vicinity*(.47*detail+.26*macro+.12*cutgrain*cliff));
 float dirtVein=smoothstep(.62,.78,sand*.43+splinter.a*.37+chips.a*.33+.16*shear);
 clearIce=lerp(clearIce,float3(.136,.146,.155),dirtVein*(1-_Vault)*.43);
 albedo=lerp(albedo,clearIce,opticalIce*(.49+.44*_Vault));
 float roof=_Vault*smoothstep(-.12,.89,-n.y);
 albedo*=1-.42*roof;
 Light sun=GetMainLight(TransformWorldToShadowCoord(p));
 float shadow=lerp(sun.shadowAttenuation,1,smoothstep(96,135,d));
 float nl=saturate(dot(normal,sun.direction));
 float3 warm=sun.color*.78;
 float3 bounce=lerp(float3(.136,.191,.278),float3(.336,.490,.734),saturate(.45+n.y*.58));
 float sunward=pow(saturate(dot(-eye,sun.direction)),8);
 float bankLight=smoothstep(40,510,d);
 float veilShadow=clouds(p.xz*.009+p.y*.003-_SnowFlow.xz*.0032);
 warm*=lerp(1,.49+.59*smoothstep(.16,.69,veilShadow),bankLight);
 if(_Karakoram>.5){
    float2 geo=(p.xz-_SurveyBounds.xy)/max(abs(_SurveyBounds.zw),.0001);
    float4 arc=tex2D(_Ridgelines,geo);
    float az=abs(sun.direction.x);
    float hTan=2*lerp(arc.g,sun.direction.x<0?arc.b:arc.r,smoothstep(.08,.78,az));
    float grade=sun.direction.y/max(.04,length(sun.direction.xz));
    float inside=smoothstep(0,.014,min(min(geo.x,geo.y),min(1-geo.x,1-geo.y)));
    float sunlit=smoothstep(hTan-.046,hTan+.054,grade+.034*(weather-.29));
    shadow*=lerp(1,.105+.895*sunlit,inside);
    bounce*=lerp(float3(1,1,1),lerp(float3(.48,.61,.78),float3(1.07,1.04,1.0),arc.a),inside);
    bounce*=lerp(float3(.85,.96,1.035),float3(1,1,1),shadow);
    float scree=smoothstep(.49,.81,rockMass*1.8+.42*strata+.21*longwave);
    albedo*=lerp(.76,1.07,.52*scree+.48*arc.a);
    float2 foldUV=float2(p.x*.021+p.z*.019,p.y*.0039);
    float spine=clouds(foldUV+longwave*.28);
    float furrow=smoothstep(.37,.62,spine);
    albedo*=lerp(1,.64+.62*furrow,smoothstep(96,740,d)*(1-smoothstep(.28,.84,n.y)));
 }
 // Warm first light on the exposed headwalls. Keep the glacier floor
 // colder wherever the nearby horizon still occludes direct sunlight.
 float dawn=_Karakoram*(1-smoothstep(.27,.51,sun.direction.y))*(1-_Storm)*(1-_PolarNight);
 float alpenglow=dawn*smoothstep(360,1650,p.y)*smoothstep(.02,.72,nl);
 warm*=1+.25*massif;
 warm=lerp(warm,warm*float3(1.29,.856,.63),dawn*.82);
 bounce*=lerp(float3(1,1,1),float3(1.45,.88,.74),alpenglow);
 float footing=0;
 if(_Karakoram>.5&&_Serac<.5){
    float2 basin=(p.xz-_IceBounds.xy)/max(1,_IceBounds.zw);
    footing=tex2D(_IceContact,basin).r;
    bounce*=1-.78*footing;shadow*=1-.79*footing;
 }
 bounce*=lerp(float3(1,1,1),float3(.72,.85,1.1),massif);
 // A moving break in the clouds brightens a patch of glacier and
 // exposes the ripples even when the low sun is behind a ridge.
 float penumbra=clouds(p.xz*float2(.016,.028)+longwave*.36-_SnowFlow.xz*.012);
 float opening=smoothstep(.32,.68,.52*veilShadow+.48*penumbra);
 float relight=_Karakoram*smoothstep(8,30,d)*(1-smoothstep(850,1570,d));
 warm*=1-relight*(1-opening)*(.34+.22*_Storm);
 bounce*=1+relight*(opening-.56)*(.22+.19*_Storm);
 float3 rgb=albedo*(bounce*(1-_Gloom*.65)+warm*nl*shadow);
 // Skylight and internal scattering remain visible on a shaded ice wall.
 if(_Serac>.5){
    float wrap=saturate(.39+.61*dot(normal,sun.direction));
    rgb+=albedo*(.12+.42*wrap)*(.62+.38*i.c.b)*(1-.81*_Storm);
    rgb+=float3(.035,.112,.138)*ice*pow(i.c.b,3)*(.27+.73*wrap);
 }
 float glancing=pow(1-saturate(dot(eye,normal)),3);
 float3 reflected=reflect(-eye,normal);
 float skylight=smoothstep(.06,.57,reflected.y+.094*sin(13*reflected.x)+.068*cos(31*reflected.z));
 rgb+=pan*(.059+.42*glancing)*lerp(float3(.08,.15,.24),float3(.478,.629,.807),skylight)*(1-.69*_Storm);
 rgb+=opticalIce*(.022+.057*glancing)*float3(.21,.73,1)*(.3+.7*compression);
 rgb+=roof*float3(.003,.032,.061)*(.5+.41*shear+.51*chips.r);
 // Blue interreflection beneath the vault and a sunlit rim at either mouth.
 float2 vaultXY=float2(.788*rel.x-.616*rel.y,.616*rel.x+.788*rel.y);
 float shadeVault=(1-smoothstep(3.8,10.9,abs(vaultXY.y)))*(1-smoothstep(5,13,abs(vaultXY.x)));
 rgb*=lerp(float3(1,1,1),float3(.39,.79,.975),shadeVault*saturate(bed+opticalIce));
 rgb+=float3(.005,.083,.102)*tunnel*(1-shadeVault)*(.31+.62*glancing);
 rgb*=1+bareIce*.11;
 float grainLight=dot(float3(.61,.45,-.57),normal);
 rgb*=1+.39*(grainLight-.375)*nearStone*_Karakoram;
 rgb*=1+.59*massif*(grainLight-.3);
 float veil=smoothstep(.13,.8,altitude)*smoothstep(.17,.84,n.y)*far;
 float snowLight=pow(saturate(dot(-eye,sun.direction)),5);
 rgb+=snow*(.032+snowLight*.13)*float3(.81,.89,1)*shadow*(1-_Gloom);
 rgb*=lerp(1,.81+weather*.53+.52*nl,veil);
 float fres=pow(1-saturate(dot(normal,eye)),4);
 rgb+=ice*(.051+.054*fres)*float3(.36,.71,.96);
 rgb+=pow(saturate(dot(normal,SafeNormalize(eye+sun.direction))),lerp(26,77,ice))*(.031+.218*ice)*shadow*nl;
 rgb+=bareIce*.059*float3(.35,.76,.96)*(.35+fres);
 float glitter=hash(floor(p.xz*410));
 rgb+=smoothstep(.996,1,glitter)*snow*flakes*nl*.094;
 rgb+=cutMask*(1-splitDepth)*float3(.016,.079,.129)*(.51+blueLayer);
 rgb*=lerp(1,1-.48*splitDepth,cutMask);
 rgb*=i.c.a*ao(p,_PlayerAt)*ao(p,_GuestAt);
 if(_Karakoram>.5&&d<14){
    float3 b0=(p-_BootL.xyz)*float3(4.7,5.8,3.9);
    float3 b1=(p-_BootR.xyz)*float3(4.7,5.8,3.9);
    rgb*=1-.57*max(exp(-dot(b0,b0))*_BootL.w,exp(-dot(b1,b1))*_BootR.w);
 }
 if(d<48 && (_Karakoram>.5 || p.z<25 || p.z>142 && p.z<175)){
   [loop]for(int k=0;k<_ShelterCount;k++){
      float4 tent=_Shelter[k];
      float2 offset=(p.xz-tent.xy)/max(abs(tent.zw),.0001);
      float dist2=dot(offset,offset);
      float ground=saturate(1-abs(p.y-_ShelterHeight[k].x)*1.1)*saturate(n.y);
      rgb*=1-.51*ground*(1-smoothstep(.59,1.73,dist2));
      rgb+=float3(.134,.052,.012)*_Gloom*ground*(1-smoothstep(.19,2.24,dist2));
   }
   [unroll]for(int j=0;j<3;j++){
      float4 supply=_Supplies[j];
      if(dot(supply.zw,supply.zw)<.01)continue;
      float2 delta=p.xz-supply.xy;
      float2 local=float2(dot(delta,supply.zw),dot(delta,float2(-supply.w,supply.z)));
      float2 edge=max(abs(local)-float2(1.66,.22),0);
      rgb*=1-.63*exp(-dot(edge,edge)*5.7);
   }
 }
 rgb*=lerp(ao(p,_PlayerAt+float3(0,.97,0)),1,smoothstep(.4,.87,n.y));
 float3 beam=p-_LampAt;
 float cone=dot(SafeNormalize(beam),_LampDir);
 float focus=smoothstep(.928,.995,cone)+.32*smoothstep(.81,.988,cone);
 float3 headlamp=albedo*float3(1,.815,.604)*_Lamp*focus*1.43/(1+.041*dot(beam,beam));
 float bankDensity=clouds(p.xz*.014-_SnowFlow.xz*.021+float2(.015,.02)*p.y);
 float puff=lerp(.72,1.32,bankDensity)*(.68+.55*_SpindriftPulse);
 float airPath=lerp(d,max(0,d-5.5)*smoothstep(1,15,d),_Karakoram);
 float haze=1-exp(-airPath*lerp(lerp(.000134,.000018,_Karakoram),lerp(.048,.026*puff,_Karakoram),_Storm*_Storm));
 float low=(1-smoothstep(-128,214,p.y))*(1-.89*_Karakoram);
 float mist=smoothstep(52,570,d)*low*(.4+.38*clouds(p.xz*.004+_Time.y*.008));
 mist+=saturate((1-mist)*(1-smoothstep(-27,5,p.y))*smoothstep(4,34,d)*(.47+.54*clouds(p.xz*.073+_Time.y*.023)));
 float3 air=lerp(float3(.325,.498,.736),float3(.362,.361,.524),_Gloom);
 mist+=smoothstep(90,315,d)*.16*exp(-abs(p.y-51)*.013)*(.44+longwave);
 float aerial=1-exp(-d*lerp(.00082,.000089,_Karakoram));
 float3 radiance=lerp(float3(.33,.46,.657),float3(1,.54,.203),sunward);
 rgb=lerp(rgb,radiance,aerial*.21*(1-.62*_Gloom));
 float rim=pow(1-saturate(dot(n,eye)),3);
 rgb+=float3(1,.655,.348)*sunward*(.057+.059*rim)*smoothstep(9,169,d)*(1-_Storm);
 rgb=lerp(rgb,air,saturate(mist));
 float3 squall=lerp(float3(.292,.391,.526),float3(.652,.725,.777),saturate(.12+.67*bankDensity+.22*sunward));
 rgb=lerp(rgb,lerp(air,squall,_Storm),haze);
 
 if(_Karakoram>.5)rgb=ShelfLight(rgb,-eye,d,sun.direction,_Gloom,_Storm);
 rgb*=lerp(float3(1,1,1),float3(.049,.094,.173),_PolarNight);
 rgb+=headlamp*(1-haze);
 float3 redBeam=p-_RadioAt.xyz;
 rgb+=_Karakoram*_RadioAt.w*float3(.35,.024,.003)*exp(-1.18*dot(redBeam,redBeam))*(1-haze);
 float3 grounded=(p-_PlayerAt)*float3(1.64,4,1.48);
 rgb*=1-.31*exp(-dot(grounded,grounded))*saturate(n.y);
 if(!all(isfinite(rgb)))rgb=float3(.24,.33,.45);
 rgb=clamp(rgb,0,12);
 // Preserve colour ratios in diffuse highlights, gently roll off ice and sun.
 float peak=max(rgb.r,max(rgb.g,rgb.b));
 float excess=max(0,peak-.385);
 rgb*=(min(peak,.385)+.458*excess/(.458+excess))/max(.00001,peak);
 rgb*=1-_GlacierFilter*smoothstep(.084,.54,peak)*float3(.458,.417,.372);
 return half4(saturate(rgb),1);
 }
 ENDHLSL
 }
 Pass {
 Name "MountainDepth"
 Tags{"LightMode"="DepthOnly"}
 ZWrite On ColorMask R Cull Off
 HLSLPROGRAM
 #pragma vertex vertDepth
 #pragma fragment fragDepth
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 vertDepth(float4 p:POSITION):SV_POSITION{return TransformObjectToHClip(p.xyz);}
 float fragDepth(float4 p:SV_POSITION):SV_Target{return p.z;}
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 }
}
