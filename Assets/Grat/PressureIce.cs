using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    // Broken, tilted slabs from lateral compression. The survey surface remains
    // continuous underneath. All exposed faces use the same mesh for contact.
    public readonly List<Vector3> cornices=new();
    sealed class IceMesh {
        public readonly List<Vector3> points=new();
        public readonly List<Color32> color=new();
        public readonly List<int> faces=new();
        public void Tri(int i,int j,int k){faces.Add(i);faces.Add(j);faces.Add(k);}
    }
    // Soft skylight loss around the base and on the shaded side of each
    // formation, in metres. The far shadow atlas only covers the nearby icefall.
    const int IceW=4608,IceH=3584;
    const float IceX0=9280,IceZ0=1400;
    void PressureIce(){
        var saved=Random.state;
        Random.InitState(91371);
        var skin=new Material(surface){name="Verdichtetes Gletschereis"};
        skin.SetFloat("_Serac",1);skin.SetInt("_ShelterCount",0);
        int count=0;
        var shadow=new byte[IceW*IceH];
        void Contact(float x,float z,float a,float b,float h,float angle){
            x-=IceX0;z-=IceZ0;
            float c=Cos(angle),s=Sin(angle),spread=1.92f*Max(a,b)+2;
            float w=1/(a*1.28f+.85f),l=1/(b*1.28f+.85f),shade=Min(1,h*.34f+.13f);
            for(int j=Max(0,(int)(z-spread));j<Min(IceH,z+spread);j++){
                for(int i=Max(0,(int)(x-spread));i<Min(IceW,x+spread);i++){
                    float u=(i+.5f-x),v=(j+.5f-z);
                    float t=(u*c-v*s)*w,k=(u*s+v*c)*l;
                    float f=Clamp01(1-(t*t+k*k)*.68f);
                    int id=j*IceW+i;
                    shadow[id]=(byte)Max(shadow[id],RoundToInt(255*shade*f*f));
                }
            }
        }
        var parts=new Dictionary<Vector2Int,IceMesh>();
        var home=sites[0];
        var vaultOrigin=P(10216.5f,1786.7f);
        var toVault=Quaternion.Inverse(vaultFrame);
        bool Clear(Vector3 center,float rad){
            if(ClosestSite(center,rad+47)>=0||Normal(center.x,center.z,5).y<.79f)return false;
            // Leave both lips and the landing area at the ends of each crack free.
            foreach(var f in fractures){
                var m=f.Middle;
                if(Abs(m.z-center.z)<rad+9&&Abs(m.x-center.x)<rad+f.cells*dx/(2*Sub)+6)return false;
            }
            // Maintain short passing gaps in the main trough. Smaller pieces
            // of blue ice and moraine still lie on both sides of a gap.
            if(rad>1.4f){
                float x=center.x;
                float thalweg=x<11060?1723+.372f*(x-home.x):x<11990?2060+.785f*(x-11060):x<12729?2790+1.299f*(x-11990):3750+1.42f*(x-12729);
                if(x>home.x+62&&x<13240&&Abs(center.z-thalweg)<(x<11060?1.14f:1.72f)*(rad+7.6f))return false;
            }
            return true;
        }
        void Slab(Vector3 loc,float a,float b,float h,float angle){
            if(!Clear(loc,1.3f*Max(a,b)))return;
            // Keep a break in the interlocking slabs above the transverse
            // fracture. Previously two toes met and trapped the player here.
            float radius=1.6f*Max(a,b);
            bool pinch=Abs(loc.x-12548)<22+radius&&Abs(loc.z-3564)<31+radius;
            if(pinch)loc=P(loc.x-66-radius,loc.z+19);
            var key=new Vector2Int(FloorToInt(loc.x/215),FloorToInt(loc.z/215));
            if(!parts.TryGetValue(key,out var mesh))parts.Add(key,mesh=new IceMesh());

            int begin=mesh.points.Count;
            bool small=h<3;
            // Preserve the seeded distribution. Each pressure zone has its
            // own shear, weathering and fracture profile, not a rescaled cone.
            float field=Sin(loc.x*.013f+loc.z*.007f)+.7f*Cos(loc.z*.023f);
            float blade=small?0:Ease(.13f,1.05f,field);
            float terrace=small?0:Ease(-.21f,-1.2f,field);
            float fractured=small?0:1-blade-terrace;
            if(!small){
                h*=1+.17f*blade-.23f*terrace;
                a*=1-.18f*blade;
            }
            int sides=small?7:13,rows=small?4:8;
            var forward=new Vector3(Sin(angle),0,Cos(angle));
            var side=new Vector3(forward.z,0,-forward.x);
            float rake=R(-.47f,.49f),dip=R(-.23f,.23f),cross=R(-.27f,.31f);
            float taper=R(.33f,.89f);
            taper=Lerp(taper,.93f,terrace);taper=Lerp(taper,.364f,blade);
            dip+=blade*.195f*Sign(dip);rake+=blade*.23f*Sign(dip);
            dip*=1-.73f*terrace;cross*=1-.57f*terrace;
            float phase=R(.07f,.44f),light=R(.7f,1),lean=R(-.27f,.24f);
            var high=loc;
            // The upper lip has an abrupt bevel with a wind-sculpted snow crown.
            for(int j=0;j<sides;j++){
                float phi=(j+R(-.26f,.24f))*PI*2/sides+phase;
                float CosEdge(float x)=>Sign(x)*Pow(Abs(x),.57f);
                float x=CosEdge(Cos(phi)),z=CosEdge(Sin(phi));
                float spall=R(.8f,1.08f),groove=R(.67f,1);
                float split=fractured*Pow(.5f+.5f*Cos(5*phi+loc.x),5);
                float crest=1+dip*x+cross*z+R(-.074f,.089f)-.27f*split;
                for(int k=0;k<rows;k++){
                    int band=small?(k==0?0:k==1?2:k==2?5:7):k;
                    float t=band switch{0=>-.22f,1=>.04f,2=>.33f,3=>.57f,4=>.77f,5=>.933f,6=>.99f,_=>1.014f};
                    float width=Lerp(1.11f,taper,Clamp01(t))*spall;
                    if(band==3)width*=Lerp(1,groove,.58f)*(1-.21f*terrace);
                    width*=1-.17f*split*Ease(.17f,.81f,t);
                    if(band==4||band==5)width*=1+.135f*terrace;
                    if(band==6)width*=.91f;
                    if(band==7)width*=.6f;
                    float q=Clamp01(t);
                    var flat=side*(a*(x*width*R(.91f,1.09f)+rake*q))+forward*(b*(z*width*R(.92f,1.08f)+lean*q));
                    float level=h*(t+(crest-1)*q+R(-.035f,.035f)*Sin(PI*q));
                    if(k==0)level=Min(level,-.6f-.58f*Max(a,b));
                    var pt=loc+flat+Vector3.up*level;
                    mesh.points.Add(pt);
                    if(pt.y>high.y)high=pt;
                    float salt=Clamp01((t-.76f)*3.61f+R(-.15f,.17f));
                    mesh.color.Add(new Color(salt,groove,q,light*Lerp(.37f,1,q)*groove));
                }
            }
            // Resolve conflicts after building the slab. Keep the random stream
            // identical for the rest of the basin, including remote passes.
            if((loc-vaultOrigin).sqrMagnitude<90*90){
                var box=new Bounds(toVault*(loc-vaultOrigin),Vector3.zero);
                for(int n=begin;n<mesh.points.Count;n++)box.Encapsulate(toVault*(mesh.points[n]-vaultOrigin));
                if(box.min.x<6.5f&&box.max.x> -6.5f&&box.max.z> -21&&box.min.z<22){
                    int used=mesh.points.Count-begin;
                    mesh.points.RemoveRange(begin,used);mesh.color.RemoveRange(begin,used);return;
                }
            }
            Contact(loc.x,loc.z,a,b,h,angle);chartIce.Add(new Vector4(loc.x,loc.z,Max(a,b),h));
            int top=mesh.points.Count;
            mesh.points.Add(loc+side*(a*rake)+forward*(b*lean)+Vector3.up*(1.048f*h));
            mesh.color.Add(new Color(1,1,1,1));
            for(int j=0;j<sides;j++){
                int i=begin+j*rows,u=begin+(j+1)%sides*rows;
                for(int k=0;k<rows-1;k++){
                    mesh.Tri(i+k,i+k+1,u+k);mesh.Tri(u+k,i+k+1,u+k+1);
                }
                mesh.Tri(i+rows-1,top,u+rows-1);
            }
            if(h>9)cornices.Add(high);
            count++;
        }
        void Breakers(float x,float z,float angle,float height,int slabs){
            var origin=P(x,z);
            if(!Clear(origin,height*.62f))return;
            var along=new Vector3(Cos(angle),0,-Sin(angle));
            var outflow=new Vector3(-along.z,0,along.x);
            float spacing=height*R(.41f,.63f);
            for(int n=0;n<slabs;n++){
                int k=(n+1)/2*(n%2==0?1:-1);
                var here=origin+along*(k*spacing)+outflow*(height*(R(-.35f,.28f)+k*k*.028f));
                float h=height*(n==0?1:R(.55f,1.22f))*(1-.63f*n/slabs);
                float yaw=angle+R(-.43f,.43f);
                Slab(P(here.x,here.z),spacing*R(.41f,.97f),h*R(.38f,.86f),h,yaw);
                // Chips and flake ice gather below the overhanging wall.
                for(int j=0;j<3;j++){
                    var b=here+along*R(-spacing,spacing)+outflow*(R(.41f,.97f)*h*(j%2==0?-1:1));
                    float r=h*R(.069f,.31f);
                    Slab(P(b.x,b.z),r*R(.54f,1.36f),r*R(.34f,.94f),r*R(.66f,1.73f),yaw+R(-.67f,.7f));
                }
            }
        }
        void Edge(float x,float z,float yaw,float h,int slabs)=>Breakers(home.x+x,home.z+z,yaw,h,slabs);
        Edge(19,90,.64f,13.2f,6);Edge(-64,87,-.43f,19,8);
        Edge(125,92,-.08f,19,6);Edge(73,76,.36f,6.4f,5);
        Edge(48,160,.9f,17,7);Edge(-73,212,.87f,31,9);
        Edge(126,231,.34f,32,8);Edge(222,149,.56f,19,8);
        Edge(277,283,-.28f,47,9);Edge(391,128,.38f,30,7);
        Edge(591,365,.81f,38,11);Edge(664,218,.59f,26,9);
        Edge(853,432,-.12f,29,8);
        for(int j=0;j<640;j++){
            float x=R(9370,13840),z=R(1510,4910);
            var center=P(x,z);
            if(center.y<28||center.y>737||Vector3.Distance(center,home)<304||Normal(x,z,8).y<.894f)continue;
            float press=N(x,z,.0026f)+.47f*N(x,z,.008f);
            float h=R(6,17)+Clamp01(press*3.9f)*R(8,34);
            float angle=.7f+N(x,z,.0018f)*2.65f+R(-.35f,.35f);
            Breakers(x,z,angle,h,Random.Range(4,10));
        }
        // A snapped pressure seam east of the first crevasse and alternating
        // lateral shelves break the long view down the glacial trough.
        Edge(88,104,.88f,16.4f,7);
        Edge(66,93,.73f,6.7f,5);
        Edge(9,69,-.72f,5.1f,6);
        Edge(82,52,-.42f,4.9f,5);
        Edge(205,260,.45f,33,7);
        Edge(352,289,1.4f,48,9);
        for(int i=0;i<115;i++){
            float x=R(10320,13200);
            float z=x<11060?1723+.372f*(x-home.x):x<11990?2060+.785f*(x-11060):x<12729?2790+1.299f*(x-11990):3750+1.42f*(x-12729);
            int sign=i%2==0?-1:1;
            float radius=R(5,24);
            z+=sign*(R(29,118)+radius*1.2f);
            if(P(x,z).y>493)continue;
            Breakers(x,z,.64f+R(-.92f,.53f),radius,Random.Range(4,10));
        }
        InstallVault(skin);
        Contact(vault.x,vault.z,10.2f,6.6f,9,38*Deg2Rad);
        foreach(int s in new[]{-1,1}){
            var b=UnderVault(s*14,0);Contact(b.x,b.z,7,7,14,38*Deg2Rad);
        }
        var map=new Texture2D(IceW,IceH,TextureFormat.R8,true,true){name="Gletscherschatten",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        map.SetPixelData(shadow,0);map.Apply(true,true);
        surface.SetTexture("_IceContact",map);
        surface.SetVector("_IceBounds",new Vector4(IceX0,IceZ0,IceW,IceH));
        foreach(var row in parts){
            var m=row.Value;
            if(m.points.Count==0)continue;
            Install("Séracs "+row.Key,m.points.ToArray(),m.color.ToArray(),m.faces.ToArray(),true,null,skin);
        }
        Random.state=saved;
        Debug.Log($"K2_SÉRACS {count} blocks, {cornices.Count} crests, {parts.Count} cells");
    }
}
