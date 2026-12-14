using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using static Route;
using static UnityEngine.Mathf;
public partial class Expedition {
    string captureFolder;
    bool probing;
    int errors;
    Keyboard testKeys;
    IEnumerator KeyFrame(params Key[] keys){
        InputSystem.QueueStateEvent(testKeys,new KeyboardState(keys));
        yield return null;
        Controls();
    }
    void Probe(){
        if(probing)return;
        probing=true;
        captureFolder=Path.Combine(Path.GetDirectoryName(Application.dataPath),"QA");
        Directory.CreateDirectory(captureFolder);
        Application.logMessageReceived+=(message,trace,type)=>{
            if(type==LogType.Exception||type==LogType.Error)errors++;
        };
        StartCoroutine(RunProbe());
    }
    IEnumerator PhotoOf(string name){
        for(int i=0;i<4;i++)yield return null;
        yield return new WaitForEndOfFrame();
        var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
        tex.Apply();
        File.WriteAllBytes(Path.Combine(captureFolder,name+".png"),tex.EncodeToPNG());Destroy(tex);
    }
    void Test(bool valid,string code){
        Debug.Log("SW_TEST "+(valid?"OK ":"FAIL ")+code);
        if(!valid)errors++;
    }
    IEnumerator RunProbe(){
        while(!UnityEngine.Rendering.SplashScreen.isFinished)yield return null;
        yield return new WaitForSecondsRealtime(.6f);
        yield return PhotoOf("01-menu");
        Open(ScreenMode.Help);yield return PhotoOf("09-help");
        Page(5);Open(ScreenMode.Atlas);yield return PhotoOf("10-atlas");
        testKeys=InputSystem.AddDevice<Keyboard>();
        Open(ScreenMode.Start);
        yield return KeyFrame(Key.Enter);
        Test(mode==ScreenMode.Playing,"enter");
        Present(.02f);
        yield return PhotoOf("02-start");
        float initialZ=pos.z;
        yield return KeyFrame(Key.W,Key.F,Key.Space,Key.L);
        Test(rec.crampons&&lamp&&pos.z>initialZ,"keyboard movement, crampons, headlamp");
        yield return KeyFrame(Key.Escape);
        Test(mode==ScreenMode.Pause,"pause");
        yield return KeyFrame();
        yield return KeyFrame(Key.Escape);
        Test(mode==ScreenMode.Playing,"unpause");
        yield return KeyFrame();
        InputSystem.RemoveDevice(testKeys);
        Begin(false);Present(.02f);
        var samples=new List<float>();
        for(int i=0;i<90;i++){Present(.016f);yield return null;samples.Add(Time.unscaledDeltaTime*1000);}
        samples.Sort();Debug.Log($"SW_PROFILE {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType} {Screen.width}x{Screen.height} median {samples[45]:0.00}ms p95 {samples[85]:0.00}ms");
        float lastZ=0;int stuck=0;
        for(int leg=0;leg<4;leg++){
            if(leg==2)Begin(false);
            int s=leg==0||leg==3?-1:1,dir=leg%2==0?1:-1;
            bool photographed=false,wallShot=false,saved=false,weatherShot=false;
            int count=0;bool bad=false;
            rec.crampons=true;
            while(mode==ScreenMode.Playing&&travel==dir&&count<170000){
                frameTravel=0;
                for(int i=0;i<170&&mode==ScreenMode.Playing&&travel==dir;i++){
                    float z=pos.z;
                    if(Abs(z-lastZ)<.0001f)stuck++;else stuck=0;
                    lastZ=z;
                    if(stuck>150){bad=true;break;}
                    if(AtGap&&!rec.ladder&&Abs(pos.x+24)<1.5f)Ladder();
                    int w=Wall(z,2);
                    if(w>=0&&!Has(w,side)&&!insideWall)InstallRope();
                    var input=Guide(dir,s*dir<0,s*dir>0,.04f);
                    if(stamina<25&&w<0)for(int j=0;j<140;j++)Motor(Vector3.zero,false,false,.05f);
                    Motor(input,w>=0,false,.04f);count++;
                    if(leg==0&&!photographed&&pos.z>163.8f)break;
                    if(dir==1&&!wallShot&&pos.z>259.5f)break;
                    if(!weatherShot&&leg==0&&pos.z>353)break;
                    if(!saved&&leg==0&&rec.checkpoint==505)break;
                }
                if(bad||count>=170000){
                    Debug.Log($"SW_TEST STOP {leg} {pos} {side} center {Center(pos.z,s)} wall {Wall(pos.z)} {hint} {stamina} {rec.falls}");break;
                }
                Present(.02f);yield return null;
                if(leg==0&&!photographed&&pos.z>163.8f){
                    photographed=true;pitch=24;Present(.02f);yield return PhotoOf("03-bridge");Test(rec.ladder,"ladder");
                }
                if(dir==1&&!wallShot&&pos.z>259.5f){
                    wallShot=true;yield return PhotoOf(s<0?"04-ice":"07-rock");
                }
                if(!weatherShot&&leg==0&&pos.z>353){
                    weatherShot=true;SetWeather(2);
                    for(int i=0;i<100;i++){Motor(Vector3.zero,false,false,.05f);Present(.05f);yield return null;}
                    yield return PhotoOf("05-storm");SetWeather(0);
                }
                if(!saved&&leg==0&&rec.checkpoint==505){
                    saved=true;int bits=rec.anchorBits;Begin(true);
                    Test(rec.ladder&&rec.crampons&&rec.anchorBits==bits&&pos.z==505,"reload");
                }
            }
            Test(!bad&&count<170000&&(dir==1?rec.camp&&down&&rec.ascent==s:mode==ScreenMode.Finish&&rec.descent==s),"leg "+leg+" pos "+pos+" clock "+Clock(rec.elapsed)+" falls "+rec.falls);
            if(bad||count>=170000)break;
            if(leg==0){yaw=151;pitch=1;Present(.02f);yield return PhotoOf("06-camp");}
            if(leg==1)yield return PhotoOf("08-finish");
        }
        Begin(false);
        for(int i=0;i<440;i++)Motor(Vector3.forward,false,false,.04f);
        Test(pos.z>15&&pos.z<38,"approach");
        Turn();for(int i=0;i<900&&mode==ScreenMode.Playing;i++)Motor(Vector3.back,false,false,.04f);
        Test(mode==ScreenMode.Finish&&!rec.camp,"turnaround");
        Begin(false);
        for(int i=0;i<1000&&pos.z<36;i++)Motor(Guide(1,true,false,.04f),false,false,.04f);
        InstallRope();rec.crampons=true;
        for(int i=0;i<300&&pos.z<38.35f;i++)Motor(Guide(1,true,false,.04f),true,false,.04f);
        stamina=.001f;Motor(Vector3.forward,true,false,.04f);
        Test(safeHang&&fallTime>0,"rope arrest");
        for(int i=0;i<28;i++)Motor(Vector3.zero,false,false,.04f);
        Motor(Vector3.zero,true,false,.04f);
        Test(!safeHang&&pos.z<38&&rec.falls==1,"rope recovery");
        Debug.Log("SW_RESULT "+(errors==0?"PASS":"FAIL "+errors));Application.Quit(errors==0?0:9);
    }
}
