#ifndef SUMMIT_KAMM_INCLUDED
#define SUMMIT_KAMM_INCLUDED
// World-space optical depth through one broken layer. The same interval
// is clipped by the distance to a slope, or left open for the sky pass.
TEXTURE3D(_CirrusField);
SAMPLER(sampler_CirrusField);
float4 _CloudShelf; // base, vertical extent, erosion, extinction
float3 _ShelfAdvection;
float2 ShelfNoise(float3 uv){
 return SAMPLE_TEXTURE3D_LOD(_CirrusField,sampler_CirrusField,uv,0).rg;
}
float3 ShelfLight(float3 incoming,float3 ray,float distanceToSurface,float3 lightDir,float twilight,float storm){
 float3 result=incoming;
 if(_CloudShelf.w>0 && distanceToSurface>=75 && storm<=.89){
 float3 o=_WorldSpaceCameraPos;
 float vy=abs(ray.y)<.0001?.0001:ray.y;
 float2 interval=(_CloudShelf.x+float2(0,_CloudShelf.y)-o.y)/vy;
 float begin=max(68,min(interval.x,interval.y));
 float finish=min(min(max(interval.x,interval.y),distanceToSurface),10100);
 if(finish>begin){
 float stepSize=(finish-begin)/18;
 float3 q=(o-_ShelfAdvection+ray*(begin+.5*stepSize))*float3(.00025,.00066,.00029);
 float3 increment=ray*float3(.00025,.00066,.00029)*stepSize;
 float h=(o.y+ray.y*(begin+.5*stepSize)-_CloudShelf.x)/_CloudShelf.y;
 float dh=ray.y*stepSize/_CloudShelf.y;
 float extinction=stepSize*_CloudShelf.w;
 float optical=0,illuminated=0;
 float3 offset=lightDir*float3(.026,.052,.027);
 [loop]for(int j=0;j<18;j++){
    float2 vapor=ShelfNoise(q);
    float edge=1-abs(2*h-1);
    float layer=vapor.x*.81+vapor.y*.19+.35*edge-_CloudShelf.z;
    [branch]if(layer>-.052){
       float2 erosion=ShelfNoise(q*3.13+float3(.23,.71,.35));
       float density=smoothstep(.002,.246,layer+.17*(erosion.y-.53))*smoothstep(.0,.23,edge);
       float shadow=ShelfNoise(q+offset).x;
       float wt=density*min(extinction,1.23);
       float direct=saturate(.23+.64*h+(vapor.x-shadow)*1.65+.31*(erosion.x-.5));
       illuminated+=direct*wt;
       optical+=wt;
    }
    q+=increment;h+=dh;
 }
 float bright=illuminated/max(.0001,optical);
 float phase=pow(saturate(dot(ray,lightDir)),6);
 float3 shade=lerp(float3(.158,.238,.36),float3(.158,.153,.262),twilight);
 float3 sunlit=lerp(float3(.754,.823,.878),float3(.92,.474,.277),twilight);
 float3 scatt=lerp(shade,sunlit,saturate(bright+.27*phase))*(.883+.158*bright);
 float weight=(1-exp(-optical))*(1-.91*smoothstep(.1,.9,storm));
 result=lerp(incoming,scatt,weight);
 }
 }
 return result;
}
#endif
