using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Expedition {
    int grateErrors;
    string folder;
    void CheckGrat(bool ok,string note){
        Debug.Log("GRAT_"+(ok?"PASS ":"FAIL ")+note);
        if(!ok)grateErrors++;
    }
    IEnumerator Snap(string name){
        if(paced)yield break;
        for(int i=0;i<5;i++)yield return null;
        Debug.Log("GRAT_CAP "+name+" "+Screen.width+"x"+Screen.height);
        bool lensTest=Array.IndexOf(Environment.GetCommandLineArgs(),"--glacier-look")>=0;
        if(Application.isBatchMode||lensTest){
            int w=lensTest?Screen.width:1440,h=lensTest?Screen.height:810;
            if(w<800||h<450){w=1440;h=810;}
            var samples=lensTest&&cam.allowMSAA?4:1;
            var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,samples);
            var old=RenderTexture.active;
            if(ridge!=null&&ridge.mapOpen)MapProof(rt);
            else {cam.targetTexture=rt;cam.Render();if(ridge!=null&&(ridge.Indoors&&name!="Innen"||name=="Instrumente"||name=="Lager-I"||name=="Teepause"||name=="Erschoepft"||name=="Flanke"||ridge.windCountdown>0||ridge.glacierTrial&&!ridge.clean||ridge.HasSignal&&!ridge.clean||(ridge.radioTrial||ridge.rescueTrial)&&!ridge.clean))MapProof(rt);}
            var resolved=rt;
            if(samples>1){
                resolved=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.Default);
                Graphics.Blit(rt,resolved);
            }
            RenderTexture.active=resolved;
            var preview=new Texture2D(w,h,TextureFormat.RGB24,false);
            preview.ReadPixels(new Rect(0,0,w,h),0,0);preview.Apply();
            File.WriteAllBytes(Path.Combine(folder,name+".png"),preview.EncodeToPNG());Destroy(preview);
            cam.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
            if(resolved!=rt)RenderTexture.ReleaseTemporary(resolved);
            yield break;
        }
        yield return new WaitForEndOfFrame();
        var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);tex.Apply();
        File.WriteAllBytes(Path.Combine(folder,name+".png"),tex.EncodeToPNG());Destroy(tex);
        if(ridge!=null)Debug.Log($"GRAT_FRAME {name} {ridge.p} h={ridge.view.FrameHeight(ridge.hero):F3} ySole={1-cam.WorldToViewportPoint(ridge.p).y:F3}");
    }
    void PlaceGrat(float x,float z,float yaw,float pitch,float heading=0){
        var r=ridge;r.p=r.world.P(x,z);r.facing=heading;r.hero.Reset(r.p,heading);
        r.view.Set(yaw,pitch);r.Present(.02f,true);
    }
    IEnumerator GratProbe(){
        Application.logMessageReceived+=(msg,trace,type)=>{if(type==LogType.Exception||type==LogType.Error)grateErrors++;};
        folder=Path.Combine(Path.GetDirectoryName(Application.dataPath),"QA");
        Directory.CreateDirectory(folder);
        while(!UnityEngine.Rendering.SplashScreen.isFinished)yield return null;
        yield return new WaitForSecondsRealtime(.45f);
        yield return Snap("00-Menu");
        StartRidge(false,true);
        var r=ridge;
        yield return Snap("01-Lager");
        r.clean=true;
        Drive(new RidgeGame.Control{weather=true,light=true});Drive(default,95);
        yield return Snap("18-Abend");
        Drive(new RidgeGame.Control{weather=true});Drive(default,109);
        yield return Snap("19-Whiteout");
        Drive(new RidgeGame.Control{weather=true,light=true});Drive(default,105);
        CheckGrat(r.stormAmount==0&&r.duskAmount==0&&r.sky==RidgeGame.Sky.Klar,"light cycle");
        CheckGrat(r.view.FrameHeight(r.hero)>.143f&&r.view.FrameHeight(r.hero)<.205f,"wide camera");
        r.clean=true;
        PlaceGrat(2,65,0,4);
        yield return Snap("02-Gabelung");
        PlaceGrat(-26,87,0,-9);
        yield return Snap("03-Eismulde");
        PlaceGrat(38.5f,98,-14,8);
        yield return Snap("04-Felsband");
        CheckGrat(r.view.FrameHeight(r.hero)>.256f&&r.view.FrameHeight(r.hero)<.334f,"band camera");
        PlaceGrat(38.7f,98,-56,16);yield return Snap("16-Tiefblick");
        PlaceGrat(36.5f,93,-136,12,198);yield return Snap("17-Talwärts");
        PlaceGrat(0,153,155,9,180);
        yield return Snap("05-Schulter");
        r.SetSky(RidgeGame.Sky.Abendlicht,true);r.Present(.04f,true);
        yield return Snap("20-Abendgrat");
        r.SetSky(RidgeGame.Sky.Klar,true);
        PlaceGrat(1,6,146,6,165);r.view.close=true;r.Present(.016f,true);
        yield return Snap("06-Ausrüstung");
        PlaceGrat(-.72f,6,0,1,151);yield return Snap("14-Brille");
        r.view.close=false;r.clean=false;
        PlaceGrat(0,0,0,2);
        yield return TraverseQA();
        Debug.Log("GRAT_RESULT "+(grateErrors==0?"PASS":"FAIL "+grateErrors));
        Application.Quit(grateErrors==0?0:7);
    }
    IEnumerator TraverseQA(){
        var r=ridge;
        foreach(int lane in new[]{-1,1}){
            Vector3 prev=r.world.P(0,0);
            int bad=0;float worst=0;
            for(int j=1;j<=1550;j++){
                float z=j*.1f;float x=RidgeWorld.Trail(z,lane);
                Vector3 v=r.world.P(x,z);
                float horiz=new Vector2(x-prev.x,z-prev.z).magnitude;
                float slope=Abs(v.y-prev.y)/horiz;
                float delta=(r.world.Deflect(v,.27f)-v).magnitude;
                bool wall=false;
                foreach(var w in r.world.walls)wall|=w.Within(v,.3f);
                if(!wall&&slope>worst)worst=slope;
                if(!wall&&(slope>1.01f||delta>.001f)){
                    if(++bad<=10)Debug.Log($"GRAT_SLOPE {lane} {v} slope {slope:F2} overlap {delta:F2}");
                }
                prev=v;
            }
            Debug.Log($"GRAT_SURVEY {lane} {bad} steep or blocked, max {worst:F2}");
            CheckGrat(bad==0,"survey "+lane);
        }
        yield return RopeQA();
        yield return EdgeTests();
        yield return PlayRound(-1);
        yield return PlayRound(1);
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--grat-team")>=0){
            yield return PlayRound(1,true);
            yield return PlayRound(-1,true);
        }
    }
}
