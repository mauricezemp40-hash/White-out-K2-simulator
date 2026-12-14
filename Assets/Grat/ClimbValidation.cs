using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using Cmd=RidgeGame.Control;

public partial class Expedition {
    // Windows input test. Directions are computed from local terrain queries; no player placement.
    IEnumerator HighCamps(int first){
        var r=ridge;var t=r.world;
        const float dt=.05f;
        for(int id=first;id<=6;id++){
            var target=t.resting[id];
            var last=r.p;int blocked=0;bool rest=false;float heading=0;
            int i=0;
            Debug.Log("TREK from "+r.p+" to "+target+" id "+id);
            for(;i<39000;i++){
                if(id==6?r.summited&&r.phase==RidgeGame.Phase.Trail:r.CampNearby()==id)break;
                var d=target-r.p;d.y=0;
                float yaw=Atan2(d.x,d.z)*Rad2Deg;
                var n=t.FloorNormal(r.p);
                if(i%32==0){
                    if(i>0&&Distance(last,r.p)<.26f&&!rest)blocked++;else blocked=0;
                    last=r.p;
                }
                if(i>5000&&i%4000==0&&Distance(t.resting[id-1],r.p)<38)break;
                if(i%1000==0||blocked==6&&i%32==0||i%200==0&&d.magnitude<16){
                    Debug.Log($"TREK {id} {i} {r.p} {r.phase} slopeMode {r.onSlope} yaw {heading:F0}/{r.facing:F0} slope {n.y:F2} stamina {r.strength:F0} life {r.logbook.health:F1} heat {r.logbook.heat:F1} air {r.logbook.air:F1} {r.tip} {r.toast} saved {r.recoveries}");
                    yield return null;
                }
                if(blocked>8||r.recoveries>0)break;
                if(r.strength<18)rest=true;
                if(r.strength>93)rest=false;
                bool cold=r.logbook.heat<44&&r.logbook.meals>0;
                Cmd c=new Cmd{wipe=r.visor>.62f,meal=cold&&(r.Standing||r.AnchoredRest),axes=!r.logbook.picks&&!r.climbing,
                  bottle=r.logbook.air<68&&!r.MaskOn&&r.logbook.reserve>0||r.MaskOn&&r.logbook.air>97};
                if(r.climbing){
                    float yawUp=yaw;
                    if(r.onSlope&&d.magnitude>22){
                        float best=-999;
                        for(int j=-6;j<=6;j++){
                            float angle=yaw+j*17;
                            var direction=Quaternion.Euler(0,angle,0)*forward;
                            float score=Dot(direction,d.normalized)*4-.004f*Abs(DeltaAngle(heading,angle));
                            for(int f=1;f<7;f++){
                                var q=r.p+direction*(f*.89f);
                                q.y=t.Height(q.x,q.z);
                                if(t.AtLip(q)||t.Floor(q+up*14)>q.y+.26f||Physics.CheckSphere(q+up*.71f,.4f,1<<14)){
                                    score-=16f/f;break;
                                }
                            }
                            if(score>best){best=score;yawUp=angle;}
                        }
                        heading=yawUp;
                    }
                    var local=Quaternion.Euler(0,yawUp-r.facing,0)*forward;
                    c.move=new Vector2(local.x,local.z);
                    if(!r.onSlope){c.move=Vector2.up;c.jump=r.shelf;}
                    if(blocked>0)c.move=new Vector2(blocked<4?1:-1,.1f);
                    c.run=true;c.gHold=rest||cold;if(cold)c.move=Vector2.zero;
                    if(r.NeedsHand){c.lmb=r.rockHand==0;c.rmb=!c.lmb;}
                }else{
                    if(i%4==0||i==0){
                        float best=-1000;
                        for(int k=0;k<15;k++){
                            float angle=yaw+(k%2==0?1:-1)*((k+1)/2)*16;
                            var dir=Quaternion.Euler(0,angle,0)*forward;
                            float score=Dot(dir,d.normalized)*6-.006f*Abs(DeltaAngle(angle,heading));
                            if(blocked>0)score+=10*Sin((angle-yaw)*Deg2Rad)*(blocked>=5?-1:1);
                            var prev=r.p;
                            for(int j=1;j<=8;j++){
                                var q=r.p+dir*(j*1.15f);q.y=t.Height(q.x,q.z);
                                float rise=q.y-prev.y;
                                if(rise<-1.16f||t.Floor(q+up*14)>q.y+.26f||t.AtLip(q)||Physics.CheckSphere(q+up*.67f,.43f,1<<14)){
                                    score-=27f/j;break;
                                }
                                score-=(Abs(rise)*.17f+Max(0,rise-1)*.61f);
                                prev=q;
                            }
                            if(score>best){best=score;heading=angle;}
                        }
                    }
                    if(d.magnitude<22)heading=yaw;
                    if(id>1&&Distance(t.resting[id-1],r.p)<27)heading=yaw+(id==4?18:0);
                    r.view.Set(heading,-9);
                    c.move=Vector2.up;c.run=true;
                    var step=r.p+Quaternion.Euler(0,heading,0)*forward*.56f;
                    c.f=n.y<.766f||t.Height(step.x,step.z)>r.p.y+.5f||blocked>=2;
                }
                r.Tick(c,dt);
                if(paced){PaceCheck();while(BehindSchedule)yield return null;}
                if(i==3600)yield return Snap("Tour-"+id);
            }
            bool arrived=id<6?r.CampNearby()==id:r.summited;
            CheckGrat(arrived&&r.recoveries==0,$"trek {id} at {r.p} target {target} time {r.activeSeconds:F1} distance {r.odometer:F0} grips {r.rockPlacements} falls {r.slips}");
            if(!arrived||r.recoveries!=0){yield return Snap("Test-Ende");yield break;}
            if(id<6){
                r.CampMode(true);if(id==1)r.logbook.gear=2;
                r.Rest(60);r.Transmit();r.CampMode(false);
            }
        }
        if(!paced&&Application.isBatchMode&&r.SaveSurvey())
            System.IO.File.Copy(RidgeGame.SurveyFile(true),System.IO.Path.Combine(folder,"K2-Endurance.json"),true);
        r.showTrail=true;r.MapMode(true);
        yield return Snap("Spur");
        r.MapMode(false);
        CheckGrat(r.track.Count>450&&r.Destination==5,"descent bearings and recorded route "+r.track.Count);
        CheckGrat(r.visited==127&&r.summited&&r.recoveries==0,"continuous K2");
    }
}
