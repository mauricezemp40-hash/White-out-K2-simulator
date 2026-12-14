using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeGame {
    public bool Free=>phase==Phase.Rock||phase==Phase.Crest||phase==Phase.Rappel;
    public bool Airborne=>phase==Phase.Air||phase==Phase.Hang;
    public float strength=100,hardness,landingBend,peakSpeed,lastImpact,climbMetres;
    public int freeSteps,freeTops,catches;
    public bool shelf;
    public float lineUsed=>Distance(anchor,p+up*.92f);
    Vector3 into,lip,rockStart,crestFrom,crestTo;
    float liftAge,handClock,rockAge,restAt,roughness,slideNoise;
    int limb;
    bool crux;
    public int rockHand,rockPlacements;
    public bool NeedsHand=>phase==Phase.Rock&&p.y>nextHold&&!shelf;
    float nextHold,holdAge;
    Vector3 lastGrip;
    bool HigherGrip(int hand){
        var side=Cross(up,into)*(hand*2-1);
        for(int k=0;k<24;k++){
            // Keep the normal reach first. On a narrow rib, search inwards
            // and across its bevel without extending the climber's arm.
            int row=(k%12)/3;
            var from=p+up*(1.84f-.119f*row)+side*(k<12?.21f+.084f*(k%3):.136f-.077f*(k%3))-into*.29f;
            var ray=k<12?into:(into+side*((k%3-1)*.21f)).normalized;
            if(!Ray(from,ray,1.32f,out var h)||h.normal.y<-.64f)continue;
            var grip=h.point-into*.045f;
            if(Distance(grip-ToolReach,hero.Shoulder(hand))>.69f)continue;
            lastGrip=grip;holdAge=.32f;rockHand=1-hand;
            nextHold=p.y+Lerp(1.43f,.77f,hardness);
            rockPlacements++;strength=Max(3,strength-1.27f);Impact(h.point,12);
            return true;
        }
        if(!world.real||!SeamGrip(hand,out var reach))return false;
        lastGrip=reach;holdAge=.30f;rockHand=1-hand;
        nextHold=p.y+Lerp(1.31f,.72f,hardness);
        rockPlacements++;strength=Max(3,strength-1.2f);Impact(reach,12);
        return true;
    }
    static Vector3 Flat(Vector3 d)=>new Vector3(d.x,0,d.z).normalized;
    static Vector3 Horiz(float deg)=>Quaternion.Euler(0,deg,0)*forward;
    static bool Ray(Vector3 start,Vector3 dir,float len,out RaycastHit hit)=>
        Physics.Raycast(start,dir,out hit,len,RidgeWorld.Collision,QueryTriggerInteraction.Ignore);
    bool FindRock(out RaycastHit best,bool broad=false){
        best=default;
        float score=100;
        for(int k=0;k<(broad?9:3);k++){
            var d=Horiz(view.yaw+((k+1)/2)*(k%2==0?23:-23));
            for(int j=0;j<4;j++){
                var from=p+up*(.28f+j*.397f)-d*.08f;
                if(!Ray(from,d,broad?1.55f:1.39f,out var h)||h.normal.y>.784f||h.normal.y<-.49f)continue;
                float value=h.distance+.25f*Abs(j-2)+(k==0?0:.31f);
                if(score<=value)continue;
                // A ray can graze a corner without the body facing any usable surface.
                var inward=Flat(-h.normal);
                var mount=MountPoint(h,inward);
                if(!ContactBand(mount+up*.04f,inward,out _,out _,out _))continue;
                best=h;score=value;
            }
            if(k==0&&score<1.1f)break;
        }
        return score<4;
    }
    Vector3 MountPoint(RaycastHit hit,Vector3 dir)=>
        p+dir*Clamp(Dot(hit.point-p,dir)-.405f,-.34f,.8f);
    void Grab(RaycastHit hit){
        onSlope=false;ResetReach();into=Flat(-hit.normal);
        if(into.sqrMagnitude<.1f)into=Horiz(view.yaw);
        rockStart=p;climbing=true;phase=Phase.Rock;goingDown=false;
        rockHand=0;nextHold=p.y+3.24f;holdAge=0;hardness=0;
        Velocity=zero;facing=BearingOf(into);view.ToWall(facing,-8);
        handClock=0;limb=0;rockAge=climbMetres=0;crux=false;
        Vector3 goal=SweepSlot(p,MountPoint(hit,into));
        if(!paired||rope.Clear(p+up,goal+up)&&rope.distance+Distance(goal,p)<7.97f)p=goal;
        for(int i=0;i<2;i++){
            handTargets[i]=hero.Hand(i);footTargets[i]=hero.Shoe(i);
        }
        shelf=FindShelf(out lip);
        Say(world.real?"W halten   ·   Klettern      Klicken   ·   Schneller greifen":"W  Hoch   ·   S  Ab   ·   A / D  Queren   ·   F  Loslassen",1.55f);
        Impact(hit.point,12);
    }
    bool FindShelf(out Vector3 place){
        place=p;
        for(int j=0;j<7;j++){
            var from=p+into*(.44f+j*.158f)+up*1.72f;
            if(!Ray(from,down,1.89f,out var hit)||hit.normal.y<.697f)continue;
            var q=hit.point;
            // A sliver of ground beside the first foothold isn't a raised ledge.
            if(Abs(q.y-rockStart.y)<.24f&&Abs(p.y-rockStart.y)<.85f)continue;
            if(Dot(q-p,into)<.33f||!RidgeWorld.InMap(q))continue;
            if(Physics.CheckCapsule(q+up*.34f,q+up*1.56f,.232f,RidgeWorld.Collision))continue;
            if(!Ray(q-into*.154f+up*.27f,down,.56f,out var toe)||toe.normal.y<.52f)continue;
            if(Physics.SphereCast(p+up*1.45f,.18f,up,out _,Max(.02f,q.y-p.y),RidgeWorld.Collision))continue;
            if(Physics.SphereCast(new Vector3(p.x,q.y+.52f,p.z),.2f,into,out _,Distance(Flat(q-p)*Dot(q-p,into),zero),RidgeWorld.Collision))continue;
            place=q;return true;
        }
        return false;
    }
    void Crest(Vector3 goal){
        if(paired&&rope.distance+Distance(goal,p)>7.94f){Say("Nina nachholen   ·   2");return;}
        phase=Phase.Crest;crestFrom=p;crestTo=goal;liftAge=0;toastTime=0;
    }
    void OnRockTop(float dt){
        liftAge=Min(1,liftAge+dt/.79f);
        float t=liftAge;
        bool descending=crestFrom.y>crestTo.y;
        p=Lerp(crestFrom,crestTo,descending?RidgeWorld.Ease(0,.69f,t):RidgeWorld.Ease(.31f,1,t));
        p.y=Lerp(crestFrom.y,crestTo.y,descending?RidgeWorld.Ease(.27f,1,t):RidgeWorld.Ease(0,.73f,t))+.084f*Sin(t*PI);
        if(t>=1){freeTops++;StandAt(crestTo);Impact(p,12);Say("Fester Stand   ·   E an der Kante zum Abseilen",1.9f);}
    }
    public void StandAt(Vector3 q){
        onSlope=false;p=q;Velocity=zero;climbing=goingDown=shelf=false;phase=Phase.Trail;
        HideLine();hero.Reset(p,facing);restAt=seconds;load=0;catchLoad=0;
    }
    // Sample ankles, pelvis and shoulders independently. The nearest protrusion
    // sets clearance, the averaged wall normal steers around convex corners.
    bool ContactBand(Vector3 at,Vector3 dir,out Vector3 body,out Vector3 normal,out float slope){
        float closest=5,highest=0;int found=0;Vector3 weighted=zero;
        normal=-dir;body=at;slope=0;
        var axis=Cross(up,dir);
        for(int j=0;j<7;j++){
            float y=.16f+j*.235f;
            var start=at+up*y-dir*.69f;
            if(!Ray(start,dir,1.91f,out var h)||h.normal.y<-.56f||h.normal.y>.91f)continue;
            float d=h.distance-.69f;
            float need=j<2?.235f:j<5?.367f:.34f;
            closest=Min(closest,d-need);
            weighted+=h.normal;
            slope+=h.normal.y;
            highest=y;found++;
        }
        if(found==0)return false;
        body+=dir*Clamp(closest,-.32f,.32f);
        normal=weighted.normalized;slope/=found;
        return highest>0;
    }
    void RockMotion(Control cmd,float dt){
        rockAge+=dt;
        if(onSlope){SlopeMotion(cmd,dt);return;}
        holdAge=Max(0,holdAge-dt);
        if(cmd.f&&seconds>=blockRelease){Launch(-into*.62f+up*.09f);return;}
        if(cmd.abseil){AnchorHere();return;}
        shelf=FindShelf(out lip);
        if(shelf&&(cmd.jump||world.real&&!cmd.gHold&&cmd.move.y>.35f&&lip.y>=p.y-.06f)){Crest(lip);return;}
        if(world.real&&RestOrReach(cmd,dt,false))return;
        if(!world.real&&NeedsHand){
            bool correct=rockHand==0?cmd.lmb:cmd.rmb;
            string key=prefs.oneHand||rockHand==0?"Linksklick":"Rechtsklick";
            if(correct){
                if(!HigherGrip(rockHand))Say("Griff außer Reichweite   ·   A / D queren oder S tiefer",1.31f);
                else toastTime=0;
            }else if(cmd.lmb||cmd.rmb){Impact(p+up*1.6f,16);strength=Max(3,strength-1.1f);}
            if(NeedsHand&&Abs(cmd.move.x)<.1f&&cmd.move.y>=0){
                strength=MoveTowards(strength,100,dt*(cmd.gHold?16:3));
                tip=key+"   ·   "+(rockHand==0?"Links":"Rechts")+" nachgreifen      A / D   ·   Queren";
                return;
            }
            if(NeedsHand)cmd.move.y=Min(0,cmd.move.y);
        }
        if(holdAge>.14f)return;
        if(cmd.jump){Say("Kein Absatz   ·   Weiter nach oben oder zur Seite",1.1f);return;}
        Vector3 movement=cmd.move.x*Cross(up,into)+cmd.move.y*up;
        bool moving=movement.sqrMagnitude>.02f;
        goingDown=cmd.move.y<-.1f;
        if(goingDown&&world.Floor(p)>=p.y-.12f&&world.FloorNormal(p).y>.66f){
            StandAt(new Vector3(p.x,world.Floor(p),p.z));return;
        }
        if(!moving||cmd.gHold){
            strength=MoveTowards(strength,100,(cmd.gHold?16:6)*dt);
            tip=shelf?"Leertaste   ·   Auf den Absatz steigen":"WASD   ·   Klettern      G   ·   Ruhen      E   ·   Abseilen      F   ·   Lösen";
            return;
        }
        float pace=Lerp(1.27f,.63f,hardness)*(goingDown?1.27f:1)*(cmd.run?1.33f:1);
        if(world.real)pace*=QuickGrip?1.33f:1.1f;
        Vector3 attempt=p+movement.normalized*dt*pace;
        if(!RidgeWorld.InMap(attempt))return;
        if(!ContactBand(attempt,into,out var goal,out var norm,out var grade)&&
           !(world.real&&FollowCorner(attempt,cmd.move.x,out goal,out norm,out grade))){
            if(world.real&&StepOffWall(cmd))return;
            if(shelf&&cmd.move.y>0){tip="Leertaste   ·   Auf den Absatz steigen";return;}
            if(Abs(cmd.move.x)>.12f){
                var turn=Quaternion.AngleAxis(cmd.move.x*21,up)*into;
                if(!ContactBand(attempt,turn,out goal,out norm,out grade)){
                    tip="Außenkante   ·   W hoch oder zurück zur Wand";return;
                }
            }else{tip="Wandende   ·   A / D queren oder E abseilen";return;}
        }
        roughness=Lerp(roughness,Clamp01(Angle(-into,norm)/72),1-Exp(-dt*3));
        float height=Max(0,p.y-rockStart.y);
        hardness=Clamp01(.33f-grade*.49f+.22f*roughness+.48f*RidgeWorld.Ease(1.8f,11,height));
        crux=hardness>.66f;
        var turnTo=Flat(-norm);
        if(turnTo.sqrMagnitude>.4f&&Dot(turnTo,into)>.02f)into=RotateTowards(into,turnTo,1.92f*dt,0);
        facing=BearingOf(into);
        goal=MoveTowards(p,goal,dt*Max(1.65f,pace*1.62f));
        if(cmd.move.y>0&&Physics.SphereCast(p+up*1.5f,.176f,up,out var ceiling,Max(.14f,goal.y-p.y+.18f),RidgeWorld.Collision)){
            if(world.real&&AdjustOverhang(ceiling,dt))return;
            tip="Überhang   ·   A / D zum Queren";return;
        }
        if(paired){
            goal=p+rope.Restrict(goal-p);
            if((goal-p).sqrMagnitude<.0000004f){tip="Seil gespannt   ·   2 nachholen";return;}
        }
        var floor=world.Floor(goal);
        if(goingDown&&floor>goal.y-.055f&&world.FloorNormal(goal).y>.62f){
            goal.y=floor;StandAt(goal);return;
        }
        goal=SweepSlot(p,goal);
        float length=Distance(goal,p);
        p=goal;climbMetres+=length;handClock+=length;
        shelf=FindShelf(out lip);
        strength=Max(0,strength-length*(4.1f+hardness*8.1f)*(cmd.run?1.68f:1));
        if(handClock>.31f){
            handClock-=.31f;limb=1-limb;freeSteps++;
            Impact(handTargets[limb],12);
        }
        if(strength<=0){if(world.real){autoRest=true;return;}Launch(-into*.48f);Say("Griff verloren   ·   G zum Abfangen",1.3f);return;}
        tip=shelf?"Leertaste   ·   Auf den Absatz steigen":strength<25?"Erschöpft   ·   G halten und ruhen":crux?"Steile Wand   ·   G ruhen      E abseilen":"WASD   ·   Klettern      E   ·   Abseilen      F   ·   Lösen";
    }
    void PoseRock(float dt){
        var rightward=Cross(up,into);
        float w=Sin(PI*Clamp01(handClock/.31f));
        for(int i=0;i<2;i++){
            float s=i*2-1;
            bool active=i==limb;
            Vector3 Contact(float y,float x,float standOff){
                var start=p+rightward*x+up*y;
                return Ray(start-into*.49f,into,1.68f,out var h)?
                    h.point-into*standOff:start+into*.27f;
            }
            var hand=Contact(1.54f+(active?.14f*w:-.112f),s*.32f,.043f);
            if(onSlope){
                float advance=.90f+(active?.11f*w:-.019f);
                hand=p+into*advance+rightward*(s*.294f);
                float h=world.Height(hand.x,hand.z);
                if(Ray(hand+up*1.96f,down,2.24f,out var surface))h=surface.point.y;
                hand.y=Clamp(h+.081f,p.y+.72f,p.y+1.52f);
                var toe=p+into*(!active?.21f*w:.036f)+rightward*(s*.145f);
                if(Ray(toe+up*.57f,down,.99f,out var support))
                    slopeBoot[i]=support.point+up*.123f;
                else slopeBoot[i]=toe+up*.12f;
            }
            if(holdAge>0&&i!=rockHand&&phase==Phase.Rock)hand=lastGrip;
            var foot=onSlope?slopeBoot[i]:Contact(.198f+(!active?.21f*w:0),s*.157f,.24f);
            if(phase==Phase.Rappel){
                hand=p+up*(i==0?1.55f:.96f)+into*.21f+rightward*s*.106f;
                foot+=up*.18f;
            }
            if(phase==Phase.Crest){
                hand=crestTo-into*.22f+rightward*s*.31f+up*.086f;
                foot=Lerp(foot,p+up*.12f+rightward*s*.14f,liftAge);
            }
            void Set(ref Vector3 target,Vector3 point,bool moving){
                if(moving||Distance(target,point)>.28f||phase!=Phase.Rock||rockAge<.28f)
                    target=MoveTowards(target,point,dt*4.55f);
            }
            Set(ref handTargets[i],hand,active||holdAge>0);
            Set(ref footTargets[i],foot,!active);
        }
        hero.sway=limb==0?-w:w;
        bool useIce=world.real&&logbook.picks&&phase==Phase.Rock;
        if(useIce){
            var wedge=Quaternion.Euler(0,facing,0)*RidgeBody.TipOffset;
            handTargets[0]-=wedge;handTargets[1]-=wedge;
            hero.Pose(p,handTargets,footTargets,true,0,dt,facing,onSlope?Lerp(34,17,hardness):0);
            handTargets[0]+=wedge;handTargets[1]+=wedge;return;
        }
        hero.Pose(p,handTargets,footTargets,false,phase==Phase.Crest?Sin(PI*liftAge):0,dt,facing,onSlope?Lerp(34,17,hardness):0);
    }
}
