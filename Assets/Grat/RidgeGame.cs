using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

public partial class Expedition {
    RidgeGame ridge;
    void StartRidge(bool resume,bool test=false,bool geo=false){
        noticeTime=0;
        ridge=new RidgeGame(this,cam,sun,wind,fx,sounds,resume,test,geo);
    }
    static bool campLaunchUsed;
    void StartCampTest(){
        RidgeGame.CampLaunch=true;
        StartRidge(false,false,true);
        Debug.Log($"CAMP1_READY site={ridge.CampNearby()} standing={ridge.Standing} position={ridge.p} next={ridge.Destination}");
    }
    void StartRidgeTests(){
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--camp1")>=0&&!campLaunchUsed){
            campLaunchUsed=true;
            StartCampTest();
            return;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--summit-ridge")>=0){
            Application.runInBackground=true;StartCoroutine(SummitProbe());return;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--grat-free")>=0){
            Application.runInBackground=true;StartCoroutine(FreeTests());return;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--grat-delta")>=0){
            Application.runInBackground=true;
            StartCoroutine(VariableTimestep());return;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--grat-film")>=0){
            Application.runInBackground=true;
            StartCoroutine(GratFilm());return;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--grat-profile")>=0){
            Application.runInBackground=true;
            StartCoroutine(GratProfile());return;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--grat-test")>=0){
            Application.runInBackground=true;
            StartCoroutine(GratProbe());
        }
    }
    void RidgeOverlay(){
        if(ridge==null)return;
        if(ridge.Down){FallScreen(ridge);return;}
        if(ridge.Indoors){CampPanel();return;}
        if(ridge.mapOpen){SurveyMap();return;}
        var r=ridge;
        Readout(r);
        MoreHUD();
    }
    void Readout(RidgeGame r){
        float x=32,y=29;
        var shade=new Color(.028f,.058f,.092f,.69f);
        if(!r.paused&&!r.finished&&!r.clean){
            IceAlert(r);
            CrosswindHUD(r);
            if(r.world.real){if(r.radioTrial||r.RelayNearby||r.radio==RidgeGame.Relay.Tune)SignalHUD(r);else RescueHUD(r);}
            Paper(x,y,117,36,shade);
            Paper(x,y,3,36,new Color(.95f,.72f,.36f));
            PrintK(x+15,y,100,36,((r.world.real?4900:5000)+RoundToInt(r.p.y)).ToString("N0")+" m",21,white,true);
            if(r.regionTime>0){
                Paper(x,y+40,238,30,new Color(.028f,.058f,.092f,.49f));
                PrintK(x+14,y+40,224,30,r.region.ToUpperInvariant(),16,white,true);
            }
            string msg=r.toastTime>0?r.toast:r.prefs.hideHints&&r.phase==RidgeGame.Phase.Trail&&r.drill==RidgeGame.Drill.Idle?"":r.tip;
            if(!string.IsNullOrEmpty(msg)){
                float width=Min(W-(r.world.real?574:80),Max(260,msg.Length*10.2f+52));
                Paper((W-width)*.5f,H-84,width,42,shade);
                PrintK((W-width)*.5f,H-84,width,42,msg,20,white,false,TextAnchor.MiddleCenter);
            }
        }
    }
    partial void MoreHUD();
}

