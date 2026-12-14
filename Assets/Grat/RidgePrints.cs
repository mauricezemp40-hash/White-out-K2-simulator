using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed class RidgePrints {
    readonly RidgeWorld terrain;
    readonly Material material;
    const int Rows=7,Cols=5,Stride=Rows*Cols;
    readonly Vector3[] points=new Vector3[144*Stride];
    readonly Color32[] weights=new Color32[144*Stride];
    readonly Vector2[] uv=new Vector2[144*Stride];
    readonly int[] tris=new int[144*(Rows-1)*(Cols-1)*6];
    readonly Mesh active;
    int count;
    bool changed;
    public RidgePrints(RidgeWorld world){
        terrain=world;material=new Material(Resources.Load<Shader>("Trace"));
        var seed=Random.state;Random.InitState(8651);
        for(int i=0;i<144;i++)Quad(i);
        // A faint, older trail. Both approaches split before the red paint.
        if(!terrain.real)foreach(int route in new[]{-1,1}){
            Vector3 last=terrain.P(0,0);
            float walk=0,spacing=.5f;
            int n=0;
            for(float z=route<0?0:66;z<154;z+=.13f){
                var at=terrain.P(RidgeWorld.Trail(z,route),z);
                var d=at-last;last=at;walk+=d.magnitude;
                if(walk<spacing||terrain.Normal(at.x,at.z).y<.85f)continue;
                spacing=Random.Range(.41f,.73f);walk=0;
                n++;
                bool lost=z>10&&z<55&&Sin(z*.46f+route)<-.54f;
                if(lost||Random.value<.16f)continue;
                var angle=Atan2(d.x,d.z)*Rad2Deg;
                float side=.17f*Sin(z*.52f)+.102f*(n%2==0?1:-1)+Random.Range(-.044f,.044f);
                Stamp(at+Quaternion.Euler(0,angle,0)*right*side,angle+Random.Range(-7,7),Random.Range(.27f,.57f));
                if(count==144)Bake();
            }
        }
        if(!terrain.real)for(int i=0;i<38;i++){
            var v=terrain.P(Random.Range(-3.49f,2.23f),Random.Range(-4.21f,1.87f));
            Stamp(v,Random.Range(-92,50),Random.Range(.19f,.71f));
        }
        if(!terrain.real)foreach(var door in terrain.camps){
            float top=door.z>130?153:4;
            Vector3 path=door-terrain.P(0,top);
            float yaw=Atan2(path.x,path.z)*Rad2Deg;
            for(float j=.28f;j<path.magnitude-1.92f;j+=Random.Range(.43f,.66f)){
                var at=door-path+path.normalized*j+Cross(up,path.normalized)*((count%2==0?.14f:-.14f)+Random.Range(-.065f,.065f));
                Stamp(at,yaw+Random.Range(-11,11),Random.Range(.42f,.86f));
                if(count==144)Bake();
            }
        }
        Bake();Random.state=seed;
        active=Make("Neue Spur");active.MarkDynamic();
    }
    void Quad(int i){
        int n=i*Stride,t=i*6*(Rows-1)*(Cols-1);
        for(int j=0;j<Rows;j++)for(int k=0;k<Cols;k++){
            int a=n+j*Cols+k;
            uv[a]=new Vector2((k/(Cols-1f)-.5f)*3.25f,(j/(Rows-1f)-.5f)*3.15f);
            if(j==0||k==0)continue;
            tris[t++]=a-Cols-1;tris[t++]=a-1;tris[t++]=a;tris[t++]=a-Cols-1;tris[t++]=a;tris[t++]=a-Cols;
        }
    }
    public void Stamp(Vector3 at,float angle,float depth){
        if(terrain.real&&(Distance(terrain.sites[0],at)<40||terrain.LipDepth(at)>.12f))return;
        if(count>=144)count=0;
        Vector3 f=Quaternion.Euler(0,angle,0)*forward;
        Vector3 r=Cross(up,f);
        Vector3 light=new Vector3(-.92f,0,-.4f);
        var weight=new Color(.5f+.5f*Dot(light,r),.5f+.5f*Dot(light,f),0,depth);
        int start=count*Stride;
        for(int k=start;k<start+Stride;k++){
            var v=at+r*(uv[k].x*.087f)+f*(.049f+uv[k].y*.164f);
            v.y=(at.z>162?terrain.Floor(v):terrain.Height(v.x,v.z))+.0095f;
            if(terrain.real&&Abs(v.y-at.y)>.45f){
                // Never bridge the mouth of a slot or stretch a print down its wall.
                for(int i=start;i<start+Stride;i++){points[i]=at;weights[i]=default;}
                changed=true;return;
            }
            points[k]=v;weights[k]=weight;
        }
        count++;changed=true;
    }
    Mesh Make(string title){
        var o=Kit.Node(terrain.root,title,zero).gameObject;
        var target=o.AddComponent<MeshFilter>().sharedMesh=new Mesh{name=title};
        target.vertices=points;target.colors32=weights;target.uv=uv;target.triangles=tris;
        var mr=o.AddComponent<MeshRenderer>();mr.sharedMaterial=material;
        mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return target;
    }
    void Bake(){
        Make("Alte Spur");
        count=0;System.Array.Clear(points,0,points.Length);System.Array.Clear(weights,0,weights.Length);
    }
    public void Flush(){
        if(!changed)return;
        active.vertices=points;active.colors32=weights;active.RecalculateBounds();changed=false;
    }
}
