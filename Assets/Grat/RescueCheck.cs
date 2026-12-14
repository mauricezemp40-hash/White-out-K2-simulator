using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using Cmd=RidgeGame.Control;
public partial class Expedition {
    IEnumerator RescueChecks(){
        bool walkRound=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--around")>=0;
        var r=ridge;var t=r.world;
        folder=Path.Combine(Application.dataPath,"..","QA",walkRound?"Umweg":"Rettung");
        Directory.CreateDirectory(folder);
        r.BeginSearch(true);
        CheckGrat(r.glacierTrial&&!r.SaveSurvey()&&r.HasSignal,"trial save disabled");
        r.toastTime=0;
        Debug.Log("AID start "+r.p+" post "+r.standPost+" victim "+r.Survivor);
        yield return Snap("Notruf");
        r.MapMode(true);yield return Snap("Eiskarte");r.MapMode(false);
        const float dt=1/40f;
        var fissure=t.fractures[0];
        var edge=fissure.Lip(fissure.cols/2,0);
        float x=edge.x,z=edge.z;
        bool reached=true;
        Vector3 travelStart=r.p;
        IEnumerator March(Vector3 target,float stop=1,bool precise=false){
            var start=r.p;float best=9999;int blocked=0;
            for(int i=0;i<2400;i++){
                var delta=target-r.p;delta.y=0;
                if(delta.magnitude<stop)break;
                if(delta.magnitude<best-.14f){best=delta.magnitude;blocked=0;}else blocked++;
                if(blocked>163||r.recoveries>0){reached=false;break;}
                float yaw=Atan2(delta.x,delta.z)*Rad2Deg;
                float heading=yaw;
                if(!precise&&delta.magnitude>2){
                    float top=-999;
                    for(int k=0;k<13;k++){
                        float a=yaw+(k%2==0?1:-1)*((k+1)/2)*18;
                        Vector3 dir=Quaternion.Euler(0,a,0)*forward;
                        float score=Dot(dir,delta.normalized)*4;
                        if(blocked>30)score+=Sin((a-yaw)*Deg2Rad)*4;
                        var prev=r.p;
                        for(int j=1;j<=6;j++){
                            var q=r.p+dir*(j*.79f);q.y=t.Height(q.x,q.z);
                            if(t.LipDepth(q)>.2f||Abs(q.y-prev.y)>.56f||Physics.CheckSphere(q+up*.6f,.39f,RidgeWorld.CampMask)){
                                score-=20f/j;break;
                            }
                            score-=Abs(q.y-prev.y)*.15f;prev=q;
                        }
                        if(score>top){top=score;heading=a;}
                    }
                }
                r.view.Set(heading,9);
                r.Tick(new Cmd{run=delta.magnitude>4,move=Vector2.up,gHold=r.IceWarning>0},dt);
                if(i%143==0)yield return null;
            }
            for(int j=0;j<26;j++)r.Tick(default,dt);
            Debug.Log("AID leg "+start+" -> "+target+" reached "+r.p+" phase "+r.phase+" closest "+best);
        }
        // The central serac field blocks a direct beeline north. Traverse
        // under its south face, then enter the trough visible on the map.
        yield return March(t.P(x-13,z-69),1.75f);
        yield return March(t.P(x-11.8f,z-55),.86f);
        yield return March(t.P(x-4,z-12),1.38f);
        yield return Snap("Schneise");
        if(walkRound){
            float tip=fissure.Lip(0,0).x-6;
            yield return March(t.P(x-27,z-4),1);
            yield return March(t.P(tip,z-1),2);
            yield return March(t.P(tip,z+24),2);
            yield return Snap("West");
        }else{
            yield return March(t.P(x,z-3),.37f);
            yield return March(t.P(x,z+3.2f),.27f,true);
            r.view.Set(0,18);
            for(int i=0;i<36&&!r.LadderDown;i++){
                r.Tick(new Cmd{deploy=true},.02f);
                if(!r.LadderDown)r.Tick(new Cmd{move=Vector2.up,gHold=true},.055f);
            }
            CheckGrat(r.LadderDown,"deployed from walk "+r.p);
            bool over=false;
            for(int j=0;j<670&&r.LadderDown&&r.p.z<z+16;j++){
                r.Tick(new Cmd{move=Vector2.up,gHold=true},dt);
                if(r.CrossingIce&&!over&&r.p.z>z+8){over=true;yield return Snap("Ueberstieg");}
            }
            CheckGrat(over&&r.p.z>z+14,"walked across ladder "+r.p);
        }
        yield return March(r.standPost+forward*1.04f-left*.84f,1.2f);
        CheckGrat(reached&&r.CanWinch&&r.recoveries==0&&Distance(r.p,travelStart)>56,"route from start "+r.p+" distance "+r.odometer);
        if(!r.CanWinch){
            yield return Snap("Blockiert");
            // Keep the approach failure. Isolate and exercise the winch too.
            var rig=t.P(r.standPost.x+1.69f,r.standPost.z+1.3f);r.StandAt(rig);r.previousPoint=rig;
            Debug.Log("AID independent winch case after route failure");
        }
        r.view.Set(176,18);r.Present(dt,true);yield return Snap("Station");
        r.Tick(new Cmd{aid=true},dt);
        CheckGrat(r.WorkingLine,"start haul");
        if(!r.WorkingLine)yield break;
        for(int j=0;j<33;j++)r.Tick(default,dt);
        r.Tick(new Cmd{rmb=true},dt);
        CheckGrat(r.metresRaised==0,"wrong hand keeps line");
        r.Tick(new Cmd{lmb=true},dt);float prior=r.metresRaised;
        r.Tick(new Cmd{aid=true},dt);
        CheckGrat(!r.WorkingLine&&r.HasSignal&&prior>.5f,"leave winch locked");
        r.Tick(new Cmd{aid=true},dt);
        CheckGrat(r.WorkingLine&&prior==r.metresRaised,"resume winch");
        var time=r.rescueSeconds;r.mapOpen=true;r.Tick(new Cmd{rmb=true},2);r.mapOpen=false;
        CheckGrat(r.rescueSeconds==time&&r.metresRaised==prior,"map pause");
        for(int j=0;j<1300&&r.WorkingLine;j++){
            bool steady=r.Coming||r.Loaded||r.strain>.68f;
            if(!walkRound&&r.misses==0&&(r.Loaded||r.Coming))steady=false;
            bool tug=j%19==0&&!steady;
            r.Tick(new Cmd{gHold=steady,lmb=tug&&r.nextGlove==0,rmb=tug&&r.nextGlove==1},dt);
            if(j==75||j==136||j==213||j==343||j==431)yield return Snap("Hub"+j);
        }
        CheckGrat(r.aidState==RidgeGame.AidState.Safe&&r.logbook.rescued&&r.Remaining<.01f,"recovered "+r.successfulPulls+" pulls slips "+r.misses+" blocked "+r.heldGusts);
        CheckGrat(walkRound?r.heldGusts>0&&r.misses==0:r.misses>0,"gust and braking");
        CheckGrat(Distance(r.Survivor,r.standPost)<3&&Abs(t.Floor(r.Survivor)-r.Survivor.y)<.09f,"safe footing");
        for(int i=0;i<49;i++)r.Tick(default,dt);
        yield return Snap("Gerettet");
    }
}