sealed partial class RidgeGame {
    public readonly Expedition host;
    public readonly Camera cam;
    public readonly Light sun;
    public readonly RidgeCamera view;
    public readonly RidgeWorld world;
    public readonly RidgeBody hero;
    public readonly bool test;
    readonly AudioSource wind,fx;
    readonly AudioClip[] oldClips;
    public Vector3 p;
    public float facing,toastTime,regionTime,seconds,boom;
    public bool lamp,paused,finished,clean,returning;
    public int compass;
    public static readonly Vector3 SummitPoint=Quaternion.Euler(0,-37,0)*new Vector3(858.66f,1416.1f,2132.6f);
    public Vector3 Beacon=>compass==1?new Vector3(0,34,154):compass==2?SummitPoint:Vector3.zero;
    public string tip="",toast="",region="";
    public static string PathFor(bool qa)=>Path.Combine(Application.persistentDataPath,qa?"Grat-probe-v2.json":"Grat-v2.json");
    public RidgeGame(Expedition owner,Camera camera,Light sunlight,AudioSource air,AudioSource sound,AudioClip[] clips,bool resume,bool qa,bool geo){
        host=owner;test=qa;cam=camera;sun=sunlight;wind=air;fx=sound;oldClips=clips;
        var stamp=Time.realtimeSinceStartupAsDouble;
        world=new RidgeWorld(geo);
        hero=new RidgeBody(world,false);
        view=new RidgeCamera(cam,world);
        prefs=RidgePreferences.Load(test);ApplyOptions(true);
        sun.transform.rotation=Quaternion.LookRotation(new Vector3(.87f,-.64f,.39f));
        sun.intensity=1.42f;sun.color=new Color(1,.898f,.775f);
        sun.shadowStrength=.94f;sun.shadowBias=.026f;sun.shadowNormalBias=.31f;
        RenderSettings.skybox=new Material(Resources.Load<Shader>("HighSky"));RenderSettings.fog=false;
        Atmosphere();
        Shader.SetGlobalVector("_WinterSun",-sun.transform.forward);
        Shader.SetGlobalVector("_GuestAt",Vector3.down*1000);
        Shader.SetGlobalVector("_Fault0",new Vector4(-25.52f,13.13f,.17f,.295f));
        Shader.SetGlobalVector("_Fault1",new Vector4(-25.59f,14.67f,1.15f,.76f));
        Shader.SetGlobalVector("_Fault2",new Vector4(-30.67f,24.76f,.97f,1.08f));
        p=geo?world.sites[0]:world.P(0,0);hero.Reset(p,0);view.Set(0,-7.5f);
        InitializeSystems(resume&&!geo);
        if(geo){StartSurvey(resume);InstallAerial();}
        region=RegionName();regionTime=2.7f;
        Pause(false);Present(.018f,true);
        Debug.Log("GRAT_READY "+(Time.realtimeSinceStartupAsDouble-stamp).ToString("F3")+"s");
    }
    partial void InitializeSystems(bool resume);
    public void Pause(bool on){
        if(on)buffer=-1;
        lastFrame=Time.realtimeSinceStartupAsDouble;
        paused=on;bool unlock=paused||finished||test;
        Cursor.lockState=unlock?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=unlock;
    }
    public void Menu(){
        CampLaunch=false;
        AudioListener.volume=1;
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Etappe01");
    }
    public void LoseFocus(){if(!test&&!finished&&!mapOpen&&!Indoors)Pause(true);}
    public void Say(string text,float duration=2.1f){toast=text;toastTime=duration;}
    public void Frame(){
        if(test)return;
        if(Down){
            if(paused){if(Application.isFocused)Pause(false);else return;}
            lastFrame=Time.realtimeSinceStartupAsDouble;
            Tick(new Control{y=ExpeditionKey(Key.Enter)},Clamp(Time.deltaTime,.001f,.05f));
            return;
        }
        if(world.real&&(FieldKeys()||MapKeys()))return;
        if(finished){if(ExpeditionKey(Key.Escape)||ExpeditionKey(Key.Enter))Menu();return;}
        if(paused&&rebind>=0){CaptureKey(Keyboard.current);return;}
        if(paused&&page>0){if(ExpeditionKey(Key.Escape)||ExpeditionKey(Key.F1))OptionsBack();return;}
        if(ExpeditionKey(Key.Escape)||ExpeditionKey(Key.F1)){Pause(!paused);return;}
        if(paused)return;
        if(ExpeditionKey(Key.F2))clean=!clean;
        if(world.real&&!climbing&&!Airborne&&ExpeditionKey(Key.F6))view.SummitView(p);
        if(glacierTrial&&!radioTrial&&!WorkingLine&&ExpeditionKey(Key.F7))CycleSky();
        if(world.real&&ExpeditionKey(Key.F8))TakePicture();
        var now=Time.realtimeSinceStartupAsDouble;
        activeSeconds+=(float)(now-lastFrame);lastFrame=now;
        Control command=Control.Get();
        prefs.Apply(ref command,Keyboard.current,Free?rockHand:nextSide);
        command.look*=climbing?prefs.atWall:prefs.onFoot;
        if(prefs.invert)command.look.y=-command.look.y;
        Tick(command,Clamp(Time.deltaTime,.001f,.05f));
    }
    static bool ExpeditionKey(Key k)=>Keyboard.current!=null&&Keyboard.current[k].wasPressedThisFrame;
    public struct Control {
        public Vector2 move,look;
        public float wheel;
        public bool deploy,bottle,wipe,meal,axes,aid;
        public bool close,switchSide,light,run,f,r,g,gHold,lmb,rmb,jump,one,two,three,four,y,n,help,recenter,weather,abseil,navigate;
        public static Control Get(Keyboard board=null,Mouse pointer=null){
            var keys=board??Keyboard.current;var mouse=pointer??Mouse.current;
            bool Held(Key k)=>keys!=null&&keys[k].isPressed;
            bool Tap(Key k)=>keys!=null&&keys[k].wasPressedThisFrame;
            return new Control{
                move=new Vector2((Held(Key.D)?1:0)-(Held(Key.A)?1:0),(Held(Key.W)?1:0)-(Held(Key.S)?1:0)),
                look=mouse==null?Vector2.zero:mouse.delta.ReadValue(),wheel=mouse==null?0:mouse.scroll.ReadValue().y,
                aid=Tap(Key.U),axes=Tap(Key.I),meal=Tap(Key.H),deploy=Tap(Key.J),bottle=Tap(Key.O),wipe=Tap(Key.X),
                run=Held(Key.LeftShift)||Held(Key.RightShift),abseil=Tap(Key.E),close=Tap(Key.LeftCtrl),switchSide=Tap(Key.Q),light=Tap(Key.L),weather=Tap(Key.V),
                f=Tap(Key.F),r=Tap(Key.R),g=Tap(Key.G),gHold=Held(Key.G),jump=Tap(Key.Space),navigate=Tap(Key.B),
                one=Tap(Key.Digit1),two=Tap(Key.Digit2),three=Tap(Key.Digit3),four=Tap(Key.Digit4),
                y=Tap(Key.Y)||Tap(Key.Z)||Tap(Key.Enter),n=Tap(Key.N),help=Tap(Key.F1),
                recenter=mouse!=null&&mouse.middleButton.wasPressedThisFrame||Tap(Key.C),
                lmb=mouse!=null&&mouse.leftButton.wasPressedThisFrame,rmb=mouse!=null&&mouse.rightButton.wasPressedThisFrame
            };
        }
    }
    public bool climbing;
    public float frameYaw,load;
    public void Tick(Control input,float dt){
        if(finished||paused||mapOpen||Indoors)return;
        if(Down){DownTick(input,dt);return;}
        world.NearMassif(p);
        Crosswind(dt);
        landingLock=Max(0,landingLock-dt);
        tip="";seconds+=dt;toastTime-=dt;regionTime-=dt;
        if(world.real&&RadioControl(ref input,dt)){Present(dt,false);return;}
        if(world.real&&RescueInput(ref input,dt)){Present(dt,false);return;}
        if(input.switchSide)view.shoulder*=-1;
        if(input.navigate&&world.real){finder=!finder;Say(finder?"Peilung aktiv   /   Luftlinie":"Peilung aus");}
        if(input.navigate&&!world.real)compass=(compass+1)%4;
        if(input.close)view.close=!view.close;
        if(input.light)lamp=!lamp;
        if(input.weather&&glacierTrial&&previewSky!=0)Say("Wetterprobe   ·   F7 zum Wechseln");
        else if(input.weather&&world.real)Say("Wetter in einer Stunde   /   "+Forecast(logbook.minutes+60));
        else if(input.weather)SetSky((Sky)(((int)sky+1)%3));
        view.zoom=Clamp(view.zoom-input.wheel*.0065f,world.real?-2.03f:-3.1f,world.real?5.47f:1.67f);
        if(view.panorama&&(climbing||input.move.sqrMagnitude>.02f||input.jump||input.f||input.close))view.panorama=false;
        view.Rotate(input.look*(climbing?.062f:.105f),dt);
        if(world.real&&seconds<9&&view.anchorTime<=0&&!climbing&&input.move.y>.1f&&view.pitch<5)view.pitch=MoveTowards(view.pitch,5,dt*9);
        if(input.recenter)view.Set(climbing&&!Free?0:facing,climbing?(goingDown?12:-4):11);
        if(world.real){
            if((input.axes||input.one&&!paired)&&!climbing){
                logbook.picks=!logbook.picks;Impact(p,4);
                Say(logbook.picks?"Eisgeräte   /   Maustaste an der Wand zum Ansetzen":"Eisgeräte verstaut",1.9f);
            }
            hero.chop=MoveTowards(hero.chop,0,dt*2.26f);
            if(logbook.picks&&!climbing&&(input.lmb||input.rmb)){
                hero.pickSide=input.lmb?0:1;hero.chop=1;input.f=true;
                if(Airborne)input.gHold=true;
            }
        }
        if(world.real&&input.deploy)PlaceLadder();
        bool used=false;Simulate(input,dt,ref used);
        if(!used)Walk(input,dt);
        if(Down){Present(dt,false);return;}
        AfterMotion(input,dt);
        if(Down){Present(dt,false);return;}
        if(world.real){IceRush(input,dt);RescueTrail(dt);RidgeFront(input,dt);}
        if(AtTeaStove)tip=TeaPrompt;
        var loc=RegionName();if(loc!=region){region=loc;regionTime=2.1f;}
        Present(dt,false);
    }
    partial void Simulate(Control cmd,float dt,ref bool used);
    partial void AfterMotion(Control input,float dt);
    partial void LimitRope(ref Vector3 goal,float dt);
    public Vector3 Velocity;
    void Walk(Control c,float dt){
        Vector3 wish=Quaternion.Euler(0,view.yaw,0)*new Vector3(c.move.x,0,c.move.y);
        float speed=world.real?(c.run?5.45f:2.7f)*SpeedFactor:c.run?4.6f:2.1f;
        if(p.x>18&&p.x<47&&p.z>81&&p.z<116)speed*=.83f;
        bool high=world.real;
        bool slick=world.Icy(p)&&!RidgeWorld.Slide(p);
        bool brace=c.gHold&&(high||slick);
        var slopeN=world.FloorNormal(p);
        if(high){
            if(c.run)speed*=1-.29f*SmoothStep(0,1,exertion);
            float uphill=Clamp(-Vector3.Dot(wish.normalized,slopeN),-.57f,.74f);
            speed*=1-.42f*Max(0,uphill)+.15f*Max(0,-uphill);
            if(Abs(sideWind)>.36f)tip="Seitenwind   ·   G halten für festen Tritt";
        }
        if(CrossingIce){
            speed=brace?1.1f:Min(2.05f,speed);
            if(brace){
                var forward=Flat(ladder.forward);
                wish=Vector3.Project(wish,forward)+Vector3.Project(wish,ladder.right)*.18f;
                if(wish.magnitude<.23f)wish=Vector3.zero;
                else wish=forward*Sign(Vector3.Dot(wish,forward));
            }
        }
        if(brace)speed=Min(speed,1.38f);
        float traction=slick&&!brace?.43f:1;
        if(CrossingIce)traction=1;
        speed*=1-.76f*Clamp01(landingLock/.48f);
        var intent=wish.normalized*speed+Vector3.right*sideWind*(brace?.06f:.84f);
        Velocity=Vector3.MoveTowards(Velocity,intent,dt*traction*(wish.sqrMagnitude<.01f?22:14));
        if(c.jump&&landingLock<=0){Launch(Velocity+Vector3.up*3.54f);return;}
        if(!atWall&&Velocity.sqrMagnitude<.00001f&&!RidgeWorld.Slide(p)){
            var n0=world.FloorNormal(p);
            if(n0.y>.01f&&n0.y<.58f){
                if(high&&!world.AtLip(p)&&n0.y>.15f&&Abs(world.Floor(p)-p.y)<.11f){EnterSlope(n0);return;}
                Launch(Vector3.ProjectOnPlane(Vector3.down*1.26f,n0));return;
            }
        }
        if(Velocity.sqrMagnitude<.00001f)return;
        var next=p+Velocity*dt;
        if(world.real?!world.ContainsSurvey(next):!RidgeWorld.InMap(next)){tip="Außenrand des Massivs";Velocity=Vector3.zero;return;}
        next=world.Deflect(next,.24f,true);
        var n=world.FloorNormal(p);
        var flat=new Vector3(n.x,0,n.z).normalized;
        float dy=world.Floor(next)-p.y;
        bool rail=RailStep(next,ref dy);
        bool end=CrossingIce&&!rail&&world.LipDepth(next)<.05f&&Abs(dy)<.47f;
        float slope=rail||end?0:dy/Max(.001f,Vector3.Distance(next,p));
        bool supported=high&&!rail&&!end&&!CrossingIce&&!world.AtLip(p)&&!world.AtLip(next);
        bool pressing=supported&&c.move.y>.28f&&Vector3.Dot(wish,Velocity)>.01f;
        if(supported&&Abs(slope)>1.03f&&Abs(dy)<=.205f){
            var normal=world.FloorNormal(next+Vector3.up*dy);
            if(normal.y>.708f&&slopeN.y>.57f)slope=0;
            else if(pressing&&dy>0&&normal.y>.31f&&Vector3.Dot(-normal,wish)>.36f){
                EnterSlope(normal);return;
            }
        }
        if(pressing&&(slope>1.04f||slope< -1.24f)&&CatchUphill(wish.normalized))return;
        if(slope< -1.24f&&!atWall&&!RidgeWorld.Slide(next)){
            Launch(Velocity);return;
        }
        if(slope>1.04f||slope< -1.13f){
            next=p+Vector3.ProjectOnPlane(next-p,flat);
            dy=world.Floor(next)-p.y;
            if(Abs(dy)>.045f)return;
        }
        next.y=p.y+dy;
        if(!rail&&!end&&Abs(dy)>(world.real?.27f:.16f))return;
        var step=next-p;
        // Stepping off a raised ladder, a diagonal sweep down can hit the
        // last rung under our boots. Sweep along it, then test the landing.
        var sweep=end&&dy<0?new Vector3(step.x,0,step.z):step;
        if(end&&Physics.CheckCapsule(next+Vector3.up*.54f,next+Vector3.up*1.57f,.247f,RidgeWorld.CampMask))return;
        if(sweep.sqrMagnitude>1e-8f&&Physics.CapsuleCast(p+Vector3.up*.54f,p+Vector3.up*1.57f,.247f,
            sweep.normalized,out var obstruction,sweep.magnitude+.012f,RidgeWorld.CampMask)){
            if(pressing&&obstruction.collider.gameObject.layer==RidgeWorld.Layer&&
                Vector3.Dot(-obstruction.normal,wish.normalized)>.38f&&CatchUphill(wish.normalized))return;
            var slide=Vector3.ProjectOnPlane(step,new Vector3(obstruction.normal.x,0,obstruction.normal.z).normalized);
            if(slide.sqrMagnitude<.000001f)return;
            next=p+slide;next.y=world.Floor(next);
            if(Abs(next.y-p.y)>.059f)return;
        }
        LimitRope(ref next,dt);
        p=next;
        facing=Atan2(Velocity.x,Velocity.z)*Rad2Deg;
    }
    public void Present(float dt,bool snap){
        if(world.real)world.GroundView(p,snap);
        if(world.real){
            hero.Suit(logbook.gear);hero.equipped=logbook.picks;
            hero.bridge=CrossingIce?ladder:null;hero.bridgeLength=span;
            hero.fatigue=Clamp01(exertion+.17f*ThinAir);
            hero.cold=Clamp01(front*.77f+visor*.21f+night*.18f);
            hero.windLean=Vector3.Dot(Downwind,hero.root.right)*hero.cold*(.66f+.34f*gust);
        }
        if(Down&&abyss)hero.Air(p,fallYaw,Vector3.down*12,seconds,true);
        else if(Down)hero.Collapse(p,LerpAngle(fallStartYaw,fallYaw,RidgeWorld.Ease(0,.52f,dropAge)),fallNormal,dropAge,violentFall);
        else if(Airborne)hero.Air(p,facing,Velocity,seconds,phase==Phase.Hang);
        else if(Free)PoseRock(dt);
        else if(!climbing)hero.Walk(p,facing,view.yaw,Max(WorkingLine?(Loaded?.95f:.48f):braceWeight,Max(load,landingBend)),dt,p.x>20&&p.x<47&&p.z>89&&p.z<104);
        else PoseWall(dt);
        if(!Down&&!climbing&&!Airborne&&braceWeight>0)hero.Duck(braceWeight);
        cam.fieldOfView-=rush;
        view.Look(p,climbing,climbing?goingDown:returning,dt,snap);
        if(Down)FallCamera();
        Response(dt,snap);
        ShowLine();
        OtherClimbers(dt,snap);
        if(world.real)CampPeople(dt,snap);
        float proximity=Vector3.Distance(cam.transform.position,p+Vector3.up*1.35f);
        hero.HidePack(proximity<1.04f);
        hero.Fade(RidgeWorld.Ease(.91f,.37f,proximity),snap?1:dt);
        Shader.SetGlobalVector("_PlayerAt",p);
        if(world.real){
            Vector4 Contact(int id){
                var boot=hero.Shoe(id)+hero.root.forward*.057f-Vector3.up*.104f;
                return new Vector4(boot.x,boot.y,boot.z,Airborne||climbing?0:1);
            }
            Shader.SetGlobalVector("_BootL",Contact(0));Shader.SetGlobalVector("_BootR",Contact(1));
        }
        LightView(dt);
        Shader.SetGlobalFloat("_Lamp",lamp?1:0);
        FinishView(dt);
        if(world.real){
            RescueView(dt,snap);FlashRelay(dt);PowderView();
            ReceiverView();
        }
    }
    partial void PoseWall(float dt);
    partial void FinishView(float dt);
}
