using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    readonly List<Vector3> rockVerts=new();
    readonly List<Color32> rockColors=new();
    readonly List<int> rockTris=new();
    static float R(float a,float b)=>Random.Range(a,b);
    public readonly List<Vector4> blocks=new(); // horizontal ellipses
    static float Flank(float u,float k)=>Sign(u)*Pow(Abs(u),k);
    void Block(float x,float z,float rx,float rz,float h,float slant,float cap,bool ice=false,bool hard=true){
        var p=P(x,z);
        if(real&&AtLip(p))return;
        if(hard)blocks.Add(new Vector4(x,z,rx,rz));
        if(real&&!ice&&h>.105f){
            Boulder(p,rx,rz,h,slant,cap);return;
        }
        int sides=h<.3f?7:h<2?11:19;
        int begin=rockVerts.Count,firstTri=rockTris.Count;
        float turn=R(-.34f,.34f),tilt=R(-.21f,.21f),aspect=R(.43f,.81f);
        float dx=R(-.31f,.31f),dz=R(-.27f,.27f);
        float seed=R(1,41);
        float[] widths={1,1.03f,.99f,.88f,.73f,.53f,.009f};
        float[] levels={-1.9f,-.03f,.34f,.71f,.916f,1,1.034f};
        for(int j=0;j<levels.Length;j++){
            for(int i=0;i<sides;i++){
                float a=2*PI*i/sides,t=levels[j];
                float width=widths[j]*(1+.11f*Sin(3*a+seed)+.068f*Sin(7*a+seed)+.056f*Sin(j*3.2f+a));
                float u=Flank(Cos(a),aspect)*width,v=Flank(Sin(a),aspect)*width;
                float bend=(j==0?0:Max(0,t));
                float ex=(u+dx*bend*.58f)*rx, ez=(v+dz*bend*.76f)*rz;
                float offset=u*slant+v*tilt+R(-.034f,.034f)*(j==levels.Length-1?.05f:1);
                rockVerts.Add(p+new Vector3(ex*Cos(turn)+ez*Sin(turn),(t+offset)*h,ez*Cos(turn)-ex*Sin(turn)));
                var blanket=Ease(.64f,.97f,t+.26f*cap-.124f*v+.067f*Sin(a*4+seed));
                rockColors.Add(new Color((1-blanket*cap)*R(.7f,1),ice?1-blanket*.63f:0,blanket*cap,.69f+.30f*Clamp01(t+.16f)));
                if(j==0)continue;
                int l=begin+(j-1)*sides+i,k=begin+(j-1)*sides+(i+1)%sides;
                rockTris.Add(l);rockTris.Add(l+sides);rockTris.Add(k);
                rockTris.Add(k);rockTris.Add(l+sides);rockTris.Add(k+sides);
            }
        }
        if(h>1.09f)WeatherBlock(p,begin,firstTri,rx,rz,h,ice,cap);
    }
    void WeatherBlock(Vector3 center,int firstVertex,int start,float rx,float rz,float h,bool ice,float cap){
        float d=Vector2.Distance(new Vector2(center.x,center.z),new Vector2(Trail(center.z,center.x>0?1:-1),center.z));
        int rounds=Abs(center.x)>48?1:d<15?3:2;
        var mid=new Dictionary<ulong,int>();
        int Half(int a,int b){
            ulong key=((ulong)Min(a,b)<<32)|(uint)Max(a,b);
            if(mid.TryGetValue(key,out int picked))return picked;
            int i=rockVerts.Count;
            rockVerts.Add((rockVerts[a]+rockVerts[b])*.5f);
            rockColors.Add(Color.Lerp(rockColors[a],rockColors[b],.5f));
            mid.Add(key,i);return i;
        }
        for(int j=0;j<rounds;j++){
            int end=rockTris.Count;
            for(int i=start;i<end;i+=3){
                int a=rockTris[i],b=rockTris[i+1],c=rockTris[i+2];
                int ab=Half(a,b),bc=Half(b,c),ac=Half(a,c);
                rockTris[i+1]=ab;rockTris[i+2]=ac;
                rockTris.Add(ab);rockTris.Add(b);rockTris.Add(bc);
                rockTris.Add(ac);rockTris.Add(bc);rockTris.Add(c);
                rockTris.Add(ab);rockTris.Add(bc);rockTris.Add(ac);
            }
        }
        float power=Min(.78f,Min(rx,rz)*.165f);
        for(int i=firstVertex;i<rockVerts.Count;i++){
            Vector3 v=rockVerts[i],relative=v-center;
            var axis=new Vector3(relative.x/rx,Max(0,relative.y/h-.21f),relative.z/rz).normalized;
            float x=v.x+.61f*v.z,y=v.y-.22f*v.x-.41f*v.z;
            float a=N(x,y,.37f),b=N(v.z-v.y*.13f,v.x+.76f*v.y,1.49f),g=N(x,y,3.76f);
            float ridge=Abs(N(x*1.12f,y*2.53f,.96f));
            float corner=Clamp01(Abs(relative.x/rx)+Abs(relative.z/rz)-.87f);
            float line=Clamp(.2f-1.47f*ridge,-.29f,.24f);
            float q=a*.89f+b*.41f+g*.24f-line*.51f-corner*.58f;
            Color c=rockColors[i];
            float crown=Ease(.68f,.97f,relative.y/h-.18f*a);
            float snowcap=crown*cap;
            v+=axis*q*power;
            v.y+=power*(a*.52f+.18f*b+snowcap*.48f);
            if(!ice)c.r=Clamp01(c.r+.14f*a-.5f*snowcap+.14f*g);
            c.b=Clamp01(c.b+snowcap*.43f+.24f*b);
            c.a=Clamp01(c.a*.92f+.21f*q+.1f*crown);
            rockVerts[i]=v;rockColors[i]=c;
        }
    }
    void FlushRocks(string name,bool physics){
        var v=rockVerts.ToArray();var c=rockColors.ToArray();var f=rockTris.ToArray();
        // Average adjoining planes before upload. Keep shared indices for the collider.
        var normals=new Vector3[v.Length];
        for(int i=0;i<f.Length;i+=3){
            var n=Vector3.Cross(v[f[i+1]]-v[f[i]],v[f[i+2]]-v[f[i]]).normalized;
            for(int j=0;j<3;j++)normals[f[i+j]]+=n;
        }
        for(int j=0;j<normals.Length;j++)normals[j]=normals[j].sqrMagnitude>.00001f?normals[j].normalized:Vector3.up;
        Install(name,v,c,f,physics,normals);
        rockVerts.Clear();rockColors.Clear();rockTris.Clear();
    }
    void StoneFields(){
        Block(-4.45f,35.8f,8.35f,6.65f,7.64f,-.28f,.91f);
        Block(-1.7f,30,5.35f,3.55f,2.45f,-.23f,.52f);
        Block(-7.3f,42,6.65f,3.22f,5.1f,.31f,.84f);
        Block(16.3f,38,4.07f,6.19f,4.56f,.27f,.55f);
        Block(-8.2f,10.4f,2.67f,2.41f,1.64f,.25f,.98f);
        Block(8.36f,6.14f,2.2f,1.53f,1.35f,.19f,.31f);
        Block(2.9f,72.2f,1.7f,1.19f,2.27f,.31f,.88f);
        Block(3.7f,73.7f,1.89f,1.5f,1.78f,.31f,.85f);
        Block(2,78,6.75f,4.67f,5.08f,.16f,.57f);
        Block(-13,82.6f,3.77f,2.6f,3.12f,.12f,.92f,true);
        Block(-19,91,2.41f,3.5f,5.4f,.18f,.85f,true);
        Block(-34.8f,94,2.4f,4.18f,6.53f,.12f,.96f,true);
        Block(-36.7f,105,2.71f,4.53f,10.56f,-.18f,.82f,true);
        Block(-23.5f,108,2.58f,3.32f,9.4f,-.07f,.97f,true);
        Block(-13.6f,129.5f,2.2f,1.46f,2.76f,.16f,.74f);
        Block(16.4f,132.6f,3,2.2f,3.9f,.17f,.73f);
        Block(6.17f,139.2f,2.88f,1.89f,2.93f,.12f,.7f);
        Block(-8.42f,143.3f,2.62f,3.17f,2.65f,.37f,.9f);
        Block(-8.6f,159,1.9f,3.12f,2.86f,.21f,.58f);
        Block(14.8f,152,2.49f,3.31f,4.6f,.16f,.73f);
        for(int j=0;j<42;j++){
            float z=R(79,119);
            float x=Max(46.86f,RockX(z)+R(7.82f,14));
            Block(x,z,R(1.4f,3.4f),R(1.32f,3.66f),R(2,7.4f),R(-.4f,.31f),R(.22f,.88f),false,false);
        }
        // Serrated shoulders with multiple tilted beds of exposed rock.
        for(int k=0;k<118;k++){
            float z=R(-15,182),x=(Random.value>.5f?1:-1)*R(53,86);
            float h=R(2,19);
            Block(x,z,R(2,8),R(3,13),h*.54f,R(-.31f,.25f),R(.48f,.98f),x<0&&z>82&&z<130,false);
        }
        FlushRocks("Felsköpfe und Eisbruch",true);
        for(int g=0;g<65;g++){
            var seed=g<blocks.Count?new Vector2(blocks[g].x,blocks[g].y):new Vector2(R(-19,16),R(8,72));
            for(int k=0;k<14;k++){
                float a=R(-PI,PI),off=R(.45f,4.2f);
                float x=seed.x+Cos(a)*off,z=seed.y+Sin(a)*off;
                if(z>78&&z<120)continue;
                float r=Pow(Random.value,4)*.33f+.039f;
                if(Abs(Trail(z,1)-x)<1.7f)r*=.24f;
                int mark=rockTris.Count;
                Block(x,z,r,r*R(.63f,1.45f),r*R(.31f,.86f),R(-.25f,.34f),R(.24f,.98f),false,false);
                if(Normal(x,z).y<.85f)rockTris.RemoveRange(mark,rockTris.Count-mark);
            }
        }
        FlushRocks("Moränenschutt",false);
    }
    public Vector3 Deflect(Vector3 candidate,float radius,bool tentsOnly=false){
        int first=tentsOnly?blocks.Count-camps.Count:0;
        for(int i=first;i<blocks.Count;i++){
            var b=blocks[i];
            float rx=b.z+radius,rz=b.w+radius;
            float x=(candidate.x-b.x)/rx,z=(candidate.z-b.y)/rz;
            if(Abs(x)>1||Abs(z)>1)continue;
            float k=Sqrt(x*x+z*z);
            if(k<1&&k>.0001f){
                candidate.x=b.x+rx*x/k;candidate.z=b.y+rz*z/k;
            }
        }
        return candidate;
    }
    public void SetDress(){
        ExpeditionSites();
        var paint=new Color(.64f,.18f,.16f);
        if(Physics.Raycast(P(2.61f,68,1.22f),Vector3.forward,out var patch,7,Collision)){
            var dot=Kit.Ball(root,patch.point+patch.normal*.009f,new(.237f,.179f,.03f),paint);
            dot.rotation=Quaternion.LookRotation(patch.normal);
        }
    }
}
