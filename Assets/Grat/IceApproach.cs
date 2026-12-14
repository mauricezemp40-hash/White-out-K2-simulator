using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Expedition {
    // QA-only input pilot. Never move the actor directly or place anything in the scene.
    IEnumerator IceApproach(){
        var r=ridge;var t=r.world;
        BeginPacedTest();
        var start=r.p;
        var points=new Vector3[]{start+new Vector3(0,0,36),t.P(11060,2060),t.P(11990,2790),t.P(12729,3750),t.sites[1]};
        int j=0,turn=0;var last=start;
        float dt=.05f,heading=0;
        Vector3 detour=Vector3.zero,farSide=Vector3.zero;
        for(int i=0;i<38500&&j<points.Length;i++){
            var toward=points[j]-r.p;toward.y=0;
            if(toward.magnitude<(j==0?2:j==4?45:32)){Debug.Log("K2_WALK fix "+j+" "+r.p);j++;continue;}
            if(detour!=Vector3.zero&&Vector3.Distance(detour,r.p)<4){detour=farSide;farSide=Vector3.zero;}
            if(detour==Vector3.zero&&i%10==0){
                foreach(var f in t.fractures){
                    var left=f.Lip(0,16);var right=f.Lip(f.cols,16);
                    float dist=left.z-r.p.z;
                    if(dist<.5f||dist>23||r.p.x<left.x-1||r.p.x>right.x+1)continue;
                    bool east=right.x-r.p.x<r.p.x-left.x+22;
                    detour=t.P(east?right.x+10:left.x-10,left.z-10);
                    farSide=t.P(detour.x,left.z+16);
                    Debug.Log("K2_WALK detour "+detour);
                    break;
                }
            }
            if(detour!=Vector3.zero){toward=detour-r.p;toward.y=0;}
            if(i%20==0){
                if(i>0&&Vector3.Distance(last,r.p)<.42f)turn=4;
                last=r.p;
            }
            if(i%5==0){
                float direct=Atan2(toward.x,toward.z)*Rad2Deg;
                float best=-999;
                for(int k=0;k<17;k++){
                    float yaw=direct+(k%2==0?1:-1)*((k+1)/2)*17;
                    var dir=Quaternion.Euler(0,yaw,0)*Vector3.forward;
                    float score=Vector3.Dot(dir,toward.normalized)*3.8f-.009f*Abs(DeltaAngle(heading,yaw));
                    if(turn>0)score+=4*Sin((yaw-direct)*Deg2Rad);
                    Vector3 prev=r.p;
                    for(int f=1;f<=9;f++){
                        var q=r.p+dir*(f*.9f);
                        q.y=t.Height(q.x,q.z);
                        if(Abs(q.y-prev.y)>.57f||Physics.CheckSphere(q+Vector3.up*.55f,.4f,RidgeWorld.CampMask)){
                            score-=18f/f;break;
                        }
                        score-=Abs(q.y-prev.y)*.21f;prev=q;
                    }
                    if(score>best){best=score;heading=yaw;}
                }
                if(turn>0)turn--;
                r.view.Set(heading,6);
            }
            r.Tick(new RidgeGame.Control{move=Vector2.up,run=true,wipe=r.visor>.44f,meal=r.logbook.heat<50},dt);
            if(paced){PaceCheck();while(BehindSchedule)yield return null;}
            if(i%2400==0){Debug.Log("K2_WALK "+i+" "+r.p+" "+r.phase+" "+r.tip+" "+r.odometer);yield return null;}
            if(i==9500||i==17500)yield return Snap("Glacier-"+i);
        }
        CheckGrat(j==5&&r.recoveries==0&&(r.visited&2)!=0,"base to ABC "+r.p+" "+r.odometer+" m "+r.activeSeconds+" s");
        yield return Snap("ABC");
        if(grateErrors==0&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--summit-endurance")>=0)
            yield return HighCamps(1);
        EndPacedTest();
    }
}
