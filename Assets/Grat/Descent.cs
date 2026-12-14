using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

sealed partial class RidgeGame {
    const float LineLength=40f;
    Vector3 anchor,anchorStand,edgeOut;
    LineRenderer descentLine;
    float descentAge,airTime,fromY,ropeSpeed,hangTime;
    bool onTop,sliding,charged,pulling;
    public bool LineActive=>descentLine&&descentLine.enabled;
    public bool Skidding=>sliding&&phase==Phase.Air;
    public Vector3 Anchor=>anchor;
    void ShowLine(){
        if(!LineActive)return;
        var a=hero.Attach(anchor+Cross(up,into)*.76f);
        var turn=anchor;
        if(onTop){
            turn=edgeOut+up*.07f+Cross(up,into)*.126f;
            if(Dot(turn-a,into)>.16f)turn-=into*Dot(turn-a,into);
            if(p.y>anchor.y-.35f)turn=Lerp(anchor,turn,Clamp01((anchor.y+.12f-p.y)*3));
        }
        for(int i=0;i<13;i++){
            float t=i/12f;
            var q=i<3?Lerp(anchor,turn,i*.333333f):Lerp(turn,a,(i-3)/9f);
            if(i>2&&i<12&&Ray(q-into*1.45f,into,1.51f,out var h)&&h.normal.y<.91f)q=h.point-into*.08f;
            descentLine.SetPosition(i,q);
        }
    }
    void HideLine(){if(descentLine)descentLine.enabled=false;}
    void AnchorHere(){
        if(phase==Phase.Rappel){
            if(FindRockFacing(out var h)){HideLine();Grab(h);return;}
            Say("Kein erreichbarer Griff   ·   W zurück");return;
        }
        onTop=false;anchorStand=p;edgeOut=p;
        if(!Ray(p+up*1.57f-into*.33f,into,1.68f,out var rock)){Say("Kein Ankerpunkt");return;}
        anchor=rock.point-into*.094f;
        BeginLine();
    }
    bool FindRockFacing(out RaycastHit sample){
        for(int i=0;i<4;i++)
            if(Ray(p+up*(1.52f-.29f*i)-into*.14f,into,1.24f,out sample)&&sample.normal.y<.77f)return true;
        sample=default;return false;
    }
    bool StartRappel(){
        var d=Horiz(view.yaw);
        if(world.FloorNormal(p).y<.62f)return false;
        for(float t=.15f;t<2.61f;t+=.105f){
            var look=p+d*t;
            if(!RidgeWorld.InMap(look))break;
            float floor=world.Floor(look);
            if(floor>p.y+.27f)break;
            if(p.y-floor<.78f)continue;
            var top=p+d*(t-.44f);top.y=world.Floor(top);
            if(Abs(top.y-p.y)>.66f||!rope.Clear(p+up,look+up))break;
            anchor=top+up*.095f;
            edgeOut=look+d*.39f;
            if(!RidgeWorld.InMap(edgeOut)||!rope.Clear(p+up,edgeOut+up)||world.Floor(edgeOut)>p.y-.48f)break;
            if(paired&&rope.distance+Distance(p,edgeOut)>7.8f){Say("Nina nachholen   ·   2");return true;}
            onTop=true;anchorStand=p;into=-d;BeginLine();return true;
        }
        Say("Zum Abseilen über eine Kante ins Tal schauen",1.8f);return true;
    }
    void BeginLine(){
        if(!descentLine)descentLine=Kit.Cord(world.root,new Vector3[13],.028f,new Color(.99f,.275f,.035f));
        descentLine.enabled=true;
        phase=Phase.Rappel;climbing=true;goingDown=true;Velocity=zero;
        facing=BearingOf(into);view.ToWall(facing,25);
        descentAge=ropeSpeed=handClock=0;
        Impact(anchor,4);Say("Seil sitzt   ·   S ablassen      W zurück      Loslassen bremst",2.2f);
    }
    void Lower(Control cmd,float dt){
        descentAge+=dt;
        if(onTop&&descentAge<.84f){
            p=Lerp(anchorStand,edgeOut,SmoothStep(0,1,descentAge/.84f));return;
        }
        if(cmd.f){HideLine();Launch(-into*.42f);return;}
        if(cmd.abseil){AnchorHere();return;}
        strength=MoveTowards(strength,100,dt*14);
        ropeSpeed=MoveTowards(ropeSpeed,cmd.move.y*(cmd.move.y>0?1.58f:cmd.run?4.3f:2.36f),dt*(Abs(cmd.move.y)<.1f?18:6.9f));
        if(cmd.g||cmd.gHold)ropeSpeed=0;
        if(ropeSpeed>0&&p.y>=anchorStand.y-.038f){
            if(onTop)Crest(anchorStand);
            else if(FindRockFacing(out var rock)){HideLine();Grab(rock);}
            return;
        }
        var goal=p+dt*(up*ropeSpeed+Cross(up,into)*cmd.move.x*1.08f);
        if(ContactBand(goal,into,out var clearance,out _,out _)){
            var diff=clearance-goal;
            if(Dot(diff,into)<0)goal+=ClampMagnitude(diff,dt*3.66f);
            else goal+=ClampMagnitude(diff,dt*.93f);
        }
        if(!RidgeWorld.InMap(goal))return;
        var delta=goal+up*.92f-anchor;
        if(delta.magnitude>LineLength){
            goal=anchor+delta.normalized*LineLength-up*.92f;ropeSpeed=0;
            tip="Seilende   ·   E zum Fels wechseln oder W aufsteigen";
        }else tip="S  Abseilen     W  Hoch     E  Fels greifen     F  Loslassen";
        if(paired)goal=p+rope.Restrict(goal-p);
        var h=world.Floor(goal);
        if(h>=goal.y-.045f&&ropeSpeed<=0){
            if(world.FloorNormal(goal).y>.665f&&Abs(goal.y-h)<.33f){
                goal.y=h;StandAt(goal);Impact(p,12);Say("Abgeseilt   ·   Sicherer Stand");return;
            }
            goal-=into*(dt*2.87f);
        }
        handClock+=Distance(goal,p);if(handClock>.52f){limb=1-limb;handClock=0;Impact(p,13);}
        p=goal;
    }
    // Use the same height field as the triangulated slot. A mount or the normal offset
    // of a slide may otherwise push the boots sideways through its opposing wall.
    Vector3 SweepSlot(Vector3 start,Vector3 end){
        if(!world.real||!world.AtLip(end))return end;
        float floor=world.Height(end.x,end.z);
        if(end.y>=floor-.002f)return end;
        if(floor-end.y<.036f){end.y=floor;return end;}
        float lo=0,hi=1;
        for(int i=0;i<13;i++){
            float m=(lo+hi)*.5f;
            var q=Vector3.Lerp(start,end,m);
            if(q.y>=world.Height(q.x,q.z))lo=m;else hi=m;
        }
        var contact=Vector3.Lerp(start,end,lo);
        contact.y=Max(contact.y,world.Height(contact.x,contact.z));
        return contact;
    }
    void Launch(Vector3 v){
        onSlope=false;HideLine();phase=Phase.Air;climbing=goingDown=false;Velocity=v;
        airTime=peakSpeed=0;fromY=p.y;sliding=charged=pulling=false;toastTime=0;
    }
    void Flight(Control cmd,float dt){
        airTime+=dt;
        float speed=Velocity.magnitude;
        bool brace=cmd.g||cmd.gHold;
        if((cmd.f||brace)&&airTime>.09f&&speed<12&&strength>6&&FindRock(out var contact)){
            strength=Max(2,strength-1.7f*speed);Grab(contact);Say("Halt gefunden");return;
        }
        tip=sliding?"G   ·   Bremsen oder greifen":"G   ·   Nach einem Halt greifen";
        int count=Max(1,CeilToInt(dt/.009f));
        float slice=dt/count;
        Vector3 wish=ClampMagnitude(Quaternion.Euler(0,view.yaw,0)*new Vector3(cmd.move.x,0,cmd.move.y),1);
        for(int k=0;k<count;k++){
            fromY=Max(fromY,p.y);
            Velocity+=slice*(down*9.81f+wish*(sliding?2.3f:1.45f)+right*sideWind*1.2f-Velocity*(.0046f*Velocity.magnitude));
            Velocity=ClampMagnitude(Velocity,42);
            peakSpeed=Max(peakSpeed,-Velocity.y);
            Vector3 step=Velocity*slice;
            if(step.sqrMagnitude>.000000001f&&Physics.CapsuleCast(p+up*.37f,p+up*1.52f,.232f,step.normalized,out var wallHit,step.magnitude+.004f,RidgeWorld.CampMask)){
                if(wallHit.normal.y<.53f&&Dot(step,wallHit.normal)<0){
                    Velocity=ProjectOnPlane(Velocity,wallHit.normal)*.96f;
                    step=Velocity*slice;
                }
            }
            var goal=p+step;
            if(!RidgeWorld.InMap(goal)){Recover();return;}
            if(paired){
                var travel=rope.Restrict(goal-p);
                if((goal-p-travel).sqrMagnitude>.000001f&&Velocity.y<-.5f){
                    if(!NinaStanding){
                        RegisterSlip();Recover();Say("Kein fester Stand   ·   Zurück am letzten Absatz");return;
                    }
                    p+=travel;phase=Phase.Hang;hangTime=0;Arrest();catchLoad=1;
                    RegisterSlip();catches++;Impact(p,14);Say("Nina hält das Seil   ·   G zum Stand",1.85f);return;
                }
                goal=p+travel;
            }
            var origin=goal;origin.y=Max(goal.y,p.y)+.194f;
            // Trace the whole foot trajectory first. At a narrow V the endpoint
            // may lie inside an adjacent triangle, below the origin of a vertical ray.
            bool contactFound=Ray(p+up*.006f,step.normalized,step.magnitude+.007f,out var hit);
            if(!contactFound&&Velocity.y<=.05f)contactFound=Ray(origin,down,origin.y-goal.y+.018f,out hit);
            if(world.real&&!contactFound&&Velocity.y<=0){
                float floor=world.Height(goal.x,goal.z);
                if(goal.y<floor){
                    float lo=0,hi=1;
                    for(int j=0;j<10;j++){
                        float mid=(lo+hi)*.5f;
                        var at=Vector3.Lerp(p,goal,mid);
                        if(at.y<world.Height(at.x,at.z))hi=mid;else lo=mid;
                    }
                    var q=Vector3.Lerp(p,goal,lo);
                    hit.point=world.P(q.x,q.z);
                    hit.normal=world.Normal(q.x,q.z,.054f);
                    contactFound=true;
                }
            }
            if(contactFound){
                var normal=hit.normal;
                // Resolve a hard landing inside a V before projecting onto the opposite wall.
                if(world.real&&fromY-hit.point.y>12f&&world.LipDepth(hit.point)>8f&&
                   (world.Height(hit.point.x,hit.point.z-.49f)>hit.point.y&&world.Height(hit.point.x,hit.point.z+.49f)>hit.point.y)){
                    p=SweepSlot(p,hit.point);Land(Max(peakSpeed,Velocity.magnitude));return;
                }
                float impulse=Max(0,Dot(-Velocity,normal));
                if(hit.normal.y>.659f){
                    p=SweepSlot(p,hit.point);Land(Max(impulse,Velocity.magnitude*(sliding?.49f:.65f)));return;
                }
                sliding=true;
                if(seconds>slideNoise){slideNoise=seconds+.41f;Impact(hit.point,13);}
                Velocity=ProjectOnPlane(Velocity,normal);
                var downhill=ProjectOnPlane(down,normal).normalized;
                float grip=world.Icy(goal)?.085f:world.Crag(goal)?.61f:.35f;
                float friction=9.81f*grip*Max(.08f,normal.y);
                Velocity=MoveTowards(Velocity,zero,slice*(friction+(brace?14.9f:0)));
                goal=hit.point+normal*.011f;
                if(brace&&Velocity.magnitude<.83f&&normal.y>.02f){
                    p=SweepSlot(p,goal);
                    if(world.real&&!world.AtLip(p)&&!ContactBand(p,Flat(-normal),out _,out _,out _)){
                        if(TryStepDown(cmd))return;
                        if(normal.y>.21f){EnterSlope(normal);return;}
                        continue;
                    }
                    Grab(hit);Say("Rutsch gebremst   ·   Jetzt klettern oder abseilen");return;
                }
            }else sliding=false;
            p=SweepSlot(p,goal);
            if(!charged&&fromY-p.y>1.7f){charged=true;Impact(hero.Harness,15);}
            if(fromY-p.y>64||p.y< -260||airTime>18){
                RegisterSlip();
                if(world.real){BeginFallScene(true,true,true);return;}
                Recover();Say("Sturz   ·   Zurück am letzten Stand");return;
            }
        }
    }
    void Land(float impulse){
        lastImpact=impulse;
        if(world.real&&impulse>6.5f)logbook.health=Max(0,logbook.health-(impulse-6.5f)*4.1f);
        if(impulse>6.6f||fromY-p.y>2.6f)RegisterSlip();
        Impact(p,impulse>5.4f?14:world.Crag(p)?12:6);
        if(world.real&&(logbook.health<=0||impulse>12.8f||fromY-p.y>14)){
            Absorb(impulse);
            BeginFallScene(logbook.health<=0||impulse>=20f||fromY-p.y>27,true,false);return;
        }
        if(impulse>12.8f||fromY-p.y>14){
            Recover();Say("Harter Sturz   ·   Zurück am letzten Stand",2.7f);
            landingBend=1;return;
        }
        Absorb(impulse);
        var carry=ClampMagnitude(new Vector3(Velocity.x,0,Velocity.z),4.6f);
        StandAt(p);Velocity=carry*Lerp(.92f,.08f,impulse/11);
        landingBend=Clamp01(impulse/9);
        if(impulse>6.6f)Say("Harte Landung   ·   Kurz durchatmen",1.25f);
    }
    void WildMotion(Control cmd,float dt){
        if(paired){
            if(cmd.one)waiting=true;
            if(cmd.two||cmd.three)waiting=false;
            if(cmd.three)helpTime=4;
            if(cmd.r)Say("Erst bei sicherem Stand lösen");
        }
        switch(phase){
            case Phase.Rock:RockMotion(cmd,dt);break;
            case Phase.Crest:OnRockTop(dt);break;
            case Phase.Rappel:Lower(cmd,dt);break;
            case Phase.Air:Flight(cmd,dt);break;
            case Phase.Hang:
                hangTime+=dt;catchLoad=1;
                tip="G   ·   Am Seil zum letzten Stand zurück";
                if((cmd.g||cmd.gHold||cmd.three)&&hangTime>.14f)pulling=true;
                if(!pulling)Pendulum(dt);
                if(pulling){
                    Velocity=zero;
                    tip="Nina holt dich hoch";
                    var raised=safe+up*.34f;
                    Vector3 target=p.y<raised.y-.12f?new Vector3(p.x,raised.y,p.z):raised;
                    if(rope.corners>0&&p.y<safe.y-.91f){
                        var bend=rope.points[1]-up*.73f;
                        if(bend.y>p.y+.56f)target=Vector3.Lerp(target,bend,.38f);
                    }
                    p=MoveTowards(p,target,dt*2.19f);
                    if(Distance(p,raised)>.09f)break;
                    pulling=false;
                    p=previousPoint=safe;StandAt(p);trace.Clear();guide.Clear();waiting=false;
                    if(Distance(guest,p)>7||!NinaStanding){guest=p;nina.Reset(guest,facing);}
                    Say("Nina hat dich zurückgeholt");
                }
                break;
        }
    }
}
