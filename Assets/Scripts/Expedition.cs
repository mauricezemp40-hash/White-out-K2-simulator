using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static Route;

public partial class Expedition : MonoBehaviour {
    [Serializable] public class Record {
        public int version=1, ascent, descent, falls, anchorBits, checkpoint, weather;
        public bool crampons,ladder,returning,camp;
        public float elapsed,upTime,climbTime,restTime,top,weatherTime;
        public List<Vector3> flags=new();
    }
    Record rec=new();
    string save=>Path.Combine(Application.persistentDataPath,qa?"probe.json":"Etappe01.json");
    public enum ScreenMode { Start, Playing, Pause, Atlas, Help, Finish }
    ScreenMode mode,previous;
    Karakoram land; Alpinist player;
    Camera cam; Light sun;
    Vector3 pos,stand,drop,hook;
    readonly List<Vector3> obstacles=new();
    Transform bridge,placed;
    LineRenderer tether;
    int side=-1,lastWall=-1,weatherIndex,preferred=-1;
    bool insideWall,lamp,first,safeHang,qa,fast,muted,lowSnow;
    float yaw,pitch,heading,stamina=100,heat=100,fallTime,noticeTime,walked,mask,dusk,viewDistance=4.1f,still;
    float stageMax,frameTravel,stroke;
    bool rightHand;
    string notice="",hint="",reason="";
    bool down=>rec.returning;
    int travel=>down?-1:1;
    int index(int wall,int lane)=>wall*2+(lane>0&&wall>0&&steps[wall].lo<Join?1:0);
    bool Has(int wall,int lane)=>wall>=0&&(rec.anchorBits&(1<<index(wall,lane)))!=0;
    bool AtGap=>Abs(pos.x+24)<4.2f&&pos.z>Lip-6&&pos.z<FarLip+6;
    bool OnBridge=>Gap(pos.x,pos.z)&&rec.ladder&&Abs(pos.x+24)<.69f;
    Keyboard Keys=>qa?testKeys:Keyboard.current;
    bool Press(Key key)=>Keys!=null&&Keys[key].wasPressedThisFrame;
    bool Held(Key key)=>Keys!=null&&Keys[key].isPressed;
    static float Bearing(Vector3 v)=>Atan2(v.x,v.z)*Rad2Deg;
    float Height(Vector3 p)=>land.Y(p.x,p.z);
    float BridgeY(float z)=>Lerp(land.Y(-24,Lip),land.Y(-24,FarLip),InverseLerp(Lip,FarLip,z))+.118f;
    void Start(){
        qa=Array.IndexOf(Environment.GetCommandLineArgs(),"--whiteout-qa")>=0;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=90;
        if(qa){Application.runInBackground=true;Application.targetFrameRate=120;}
        stageMax=Alt(End);InitUI();InitEnvironment();
        Open(ScreenMode.Start);
        StartRidgeTests();
    }
    void Open(ScreenMode next){
        if(next==ScreenMode.Start&&land!=null&&!qa){
            UnityEngine.SceneManagement.SceneManager.LoadScene("Etappe01");
            return;
        }
        mode=next;
        bool lockIt=!qa&&mode==ScreenMode.Playing;
        Cursor.visible=!lockIt;Cursor.lockState=lockIt?CursorLockMode.Locked:CursorLockMode.None;
        if(!lockIt)hint="";
    }
    void Say(string message,float time=3){notice=message;noticeTime=time;}
    void Save(){
        try{
            string path=save;
            File.WriteAllText(path+".tmp",JsonUtility.ToJson(rec,true));
            if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
            else File.Move(path+".tmp",path);
        }catch(Exception ex){Debug.LogWarning(ex);Say("Speichern fehlgeschlagen");}
    }
    void Begin(bool resume){
        var data=new Record();
        if(resume){
            try{
                data=JsonUtility.FromJson<Record>(File.ReadAllText(save));
                if(data==null||data.version!=1||data.checkpoint<0||data.checkpoint>End)throw new InvalidDataException();
            }catch{Say("Spielstand nicht lesbar");return;}
        }
        rec=data;noticeTime=fallTime=0;safeHang=insideWall=lamp=first=false;heat=stamina=100;
        if(land==null)BuildWorld();
        if(placed)Destroy(placed.gameObject);
        placed=Kit.Node(null,"Material",Vector3.zero);
        bridge.gameObject.SetActive(rec.ladder);
        foreach(var flag in rec.flags)Kit.Flag(flag,true).SetParent(placed);
        for(int i=0;i<steps.Length;i++){
            if(Has(i,-1))Fix(i,-1);
            if(Dual(steps[i].lo)&&Has(i,1))Fix(i,1);
        }
        side=down?(rec.descent==0?-1:rec.descent):(rec.ascent==0?-1:rec.ascent);
        pos=stand=land.At(rec.checkpoint,side);yaw=heading=down?180:0;pitch=down?21:-9;
        preferred=side;stroke=0;rightHand=false;
        weatherIndex=rec.weather;mask=weatherIndex==2?1:0;dusk=weatherIndex==1?1:0;
        reason="";lastWall=-1;still=0;ResetTracks();Open(ScreenMode.Playing);
        if(resume)Say("Stand geladen  /  "+Sector(pos.z,side));
        else Say("Etappe 01   ·   Erreiche Lager 1 und kehre ins Basislager zurück.",6);
        if(!resume)Save();
        if(rec.checkpoint>0&&rec.checkpoint<End)yaw=heading=PathAngle(travel,side);
    }
    void BuildWorld(){
        land=new Karakoram();player=new Alpinist();
        foreach(int z in new[]{0,End}){
            float x=Center(z,-1);
            void Shelter(float dx,float dz,float angle){
                Kit.Tent(land.P(x+dx,z+dz),angle);
                obstacles.Add(new Vector3(x+dx,2.15f,z+dz));
                Vector3 box=Quaternion.Euler(0,angle,0)*new Vector3(1.4f,0,-1.98f);
                obstacles.Add(new Vector3(x+dx+box.x,.81f,z+dz+box.z));
            }
            Shelter(-4.4f,4,-29);Shelter(5.3f,-1,28);Shelter(-7.6f,-2,-12);
            Kit.Flag(land.P(x+2.2f,z+1));
        }
        foreach(float z in new[]{92,163,1204,1497}){
            float x=Center(z,-1)+(z==163?-1.78f:0);
            var p=land.P(x,z);
            if(z!=163)x+=1.68f;
            p=land.P(x,z);
            obstacles.Add(new Vector3(x,1,z));
            Kit.Ball(null,p,new(1.56f,1.68f,1.34f),new(.175f,.173f,.196f));
            foreach(int sign in new[]{-1,1})Kit.Ball(null,p+new Vector3(0,.48f,sign*.55f),new(.28f,.25f,.096f),new(.85f,.053f,.018f));
            if(z==92||z==1204)Kit.Flag(p+new Vector3(0,.59f,0));
        }
        bridge=Kit.Node(null,"Faltleiter",Vector3.zero);
        foreach(int sign in new[]{-1,1}){
            float x=-24+sign*.568f;
            Kit.Rod(bridge,new(x,BridgeY(Lip)-.04f,Lip-.28f),new(x,BridgeY(FarLip)-.04f,FarLip+.28f),.087f,Kit.steel);
            foreach(int z in new[]{Lip,FarLip}){
                Kit.Box(null,land.P(x,z,.065f),new(.33f,.135f,.46f),Kit.brass);
                Kit.Rod(null,land.P(x+sign*.24f,z),land.P(x+sign*.24f,z,.45f),.08f,Kit.black);
            }
        }
        for(float z=Lip;z<FarLip+.1f;z+=.32f)
            Kit.Box(bridge,new(-24,BridgeY(z)-.035f,z),new(1.11f,.07f,.112f),Kit.steel);
        tether=Kit.Cord(null,new[]{pos,pos},.024f,Kit.orange);tether.enabled=false;
        InitTracks();
    }
    void Fix(int i,int lane){
        var a=steps[i];float x=Center(a.lo,lane)+1.17f;
        Vector3[] rope=new Vector3[a.hi-a.lo+3];
        for(int j=0;j<rope.Length;j++)rope[j]=land.P(x,a.lo+j-1,.23f);
        foreach(var p in new[]{rope[0],rope[rope.Length-1]}){
            Kit.Rod(placed,p-Vector3.up*.33f,p+Vector3.up*.1f,.065f,Kit.steel);
            Kit.Ball(placed,p,new(.14f,.14f,.14f),Kit.brass);
        }
        Kit.Cord(placed,rope,.037f,new(.95f,.215f,.042f));
    }
    void InstallRope(){
        int w=Wall(pos.z,3.5f);
        if(w<0||insideWall||Abs(pos.x-Center(pos.z,side))>3.6f){Say("Fixseil am Fuß oder Ausstieg einer Stufe setzen.");return;}
        if(Has(w,side)){Say("Das Fixseil liegt schon.");return;}
        rec.anchorBits|=1<<index(w,side);
        Fix(w,side);Sound(2);Save();Say("Fixseil gesetzt   ·   Sturzfang aktiv");
    }
    void Ladder(){
        if(rec.ladder){Say("Die Leiter bleibt für den Rückweg liegen.");return;}
        if(!AtGap||Gap(pos.x,pos.z)||Abs(pos.x+24)>1.65f){Say("Stell dich mittig zwischen die gelben Auflagen.");return;}
        rec.ladder=true;bridge.gameObject.SetActive(true);Sound(2);Save();Say("Leiter verankert   ·   Beide Ufer verbunden");
    }
    void Turn(){
        if(pos.z<15||down||insideWall||OnBridge||fallTime>0||safeHang)return;
        rec.returning=true;rec.upTime=rec.elapsed;yaw+=180;pitch=24;
        rec.checkpoint=(int)stand.z;
        if(Dual(rec.checkpoint))rec.descent=side;
        Say("Geplante Umkehr   ·   Zurück zum Basislager");Save();
    }
    void Update(){
        if(ridge!=null){ridge.Frame();return;}
        noticeTime-=Time.unscaledDeltaTime;
        if(qa){Probe();return;}
        Controls();
    }
    void Controls(){
        if(confirm){if(Press(Key.Escape))confirm=false;return;}
        if(Press(Key.Escape)){
            if(mode==ScreenMode.Playing)Open(ScreenMode.Pause);
            else if(mode==ScreenMode.Pause)Open(ScreenMode.Playing);
            else if(mode==ScreenMode.Help||mode==ScreenMode.Atlas)Open(previous);
            else if(mode==ScreenMode.Finish)Open(ScreenMode.Start);
            return;
        }
        if(mode==ScreenMode.Atlas){if(Press(Key.LeftArrow))Page(-1);if(Press(Key.RightArrow))Page(1);}
        if(mode==ScreenMode.Start&&Press(Key.F5)&&!qa){StartCampTest();return;}
        if(mode==ScreenMode.Start&&Press(Key.F11)&&!qa){TryRadio();return;}
        if(mode==ScreenMode.Start&&Press(Key.F10)&&!qa){TryRescue();return;}
        if(mode==ScreenMode.Start&&Press(Key.F9)&&!qa){TryGlacier();return;}
        if(mode==ScreenMode.Start&&Press(Key.Enter)){if(qa)Begin(File.Exists(save));else StartRidge(false,false,true);return;}
        if(mode==ScreenMode.Help&&Press(Key.F1)){Open(previous);return;}
        if(mode!=ScreenMode.Playing)return;
        if(Press(Key.F1)){previous=ScreenMode.Playing;Open(ScreenMode.Help);return;}
        float dt=Min(Time.deltaTime,.075f);
        if(!qa&&Mouse.current!=null){
            var d=Mouse.current.delta.ReadValue();
            yaw+=d.x*.105f;pitch=Clamp(pitch-d.y*.09f,-55,72);
            viewDistance=Clamp(viewDistance-Mouse.current.scroll.ReadValue().y*.007f,2.1f,7.5f);
        }
        if(Press(Key.C))first=!first;
        if(Press(Key.L))lamp=!lamp;
        if(Press(Key.V))SetWeather((weatherIndex+1)%3);
        if(Press(Key.T))Turn();
        if(!safeHang&&fallTime<=0){
            if(Press(Key.F)&&!insideWall){rec.crampons=!rec.crampons;Sound(2);Say(rec.crampons?"Steigeisen angelegt":"Steigeisen verstaut");}
            if(Press(Key.R))InstallRope();
            if(Press(Key.G))Ladder();
            if(Press(Key.M)&&!insideWall&&rec.flags.Count<64){
                var p=pos+Quaternion.Euler(0,yaw,0)*Vector3.right*.76f;
                p.y=Height(p);rec.flags.Add(p);Kit.Flag(p,true).SetParent(placed);Say("Eigene Markierung gesetzt");Save();
            }
            if(Press(Key.H)&&(pos.z<12||pos.z>End-12)){heat=stamina=100;SetWeather(0);Save();Say("Versorgt   ·   Wetterfenster abgewartet");}
        }
        Vector3 input=Quaternion.Euler(0,yaw,0)*new Vector3((Held(Key.D)?1:0)-(Held(Key.A)?1:0),0,(Held(Key.W)?1:0)-(Held(Key.S)?1:0));
        bool assist=Held(Key.Space)&&input.sqrMagnitude>.1f;
        if(assist){
            int dir=Held(Key.S)?-travel:travel;
            input=Guide(dir,Held(Key.A),Held(Key.D),dt);
        }
        if(!qa&&Mouse.current!=null&&Wall(pos.z,2)>=0){
            if((rightHand?Mouse.current.rightButton:Mouse.current.leftButton).wasPressedThisFrame&&stroke<.13f){
                stroke=.44f;rightHand=!rightHand;Sound(1);
            }
        }
        stroke=Max(0,stroke-dt);
        frameTravel=0;
        Motor(input.normalized,Held(Key.E)||stroke>0,Held(Key.LeftShift),dt);
        Present(dt);
    }
    float PathAngle(int dir,int lane)=>Bearing(new Vector3(Center(pos.z+dir*4,lane)-pos.x,0,dir*4));
    Vector3 Guide(int dir,bool left,bool right,float dt){
        if((pos.z>70&&pos.z<109)||(pos.z>1180&&pos.z<1240)){
            if(left)preferred=-dir;else if(right)preferred=dir;
        }else if(pos.z>109&&pos.z<1180)preferred=side;
        float dz=dir*.62f;
        float angle=PathAngle(dir,preferred);
        yaw=MoveTowardsAngle(yaw,angle,dt*98);
        float target=AtGap?26:Wall(pos.z,4)>=0?(dir>0?-35:54):dir>0?-8:24;
        pitch=MoveTowards(pitch,target,dt*48);
        return new Vector3(Center(pos.z+dz,preferred)-pos.x,0,dz).normalized;
    }
    void OnApplicationFocus(bool focused){
        if(ridge!=null){if(!focused)ridge.LoseFocus();return;}
        if(!qa&&!focused&&mode==ScreenMode.Playing)Open(ScreenMode.Pause);
    }
    void Fall(bool caught,string text){
        rec.falls++;drop=pos;fallTime=.82f;safeHang=caught;
        hook=caught?land.P(Center(pos.z,side)+1.17f,pos.z,.23f):pos;
        reason=text;Say(text,2.4f);Sound(2);
    }
    void Recover(){
        pos=stand;safeHang=false;insideWall=false;fallTime=0;stamina=100;heat=100;
        Say("Zurück am letzten sicheren Stand");lastWall=-1;
    }
    void Motor(Vector3 move,bool grip,bool sprint,float dt){
        rec.elapsed+=dt;rec.weatherTime+=dt;
        if(rec.weatherTime>290)SetWeather((weatherIndex+1)%3);
        mask=MoveTowards(mask,weatherIndex==2?1:0,dt*.25f);
        dusk=MoveTowards(dusk,weatherIndex==1?1:0,dt*.2f);
        if(fallTime>0){
            fallTime=Max(0,fallTime-dt);float t=.82f-fallTime;
            pos=drop-Vector3.up*(t*t*(safeHang?3:13))-Vector3.forward*(t*(safeHang?.88f:1.3f));
            if(fallTime<=0&&!safeHang)Recover();return;
        }
        if(safeHang){if(grip)Recover();return;}
        bool going=move.sqrMagnitude>.05f;
        int wall=Wall(pos.z,.01f);
        side=Lane(pos.x,pos.z);
        insideWall=wall>=0&&pos.z>steps[wall].lo+.001f&&pos.z<steps[wall].hi-.001f;
        int near=Wall(pos.z,3);
        bool fixedLine=Has(near,side)&&Abs(pos.x-Center(pos.z,side))<3.65f;
        bool ice=Ice(pos.z,side);
        hint="";
        if(AtGap&&!rec.ladder)hint="G   Leiter an den gelben Auflagen setzen";
        else if(OnBridge)hint="W + Leertaste   Auf der Leiter balancieren";
        else if(near>=0){
            if(ice&&!rec.crampons)hint="F   Steigeisen anlegen";
            else if(!fixedLine&&!insideWall)hint="R   Fixseil setzen      /      E + Bewegung   Klettern";
            else hint=(fixedLine?"Gesichert    ·    ":"")+"E + Bewegung    /    Schneller mit "+(rightHand?"rechter":"linker")+" Maustaste";
        }
        else if(pos.z>80&&pos.z<119)hint="Links   Spaltenleiter und Eis     /     Rechts   Felsrippe";
        else if(down&&pos.z>1175&&pos.z<1240)hint="Links   Felsrippe     /     Rechts   Spaltenleiter und Eis";
        else if(pos.z<12)hint="WASD   Gehen     Maus   Umsehen     F1   Ausrüstung";
        else if(pos.z>End-12)hint="H   Aufwärmen und Wetter abwarten    ·    Rückweg zum Basislager";
        else if(pos.z>13&&pos.z<34&&!down)hint="An der ersten Eisstufe   ·   F für Steigeisen, R für ein Fixseil";
        else if(pos.z>43&&pos.z<78&&!down)hint="W + Leertaste   Spur halten und Kamera ausrichten";
        if(!going||(!sprint&&!insideWall))stamina=Min(100,stamina+dt*(going?4.2f:insideWall?5:12));
        float chill=mask*(side>0?.34f:.58f);
        heat=Clamp(heat+dt*(.28f*(1-mask)-chill+(going?.065f:0)),0,100);
        if(!going){rec.restTime+=dt;still+=dt;return;}
        still=0;
        if(insideWall&&!grip) {hint="E halten und bewegen   ·   Weiterklettern";return;}
        float speed=sprint&&stamina>6?3.15f:1.62f;
        if(fast&&!insideWall)speed*=2.5f;
        speed*=Lerp(1,.55f,Drift(pos.z))*(1-mask*.16f)*(heat<20?.74f:1);
        if(OnBridge)speed=.98f;
        if(near>=0&&grip)speed=(down&&fixedLine?1.38f:ice?.61f:.54f)*(stroke>0?1.72f:1);
        float grade=(Height(pos+move*.12f)-Height(pos))/.12f;
        if(AtGap)grade=0;
        speed/=Sqrt(1+grade*grade);
        Vector3 next=pos+move*(dt*speed);
        int w=Wall(next.z);
        if(w>=0){
            if(!grip||ice&&!rec.crampons)return;
            if(Abs(next.x-Center(next.z,side))>3.15f){hint="Zur Mitte der Kletterstelle wechseln";return;}
            if(!insideWall&&wall!=w){stand=pos;lastWall=w;}
            stamina-=dt*(fixedLine?1.02f:2.98f)*(1+mask*.62f);
            if(stamina<=0){Fall(fixedLine,"Halt verloren   ·   Kraft erschöpft");return;}
            rec.climbTime+=dt;
        } else if(sprint&&stamina>6)stamina-=dt*6.3f;
        else if(sprint)stamina=Max(0,stamina-dt);
        int ns=Lane(next.x,next.z);
        float dev=Abs(next.x-Center(next.z,ns));
        if(dev>Width(next.z,ns)+.55f&&dev>=Abs(pos.x-Center(pos.z,side))){
            hint="Steilkante   ·   Auf das flachere Band zurück";return;
        }
        if(next.z< -5||next.z>End+6)return;
        foreach(var obstacle in obstacles){
            float dx=next.x-obstacle.x,dz=next.z-obstacle.z;
            float len=Sqrt(dx*dx+dz*dz);
            if(len<obstacle.y&&len>.001f){
                next.x=obstacle.x+dx*obstacle.y/len;
                next.z=obstacle.z+dz*obstacle.y/len;
            }
        }
        if(Gap(next.x,next.z)){
            if(!rec.ladder||Abs(next.x+24)>.69f){
                if(!OnBridge&&!sprint){hint="Spaltenkante   ·   G zwischen den gelben Auflagen";return;}
                Fall(false,"In die Spalte gerutscht");return;
            }
            next.y=BridgeY(next.z);
        } else next.y=Height(next);
        float length=Vector3.Distance(next,pos);
        frameTravel+=length;walked+=length;
        pos=next;
        if(w<0&&!OnBridge&&Abs(pos.z-stand.z)>16&&!AtGap&&near<0)stand=pos;
        if(w<0&&lastWall>=0&&Wall(pos.z,.3f)<0){
            stand=pos;lastWall=-1;
        }
        float target=w>=0?0:Bearing(move);
        heading=MoveTowardsAngle(heading,target,dt*350);
        rec.top=Max(rec.top,pos.y);
        if(pos.z>128&&pos.z<Join-38){if(!down)rec.ascent=ns;else rec.descent=ns;}
        if(!down&&pos.z>=End-3){
            rec.camp=true;rec.returning=true;rec.upTime=rec.elapsed;rec.checkpoint=End;
            heat=stamina=100;stand=pos;Save();yaw=PathAngle(-1,side);pitch=20;Sound(3);
            Say("Lager 1 erreicht und gespeichert   ·   Zurück ins Basislager",8);
        }
        if(down&&pos.z<=4){
            Sound(3);Open(ScreenMode.Finish);
            if(File.Exists(save))File.Copy(save,save+".last",true);
            if(File.Exists(save))File.Delete(save);
            return;
        }
        if(!insideWall&&!AtGap&&near<0){
            foreach(int cp in new[]{72,218,505,774,1026,1240,1410}){
                if(Abs(pos.z-cp)<.28f&&rec.checkpoint!=cp&&((travel>0&&cp>rec.checkpoint)||(travel<0&&cp<rec.checkpoint))){
                    rec.checkpoint=cp;Save();Say("Zwischenstand gesichert   ·   "+Sector(pos.z,side),2);
                }
            }
        }
    }
}
