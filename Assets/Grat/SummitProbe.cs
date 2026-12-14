using System;
using System.IO;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using Cmd=RidgeGame.Control;
using Stage=RidgeGame.Phase;

public partial class Expedition {
    IEnumerator TestField(){
        var r=ridge;var t=r.world;
        yield return Snap("Instrumente");
        r.CampMode(true);CheckGrat(r.Indoors,"enter shelter");
        r.Transmit();r.logbook.gear=2;r.Rest(60);
        CheckGrat(r.logbook.contract&&r.logbook.reserve==137&&r.logbook.meals==4,"equip and rest");
        yield return Snap("Innen");yield return Snap("Biwak");
        r.CampMode(false);
        r.logbook.minutes=430;r.UpdateSky();r.Present(.02f,true);
        r.Tick(new Cmd{axes=true},.02f);
        CheckGrat(r.logbook.picks,"equip ice tools");
        r.logbook.minutes=735;r.UpdateSky();r.Present(.02f,true);yield return Snap("Mittag");
        r.logbook.minutes=430;r.UpdateSky();r.Present(.02f,true);
        var home=t.resting[0];
        PlaceGrat(home.x+13.4f,home.z+2.4f,53,6,53);
        r.logbook.minutes=762;r.UpdateSky();r.Present(.02f,true);
        yield return Snap("Schiefer");
        r.prefs.snowFilter=1;r.Present(.02f,true);yield return Snap("Filter");
        r.prefs.snowFilter=.22f;r.logbook.minutes=430;r.UpdateSky();
        var cut=t.fractures[0];
        var a=cut.Lip(cut.cols/2,0);
        var b=cut.Lip(cut.cols/2,RidgeWorld.Break.Rows);
        t.NearMassif(a);
        PlaceGrat(a.x,a.z+3.2f,0,27);
        r.previousPoint=r.p;r.safe=r.p;
        var deep=cut.Middle;
        for(int j=0;j<=RidgeWorld.Break.Rows;j++){var v=cut.Lip(cut.cols/2,j);if(v.y<deep.y)deep=v;}
        var from=deep+Vector3.up*25;
        CheckGrat(t.Floor(from)<a.y-6&&Abs(t.Floor(from)-deep.y)<.03f,"crevasse depth "+(a.y-t.Floor(from)));
        yield return Snap("Riss");
        for(int j=0;j<15&&!r.LadderDown;j++){
            r.Tick(new Cmd{deploy=true},.02f);
            if(!r.LadderDown)for(int k=0;k<5;k++)r.Tick(new Cmd{move=Vector2.up},.02f);
        }
        CheckGrat(r.LadderDown,"ladder "+r.p+" "+r.toast);
        for(int j=0;j<540;j++){
            r.Tick(new Cmd{move=Vector2.up,gHold=true},.02f);
            if(j==152)yield return Snap("Leiter");
            if(r.p.z>b.z-1)break;
        }
        CheckGrat(r.p.z>b.z-2&&r.recoveries==0,"cross "+r.p+" end "+b+" "+r.phase+" "+r.tip);
        CheckGrat(r.hero.rungSteps>=10&&r.hero.maxRungError<.012f,"RUNG contacts "+r.hero.rungSteps+" max "+r.hero.maxRungError);
        if(!r.Airborne){
            r.logbook.minutes=760;r.UpdateSky();r.Present(.02f,true);yield return Snap("Firn");
            r.prefs.snowFilter=1;r.Present(.02f,true);yield return Snap("FirnDunkel");
            r.prefs.snowFilter=.22f;
            r.logbook.minutes=506;r.UpdateSky();r.Present(.02f,true);yield return Snap("Sturm");
            r.logbook.minutes=1340;r.lamp=true;r.UpdateSky();r.Present(.02f,true);yield return Snap("Nacht");
        }
        r.logbook.minutes=740;r.lamp=false;r.UpdateSky();
        // Start a jump above an unbridged part of the same slot.
        var lip=cut.Lip(cut.cols/2+9,0);
        var low=lip;
        for(int j=1;j<RidgeWorld.Break.Rows;j++){
            var v=cut.Lip(cut.cols/2+9,j);if(v.y<low.y)low=v;
        }
        int before=r.recoveries;
        r.p=new Vector3(low.x,lip.y+.6f,low.z);r.previousPoint=r.p;r.Velocity=Vector3.zero;
        r.Tick(new Cmd{jump=true},.02f);
        float peak=0;
        for(int j=0;j<450&&(r.Airborne||r.Down);j++){
            r.Tick(default,.02f);peak=Max(peak,r.peakSpeed);
        }
        CheckGrat(peak>9&&peak<21.2f&&!r.Airborne&&r.recoveries>before,"open slot fall peak "+peak+" recoveries "+r.recoveries+" height "+(lip.y-low.y));
        r.logbook.air=28;r.logbook.heat=40;
        r.Tick(new Cmd{meal=true,bottle=true},.02f);
        CheckGrat(r.logbook.meals==3&&r.MaskOn&&r.logbook.air>28&&r.logbook.heat>60,"food and bottle");
        r.logbook.health=0;
        r.Tick(default,.02f);
        CheckGrat(r.Down&&r.Fatal,"collapse before evacuation");
        for(int i=0;i<225&&r.Down;i++)r.Tick(default,.02f);
        CheckGrat(r.logbook.evacs==1&&r.logbook.health==100&&r.CampNearby()==0,"evacuate and replenish");
    }
    IEnumerator SummitProbe(){
        Application.logMessageReceived+=(m,s,t)=>{if(t==LogType.Exception||t==LogType.Error)grateErrors++;};
        Debug.Log("K2_PROBE started "+Screen.width+"x"+Screen.height);
        for(int i=0;i<15&&!UnityEngine.Rendering.SplashScreen.isFinished;i++)yield return null;
        Debug.Log("K2_PROBE splash done");
        folder=Path.Combine(Path.GetDirectoryName(Application.dataPath),"QA","Nord");
        Directory.CreateDirectory(folder);
        
        bool descending=Application.isBatchMode&&Array.IndexOf(Environment.GetCommandLineArgs(),"--k2-retrace")>=0;
        if(descending)File.Copy(Path.Combine(folder,"K2-Endurance.json"),RidgeGame.SurveyFile(true),true);
        StartRidge(descending,true,true);var r=ridge;var t=r.world;
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--cliff-lab")>=0){
            yield return CliffLab();
            Debug.Log("CLIFF_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:7);yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--stride-lab")>=0){
            yield return StrideLab();
            Debug.Log("STRIDE_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:7);yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--storm-check")>=0){
            yield return StormChecks();
            Debug.Log("STORM_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:7);yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--rescue-check")>=0){
            yield return RescueChecks();
            Debug.Log("RESCUE_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:7);yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--cut-study")>=0){
            yield return CutStudy();
            Debug.Log("FRACTURE_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:7);yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--snow-lab")>=0){
            yield return SnowLab();
            Debug.Log("SNOW_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));
            Application.Quit(grateErrors==0?0:7);yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--glacier-look")>=0){
            yield return GlacierLook();
            Debug.Log("LOOK_RESULT "+(grateErrors==0?"PASS":"FAIL"));
            Application.Quit(grateErrors==0?0:7);yield break;
        }
        if(descending){
            yield return Retrace();
            Debug.Log("RETRACE_RESULT "+(grateErrors==0?"PASS":"FAIL"));Application.Quit(grateErrors==0?0:7);yield break;
        }
        if(Application.isBatchMode&&Array.IndexOf(Environment.GetCommandLineArgs(),"--alpine-lab")>=0){
            yield return AlpineLab();
            Debug.Log("LAB_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:7);yield break;
        }
        yield return Snap("01-Start");
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--k2-glacier")>=0){
            yield return IceApproach();
            Debug.Log("K2_WALK "+(grateErrors==0?"PASS":"FAIL"));Application.Quit(grateErrors==0?0:7);yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--expedition06")>=0){
            yield return TestField();
            Debug.Log("FIELD_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:7);yield break;
        }
        var start=r.p;
        r.Tick(new Cmd{r=true},.03f);
        r.Tick(new Cmd{y=true},.03f);
        for(int i=0;i<32;i++)r.Tick(default,.033f);
        CheckGrat(r.paired,"K2 rope join");
        r.Tick(new Cmd{r=true},.03f);
        CheckGrat(!r.paired,"K2 rope release");
        r.MapMode(true);r.Tick(new Cmd{move=Vector2.up},.03f);
        CheckGrat(start==r.p,"map pause");
        yield return Snap("02-Karte");
        CheckGrat(reliefChart!=null,"chart generated");
        r.MapMode(false);
        for(int i=0;i<1020;i++)r.Tick(new Cmd{move=Vector2.up,run=true},1f/60);
        CheckGrat(r.p.z-start.z>30&&r.recoveries==0,"approach "+r.p+" distance "+r.odometer);
        yield return Snap("03-Gletscher");
        var initial=centreK;float original=extentK;
        void InputK(EventType kind,Vector2 at,int button=0,float wheel=0){
            SurveyMap(new Event{type=kind,button=button,mousePosition=at,delta=new Vector2(0,wheel)},true);
        }
        var mid=new Vector2((W-390)*.5f,H*.5f);
        InputK(EventType.ScrollWheel,mid,0,-3);
        CheckGrat(extentK<original,"zoom");
        InputK(EventType.MouseDown,mid);InputK(EventType.MouseDrag,mid+Vector2.right*110);InputK(EventType.MouseUp,mid+Vector2.right*110);
        CheckGrat(!r.marked&&centreK.x<initial.x,"drag without pin");
        InputK(EventType.MouseDown,mid);InputK(EventType.MouseUp,mid);
        CheckGrat(r.marked&&Vector2.Distance(t.EastNorth(r.mark),centreK)<.02f,"map click");
        InputK(EventType.MouseDown,mid,1);
        CheckGrat(!r.marked,"remove mark");
        centreK=initial;extentK=original;
        var abc=mid+Vector2.Scale(t.EastNorth(t.sites[1])-centreK,new Vector2(1,-1))*H/extentK;
        InputK(EventType.MouseDown,abc);InputK(EventType.MouseUp,abc);
        r.showTrail=true;r.finder=true;int trackCount=r.track.Count;
        var savePos=r.p;CheckGrat(r.SaveSurvey(),"save");
        Destroy(r.world.root.gameObject);yield return null;
        StartRidge(true,true,true);r=ridge;t=r.world;
        CheckGrat(Vector3.Distance(r.p,savePos)<.1f&&r.marked&&Vector3.Distance(r.mark,t.sites[1])<.1f,"resume approach and pin");
        CheckGrat(r.showTrail&&r.finder&&r.track.Count>=trackCount,"recorded route resumed");
        r.clean=true;
        for(int id=0;id<=6;id++){
            var point=t.sites[id];t.NearMassif(point);
            CheckGrat(Abs(t.Floor(point)-point.y)<.025f,"floor "+id+" diff "+(t.Floor(point)-point.y));
            if(id>0&&id<6)CheckGrat(t.FloorNormal(t.resting[id]).y>.93f,"snow shelf "+id);
            var d=t.sites[6]-point;
            float yaw=id==6?215:id==0?6:id==1?-38:id==3?91:id==4?130:id==5?167:Atan2(d.x,d.z)*Rad2Deg;
            var q=t.resting[id];
            PlaceGrat(q.x,q.z,yaw,id==6?12:id==0?-16:id==3||id==4||id==5?12:-15,yaw);
            r.previousPoint=r.p;r.Velocity=Vector3.zero;
            if(id==2){r.MapMode(true);extentK=2470;centreK=t.EastNorth(point);yield return Snap("06-Detail");r.MapMode(false);}
            yield return Snap("Lager-"+id);
            if(id==5){
                r.logbook.minutes=1024;r.UpdateSky();r.view.Set(144,11);r.Present(.02f,true);
                CheckGrat(r.TakePicture(folder),"photograph from camp IV");
                r.logbook.minutes=430;r.UpdateSky();
            }
        }
        for(int j=0;j<6;j++)CheckGrat(t.TerrainLink(j,j+1),"terrain link "+j+" to "+(j+1));
        CheckGrat(t.camps.Count==21,"21 shelters");
        for(int j=1;j<7;j++){
            var at=t.resting[j];PlaceGrat(at.x,at.z,0,0);
            r.previousPoint=r.p;r.Velocity=Vector3.zero;r.Tick(default,.02f);
        }
        CheckGrat(r.summited&&r.visited==127,"K2 journal "+r.visited);
        r.Tick(new Cmd{y=true},.02f);
        CheckGrat(r.finished,"K2 report");
        Destroy(r.world.root.gameObject);yield return null;
        StartRidge(true,true,true);r=ridge;
        CheckGrat(r.visited==127&&r.marked&&r.summited,"resume "+r.p);
        t=r.world;
        var loc=t.sites[3];
        t.NearMassif(loc);var normal=t.FloorNormal(loc);
        float heading=Atan2(-normal.x,-normal.z)*Rad2Deg;
        PlaceGrat(loc.x,loc.z,heading,-24,heading);r.previousPoint=r.p;
        r.logbook.picks=true;
        r.Tick(new Cmd{f=true},.02f);
        CheckGrat(r.onSlope,"steep ice "+normal);
        for(int j=0;j<240;j++){
            r.Tick(new Cmd{move=Vector2.up,lmb=r.rockHand==0,rmb=r.rockHand==1,gHold=r.strength<24},.034f);
        }
        CheckGrat(r.p.y>loc.y+2&&r.rockPlacements>0,"ascent "+(r.p.y-loc.y)+" picks "+r.rockPlacements+" "+r.tip);
        yield return Snap("07-Aufstieg");
        r.Tick(new Cmd{abseil=true},.02f);
        float high=r.p.y;
        for(int j=0;j<54;j++)r.Tick(new Cmd{move=Vector2.down},.03f);
        CheckGrat(r.p.y<high-1,"lowered "+(high-r.p.y)+" phase "+r.phase+" "+r.tip);
        yield return Snap("08-Seil");
        r.Recover();
        Application.targetFrameRate=-1;
        var render=RenderTexture.GetTemporary(2560,1440,24);
        cam.targetTexture=render;
        var samples=new System.Collections.Generic.List<float>();
        for(int j=0;j<151;j++){
            r.Tick(new Cmd{look=new Vector2(2,0)},.017f);cam.Render();yield return null;
            if(j>30)samples.Add(Time.unscaledDeltaTime*1000);
        }
        samples.Sort();float sum=0;foreach(float sample in samples)sum+=sample;
        Debug.Log($"K2_PERF render texture 2560x1440 120 samples mean {sum/120:F2} ms median {samples[60]:F2} ms p95 {samples[114]:F2} ms");
        cam.targetTexture=null;RenderTexture.ReleaseTemporary(render);
        Debug.Log("K2_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:7);
    }
}
