using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    // Lateral debris trains and long pressure ridges follow the ice basin.
    void IcefallBands(){
        var state=Random.state;Random.InitState(80355);
        for(int k=0;k<1580;k++){
            float x=R(9160,14110),z=R(1830,5120);
            var mid=P(x,z);
            if(mid.y>865||mid.y<82||ClosestSite(mid,60)>=0||AtLip(mid))continue;
            var n=Normal(x,z,8);
            if(n.y<.85f)continue;
            float flow=N(x,z,.0029f);
            if(Abs(flow)<.101f)continue;
            bool ice=flow>0||mid.y>438;
            var side=new Vector3(.84f+.23f*flow,0,-.49f+.37f*N(x,z,.001f)).normalized;
            float size=ice?R(.72f,4.9f):R(.44f,2.32f);
            int count=ice?7:11;
            for(int i=0;i<count;i++){
                float u=(i-count*.5f)*size*R(1.12f,2.53f);
                float v=R(-size,size)*1.35f;
                float px=x+u*side.x+v*side.z,pz=z+u*side.z-v*side.x;
                float r=size*(.22f+Pow(Random.value,2)*1.16f);
                Block(px,pz,r,r*R(.52f,1.4f),r*R(.47f,ice?2.09f:1.19f),R(-.36f,.26f),R(.27f,.91f),ice,false);
            }
            if(rockTris.Count>180000)FlushRocks("Gletscherschutt "+k,true);
        }
        // A short, accessible rock garden at base, outside the tent footprints.
        for(int s=-1;s<2;s+=2){
            for(int k=0;k<6;k++){
                float x=sites[0].x+s*(16.1f+R(0,5)),z=sites[0].z+3.4f*k+R(-1,1);
                float r=R(1.43f,3.3f);
                Block(x,z,r,r*.88f,r*R(.72f,1.74f),-.29f*s,R(.09f,.49f),false,false);
            }
        }
        if(rockTris.Count>0)FlushRocks("Gletscherrand",true);
        Debug.Log("K2_SCHIST "+stoneCount+" Blender rocks");
        Random.state=state;
    }
}
