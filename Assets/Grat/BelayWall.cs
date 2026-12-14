using UnityEngine;
using static UnityEngine.Mathf;
using Face=RidgeWorld.Face;

// A contact is in world space. Moving the camera never moves a planted point.
// Requests, limb trajectories and body travel are deliberately separate.
sealed partial class RidgeGame {
    public enum Phase { Trail, Align, Wall, Mantle, Backstep, Retreat, Slide, Rock, Crest, Air, Hang, Rappel }
    public enum Grip { Loose, Swing, Set, Recoil }
    public struct Target {
        public Vector3 point,handle,normal;
        public float score;
        public int triangle,id;
        public bool good;
        public string why;
    }
    public sealed class Arm {
        public Grip state;
        public Target hit,preview;
        public float reserve=100,time,burden;
        public bool Held=>state==Grip.Set;
        public Vector3 start,contact;
        public int tries;
        public void Clear(){state=Grip.Loose;time=0;burden=0;}
    }
    public readonly Arm[] arms={new(),new()};
    public readonly Vector3[] handTargets=new Vector3[2],footTargets=new Vector3[2];
    public Phase phase;
    public Face wall;
    public float reachError;
    public int rejected,loaded,sideSteps,mantles,downMoves;
    public bool upper,goingDown;
    public bool Ready=>arms[0].Held&&arms[1].Held;
    public bool Landing=>phase==Phase.Wall&&Ready&&p.y>=wall.topY-1.641f;
    public bool AtBottom=>p.y<=wall.baseY+.044f;
    public bool Busy=>arms[0].state==Grip.Swing||arms[1].state==Grip.Swing;
    public int sequence;
    public float lateralTravel;
    float blendTime,slipped,startingX;
    Vector3 transferFrom,transferTo,foothold,lastSteady;
    int movingBoot=-1,nextBoot;
    Vector3 bootFrom,bootTo;
    float bootArc;
    int buffer=-1;
    int lastStroke=1;
    float bootBrace,blockedSince,settling;
    public int bootSteps;
    public float toeError;
    readonly Vector3[] toePoints=new Vector3[2];
    readonly bool[] support=new bool[2];
    public float savedHeight,strokeLean;
    public int nextSide=>arms[0].Held==arms[1].Held?1-lastStroke:arms[0].Held?1:0;
    float queuedUntil;
    bool atWall;
    bool FindFace(out Face chosen,out bool above){
        foreach(var f in world.walls){
            if(p.y<f.baseY-.55f||p.y>f.topY+.57f)continue;
            bool top=p.y>=f.topY-.38f;
            if(!f.Within(p,2.7f)||Abs(p.x-f.x)>f.width-.35f)continue;
            if((top||p.y<=f.baseY+.36f)&&Abs(p.z-f.Entrance(top))<2.55f){
                chosen=f;above=top;return true;
            }
        }
        chosen=default;above=false;return false;
    }
    public Vector3 BodyPoint(float x,float h){
        var v=world.FacePoint(wall,x,h);
        return v-Vector3.forward*.315f;
    }
    Vector3 FootAt(int j,float rise=0,float traverse=0){
        var local=RidgeBody.BootRotation(j)*RidgeBody.Crampon;
        float x=p.x+traverse+(j*2-1)*.136f+local.x;
        float y=p.y+(j==0?.142f:.198f)+rise;
        // Sample a real tooth-width pocket. Pin the front of the boot, not its pivot.
        float best=-10;
        Vector3 picked=Vector3.zero;
        for(int probe=0;probe<5;probe++){
            float xx=x+(probe==3?-.033f:probe==4?.033f:0);
            float h=Clamp(y+(probe==1?.054f:probe==2?-.022f:0),wall.baseY+.032f,wall.topY-.03f);
            var v=world.FacePoint(wall,xx,h);
            var n=world.Normal(xx,v.z,.032f);
            float score=Clamp(n.y,0,.6f)-.18f*Abs(n.x)-(probe==0?0:.093f);
            if(n.z>-.55f||score<=best)continue;
            if(!Physics.Raycast(v-Vector3.forward*.141f,Vector3.forward,out var hit,.181f,RidgeWorld.Collision)||
                Vector3.Distance(hit.point,v)>.027f)continue;
            best=score;picked=hit.point;
        }
        support[j]=best> -8;
        if(!support[j])picked=world.FacePoint(wall,x,y);
        toePoints[j]=picked;
        return picked-local;
    }
    void EnterFace(Face target,bool top){
        wall=target;upper=goingDown=top;
        transferFrom=p;foothold=p;
        float x=Clamp(p.x,wall.x-wall.width+.93f,wall.x+wall.width-.93f);
        transferTo=BodyPoint(x,top?wall.topY-1.579f:wall.baseY+.013f);
        startingX=x;savedHeight=transferTo.y;
        bootBrace=x;blockedSince=settling=0;lastStroke=1;strokeLean=0;
        phase=Phase.Align;climbing=true;blendTime=0;Velocity=Vector3.zero;
        view.ToWall(0,top?12:-4);view.zoom=0;
        facing=0;movingBoot=-1;nextBoot=0;buffer=-1;
        for(int i=0;i<2;i++){
            arms[i].Clear();handTargets[i]=hero.Hand(i);
            footTargets[i]=hero.Shoe(i);
        }
        Say(top?"Abklettern   ·   Beide Hände setzen, dann S":prefs.oneHand?"Linksklick   ·   Abwechselnd greifen":"Linksklick und Rechtsklick   ·   Beide Hände setzen",2.6f);
    }
    void EndFace(Vector3 at,bool up){
        p=at;facing=up?0:180;
        Velocity=Vector3.zero;climbing=false;phase=Phase.Trail;
        foreach(var arm in arms)arm.Clear();
        lastSteady=p;view.close=false;
        var next=world.P(RidgeWorld.Trail(at.z+(up?3:-3),wall.ice?-1:1),at.z+(up?3:-3));
        view.ToWall(Atan2(next.x-p.x,next.z-p.z)*Rad2Deg,up?6:21);
        hero.Reset(p,facing);buffer=-1;
    }
    void Transfer(Phase state,Vector3 goal){
        phase=state;blendTime=0;transferFrom=p;transferTo=goal;buffer=-1;movingBoot=-1;
        for(int j=0;j<2;j++)arms[j].Clear();
    }
    void TransferTick(float dt){
        bool up=phase==Phase.Mantle;
        bool approach=phase==Phase.Align;
        bool lip=up||approach&&upper||phase==Phase.Retreat&&upper;
        float duration=Max(lip?1.05f:approach?.52f:.57f,Vector3.Distance(transferFrom,transferTo)*.52f);
        blendTime=Min(1,blendTime+dt/duration);
        float a=SmoothStep(0,1,blendTime);
        p=Vector3.Lerp(transferFrom,transferTo,a);
        if(lip){
            bool rising=transferTo.y>transferFrom.y;
            float u=rising?blendTime:1-blendTime;
            var lo=rising?transferFrom:transferTo;
            var hi=rising?transferTo:transferFrom;
            p.y=Lerp(lo.y,hi.y,RidgeWorld.Ease(0,.71f,u))+.064f*Sin(PI*u);
            p.z=Lerp(lo.z,hi.z,RidgeWorld.Ease(.35f,1,u));
        }
        for(int j=0;j<2;j++){
            float s=j*2-1;
            Vector3 free=p+new Vector3(s*.33f,1.196f,.19f);
            if(lip&&blendTime<.8f)free=Vector3.Lerp(free,new Vector3(p.x+s*.282f,wall.topY-.02f,wall.Back-.18f),Sin(PI*blendTime));
            handTargets[j]=Vector3.MoveTowards(handTargets[j],free,dt*3.7f);
            Vector3 foot=approach?FootAt(j):p+new Vector3(.13f*s,.12f,0);
            footTargets[j]=Vector3.MoveTowards(footTargets[j],foot+Vector3.up*Max(0,Sin(PI*2*blendTime+j*PI))*.25f,dt*3.52f);
        }
        if(blendTime<1)return;
        if(approach){
            phase=Phase.Wall;lastSteady=p;bootArc=0;
            for(int j=0;j<2;j++)footTargets[j]=FootAt(j);
        }else{
            if(up)mantles++;else if(phase==Phase.Backstep)downMoves++;
            EndFace(transferTo,up||phase==Phase.Retreat&&upper);
        }
    }
    static readonly Vector4[] faultMap={
        new(-25.52f,13.13f,.17f,.295f),new(-25.59f,14.67f,1.15f,.76f),new(-30.67f,24.76f,.97f,1.08f)
    };
    static bool Weak(float x,float y){
        foreach(var band in faultMap){
            float b=(y-band.y)/band.w, a=(x-band.x)/band.z+.1f*Sin(y*21)+.38f*b;
            if(a*a+b*b<.94f)return true;
        }
        return false;
    }
    public float TargetHeight(bool below)=>wall.ice?(below?1.51f:2.014f):(below?1.164f:1.666f);
    public float MinLock=>wall.ice?1.557f:1.222f;
    public float MaxLock=>wall.ice?2.016f:1.68f;
    float AimX(){
        var ray=cam.ViewportPointToRay(new Vector3(.5f,.565f,0));
        if(Abs(ray.direction.z)<.2f)return Sign(ray.direction.x)*.48f;
        float plane=world.FacePoint(wall,p.x,p.y+1.61f).z;
        float t=(plane-ray.origin.z)/ray.direction.z;
        var hit=ray.GetPoint(t);
        float dx=hit.x-p.x-view.shoulder*.67f/Cos(view.oblique*Deg2Rad)-Tan(view.oblique*Deg2Rad)*(plane-p.z);
        var intended=Quaternion.Euler(0,-view.oblique,0)*ray.direction;
        return Clamp(dx*.31f+intended.x*3.02f,-.41f,.41f);
    }
    public Target Candidate(int j,Vector2 wish){
        float dir=j*2-1;
        bool lower=wish.y<-.2f||wish.y<.2f&&goingDown;
        float bias=Clamp(AimX()+wish.x*.17f,-.31f,.31f);
        float center=p.x+dir*.245f+bias;
        float request=p.y+TargetHeight(lower)+Clamp(((lower?12:-4)-view.pitch)*.009f,-.1f,.073f);
        float low=p.y+MinLock-.06f,high=Min(p.y+MaxLock+.016f,wall.topY-.012f);
        request=Clamp(request,low,high);
        var best=new Target{why="Außer Reichweite",score=-1};
        Vector3 shoulder=hero.Shoulder(j);
        for(int k=0;k<9;k++){
            float x=center+((k+1)%3-1)*.071f;
            float y=Clamp(request+(k/3==1?.052f:k/3==2?-.052f:0),low,high);
            Vector3 point=world.FacePoint(wall,x,y);
            Vector3 normal=world.Normal(x,point.z,.037f);
            var target=new Target{point=point,id=wall.id,normal=normal,score=-.1f};
            target.handle=wall.ice?point-RidgeBody.TipOffset:point-Vector3.forward*.062f;
            float distance=Vector3.Distance(shoulder,target.handle);
            float rel=(x-p.x)*dir;
            target.good=false;
            if(Abs(x-wall.x)>wall.width-.54f)target.why="Rand der Stufe";
            else if(rel<-.065f||rel>.61f)target.why="Hand weiter innen ansetzen";
            else if(distance>RidgeBody.Reach||distance<.135f)target.why="Außer Reichweite";
            else if(normal.z>-.55f)target.why="Keine tragende Fläche";
            else if(wall.ice&&Weak(x,y))target.why="Sprödes Eis";
            else {
                Vector3 start=point-Vector3.forward*.28f;
                if(!Physics.Raycast(start,Vector3.forward,out var hit,.35f,RidgeWorld.Collision)||Abs(hit.point.z-point.z)>.035f)
                    target.why="Kante verdeckt";
                else {
                    target.triangle=hit.triangleIndex;
                    Vector3 route=target.handle-shoulder;
                    if(Physics.SphereCast(shoulder,.032f,route.normalized,out _,Max(0,route.magnitude-.061f),RidgeWorld.Collision))
                        target.why="Kein Raum für den Arm";
                    else target.good=true;
                }
            }
            if(k==0&&!target.good&&target.why=="Sprödes Eis")return target;
            if(!target.good){if(k==0)best=target;continue;}
            float aim=1-Clamp01((Abs(x-center)+Abs(y-request))/.23f);
            float utility=1-Clamp01(Abs(y-request)*3);
            float continuity=1-Clamp01(Vector3.Distance(target.point,arms[j].preview.point)*3);
            target.score=.35f*aim+.25f*(1-distance/RidgeBody.Reach)+.2f*Abs(normal.z)+.12f*utility+.08f*continuity;
            if(target.score>best.score)best=target;
        }
        return best;
    }
    void Request(int j){
        var arm=arms[j];
        if(arm.reserve<8){Say("Hand entlasten   ·   Kurz ruhen",1.4f);return;}
        if(arm.state==Grip.Recoil)return;
        if(arm.Held&&!arms[1-j].Held&&!AtBottom&&!arm.preview.good){
            Say("Letzter Halt   ·   Zuerst die freie Hand setzen",1.22f);return;
        }
        lastStroke=j;
        arm.start=handTargets[j];arm.hit=arm.preview;arm.time=0;arm.state=Grip.Swing;
        arm.reserve=Max(0,arm.reserve-2);arm.tries++;
    }
    Vector3 RestHand(int j)=>p+new Vector3((j*2-1)*.31f,wall.ice?1.21f:1.09f,.15f);
    void TickArm(int j,float dt,bool exerting){
        var arm=arms[j];
        arm.time+=dt;
        float demand=arm.Held?(exerting?(arms[1-j].Held?1.55f:3.45f):0):0;
        arm.burden=Lerp(arm.burden,demand,1-Exp(-dt*6));
        if(demand>0)arm.reserve=Max(0,arm.reserve-dt*demand);
        else if(arm.time>.63f)arm.reserve=Min(100,arm.reserve+dt*6);
        if(arm.state==Grip.Swing){
            float t=Clamp01(arm.time/.245f);
            var arc=Vector3.up*.072f-Vector3.forward*.15f;
            var hand=Vector3.Lerp(arm.start,arm.hit.handle,SmoothStep(0,1,t))+arc*Sin(PI*t);
            if(wall.ice){
                var segment=hand-handTargets[j];
                if(segment.magnitude>.0001f&&Physics.SphereCast(handTargets[j]+RidgeBody.TipOffset-Vector3.forward*.012f,.008f,
                        segment.normalized,out var hit,segment.magnitude,RidgeWorld.Collision)&&Vector3.Distance(hit.point,arm.hit.point)>.06f){
                    arm.hit.good=false;arm.hit.why="Überhang im Weg";
                }
            }
            handTargets[j]=hand;
            if(t>=1){
                if(arm.hit.good){
                    arm.state=Grip.Set;arm.contact=arm.hit.point;loaded++;
                    Impact(arm.contact,wall.ice?1:0);toastTime=0;
                }else{
                    arm.reserve=Max(0,arm.reserve-4);arm.state=Grip.Recoil;arm.time=0;rejected++;
                    Impact(arm.hit.point,2);
                    Say(arm.hit.why=="Sprödes Eis"?(wall.id==0&&arm.hit.point.y>13.57f?"Sprödes Eis   ·   Mit A nach links versetzen":wall.id==1?"Sprödes Eis   ·   Mit D nach rechts versetzen":"Eis bricht   ·   Etwas weiter innen ansetzen"):arm.hit.why,1.62f);
                }
            }
        }else if(arm.state==Grip.Recoil){
            float t=Clamp01(arm.time/.27f);
            handTargets[j]=Vector3.Lerp(arm.hit.handle,RestHand(j),t)-Vector3.forward*(Sin(PI*t)*.09f);
            if(t>=1)arm.Clear();
        }else if(arm.Held){
            handTargets[j]=arm.hit.handle;
            if(arm.reserve<=.01f){arm.Clear();Say("Hand erschöpft   ·   Kraft sammeln");}
        }else handTargets[j]=Vector3.MoveTowards(handTargets[j],RestHand(j),dt*3.45f);
    }
    bool CanStretch(Vector3 point){
        for(int i=0;i<2;i++){
            if(!arms[i].Held)continue;
            var shoulder=hero.Shoulder(i)+point-p;
            if(Vector3.Distance(arms[i].hit.handle,shoulder)>RidgeBody.Reach+.003f)return false;
        }
        return true;
    }
    float LegSpan(Vector3 root,int index){
        var joint=root+new Vector3(strokeLean*.011f+(index*2-1)*.113f,.884f,-.032f);
        return Vector3.Distance(joint,footTargets[index]);
    }
    bool FeetCanReach(Vector3 trial){
        for(int j=0;j<2;j++)if(movingBoot!=j&&LegSpan(trial,j)>.807f)return false;
        return true;
    }
    void StepBoot(float dt,bool force=false,float rise=0,float traverse=0){
        if(movingBoot<0){
            int j=nextBoot;
            if(LegSpan(p,1-j)>.77f&&LegSpan(p,j)<LegSpan(p,1-j))j=1-j;
            if(Vector3.Distance(FootAt(j),footTargets[j])<(force?.056f:.073f))j=1-j;
            if(Vector3.Distance(FootAt(j),footTargets[j])>(force?.054f:.067f)){
                movingBoot=j;nextBoot=1-j;bootArc=0;
                bootFrom=footTargets[j];bootTo=FootAt(j,Clamp(rise,-.048f,.105f),Clamp(traverse,-.074f,.074f));
                if(!support[j]){movingBoot=-1;return;}
            }
        }
        if(movingBoot>=0){
            bootArc=Clamp01(bootArc+dt*5.35f);
            footTargets[movingBoot]=Vector3.Lerp(bootFrom,bootTo,SmoothStep(0,1,bootArc))+
                (Vector3.up*.053f-Vector3.forward*.064f)*Sin(PI*bootArc);
            if(bootArc>=1){Impact(bootTo,3);movingBoot=-1;bootSteps++;}
        }
    }
    void ClimbTick(Control cmd,float dt){
        if(phase==Phase.Align&&blendTime<.78f&&(cmd.f||cmd.move.y<-.5f&&!upper)){
            Transfer(Phase.Retreat,foothold);return;
        }
        if(phase!=Phase.Wall){TransferTick(dt);return;}
        if(settling>0){
            float next=Max(wall.baseY+.016f,p.y-Min(settling,.6f*dt));
            var lower=BodyPoint(p.x,next);
            LimitRope(ref lower,dt);
            if(p.y-lower.y<.0001f)settling=0;
            else settling=Max(0,settling-(p.y-lower.y));
            p=lower;StepBoot(dt,true);
            for(int j=0;j<2;j++)handTargets[j]=Vector3.MoveTowards(handTargets[j],RestHand(j),dt*3f);
            return;
        }
        if(cmd.move.y>.2f)goingDown=false;
        if(cmd.move.y<-.2f)goingDown=true;
        if(cmd.f&&!Busy&&(AtBottom||Abs(p.y-transferTo.y)<.062f&&upper)){
            bool leaveTop=!AtBottom;
            Transfer(Phase.Retreat,world.P(p.x,leaveTop?wall.Back+.81f:wall.z-.78f));
            return;
        }
        for(int i=0;i<2;i++){
            TickArm(i,dt,cmd.move.sqrMagnitude>.15f);
            arms[i].preview=Candidate(i,cmd.move);
        }
        if(!Busy&&buffer>=0){
            if(seconds<=queuedUntil)Request(buffer);
            buffer=-1;
        }
        if(cmd.lmb||cmd.rmb){
            int j=cmd.lmb&&cmd.rmb?(Abs(arms[0].burden-arms[1].burden)<.1f?nextSide:arms[0].burden>arms[1].burden?1:0):cmd.lmb?0:1;
            if(Busy){buffer=j;queuedUntil=seconds+.14f;}
            else Request(j);
        }
        if(cmd.jump){
            if(Landing&&!Busy){
                var finish=world.P(p.x,wall.Back+.86f);
                if(paired&&(rope.blocked||rope.distance+Vector3.Distance(p,finish)>7.94f)){
                    Say("Nina muss näher kommen   ·   2  Folgen",1.7f);return;
                }
                if(world.Normal(finish.x,finish.z).y>.84f&&(world.Deflect(finish,.34f)-finish).sqrMagnitude<.02f){
                    Transfer(Phase.Mantle,finish);return;
                }
                Say("Kein Raum an der Lippe   ·   Seitlich versetzen",1.7f);
            }else Say("Näher an die Lippe und beide Hände setzen",1.6f);
        }
        bool moved=false;
        var prior=p;
        if(!Busy&&cmd.move.sqrMagnitude>.01f){
            float x=p.x,h=p.y;
            // The first step off the ground never occurs without a confirmed pair.
            if(Ready&&Abs(cmd.move.y)>.1f){
                if(goingDown){
                    float min=Max(arms[0].contact.y,arms[1].contact.y)-MaxLock;
                    h=Max(wall.baseY+.012f,Max(Min(min,p.y),p.y-dt*.48f));
                    if(AtBottom&&h<=wall.baseY+.044f){
                        Transfer(Phase.Backstep,world.P(x,wall.z-.94f));
                        return;
                    }
                }else{
                    float max=Min(arms[0].contact.y,arms[1].contact.y)-MinLock;
                    h=Min(wall.topY-1.58f,Min(Max(max,p.y),p.y+dt*.48f));
                }
            }
            if(Abs(cmd.move.x)>.1f){
                x=Clamp(x+cmd.move.x*dt*.49f,wall.x-wall.width+.93f,wall.x+wall.width-.93f);
                if(!arms[0].Held&&!arms[1].Held&&!AtBottom)x=Clamp(x,bootBrace-.24f,bootBrace+.24f);
            }
            var trial=BodyPoint(x,h);
            if(CanStretch(trial)&&FeetCanReach(trial)){
                LimitRope(ref trial,dt);
                if(Abs(trial.x-p.x)>.0001f){
                    lateralTravel+=Abs(trial.x-p.x);
                    if(Abs(trial.x-startingX)>.28f){sideSteps++;startingX=trial.x;}
                }
                moved=Vector3.Distance(p,trial)>.0002f;
                p=trial;
            }
        }
        StepBoot(dt,!moved,(p.y-prior.y)*.22f/dt,(p.x-prior.x)*.18f/dt);
        if(Ready&&movingBoot<0){lastSteady=p;savedHeight=p.y;}
        if(arms[0].Held||arms[1].Held)bootBrace=p.x;
        blockedSince=(!Busy&&!Ready&&!AtBottom)?blockedSince+dt:0;
        // A retrievable lower pocket prevents a double rejection leaving a
        // player marooned above the last confirmed placement.
        if(!Busy&&cmd.g&&!Ready&&!AtBottom){
            if(lastSteady.y>p.y+.04f)lastSteady=p;
            var target=BodyPoint(p.x,Max(wall.baseY+.016f,p.y-.22f));
            LimitRope(ref target,dt);
            if(Vector3.Distance(p,target)>.022f){
                foreach(var a in arms)a.Clear();
                settling=Max(0,p.y-target.y);bootBrace=p.x;Say("Tieferer Tritt   ·   Neu ansetzen",1.2f);Impact(p,3);
            }
        }
        if(arms[0].reserve<8&&arms[1].reserve<8&&!AtBottom&&seconds>slipped+3){
            slipped=seconds;
            arms[0].Clear();arms[1].Clear();settling=Min(.31f,p.y-wall.baseY-.015f);
            Say("Abgerutscht   ·   Ruhen und neu greifen");RegisterSlip();
        }
        if(Landing&&!goingDown)tip="Leertaste   ·   Über die Lippe steigen";
        else if(Busy)tip="";
        else if(!Ready&&blockedSince>5)tip="C   ·   Blick ausrichten      G   ·   Tritt tiefer suchen";
        else if(!Ready)tip=(prefs.oneHand||!arms[0].Held?"Linksklick":"Rechtsklick")+(wall.ice?"   ·   Eisgerät setzen":"   ·   Fels greifen");
        else if(moved)tip="";
        else if(Abs(cmd.move.y)>.01f||Abs(cmd.move.x)>.01f)tip="Hände nacheinander versetzen";
        else tip=goingDown?"S   ·   Abklettern":"W   ·   Aufsteigen      A / D   ·   Seitlich";
    }
    partial void Simulate(Control cmd,float dt,ref bool used){
        sequence++;
        landingBend=MoveTowards(landingBend,0,dt*2.24f);
        if(Airborne||Free){used=true;WildMotion(cmd,dt);return;}
        TeamInput(cmd,dt,ref used);
        if(used)return;
        if(climbing){used=true;ClimbTick(cmd,dt);return;}
        for(int j=0;j<2;j++)arms[j].reserve=Min(100,arms[j].reserve+dt*6);
        atWall=FindFace(out var face,out bool above);
        strength=MoveTowards(strength,100,dt*12);
        if(cmd.abseil&&StartRappel()){used=true;return;}
        if(CrossingIce){tip="G halten   ·   Über die Leiter balancieren";return;}
        if(world.real&&SnowFace(cmd)){used=true;return;}
        if(!atWall&&!RidgeWorld.Camp(p)&&FindRock(out var hit,world.real&&cmd.f)){
            tip="F   ·   Fels greifen      E   ·   Abseilen an einer Kante";
            if(cmd.f){Grab(hit);used=true;return;}
            return;
        }
        if(atWall){
            tip=above?"F   ·   Zum Abklettern ansetzen":"F   ·   "+face.name+"   /   Kletterhaltung";
            if(cmd.f){
                if(Abs(p.x-face.x)>face.width-.89f)Say("Etwas weiter zur Mitte der Stufe");
                else {EnterFace(face,above);used=true;}
            }
        }
        if(!used)VisitCamp(cmd,ref used);
    }
    partial void TeamInput(Control cmd,float dt,ref bool used);
    partial void VisitCamp(Control cmd,ref bool used);
    partial void RegisterSlip();
    partial void Impact(Vector3 location,int kind);
    partial void PoseWall(float dt){
        if(!climbing)return;
        float side=arms[0].Held&&!arms[1].Held?-1:arms[1].Held&&!arms[0].Held?1:0;
        strokeLean=MoveTowards(strokeLean,side,dt*3.8f);
        hero.sway=strokeLean;
        hero.Pose(p,handTargets,footTargets,wall.ice,phase==Phase.Mantle?Sin(PI*blendTime):0,dt);
        if(phase!=Phase.Wall)return;
        for(int i=0;i<2;i++){
            if(i==movingBoot||!support[i])continue;
            var expected=footTargets[i]+RidgeBody.BootRotation(i)*RidgeBody.Crampon;
            float drift=Vector3.Distance(expected,hero.Toe(i));
            if(test&&drift>toeError+.009f)Debug.Log($"GRAT_DRIFT {wall.id} j{i} root {p} y {p.y:F3} target {footTargets[i]} shoe {hero.Shoe(i)} support {support[i]} phase {phase} arc {bootArc} active {movingBoot} delta {drift:F4}");
            toeError=Max(toeError,drift);
        }
        for(int i=0;i<2;i++)if(arms[i].Held){
            float error=Vector3.Distance(wall.ice?hero.Tip(i):hero.Hand(i),arms[i].hit.handle+(wall.ice?RidgeBody.TipOffset:Vector3.zero));
            reachError=Max(reachError,error);
        }
    }
}
