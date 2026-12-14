using UnityEngine;
using System.Collections.Generic;
using System.IO;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Route;

public class Karakoram {
    const int Half=256, Start=-96, Stop=1632;
    readonly float[,] height=new float[Stop-Start+1,Half*2+1];
    readonly Color32[,] biome=new Color32[Stop-Start+1,Half*2+1];
    readonly Material ground;
    readonly Transform root;
    static float N(float x,float z,float scale)=>PerlinNoise(391+x*scale,310+z*scale)-.5f;
    public Karakoram(){
        root=new GameObject("Karakoram").transform;
        ground=new Material(Resources.Load<Shader>("Alpine"));
        ground.SetTexture("_Snow",Resources.Load<Texture2D>("Snow"));
        ground.SetTexture("_Rock",Resources.Load<Texture2D>("Rock"));
        Random.InitState(8124);
        Horizon();
        for(int z=Start;z<=Stop;z++)Row(z);
        for(int z=Start;z<Stop;z+=48) {
            for(int x=-Half;x<Half;x+=128)Section(x,z);
            Talus(z);
        }
    }
    void Row(int z){
        float a=Center(z,-1),b=Center(z,1), ha=Lift(z,-1),hb=Lift(z,1);
        float wa=Width(z,-1),wb=Width(z,1);
        float cr=Clamp01(Min(z-Lip,FarLip-z));
        bool stage=Dual(z);
        int wall=Wall(z);
        for(int x=-Half;x<=Half;x++){
            bool left=Abs(x-a)<=Abs(x-b);
            float c=left?a:b, h=left?ha:hb, w=left?wa:wb;
            float off=x-c,dist=Abs(off);
            float big=N(x,z,.014f), med=N(x,z,.074f), sm=N(x,z,.33f);
            float edge=Max(0,dist-w+.55f*med);
            bool inside=x>a&&x<b;
            float bluff=inside ? 1 : (Sin(.012f*z+(off<0?1:-2))*.82f-.19f);
            float exposed=Max(S(135,48,z),Max(S(1210,1470,z),S(665,690,z)*S(790,740,z)));
            if(z<110)bluff=off<0?.24f:-.39f;
            float uplift=edge*(bluff*1.55f+big*1.22f)+S(0,12,edge)*(med*5+sm*1.35f);
            if(inside) uplift=Min(uplift,19+big*18+14*Sin(z*.012f));
            else {
                uplift=Min(uplift,24+big*18+6*Cos(z*.017f));
                uplift=Lerp(uplift,edge*(-.57f+big*.68f)+S(0,18,edge)*(med*6+sm*2),exposed);
                uplift-=Max(0,edge-78)*(.81f+.43f*bluff);
            }
            float t=S(0,8,edge);
            float hh=h+uplift+(big*.79f+med*.42f+sm*.19f)*(z<11||z>1500?.34f:1);
            if(inside&&b-a>3) {
                float saddle=S(-.85f,.85f,(x-a)/(b-a)*2-1);
                hh+=t*(Lerp(ha,hb,saddle)-h);
            }
            float cut=cr*S(20,9,off);
            hh-=cut*(19+med*6);
            if(z>1545) hh-=Max(0,z-1545)*(.84f+big*.7f);
            if(z<-12) hh+=Max(-40,(z+12)*.69f);
            if(z>=165 && z<=178 && Abs(x+24)<2)hh=h-cut*19;
            float r=Clamp01(.16f+med*.72f+big*.51f+.17f*sm);
            if(left&&stage) r*=.18f; else if(stage)r+=.28f;
            float ice=left&&stage ? Clamp01(.24f+big*1.25f+med*.6f):0;
            if(wall>=0&&dist<w+2){
                bool blue=Ice(z,left?-1:1);
                r=blue?0:1;ice=blue?.95f:0;
            }
            if(z>=Lip&&z<=FarLip&&off<19&&left)ice=1;
            float trail=1-S(.65f,2.6f,dist+med);
            r=Lerp(r,.48f+big*.5f+med*.55f,t);
            height[z-Start,x+Half]=hh;
            biome[z-Start,x+Half]=new Color(Clamp01(r),ice,trail*.39f,Clamp01(.96f+sm*.1f-cut*.71f-trail*.09f));
        }
    }
    // Exact barycentric height for the two triangles used by Section.
    public float Y(float x,float z){
        x=Clamp(x+Half,.01f,Half*2-.01f);z=Clamp(z-Start,.01f,Stop-Start-.01f);
        int i=(int)x,j=(int)z; float u=x-i,v=z-j;
        float a=height[j,i],b=height[j,i+1],c=height[j+1,i],d=height[j+1,i+1];
        return u+v<1 ? a+u*(b-a)+v*(c-a) : d+(1-u)*(c-d)+(1-v)*(b-d);
    }
    public Vector3 P(float x,float z,float up=0)=>new(x,Y(x,z)+up,z);
    public Vector3 At(float z,int side=-1,float offset=0)=>P(Center(z,side)+offset,z);
    void Section(int x0,int z0){
        const int nx=129,nz=49;
        var vv=new Vector3[nx*nz];var cc=new Color32[vv.Length];var nn=new Vector3[vv.Length];
        for(int i=0;i<vv.Length;i++){
            int x=x0+i%nx,z=z0+i/nx;
            vv[i]=new Vector3(x,height[z-Start,x+Half],z);cc[i]=biome[z-Start,x+Half];
            nn[i]=new Vector3(Y(x-1,z)-Y(x+1,z),2,Y(x,z-1)-Y(x,z+1)).normalized;
        }
        Install("Moräne",vv,cc,Grid(nx,nz),true,nn);
    }
    static int[] Grid(int nx,int nz){
        var f=new int[(nx-1)*(nz-1)*6];int t=0;
        for(int z=0;z<nz-1;z++)for(int x=0;x<nx-1;x++){
            int i=z*nx+x;
            f[t++]=i;f[t++]=i+nx;f[t++]=i+1;
            f[t++]=i+1;f[t++]=i+nx;f[t++]=i+nx+1;
        }return f;
    }
    void Install(string name,Vector3[] vv,Color32[] cc,int[] f,bool solid,Vector3[] nn=null){
        var obj=new GameObject(name);obj.transform.SetParent(root);
        var m=new Mesh{name=name,indexFormat=vv.Length>65534?IndexFormat.UInt32:IndexFormat.UInt16};
        m.vertices=vv;m.colors32=cc;m.triangles=f;
        if(nn==null)m.RecalculateNormals();else m.normals=nn;
        obj.AddComponent<MeshFilter>().sharedMesh=m;
        var mr=obj.AddComponent<MeshRenderer>(); mr.sharedMaterial=ground;
        if(solid)obj.AddComponent<MeshCollider>().sharedMesh=m;
        else mr.shadowCastingMode=ShadowCastingMode.Off;
    }
    void Horizon(){
        var data=Resources.Load<TextAsset>("K2");
        using var reader=new BinaryReader(new MemoryStream(data.bytes));
        reader.ReadInt32();int nx=reader.ReadInt32(),nz=reader.ReadInt32();
        float dx=reader.ReadSingle(),dz=reader.ReadSingle(),baseY=reader.ReadSingle();
        var v=new Vector3[nx*nz];var c=new Color32[v.Length];
        for(int i=0;i<v.Length;i++){
            float x=(i%nx-130)*dx,z=(277-i/nx)*dz;
            float h=(reader.ReadSingle()-baseY)*1.19f;
            float d=Max(Abs(x),Abs(z-740)*.71f);
            h=Lerp(-320,h-160,S(610,1740,d));
            int j=(nz-1-i/nx)*nx+i%nx;
            v[j]=new Vector3(x,h,z);
            c[j]=new Color(.13f+N(x,z,.007f)*.52f,0,.02f+S(1360,3600,h)*.5f,1);
        }
        Install("K2 • Copernicus",v,c,Grid(nx,nz),false);
        // A second row of peaks surrounds the south-facing descent.
        const int n=449,k=56;
        var p=new Vector3[n*k];var col=new Color32[p.Length];
        for(int i=0;i<p.Length;i++){
            float a=(i%n)*2*PI/(n-1),u=(i/n)/(k-1f),rad=950+u*4300;
            float x=Cos(a)*rad,z=Sin(a)*rad;
            float h=-360+u*(2580+800*Cos(7*a)+690*Sin(16*a)+1720*N(x,z,.0017f)+690*N(x,z,.007f)+290*N(x,z,.019f));
            h-=S(.45f,.94f,Sin(a))*u*1340;
            p[i]=new Vector3(x,h,z+640);
            col[i]=new Color(.11f,0,.08f,1);
        }
        var ring=Grid(n,k);System.Array.Reverse(ring);
        Install("Fernkamm",p,col,ring,false);
    }
    static float Rand(float a,float b)=>Random.Range(a,b);
    void Talus(int z0){
        var points=new List<Vector3>();var colors=new List<Color32>();
        void Rock(Vector3 p,float r,float high,bool glass){
            int count=6;
            float tilt=Rand(-.32f,.32f), turn=Rand(0,6);
            Vector3 prev=default,top=default,first=default,firstTop=default;
            Vector3 cap=p+Vector3.up*high;
            Color32 lower=new Color(glass?0:1,glass?1:0,0,.62f);
            Color32 mid=new Color(glass?0:.92f,glass?.94f:0,0,.95f);
            Color32 upper=new Color(.08f,glass?.34f:0,.65f,1);
            for(int j=0;j<=count;j++){
                float a=j*2*PI/count+turn;
                Vector3 ray=new Vector3(Cos(a),0,Sin(a))*Rand(.7f,1.2f)*r;
                Vector3 b=p+ray-Vector3.up*(high*.7f+r*.55f);
                Vector3 t=p+ray*Rand(.46f,.96f)+new Vector3(tilt*high,high*Rand(.53f,1.04f),0);
                if(j==0){first=b;firstTop=t;}
                else{
                    if(j==count){b=first;t=firstTop;}
                    points.Add(prev);points.Add(top);points.Add(t);
                    points.Add(prev);points.Add(t);points.Add(b);
                    points.Add(top);points.Add(cap);points.Add(t);
                    colors.Add(lower);colors.Add(mid);colors.Add(mid);
                    colors.Add(lower);colors.Add(mid);colors.Add(lower);
                    colors.Add(upper);colors.Add(upper);colors.Add(upper);
                }
                prev=b;top=t;
            }
        }
        for(int i=0;i<660;i++){
            float z=z0+Rand(0,48);int side=i%2==0?1:-1;
            float w=Width(z,side);
            bool ice=Ice(z,side)&&z>120;
            float r=i<45?Rand(1.25f,5.8f):i<180?Rand(.23f,1.8f):Rand(.05f,.32f);
            if(z<110||z>1420||z>645&&z<783||z>148&&z<206)r*=.34f;
            float off=Rand(w+r*1.3f,w+r*3.4f+4);
            if(i>=180)off=Rand(1.18f,w+2);
            float x=Center(z,side)+(Random.value>.5f?1:-1)*off;
            if(Abs(x-Center(z,-side))<Min(off,w+r*1.25f))continue;
            if(z<14||z>1500){if(Abs(x-Center(z,side))<9)continue;}
            if(Gap(x,z))continue;
            float h=r*Rand(.42f,ice?1.88f:1.2f);
            if(i>180)h*=.38f;
            Rock(P(x,z,-.08f*r),r,h,ice&&Random.value>.2f);
        }
        for(int z=z0;z<z0+48;z++){
            if(Wall(z)>=0)foreach(int side in new[]{-1,1}){
                if(!Dual(z)&&side==1)continue;
                for(int j=-3;j<=3;j++){
                    float x=Center(z,side)+j*.83f+Rand(-.22f,.22f);
                    Rock(P(x,z+Rand(0,1)),Rand(.095f,.25f),Rand(.1f,.28f),Ice(z,side));
                }
            }
            if(z==Lip||z==FarLip)for(int j=-28;j<=15;j++)if(Abs(j)>1)
                Rock(P(-24+j,z),Rand(.58f,1f),Rand(.18f,1.1f),true);
        }
        int[] indices=new int[points.Count];for(int i=0;i<indices.Length;i++)indices[i]=i;
        Install("Gneis und Séracs",points.ToArray(),colors.ToArray(),indices,true);
    }
}
