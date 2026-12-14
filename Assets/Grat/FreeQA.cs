using System;
using System.IO;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using Cmd=RidgeGame.Control;
using Stage=RidgeGame.Phase;

public partial class Expedition {
    IEnumerator FreeTests(){
        Application.logMessageReceived+=(m,s,t)=>{if(t==LogType.Exception||t==LogType.Error)grateErrors++;};
        while(!UnityEngine.Rendering.SplashScreen.isFinished)yield return null;
        folder=Path.Combine(Path.GetDirectoryName(Application.dataPath),"QA","Frei");
        Directory.CreateDirectory(folder);
        StartRidge(false,true);
        var r=ridge;
        void Warp(float x,float z,float yaw){
            r.phase=Stage.Trail;r.climbing=false;r.Velocity=Vector3.zero;r.view.close=false;
            PlaceGrat(x,z,yaw,9,yaw);r.safe=r.p;r.strength=100;
        }
        yield return Snap("01-Lager");
        CheckGrat(r.world.camps.Count==10,"shelters "+r.world.camps.Count);
        r.clean=true;
        PlaceGrat(.17f,7,43,8,37);yield return Snap("11-Messe");
        PlaceGrat(-.44f,4,-58,8,-58);yield return Snap("12-Kuppeln");
        PlaceGrat(0,151,1,8);yield return Snap("13-Hochlager");
        PlaceGrat(0,1,0,8);r.SetSky(RidgeGame.Sky.Abendlicht,true);r.Present(.04f,true);
        yield return Snap("14-Daemmerung");
        r.SetSky(RidgeGame.Sky.Klar,true);
        PlaceGrat(1,23,-26,1,-27);yield return Snap("15-Gneis");
        PlaceGrat(0,0,0,11);r.clean=false;
        Drive(new Cmd{move=Vector2.up},32);
        CheckGrat(Abs(r.Velocity.magnitude-2.1f)<.01f,"walk "+r.Velocity.magnitude);
        Drive(new Cmd{move=Vector2.up,run=true},29);
        CheckGrat(Abs(r.Velocity.magnitude-4.6f)<.01f,"sprint "+r.Velocity.magnitude);
        yield return Snap("02-Sprint");
        Drive(new Cmd{jump=true,move=Vector2.up,run=true});Drive(default,8);
        CheckGrat(r.Airborne,"jump "+r.p);
        yield return Snap("03-Sprung");
        Drive(default,28);CheckGrat(r.Standing,"touchdown "+r.lastImpact+" "+r.p);
        int rocks=0,climbed=0;
        foreach(int index in new[]{5,4,3,0,6,12,13,14}){
            var b=r.world.blocks[index];
            if(index==14)Warp(b.x+b.z+1.68f,b.y,-90);
            else Warp(b.x,b.y-b.w-2.1f,0);
            for(int i=0;i<75&&r.phase==Stage.Trail;i++){
                Drive(new Cmd{move=Vector2.up});
                if(r.tip.Contains("Fels greifen"))Drive(new Cmd{f=true});
            }
            if(index==14&&!r.Free){
                Debug.Log("FREI alternate approach at inclined foot "+r.p+" "+r.phase);
                Warp(b.x,b.y+b.w+1.53f,180);
                for(int i=0;i<55&&r.phase==Stage.Trail;i++){
                    Drive(new Cmd{move=Vector2.up});
                    if(r.tip.Contains("Fels greifen"))Drive(new Cmd{f=true});
                }
            }
            Debug.Log($"FREI onset {index} {r.phase} {r.p} {r.tip}");
            if(!r.Free)continue;
            rocks++;
            var start=r.p;
            bool checkedHold=false;
            for(int j=0;j<2700&&r.phase==Stage.Rock;j++){
                if(r.shelf&&j>10){
                    Drive(new Cmd{jump=true});
                    if(r.phase==Stage.Crest){Drive(default,24);break;}
                }
                if(r.NeedsHand){
                    if(!checkedHold){
                        var wait=r.p;
                        Drive(new Cmd{move=Vector2.up,lmb=r.rockHand==1,rmb=r.rockHand==0},4);
                        CheckGrat(Vector3.Distance(wait,r.p)<.002f&&r.NeedsHand,"wrong hand held "+index);
                        checkedHold=true;
                    }
                    Drive(new Cmd{lmb=r.rockHand==0,rmb=r.rockHand==1});
                    if(r.NeedsHand)Drive(new Cmd{move=Vector2.right},5);
                }else Drive(r.strength<23?new Cmd{gHold=true}:new Cmd{move=Vector2.up});
                if(j==9&&index==3)yield return Snap("04-Klettern");
                if(j==82&&index==12)yield return Snap("05-Wand");
                if(j==217&&index==13)yield return Snap("07-Steilwand");
            }
            Debug.Log($"FREI rock {index} {r.phase} gained {r.p.y-start.y:F2}m pos {r.p} force {r.strength:F1} {r.tip}");
            if(r.phase==Stage.Trail&&r.p.y>start.y+.34f){
                climbed++;
                if(index==3||index==0||index==12){
                    yield return Snap("Top-"+index);
                    r.view.Set(180,19);Drive(new Cmd{abseil=true});
                    Debug.Log("FREI line "+r.phase+" "+r.p+" "+r.toast);
                    CheckGrat(r.LineActive,"anchor "+index);
                    if(r.LineActive){
                        Drive(default,24);Drive(new Cmd{move=Vector2.down},index==12?51:23);yield return Snap("Seil-"+index);
                        if(index==12){
                            Drive(default,8);
                            var halt=r.p;Drive(default,10);
                            CheckGrat(Vector3.Distance(r.p,halt)<.09f&&r.LineActive,"brake on rope "+Vector3.Distance(r.p,halt));
                        }
                        for(int i=0;i<192&&r.LineActive;i++)Drive(new Cmd{move=Vector2.down});
                        Debug.Log("FREI landed "+r.phase+" "+r.p+" "+r.toast);
                        CheckGrat(!r.LineActive&&r.phase==Stage.Trail,"rope landing "+index);
                        if(r.LineActive)r.Recover();
                    }
                }
            }
        }
        CheckGrat(rocks==8&&climbed==8,"rocks "+rocks+" tops "+climbed);
        CheckGrat(r.rockPlacements>15,"technical grips "+r.rockPlacements);
        var wall=r.world.blocks[12];
        foreach(int hz in new[]{30,60,120}){
            Warp(wall.x,wall.y-wall.w-2.1f,0);
            var step=new Cmd{move=Vector2.up};
            for(int i=0;i<hz*3&&r.phase==Stage.Trail;i++){
                r.Tick(step,1f/hz);
                if(r.tip.Contains("Fels greifen"))r.Tick(new Cmd{f=true},1f/hz);
            }
            var start=r.p;
            for(int i=0;i<hz*2&&r.phase==Stage.Rock;i++)r.Tick(step,1f/hz);
            CheckGrat(r.phase==Stage.Rock&&r.p.y>start.y+.75f,"entry "+hz+" Hz "+start+" to "+r.p+" "+r.tip);
        }
        Warp(0,11,0);
        var safe=r.p;
        r.p+=Vector3.up*10;
        Drive(new Cmd{jump=true});Drive(default,65);
        CheckGrat(r.Standing&&Vector3.Distance(safe,r.p)<.28f&&r.lastImpact>12,"fall "+r.lastImpact+" "+r.p);
        Warp(38.7f,98,-90);
        for(int i=0;i<90&&!r.Airborne;i++)Drive(new Cmd{move=Vector2.up,run=true});
        CheckGrat(r.Airborne,"over the edge "+r.phase+" "+r.p);
        Drive(default,9);
        yield return Snap("08-Sturz");
        for(int i=0;i<110&&r.Airborne;i++)Drive(new Cmd{gHold=true});
        Debug.Log("FREI slide "+r.phase+" "+r.p+" "+r.toast);
        Warp(38.7f,98,-90);r.guest=r.world.P(39.33f,97);r.nina.Reset(r.guest,0);
        Drive(new Cmd{r=true});Drive(new Cmd{y=true});Drive(default,23);Drive(new Cmd{one=true});
        CheckGrat(r.paired,"belay at ledge");
        for(int i=0;i<65&&!r.Airborne;i++)Drive(new Cmd{move=Vector2.up,run=true});
        for(int i=0;i<140&&r.phase==Stage.Air;i++)Drive();
        CheckGrat(r.phase==Stage.Hang,"arrest over edge "+r.p+" "+r.phase+" "+r.rope.distance);
        yield return Snap("09-Fang");
        Drive(default,13);Drive(new Cmd{g=true});Drive(default,6);
        CheckGrat(r.catchSpeed>2&&r.catchTravel>.017f&&r.catchTravel<3,"dynamic arrest "+r.catchSpeed+" m/s travel "+r.catchTravel);
        for(int j=0;j<190&&r.phase==Stage.Hang;j++)Drive();
        CheckGrat(r.paired&&r.Standing,"rope rescue "+r.p);
        r.Recover();
        int gaps=0,high=0;var best=Vector3.zero;
        var summit=RidgeGame.SummitPoint;
        r.world.NearMassif(summit);
        CheckGrat(Physics.Raycast(summit+Vector3.up*58,Vector3.down,out var top,150,RidgeWorld.Collision)&&top.point.y>1350,"K2 physics "+top.point);
        r.p=top.point;r.toastTime=0;r.hero.Reset(r.p,180);r.view.Set(180,21);r.Present(.02f,true);
        yield return Snap("10-K2");
        r.world.NearMassif(r.p,true);
        for(int i=0;i<36;i++)for(int j=0;j<=260;j++){
            float radius=20*j;
            var pt=Quaternion.Euler(0,i*10,0)*Vector3.forward*radius+new Vector3(0,2400,76);
            if(!Physics.Raycast(pt,Vector3.down,out var hit,3500,RidgeWorld.Collision))gaps++;
            else if(hit.point.y>best.y)best=hit.point;
            if(hit.point.y>900)high++;
        }
        CheckGrat(gaps==0&&high>0,"surface survey gaps "+gaps+" high "+high+" highest "+best);
        r.p=best;r.hero.Reset(r.p,180);r.view.Set(180,18);r.Present(.02f,true);
        yield return Snap("06-Massiv");
        Debug.Log("FREI_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:7);
    }
}
