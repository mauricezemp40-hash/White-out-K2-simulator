using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

// Short, conservative physics path. The rendered braid has its own finer curve.
sealed class RidgeLink {
    public const float Length=8;
    public int level;
    public float distance,ratio,stress,curve;
    public int corners=>count-2;
    public readonly Vector3[] points=new Vector3[8];
    int count;
    readonly RidgeWorld world;
    const int Rings=65,Edges=8;
    readonly Mesh mesh;
    readonly MeshRenderer renderer;
    readonly Vector3[] vertices=new Vector3[Rings*(Edges+1)],normals=new Vector3[Rings*(Edges+1)],samples=new Vector3[Rings];
    readonly Vector2[] uv=new Vector2[Rings*(Edges+1)];
    public bool visible {get=>renderer.enabled;set=>renderer.enabled=value;}
    public bool blocked;
    public RidgeLink(RidgeWorld land){
        world=land;
        var go=Kit.Node(land.root,"Zwischen zwei Gurten",Vector3.zero).gameObject;
        mesh=new Mesh{name="Flechtmantel"};mesh.MarkDynamic();
        go.AddComponent<MeshFilter>().sharedMesh=mesh;
        renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=new Material(Resources.Load<Shader>("Braid"));
        var indices=new int[6*(Rings-1)*Edges];int f=0;
        for(int k=0;k<Rings-1;k++)for(int j=0;j<Edges;j++){
            int i=k*(Edges+1)+j,w=i+Edges+1;
            indices[f++]=i;indices[f++]=i+1;indices[f++]=w;indices[f++]=i+1;indices[f++]=w+1;indices[f++]=w;
        }
        mesh.vertices=vertices;mesh.triangles=indices;visible=false;
    }
    public bool Clear(Vector3 a,Vector3 b){
        var d=b-a;
        return d.sqrMagnitude<.002f||!Physics.SphereCast(a,.033f,d.normalized,out _,d.magnitude,RidgeWorld.Collision);
    }
    int release;
    public void Measure(Vector3 from,Vector3 to,List<Vector3> track){
        var old=points[1];int before=count;
        points[0]=from;count=1;distance=0;blocked=false;
        int candidate=track.Count-1;
        Vector3 start=from;
        bool clear=Clear(start,to);
        if(clear&&before>2&&++release<4&&Clear(from,old)&&Clear(old,to)){
            points[count++]=old;distance+=Vector3.Distance(start,old);start=old;
        }
        while(!clear&&count<points.Length-1){
            release=0;
            bool found=false;
            for(int j=0;j<=candidate;j++){
                var alt=track[j];
                if(Vector3.Distance(start,alt)<.05f||!Clear(start,alt))continue;
                var best=alt;
                for(int i=1;i<=7;i++){
                    var x=alt-Vector3.up*(.103f*i);
                    if(!Clear(start,x)||!Clear(x,j==0?to:track[j-1]))break;
                    best=x;
                }
                points[count++]=best;distance+=Vector3.Distance(start,best);start=best;
                found=true;candidate=j-1;break;
            }
            if(!found)break;
            clear=Clear(start,to);
        }
        if(!clear)blocked=true;
        points[count++]=to;
        distance+=Vector3.Distance(start,to);
        ratio=distance/Length;
        if(ratio>=.998f)level=3;
        else if(ratio>=.90f)level=level==3&&ratio>.968f?3:2;
        else if(ratio>=.72f)level=level>=2&&ratio>.87f?2:1;
        else level=level>=1&&ratio>.69f?1:0;
    }
    public Vector3 Restrict(Vector3 move){
        if(count<2||move.sqrMagnitude<1e-9f)return move;
        var separation=points[0]-points[1];
        float along=Vector3.Dot(move,separation.normalized);
        float left=blocked?0:Max(0,Length-distance);
        if(along>0)move-=separation.normalized*(along-Min(left,along*Lerp(1,.26f,RidgeWorld.Ease(.9f,1,ratio))));
        var v=separation+move;
        if(v.magnitude>separation.magnitude+left)move=v.normalized*(separation.magnitude+left)-separation;
        return move;
    }
    public void Render(Vector3 a,Vector3 b,float elapsed,float dt,float load){
        if(count<2)return;
        float target=Max(RidgeWorld.Ease(.71f,1,ratio),load);
        stress=Lerp(stress,target,1-Exp(-dt*9));
        curve=Min(.81f,distance*.27f)*(1-stress*.988f);
        float offset=0;int segment=0;float len=0,total=0;
        Vector3 At(int k)=>k==0?a:k==count-1?b:points[k];
        for(int j=1;j<count;j++)total+=Vector3.Distance(At(j-1),At(j));
        len=Vector3.Distance(a,At(1));
        for(int j=0;j<Rings;j++){
            float unit=(float)j/(Rings-1),s=unit*total;
            while(s>offset+len&&segment<count-2){segment++;offset+=len;len=Vector3.Distance(At(segment),At(segment+1));}
            float t=Clamp01((s-offset)/Max(.00001f,len));
            var start=At(segment);var end=At(segment+1);
            var raw=Vector3.Lerp(start,end,t);
            float bend=4*t*(1-t)*Min(1,len/2);
            var v=raw+new Vector3(.067f*Sin(elapsed*2.1f+unit*8.1f),-1,.036f*Cos(elapsed*1.7f+unit*7.3f))*curve*bend;
            v.y=Max(v.y,Min(raw.y,world.Height(v.x,v.z)+.039f));
            if(j>0&&j<Rings-1&&bend>.01f&&!Clear(samples[j-1],v))v=raw;
            samples[j]=v;
        }
        var axis=Vector3.right;float length=0;
        for(int j=0;j<Rings;j++){
            if(j>0)length+=Vector3.Distance(samples[j-1],samples[j]);
            var tangent=(samples[Min(j+1,Rings-1)]-samples[Max(0,j-1)]).normalized;
            if(Abs(Vector3.Dot(tangent,axis))>.98f)axis=Vector3.up;
            var side=Vector3.Cross(tangent,axis).normalized;
            axis=Vector3.Cross(side,tangent).normalized;
            for(int i=0;i<=Edges;i++){
                float t=(float)i/Edges;int k=j*(Edges+1)+i;
                normals[k]=axis*Cos(t*PI*2)+side*Sin(t*PI*2);
                vertices[k]=samples[j]+normals[k]*.0145f;
                uv[k]=new Vector2(length,t);
            }
        }
        mesh.vertices=vertices;mesh.normals=normals;mesh.uv=uv;mesh.RecalculateBounds();
        visible=true;
    }
}
