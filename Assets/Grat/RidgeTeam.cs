using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections.Generic;

sealed partial class RidgeGame {
    public RidgeBody nina;
    public RidgeLink rope;
    public bool waiting,inviting,linking,pendingRelease,partnerOnWall;
    public int joinId;
    public float inviteEnds,helpTime,brace,partnerYaw,waitUntil;
    public Vector3 guest;
    public string activity="Am Stand";
    float linkAt,inviteCooldown,catchLoad;
    bool wasWalking;
    public bool Standing=>phase==Phase.Trail&&!climbing&&world.FloorNormal(p).y>.81f&&!RidgeWorld.Slide(p);
    public bool NinaStanding=>!partnerOnWall&&world.FloorNormal(guest).y>.8f&&!RidgeWorld.Slide(guest);
    public bool CanSeparate=>Standing&&NinaStanding&&rope.ratio<.90f&&catchLoad<.1f;
    public bool NearNina=>Vector3.Distance(guest,p)<4.35f&&rope.Clear(guest+Vector3.up,p+Vector3.up);
    struct Step {
        public Vector3 position,handA,handB,shoeA,shoeB;
        public bool vertical,ice;
        public float travel,heading;
    }
    readonly List<Step> trace=new(192);
    readonly List<Vector3> guide=new(192);
    readonly Vector3[] ninaHands=new Vector3[2],ninaFeet=new Vector3[2];
    partial void InitializePartner(){
        nina=new RidgeBody(world,true);rope=new RidgeLink(world);
        guest=world.real?world.P(p.x+2.4f,p.z+1.34f):returning?world.P(2.61f,153.28f):world.P(2.51f,1.57f);
        partnerYaw=returning?-135:-111;
        nina.Reset(guest,partnerYaw);
        if(paired)Connect();
    }
    void Connect(){
        linking=inviting=pendingRelease=false;paired=true;waiting=false;joinId++;
        trace.Clear();guide.Clear();helpTime=0;
        MarkTrail();
        rope.Measure(p+Vector3.up*.9f,guest+Vector3.up*.9f,guide);
        Say("Angeseilt   ·   Nina folgt      1  Warten      2  Folgen      3  Hilfe",3.1f);
        Impact(p,4);
    }
    partial void ResetPair(){
        inviting=linking=pendingRelease=paired=false;rope.visible=false;
        trace.Clear();guide.Clear();catchLoad=0;load=0;brace=0;drill=Drill.Idle;drillBend=0;
        var a=guest;
        if(!NinaStanding||world.Floor(a)<a.y-.6f){
            guest=p+Vector3.right*.93f;guest.y=world.Floor(guest);
            if(Abs(guest.y-p.y)>.5f)guest=p;
            nina.Reset(guest,partnerYaw);
        }
        partnerOnWall=false;
    }
    void Separate(){
        ResetPair();inviteCooldown=seconds+.85f;
        Say("Seil gelöst   ·   Nina wartet hier");Impact(p,4);
    }
    partial void TeamInput(Control c,float dt,ref bool used){
        NinaDrill(c,dt,ref used);
        if(used)return;
        if(paired){
            if(c.r){
                if(CanSeparate){Separate();return;}
                pendingRelease=!pendingRelease;
                Say(pendingRelease?"Lösen vorgemerkt   ·   Erst bei sicherem Stand":"Bleibt angeseilt");
            }
            if(c.one){waiting=true;helpTime=0;Say("Nina   /   Ich warte hier.");}
            if(c.two){waiting=false;helpTime=0;Say("Nina   /   Ich komme nach.");}
            if(c.three){waiting=false;helpTime=4;Say("Nina   /   Ich halte dagegen.");}
        }else if(inviting||linking){
            if(!NearNina||!Standing||!NinaStanding||c.n||c.r||seconds>inviteEnds){
                inviting=linking=false;inviteCooldown=seconds+.48f;
                Say(c.n||c.r?"Anfrage abgelehnt":!NearNina?"Zu weit entfernt":seconds>inviteEnds?"Anfrage abgelaufen":"Gerade kein Stand");return;
            }
            if(c.y&&!linking){linking=true;inviting=false;linkAt=seconds;Velocity=Vector3.zero;}
            if(linking){
                used=true;facing=BearingOf(guest-p);
                if(seconds>linkAt+.67f)Connect();
            }
        }else if(c.r){
            if(!NearNina){Say("Zu weit entfernt   ·   Geh zu Nina");return;}
            if(!Standing||!NinaStanding){Say("Gerade kein Stand");return;}
            if(seconds<inviteCooldown)return;
            inviting=true;inviteEnds=seconds+12;toastTime=0;
        }
        SlideInput(c,dt,ref used);
        if(paired&&c.f&&phase==Phase.Trail&&FindFace(out var f,out var top)&&
            (rope.blocked||rope.distance+Vector3.Distance(p,world.P(p.x,top?f.Back:f.z))>6.12f)){
            used=true;Say("Zu wenig Seil   ·   Mit 2 nachkommen lassen",1.5f);
        }
    }
    static float BearingOf(Vector3 d)=>Atan2(d.x,d.z)*Rad2Deg;
    partial void LimitRope(ref Vector3 goal,float dt){
        if(!paired)return;
        var request=goal-p;
        var delta=rope.Restrict(request);
        if((delta-request).sqrMagnitude<1e-11f)return;
        var tryAt=p+delta;
        if(climbing){
            tryAt=BodyPoint(tryAt.x,Clamp(tryAt.y,wall.baseY+.012f,wall.topY-1.578f));
            if(!CanStretch(tryAt))tryAt=p;
        }else{
            tryAt=world.Deflect(tryAt,.24f,true);tryAt.y=world.Floor(tryAt);
            if(Abs(tryAt.y-p.y)>.11f)tryAt=p;
        }
        if(rope.distance>7.98f){
            var separation=rope.points[0]-rope.points[1];
            if((separation+tryAt-p).magnitude-separation.magnitude>Max(.00001f,8.001f-rope.distance))tryAt=p;
        }
        goal=tryAt;
        if(rope.blocked||rope.level>=2)tip=rope.blocked?"Seil an der Kante   ·   Einen Schritt zurück":"Seil straff   ·   2  Nachkommen lassen";
    }
    void MarkTrail(){
        bool vertical=climbing;
        var place=p;
        // Fan out well before an ice step. The interval closes where the
        // terrain narrows. Each footprint still has to pass the ground checks.
        if(!vertical){
            float offset=0;
            foreach(var face in world.walls){
                float near=face.z-p.z;
                if(near<0||near>6.8f||Abs(p.x-face.x)>2.48f)continue;
                float d=(face.id==1?-1:1)*1.48f*RidgeWorld.Hut(near,1.27f,3.7f,1.26f);
                offset+=d;
            }
            if(Abs(offset)>.001f){
                var other=world.P(p.x+offset,p.z);
                if(Abs(other.y-p.y)<.53f&&world.Normal(other.x,other.z).y>.81f&&
                (world.Deflect(other,.28f)-other).sqrMagnitude<.001f)place=other;
            }
        }
        Vector3 last=trace.Count==0?guest:trace[^1].position;
        float dist=Vector3.Distance(place,last);
        if(trace.Count>0&&dist<.093f&&trace[^1].vertical==vertical)return;
        // Trim loops only where direct walking is still safe on the same snow shelf.
        if(!vertical&&trace.Count>4){
            for(int k=0;k<trace.Count-3;k++){
                if(trace[k].vertical||Vector3.Distance(trace[k].position,place)>.215f)continue;
                trace.RemoveRange(k+1,trace.Count-k-1);
                guide.RemoveRange(k+1,guide.Count-k-1);
                return;
            }
        }
        if(trace.Count>450){waiting=false;return;}
        trace.Add(new Step{position=place,vertical=vertical,ice=wall.ice&&!Free,heading=Free?facing:0,handA=handTargets[0],handB=handTargets[1],
            shoeA=footTargets[0],shoeB=footTargets[1],travel=dist});
        guide.Add(place+Vector3.up*.925f);
    }
    void AdvanceNina(float dt){
        float total=0;
        for(int i=0;i<trace.Count;i++)total+=i==0?Vector3.Distance(guest,trace[i].position):trace[i].travel;
        float spacing=partnerOnWall?1.82f:2.53f;
        if(climbing)spacing=partnerOnWall?2.12f:3.04f;
        if(p.z>151||RidgeWorld.Base(p))spacing=1.7f;
        if(helpTime>0)spacing=1.32f;
        bool go=(!waiting||!NinaStanding)&&!Airborne&&phase!=Phase.Slide&&!RidgeWorld.Slide(p);
        float pace=total>4.2f?5.05f:2.68f;
        float budget=Min(Max(0,total-spacing),pace*dt);
        if(!go)budget=0;
        bool walking=false;
        while(budget>.0001f&&trace.Count>0){
            var step=trace[0];
            Vector3 dir=step.position-guest;
            float d=dir.magnitude;
            bool wallStep=step.vertical||partnerOnWall;
            float dist=Min(budget,d);
            if(wallStep&&d>.03f&&Abs(dir.y)>.1f)dist=Min(dist,dt*1.2f);
            var v=Vector3.MoveTowards(guest,step.position,dist);
            if(!wallStep){
                v.y=world.Floor(v);
                if(Abs(v.y-guest.y)>.25f||RidgeWorld.Slide(v)||(world.Deflect(v,.2f,true)-v).sqrMagnitude>.004f)break;
                if(guest.x<5.5f&&v.x>5.49f&&v.z>=145&&v.z<=150)break;
            }
            if(d>.002f)partnerYaw=step.vertical?step.heading:BearingOf(dir);
            if(step.vertical){
                float t=d<.001f?1:Clamp01(dist/d);
                if(!partnerOnWall)for(int a=0;a<2;a++){ninaFeet[a]=nina.Shoe(a);ninaHands[a]=nina.Hand(a);}
                ninaFeet[0]=Vector3.Lerp(ninaFeet[0],step.shoeA,t);ninaFeet[1]=Vector3.Lerp(ninaFeet[1],step.shoeB,t);
                ninaHands[0]=Vector3.Lerp(ninaHands[0],step.handA,t);ninaHands[1]=Vector3.Lerp(ninaHands[1],step.handB,t);
                partnerIce=step.ice;
            }else if(partnerOnWall)nina.Reset(v,partnerYaw);
            partnerOnWall=step.vertical;
            guest=v;walking=true;budget-=dist;
            if(dist>=d-.001f){trace.RemoveAt(0);guide.RemoveAt(0);}
            else break;
        }
        wasWalking=walking;
        activity=partnerOnWall?"Klettert":catchLoad>.05f||helpTime>0?"Hilft":waiting?"Wartet":walking?total>4.2f?"Holt auf":"Folgt":"Am Stand";
    }
    bool partnerIce;
    partial void StepPartner(Control cmd,float dt){
        if(drill!=Drill.Idle){
            nina.Walk(guest,partnerYaw,partnerYaw,brace,dt,false);
            rope.Measure(p+Vector3.up*.91f,guest+Vector3.up*.91f,guide);return;
        }
        helpTime=Max(0,helpTime-dt);
        UpdateSlide(cmd,dt);
        if(paired){
            if(!Airborne&&phase!=Phase.Slide&&!RidgeWorld.Slide(p))MarkTrail();
            AdvanceNina(dt);
            rope.Measure(p+Vector3.up*.91f,guest+Vector3.up*.91f,guide);
            if(pendingRelease&&CanSeparate)Separate();
        }else if(NearNina&&!inviting&&!linking&&!atWall&&!RidgeWorld.Camp(p)&&!climbing&&seconds>1&&Velocity.magnitude<.23f){
            tip="R   ·   Mit Nina anseilen    /    Training";
        }
        float lean=paired?Max(catchLoad,helpTime>0?.66f:rope.stress*.62f):0;
        brace=MoveTowards(brace,lean,dt*4.7f);
        if(!paired||!wasWalking&&!partnerOnWall)partnerYaw=BearingOf(p-guest);
        if(partnerOnWall)nina.Pose(guest,ninaHands,ninaFeet,partnerIce,0,dt,partnerYaw);
        else nina.Walk(guest,partnerYaw,BearingOf(p-guest),brace,dt,guest.x>20&&guest.z>89&&guest.z<104);
        if(readyDrill)tip="4   ·   Seilprobe mit Nina      G   ·   Halt geben";
    }
    partial void FinishView(float dt){
        Shader.SetGlobalVector("_GuestAt",guest);
        var v=cam.transform.InverseTransformPoint(p+Vector3.up);
        var g=cam.transform.InverseTransformPoint(guest+Vector3.up);
        float mask=0;
        if(g.z>0&&g.z<v.z){
            float cover=Abs(g.x-v.x*g.z/Max(.2f,v.z));
            float cross=Abs(g.y-v.y*g.z/Max(.2f,v.z));
            mask=RidgeWorld.Ease(.87f,.42f,cover)*RidgeWorld.Ease(1.87f,1.25f,cross);
        }
        nina.Fade(mask,dt);
        hero.UseLine(linking||paired,dt);
        nina.UseLine(linking||paired,dt);
        if(phase==Phase.Slide)hero.Steady(load,true);
        if(brace>.1f&&!partnerOnWall)nina.Steady(brace,drill!=Drill.Idle);
        if(drill!=Drill.Idle&&load>.05f)hero.Steady(load,false);
        if(linking){
            float u=Sin(Clamp01((seconds-linkAt)/.67f)*PI);
            hero.Fasten(u);nina.Fasten(u);
        }
        if(paired&&!Down)rope.Render(hero.Attach(guest),nina.Attach(p),seconds,dt,Max(catchLoad,helpTime>0?.73f:0));
        TracksView();
        WeatherView(dt);
    }
    RidgePrints tracks;
    int printed,printedGuest;
    void TracksView(){
        tracks??=new RidgePrints(world);
        void Track(RidgeBody body,ref int previous,bool onWall){
            if(previous==body.footfalls||onWall)return;
            previous=body.footfalls;
            var point=body.Shoe(body.lastBoot);
            var grade=world.FloorNormal(point);
            if(grade.y<.73f)return;
            if(!CrossingIce&&(!world.Crag(point)||world.real&&grade.y>.79f))
                tracks.Stamp(point,body.yaw+6*(body.lastBoot*2-1),body.isGuest?.74f:.97f);
            Impact(point,body.isGuest?7:6);
        }
        Track(hero,ref printed,climbing);Track(nina,ref printedGuest,partnerOnWall);
        tracks.Flush();
    }
    partial void WeatherView(float dt);
    partial void SlideInput(Control cmd,float dt,ref bool used);
    partial void UpdateSlide(Control cmd,float dt);
}
