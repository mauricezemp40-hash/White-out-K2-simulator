using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    // Eroded fins, perched ledges and fracture faces. Coordinate frame points
    // out of the cliff so overhangs can be modeled independently of the heightfield.
    void Fin(Vector3 origin,float heading,float w,float height,float depth,float shear,float angle,bool ice,bool buried=false){
        var q=Quaternion.Euler(0,heading,0);
        int across=Max(8,Min(49,CeilToInt(w*6)));
        int up=Max(8,Min(59,CeilToInt(height*5)));
        float seed=R(-93,93);
        int first=rockVerts.Count;
        float grit=ice?.093f:.16f;
        for(int k=0;k<=up;k++){
            float v=k/(float)up,f=SmoothStep(0,1,v);
            float cut=absSin(v*7+seed);
            float back=Ease(.78f,1,v);
            for(int i=0;i<=across;i++){
                float u=i/(float)across*2-1;
                float t=u*w*.5f;
                float g=PerlinNoise(seed+3.77f*u+v*.8f,51+v*2.5f)-.5f;
                float grain=PerlinNoise(13+u*7.6f,seed+v*13.1f)-.5f;
                float strata=absSin(19.84f*v+2.1f*u+g*3.41f);
                float top=height*(.061f*Sin(seed+u*3.1f)+.033f*grain+.071f*g);
                float y=(v-.5f)*height+t*angle+top;
                float panel=Ease(1,.42f,Abs(u));
                float blend=panel*Ease(0,.26f,v);
                float shoulder=.17f*cut+grit*(g+grain*.47f+strata*1.13f);
                float z=depth*(blend*(1.15f+shoulder-back*.25f)-.26f-back*.63f);
                float flake=.04f*(g+grain)+.023f*strata;
                var p=origin+q*new Vector3(t+shear*(f-.5f)+flake,y,-z);
                if(buried){
                    // Tuck the perimeter into the solid inner shoulder.
                    float edge=Max(Ease(.74f,1,Abs(u)),Max(Ease(.23f,0,v),Ease(.76f,1,v)));
                    float baseX=RockX(p.z)+1.74f;
                    p.x=Max(p.x,baseX)+edge*1.47f;
                    p.y=Lerp(p.y,Min(p.y,Height(p.x,p.z)-.17f),edge);
                }
                rockVerts.Add(p);
                float snow=Ease(.79f,.96f,v+.07f*g+.044f*grain)+.15f*Ease(.9f,1,strata);
                float shade=Clamp01(.59f+v*.45f+grain*.19f+g*.24f+strata*.054f);
                rockColors.Add(new Color(ice?.085f:(1-snow)*.95f,ice?1-.65f*snow:.01f,.22f+snow*.72f,shade));
                if(i==0||k==0)continue;
                int a=first+(k-1)*(across+1)+i-1;
                int b=a+1,c=a+across+1,d=c+1;
                rockTris.Add(a);rockTris.Add(c);rockTris.Add(b);
                rockTris.Add(c);rockTris.Add(d);rockTris.Add(b);
            }
        }
    }
    static float absSin(float v)=>Abs(Sin(v));
    // Layered rock follows the curved wall, including occluded boundary vertices.
    // Solve each course against the same elevation function used for the boots.
    void Bedding(bool outside){
        int first=rockVerts.Count;
        int rows=outside?93:84,cols=321;
        float side=outside?-1:1;
        for(int i=0;i<=cols;i++){
            float z=86+i*19.7f/cols;
            float x=RockX(z),level=Height(x,z);
            float edge=Hut(z,88,103,1.88f);
            float shoulder=.5f+.52f*Sin(.72f*z)+.35f*Cos(z*1.73f);
            for(int j=0;j<=rows;j++){
                float t=j/(float)rows;
                float rise=t*(outside?12.1f:6.5f);
                float y=level+rise*side;
                float a=.06f,b=9;
                for(int k=0;k<11;k++){
                    float u=(a+b)*.5f;
                    if((Height(x+side*u,z)-y)*side<0)a=u;else b=u;
                }
                float stone=z-y*.28f;
                float broken=N(stone,y,.45f),chip=N(stone,y,2.68f);
                float bed=y+.32f*z+.35f*broken+.06f*chip;
                float joint=Abs(Sin(bed*2.74f+Sin(bed*.87f)+.24f*broken));
                float ledge=Ease(.09f,.35f,joint);
                float column=Abs(N(stone,y*.14f,1.03f));
                float fissure=Ease(.036f,.117f,column+.061f*chip);
                float profile=.072f+.27f*ledge+.16f*fissure+.132f*shoulder+.42f*broken+.16f*chip+.127f*Sin(4.03f*stone);
                float fade=edge*Ease(0,.96f,rise)*Ease(1,.68f,t);
                float depth=Lerp(-.43f,profile,fade);
                float u0=Max(1.18f,b-side*depth);
                float xx=x+side*u0;
                if(fade<.54f)y=Lerp(Min(y,Height(xx,z)-.145f),y,Ease(.04f,.54f,fade));
                rockVerts.Add(new(xx,y,z));
                float glaze=Ease(.11f,.32f,N(z,y*.43f,.38f)+.23f*broken)*Ease(.25f,1,rise);
                float snow=Ease(.09f,.41f,N(stone,y,.81f))*ledge;
                float light=Clamp01(.58f+.2f*fissure+.19f*ledge+.17f*chip+.16f*broken);
                rockColors.Add(new Color(.91f-.44f*snow,.53f*glaze,.15f+.7f*snow,light));
                if(i==0||j==0)continue;
                int m=first+i*(rows+1)+j,r=m-rows-1;
                rockTris.Add(r-1);rockTris.Add(outside?r:m-1);rockTris.Add(outside?m-1:r);
                rockTris.Add(r);rockTris.Add(outside?m:m-1);rockTris.Add(outside?m-1:m);
            }
        }
    }
    void RockBeds(){
        Random.InitState(757);
        // The far bank occupies the far side of the hollow, well below the paths.
        for(int i=0;i<27;i++){
            float x=R(-18,18),z=R(98,115);
            float y=R(-7,9);
            bool glacier=x< -4;
            Fin(new Vector3(x,y,z),R(-21,23),R(5,13),R(23,39),R(2,5),R(-4,5),R(-.93f,.54f),glacier);
        }
        for(int i=0;i<8;i++){
            float x=R(-8,8),z=R(111,119);
            Fin(new(x,15,z),R(-31,31),R(4,10),R(10,23),R(1.4f,3.4f),R(-3,3),R(-.6f,.65f),i<3);
        }
        FlushRocks("Gegenwand • Bruchlinien",true);
        // Blue shaded buttresses outside the usable climbing surface.
        foreach(var face in walls){
            for(int side=-1;side<=1;side+=2)for(int k=0;k<4;k++){
                float x=face.x+side*(face.width+.96f+k*.77f);
                float z=face.z+R(-1,1);
                float h=face.topY-face.baseY;
                Fin(new Vector3(x,face.baseY+h*.41f,z),-side*14,R(2.4f,3.15f),h*R(1,1.64f),R(.73f,1.43f),R(-.75f,.63f),R(-.41f,.53f),face.ice);
            }
        }
        Bedding(false);
        Bedding(true);
        FlushRocks("Fraktur • Wandfuß",true);
        Random.InitState(17639);
    }
}
