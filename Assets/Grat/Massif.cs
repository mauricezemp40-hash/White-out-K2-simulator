using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    // Distant collision tiles reuse the exact triangle winding and vertices
    // of the visual mesh. Cook well before the player gets there.
    sealed class Tile{
        public Vector3[] source;
        public int first,stride,w,h;
        public bool reverse;
        public Bounds box;
    }
    readonly System.Collections.Generic.List<Tile> tiles=new();
    Vector3 lastTileCheck=Vector3.up*9000;
    void PrepareCliffs(Vector3[] vertices,int w,int h,bool reverse){
        int width=reverse?39:99,height=reverse?41:91;
        for(int row=0;row<h-1;row+=height)for(int col=0;col<w-1;col+=width){
            var t=new Tile{source=vertices,first=row*w+col,stride=w,w=Min(width+1,w-col),h=Min(height+1,h-row),reverse=reverse};
            var bounds=new Bounds(vertices[t.first],Vector3.zero);
            for(int y=0;y<t.h;y++)for(int x=0;x<t.w;x++)bounds.Encapsulate(vertices[t.first+y*w+x]);
            t.box=bounds;tiles.Add(t);
        }
    }
    public void NearMassif(Vector3 position,bool all=false){
        if(!all&&(lastTileCheck-position).sqrMagnitude<12*12)return;
        lastTileCheck=position;
        bool added=false;
        for(int i=tiles.Count-1;i>=0;i--){
            var tile=tiles[i];
            if(!all&&tile.box.SqrDistance(position)>74*74)continue;
            var v=new Vector3[tile.w*tile.h];
            for(int j=0;j<tile.h;j++)System.Array.Copy(tile.source,tile.first+j*tile.stride,v,j*tile.w,tile.w);
            var tri=real?CutGrid(tile.w,tile.h,tile.first):Grid(tile.w,tile.h);
            if(tile.reverse)System.Array.Reverse(tri);
            var m=new Mesh{name="Flanke "+tile.first,vertices=v,triangles=tri};
            var obj=new GameObject(m.name);obj.transform.SetParent(root);obj.layer=Layer;
            var collider=obj.AddComponent<MeshCollider>();
            collider.cookingOptions=MeshColliderCookingOptions.UseFastMidphase|MeshColliderCookingOptions.CookForFasterSimulation;
            collider.sharedMesh=m;
            tiles.RemoveAt(i);added=true;
        }
        if(added)Physics.SyncTransforms();
    }
    public static bool Local(Vector3 v)=>v.x>West&&v.x<96&&v.z>South&&v.z<192;
    public static bool InMap(Vector3 v)=>v.x>=6002&&v.x<=14351&&v.z>=1002&&v.z<=10150||v.x*v.x+(v.z-76)*(v.z-76)<5200f*5200;
    // Use the rendered triangle under the boot. The survey is only a fallback
    // on the central patch, never a substitute for a rock or outer ridge.
    public float Floor(Vector3 v){
        if(Physics.Raycast(v+Vector3.up*.34f,Vector3.down,out var hit,4600,Collision))return hit.point.y;
        return Local(v)?Height(v.x,v.z):v.y-250;
    }
    public Vector3 FloorNormal(Vector3 p){
        if(Physics.Raycast(p+Vector3.up*.26f,Vector3.down,out var hit,.84f,Collision))
            return hit.normal;
        return Local(p)?Normal(p.x,p.z):Vector3.up;
    }
    public bool Crag(Vector3 v)=>!Local(v)||Abs(Height(v.x,v.z)-v.y)>.29f;
    // Folded side ridges rise out of the apron. The exposed ribs cross
    // the snow gullies at an angle rather than following the source grid.
    void Spurs(){
        NorthRim();
        const int w=301,h=308;
        foreach(int side in new[]{-1,1}){
            var vs=new Vector3[w*h];var cs=new Color32[vs.Length];
            for(int j=0;j<h;j++)for(int i=0;i<w;i++){
                int k=j*w+i;
                float x=24+i*.61f,z=32+j*.74f;
                float s=x+.29f*z+side*264,t=z-.14f*x;
                float a=N(s,t,.016f),b=N(s,t,.053f);
                float u=x+9*a+2*b,v=z+5*N(z,x,.036f)+1.8f*b;
                float c=side>0?.93f:.67f;
                float ridge=Max(79-Abs(u-69)*.82f-Abs(v-151)*.92f,
                    Max(104-Abs(u-114)*.83f-Abs(v-131)*1.1f,121-Abs(u-87)*1.18f-Abs(v-215)*.9f));
                float flute=0,amp=18,freq=.041f;
                for(int oct=0;oct<5;oct++){
                    float d=Abs(N(s+8*a+1.1f*b,t*.53f,freq));
                    flute+=amp*(.18f-d)*1.96f;freq*=2.19f;amp*=.48f;
                }
                float wall=ridge*c+flute+12*a+4*b;
                float outer=Hut(x,51,180,24)*Hut(z,66,227,31);
                float gap=Ease(43,61,x+.08f*(z-120)+a*14+b*4)*Ease(8,49,x-.14f*(z-118));
                float y=Lerp(-167,wall,outer*gap);
                vs[k]=new Vector3(x*side,y,z);
                cs[k]=new Color(.215f+.41f*b-.33f*a,0,.35f+.31f*Ease(12,91,y),Clamp01(.82f+.019f*flute+.24f*b));
            }
            var idx=Grid(w,h);if(side<0)System.Array.Reverse(idx);
            Install("Sporn "+side,vs,cs,idx,true);
        }
    }
    void NorthRim(){
        // Glacial cirque behind high camp, fading into the apron below the lip.
        const int w=357,h=301;
        var pts=new Vector3[w*h];var colors=new Color32[w*h];
        for(int j=0;j<h;j++)for(int i=0;i<w;i++){
            float x=(i-178)*.77f,z=176+j*.84f;
            float fold=N(x,z,.026f),high=N(x+73,z,.061f);
            float s=x+fold*9+high*3+z*.08f;
            float run=z-297-27*Sin(.027f*x)-13*fold;
            float ridge=Max(67-Abs(s-17)*.76f,Max(82-Abs(s-66)*1.06f,97-Abs(s+58)*.94f));
            float ripple=.0f,amp=27,scale=.033f;
            for(int k=0;k<5;k++){
                ripple+=amp*(.29f-1.76f*Abs(N(s+3.1f*high,run*.51f,scale)));
                scale*=2.17f;amp*=.5f;
            }
            float elevation=ridge-1.14f*Abs(run)+ripple+12*fold+6*high;
            float envelope=Hut(x,-97,97,39)*Hut(z,216,351,40);
            pts[j*w+i]=new Vector3(x,Lerp(-203,elevation,envelope),z);
            colors[j*w+i]=new Color(.24f+.51f*high,0,.47f+.31f*fold,.83f+.18f*fold+.011f*ripple);
        }
        Install("Sporn • Nordkar",pts,colors,Grid(w,h),true);
    }
    void GlacierApron(){
        const int rows=35,cols=2*(NX+NZ)+1;
        var v=new Vector3[cols*rows];var color=new Color32[v.Length];
        for(int i=0;i<cols;i++){
            int k=i,x=0,z=0;
            if(k<NX)x=k;
            else if(k<NX+NZ){x=NX;z=k-NX;}
            else if(k<2*NX+NZ){x=2*NX+NZ-k;z=NZ;}
            else z=cols-1-k;
            int n=x+z*(NX+1);
            Vector3 start=new Vector3(West+Step*x,0,South+Step*z);
            var center=new Vector3(0,0,76);
            var direction=(start-center).normalized;
            for(int j=0;j<rows;j++){
                float t=j/(rows-1f);
                float radius=Lerp((start-center).magnitude,351,t*(.65f+.35f*t));
                var vertex=center+direction*radius;
                float a=N(vertex.x,vertex.z,.027f),b=N(vertex.z,vertex.x,.102f);
                float g=Ease(0,.32f,t);
                float val=-82+32*a+5*b-117*Ease(.66f,1,t);
                vertex.y=Lerp(y[n],val,Ease(-.13f,1,t)*g)+g*(2*b-4*Abs(a));
                if(j==0)vertex=new(start.x,y[n],start.z);
                int index=j*cols+i;
                v[index]=vertex;color[index]=Color.Lerp(mask[n],new Color(.19f+a*.4f,.08f,.7f,.82f),g);
            }
        }
        var tris=Grid(cols,rows);System.Array.Reverse(tris);
        Install("Randgletscher",v,color,tris,true);
    }
}
