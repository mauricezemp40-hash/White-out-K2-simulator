using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    [Serializable] sealed class Tour {
        public int version=2,ascent,slips,contacts,errors,skyMode,recoveries;
        public float activeSeconds,odometer;
        public bool pair,headlight;
        public Vector3 stand;
    }
    public int ascent,descent,slips,recoveries;
    public float activeSeconds,odometer,topTime;
    public bool saved,paired,showGuide;
    public Vector3 safe,previousPoint;
    double lastFrame;
    bool seenFork,seenJunction;
    public static string RouteName(int lane)=>lane==0?"Offenes Gelände":lane<0?"Eisbruch":"Felsband";
    public static string ClockString(float s){
        int t=FloorToInt(s);
        return (t/60).ToString("00")+" · "+(t%60).ToString("00");
    }
    partial void InitializeSystems(bool resume){
        if(resume){
            try{
                var data=JsonUtility.FromJson<Tour>(File.ReadAllText(PathFor(test)));
                if(data==null||data.version!=2||!RidgeWorld.Camp(data.stand)||Abs(data.ascent)>1||
                    !(data.activeSeconds>=0&&data.activeSeconds<1000000))throw new InvalidDataException();
                p=world.P(data.stand.x,data.stand.z);
                if((world.Deflect(p,.26f)-p).magnitude>.025f)p=world.P(.2f,154);
                ascent=data.ascent;activeSeconds=topTime=data.activeSeconds;odometer=data.odometer;
                slips=data.slips;loaded=data.contacts;rejected=data.errors;lamp=data.headlight;
                saved=returning=true;paired=data.pair;facing=180;
                recoveries=data.recoveries;SetSky((Sky)Clamp(data.skyMode,0,2),true);
                hero.Reset(p,facing);view.Set(174,15);
                Say("Hochlager   /   Zurück ins Basislager",3);
            }catch(Exception e){
                Debug.LogWarning("Hochlager · "+e.Message);Say("Stand unlesbar   ·   Start im Basislager",4);
            }
        }
        lastFrame=Time.realtimeSinceStartupAsDouble;
        previousPoint=safe=p;
        InitializePartner();
        InitializeWeather();
    }
    partial void InitializePartner();
    partial void InitializeWeather();
    public void SaveTop(){
        try{
            var data=new Tour{ascent=ascent,activeSeconds=activeSeconds,odometer=odometer,slips=slips,errors=rejected,
                contacts=loaded,pair=paired,stand=p,headlight=lamp,skyMode=(int)sky,recoveries=recoveries};
            string file=PathFor(test);
            File.WriteAllText(file+".tmp",JsonUtility.ToJson(data,true));
            if(File.Exists(file))File.Replace(file+".tmp",file,file+".bak");else File.Move(file+".tmp",file);
            saved=true;
            Say("Stand gespeichert   ·   Über die andere Seite zurück",3.25f);
        }catch(Exception e){Debug.LogWarning(e.Message);Say("Stand konnte nicht gespeichert werden");}
    }
    partial void VisitCamp(Control cmd,ref bool used){
        if(RidgeWorld.Camp(p)){
            tip="F   ·   Im Hochlager speichern";
            if(cmd.f){SaveTop();used=true;Velocity=Vector3.zero;}
        }else if(!atWall){
            if(!returning&&p.z<10&&seconds<12)tip="WASD  Gehen     Shift  Sprint     Leertaste  Springen     F1  Hilfe";
            if(!returning&&p.z>136&&p.z<152)tip="Hochlager   ·   Hinter der Schneeschulter";
            if(returning&&p.z>130&&p.z<146)tip=ascent<0?"Zurück   ·   Felsband im Osten":"Zurück   ·   Eisbruch im Westen";
        }
    }
    partial void RegisterSlip(){slips++;}
    partial void AfterMotion(Control cmd,float dt){
        StepPartner(cmd,dt);
        odometer+=Vector3.Distance(p,previousPoint);previousPoint=p;
        if(test)activeSeconds+=dt;
        if(p.z>61&&p.z<71&&!returning&&!seenFork){
            seenFork=true;Say("Links ins Eis   /   Rechts auf das Felsband",4);
        }
        if(p.z>90&&p.z<115){
            if(!returning)ascent=RidgeWorld.SurfaceLane(p);
            else descent=RidgeWorld.SurfaceLane(p);
        }
        if(!returning&&RidgeWorld.Camp(p)){
            returning=true;topTime=activeSeconds;
            Say("Hochlager   ·   Mit F den Stand speichern",4.5f);
        }
        if(world.real){Breathe(cmd,dt);if(Down)return;SurveyProgress(cmd);}
        if(returning&&!seenJunction&&p.z<131){
            seenJunction=true;Say("Rückweg   ·   Folge der Spur ins Basislager",2.25f);
        }
        if(phase==Phase.Trail&&world.FloorNormal(p).y>.888f&&!RidgeWorld.Slide(p)&&!atWall&&landingBend<.12f){
            var check=world.Deflect(p,.34f,true);
            if(!CrossingIce&&Vector3.Distance(check,p)<.04f)safe=p;
        }
        if(returning&&phase==Phase.Trail&&RidgeWorld.Base(p)&&p.y<2.5f){
            finished=true;Pause(false);Velocity=Vector3.zero;
        }
    }
    partial void StepPartner(Control cmd,float dt);
    public void Recover(){
        Down=false;Fatal=false;dropAge=landingLock=impactKick=0;ResetReach();
        if(WorkingLine){aidState=AidState.Search;logbook.picks=wasClipped;lensWeight=0;unhookTime=0;}
        windCountdown=0;
        onSlope=false;HideLine();landingBend=0;load=0;
        p=previousPoint=safe;facing=returning?180:0;phase=Phase.Trail;climbing=false;
        foreach(var a in arms){a.Clear();a.reserve=100;}
        movingBoot=-1;buffer=-1;Velocity=Vector3.zero;
        hero.Reset(p,facing);view.Set(facing,13);view.close=false;
        ResetPair();
        recoveries++;Pause(false);Say("Zurück am letzten Stand");
        Present(.016f,true);
    }
    partial void ResetPair();
}
