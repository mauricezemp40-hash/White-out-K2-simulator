using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;

// The playable landscape is a triangulated survey at 20 cm resolution.
// Its samples also serve as the source for foot placement and contact tests.
sealed partial class RidgeWorld {
    public readonly Transform root;
    public readonly Material surface;
    public const int Layer=13;
    public const int Collision=1<<Layer;
    public const float Step=.2f;
    const int NX=960,NZ=1120;
    const float West=-96,South=-32;
    readonly float[] y=new float[(NX+1)*(NZ+1)];
    readonly Color32[] mask=new Color32[(NX+1)*(NZ+1)];
    public struct Face {
        public string name;
        public float x,z,span,baseY,topY,width,shift;
        public bool ice;
        public int id;
        public float Back=>z+span;
        public Face(int index,string title,float startX,float startZ,float thickness,float foot,float lip,float half,float traverse){
            name=title;id=index;x=startX;z=startZ;span=thickness;baseY=foot;topY=lip;width=half;shift=traverse;ice=index!=2;
        }
        public float Line(float h)=>x+shift*Ease(.30f,.69f,(h-baseY)/(topY-baseY));
        public bool Within(Vector3 p,float reach)=>Abs(p.x-x)<width&&p.z>=z-reach&&p.z<=Back+reach;
        public float Entrance(bool upper)=>upper?Back+.73f:z-.46f;
    }
    public readonly Face[] walls={
        new(0,"Erster Bruch",-26,90,1,11,16,4.4f,-1.2f),
        new(1,"Blauer Knick",-30,108,1.4f,20,27,4.6f,1.15f),
        new(2,"Felsnase",34,108,.6f,18,21,3.2f,-.44f)
    };
    public readonly List<Vector3> camps=new();
    public static float Ease(float a,float b,float x){float t=Clamp01((x-a)/(b-a));return t*t*(3-2*t);}
    public static float Hut(float x,float a,float b,float blend)=>Ease(a-blend,a,x)*Ease(b+blend,b,x);
    static float N(float x,float z,float k)=>PerlinNoise(166.1f+x*k,96.2f+z*k)-.5f;
    public static float IceX(float z)=>2-28*Ease(66,87,z)-6*Ease(93,102,z)+2*Ease(103,106,z)+30*Ease(111,137,z);
    public static float RockX(float z)=>2+22*Ease(66,81,z)+15*Ease(81,98,z)-5*Ease(99,106,z)-11*Ease(110,122,z)-23*Ease(122,138,z);
    public static float Approach(float z)=>8*Ease(1,34,z)-6*Ease(36,66,z);
    public static float TopX(float z)=>-3*Sin(Clamp01((z-136)/19)*PI);
    public static float IceY(float z)=>7+4*Ease(68,88,z)+5*Clamp01(z-90)+4*Ease(92,106,z)+7*Clamp01((z-108)/1.4f)+5*Ease(110,137,z);
    public static float RockY(float z)=>7+5*Ease(68,82,z)+6*Ease(81,106,z)+3*Clamp01((z-108)/.6f)+6.4f*Ease(110,124,z)+4.6f*Ease(122,137,z);
    public static float Trail(float z,int lane)=>z<66?Approach(z):z>137?TopX(z):lane<0?IceX(z):RockX(z);
    public static bool UpperZone(Vector3 p)=>p.z>136;
    public RidgeWorld(bool geo=false){
        real=geo;
        root=new GameObject("Der erste Grat • 01").transform;
        surface=new Material(Resources.Load<Shader>("Scree"));
        foreach(var tex in new[]{"Rock","Snow","FirnNormal","GneisNormal","CragColor","CragRelief","CragOcclusion","CragHeight"})
            surface.SetTexture("_"+tex,Resources.Load<Texture2D>(tex));
        if(real){
            foreach(var name in new[]{"WindCrust","Moraine"}){
                var field=new Texture2D(1024,1024,TextureFormat.RGBA32,true,true){
                    name=name,anisoLevel=8,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Repeat};
                field.SetPixelData(Resources.Load<TextAsset>(name).bytes,0);
                field.Apply(true,true);surface.SetTexture("_"+name,field);
            }
        }
        surface.SetFloat("_Karakoram",real?1:0);
        if(real){BuildK2();return;}
        Random.InitState(1913);
        for(int j=0;j<=NZ;j++)Row(j,West,South,Step,NX,y,mask);
        BuildBand();
        foreach(var face in walls)skins[face.id]=new Skin(this,face);
        for(int j=0;j<NZ;j+=160)for(int i=0;i<NX;i+=160)Patch(i,j);
        Range();GlacierApron();Spurs();StoneFields();RockBeds();Talus();SetDress();
        Physics.SyncTransforms();
    }
    void Row(int j,float west,float south,float spacing,int count,float[] heights,Color32[] colors){
        float z=south+j*spacing;
        int start=j*(count+1);
        float main=Approach(z);
        float a=IceX(z),b=RockX(z),ay=IceY(z),by=RockY(z);
        float arch=Hut(z,84,120,14);
        float spine=7*Ease(-5,72,z)-.88f*Ease(24,36,z)+.73f*Ease(37,58,z);
        float end=32+2*Ease(136,154,z)+.45f*Sin((z-136)*.17f);
        float slip=Hut(z,146,150,1.6f);
        for(int i=0;i<=count;i++){
            float x=west+i*spacing;
            float lo=N(x,z,.045f),med=N(x,z,.161f),grit=N(x,z,.69f);
            float edge=Abs(x-main);
            float swell=lo*.86f+med*.235f+grit*.079f+.041f*Sin(.81f*x+2.2f*z+.3f*Sin(z));
            float apr=spine+(x-main)*-.035f+swell;
            apr+=.65f*Sin(z*.3f)*Ease(0,13,z)*Ease(65,41,z);
            apr-=Max(0,edge-12)*(x>main?.65f:.26f);
            apr-=Max(0,-5-z)*.38f;
            float w=Hut(z,12,55,14);
            apr+=Ease(10,28,-x)*w*(7+6*lo+1.5f*med);
            float hi=end+swell*.64f-Max(0,Abs(x)-10-2*slip)*.62f;
            hi-=Max(0,z-161)*(.5f+lo);
            hi-=Ease(6,11,x)*slip*2.55f;
            bool left=x<(a+b)*.5f;
            float local=left?x-a:x-b;
            float half=left?4.8f+1.25f*Cos(z*.23f):Lerp(5.1f,1.47f+.19f*Sin(z*1.34f)+med*.48f,Hut(z,91,102,7));
            float def=Abs(local)-half;
            float eject=Max(0,def);
            if(!left&&z>83&&z<107&&Abs(def)<.26f){
                float round=Sqr(def+.26f)/1.04f;
                eject=Lerp(eject,round,Hut(z,86,104,3));
            }
            float shelf=(left?ay:by)+swell*(left?.73f:.49f);
            shelf+=-.035f*local*(left?1:-1);
            float steep=Ease(-.4f,1.55f,def);
            float serration=Abs(N(x+.43f*z,z,.34f))*1.45f+.6f*Abs(grit);
            var skin=steep*(serration*2.25f+med*1.36f+grit*.47f);
            float drop=Min(55,eject*(2.13f+lo*1.64f)+steep*3.4f+skin);
            if(!left&&local>0){
                shelf+=Min(12+7*lo,eject*(2.6f+lo*1.7f)+steep*2.43f)+skin*1.18f+steep*(med*3.3f+grit*.87f);
            }else if(left&&local<0){
                shelf+=Min(12,eject*(.33f+lo)+steep*(med*3.5f+1.87f)+6*Hut(z,99,102,7)*steep);
            }else{
                float floor=-25+lo*13+med*4+6*Sin(x*.34f)+Sqr(x*.078f);
                shelf=Max(floor,shelf-drop+steep*(med*2.6f+grit));
            }
            // Approach becomes a broad snow fan before it narrows to two independent ledges.
            float fan=7+(left?4:5)*Ease(67,left?88:82,z)+swell*.7f;
            float outside=Max(0,Abs(x-1)-9-1.86f*Max(0,z-66));
            fan-=Min(28,outside*(x<0?.4f:.63f));
            float mix=Ease(62,70,z);
            float h=Lerp(apr,fan,mix);
            h=Lerp(h,shelf,Ease(72,85,z));
            // A low ridge keeps the deep gap readable from the turning point.
            float rift=Hut(z,83,120,9)*Ease(9,13,x-a)*Ease(7,12,b-x);
            h+=rift*(6*lo+2.33f*med+1.61f*grit);
            h-=rift*(3+3*lo);
            float reunion=32-4.7f*Ease(137,122,z)-Max(0,Abs(x)-9-1.31f*Max(0,136-z))*.72f+swell;
            float crack=Ease(1.3f,5.41f,Abs(local))*Ease(136,126,z);
            reunion+=crack*(11*lo+4.68f*med+2.2f*grit+1.6f*Sin(.72f*x+.12f*z));
            h=Lerp(h,reunion,Ease(118,134,z)*Ease(18,6,Abs(local)));
            h=Lerp(h,hi,Ease(126,137,z));
            // Gouged central amphitheatre. The two rims do not meet in a single planar wall.
            float inside=Min(x-a,b-x);
            float canyon=Ease(4.6f,11.4f,inside)*Hut(z,86,124,10);
            float spur=N(x-6f,z+3f,.084f);
            float apronEdge=110+6*lo+6*spur+4*med+1.64f*Sin(x*.67f)+1.27f*grit;
            float amphitheatre=Ease(apronEdge-9,apronEdge+16,z);
            float throat=-29+6*spur+8*lo+3*med+grit*1.31f+7*Cos(x*.51f+z*.076f);
            float ramp=throat+(51+3*spur)*amphitheatre;
            ramp+=amphitheatre*(6.6f*med+1.6f*grit-5.5f*serration+5.3f*Sin(.58f*x+.14f*z));
            ramp=Min(34,ramp);
            h=Lerp(h,ramp,canyon);
            // Two crossing bands of slate rise from the névé.
            float apron=Hut(z,78,112,14)*Ease(0,10,x-b);
            float ridge=Ease(0,11,-x-35)*Hut(z,71,129,20);
            float detail=Ease(18,41,Abs(x))*Ease(0,1,Abs(local)*.25f);
            h+=detail*(lo*14+med*3+grit*.91f)*(1-arch);
            if(Abs(x)>65)h-=Max(0,Abs(x)-65)*1.18f;
            float stone=Clamp01(.03f+med*.25f+lo*.20f+apron*.85f+ridge*.23f);
            stone+=Hut(z,80,126,8)*(left?0:.48f+.45f*grit);
            float ice=Hut(z,80,119,8)*Ease(14,-13,x+lo*13)*Ease(0,3,eject)*.84f;
            float bright=1-rift*.49f;
            bright*=1-.36f*Ease(2,-22,h);
            ice=Max(ice,canyon*Ease(.08f,.36f,med-.18f*lo)*.92f);
            ice=Max(ice,Hut(z,89,104,5)*Ease(.05f,1.13f,def)*Ease(0,2,local)*Ease(-.34f,.36f,lo+.52f*med)*.88f);
            float trailDist=Abs(x-Trail(z,left?-1:1));
            float drift=Ease(3,1,trailDist+med);
            float pad=Hut(z,144,151,1)*Ease(5,7,x)*Ease(14,11,x);
            ice=Max(ice,pad*.97f);
            foreach(var face in walls){
                float weight=Hut(z,face.z-1,face.Back+1,2.4f)*Ease(face.width+1.45f,face.width-.62f,Abs(x-face.x));
                if(weight<=0)continue;
                float u=Clamp01((z-face.z)/face.span);
                float angle=Sin(PI*u);
                float ripple=(.18f*Sin(x*3.1f)+.089f*Sin(x*7.6f+z*1.61f)+.109f*med+.18f*grit)*angle;
                ripple+=angle*(.137f*Sin(x*1.32f+u*8.7f)+.074f*Sin(15*x-6*u))*Ease(.04f,.28f,u);
                h=Lerp(h,Lerp(face.baseY,face.topY,u)+grit*.043f+ripple,weight);
                ice=Lerp(ice,face.ice?Clamp01(angle*1.83f+.36f):0,weight);
                stone=Lerp(stone,face.ice?.05f:.91f,weight);
            }
            if(z>80&&z<115&&left&&x>a+4)bright*=1-Ease(a+4,a+16,x)*.46f;
            float firn=Clamp01(.41f+lo*.55f+.18f*drift-stone*.41f);
            heights[start+i]=h;
            colors[start+i]=new Color(Clamp01(stone),ice,firn,Clamp01(bright*(1-drift*.045f)));
        }
    }
    static float Sqr(float t)=>t*t;
    public float Height(float x,float z){
        if(real)return AlpineHeight(x,z);
        if(OnBand(x,z))return BandHeight(x,z);
        if(z>89&&z<111)foreach(var skin in skins)if(skin.Inside(x,z))return skin.Height(x,z);
        return LowHeight(x,z);
    }
    float LowHeight(float x,float z){
        float u=Clamp((x-West)/Step,.0001f,NX-.001f),v=Clamp((z-South)/Step,.0001f,NZ-.001f);
        int i=(int)u,j=(int)v;u-=i;v-=j;
        int n=i+j*(NX+1);
        float a=y[n],b=y[n+1],c=y[n+NX+1],d=y[n+NX+2];
        return u+v<=1?a+(b-a)*u+(c-a)*v:d+(b-d)*(1-v)+(c-d)*(1-u);
    }
    public Vector3 Normal(float x,float z,float delta=.13f)=>new Vector3(
        Height(x-delta,z)-Height(x+delta,z),2*delta,Height(x,z-delta)-Height(x,z+delta)).normalized;
    public Vector3 P(float x,float z,float offset=0)=>new(x,Height(x,z)+offset,z);
    public Vector3 FacePoint(Face face,float x,float h){
        float lo=face.z-.01f,hi=face.Back+.01f;
        for(int i=0;i<12;i++){
            float mid=(lo+hi)*.5f;
            if(Height(x,mid)<h)lo=mid;else hi=mid;
        }
        return new Vector3(x,h,(lo+hi)*.5f);
    }
    public static bool Slide(Vector3 p)=>p.z>=145&&p.z<=150&&p.x>6.12f&&p.x<10;
    public static bool Base(Vector3 p)=>p.z<5&&p.z> -7&&Abs(p.x)<7.4f;
    public static bool Camp(Vector3 p)=>p.z>=152&&p.z<160&&Abs(p.x)<6;
    public static int SurfaceLane(Vector3 p)=>p.x<(IceX(p.z)+RockX(p.z))*.5f?-1:1;
    public static string Region(Vector3 p){
        if(!Local(p))return "Freies Massiv";
        if(p.z<11)return "Basislager";
        if(p.z<54)return "Schneewange";
        if(p.z<78)return "Roter Stein";
        if(p.z>=150)return "Hochlager";
        if(p.z>=136)return "Windschatten";
        if(p.z>=122)return "Schneeschulter";
        if(p.x<0)return p.z<97?"Eismulde":"Blauer Knick";
        return p.z<103?"Felsband":"Felsnase";
    }
    void Patch(int a,int b){
        const int size=161;
        var v=new Vector3[size*size];var c=new Color32[v.Length];var n=new Vector3[v.Length];
        for(int i=0;i<v.Length;i++){
            int x=a+i%size,z=b+i/size,idx=x+z*(NX+1);
            v[i]=new Vector3(West+x*Step,y[idx],South+z*Step);
            c[i]=mask[idx];
            n[i]=new Vector3(y[idx-(x>0?1:0)]-y[idx+(x<NX?1:0)],Step*2,y[idx-(z>0?NX+1:0)]-y[idx+(z<NZ?NX+1:0)]).normalized;
        }
        Install("Firn "+a+"."+b,v,c,Hollow(Grid(size,size),v),true,n);
    }
    static int[] Grid(int w,int h){
        int n=0;var f=new int[6*(w-1)*(h-1)];
        for(int j=1;j<h;j++)for(int i=0;i<w-1;i++){
            int u=(j-1)*w+i;
            f[n++]=u;f[n++]=u+w;f[n++]=u+1;
            f[n++]=u+1;f[n++]=u+w;f[n++]=u+w+1;
        }
        return f;
    }
    public GameObject Install(string name,Vector3[] v,Color32[] c,int[] t,bool solid,Vector3[] n=null,Material own=null){
        var obj=new GameObject(name);obj.transform.SetParent(root);obj.layer=Layer;
        var m=new Mesh{name=name,indexFormat=v.Length>65534?IndexFormat.UInt32:IndexFormat.UInt16};
        m.vertices=v;m.colors32=c;m.triangles=t;
        if(n==null)m.RecalculateNormals();else m.normals=n;
        obj.AddComponent<MeshFilter>().sharedMesh=m;var mr=obj.AddComponent<MeshRenderer>();
        mr.sharedMaterial=own?own:surface;
        if(solid){
            var collider=obj.AddComponent<MeshCollider>();
            if(name.StartsWith("Firn ")||name.StartsWith("Cirque")||name.StartsWith("K2")||name.StartsWith("Sporn")||name=="Randgletscher"||name.StartsWith("Felsband"))
                collider.cookingOptions=MeshColliderCookingOptions.UseFastMidphase;
            collider.sharedMesh=m;
        }
        else mr.shadowCastingMode=ShadowCastingMode.Off;
        return obj;
    }
    void Range(){
        using var reader=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Relief").bytes));
        int w=reader.ReadInt32(),h=reader.ReadInt32();
        float x0=reader.ReadSingle(),z0=reader.ReadSingle(),dx=reader.ReadSingle(),dz=reader.ReadSingle();
        var orientation=Quaternion.Euler(0,-37,0);
        var v=new Vector3[w*h];var col=new Color32[v.Length];
        for(int j=0;j<h;j++)for(int i=0;i<w;i++){
            v[i+j*w]=orientation*new Vector3(x0+dx*i,reader.ReadSingle()*.937f,z0+dz*j);
        }
        for(int i=0;i<col.Length;i++)col[i]=new Color32(reader.ReadByte(),reader.ReadByte(),reader.ReadByte(),reader.ReadByte());
        Install("K2 • Copernicus",v,col,Grid(w,h),false);
        PrepareCliffs(v,w,h,false);
        // Eroded outer cirques. Break up the skyline at different scales.
        for(int layer=0;layer<2;layer++){
            const int u=961,r=159;
            var pv=new Vector3[u*r];var pc=new Color32[pv.Length];
            for(int j=0;j<r;j++)for(int i=0;i<u;i++){
                float a=2*PI*i/(u-1),f=j/(r-1f);
                float radius=layer==0?76+f*1220:850+f*4370;
                float x=Cos(a)*radius,z=Sin(a)*radius;
                float q=layer==0?1:.25f;
                float ridge=.4f-Abs(N(x+11,z,.0019f*q))*1.7f-Abs(N(x,z,.0047f*q))*.82f
                    -Abs(N(x,z,.0104f*q))*.45f-Abs(N(x,z,.024f*q))*.29f+N(x,z,.053f*q)*.095f;
                float slope=.51f+.24f*Cos(7*a)+.13f*Sin(12*a)+.067f*Sin(23*a);
                float valley=Ease(.48f,.94f,Sin(a));
                float y=(layer==0?363:1590)*(slope+.67f*ridge)*Pow(f,1.25f);
                y*=1-valley*(layer==0?.59f:.69f);
                y-=(layer==0?92:343)*(1-f);
                y-=layer==0?31:85;
                if(layer==0)y=Lerp(y,-168,Ease(1110,1295,radius));
                pv[j*u+i]=new Vector3(x,y,z+76);
                pc[j*u+i]=new Color(.24f+.33f*ridge+.38f*N(x,z,.007f*q),0,.42f+f*.33f,1);
            }
            var t=Grid(u,r);System.Array.Reverse(t);
            Install("Cirque "+layer,pv,pc,t,false);
            PrepareCliffs(pv,u,r,true);
        }
    }
}
