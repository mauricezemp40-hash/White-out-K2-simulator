using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using Cmd=RidgeGame.Control;

public partial class Expedition {
    IEnumerator RadioFilm(){
        var r=ridge;var t=r.world;
        var move=new Cmd{move=Vector2.up,run=true};
        // Keep one continuous run from the signal depot through the return.
        // Only the opening mountain shot and high-altitude epilogue are cuts.
        r.view.Set(-7,-8.5f);
        r.Present(.01f,true);
        for(int j=0;j<300;j++)r.Tick(default,1/30f);
        yield return RecordPlay(101,default,12,4);
        yield return RecordPlay(46,move,0,-6);
        r.RadioStart();r.clean=false;r.regionTime=0;
        Debug.Log("REEL_CUT depot "+frames);
        yield return RecordPlay(39);
        bool warned=false;
        for(int i=0;i<576&&!r.AtTuner;i++){
            var c=move;
            if(r.IceWarning>0){c.gHold=true;warned=true;}
            yield return RecordPlay(1,c);
        }
        CheckGrat(r.AtTuner&&warned,"film beacon and ice");
        if(!r.AtTuner)yield break;
        yield return RecordPlay(1,new Cmd{aid=true});
        for(int i=0;i<300&&r.radio==RidgeGame.Relay.Tune;i++){
            float diff=r.Channel-r.tuner;
            yield return RecordPlay(1,new Cmd{move=Vector2.right*(Abs(diff)<.035f?0:Sign(diff))});
        }
        CheckGrat(r.radio==RidgeGame.Relay.Return,"film signal");
        Debug.Log("REEL_TURN "+frames);
        yield return RecordPlay(60,default,180,-5);
        for(int i=0;i<534&&!r.RadioOver;i++){
            var c=move;c.gHold=r.IceWarning>.01f;
            yield return RecordPlay(1,c);
        }
        CheckGrat(r.radio==RidgeGame.Relay.Clear,"film sprint back");
        yield return RecordPlay(52);
        Debug.Log("REEL_CUT ridge "+frames);
        r.clean=true;r.radioTrial=r.glacierTrial=false;r.radio=RidgeGame.Relay.Off;
        r.lamp=false;r.logbook.minutes=441;r.UpdateSky();
        r.facing=157;r.StandAt(t.sites[5]);r.previousPoint=r.safe=r.p;
        r.view.Set(157,10);r.Present(.02f,true);
        yield return RecordPlay(112,default,37,3);
        r.facing=159;r.StandAt(t.sites[6]);r.previousPoint=r.safe=r.p;
        r.logbook.minutes=562;r.UpdateSky();r.view.Set(159,15);r.Present(.02f,true);
        yield return RecordPlay(94,default,-44,12);
    }
}
