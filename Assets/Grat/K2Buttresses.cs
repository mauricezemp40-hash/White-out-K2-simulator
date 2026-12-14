using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

sealed partial class RidgeWorld {
    // Exposed ribs run down the fall line. Their bases extend under the
    // glacier surface. The sloping upper edges carry much more snow than
    // the split faces. A long rib is built up from several offset strata.
    public readonly List<Vector3> plumeSources=new();
    void Buttresses(){
        var randomState=Random.state;
        Random.InitState(440863);
        var rockSkin=new Material(surface){name="K2 • Gneisrippen"};
        rockSkin.SetFloat("_Wall",1);
        rockSkin.SetInt("_ShelterCount",0);
        var chunks=new Dictionary<Vector2Int,IceMesh>();
        int ribs=0;
        float SpineDistance(Vector3 q){
            float d=float.MaxValue;
            var pos=new Vector2(q.x,q.z);
            for(int i=1;i<6;i++){
                var v=new Vector2(resting[i].x,resting[i].z);
                var w=new Vector2(resting[i+1].x,resting[i+1].z)-v;
                float t=Clamp01(Vector2.Dot(pos-v,w)/w.sqrMagnitude);
                d=Min(d,(pos-v-w*t).magnitude);
            }
            return d;
        }
        void Rib(Vector3 p,Vector3 axis,float length,float width,float rise){
            var side=new Vector3(axis.z,0,-axis.x);
            var a=p-axis*(length*.5f);var b=p+axis*(length*.5f);
            float narrow=1-Ease(125,296,Abs(p.z-6051));
            float clear=width*1.54f+Min(23,length*.17f)+13+32*narrow;
            if(Min(SpineDistance(p),Min(SpineDistance(a),SpineDistance(b)))<clear||
                ClosestSite(p,length*.52f+width+7)>=0||AtLip(p))return;
            if(Abs(p.x-12170)<70+length*.55f&&Abs(p.z-6020)<72+length*.55f)return;
            var key=new Vector2Int(FloorToInt(p.x/272),FloorToInt(p.z/272));
            if(!chunks.TryGetValue(key,out var geo))chunks[key]=geo=new IceMesh();
            int start=geo.points.Count;
            float shoulder=R(-.28f,.3f),tilt=R(-.37f,.34f),shear=R(-.22f,.24f);
            float phase=R(0,11),tone=R(.65f,1);
            int along=length>95?22:length>32?15:9;
            const int across=11;
            Vector3 high=p;
            for(int j=0;j<=along;j++){
                float v=j/(float)along;
                float run=(v-.5f)*length;
                float shape=Pow(Max(0,Sin(v*PI)),.49f);
                float tooth=1+.12f*Sin(v*12+phase)+R(-.138f,.122f);
                float arc=.24f*Sin(v*6+phase)+.09f*Sin(v*19)+R(-.065f,.07f);
                var mid=p+axis*run+side*(width*arc);
                float cut=1-Abs(Repeat(v*3.43f+phase,1)-.5f)*.45f;
                float h=rise*shape*cut*tooth;
                float y=Height(mid.x,mid.z);
                for(int k=0;k<across;k++){
                    float u=k switch{0=>-1.26f,1=>-1,2=>-.81f,3=>-.69f,4=>-.42f,5=>-.11f,6=>.19f,7=>.44f,8=>.59f,9=>.89f,_=>1.18f};
                    float level=k switch{0=>-.6f,1=>.03f,2=>.34f,3=>.69f,4=>.87f,5=>1,6=>.89f,7=>.7f,8=>.29f,9=>.09f,_=>-.6f};
                    float bevel=Clamp01(level);
                    float east=u*(.61f+.39f*shape)+shoulder*bevel+R(-.068f,.067f);
                    float offset=rise*shear*bevel;
                    var pt=mid+side*(east*width)+axis*(offset+R(-.26f,.26f)*length/along);
                    float bed=Height(pt.x,pt.z);
                    float cleave=N(pt.x+.38f*pt.z,y+u*width,.091f);
                    bool edge=j==0||j==along||k==0||k==across-1;
                    float ledge=y+h*(level+tilt*u+.22f*cleave)+.24f*(bed-y);
                    pt.y=edge?Min(y,bed)-width*.74f-1:Max(ledge,bed-.23f*width);
                    if(pt.y>high.y)high=pt;
                    geo.points.Add(pt);
                    float snow=Clamp01(.1f+bevel*.48f+cleave*.63f+R(-.21f,.23f));
                    float light=Clamp(tone*(.66f+.34f*bevel+.48f*cleave),.31f,1);
                    geo.color.Add(new Color(.82f+.18f*bevel,0,snow,light));
                    if(j==0||k==0)continue;
                    int id=start+j*across+k;
                    geo.Tri(id-across-1,id-1,id-across);
                    geo.Tri(id-1,id,id-across);
                }
            }
            ribs++;
            if(rise>36&&high.y>1580)plumeSources.Add(high);
        }
        void Spur(Vector3 pos,float scale,int count,float swing){
            var n=Normal(pos.x,pos.z,21);
            var axis=Quaternion.Euler(0,swing,0)*new Vector3(n.x,0,n.z).normalized;
            if(axis.sqrMagnitude<.9f)return;
            var side=new Vector3(axis.z,0,-axis.x);
            for(int i=0;i<count;i++){
                float index=(i+1)/2*(i%2==1?1:-1);
                var anchor=pos+side*(index*scale*.34f)+axis*(scale*R(-.82f,.82f));
                float h=scale*R(.71f,1.27f)*(1-.48f*i/count);
                var q=P(anchor.x,anchor.z);
                if(q.y<412||q.y>3587||AtLip(q))continue;
                Rib(q,Quaternion.Euler(0,R(-11,11),0)*axis,h*R(1.65f,3.58f),h*R(.25f,.6f),h);
            }
        }
        // Central south face, the two sides of the shoulder, and lower ribs
        // overlooking the glacier. Summit and shelters keep their survey levels.
        void Band(float x,float z,float scale,int count,float swing=0)=>Spur(P(x,z),scale,count,swing);
        Band(10402,6300,96,8,-11);Band(10440,5910,82,6,9);
        Band(10883,6256,73,6,-12);Band(11013,6090,84,6,12);
        Band(10182,6105,117,7,12);Band(9998,5690,121,8,-12);
        Band(10862,5544,103,9,-17);Band(11435,5830,104,10,12);
        Band(11115,6540,75,8,-12);Band(11402,6430,87,6,17);
        Band(11976,5834,75,6,-19);Band(12121,5280,89,11,7);
        for(int i=0;i<1610;i++){
            float x=R(8820,13670),z=R(2810,7550);
            var pos=P(x,z);
            if(pos.y<559||pos.y>3490)continue;
            float ny=Normal(x,z,22).y;
            if(ny>.77f||ny<.21f)continue;
            if(N(x,z,.004f)<-.045f||pos.y>3200&&ny>.5f)continue;
            float s=R(9,26)+Clamp01((.78f-ny)*2.6f)*R(14,57);
            Spur(pos,s,Random.Range(3,7),R(-19,19));
        }
        // Smaller outcrops and flakes of the same bedding at human scale.
        // Derive the distribution from the folds on both sides of the spur.
        for(int j=0;j<1760;j++){
            int id=Random.Range(1,6);
            var at=Vector3.Lerp(resting[id],resting[id+1],Random.value);
            float side=Random.value<.5f?-1:1;
            var up=resting[id+1]-resting[id];
            var d=new Vector3(up.z,0,-up.x).normalized;
            var q=at+side*d*R(11,133);
            if(N(q.x,q.z,.017f)<-.09f)continue;
            Spur(P(q.x,q.z),R(2.2f,13.2f),Random.Range(2,5),R(-31,28));
        }
        foreach(var chunk in chunks){
            var g=chunk.Value;
            Install("Gneis "+chunk.Key,g.points.ToArray(),g.color.ToArray(),g.faces.ToArray(),true,null,rockSkin);
        }
        Debug.Log($"K2_RIBS {ribs} blocks • {chunks.Count} tiles • {plumeSources.Count} crests");
        Random.state=randomState;
    }
}
