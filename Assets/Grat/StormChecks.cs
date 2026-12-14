using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

public partial class Expedition {
    IEnumerator StormChecks(){
        var r=ridge;var t=r.world;
        folder=Path.Combine(Application.dataPath,"..","QA","Wetter");Directory.CreateDirectory(folder);
        Vector3 home=t.sites[0],start=t.P(home.x+27,home.z+54);
        void Set(Vector3 q,float yaw,float tilt){
            t.NearMassif(q);r.StandAt(q);r.facing=yaw;r.safe=r.previousPoint=q;r.view.Set(yaw,tilt);
            r.Present(.02f,true);r.regionTime=r.toastTime=0;
        }
        Set(start,38,3);r.CycleSky();
        CheckGrat(r.previewSky==0,"weather cannot be changed in regular expedition");
        r.glacierTrial=true;
        string[] names={"Mittag","Flocken","Sturm","Abend","Nacht","Normal"};
        float begin=r.logbook.minutes;
        for(int k=0;k<6;k++){
            r.CycleSky();r.clean=k!=2;
            for(int j=0;j<92;j++){
                r.Tick(default,.03333f);
                if(j%2==0)yield return null;
            }
            yield return Snap(names[k]);
            CheckGrat(r.previewSky==(k+1)%6&&(k!=2||r.front>.9f)&&(k!=4||r.night>.9f&&r.lamp),"preview "+names[k]+" "+r.front+" "+r.night);
        }
        CheckGrat(r.logbook.minutes-begin<3&&r.previewSky==0&&!r.lamp,"return to running clock and original lamp");
        r.glacierTrial=false;r.clean=false;r.logbook.minutes=490;r.UpdateSky();
        var above=t.P(12258,5638);t.NearMassif(above);
        for(int i=0;i<94;i++){
            var q=t.P(above.x+(i%9)-4,above.z+i/9-4);
            if(Abs(t.Floor(q)-q.y)>.04f)continue;
            var slope=t.FloorNormal(q);
            if(slope.y>.69f||slope.y<.53f)continue;
            Set(q,Atan2(-slope.x,-slope.z)*Rad2Deg,-13);
            r.Tick(new RidgeGame.Control{f=true},.03f);
            if(r.onSlope)break;
        }
        CheckGrat(r.onSlope,"real upper slope "+r.p);
        for(int attempt=0;attempt<2;attempt++){
            for(int j=0;j<3100&&r.windCountdown==0;j++){
                r.Tick(new RidgeGame.Control{gHold=true},.05f);
                if(j%150==0)yield return null;
            }
            CheckGrat(r.windCountdown>3,"gust appears on wall");
            var initial=r.windCountdown;r.mapOpen=true;r.Tick(default,4);r.mapOpen=false;
            CheckGrat(r.windCountdown==initial,"wind respects map");
            float before=r.strength;
            for(int j=0;j<74;j++){
                r.Tick(new RidgeGame.Control{gHold=attempt==0},.05f);
                if(j==48)yield return Snap(attempt==0?"Halt":"Wind");
            }
            Debug.Log("WIND strength "+before+" -> "+r.strength+" held "+r.bracedBlows+" missed "+r.badBlows);
            CheckGrat(attempt==0?r.bracedBlows==1&&r.strength>=before-1:r.badBlows==1&&r.strength<before-8,"response "+attempt);
        }
    }
}
