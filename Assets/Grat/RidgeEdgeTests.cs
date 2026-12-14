using UnityEngine;
using System.Collections;
using static UnityEngine.Mathf;
using Cmd=RidgeGame.Control;
using Stage=RidgeGame.Phase;

public partial class Expedition {
    IEnumerator EdgeTests(){
        var r=ridge;
        var low=r.world.P(-26,88.7f,.91f);var high=r.world.P(-26,92.41f,.91f);
        var track=new System.Collections.Generic.List<Vector3>();
        for(int i=0;i<30;i++)track.Add(r.world.FacePoint(r.world.walls[0],-26,Min(16,11+i*.2f))+new Vector3(0,.82f,-.47f));
        track.Add(r.world.P(-26,91.45f,.92f));
        r.rope.Measure(high,low,track);
        CheckGrat(r.rope.corners>0&&!r.rope.blocked&&r.rope.distance>Vector3.Distance(low,high)+.14f,"wrap over ice "+r.rope.distance+" corners "+r.rope.corners);
        for(int j=0;j<7;j++)r.rope.Measure(low+Vector3.right*2,low,track);
        CheckGrat(r.rope.corners==0,"clear bend on flat ground");
        PlaceGrat(-26,89.21f,0,6);
        Drive(new Cmd{f=true});Drive(default,3);Drive(new Cmd{move=Vector2.down});Drive(default,40);
        CheckGrat(!r.climbing&&r.phase==Stage.Trail&&r.p.z<90,"stop approach");
        Drive(new Cmd{f=true});Drive(default,28);
        Stroke(0);Stroke(1);
        var left=r.hero.Tip(0);var feet=r.p;
        Drive(new Cmd{jump=true});Drive(default,8);
        CheckGrat(r.phase==Stage.Wall&&(r.p-feet).sqrMagnitude<.001f,"reject early mantle");
        Drive(new Cmd{move=Vector2.up},9);Drive(default,12);
        CheckGrat((r.hero.Tip(0)-left).magnitude<.012f&&r.p.y>feet.y+.108f,"push under anchored pick");
        Drive(new Cmd{switchSide=true,close=true});Drive(default,15);
        CheckGrat((r.hero.Tip(0)-left).magnitude<.012f&&r.view.FrameHeight(r.hero)>.44f,"zoom and shoulder preserve pin");
        Drive(new Cmd{switchSide=true,close=true,recenter=true});Drive(default,22);
        for(int j=0;j<54&&r.arms[1].reserve>=8;j++)Stroke(1);
        float before=r.arms[1].reserve;
        Drive(default,75);
        CheckGrat(before<8&&r.arms[0].reserve>90&&r.arms[1].reserve>before+9,"independent fatigue "+before+" -> "+r.arms[1].reserve);
        Drive(default,404);
        Stroke(1);
        CheckGrat(r.Ready&&r.arms[1].reserve>90,"recovered hand");
        Drive(new Cmd{lmb=true});Drive(default,3);Drive(new Cmd{rmb=true});
        int right=r.arms[1].tries;
        r.Pause(true);Drive(new Cmd{jump=true,f=true},12);r.Pause(false);Drive(default,22);
        CheckGrat(r.arms[1].tries==right&&r.climbing,"menu clears buffer");
        var start=r.p;
        bool weak=false;
        for(int j=0;j<46&&r.phase==Stage.Wall&&!r.Landing;j++){
            Drive(new Cmd{move=Vector2.up},28);
            if(r.Landing)break;
            if(!r.arms[0].preview.good||!r.arms[1].preview.good){
                weak=true;
                Drive(new Cmd{move=Vector2.left},12);
                Stroke(0,-1);
                Stroke(1,-1);
                Drive(default,9);
            }else{Stroke(0);Stroke(1);}
        }
        CheckGrat(weak&&r.Landing&&r.p.x<start.x-.46f,"reactive traverse "+r.p+" "+r.tip);
        if(r.Landing){
            Drive(new Cmd{f=true});
            CheckGrat(r.phase==Stage.Wall,"F cannot bypass mantle");
            yield return Snap("13-Lippe");
            Drive(new Cmd{jump=true});Drive(default,34);
            CheckGrat(!r.climbing&&r.p.y>15.95f,"feet on bank");
            Drive(new Cmd{f=true});Drive(default,36);
            CheckGrat(r.phase==Stage.Wall&&r.upper,"position for descent");
            Drive(new Cmd{f=true});Drive(default,36);
            CheckGrat(!r.climbing&&r.p.y>15.95f,"return to upper bank");
        }
        if(r.climbing)r.Recover();
    }
}
