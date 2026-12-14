using UnityEngine;
using Unity.Collections;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using static UnityEngine.Mathf;
using Cmd=RidgeGame.Control;

public partial class Expedition {
    // QA reel only. No free camera, inverse footage, overlays or prerecorded animation.
    int frames,channels;
    Texture2D picture;
    bool recordingSound;
    readonly List<short> mix=new();
    float loudest;
    double energy;
    readonly WaitForEndOfFrame frameEnd=new();
    const int filmRate=30;
    void CollectMix(){
        if(!recordingSound)return;
        int n=AudioRenderer.GetSampleCountForCaptureFrame()*channels;
        if(n<=0)return;
        using var audio=new NativeArray<float>(n,Allocator.Temp);
        if(AudioRenderer.Render(audio))for(int j=0;j<audio.Length;j++){
            var value=audio[j];
            loudest=Max(loudest,Abs(value));energy+=(double)value*value;
            mix.Add((short)RoundToInt(Clamp(value,-1,1)*32767));
        }
    }
    void SaveMix(){
        if(!recordingSound)return;
        int hz=AudioSettings.outputSampleRate;
        AudioRenderer.Stop();
        using var f=new BinaryWriter(File.Create(Path.Combine(folder,"Ton.wav")));
        f.Write(0x46464952);f.Write(36+mix.Count*2);f.Write(0x45564157);f.Write(0x20746d66);f.Write(16);
        f.Write((short)1);f.Write((short)channels);f.Write(hz);f.Write(hz*channels*2);f.Write((short)(channels*2));f.Write((short)16);
        f.Write(0x61746164);f.Write(mix.Count*2);foreach(short sample in mix)f.Write(sample);
        float rms=Sqrt((float)(energy/Max(1,mix.Count)));
        Debug.Log($"GRAT_MIX {hz}Hz {channels}ch peak {loudest:F4} RMS {rms:F4} duration {mix.Count/(float)(hz*channels):F3}");
        CheckGrat(rms>.0004f&&loudest<=1.001f&&Abs(mix.Count/(float)(hz*channels)-frames/(float)filmRate)<.13f,"capture audio");
    }
    RenderTexture snowTarget,snowResolve;
    IEnumerator RecordPlay(int n,Cmd cmd=default,float rotate=0,float tilt=0){
        for(int j=0;j<n;j++){
            float u=(float)j/n,v=(j+1f)/n;
            float blend=SmoothStep(0,1,v)-SmoothStep(0,1,u);
            cmd.look=new Vector2(rotate,tilt)*(blend/(ridge.climbing?.062f:.105f));
            ridge.Tick(cmd,1f/filmRate);
            if(snowTarget){
                var old=RenderTexture.active;
                cam.targetTexture=snowTarget;cam.Render();cam.targetTexture=null;
                Graphics.Blit(snowTarget,snowResolve);
                if(!ridge.clean)MapProof(snowResolve);
                RenderTexture.active=snowResolve;
                picture.ReadPixels(new Rect(0,0,picture.width,picture.height),0,0,false);
                RenderTexture.active=old;
            }else{
                yield return frameEnd;
                picture.ReadPixels(new Rect(0,0,picture.width,picture.height),0,0,false);
            }
            var bytes=picture.EncodeToJPG(95);
            File.WriteAllBytes(Path.Combine(folder,frames.ToString("D5")+".jpg"),bytes);
            CollectMix();
            if(++frames%120==0)Debug.Log("GRAT_REEL "+frames+" "+ridge.p+" "+ridge.phase);
            yield return null;
        }
    }
    IEnumerator SeenStroke(int hand,float side=0){
        yield return RecordPlay(1,new Cmd{lmb=hand==0,rmb=hand==1,move=Vector2.right*side});
        yield return RecordPlay(12);
    }
    IEnumerator GratFilm(){
        Application.logMessageReceived+=(msg,trace,type)=>{if(type==LogType.Exception||type==LogType.Error)grateErrors++;};
        folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../SummitWhiteout/QA/Expeditionslager/Film"));
        Directory.CreateDirectory(folder);
        while(!UnityEngine.Rendering.SplashScreen.isFinished)yield return null;
        StartRidge(false,true);var r=ridge;
        Application.targetFrameRate=-1;
        Time.captureFramerate=filmRate;
        recordingSound=AudioRenderer.Start();r.audition=recordingSound;
        channels=AudioSettings.speakerMode switch{
            AudioSpeakerMode.Mono=>1,AudioSpeakerMode.Quad=>4,AudioSpeakerMode.Surround=>5,
            AudioSpeakerMode.Mode5point1=>6,AudioSpeakerMode.Mode7point1=>8,_=>2};
        Debug.Log($"GRAT_CAPTURE {Screen.width}x{Screen.height} sound={recordingSound}");
        picture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        r.clean=true;
        yield return null;
        CollectMix();mix.Clear();energy=0;loudest=0;
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--freerock")>=0){
            yield return NewFootage();
        }else{
        yield return RecordPlay(35,default,-3);
        yield return RecordPlay(114,new Cmd{move=Vector2.up},13,-10);
        PlaceGrat(2.6f,62,7,3,0);
        yield return RecordPlay(89,new Cmd{move=Vector2.up},-21,2);
        yield return RecordPlay(8);
        PlaceGrat(-26,86.9f,0,-10,0);
        r.Velocity=Vector3.zero;
        yield return RecordPlay(62,new Cmd{move=Vector2.up});
        yield return RecordPlay(10);
        r.clean=false;yield return RecordPlay(1,new Cmd{f=true});yield return RecordPlay(27);
        yield return SeenStroke(0);
        yield return RecordPlay(12,default,3.95f);
        yield return SeenStroke(1);
        yield return RecordPlay(29);
        CheckGrat(r.rejected==1&&r.arms[0].Held,"film failure and pin");
        yield return RecordPlay(18,default,-3.95f);
        yield return SeenStroke(1);
        yield return RecordPlay(29,new Cmd{move=Vector2.up});
        yield return RecordPlay(18,new Cmd{move=Vector2.left});
        for(int j=0;j<4;j++){
            yield return SeenStroke(0,-1);yield return SeenStroke(1,-1);
            yield return RecordPlay(17,new Cmd{move=Vector2.left});
        }
        CheckGrat(r.sideSteps>0,"film lateral");
        r.clean=true;
        for(int j=0;j<10&&r.phase==RidgeGame.Phase.Wall&&!r.Landing;j++){
            yield return SeenStroke(0);yield return SeenStroke(1);
            yield return RecordPlay(30,new Cmd{move=Vector2.up});
        }
        CheckGrat(r.Landing,"film ascent "+r.p);
        if(r.Landing){
            yield return RecordPlay(1,new Cmd{jump=true});yield return RecordPlay(45);
        }else r.Recover();
        r.Velocity=Vector3.zero;
        PlaceGrat(3.1f,146.71f,15,10,60);
        r.guest=r.world.P(1.81f,148.18f);r.nina.Reset(r.guest,72);
        yield return RecordPlay(1,new Cmd{r=true});yield return RecordPlay(1,new Cmd{y=true});
        yield return RecordPlay(29);
        yield return RecordPlay(1,new Cmd{four=true});
        for(int j=0;j<244&&r.drill==RidgeGame.Drill.Approach;j++)yield return RecordPlay(1,default,.131f);
        yield return RecordPlay(15);yield return RecordPlay(1,new Cmd{g=true});
        CheckGrat(r.ninaCatch==RidgeGame.CatchMode.Early,"film catch");
        yield return RecordPlay(17);
        yield return RecordPlay(53,new Cmd{gHold=true});
        yield return RecordPlay(1,new Cmd{r=true});
        PlaceGrat(38.7f,97,196,18,186);
        yield return RecordPlay(93,new Cmd{move=Vector2.up},27,5);
        PlaceGrat(1.26f,139,170,7,177);
        yield return RecordPlay(86,new Cmd{move=Vector2.up},12,0);
        }
        SaveMix();
        File.WriteAllText(Path.Combine(folder,"frames.txt"),frames.ToString());
        Debug.Log("GRAT_FILM "+frames+" "+(grateErrors==0?"PASS":"FAIL "+grateErrors));Application.Quit(grateErrors==0?0:9);
    }
    IEnumerator NewFootage(){
        var r=ridge;
        void StartAt(float x,float z,float yaw,float tilt){
            r.Velocity=Vector3.zero;r.toastTime=0;r.captionEnd=0;
            PlaceGrat(x,z,yaw,tilt,yaw);r.safe=r.p;
        }
        var sprint=new Cmd{move=Vector2.up,run=true};
        var walk=new Cmd{move=Vector2.up};
        var lower=new Cmd{move=Vector2.down};
        yield return RecordPlay(81,default,-19,1);
        yield return RecordPlay(69,default,15,-1);
        yield return RecordPlay(47,walk,14,-10);
        yield return RecordPlay(62,sprint,6,-5);
        yield return RecordPlay(1,new Cmd{run=true,move=Vector2.up,jump=true});
        yield return RecordPlay(57,sprint,5,1);
        yield return RecordPlay(13);
        StartAt(1,7,21,8);
        yield return RecordPlay(93,default,26,4);
        StartAt(0,22,-41,7);
        yield return RecordPlay(88,walk,21,6);
        var wall=r.world.blocks[12];
        StartAt(wall.x,wall.y-wall.w-2.1f,0,-12);
        r.clean=false;
        for(int i=0;i<79&&r.phase==RidgeGame.Phase.Trail;i++){
            yield return RecordPlay(1,walk);
            if(r.tip.Contains("Fels greifen"))yield return RecordPlay(1,new Cmd{f=true});
        }
        CheckGrat(r.Free,"film mount "+r.p);
        var wallFoot=r.p;
        yield return RecordPlay(14);
        for(int i=0;i<440&&r.phase==RidgeGame.Phase.Rock;i++){
            if(r.shelf&&r.p.y-wallFoot.y>5f){
                yield return RecordPlay(25);yield return RecordPlay(1,new Cmd{jump=true});yield return RecordPlay(37);break;
            }
            if(r.NeedsHand){
                yield return RecordPlay(15);
                yield return RecordPlay(1,new Cmd{lmb=r.rockHand==0,rmb=r.rockHand==1});
                if(r.NeedsHand)yield return RecordPlay(5,new Cmd{move=Vector2.right});
            }else yield return RecordPlay(1,walk);
        }
        CheckGrat(r.phase==RidgeGame.Phase.Trail&&r.rockPlacements>=2&&r.p.y-wallFoot.y>7f,"film mantle "+r.p);
        yield return RecordPlay(69,default,DeltaAngle(r.view.yaw,180),r.view.pitch-21);
        yield return RecordPlay(1,new Cmd{abseil=true});
        yield return RecordPlay(36);
        CheckGrat(r.LineActive,"film rappel");
        yield return RecordPlay(57,lower,22,10);
        yield return RecordPlay(22);
        for(int i=0;i<201&&r.LineActive;i++)yield return RecordPlay(1,lower);
        yield return RecordPlay(24);
        CheckGrat(r.phase==RidgeGame.Phase.Trail&&!r.LineActive,"film down "+r.p);
        if(r.phase!=RidgeGame.Phase.Trail)r.Recover();
        StartAt(38.7f,98,-90,13);r.guest=r.world.P(39.33f,97);r.nina.Reset(r.guest,0);
        yield return RecordPlay(1,new Cmd{r=true});yield return RecordPlay(1,new Cmd{y=true});
        yield return RecordPlay(26);yield return RecordPlay(1,new Cmd{one=true});
        for(int i=0;i<62&&!r.Airborne;i++)yield return RecordPlay(1,sprint);
        for(int i=0;i<166&&r.phase==RidgeGame.Phase.Air;i++)yield return RecordPlay(1);
        CheckGrat(r.phase==RidgeGame.Phase.Hang,"film catch");
        yield return RecordPlay(43,default,29,7);
        yield return RecordPlay(1,new Cmd{g=true});yield return RecordPlay(142,default,39,4);
        CheckGrat(r.paired&&r.Standing,"film help");
        yield return RecordPlay(1,new Cmd{r=true});
        r.clean=true;
        r.SetSky(RidgeGame.Sky.Abendlicht,true);
        StartAt(0,150,9,7);
        yield return RecordPlay(75,walk,-11,-4);
        r.returning=false;
        StartAt(0,0,-17,7);
        yield return RecordPlay(94,default,24,3);
        StartAt(2.4f,64,17,4);
        yield return RecordPlay(92,walk,-34,11);
    }
}
