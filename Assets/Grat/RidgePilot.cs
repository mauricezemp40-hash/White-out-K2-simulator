using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using Cmd=RidgeGame.Control;
using Stage=RidgeGame.Phase;

public partial class Expedition {
    const float TestDt=.04f;
    bool auditTour;
    int blind,blindFrames,stepsSeen,offscreen;
    float maxLead,longestBlink,maxJump,maxWalkJump;
    Vector3 blinkPoint,jumpPoint,leadPoint;
    void Drive(Cmd cmd=default,int n=1){
        for(int k=0;k<n;k++){
            var start=cam.transform.position;
            bool vertical=ridge.climbing;
            ridge.Tick(cmd,TestDt);
            if(!auditTour)continue;
            stepsSeen++;
            var h=ridge.p+Vector3.up*1.22f;
            var pos=cam.transform.position;
            float diff=(start-pos).magnitude;
            maxJump=Max(maxJump,diff);
            if(diff>maxWalkJump&&!vertical&&!ridge.climbing){maxWalkJump=diff;jumpPoint=ridge.p;}
            var target=cam.WorldToViewportPoint(h);
            if(target.x<0||target.x>1||target.y<0||target.y>1||target.z<0)offscreen++;
            if(Physics.Linecast(pos,h,RidgeWorld.Collision)){
                blindFrames++;blind++;
                if(blind*TestDt>longestBlink){longestBlink=blind*TestDt;blinkPoint=ridge.p;}
            }else blind=0;
            if(ridge.paired&&ridge.rope.distance>maxLead){maxLead=ridge.rope.distance;leadPoint=ridge.p;}
        }
    }
    void Stroke(int i,float side=0){
        Drive(new Cmd{lmb=i==0,rmb=i==1,move=Vector2.right*side});
        Drive(default,8);
    }
    bool WalkTo(int lane,float zEnd, float offset=0){
        var r=ridge;
        float dir=Sign(zEnd-r.p.z);
        int stalled=0;
        for(int i=0;i<4300;i++){
            if((zEnd-r.p.z)*dir<.038f||r.finished){Drive(default,6);return true;}
            float z=r.p.z+dir*Min(.48f,Abs(zEnd-r.p.z));
            float x=RidgeWorld.Trail(z,lane)+offset*RidgeWorld.Ease(6,1,Abs(z-zEnd));
            Vector3 dest=new Vector3(x,r.p.y,z)-r.p;
            float yaw=Atan2(dest.x,dest.z)*Rad2Deg;
            float spin=Clamp(DeltaAngle(r.view.yaw,yaw),-7,7);
            Vector3 c=Quaternion.Euler(0,-r.view.yaw-spin,0)*dest.normalized;
            Vector3 before=r.p;
            Drive(new Cmd{move=new Vector2(c.x,c.z),look=Vector2.right*(spin/.105f)});
            stalled=Vector3.Distance(before,r.p)<.005f?stalled+1:0;
            if(stalled>15)break;
        }
        Debug.Log($"GRAT_STUCK walk {r.p} -> {zEnd} {r.phase} {r.tip} {r.toast}");
        return false;
    }
    bool ReachWall(int id,bool down){
        var r=ridge;var wall=r.world.walls[id];
        int lane=wall.ice?-1:1;
        if(!WalkTo(lane,down?wall.Back+.88f:wall.z-.73f,down?wall.shift*1.26f:0))return false;
        if(!down&&id==0){
            var before=r.p;
            Drive(new Cmd{move=Vector2.up},31);
            CheckGrat(r.p.y<before.y+.14f,"walking cannot climb face");
        }
        Drive(new Cmd{f=true});Drive(default,33);
        if(r.phase!=Stage.Wall||r.wall.id!=id){Debug.Log($"GRAT_ENTRY {r.p} {r.phase} {r.toast}");return false;}
        var foot=r.p;
        Drive(new Cmd{move=down?Vector2.down:Vector2.up},10);
        CheckGrat(Vector3.Distance(foot,r.p)<.015f,"unloaded W/S blocked "+id);
        Stroke(0);
        if(!down&&id==0){
            var pin=r.hero.Tip(0);
            Drive(new Cmd{look=Vector2.right*64});Drive(default,4);
            Stroke(1);
            CheckGrat(r.arms[0].Held&&!r.arms[1].Held&&r.arms[1].hit.why=="Sprödes Eis"&&(pin-r.hero.Tip(0)).magnitude<.004f,"weak ice and anchored pick "+r.arms[1].hit.point+" "+r.arms[1].hit.why);
            Drive(new Cmd{look=Vector2.left*64});Drive(default,10);
        }
        Stroke(1);
        return true;
    }
    bool Scale(bool down){
        var r=ridge;
        var f=r.wall;
        float xTarget=f.x+f.shift*1.25f;
        for(int loop=0;loop<36;loop++){
            if(!r.climbing)return true;
            if(r.phase!=Stage.Wall){Drive(default,29);continue;}
            if(r.Landing&&!down){
                Drive(new Cmd{jump=true});Drive(default,29);continue;
            }
            float side=Abs(xTarget-r.p.x)>.08f?Sign(xTarget-r.p.x):0;
            if(side!=0){
                Drive(new Cmd{move=Vector2.right*side},Min(17,CeilToInt(Abs(xTarget-r.p.x)/.0196f)));
                Stroke(0,side);Stroke(1,side);continue;
            }
            if(loop>0||!r.Ready){Stroke(0);Stroke(1);}
            var start=r.p;
            for(int j=0;j<31&&r.phase==Stage.Wall;j++)Drive(new Cmd{move=down?Vector2.down:Vector2.up});
            if(r.phase==Stage.Wall&&Vector3.Distance(start,r.p)<.01f)break;
        }
        Debug.Log($"GRAT_STUCK climb {r.p} -> {down} {r.phase} {r.tip} {r.toast}");
        foreach(var a in r.arms)Debug.Log($"GRAT_ARM {a.state} {a.reserve:F2} {a.hit.point} {a.hit.why} {a.preview.why}");
        return false;
    }
    IEnumerator PlayRound(int up,bool extra=false){
        {
            Destroy(ridge.world.root.gameObject);
            yield return null;
            StartRidge(false,true);
        }
        var r=ridge;
        auditTour=true;
        blind=blindFrames=stepsSeen=offscreen=0;
        maxLead=longestBlink=maxJump=maxWalkJump=0;
        bool pair=extra?up>0:up<0;
        if(pair){Drive(new Cmd{r=true});Drive(new Cmd{y=true});Drive(default,19);}
        foreach(bool down in new[]{false,true}){
            int lane=down?-up:up;
            foreach(int id in lane>0?new[]{2}:down?new[]{1,0}:new[]{0,1}){
                bool ok=ReachWall(id,down);
                CheckGrat(ok,"approach "+id+" down="+down);
                if(!ok)yield break;
                if(id==0&&!down&&!extra){
                    CheckGrat(r.nina.obscuring<.08f,"clear approach "+r.guest+" / "+r.nina.obscuring);
                    yield return Snap("07-Eisgeräte");
                }
                if(id==2&&down&&!extra)yield return Snap("08-Abklettern");
                if(extra&&pair&&down&&id==1)yield return Snap("21-Seilabstieg");
                ok=Scale(down);CheckGrat(ok,"scale "+id+" down="+down+" -> "+r.p);
                CheckGrat(r.toeError<.009f,"pinned foot "+id+" drift "+r.toeError+" steps "+r.bootSteps);
                if(r.paired)Debug.Log($"GRAT_PARTNER {id} {r.guest} dist {r.rope.distance:F2}m bends {r.rope.corners} blocked {r.rope.blocked}");
                if(!ok)yield break;
                yield return null;
            }
            bool there=WalkTo(lane,down?2:154);
            if(pair)CheckGrat(r.paired&&Vector3.Distance(r.guest,r.p)<5.4f,"follow "+r.guest);
            CheckGrat(there,"arrival "+r.p+" down="+down);
            if(!there)yield break;
            if(!down){
                if(up>0)Drive(new Cmd{light=true,weather=true});
                Drive(new Cmd{f=true});Drive(default,8);
                CheckGrat(r.returning&&r.saved&&r.ascent==up,"save top "+r.ascent);
                if(up>0){
                    float active=r.activeSeconds;
                    Destroy(r.world.root.gameObject);yield return null;
                    StartRidge(true,true);r=ridge;
                    CheckGrat(r.saved&&r.returning&&r.ascent==up&&Abs(active-r.activeSeconds)<.54f&&RidgeWorld.Camp(r.p),"resume top");
                    CheckGrat(r.lamp&&r.sky==RidgeGame.Sky.Abendlicht,"resume gear and sky");
                    r.SetSky(RidgeGame.Sky.Klar,true);Drive(new Cmd{light=true});
                    if(!extra)yield return Snap("09-Rückweg");
                    else CheckGrat(r.paired,"restored link");
                }
            }
            yield return null;
        }
        CheckGrat(r.finished&&r.ascent==up&&r.descent==-up,"result "+r.ascent+" / "+r.descent);
        CheckGrat(r.bootSteps>18&&r.toeError<.029f,"boots "+r.bootSteps+" toe drift "+r.toeError);
        CheckGrat(r.soundEvents>100,"positional events "+r.soundEvents);
        CheckGrat(r.reachError<.022f&&(up>0||r.sideSteps>0),$"round {up} duration {r.activeSeconds:F1}s contacts {r.loaded} rejects {r.rejected} IK {r.reachError:F4} lateral {r.lateralTravel:F2}m");
        auditTour=false;
        CheckGrat(blindFrames==0&&offscreen==0&&maxJump<2.8f,"continuous torso view");
        if(pair)CheckGrat(maxLead<8.02f,"whole tour rope limit");
        Debug.Log($"GRAT_TRACK up={up} pair={pair} frames={stepsSeen} hidden={blindFrames} max={longestBlink:F2}s at {blinkPoint} outside={offscreen} walkDiff={maxWalkJump:F2}m at {jumpPoint} allDiff={maxJump:F2}m rope={maxLead:F3}m at {leadPoint}");
        if(up<0&&!extra)yield return Snap("10-Rundenende");
    }
    IEnumerator RopeQA(){
        var r=ridge;var rope=r.rope;
        Drive(new Cmd{r=true});Drive(new Cmd{n=true});
        CheckGrat(!r.paired&&!rope.visible&&!r.inviting,"decline");
        Drive(default,14);Drive(new Cmd{r=true});Drive(default,304);
        CheckGrat(!r.paired&&!r.inviting,"timeout");
        Drive(default,14);Drive(new Cmd{r=true});Drive(new Cmd{y=true});Drive(default,20);
        CheckGrat(r.paired&&rope.visible&&rope.curve>.38f,"link and slack");
        Drive(new Cmd{one=true});
        int stepCount=r.hero.footfalls;
        Drive(new Cmd{move=Vector2.up},59);Drive(default,6);
        int steps=r.hero.footfalls-stepCount;
        CheckGrat(steps>=7&&steps<=12,"gait over "+r.p.z+"m "+steps);
        Drive(new Cmd{look=Vector2.right*1010});Drive(default,19);
        yield return Snap("11-Seilschaft");
        Drive(new Cmd{look=Vector2.left*1010});Drive(default,18);
        Drive(new Cmd{move=Vector2.up},180);Drive(default,5);
        float length=rope.distance;
        CheckGrat(length>7.96f&&length<8.02f&&r.waiting&&rope.curve<.05f,"8m limit "+length);
        Drive(new Cmd{r=true});
        CheckGrat(r.paired&&r.pendingRelease,"defer under load");
        Drive(new Cmd{r=true});
        Drive(new Cmd{move=Vector2.down},31);Drive(default,6);
        CheckGrat(rope.distance<7,"inward movement "+rope.distance);
        Drive(new Cmd{two=true});Drive(default,93);
        CheckGrat(rope.distance<3.3f&&!r.waiting,"partner closes "+rope.distance);
        Drive(new Cmd{r=true});
        CheckGrat(!rope.visible&&!r.paired,"detach on snow");
        float prior=0;
        foreach(var mode in new[]{RidgeGame.CatchMode.Early,RidgeGame.CatchMode.Assisted,RidgeGame.CatchMode.Basin}){
            PlaceGrat(4.34f,147.56f,0,13,90);
            r.guest=r.world.P(1.92f,147.33f);r.nina.Reset(r.guest,90);
            Drive(default,48);
            if(mode!=RidgeGame.CatchMode.Basin){
                Drive(new Cmd{r=true});Drive(new Cmd{y=true});Drive(default,21);Drive(new Cmd{one=true});
            }
            for(int j=0;j<70&&r.phase!=Stage.Slide;j++)Drive(new Cmd{move=Vector2.right});
            Drive(default,8);
            if(mode==RidgeGame.CatchMode.Early)Drive(new Cmd{g=true});
            Drive(default,66);
            CheckGrat(r.phase==Stage.Slide&&r.catchMode==mode&&r.slideDistance>prior,"slide "+mode+" "+r.slideDistance);
            if(mode==RidgeGame.CatchMode.Assisted)yield return Snap("12-Halt");
            prior=r.slideDistance;
            Drive(new Cmd{g=true});Drive(default,149);
            CheckGrat(r.Standing&&r.p.x<6,"back on snow");
            if(r.paired)Drive(new Cmd{r=true});
        }
        PlaceGrat(3,146.72f,22,10,65);
        r.guest=r.world.P(1.81f,148.15f);r.nina.Reset(r.guest,85);Drive(default,47);
        Drive(new Cmd{r=true});Drive(new Cmd{y=true});Drive(default,22);
        float early=0;
        for(int i=0;i<2;i++){
            Drive(new Cmd{four=true});
            for(int j=0;j<300&&r.drill==RidgeGame.Drill.Approach;j++)Drive();
            if(i==0){
                Drive(default,8);Drive(new Cmd{g=true});Drive(default,13);
                early=r.partnerSlide;
                CheckGrat(r.ninaCatch==RidgeGame.CatchMode.Early&&r.paired&&early>0,"G stabilises Nina "+early);
                yield return Snap("15-Nina");
            }else{
                Drive(default,38);
                CheckGrat(r.ninaCatch==RidgeGame.CatchMode.Assisted&&r.partnerSlide>early,"Nina auto "+r.partnerSlide);
            }
            Drive(new Cmd{gHold=true},114);
            CheckGrat(r.CanSeparate&&r.drill==RidgeGame.Drill.Idle,"Nina returned "+r.guest);
        }
        Drive(new Cmd{r=true});
    }
}
