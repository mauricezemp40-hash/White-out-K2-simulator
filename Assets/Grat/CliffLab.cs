using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using Cmd=RidgeGame.Control;

public partial class Expedition {
    IEnumerator CliffLab(){
        var r=ridge;var t=r.world;
        var camp=t.resting[2];
        r.logbook.started=true;r.logbook.picks=true;r.finder=true;
        void Place(Vector3 ground,float yaw){
            t.NearMassif(ground);
            r.safe=ground;r.Recover();r.Supply();
            r.facing=yaw;r.hero.Reset(ground,yaw);
            r.view.Set(yaw,8);r.logbook.checkpoint=2;r.visited=7;
            r.logbook.minutes=565;r.UpdateSky();
            r.Present(.02f,true);
        }
        Place(camp,-49);
        for(int i=0;i<120;i++)r.Tick(default,1f/60);
        CheckGrat(r.CampNearby()==2&&r.Standing,"camp I standing");
        yield return Snap("Lager-I");
        r.logbook.heat=61;
        CheckGrat(r.AtTeaStove,"camp cook nearby");
        r.ShareTea();
        CheckGrat(r.logbook.heat==100&&r.TeaActive,"camp tea");
        for(int i=0;i<55;i++)r.Tick(default,.02f);
        float time=r.TeaLeft;r.ShareTea();
        CheckGrat(r.TeaLeft==time,"one tea per station");
        yield return Snap("Teepause");
        r.view.Set(137,7);
        r.Present(.02f,true);
        yield return Snap("Talblick");
        r.view.Set(-49,7);
        int savedEvacs=r.logbook.evacs;
        r.logbook.health=0;
        r.Tick(default,.02f);
        CheckGrat(r.Down&&r.Fatal&&!r.SaveSurvey(),"death blocks save");
        for(int i=1;i<=180;i++){
            r.Tick(new Cmd{move=Vector2.up,jump=true},.02f);
            if(i==33)yield return Snap("Knie");
            if(i==91){
                CheckGrat(r.Down&&Distance(r.p,camp)<.03f&&r.hero.Hood.y-r.p.y<.6f,"body settles "+(r.hero.Hood.y-r.p.y));
                yield return Snap("Erschoepft");
            }
        }
        for(int i=0;i<35;i++)r.Tick(default,.02f);
        CheckGrat(!r.Down&&r.CampNearby()==2&&r.logbook.evacs==savedEvacs+1&&r.logbook.health==100,"respawn at camp");
        foreach(float altitude in new[]{11f,32f}){
            Place(camp,-49);
            int resets=r.recoveries;
            r.p+=up*altitude;
            r.Tick(new Cmd{jump=true},.025f);
            for(int k=0;k<210&&!r.Down&&r.Airborne;k++)r.Tick(default,.025f);
            Debug.Log("DROP "+altitude+" speed "+r.lastImpact+" at "+r.p+" phase "+r.phase);
            CheckGrat(r.Down&&r.Fatal==(altitude>20),"drop severity "+altitude);
            for(int i=0;i<35;i++)r.Tick(default,.025f);
            r.Tick(new Cmd{y=true},.025f);
            CheckGrat(!r.Down&&r.recoveries==resets+1&&r.CampNearby()==2,"skip and return "+altitude);
        }
        // Isolate the hand solver on known steep faces, with the same mask as
        // the streamable massif. These colliders exist only in this lab.
        var pad=camp+up*60;
        BoxCollider Box(Vector3 center,Vector3 size,float pitch=0){
            var obj=new GameObject("QA contact");obj.layer=RidgeWorld.Layer;
            obj.transform.SetPositionAndRotation(center,Quaternion.Euler(pitch,0,0));
            var b=obj.AddComponent<BoxCollider>();b.size=size;Physics.SyncTransforms();return b;
        }
        var floor=Box(pad-up*.5f,new Vector3(18,1,17));
        var wall=Box(pad+forward*2+up*4,new Vector3(10,8,4));
        foreach(int hz in new[]{30,60,120})foreach(int mode in new[]{0,1,2}){
            Place(pad-forward*1.68f,0);
            r.logbook.picks=mode!=1;
            int grips=r.rockPlacements,slips=r.slips;
            bool stamina=false;int tick=0;
            for(;tick<19*hz;tick++){
                bool click=r.NeedsHand&&mode!=0;
                if(tick==hz*2)r.strength=1.1f;
                r.Tick(new Cmd{move=Vector2.up,lmb=click&&mode==1,rmb=click&&mode==2},1f/hz);
                stamina|=r.RestingGrip;
                if(r.Standing&&r.p.y>pad.y+7.9f)break;
            }
            CheckGrat(tick<19*hz&&r.rockPlacements>grips&&r.slips==slips&&stamina,
                $"wall {hz} Hz mode {mode} {tick/(float)hz:F2}s gained {r.p.y-pad.y:F2}, state {r.phase} {r.tip}");
        }
        foreach(float sign in new[]{-1f,1f}){
            Place(pad+right*sign*4.21f-forward*1.26f,0);
            r.Tick(new Cmd{f=true},1f/60);
            for(int k=0;k<121;k++)r.Tick(new Cmd{move=Vector2.up},1f/60);
            int slips=r.slips;
            float y=r.p.y;
            for(int k=0;k<156;k++)r.Tick(new Cmd{move=Vector2.right*sign},1f/60);
            CheckGrat(r.climbing&&r.slips==slips&&Abs(r.p.y-y)<.18f&&r.p.z>pad.z+.16f&&Abs(r.facing)>55,
                $"outside corner {sign}, local {r.p-pad} yaw {r.facing} {r.phase} {r.tip}");
        }
        wall.enabled=false;
        var curb=Box(pad+forward*.7f+up*.082f,new Vector3(8,.164f,1.5f));
        foreach(int hz in new[]{30,60,120}){
            Place(pad-forward*1.1f,0);
            bool trip=false;
            for(int k=0;k<hz*2;k++){
                r.Tick(new Cmd{move=Vector2.up},1f/hz);
                trip|=r.Airborne||r.Down;
            }
            CheckGrat(!trip&&r.p.z>pad.z+2,$"boot step {hz}Hz trip {trip} travelled {r.p.z-pad.z:F2}");
        }
        curb.enabled=false;
        var ramp=Box(pad+forward*1.38f+up*2.28f,new Vector3(8,.32f,9),-58);
        foreach(int hz in new[]{30,60,120}){
            Place(pad-forward*1.6f,0);
            int falls=r.slips;
            float y=r.p.y;
            for(int i=0;i<hz*8&&r.p.y-y<4.9f;i++)r.Tick(new Cmd{move=Vector2.up},1f/hz);
            CheckGrat(r.p.y-y>=4.9f&&r.slips==falls,"inclined boulder "+hz+" gained "+(r.p.y-y)+" "+r.tip);
        }
        ramp.enabled=floor.enabled=false;
        Physics.SyncTransforms();
        var ledge=new Vector3(12588.70f,220.12f,3592.64f);
        Place(ledge,40);
        Debug.Log($"TOE_SINGLE {ledge} floor={t.Floor(ledge)} survey={t.Height(ledge.x,ledge.z)} normal={t.FloorNormal(ledge)} depth={t.LipDepth(ledge)}");
        r.phase=RidgeGame.Phase.Rock;r.climbing=true;
        for(int k=0;k<55;k++)r.Tick(new Cmd{move=Vector2.down},.04f);
        CheckGrat(r.Standing&&!r.Airborne,"step off small rock "+r.p+" "+r.tip);
        // Real terrain between Camps I and II, no scripted grip locations.
        var direction=t.resting[3]-camp;
        var heading=Atan2(direction.x,direction.z)*Rad2Deg;
        Place(camp,heading);
        int before=r.recoveries,first=r.rockPlacements;
        for(int k=0;k<2100;k++){
            r.Tick(new Cmd{move=Vector2.up,run=true},1f/30);
            if(k==850)yield return Snap("Flanke");
        }
        CheckGrat(r.recoveries==before&&r.p.y>camp.y+20&&r.rockPlacements>first,
            $"natural uphill W gains {r.p.y-camp.y:F1}m grips {r.rockPlacements-first} at {r.p} {r.phase} {r.tip}");
    }
}
