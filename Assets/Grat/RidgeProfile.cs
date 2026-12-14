using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static UnityEngine.Mathf;
using Cmd=RidgeGame.Control;

public partial class Expedition {
    IEnumerator VirtualPress(Keyboard device,Mouse pointer,ushort buttons,params Key[] keys){
        InputSystem.QueueStateEvent(device,new KeyboardState(keys));
        InputSystem.QueueStateEvent(pointer,new MouseState{buttons=buttons});
        yield return null;
        ridge.Tick(Cmd.Get(device,pointer),.028f);
        InputSystem.QueueStateEvent(device,new KeyboardState());
        InputSystem.QueueStateEvent(pointer,new MouseState());
        yield return null;
        ridge.Tick(Cmd.Get(device,pointer),.028f);
    }
    IEnumerator ClockFrames(string testName,int frames,int mode){
        var r=ridge;
        var timings=new List<float>(frames);
        var centre=r.view.yaw;
        var press=new Cmd();
        float total=0;
        for(int i=-25;i<frames;i++){
            if(mode==0)press.move=Vector2.up;
            if(mode==1||mode==3){
                press.look=new Vector2((centre+Sin(i*.014f)*21-r.view.yaw)/.105f,0);
            }
            if(mode==2){
                press.lmb=i==1;press.rmb=i==49;
                press.move=(i>98?Vector2.up:Vector2.zero);
            }
            r.Tick(press,Clamp(Time.unscaledDeltaTime,.002f,.044f));
            yield return null;
            if(i<0)continue;
            float ms=Time.unscaledDeltaTime*1000f;
            total+=ms;timings.Add(ms);
        }
        timings.Sort();
        Debug.Log($"GRAT_TIME {testName} {Screen.width}x{Screen.height} {frames} frames mean {total/frames:F2}ms {1000*frames/total:F1}fps median {timings[frames/2]:F2}ms P95 {timings[(int)(frames*.95f)]:F2}ms P99 {timings[(int)(frames*.99f)]:F2}ms max {timings[^1]:F2}ms");
    }
    IEnumerator GratProfile(){
        Application.logMessageReceived+=(msg,trace,type)=>{if(type==LogType.Exception||type==LogType.Error)grateErrors++;};
        folder=Path.Combine(Path.GetDirectoryName(Application.dataPath),"QA","Profil");Directory.CreateDirectory(folder);
        while(!UnityEngine.Rendering.SplashScreen.isFinished)yield return null;
        Application.targetFrameRate=-1;
        Debug.Log($"GRAT_MACHINE {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType} {SystemInfo.graphicsMemorySize}MB {SystemInfo.processorType} {SystemInfo.systemMemorySize}MB Unity {Application.unityVersion}");
        StartRidge(false,true);
        var r=ridge;
        yield return Snap("Lager");
        var kb=InputSystem.AddDevice<Keyboard>();
        var pointer=InputSystem.AddDevice<Mouse>();
        yield return VirtualPress(kb,pointer,0,Key.W,Key.L,Key.Q,Key.LeftCtrl);
        CheckGrat(r.p.z>0&&r.lamp&&r.view.close&&r.view.shoulder<0,"Unity keyboard W L Q Ctrl");
        yield return VirtualPress(kb,pointer,0,Key.L,Key.Q,Key.LeftCtrl);
        yield return VirtualPress(kb,pointer,0,Key.R);
        yield return VirtualPress(kb,pointer,0,Key.Enter);Drive(default,20);
        CheckGrat(r.paired,"Unity R Enter");
        yield return ClockFrames("Camp",196,0);
        yield return VirtualPress(kb,pointer,0,Key.R);
        CheckGrat(!r.paired,"Unity R release");
        PlaceGrat(2,65,0,4);yield return ClockFrames("Fork",184,1);
        PlaceGrat(2,65,0,4);yield return Snap("Gabelung");
        PlaceGrat(38.7f,98,-33,12);yield return ClockFrames("Shelf",185,3);
        PlaceGrat(-26,89,0,-6);
        yield return VirtualPress(kb,pointer,0,Key.F);
        Drive(default,25);
        yield return VirtualPress(kb,pointer,1);Drive(default,9);
        CheckGrat(r.arms[0].Held&&!r.arms[1].Held,"Unity LMB left hand");
        yield return VirtualPress(kb,pointer,2);Drive(default,9);
        CheckGrat(r.Ready,"Unity RMB right hand");
        CheckGrat(!r.prefs.Bind(4,Key.W)&&r.prefs.Bind(4,Key.J),"remap collision check");
        InputSystem.QueueStateEvent(kb,new KeyboardState(Key.J));yield return null;
        var custom=Cmd.Get(kb,pointer);r.prefs.Apply(ref custom,kb,r.nextSide);
        CheckGrat(custom.f,"alternate binding F");
        r.prefs.oneHand=true;custom=new Cmd{lmb=true};r.prefs.Apply(ref custom,kb,1);
        CheckGrat(custom.rmb&&!custom.lmb,"one hand alternate");
        r.prefs.oneHand=false;
        InputSystem.RemoveDevice(pointer);InputSystem.RemoveDevice(kb);
        yield return ClockFrames("Wall",184,2);
        var pin=r.hero.Tip(0);
        var candidate=r.Candidate(0,Vector2.zero);
        foreach(var size in new[]{new Vector2Int(1280,800),new Vector2Int(1600,700),new Vector2Int(960,540)}){
            Screen.SetResolution(size.x,size.y,FullScreenMode.Windowed);
            for(int j=0;j<20;j++)yield return null;
            Drive(default,10);
            float diff=Vector3.Distance(candidate.point,r.Candidate(0,Vector2.zero).point);
            string actual=Screen.width+"x"+Screen.height;
            CheckGrat(diff<.02f&&(r.hero.Tip(0)-pin).magnitude<.01f&&r.Ready,actual+" aspect / contact delta "+diff);
            yield return Snap("Wand-"+actual);
        }
        r.Pause(true);yield return Snap("Pause");
        r.page=1;yield return Snap("Einstellungen");
        r.page=2;yield return Snap("Tasten");
        r.page=0;r.Pause(false);
        Debug.Log("GRAT_PROFILE "+(grateErrors==0?"PASS":"FAIL "+grateErrors));
        Application.Quit(grateErrors==0?0:8);
    }
}
