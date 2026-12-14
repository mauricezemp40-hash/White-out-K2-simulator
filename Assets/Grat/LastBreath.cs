using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeGame {
    public bool Down{get;private set;}
    public bool Fatal{get;private set;}
    public float dropAge{get;private set;}
    public float DropDuration=>Fatal?3.72f:2.28f;
    public float DropFade=>RidgeWorld.Ease(DropDuration-.68f,DropDuration-.05f,dropAge);
    public string DropReason{get;private set;}
    bool violentFall,abyss;
    float fallYaw,fallStartYaw;
    Vector3 fallNormal,dropAim;
    void CollapseAtRest(){
        BeginFallScene(true,false,Airborne||climbing&&!onSlope);
    }
    void BeginFallScene(bool fatal,bool hard,bool noFloor){
        if(Down)return;
        Down=true;Fatal=fatal;violentFall=hard;abyss=noFloor;
        if(fatal)logbook.health=0;
        DropReason=hard?"STURZ":logbook.heat<15?"UNTERKÜHLUNG":logbook.air<12?"SAUERSTOFFMANGEL":"ERSCHÖPFUNG";
        dropAge=0;toastTime=windCountdown=0;
        fallNormal=world.FloorNormal(p);
        if(fallNormal.y<.52f)fallNormal=up;
        fallYaw=fallStartYaw=facing;
        float best=-100;
        for(int i=0;i<8;i++){
            var axis=Horiz(facing+i*45);
            float cost=Dot(axis,Horiz(facing))*.4f;
            for(int j=1;j<=3;j++){
                var q=p+axis*(j*.37f);
                q.y=world.Floor(q);
                cost-=Abs(Dot(q-p,fallNormal))*2;
                if(Physics.CheckSphere(q+up*.31f,.18f,RidgeWorld.CampMask))cost-=4;
            }
            if(cost>best){best=cost;fallYaw=facing+i*45;}
        }
        if(abyss)fallYaw=facing;
        dropAim=cam.transform.forward;
        HideLine();rope.visible=false;
        climbing=onSlope=goingDown=false;phase=Phase.Trail;
        Velocity=zero;view.panorama=view.close=false;
        if(!hard)Impact(hero.Harness,10);
    }
    void DownTick(Control c,float dt){
        float old=dropAge;
        dropAge+=dt;seconds+=dt;
        float knee=violentFall?.23f:.68f;
        if(old<knee&&dropAge>=knee&&!abyss){
            Impact(p,13);
            Absorb(violentFall?8.2f:5.2f);
        }
        if(dropAge>=DropDuration||c.y&&dropAge>.78f){
            bool fatal=Fatal;
            teaEnd=0;
            Down=false;Fatal=false;dropAge=0;
            if(fatal)Evacuate();
            else{
                Recover();Say("Harter Sturz   ·   Zurück am letzten sicheren Stand",3);
                landingBend=.84f;
            }
            return;
        }
        Present(dt,false);
    }
    void FallCamera(){
        var target=hero.Harness*.57f+hero.Hood*.43f;
        var dir=target-cam.transform.position;
        if(dir.sqrMagnitude<.04f)return;
        float t=RidgeWorld.Ease(0,violentFall?.69f:1.13f,dropAge);
        cam.transform.rotation=Quaternion.LookRotation(Vector3.Slerp(dropAim,dir.normalized,t),up);
        cam.fieldOfView=Lerp(cam.fieldOfView,48,RidgeWorld.Ease(.18f,1.52f,dropAge));
    }
}

// Lower the hips over a bent leg, take weight on the forearm, then let
// shoulders, pack and head settle at different times against the local snow.
sealed partial class RidgeBody {
    public void Collapse(Vector3 p,float angle,Vector3 normal,float age,bool impact){
        float t=age*(impact?1.87f:1);
        float knee=RidgeWorld.Ease(.025f,.72f,t);
        float fall=RidgeWorld.Ease(.49f,1.34f,t);
        float settle=RidgeWorld.Ease(1.14f,1.69f,t);
        yaw=angle;
        var q=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(up,normal),knee)*Quaternion.Euler(0,yaw,0);
        root.SetPositionAndRotation(p,q);
        float bounce=Sin(PI*settle)*.032f;
        Vector3 hips=p+q*new Vector3(.09f*fall,.878f-.357f*knee-.292f*fall+bounce,.025f+.18f*fall);
        belt.SetPositionAndRotation(hips,q*Quaternion.Euler(11*knee+56*fall,9*fall,-26*fall));
        torso.SetPositionAndRotation(hips+q*new Vector3(.015f,.04f-.023f*fall,.027f*knee),
            q*Quaternion.Euler(7+29*knee+52*fall-2*settle,13*fall,-7*knee-19*fall));
        pack.SetPositionAndRotation(torso.TransformPoint(0,.063f,-.165f),
            torso.rotation*Quaternion.Euler(-9*Sin(PI*fall),0,6*Sin(PI*settle)));
        head.SetPositionAndRotation(torso.TransformPoint(0,.635f,.021f),
            torso.rotation*Quaternion.Euler(11*knee-26*fall+8*settle,48*fall,-12*settle));
        for(int j=0;j<2;j++){
            float s=j*2-1;
            var foot=new Vector3(.132f*s,.117f,.063f*s);
            foot+=new Vector3(.064f*s*knee+.065f*fall,.028f*knee+.022f*fall,
                -(j==0?.44f:.08f)*knee-(j==0?.09f:.43f)*fall);
            Leg(j,p+q*foot,q*Quaternion.Euler(knee*(j==0?67:11)+fall*(j==0?13:58),s*16,23*s*fall));
            var guard=Shoulder(j)+q*new Vector3(.19f*s,-.54f+.22f*knee,.09f+.38f*knee);
            var rest=p+q*new Vector3(j==0?-.44f:.54f,.126f,j==0?1.09f:.43f);
            Arm(j,Lerp(guard,rest,RidgeWorld.Ease(j==0?.42f:.65f,1.33f,t)),
                q*Quaternion.Euler(-22-49*fall,s*51,8*s),false,true);
        }
    }
}

public partial class Expedition {
    void FallScreen(RidgeGame r){
        float t=r.dropAge;
        float reveal=RidgeWorld.Ease(.59f,1.12f,t);
        float dark=r.DropFade;
        Paper(0,0,W,H,new Color(.012f,.029f,.049f,.26f*reveal+.74f*dark));
        if(reveal<=0)return;
        float x=W*.5f,y=H*.715f;
        Color mist=new(.9f,.96f,1,reveal);
        Color hot=new(1,.67f,.29f,reveal);
        string result=r.Fatal?"GESTORBEN":"HARTER STURZ";
        string where=r.Fatal?RidgeWorld.Stops[r.logbook.checkpoint].ToUpperInvariant():"LETZTER STAND";
        Paper(x-197,y-7,394,109,new Color(.008f,.025f,.046f,reveal*.77f));
        Paper(x-197,y-7,394*(1-t/r.DropDuration),2,hot);
        PrintK(x-190,y,380,24,r.DropReason+"     /     "+RoundToInt(4900+r.p.y).ToString("N0")+" m",16,hot,true,TextAnchor.MiddleCenter);
        PrintK(x-190,y+20,380,44,result,32,mist,true,TextAnchor.MiddleCenter);
        PrintK(x-190,y+61,380,32,"ENTER     /     "+where,17,mist,true,TextAnchor.MiddleCenter);
    }
}
