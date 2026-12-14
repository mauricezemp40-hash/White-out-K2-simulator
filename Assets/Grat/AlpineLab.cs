using System;
using System.IO;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using Cmd=RidgeGame.Control;

public partial class Expedition {
    // A batch-only test fixture. Never takes input from a Windows user or writes a regular save.
    IEnumerator SideStudy(){
        var r=ridge;var home=r.p;
        var sheet=new Texture2D(1440,810,TextureFormat.RGB24,false);
        var target=RenderTexture.GetTemporary(288,405,24,RenderTextureFormat.Default);
        var old=RenderTexture.active;
        var lens=cam.fieldOfView;
        for(int pass=0;pass<2;pass++){
            r.safe=home;r.Recover();r.view.Set(0,0);
            r.logbook.minutes=760;r.logbook.picks=pass==1;
            int before=r.hero.footfalls;
            float worst=0;
            var last=r.hero.Shoe(0);
            for(int j=0,frame=0;j<126;j++){
                r.Tick(new Cmd{move=Vector2.up,run=pass==1},1f/60);
                var shoe=r.hero.Shoe(0);worst=Max(worst,Vector3.Distance(last,shoe));last=shoe;
                if(frame>=5||j<53+frame*(pass==1?5:7))continue;
                cam.targetTexture=target;cam.fieldOfView=41;
                cam.transform.position=r.p+new Vector3(3.38f,1.18f,.58f);
                cam.transform.LookAt(r.p+Vector3.up*.98f);
                cam.Render();RenderTexture.active=target;
                sheet.ReadPixels(new Rect(0,0,288,405),frame*288,(1-pass)*405,false);
                RenderTexture.active=old;cam.targetTexture=null;cam.fieldOfView=lens;
                r.Present(.001f,true);frame++;
            }
            CheckGrat(r.hero.footfalls-before>=5&&worst<.44f,"stride "+pass+" steps "+(r.hero.footfalls-before)+" max foot move "+worst);
            yield return null;
        }
        sheet.Apply();File.WriteAllBytes(Path.Combine(folder,"Schritt.png"),sheet.EncodeToPNG());
        RenderTexture.ReleaseTemporary(target);Destroy(sheet);
    }
    IEnumerator AlpineLab(){
        var r=ridge;var t=r.world;
        bool soak=Array.IndexOf(Environment.GetCommandLineArgs(),"--soak")>=0;
        yield return SideStudy();
        r.safe=t.sites[0];r.Recover();
        if(!soak){
            r.CampMode(true);r.Transmit();r.Rest(360);r.CampMode(false);
            for(int i=1;i<=5;i++){
                r.safe=t.resting[i];t.NearMassif(r.safe);r.Recover();
                r.CampMode(true);r.Transmit();r.CampMode(false);
                CheckGrat(r.logbook.StationCount==i,"radio "+i);
            }
            r.logbook.heat=29;
            var point=t.sites[3];t.NearMassif(point);
            var n=t.FloorNormal(point);float yaw=Atan2(-n.x,-n.z)*Rad2Deg;
            PlaceGrat(point.x,point.z,yaw,-12,yaw);r.Tick(new Cmd{f=true},.02f);
            r.Tick(new Cmd{meal=true},.02f);
            CheckGrat(r.climbing&&r.logbook.heat<30,"no food while moving on wall");
            for(int i=0;i<115;i++)r.Tick(new Cmd{gHold=true,meal=i==112},.02f);
            CheckGrat(r.AnchoredRest&&r.logbook.heat>48,"rest and drink on wall");
        }
        int[] rates={20,30,60,90,120,144};
        int cases=0,steps=0,hard=0,slid=0,arrest=0,unsafeCases=0;
        float worstDepth=0,speed=0;
        double begin=Time.realtimeSinceStartupAsDouble;
        int length=t.fractures.Count;
        if(soak){QualitySettings.vSyncCount=0;Application.targetFrameRate=30;}
        for(int j=0;j<length;j++){
            var slot=t.fractures[j];
            foreach(int hz in rates){
                float dt=1f/hz;
                int col=Clamp(slot.cols/2+(hz%11-5)*2,3,slot.cols-3);
                var rim=slot.Lip(col,0);
                var foot=rim;
                for(int k=1;k<RidgeWorld.Break.Rows;k++){
                    var q=slot.Lip(col,k);if(q.y<foot.y)foot=q;
                }
                t.NearMassif(rim);
                r.safe=rim;r.Recover();r.Supply();
                r.logbook.minutes=(cases*17.51f)%1440;
                r.logbook.gear=cases%3;r.logbook.picks=(cases%2)==0;
                r.view.Set((j*71+hz)%360,12);
                int reset=r.recoveries;
                r.p=new Vector3(foot.x,rim.y+.52f,foot.z);
                r.previousPoint=r.p;r.Velocity=Vector3.zero;
                r.Tick(new Cmd{jump=true},dt);
                float penetration=0;
                string reason="";
                void Inspect(int tick){
                    float diff=t.Height(r.p.x,r.p.z)-r.p.y;
                    if(diff>penetration&&diff>.1f)reason=$"{r.phase} {r.p} t {tick} tip {r.tip}";
                    penetration=Max(penetration,diff);
                }
                for(int k=0;k<hz*10&&(r.Airborne||r.Down);k++){
                    r.Tick(default,dt);steps++;
                    speed=Max(speed,r.peakSpeed);
                    Inspect(k);
                    if(soak&&k%Max(1,hz/30)==0)yield return null;
                }
                if(r.recoveries>reset)hard++;else if(r.climbing)arrest++;else slid++;
                worstDepth=Max(worstDepth,penetration);
                if(soak&&cases%30==0){
                    var target=RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.Default);
                    cam.targetTexture=target;cam.Render();cam.targetTexture=null;RenderTexture.ReleaseTemporary(target);
                }
                {
                    // Vary direction while navigating back from the edge, at the same timestep.
                    for(int k=0;k<hz*3;k++){
                        r.Tick(new Cmd{move=Vector2.down,run=j%2==0,gHold=j%2==1,look=new Vector2(1.3f,0),axes=k==0},dt);
                        Inspect(k);
                        steps++;
                        if(soak&&k%Max(1,hz/30)==0)yield return null;
                    }
                }
                worstDepth=Max(worstDepth,penetration);
                if(!(r.p.sqrMagnitude<1e12f)||!(r.hero.Shoe(1).sqrMagnitude<1e12f)||penetration>.15f||r.peakSpeed>24.6f){
                    unsafeCases++;
                    if(unsafeCases<20)Debug.Log($"SLOT_WARNING {j} {hz} {foot} depth {penetration:F3} speed {r.peakSpeed:F2} {reason}");
                }
                cases++;
                if(cases%12==0){
                    Debug.Log($"LAB cases {cases} steps {steps} seconds {Time.realtimeSinceStartupAsDouble-begin:F2} memory {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB violations {unsafeCases}");
                    yield return null;
                }
            }
        }
        Debug.Log($"LAB_TOTAL cases {cases} steps {steps} elapsed {Time.realtimeSinceStartupAsDouble-begin:F2} depth {worstDepth:F3} speed {speed:F2} recovered {hard} stopped {slid} caught {arrest} violations {unsafeCases}");
        CheckGrat(unsafeCases==0&&cases==length*rates.Length,"crevasse matrix");
    }
}
