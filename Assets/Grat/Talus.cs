using UnityEngine;
using static UnityEngine.Mathf;

// Jointed blocks of gneiss. Every exposed plane has its own normal and shares
// its edge positions with adjacent planes, including the collision mesh.
sealed partial class RidgeWorld {
    void Talus(){
        var before=Random.state;
        Random.InitState(79423);
        void Plate(Vector3 bed,float width,float deep,float h,float strike,float pitch,float frost){
            var turn=Quaternion.Euler(0,strike,0);
            float cut=R(.14f,.6f),bevel=R(.17f,.49f),shear=R(-.16f,.16f);
            float tilt=R(-.18f,.18f);
            Vector2[] rim={new(-1+cut,-1),new(1-bevel,-.94f),new(1,-.41f),new(.98f,.67f),
                new(.51f,1),new(-.8f,.93f),new(-1,.69f),new(-1,-.38f)};
            const int count=8;
            var points=new Vector3[count*4+1];
            var tone=new Color[points.Length];
            float vein=R(.68f,.97f);
            for(int k=0;k<count;k++){
                var q=rim[k];float fraction=R(.48f,.9f);
                float top=1+q.x*pitch+q.y*tilt+R(-.07f,.07f);
                float clip=R(.07f,.34f);
                for(int j=0;j<4;j++){
                    float u=j==0?-.83f:j==1?.06f:j==2?fraction:1;
                    var xy=q*(j==3?1-clip:j==2?1.02f:1)+new Vector2(shear,.09f)*u;
                    float rise=top*u;
                    points[j*count+k]=bed+turn*new Vector3(xy.x*width,h*rise,xy.y*deep);
                    tone[j*count+k]=new Color(vein-(j==3?.4f*frost:0),0,j==3?frost:.05f,
                        j==0?.43f:j==1?.65f:j==2?.84f:1);
                }
            }
            points[32]=bed+Vector3.up*h*1.04f;tone[32]=new Color(vein*.61f,0,frost,1);
            int start=rockVerts.Count,tri=rockTris.Count;
            rockVerts.AddRange(points);
            foreach(var shade in tone)rockColors.Add(shade);
            void Face(int a,int b,int c){
                rockTris.Add(start+a);rockTris.Add(start+b);rockTris.Add(start+c);
            }
            for(int k=0;k<count;k++){
                int m=(k+1)%count;
                for(int j=0;j<3;j++){
                    int l=k+j*count,r=m+j*count;
                    Face(l,l+count,r);Face(r,l+count,r+count);
                }
                Face(k+24,32,m+24);
            }
            if(width>.76f){
                // Split shared edges, then erode the rims at two physical scales.
                int steps=width>2.7f?3:width>1.4f?2:1;
                var mid=new System.Collections.Generic.Dictionary<ulong,int>();
                int Split(int a,int b){
                    ulong key=((ulong)Min(a,b)<<32)|(uint)Max(a,b);
                    if(mid.TryGetValue(key,out int found))return found;
                    int id=rockVerts.Count;
                    rockVerts.Add((rockVerts[a]+rockVerts[b])*.5f);
                    rockColors.Add(Color.Lerp(rockColors[a],rockColors[b],.5f));
                    mid.Add(key,id);return id;
                }
                for(int j=0;j<steps;j++){
                    int stop=rockTris.Count;
                    for(int t=tri;t<stop;t+=3){
                        int a=rockTris[t],b=rockTris[t+1],c=rockTris[t+2];
                        int ab=Split(a,b),ac=Split(a,c),bc=Split(b,c);
                        rockTris[t+1]=ab;rockTris[t+2]=ac;
                        Face(ab-start,b-start,bc-start);Face(ac-start,bc-start,c-start);Face(ab-start,bc-start,ac-start);
                    }
                }
                float amp=Min(.62f,width*.19f);
                for(int k=start;k<rockVerts.Count;k++){
                    var pt=rockVerts[k];
                    float r=pt.x+.63f*pt.z,s=pt.y+.33f*pt.x;
                    float a=N(r,s,.46f),b=N(pt.z-.1f*pt.y,s,1.18f),cutline=Abs(N(r,s*2,.94f));
                    var dir=(pt-bed).normalized;
                    rockVerts[k]+=amp*(dir*(a+.59f*b-.54f*cutline)+Vector3.up*(.77f*b+.35f*a));
                    Color color=rockColors[k];color.a*=Clamp01(.91f+.28f*a+.28f*b);
                    color.b=Clamp01(color.b+.68f*b);rockColors[k]=color;
                }
            }
        }
        void Ledge(float x,float z,float extent,float height,float az,float slope){
            var q=Quaternion.Euler(0,az,0);
            var bed=P(x,z);
            float depth=extent*R(.44f,.72f);
            for(int i=0;i<4;i++){
                var offset=q*new Vector3(i*.11f*extent,0,i*.36f*depth);
                Plate(bed+offset,extent*R(.82f,1.07f),depth*.41f,height*(.37f+.222f*i),az+R(-6,6),slope,R(.36f,.94f));
            }
            for(int i=0;i<11;i++){
                float size=extent*R(.078f,.31f);
                var o=bed+q*new Vector3(extent*R(-1.23f,1.18f),0,-depth*R(.33f,1.15f));
                Plate(P(o.x,o.z),size,size*R(.46f,.88f),size*R(.48f,1.3f),az+R(-28,26),slope,.36f);
            }
        }
        Ledge(-10.6f,30.9f,4.3f,5.3f,-11,-.32f);
        Ledge(-8.15f,26.8f,2.28f,2.23f,-24,-.28f);
        Ledge(21.8f,29,3.4f,3.95f,32,.35f);
        Ledge(13.65f,45.1f,3.54f,2.54f,13,.36f);
        Ledge(-9.61f,57,5.5f,4.91f,-40,.41f);
        Ledge(12.1f,65,4.34f,3.81f,13,-.28f);
        Ledge(-18.95f,22.6f,4.4f,3.6f,-24,-.29f);
        Ledge(19.1f,16,4.76f,3.58f,25,.32f);
        Ledge(11.32f,7.7f,1.66f,1.83f,12,-.25f);
        Ledge(7.9f,145,2.44f,2.71f,17,.27f);
        Ledge(-12.5f,151,3.41f,2.98f,-18,-.38f);
        for(int side=-1;side<=1;side+=2)for(int j=0;j<24;j++){
            float z=R(28,78),x=side*R(30,55);
            if(rockTris.Count>390000)FlushRocks("Gneis • "+side+" / "+j,true);
            Ledge(x,z,R(3.2f,7),R(4,12),side*R(10,50),side*R(.12f,.31f));
        }
        FlushRocks("Gneis • Schichtköpfe",true);
        Random.state=before;
    }
}
