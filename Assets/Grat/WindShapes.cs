using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

// A rolling patch of snow and shale, aligned to the original collision surface.
// World-cell seeds make each patch identical on the return walk.
sealed partial class RidgeWorld {
    const int TileWidth=18,Window=5;
    readonly Mesh[] fieldTiles=new Mesh[Window*Window];
    readonly Vector2Int[] fieldCentres=new Vector2Int[Window*Window];
    readonly List<Vector3> driftVerts=new(6400);
    readonly List<Color32> driftTints=new(6400);
    readonly List<int> driftIndices=new(20000);
    int driftFrame=-1;
    Vector2Int lastField=new(-100,-100);
    public void GroundView(Vector3 at,bool snap){
        if(!real||Time.frameCount==driftFrame&&!snap)return;
        driftFrame=Time.frameCount;
        var centre=new Vector2Int(FloorToInt(at.x/TileWidth),FloorToInt(at.z/TileWidth));
        if(lastField==centre)return;
        lastField=centre;
        for(int z=centre.y-2;z<=centre.y+2;z++){
            for(int x=centre.x-2;x<=centre.x+2;x++){
                var q=new Vector2Int(x,z);
                int i=(x%Window+Window)%Window+Window*((z%Window+Window)%Window);
                if(fieldTiles[i]&&fieldCentres[i]==q)continue;
                fieldCentres[i]=q;
                if(!fieldTiles[i]){
                    var f=Kit.Node(root,"Windschliff "+i,zero).gameObject;
                    var mesh=new Mesh{name="Schnee und Splitter"};mesh.MarkDynamic();
                    f.AddComponent<MeshFilter>().sharedMesh=fieldTiles[i]=mesh;
                    var mr=f.AddComponent<MeshRenderer>();mr.sharedMaterial=surface;
                    mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                }
                SurfaceShapes(x,z,fieldTiles[i]);
            }
        }
    }
    void SurfaceShapes(int x,int z,Mesh mesh){
        mesh.Clear();driftVerts.Clear();driftTints.Clear();driftIndices.Clear();
        var rand=new System.Random(unchecked(x*73856093^z*19349663));
        float Random01()=>(float)rand.NextDouble();
        float V(float a,float b)=>a+Random01()*(b-a);
        void Vertex(Vector3 v,Color32 tint){driftVerts.Add(v);driftTints.Add(tint);}
        void Quad(int a,int b,int c,int d){
            driftIndices.Add(a);driftIndices.Add(c);driftIndices.Add(b);
            driftIndices.Add(b);driftIndices.Add(c);driftIndices.Add(d);
        }
        void Fin(Vector3 center,Vector3 direction,Vector3 across,float length,float width,float depth){
            int first=driftVerts.Count;
            float phase=V(.1f,6.1f);
            int count=Clamp(CeilToInt(length/.23f),7,23);
            for(int i=0;i<=count;i++){
                float t=i/(float)count;
                float taper=Pow(Max(.001f,Sin(t*PI)),.8f);
                float bend=width*(.63f*Sin(t*5+phase)+.21f*Cos(t*11.7f+phase));
                var line=center+direction*((t-.5f)*length)+across*bend;
                float lower=Height(line.x,line.z);
                if(Abs(lower-center.y)>length*.4f||AtLip(line)){
                    int used=driftVerts.Count-first;
                    driftVerts.RemoveRange(first,used);driftTints.RemoveRange(first,used);return;
                }
                float scale=depth*taper*V(.72f,1.15f);
                for(int j=0;j<5;j++){
                    float offset=j==0?-.64f:j==1?-.37f:j==2?-.16f:j==3?.29f:.65f;
                    var pt=line+across*(width*(.22f+.78f*taper)*offset);
                    float floor=Height(pt.x,pt.z);
                    float exposure=j==0||j==4?-.014f:j==1?.43f*scale:j==2?scale:.21f*scale;
                    pt.y=floor+exposure-.003f;
                    byte shadow=j==1?(byte)197:j==2?(byte)255:(byte)232;
                    Vertex(pt,new Color32(18,9,198,shadow));
                }
            }
            for(int i=0;i<count;i++)for(int j=0;j<4;j++){
                int a=first+i*5+j;
                Quad(a,a+5,a+1,a+6);
            }
        }
        void Plate(Vector3 c,Vector3 a,Vector3 b,float h,bool slate){
            int start=driftVerts.Count;
            float lean=V(-.46f,.46f);
            byte tone=(byte)V(174,254);
            for(int k=0;k<6;k++){
                float angle=k*PI/3+V(-.24f,.24f),r=V(.64f,1.22f);
                var offset=(a*Cos(angle)+b*Sin(angle))*r;
                var edge=c+offset;
                edge.y=Height(edge.x,edge.z)-.019f;
                var crown=c+offset*V(.47f,.83f)+a*.19f;
                crown.y=Height(crown.x,crown.z)+h*(.76f+lean*Cos(angle));
                Color32 cold=slate?new Color32(248,0,12,(byte)(tone*.68f)):new Color32(162,249,74,(byte)(tone*.72f));
                Color32 light=slate?new Color32(237,3,18,tone):new Color32(69,174,183,tone);
                Vertex(edge,cold);Vertex(crown,light);
            }
            for(int k=0;k<6;k++){
                int m=start+2*k,n=start+2*((k+1)%6);
                Quad(m,n,m+1,n+1);
            }
            for(int k=1;k<5;k++){
                driftIndices.Add(start+1);driftIndices.Add(start+3+2*k);driftIndices.Add(start+1+2*k);
            }
        }
        for(int j=0;j<34;j++){
            var p=P((x+Random01())*TileWidth,(z+Random01())*TileWidth);
            if(!ContainsSurvey(p)||AtLip(p)||Distance(sites[0],p)<34)continue;
            var slope=Normal(p.x,p.z,.44f);
            if(slope.y<.49f)continue;
            float coverage=N(p.x,p.z,.076f)+.57f*N(p.x,p.z,.024f);
            float phase=V(-.21f,.21f)+.38f+1.16f*N(p.x,p.z,.028f);
            var axis=new Vector3(Cos(phase),0,Sin(phase));var cross=Cross(axis,up);
            if(slope.y>.84f&&coverage>-.093f&&j<21){
                float size=V(1.4f,4.65f);
                Fin(p,axis,cross,size,size*V(.081f,.23f),V(.031f,.089f));
                if(j%3==1)Fin(p+cross*.47f,axis,cross,size*.68f,size*.083f,.042f);
            }else if(coverage<-.086f){
                bool stone=p.y>490?slope.y<.78f||coverage<-.25f:coverage<-.31f;
                float radius=V(.082f,.258f);
                for(int k=0;k<5;k++){
                    var loc=p+axis*V(-.95f,.95f)+cross*V(-.35f,.35f);
                    if(AtLip(loc))continue;
                    float scale=radius*(k==0?1:V(.19f,.72f));
                    Plate(loc,axis*scale,cross*(scale*V(.39f,.86f)),scale*V(.22f,.37f),stone);
                }
            }
        }
        if(driftVerts.Count==0)return;
        mesh.SetVertices(driftVerts);mesh.SetColors(driftTints);
        mesh.SetTriangles(driftIndices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
    }
}
