using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

// K2 survey grid. One Unity unit is one metre. East +X, north +Z, 4900 m datum.
// Keep this terrain separate from the old, compressed training area.
sealed partial class RidgeWorld {
    public readonly bool real;
    public const int WgsW=334,WgsH=298,Sub=4,MapW=(WgsW-1)*Sub+1,MapH=(WgsH-1)*Sub+1;
    public const float WestK=6000,SouthK=1000;
    public float dx,dz;
    public float EastK=>WestK+333*dx;
    public float NorthK=>SouthK+297*dz;
    float[] survey;
    Vector3[] ground;
    public readonly Vector3[] sites=new Vector3[7];
    public static readonly string[] Stops={"Basislager","Vorgeschobenes Lager","Lager I","Lager II","Lager III","Lager IV","K2"};
    public static readonly string[] SiteCodes={"BC","ABC","I","II","III","IV","K2"};
    // Seconds of arc east of 76 E and north of 35 N, from the 2014 survey.
    static readonly Vector2[] gps={new(1833.593f,3005.287f),new(1955.327f,3094.288f),new(1930.751f,3117.846f),
        new(1917.212f,3132.283f),new(1909.879f,3151.418f),new(1889.739f,3161.852f),new(1847.703f,3173.262f)};
    public Vector2 EastNorth(Vector3 pt)=>new(pt.x-WestK,pt.z-SouthK);
    public Vector2 LatLon(Vector3 pt)=>new(35+(2983+(pt.z-SouthK)/dz)/3600,76+(1668+(pt.x-WestK)/dx)/3600);
    public bool ContainsSurvey(Vector3 pt)=>pt.x>=WestK+2&&pt.z>=SouthK+2&&pt.x<=EastK-2&&pt.z<=NorthK-2;
    public int ClosestSite(Vector3 pt,float radius){
        int best=-1;
        for(int j=0;j<sites.Length;j++){
            float dist=Distance(sites[j],pt);
            if(dist<radius){best=j;radius=dist;}
        }
        return best;
    }
    public bool Icy(Vector3 pt)=>real?pt.y>300&&pt.y<860&&N(pt.x,pt.z,.029f)>.045f||pt.y>2460&&N(pt.x,pt.z,.018f)>.14f:Slide(pt);
    float Dem(int i,int j)=>survey[Clamp(i,0,333)+334*Clamp(j,0,297)];
    static float Cubic(float a,float b,float c,float d,float t){
        return Clamp(b+.5f*t*(c-a+t*(2*a-5*b+4*c-d+t*(3*(b-c)+d-a))),Min(b,c),Max(b,c));
    }
    float Interpolate(float x,float z){
        int i=FloorToInt(x),j=FloorToInt(z);
        float t=x-i;
        float RowAt(int k)=>Cubic(Dem(i-1,k),Dem(i,k),Dem(i+1,k),Dem(i+2,k),t);
        return Cubic(RowAt(j-1),RowAt(j),RowAt(j+1),RowAt(j+2),z-j);
    }
    public float AlpineHeight(float x,float z){
        float u=Clamp((x-WestK)*Sub/dx,0,MapW-1.001f),v=Clamp((z-SouthK)*Sub/dz,0,MapH-1.001f);
        if(broken.TryGetValue((int)u+(int)v*MapW,out var f))return f.Height(u,v);
        return CrownHeight(x,z,PaddedHeight(u,v));
    }
    void BuildK2(){
        using var file=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("K2").bytes));
        if(file.ReadUInt32()!=0x314b4541||file.ReadInt32()!=334||file.ReadInt32()!=298)throw new InvalidDataException();
        dx=file.ReadSingle();dz=file.ReadSingle();float datum=file.ReadSingle();
        survey=new float[WgsW*WgsH];
        for(int j=297;j>=0;j--)for(int i=0;i<334;i++)survey[j*334+i]=file.ReadSingle()-datum;
        ground=new Vector3[MapW*MapH];
        var colors=new Color32[ground.Length];
        float maxError=0;
        for(int j=0;j<MapH;j++)for(int i=0;i<MapW;i++){
            float u=i/(float)Sub,v=j/(float)Sub;
            float x=WestK+dx*u,z=SouthK+dz*v;
            float h=Interpolate(u,v);
            float steep=Clamp01((Abs(Dem((int)u+1,(int)v)-Dem((int)u-1,(int)v))+
                Abs(Dem((int)u,(int)v+1)-Dem((int)u,(int)v-1)))/75);
            float a=N(x,z,.017f),b=N(x+.3f*z,z,.096f);
            // High frequency detail vanishes at every original survey sample.
            if(i%Sub!=0||j%Sub!=0){
                h+=(a*1.7f+b*2.1f)*(.34f+steep*1.84f);
                if(h>80&&h<980){
                    float fractured=Ease(80,176,h)*Ease(980,495,h)*Ease(-.11f,.25f,N(x,z,.0042f));
                    float shear=N(x+.37f*z+9*a,z*.56f,.063f);
                    h+=fractured*(1.08f-6.4f*Abs(shear));
                    // Fold the ablation surface between the original DEM posts.
                    // The contact mesh and the height queries use the same vertices.
                    float tongue=Ease(83,126,h)*Ease(313,214,h);
                    if(tongue>0){
                        float uIce=x*.64f-z*.77f,vIce=z*.64f+x*.77f;
                        float fold=N(uIce*1.39f+14*a,vIce*.48f,.042f);
                        float wrinkle=Clamp01(.41f+.84f*N(x,z,.0068f));
                        h+=tongue*(3.14f*fold+1.27f*b)*(.51f+1.43f*wrinkle);
                    }
                }
            }
            else maxError=Max(maxError,Abs(h-Dem(i/Sub,j/Sub)));
            int k=j*MapW+i;ground[k]=new Vector3(x,h,z);
            float ice=Ease(40,340,h)*Ease(1700,540,h)*Ease(.02f,.41f,a+b*.52f);
            float slate=Clamp01(.04f+steep*.48f+.33f*a+.15f*b+.16f*Ease(231,32,h));
            colors[k]=new Color(slate,ice,.62f-.39f*steep+.26f*b,Clamp(.905f+.23f*a+.142f*b,.56f,1));
        }
        // Small snow benches sit between samples, leaving every original DEM post untouched.
        for(int k=1;k<6;k++){
            int ix=(int)(gps[k].x-1668)*Sub+2,iz=(int)(gps[k].y-2983)*Sub+2;
            float best=float.MaxValue;int at=0;
            for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){
                int n=(iz+j*Sub)*MapW+ix+i*Sub;
                float cost=Abs(ground[n+1].y-ground[n-1].y)+Abs(ground[n+MapW].y-ground[n-MapW].y)+4*(i*i+j*j);
                if(cost<best){best=cost;at=n;}
            }
            var pad=ground[at];
            // A convex snow bench with a rounded, partially eroded apron, not
            // a rectangular tabletop. Never adjust a measured grid node.
            for(int j=-2;j<=2;j++)for(int i=-2;i<=2;i++){
                int n=at+i+j*MapW;
                if(n%MapW%Sub==0&&n/MapW%Sub==0)continue;
                float drift=N(ground[n].x,ground[n].z,.128f);
                float radius=Sqrt(i*i+j*j);
                // On the confined ledge at II, retain the steep ice traverse beside the tent.
                float shoulder=k==3?(radius<1.5f?1:0):Ease(2.87f,1.1f,radius+drift*.29f);
                if(shoulder<=0)continue;
                float bevel=k==3?0:Max(0,radius-1)*(.72f+.41f*drift);
                float snow=pad.y+.12f*i-.05f*j-bevel;
                float delta=ground[n].y-snow;
                if(radius>1)delta=Sign(delta)*Min(Abs(delta),.17f+8.6f*(radius-1));
                ground[n].y=Lerp(ground[n].y,snow+(k==3?0:.12f*delta*Max(0,radius-1)),shoulder);
                colors[n]=Color.Lerp(colors[n],new Color(.12f,.05f,.74f,.97f),shoulder);
            }
            resting[k]=pad+new Vector3(2.65f,.05f,-1.65f);
        }
        for(int j=0;j<WgsH;j++)for(int i=0;i<WgsW;i++)
            maxError=Max(maxError,Abs(ground[(j*MapW+i)*Sub].y-Dem(i,j)));
        Debug.Log("K2_DEM samples "+survey.Length+" max error "+maxError+" m grid "+dx+" x "+dz);
        for(int k=0;k<gps.Length;k++){
            float sx=WestK+(gps[k].x-1668)*dx,sz=SouthK+(gps[k].y-2983)*dz;
            sites[k]=P(sx,sz);
            Debug.Log($"K2_SITE {k} {sites[k]} {LatLon(sites[k]).ToString("F6")}");
        }
        HorizonLight();Icefall();SummitCrown();
        for(int j=0;j<MapH-1;j+=112)for(int i=0;i<MapW-1;i+=112){
            int h=Min(113,MapH-j),w=Min(113,MapW-i);
            var verts=new Vector3[w*h];var vc=new Color32[w*h];var normals=new Vector3[w*h];
            for(int k=0;k<h;k++){
                int start=(j+k)*MapW+i;
                System.Array.Copy(ground,start,verts,k*w,w);
                System.Array.Copy(colors,start,vc,k*w,w);
                for(int n=0;n<w;n++){
                    int r=start+n;
                    var across=ground[r+(i+n<MapW-1?1:0)]-ground[r-(i+n>0?1:0)];
                    var along=ground[r+(j+k<MapH-1?MapW:0)]-ground[r-(j+k>0?MapW:0)];
                    normals[k*w+n]=Cross(along,across).normalized;
                }
            }
            Install("K2 • "+i+" / "+j,verts,vc,CutGrid(w,h,j*MapW+i),false,normals);
        }
        PrepareCliffs(ground,MapW,MapH,false);
        OuterK2();
        NearMassif(sites[0]);
        GlacierStones();
        CampsK2();
        MoraineCamp();
        HighShelters();
        IcefallBands();
        PressureIce();
        Buttresses();
        HangingGlacier();
        Physics.SyncTransforms();
    }
    void OuterK2(){
        using var b=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("K2Range").bytes));
        int w=b.ReadInt32(),h=b.ReadInt32(),ox=b.ReadInt32(),oz=b.ReadInt32(),scale=b.ReadInt32();
        var v=new Vector3[w*h];var c=new Color32[w*h];
        var idx=new System.Collections.Generic.List<int>();
        for(int j=0;j<h;j++)for(int i=0;i<w;i++){
            int k=j*w+i;
            int x=i*scale-ox,z=j*scale-oz;
            float y=b.ReadSingle()-4900;
            if(x>0&&x<333&&z>0&&z<297)y-=72;
            v[k]=new(WestK+x*dx,y,SouthK+z*dz);c[k]=new Color(.31f,0,.57f,.95f);
            if(i==0||j==0||x>3&&x<333&&z>3&&z<297)continue;
            idx.Add(k-w-1);idx.Add(k-1);idx.Add(k-w);
            idx.Add(k-w);idx.Add(k-1);idx.Add(k);
        }
        Install("Karakoram • Horizont",v,c,idx.ToArray(),false);
    }
    void GlacierStones(){
        Random.InitState(8530);
        for(int group=0;group<155;group++){
            var seed=sites[group<80?0:group%6];
            float x=seed.x+R(-250,250),z=seed.z+R(-220,298);
            if(group<34){x=seed.x+R(-61,68);z=seed.z+R(-36,105);}
            if(ClosestSite(P(x,z),32)>=0)continue;
            bool near=false;
            for(int k=1;k<6;k++)if(Distance(P(x,z),resting[k])<25)near=true;
            if(near||AtLip(P(x,z)))continue;
            bool ice=P(x,z).y>273&&group%3!=1;
            for(int j=0;j<9;j++){
                float radius=.24f+Pow(Random.value,3)*(ice?5.1f:2.27f);
                float px=x+R(-11,11),pz=z+R(-5,5);
                Block(px,pz,radius,radius*R(.62f,1.29f),radius*R(.42f,ice?2.3f:1.31f),R(-.31f,.22f),R(.19f,.8f),ice,false);
            }
            if(rockTris.Count>190000)FlushRocks("Moräne "+group,true);
        }
        if(rockTris.Count>0)FlushRocks("Moräne • Süd",true);
        // Talus below exposed faces, broken ice where the glacier steepens.
        // No dependency on a path between the camps.
        for(int sample=0;sample<2950;sample++){
            float x=R(WestK+50,EastK-50),z=R(SouthK+50,NorthK-50);
            var pt=P(x,z);
            if(AtLip(pt)||ClosestSite(pt,112)>=0||pt.y>3190)continue;
            var n=Normal(x,z,6);
            bool blue=pt.y>280&&pt.y<1230&&n.y>.76f&&n.y<.99f&&N(x,z,.006f)>.025f;
            bool moraine=pt.y<400&&n.y>.88f&&N(x,z,.009f)>.10f;
            if(!blue&&!moraine&&(n.y<.48f||n.y>.79f||N(x,z,.0036f)<.04f))continue;
            for(int j=0;j<(blue?7:4);j++){
                float a=R(-24,24),b=R(-9,9);
                var side=new Vector3(n.z,0,-n.x).normalized;
                float px=x+side.x*a+side.z*b,pz=z+side.z*a-side.x*b;
                float radius=(.29f+Pow(Random.value,2.35f))*(blue?4.8f:moraine?1.78f:3.5f);
                Block(px,pz,radius,radius*R(.53f,1.31f),radius*R(.48f,blue?2.87f:1.41f),R(-.42f,.24f),R(.18f,.85f),blue,false);
            }
            if(rockTris.Count>145000)FlushRocks("Eis und Schutt "+sample,true);
        }
        if(rockTris.Count>0)FlushRocks("Karakoram • Geschiebe",true);
    }

    public readonly Vector3[] resting=new Vector3[7];
    void CampsK2(){
        canvas=new Material(Resources.Load<Shader>("Ripstop"));
        var p=sites[0];
        Dome(p.x-6,p.z+3,.97f,-49,Ember,Ochre);
        Dome(p.x-8,p.z+10,.89f,-28,Saffron,Ochre);
        Dome(p.x-3,p.z+14,.81f,-10,StormBlue,Ember);
        Dome(p.x+8,p.z-3,.93f,115,Ochre,Ember);
        Dome(p.x-7,p.z-5,.85f,155,Ember,StormBlue);
        Galley(p.x+10,p.z+9,24,.94f);
        Cargo(p.x+7,p.z+4,22,true);
        Pennants(new(p.x-8,p.z+2),new(p.x-4,p.z+11),3.78f,3.16f,19);
        Beacon(p.x-3.41f,p.z+3);
        resting[0]=p;
        for(int id=1;id<6;id++){
            var fix=sites[id];
            var best=resting[id]=P(resting[id].x,resting[id].z);
            Dome(best.x-3,best.z+2,id==1?.91f:.72f,-36,id%2==0?Ochre:Ember,Ochre);
            if(id==1)Dome(best.x-6,best.z-1.7f,.78f,28,Saffron,Ember);
            Debug.Log($"K2_SHELF {id} dist {Distance(best,fix):F1} slope {Normal(best.x,best.z,2).y:F2}");
        }
        resting[6]=sites[6];
        surface.SetVectorArray("_Shelter",shadeFootprints);
        surface.SetVectorArray("_ShelterHeight",levelAtTent);
        surface.SetVectorArray("_Supplies",supplies);
        surface.SetInt("_ShelterCount",camps.Count);
    }
}
