using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeGame {
    Transform ladder;
    float span;
    public bool LadderDown=>ladder!=null;
    bool OnRails(Vector3 pos,float margin=.04f){
        if(!ladder)return false;
        var q=ladder.InverseTransformPoint(pos);
        return Abs(q.x)<.29f+margin&&Abs(q.y)<.39f&&q.z>=-margin&&q.z<=span+margin;
    }
    public bool CrossingIce=>world.real&&OnRails(p);
    void PlaceLadder(){
        if(!Standing||OnRails(p)||paired&&OnRails(guest)){
            Say("Die Leiter braucht zwei freie Auflagen");return;
        }
        if(ladder&&OnRails(p,1.73f)){
            ladder.gameObject.SetActive(false);Object.Destroy(ladder.gameObject);ladder=null;
            Say("Leiter eingepackt");Impact(p,4);return;
        }
        var dir=Horiz(view.yaw);float entry=0,exit=0;
        for(int i=1;i<=82;i++){
            float d=i*.1f;var q=p+dir*d;
            if(!world.ContainsSurvey(q))break;
            float drop=world.LipDepth(q);
            if(entry==0&&drop>.9f){entry=d;if(entry>3.9f)break;}
            if(entry>0&&drop<.04f&&d>entry+.65f){exit=d;break;}
        }
        if(exit<=entry){Say("Am Rand quer über die Spalte blicken");return;}
        var a=p+dir*Max(0,entry-1.16f);var b=p+dir*(exit+.84f);
        a.y=world.Height(a.x,a.z);b.y=world.Height(b.x,b.z);
        if(Distance(a,b)>7.6f||Abs(a.y-b.y)>2.25f||world.FloorNormal(a).y<.72f||world.FloorNormal(b).y<.72f){
            Say("Zu steil oder zu breit   ·   Andere Auflage suchen");return;
        }
        float lift=.065f;
        for(int i=1;i<30;i++){
            var q=Lerp(a,b,i/30f);
            lift=Max(lift,world.Height(q.x,q.z)-q.y+.036f);
        }
        if(lift>.39f){Say("Unebene Auflage   ·   Weiter seitlich versuchen");return;}
        if(ladder){ladder.gameObject.SetActive(false);Object.Destroy(ladder.gameObject);}
        a+=up*lift;b+=up*lift;
        span=Distance(a,b);Velocity=zero;
        ladder=Kit.Node(world.root,"Alu • Spaltenleiter",a);
        ladder.rotation=Quaternion.LookRotation(b-a,up);
        var alloy=new Color(.54f,.63f,.67f);var cap=new Color(.82f,.18f,.026f);
        foreach(int side in new[]{-1,1}){
            float x=side*.26f;
            Kit.Box(ladder,new(x,-.04f,span*.5f),new(.043f,.078f,span),alloy);
            foreach(float z in new[]{.1f,span-.1f,span*.5f}){
                Kit.Box(ladder,new(x,-.04f,z),new(.059f,.093f,.18f),cap);
            }
            Kit.Rod(ladder,new(x*1.18f,-.04f,-.12f),new(x*1.18f,-.04f,span+.12f),.013f,cap);
        }
        int steps=CeilToInt(span/.276f);
        for(int i=0;i<steps;i++)Kit.Box(ladder,new(0,-.024f,(i+.5f)*span/steps),new(.52f,.044f,.071f),alloy);
        var solid=ladder.gameObject.AddComponent<BoxCollider>();solid.center=new(0,-.044f,span*.5f);
        solid.size=new(.55f,.088f,span);ladder.gameObject.layer=RidgeWorld.Layer;
        Physics.SyncTransforms();
        if(OnRails(p))p.y=world.Floor(p);
        Impact(p,4);Say("Leiter liegt   ·   G halten und geradeaus gehen",2.6f);
    }
    bool RailStep(Vector3 next,ref float rise){
        if(!ladder)return false;
        var v=ladder.InverseTransformPoint(next);
        if(Abs(v.x)>.277f||v.z<0||v.z>span||Abs(v.y)>.45f)return false;
        rise=ladder.TransformPoint(v.x,0,v.z).y-p.y;return true;
    }
}
