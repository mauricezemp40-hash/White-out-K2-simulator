using UnityEngine;
using System.Collections;
using System.IO;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using Cmd=RidgeGame.Control;
public partial class Expedition {
    IEnumerator StrideLab(){
        var r=ridge;var land=r.world;
        folder=Path.Combine(Application.dataPath,"..","QA","Kamm-"+System.DateTime.UtcNow.ToString("HHmmss"));
        Directory.CreateDirectory(folder);
        r.clean=true;
        void Set(Vector3 pt,float yaw,float pitch,int time=436){
            land.NearMassif(pt);r.facing=yaw;r.StandAt(pt);r.previousPoint=r.safe=pt;r.view.Set(yaw,pitch);
            r.logbook.minutes=time;r.UpdateSky();r.Present(.016f,true);
        }
        Set(land.sites[0],0,-9);
        for(int i=0;i<360;i++)r.Tick(default,1/30f);
        CheckGrat(r.powderCount>0,"moving distant slide "+r.powderCount);
        yield return Snap("Lawine");
        var axis=land.vaultFrame*forward;
        var start=land.UnderVault(0,-42);
        Set(start,38,1);yield return Snap("Bogen");
        Set(land.UnderVault(1,-22),38,-4,1019);yield return Snap("Portal");
        Set(land.UnderVault(-1,-6),38,-11,718);yield return Snap("Tunnel");
        Set(land.UnderVault(1,5),218,18,719);yield return Snap("Eisboden");
        Set(land.P(10676,1918),69,8,644);yield return Snap("Mittelbruch");
        Set(land.P(11507,2426),41,12,610);yield return Snap("Moraene");
        Set(land.sites[5],157,10,441);yield return Snap("Wolken");
        Set(start,38,1);
        float best=200;bool inside=false;
        for(int j=0;j<870;j++){
            r.Tick(new Cmd{move=Vector2.up,run=true,gHold=r.IceWarning>.05f},1/60f);
            var dz=Dot(r.p-land.vault,axis);best=Min(best,Distance(r.p,land.vault));
            if(Abs(dz)<2&&Physics.Raycast(r.p+up*1.8f,up,out var ceiling,25,RidgeWorld.Collision)){
                inside=true;
                if(j%12==0)Debug.Log("VAULT clearance "+ceiling.distance);
            }
            if(j%120==0)Debug.Log("VAULT "+j+" "+r.p+" distance "+dz+" "+r.phase);
            if(dz>11.5f)break;
        }
        CheckGrat(inside&&Dot(r.p-land.vault,axis)>11&&r.recoveries==0,"vault through "+r.p+" closest "+best);
        yield return Snap("Ausgang");
        r.RadioStart();r.clean=false;
        CheckGrat(r.radioTrial&&!r.SaveSurvey(),"relay isolated");
        float left=r.radioTime;r.MapMode(true);r.Tick(default,.7f);r.MapMode(false);
        CheckGrat(Abs(left-r.radioTime)<.001f,"relay pause");
        r.toastTime=0;yield return Snap("Peilung");
        float dt=1/60f;
        for(int i=0;i<1250&&!r.AtTuner;i++){
            r.Tick(new Cmd{move=Vector2.up,run=true,gHold=r.IceWarning>.03f},dt);
        }
        CheckGrat(r.AtTuner,"antenna reached "+r.p+" range "+r.SignalRange);
        if(!r.AtTuner)yield break;
        r.Tick(new Cmd{aid=true},dt);r.Tick(new Cmd{aid=true},dt);
        CheckGrat(r.radio==RidgeGame.Relay.Search,"leave tuner");
        r.Tick(new Cmd{aid=true},dt);
        for(int i=0;i<489&&r.radio==RidgeGame.Relay.Tune;i++){
            float diff=r.Channel-r.tuner;
            r.Tick(new Cmd{move=Vector2.right*(Abs(diff)>.034f?Sign(diff):0)},dt);
            if(i==54)yield return Snap("Kanal");
        }
        CheckGrat(r.bandLocks==2&&r.radio==RidgeGame.Relay.Return,"both bands");
        r.view.Set(218,6);r.Present(.01f,true);
        for(int i=0;i<1680&&!r.RadioOver;i++){
            r.Tick(new Cmd{move=Vector2.up,run=true,gHold=r.IceWarning>.05f},dt);
            if(i==332){for(int j=0;j<10;j++)yield return null;yield return Snap("Heimweg");}
        }
        CheckGrat(r.radio==RidgeGame.Relay.Clear,"relay complete "+r.radioTime+" at "+r.p+" gap "+r.SignalRange);
        CheckGrat(r.SignalRange<3.8f,"at red beacon "+r.SignalRange);
        yield return Snap("Funk");
        r.RadioStart();
        for(int i=0;i<1911&&!r.RadioOver;i++)r.Tick(default,.05f);
        CheckGrat(r.radio==RidgeGame.Relay.Lost,"window timeout");
        r.Tick(new Cmd{aid=true},dt);
        CheckGrat(r.radio==RidgeGame.Relay.Search&&r.bandLocks==0&&r.radioTime<.01f,"restart");
    }
}
