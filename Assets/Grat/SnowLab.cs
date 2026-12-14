using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Expedition {
    IEnumerator SnowLab(){
        var r=ridge;var t=r.world;
        folder=Path.Combine(Application.dataPath,"..","QA","Firn-"+System.DateTime.UtcNow.ToString("HHmmss"));
        Directory.CreateDirectory(folder);
        if(!Application.isBatchMode&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--snow-film")>=0){
            yield return SnowFilm();yield break;
        }
        r.clean=true;
        var home=t.sites[0];
        void Set(Vector3 q,float yaw,float pitch,int minutes=438){
            t.NearMassif(q);r.facing=yaw;r.StandAt(q);r.previousPoint=r.safe=q;r.view.Set(yaw,pitch);
            r.logbook.minutes=minutes;r.UpdateSky();r.Present(.02f,true);
        }
        Set(t.P(home.x+27,home.z+54),38,17);yield return Snap("Eis");
        Set(t.P(11441,2342),-10,15,751);yield return Snap("Zunge");
        Set(t.resting[3],-147,24,551);yield return Snap("Schiefer");
        Set(t.sites[6],141,22,592);yield return Snap("Kuppe");
        Set(home,0,17);yield return Snap("Stein");
        int falls=r.hero.footfalls;
        var previous=r.hero.Shoe(0);float peak=0,high=0;
        for(int i=0;i<384;i++){
            r.Tick(new RidgeGame.Control{move=i<340?Vector2.up:Vector2.zero,run=i>=103&&i<300},1/60f);
            var left=r.hero.Shoe(0);peak=Max(peak,Vector3.Distance(left,previous));previous=left;
            float lift=left.y-t.Floor(left)-.116f;
            if(lift<.74f&&i>=144&&i<=291)high=Max(high,lift);
            if(i==89||i==169||i==173||i==176||i==179||i==194||i==369)yield return Snap("Schritt"+i);
        }
        CheckGrat(r.hero.footfalls-falls>10&&peak<.5f,"motion steps "+(r.hero.footfalls-falls)+" max move "+peak+" max lift "+high);
        CheckGrat(!r.Airborne&&Vector3.Distance(home,r.p)>16,"move and stop "+r.p);
        var entry=t.P(home.x+27,home.z+54);
        Set(entry,38,4);r.ResetApproach();
        for(int i=0;i<480&&r.IceWarning<=0;i++)r.Tick(new RidgeGame.Control{move=Vector2.up,run=true},1/60f);
        CheckGrat(r.IceWarning>2.65f,"natural break by running from icefall entry at "+r.p);
        for(int i=0;i<203;i++){
            r.Tick(new RidgeGame.Control{move=Vector2.up,run=true},1/60f);
            if(i==49||i==102||i==129||i==144||i==158||i==178||i==198)yield return Snap("Abbruch"+i);
        }
        Debug.Log("K2_BREAK running hits "+r.iceHits+" avoided "+r.iceAvoided);
        for(int k=0;k<3;k++){
            Set(entry,38,13);
            var origin=entry+new Vector3(18,13,19);
            float heat=r.logbook.heat;
            int guard=r.iceGuarded,hits=r.iceHits,missed=r.iceAvoided;
            r.BeginBreak(origin,entry);
            if(k==0){
                r.mapOpen=true;r.Tick(default,.8f);r.mapOpen=false;
                CheckGrat(r.IceWarning>2.7f,"map freezes warning");
            }
            for(int i=0;i<178;i++){
                r.Tick(new RidgeGame.Control{gHold=k==0,move=k==1?Vector2.right:Vector2.zero,run=k==1},1/60f);
                if(k==0&&i==125)yield return Snap("Deckung");
            }
            CheckGrat(k==0?r.iceGuarded>guard&&r.logbook.heat>heat-1:k==1?r.iceAvoided>missed:r.iceHits>hits&&r.logbook.heat<heat-5,
                "break response "+k+" guarded "+r.iceGuarded+" escaped "+r.iceAvoided+" hit "+r.iceHits);
        }
    }
    IEnumerator SnowFilm(){
        var r=ridge;var t=r.world;var home=t.sites[0];
        Application.targetFrameRate=-1;Time.captureFramerate=filmRate;
        recordingSound=AudioRenderer.Start();r.audition=recordingSound;
        channels=AudioSettings.speakerMode switch{
            AudioSpeakerMode.Mono=>1,AudioSpeakerMode.Quad=>4,AudioSpeakerMode.Surround=>5,
            AudioSpeakerMode.Mode5point1=>6,AudioSpeakerMode.Mode7point1=>8,_=>2};
        const int width=1440,height=810;
        snowTarget=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,4);
        snowResolve=RenderTexture.GetTemporary(width,height,24);
        picture=new Texture2D(width,height,TextureFormat.RGB24,false);
        r.clean=true;
        yield return null;
        CollectMix();mix.Clear();energy=loudest=0;
        Debug.Log("K2_FILM "+folder+" "+Screen.width+"x"+Screen.height);
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--radio-film")>=0){
            yield return RadioFilm();
        }else{
        var walk=new RidgeGame.Control{move=Vector2.up};
        var run=new RidgeGame.Control{move=Vector2.up,run=true};
        yield return RecordPlay(28,default,0,-7);
        yield return RecordPlay(59,walk,2,-9);
        yield return RecordPlay(81,run,10,3);
        var entry=t.P(home.x+27,home.z+54);
        r.ResetApproach();r.StandAt(entry);r.previousPoint=r.safe=entry;
        r.view.Set(38,4);r.facing=38;r.Present(.03f,true);
        r.clean=false;r.toastTime=0;r.regionTime=0;
        yield return RecordPlay(28,walk);
        for(int i=0;i<200&&r.IceWarning==0;i++)yield return RecordPlay(1,run);
        CheckGrat(r.IceWarning>2.65f,"film warning");
        yield return RecordPlay(39,run);
        var hold=new RidgeGame.Control{gHold=true,move=Vector2.up};
        yield return RecordPlay(66,hold);
        CheckGrat(r.iceHits==0&&r.iceAvoided+r.iceGuarded==1,"brake and cover in gameplay");
        yield return RecordPlay(57,run,7,-7);
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--ridge-rescue-film")>=0){
            void FrameAt(Vector3 point,float yaw,float pitch){
                t.NearMassif(point);r.facing=yaw;r.StandAt(point);r.safe=r.previousPoint=point;
                r.view.Set(yaw,pitch);r.Present(.02f,true);r.regionTime=r.toastTime=0;
                Debug.Log("REEL_CUT "+frames+" "+point);
            }
            r.BeginSearch(true);
            r.CycleSky();r.CycleSky();
            var crack=t.fractures[0];var bank=crack.Lip(crack.cols/2,0);
            FrameAt(t.P(bank.x-5.8f,bank.z-20),16,6);
            yield return RecordPlay(77,run,-11,-4);
            FrameAt(t.P(bank.x,bank.z+4.4f),0,25);
            r.clean=false;
            for(int j=0;j<19&&!r.LadderDown;j++){
                yield return RecordPlay(1,new RidgeGame.Control{deploy=true,move=Vector2.up,gHold=true});
            }
            CheckGrat(r.LadderDown,"film deploy");
            yield return RecordPlay(16);
            yield return RecordPlay(210,hold,0,-9);
            CheckGrat(r.p.z>bank.z+10&&r.recoveries==0,"film cross");
            r.CycleSky();r.CycleSky();
            FrameAt(t.P(r.standPost.x+.06f,r.standPost.z+1.29f),180,14);
            yield return RecordPlay(30);
            yield return RecordPlay(1,new RidgeGame.Control{aid=true});
            CheckGrat(r.WorkingLine,"film haul");
            for(int j=0;j<600&&r.WorkingLine;j++){
                bool brake=r.Loaded||r.Coming||r.strain>.68f;
                bool pull=j%15==9&&!brake;
                yield return RecordPlay(1,new RidgeGame.Control{gHold=brake,lmb=pull&&r.nextGlove==0,rmb=pull&&r.nextGlove==1});
            }
            CheckGrat(r.logbook.rescued,"film rescue complete");
            yield return RecordPlay(59,default,-19,3);
            r.clean=true;
            r.CycleSky();
            FrameAt(t.P(home.x+27,home.z+54),38,6);
            yield return RecordPlay(71,walk,-17,5);
            r.CycleSky();r.glacierTrial=r.rescueTrial=false;
        }
        r.clean=true;
        r.facing=159;r.StandAt(t.sites[6]);r.previousPoint=r.safe=r.p;
        r.logbook.minutes=569;r.UpdateSky();r.view.Set(159,15);r.Present(.02f,true);
        yield return RecordPlay(94,default,-46,14);
        }
        RenderTexture.ReleaseTemporary(snowTarget);
        RenderTexture.ReleaseTemporary(snowResolve);
        SaveMix();Time.captureFramerate=0;
        File.WriteAllText(Path.Combine(folder,"frames.txt"),frames.ToString());
        Debug.Log("K2_FILM_DONE "+frames);
    }
}
