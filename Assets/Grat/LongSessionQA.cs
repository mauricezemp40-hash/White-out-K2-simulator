using System;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;

public partial class Expedition {
    // Replay the same keyboard/mouse controller in wall-clock time. The Windows
    // batch player doesn't paint IMGUI, so capture only the actual player camera.
    bool paced;
    int resumeTicks;
    int simFrames,captured,rendered,windowFrames;
    double realStart,renderSeconds,slowest;
    string directoryQA;
    RenderTexture previewTarget;
    Texture2D jpg;
    void BeginPacedTest(){
        paced=Application.isBatchMode&&Array.IndexOf(Environment.GetCommandLineArgs(),"--real-trek")>=0;
        if(!paced)return;
        directoryQA=Path.Combine(folder,"Zeitraffer");
        Directory.CreateDirectory(directoryQA);
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--real-continue")>=0){
            while(File.Exists(Path.Combine(directoryQA,"K2-"+(captured+1).ToString("0000")+".jpg")))captured++;
            resumeTicks=captured*160;
            Debug.Log($"REALTIME_REPLAY through {resumeTicks*.05:F1} s for {captured} existing captures");
        }
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=30;
        previewTarget=RenderTexture.GetTemporary(1440,810,24,RenderTextureFormat.Default);
        jpg=new Texture2D(1440,810,TextureFormat.RGB24,false);
        realStart=Time.realtimeSinceStartupAsDouble;
        Debug.Log("REALTIME_START "+DateTime.UtcNow.ToString("o"));
    }
    bool BehindSchedule=>simFrames>resumeTicks&&Time.realtimeSinceStartupAsDouble-realStart<(simFrames-resumeTicks)*.05;
    void CameraSample(bool store){
        double a=Time.realtimeSinceStartupAsDouble;
        var old=RenderTexture.active;
        var frame=cam.targetTexture;
        cam.targetTexture=previewTarget;
        cam.Render();
        if(store){
            RenderTexture.active=previewTarget;
            jpg.ReadPixels(new Rect(0,0,1440,810),0,0,false);jpg.Apply(false);
            var bytes=jpg.EncodeToJPG(89);
            string path=Path.Combine(directoryQA,"K2-"+(++captured).ToString("0000")+".jpg");
            try{File.WriteAllBytes(path,bytes);}
            catch(Exception err){Debug.LogWarning("Capture missed "+captured+" "+err.Message);}
        }
        RenderTexture.active=old;
        cam.targetTexture=frame;
        var sec=Time.realtimeSinceStartupAsDouble-a;
        if(!store){renderSeconds+=sec;windowFrames++;slowest=Math.Max(slowest,sec);}
        rendered++;
    }
    void PaceCheck(){
        simFrames++;
        if(simFrames<=resumeTicks)return;
        if(simFrames==resumeTicks+1)realStart=Time.realtimeSinceStartupAsDouble;
        var g=ridge;
        if(simFrames%4==0)CameraSample(simFrames%160==0);
        if(simFrames%1200!=0)return;
        double elapsed=Time.realtimeSinceStartupAsDouble-realStart;
        if(!g.world.ContainsSurvey(g.p)||!(g.p.sqrMagnitude<1e12f)||g.recoveries!=0)CheckGrat(false,"position or unexpected reset");
        Debug.Log($"REALTIME min {simFrames/1200} elapsed {elapsed:F1} at {g.p} phase {g.phase} hp {g.logbook.health:F0} air {g.logbook.air:F0} temp {g.Outside:F1} C load {Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB capture {captured} drawAvg {renderSeconds*1000/Math.Max(1,windowFrames):F2} ms max {slowest*1000:F2} ms");
        renderSeconds=slowest=windowFrames=0;
    }
    void EndPacedTest(){
        if(!paced)return;
        var elapsed=Time.realtimeSinceStartupAsDouble-realStart;
        CameraSample(true);
        Destroy(jpg);RenderTexture.ReleaseTemporary(previewTarget);
        Debug.Log($"REALTIME_END {DateTime.UtcNow:o} elapsed {elapsed:F2} simulation {simFrames*.05:F2} renders {rendered} frames {captured} resets {ridge.recoveries}");
        CheckGrat(ridge.summited&&ridge.visited==127&&ridge.recoveries==0&&elapsed>=(simFrames-resumeTicks)*.05-1,"wall clock trek");
    }
}
