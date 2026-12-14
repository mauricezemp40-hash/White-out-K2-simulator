using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    // The hanging fronts are composed of separate calving plates, retreating
    // into the slope behind the lip. Side splits expose the blue core.
    void HangingGlacier(){
        var saved=Random.state;
        Random.InitState(742716);
        var mat=new Material(surface){name="K2 • Hängegletscher"};
        mat.SetInt("_ShelterCount",0);mat.SetFloat("_Serac",1);
        void Front(float x,float z,float yaw,float length,float height,int plates){
            var origin=P(x,z);
            var across=Quaternion.Euler(0,yaw,0)*Vector3.right;
            var forward=Quaternion.Euler(0,yaw,0)*Vector3.back;
            var ice=new IceMesh();
            float spacing=length/plates;
            for(int i=0;i<plates;i++){
                float a=i/(float)plates;
                float at=(a-.5f)*length;
                float thick=height*(.28f+.72f*Sin(a*PI))*(.91f+.094f*Sin(31*a)+R(-.13f,.11f));
                float lip=height*(R(-.046f,.058f)+.17f*Sin(9*a)+.052f*Sin(29*a));
                var basePt=origin+across*at+forward*lip;
                float roll=R(-.17f,.15f);
                float nose=thick*R(.11f,.29f);
                int start=ice.points.Count;
                const int rows=12,cols=10;
                Vector3 crest=basePt;
                for(int j=0;j<cols;j++){
                    float s=j/(cols-1f);
                    float curve=4*s*(1-s);
                    float seam=1-curve;
                    float depth=seam*R(.23f,.54f)+R(-.13f,.09f);
                    float cross=(s-.5f)*spacing*1.62f;
                    var o=basePt+across*cross;
                    float floor=Height(o.x,o.z);
                    float h=thick*(1+.098f*(s-.5f)+R(-.018f,.021f)-.025f*seam);
                    for(int k=0;k<rows;k++){
                        float y=k switch{0=>-.8f,1=>.055f,2=>.22f,3=>.32f,4=>.43f,5=>.68f,6=>.835f,7=>.951f,8=>1f,9=>1.03f,10=>1.09f,_=>-.8f};
                        float f=k switch{0=>.08f,1=>.01f,2=>-.08f,3=>-.092f,4=>.01f,5=>.055f,6=>.076f,7=>.079f,8=>.036f,9=>-.18f,10=>-.72f,_=>-1.08f};
                        float u=Clamp01(y);
                        float offset=nose*u+(f-.38f*depth+R(-.03f,.023f))*thick;
                        var pt=o+forward*offset+across*(spacing*(u*roll+R(-.026f,.029f)));
                        pt.y=floor+y*h+thick*R(-.021f,.025f);
                        if(k==0||k==rows-1)pt.y=Min(floor,Height(pt.x,pt.z))-.47f*thick-.7f;
                        else if(k==10)pt.y=Min(pt.y,Height(pt.x,pt.z)+thick*.49f);
                        if(pt.y>crest.y)crest=pt;
                        ice.points.Add(pt);
                        float rime=k>=7?Clamp01((k-6)*.49f):.025f;
                        float ao=(.58f+.39f*curve)*(.51f+.47f*u)*(k==3?.54f:1);
                        ice.color.Add(new Color(rime,1-depth*.6f,u,ao));
                        if(k==0||j==0)continue;
                        int q=start+j*rows+k;
                        ice.Tri(q-rows-1,q-rows,q-1);ice.Tri(q-1,q-rows,q);
                    }
                }
                // Close both broken edges with a side face, keeping lip
                // elevations continuous right to the edge of each slab.
                for(int end=0;end<2;end++){
                    int first=start+end*(cols-1)*rows;
                    int hub=ice.points.Count;
                    var center=Vector3.Lerp(ice.points[first+4],ice.points[first+10],.49f);
                    center.y=ice.points[first+4].y;
                    ice.points.Add(center);ice.color.Add(new Color(.06f,.81f,.45f,.61f));
                    for(int k=0;k<rows;k++){
                        int a0=first+k,b0=first+(k+1)%rows;
                        if(end==0)ice.Tri(hub,b0,a0);else ice.Tri(hub,a0,b0);
                    }
                }
                if(i%2==0)plumeSources.Add(crest);
            }
            Install("Eisabbruch "+origin,ice.points.ToArray(),ice.color.ToArray(),ice.faces.ToArray(),true,null,mat);
        }
        // High north edge of the diagonal traverse, then the hanging basins
        // on the south face. Leave both sides of the approach accessible.
        Front(11293,6643,18,326,46,12);
        Front(10966,6801,13,197,32,13);
        Front(10720,6468,-16,454,77,11);
        Front(10957,6153,28,438,79,13);
        Front(10224,6028,-19,405,60,9);
        Front(11533,5668,21,502,76,12);
        Front(10581,5561,-6,397,71,11);
        Front(12070,5654,54,192,46,13);
        Front(12525,4955,8,211,57,16);
        Random.state=saved;
    }
}
