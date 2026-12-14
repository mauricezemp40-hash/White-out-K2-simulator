using System;
using System.IO;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using Cmd=RidgeGame.Control;
using Stage=RidgeGame.Phase;

public partial class Expedition {
    IEnumerator VariableTimestep(){
        while(!UnityEngine.Rendering.SplashScreen.isFinished)yield return null;
        folder=Path.Combine(Path.GetDirectoryName(Application.dataPath),"QA","Zeit");Directory.CreateDirectory(folder);
        Application.logMessageReceived+=(msg,trace,type)=>{if(type==LogType.Exception||type==LogType.Error)grateErrors++;};
        StartRidge(false,true);
        var r=ridge;
        int count=0;
        foreach(int fps in new[]{20,30,60,90,144}){
            float dt=1f/fps;
            void Hold(float duration,Cmd c=default){for(int i=0;i<CeilToInt(duration*fps);i++)r.Tick(c,dt);}
            void Click(int hand,float x=0){
                r.Tick(new Cmd{lmb=hand==0,rmb=hand==1,move=Vector2.right*x},dt);
                Hold(.39f);
            }
            foreach(var wall in r.world.walls)foreach(bool down in new[]{false,true}){
                r.Velocity=Vector3.zero;
                float offset=wall.ice?(down?wall.shift*1.5f:.052f*Sin(fps)):.96f*Cos(fps);
                PlaceGrat(wall.x+offset,down?wall.Back+1.2f:wall.z-.918f,down?179:2,12,down?180:0);
                float old=r.seconds;
                r.Tick(new Cmd{f=true},dt);Hold(1.48f);
                float lateral=0;
                bool atLip=false;
                for(int k=0;k<44&&r.phase==Stage.Wall;k++){
                    if(!down&&r.Landing){
                        atLip=true;r.Tick(new Cmd{jump=true},dt);Hold(1.42f);break;
                    }
                    bool dodge=wall.ice&&(!r.arms[0].preview.good||!r.arms[1].preview.good);
                    if(dodge){
                        float x=Sign(wall.shift),before=r.p.x;
                        Hold(.52f,new Cmd{move=Vector2.right*x});
                        Click(0,x);Click(1,x);
                        lateral+=Abs(r.p.x-before);Hold(.31f);continue;
                    }
                    Click(0);Click(1);
                    Hold(1.12f,new Cmd{move=down?Vector2.down:Vector2.up});
                    if(r.phase!=Stage.Wall)Hold(1.31f);
                }
                bool passed=!r.climbing&&(down?r.p.z<wall.z:r.p.z>wall.Back&&atLip);
                CheckGrat(passed,$"step {fps}Hz wall={wall.id} down={down} tall={r.p.y:F2} x={r.p.x:F2} dx={lateral:F2} t={r.seconds-old:F2}s {r.phase}");
                if(!passed){
                    foreach(var a in r.arms)Debug.Log($"GRAT_DIAG {a.hit.point} {a.hit.why} {a.preview.why} {a.state} {a.reserve:F2}");
                    yield return Snap("Test-"+fps+"-"+wall.id+"-"+down);
                    r.Recover();
                }
                foreach(var a in r.arms)a.reserve=100;
                count++;
                yield return null;
            }
        }
        CheckGrat(r.toeError<.018f&&r.reachError<.02f,$"range over {count} tests {r.reachError:F4} grip {r.toeError:F4} toe");
        Debug.Log("GRAT_STRESS "+(grateErrors==0?"PASS":"FAIL "+grateErrors));
        Application.Quit(grateErrors==0?0:9);
    }
}
