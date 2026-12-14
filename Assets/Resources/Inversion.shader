Shader "Summit/Inversion" {
 Properties { _Density("Condensation",3D)="white"{} }
 SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-80" "RenderType"="Transparent"}
 Pass{
 ZWrite Off ZTest LEqual Cull Off Blend One OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
 struct V{float4 pos:SV_POSITION;float3 ray:TEXCOORD0;};
 V vert(float4 vertex:POSITION){
    V v;float3 p=TransformObjectToWorld(vertex.xyz);
    v.pos=TransformWorldToHClip(p);v.ray=p-_WorldSpaceCameraPos;return v;
 }
 sampler3D _Density;
 float3 _WinterSun;
 float _Gloom,_Storm,_PolarNight,_Rime;
 float noise(float3 pt){
    return tex3Dlod(_Density,float4(pt,0)).r;
 }
 float vapor(float3 p){
    float3 u=p*float3(.000117,.00021,.000125);
    return .494*noise(u)+.263*noise(u*2.31+.37)+.15*noise(u*5.73+.24)+.093*noise(u*13.9);
 }
 half4 frag(V v,out float depth:SV_Depth):SV_Target{
    float2 uv=v.pos.xy/_ScaledScreenParams.xy;
    float3 rd=normalize(v.ray),o=_WorldSpaceCameraPos;
    depth=UNITY_RAW_FAR_CLIP_VALUE;
    float dist=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams)*length(v.ray);
    float horizon=smoothstep(58,314,o.y);
    float sun=saturate(dot(rd,_WinterSun));
    float glare=pow(sun,53)*.029+pow(sun,8)*.011;
    float3 light=float3(1,.656,.317);
    float3 halo=light*glare*smoothstep(45,530,dist)*(1-_Storm);
    float2 edge=abs(uv*2-1);
    float frost=0;
    if(_Rime>.01){
        float r=length(edge);
        float wisps=noise(float3(uv*float2(.71,1.17),.45))+.53*noise(float3(uv*2.64,.11));
        frost=smoothstep(1.15-.48*_Rime,1.51-.33*_Rime,r+.37*(wisps-.67))*_Rime*.87;
    }
    float3 rim=frost*float3(.64,.8,.92)*(1-.86*_PolarNight);
    if(dist<22||_Storm>.98)return half4(rim,frost);
    // Lift a lower deck over the glaciers seen from the Abruzzi ridge. Instances
    // of the density field remain fixed in the valley while the eye moves.
    float alpine=smoothstep(996,1950,o.y);
    float baseY=lerp(lerp(-93,188,horizon),1240,alpine);
    float thick=lerp(89,232,alpine);
    float high=baseY+thick,low=baseY-1.23*thick;
    float slope=abs(rd.y)<.0001?.0001:rd.y;
    float a=(low-o.y)/slope,b=(high-o.y)/slope;
    float begin=max(20,min(a,b)),end=min(min(dist,lerp(2900,13800,alpine)),max(a,b));
    if(end<=begin)return half4(rim+halo*(1-_PolarNight),frost);
    float stepSize=(end-begin)/30;
    float jitter=frac(52.982*frac(dot(floor(v.pos.xy),float2(.06711056,.00583715))));
    float3 lightSum=0;
    float trans=1,front=end;
    float3 drift=float3(-_Time.y*2.46,0,_Time.y*.56);
    float3 white=lerp(float3(.93,.906,.816),float3(1,.42,.19),_Gloom);
    float3 blue=lerp(float3(.19,.285,.446),float3(.109,.11,.21),_Gloom);
    [loop]for(int t=0;t<30;t++){
       float d=begin+stepSize*(t+.415+.17*jitter);
       float3 p=o+rd*d+drift;
       float h=(p.y-baseY)/thick;
       float blanket=vapor(p*lerp(1,.51,alpine));
       float breaks=noise(p*float3(.000021,.000053,.000023));
       float field=blanket-.435-h*.34-.15*h*h+alpine*(.19*breaks-.073);
       float c=saturate(field*5.7)*smoothstep(27,162,d)*smoothstep(-1.22,-.7,h);
       if(c<=.004)continue;
       if(trans>.923)front=d;
       float shade=noise((p+_WinterSun*49)*float3(.000117,.00021,.000125));
       float l=saturate(.52+.42*h+.88*(blanket-shade)-.83*field+.18*sun);
       float3 lighting=lerp(blue,white,l)+light*pow(sun,6)*.076;
       float alpha=1-exp(-c*stepSize*lerp(.024,.008,alpine));
       lighting=lerp(lighting,float3(.294,.451,.692),.43*alpine*smoothstep(500,11500,d));
       lightSum+=trans*alpha*lighting;
       trans*=1-alpha;
       if(trans<.012)break;
    }
    float amount=lerp(.38,.81,horizon)*(1-_Storm)*(1-.14*alpine);
    float4 projected=TransformWorldToHClip(o+rd*front);
    depth=saturate(projected.z/max(.00001,projected.w));
    if(!all(isfinite(lightSum))||!isfinite(trans))return half4(0,0,0,0);
    return half4(rim+(halo+lightSum*amount)*(1-.922*_PolarNight)*(1-frost),frost+(1-trans)*amount*(1-frost));
 }
 ENDHLSL
 }
 }
}
