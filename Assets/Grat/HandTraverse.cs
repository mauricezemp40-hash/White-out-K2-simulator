using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeGame {
    float waitingForGrip,blockRelease,quickGrip,queuedGrip;
    bool autoRest;
    readonly Vector3[] slopeBoot=new Vector3[2];
    public float GripProgress=>Clamp01(waitingForGrip/.46f);
    public bool RestingGrip=>autoRest;
    public bool QuickGrip=>quickGrip>seconds;
    Vector3 ToolReach=>world.real&&logbook.picks?Quaternion.Euler(0,facing,0)*RidgeBody.TipOffset:zero;
    void ResetReach(){
        waitingForGrip=queuedGrip=quickGrip=0;autoRest=false;
        blockRelease=world.real?seconds+.45f:0;
    }
    // Search relative to the actual shoulder and axe, including a lower grip
    // on a receding slab and holds around either side of a narrow rib.
    bool SeamGrip(int hand,out Vector3 best){
        var shoulder=hero.Shoulder(hand);
        var tip=shoulder+ToolReach;
        var lateral=Cross(up,into)*(hand*2-1);
        best=zero;float cost=100;
        for(int row=0;row<5;row++)for(int side=0;side<5;side++){
            float dx=(side/2+1)*.115f*(side%2==0?-1:1);
            var aim=(into+lateral*(dx*1.35f)+up*(.39f-row*.235f)).normalized;
            var start=tip+lateral*dx*.56f+up*(.18f-row*.079f)-aim*.26f;
            if(!Ray(start,aim,1.11f,out var h)||h.normal.y<-.76f)continue;
            var grip=h.point+h.normal*.042f;
            var delta=grip-tip;
            if(delta.sqrMagnitude>.672f*.672f||Dot(grip-shoulder,into)<-.08f)continue;
            float score=Abs(delta.y-.23f)+.26f*Abs(dx)+.11f*delta.sqrMagnitude;
            if(score<cost){best=grip;cost=score;}
        }
        return cost<10;
    }
    // A high hold gives a long stroke. A low foothold also carries weight,
    // but only permits a short step until the next shoulder search.
    bool AdvanceHold(bool slope){
        if(!slope&&HigherGrip(rockHand))return true;
        if(!slope&&!ContactBand(p,into,out _,out _,out _))return false;
        if(slope&&!Ray(p+up*.29f,down,.68f,out _))return false;
        var contact=slope?p:footTargets[1-rockHand];
        Impact(contact,world.Icy(contact)?17:12);
        rockHand=1-rockHand;rockPlacements++;
        nextHold=p.y+(slope?Lerp(3.3f,1.35f,hardness):.54f);
        sincePick=0;return true;
    }
    bool RestOrReach(Control cmd,float dt,bool slope){
        if(cmd.lmb||cmd.rmb)queuedGrip=seconds+.26f;
        if(strength<3)autoRest=true;
        if(autoRest&&strength>=39)autoRest=false;
        if(autoRest||cmd.gHold){
            strength=MoveTowards(strength,100,dt*(cmd.gHold?24:16));
            tip=autoRest?"Gesichert   ·   Kraft sammeln      G   schneller erholen":"Halt gesichert   ·   G loslassen zum Weitersteigen";
            return true;
        }
        if(!NeedsHand){waitingForGrip=0;return false;}
        bool manual=queuedGrip>seconds;
        if(cmd.move.y>.05f)waitingForGrip=Min(.46f,waitingForGrip+dt);
        if(manual||waitingForGrip>=.459f){
            if(AdvanceHold(slope)){
                if(manual){
                    strength=Min(100,strength+1.75f);quickGrip=seconds+.76f;
                    holdAge=Min(.21f,holdAge);
                }
                queuedGrip=waitingForGrip=toastTime=0;
                return false;
            }
            if(StepOffWall(cmd))return true;
            // On the very edge the old contact can disappear. Try turning
            // towards an adjacent face without stepping into empty space.
            if(!slope&&FollowCorner(p,cmd.move.x,out _,out var n,out _)){
                into=RotateTowards(into,Flat(-n),dt*3,0);facing=BearingOf(into);
            }
            tip="Außenkante   ·   A / D zur nächsten Flanke";
        }else tip="W halten   ·   Automatisch greifen      Mausklick   ·   Sofort greifen";
        if(cmd.move.y>.05f){
            strength=MoveTowards(strength,100,dt*4);return true;
        }
        return false;
    }
    bool FollowCorner(Vector3 at,float side,out Vector3 goal,out Vector3 normal,out float grade){
        float turn=side<0?1:-1;
        for(int i=0;i<8;i++){
            var axis=Quaternion.AngleAxis(turn*(i%2==0?1:-1)*(19+21*(i/2)),up)*into;
            if(!ContactBand(at,axis,out goal,out normal,out grade))continue;
            if(Dot(-normal,axis)<.16f)continue;
            if(!Ray(at+up*.91f-axis*.15f,axis,1.04f,out _)&&
               !Ray(at+up*.32f-axis*.15f,axis,.94f,out _)&&
               !Ray(at+up*1.41f-axis*.15f,axis,1.09f,out _))continue;
            into=axis;
            return true;
        }
        goal=at;normal=-into;grade=0;return false;
    }
    bool StepOffWall(Control c){
        if(c.move.y>.01f&&FindShelf(out var top)){Crest(top);return true;}
        if(TryStepDown(c))return true;
        if(!Ray(p+up*.23f,down,.49f,out var boot)||boot.normal.y<.38f)return false;
        if(boot.normal.y>.76f){
            StandAt(boot.point);Say("Fester Tritt",.8f);return true;
        }
        p=boot.point;EnterSlope(boot.normal);return true;
    }
    bool TryStepDown(Control c){
        if(world.LipDepth(p)>.15f||paired&&rope.distance>7.1f)return false;
        // A low boulder may be entirely below the hands. When leaving the
        // last foothold, probe within a leg's reach for a solid landing.
        var wish=Flat(Cross(up,into)*c.move.x+into*c.move.y);
        for(int k=0;k<14;k++){
            var lateral=k==0?zero:k==1?wish:k==2?-into:k==3?into:k<6?Cross(up,into)*(k==4?1:-1):Horiz(facing+(k-6)*45);
            float reach=k>=6?.61f:k==1?.39f:.32f;
            var foot=p+lateral*reach;
            if(!Ray(foot+up*.24f,down,1.58f,out var step)||step.normal.y<.71f)continue;
            if(world.LipDepth(step.point)>.15f||Distance(p,step.point)>1.42f)continue;
            if(Physics.CheckCapsule(step.point+up*.41f,step.point+up*1.54f,.219f,RidgeWorld.CampMask))continue;
            if(k!=0&&Physics.CapsuleCast(p+up*.43f,p+up*1.46f,.21f,lateral,out _,reach,RidgeWorld.CampMask))continue;
            if(step.point.y>p.y+.05f||step.point.y<p.y-.28f||reach>.55f){Crest(step.point);return true;}
            StandAt(step.point);landingBend=.31f;Impact(p,6);return true;
        }
        return false;
    }
    bool AdjustOverhang(RaycastHit ceiling,float dt){
        if(ceiling.normal.y<-.87f)return false;
        var step=-into*Min(.07f,1.18f*dt);
        if(Physics.CapsuleCast(p+up*.37f,p+up*1.4f,.21f,-into,out _,step.magnitude+.03f,RidgeWorld.CampMask))return false;
        if(!Ray(p+step+up*1.36f,into,.81f,out var hold)||hold.normal.y<-.76f)return false;
        if(paired)step=rope.Restrict(step);
        p=SweepSlot(p,p+step);return true;
    }
    bool CatchUphill(Vector3 dir){
        // A height query starting inside a protrusion can see only the valley
        // below it. Verify a face in front of the boots before falling.
        for(int i=0;i<5;i++){
            var start=p+up*(.18f+.283f*i)-dir*.11f;
            if(!Ray(start,dir,.88f,out var h)||h.normal.y<-.58f||h.normal.y>.805f||
                Dot(-h.normal,dir)<.32f)continue;
            var axis=Flat(-h.normal);
            if(!ContactBand(MountPoint(h,axis),axis,out _,out _,out _))continue;
            Grab(h);return true;
        }
        return false;
    }
}
