using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    [System.Serializable] sealed class Crossing {
        public int mask,sky,falls,resets,hands;
        public float metres,elapsed,yaw,exertion;
        public bool pair,light,marked;
        public Vector3 point,mark;
        public Vector3[] samples;
        public bool showTrail,guide;
        public int descent;
        public FieldLog life;
    }
    // Store only places crossed on foot. Dots never predict unexplored terrain.
    public readonly System.Collections.Generic.List<Vector3> track=new();
    public bool showTrail;
    public int downhill;
    // Visiting the broad GPS region unlocks the journal. Keep the bearing on the
    // actual tent shelf until the climber can enter it or deliberately walks past.
    int nearbyGoal=-1;
    public int Destination=>summited?downhill:nearbyGoal>=1?nearbyGoal:NextStop;
    void UpdateTrack(){
        if(Airborne)return;
        if(track.Count==0||(p-track[track.Count-1]).sqrMagnitude>=12*12){
            if(track.Count>=4096)track.RemoveRange(0,256);
            track.Add(p);
        }
    }
    public float exertion;
    public bool mapOpen,summited,marked;
    public Vector3 mark;
    public int visited=1;
    public int NextStop{get{for(int i=1;i<=6;i++)if((visited&(1<<i))==0)return i;return 0;}}
    public bool glacierTrial;
    public static bool CampLaunch;
    public static string SurveyFile(bool qa)=>Path.Combine(Application.persistentDataPath,qa?"QA-Field12.json":CampLaunch?"K2-Camp1-Test12.json":"K2-Field12.json");
    public static string LastExpedition(bool qa){
        var current=SurveyFile(qa);
        if(qa||CampLaunch||File.Exists(current))return current;
        string kamm=Path.Combine(Application.persistentDataPath,"K2-Field11.json");
        if(File.Exists(kamm))return kamm;
        string bruch=Path.Combine(Application.persistentDataPath,"K2-Field10.json");
        if(File.Exists(bruch))return bruch;
        string firn=Path.Combine(Application.persistentDataPath,"K2-Field09.json");
        if(File.Exists(firn))return firn;
        string massif=Path.Combine(Application.persistentDataPath,"K2-Field08.json");
        if(File.Exists(massif))return massif;
        string prior=Path.Combine(Application.persistentDataPath,"K2-Field07.json");
        return File.Exists(prior)?prior:Path.Combine(Application.persistentDataPath,"K2-Field06.json");
    }
    // An older position can now be under a tower. Cast down from open sky
    // and only relocate the old save if a new wall really covers the point.
    Vector3 ImportFooting(Vector3 at){
        at.y=Max(at.y,world.Height(at.x,at.z));
        bool Covered(Vector3 v)=>Physics.Raycast(v+Vector3.up*260,Vector3.down,out var hit,259.55f,RidgeWorld.Collision)
                               &&(hit.collider.name.StartsWith("Séracs")||hit.collider.name.StartsWith("Gneis ")||hit.collider.name.StartsWith("Eisabbruch "));
        if(!Covered(at))return at;
        for(int i=1;i<=48;i++){
            int count=8+i*2;
            for(int k=0;k<count;k++){
                float phi=k*PI*2/count;
                var q=world.P(at.x+Cos(phi)*i,at.z+Sin(phi)*i);
                if(world.AtLip(q)||Covered(q)||world.Normal(q.x,q.z).y<.87f||
                    Physics.CheckCapsule(q+Vector3.up*.5f,q+Vector3.up*1.62f,.31f,RidgeWorld.CampMask))continue;
                Say("Stand neben der neuen Wand geladen",4);
                return q;
            }
        }
        Say("Stand in einer Wand   ·   Zurück zum Lager",5);
        return world.resting[logbook.checkpoint];
    }
    public void StartSurvey(bool resume){
        var data=new Crossing{point=world.sites[0],yaw=4,mask=1};
        if(CampLaunch&&!resume&&!test){
            data.point=world.resting[2];
            data.mask=7;
            data.yaw=-49;
            data.guide=true;
            data.life=new FieldLog{checkpoint=2,started=true,picks=true,minutes=565};
            Say("Lager I   /   Testtour     ·     T   Zelt     ·     M   Karte",7);
        }
        if(resume){
            try{
                var d=JsonUtility.FromJson<Crossing>(File.ReadAllText(LastExpedition(test)));
                if(d==null||!world.ContainsSurvey(d.point)||d.mask<1||d.mask>127||!(d.elapsed>=0&&d.elapsed<1000000)||
                    !(Abs(d.yaw)<1000000)||!(Abs(d.point.y-world.Height(d.point.x,d.point.z))<278))throw new InvalidDataException();
                data=d;saved=true;
            }catch(System.Exception){Say("Stand unlesbar   ·   Start im Basislager",4);}
        }
        logbook=data.life??new FieldLog();
        downhill=Clamp(data.descent,0,5);
        showTrail=data.showTrail;finder=data.guide;
        track.Clear();
        if(data.samples!=null&&data.samples.Length<=4096){
            foreach(var q in data.samples)if(world.ContainsSurvey(q)&&Abs(q.y)<6000)track.Add(q);
        }
        logbook.checkpoint=Clamp(logbook.checkpoint,0,5);logbook.gear=Clamp(logbook.gear,0,2);
        UpdateSky();exertion=Clamp01(data.exertion);
        visited=data.mask;summited=(visited&64)!=0;
        marked=data.marked&&world.ContainsSurvey(data.mark);mark=data.mark;
        activeSeconds=data.elapsed;odometer=data.metres;slips=data.falls;recoveries=data.resets;rockPlacements=data.hands;
        UpdateSky();lamp=data.light;
        p=data.point;world.NearMassif(p);
        if(saved&&!test&&!File.Exists(SurveyFile(false))&&!LastExpedition(false).EndsWith("Field11.json")&&!LastExpedition(false).EndsWith("Field10.json")&&!LastExpedition(false).EndsWith("Field08.json")&&!LastExpedition(false).EndsWith("Field09.json"))p=ImportFooting(p);
        p.y=world.Floor(p);
        facing=data.yaw;StandAt(p);safe=previousPoint=p;
        guest=world.P(p.x+2.4f,p.z+1.34f);guest.y=world.Floor(guest);nina.Reset(guest,180);
        UpdateTrack();
        if(data.pair)Connect();
        view.Set(facing,saved?-6:-13.5f);
        if(toastTime<=0)Say(saved?"Stand geladen    /    M   Karte":"T   Lager & Ausrüstung      M   Karte      F1   Hilfe",6);
    }
    public void MapMode(bool open){
        mapOpen=open;Pause(false);
        if(open){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
    }
    bool MapKeys(){
        if(finished||paused)return false;
        if(mapOpen&&ExpeditionKey(UnityEngine.InputSystem.Key.P))showTrail=!showTrail;
        if(ExpeditionKey(UnityEngine.InputSystem.Key.M)||mapOpen&&ExpeditionKey(UnityEngine.InputSystem.Key.Escape)){
            MapMode(!mapOpen);return true;
        }
        return mapOpen;
    }
    public bool SaveSurvey(){
        if(Down)return false;
        if(WorkingLine){Say("U   ·   Erst die Winde sichern");return false;}
        if(glacierTrial){Say("Gletschertest   ·   Ohne Speichern");return false;}
        if(!Standing||CrossingIce){Say("Zum Speichern brauchst du festen Stand");return false;}
        var data=new Crossing{samples=track.ToArray(),showTrail=showTrail,guide=finder,descent=downhill,life=logbook,mask=visited,exertion=exertion,sky=(int)sky,falls=slips,resets=recoveries,hands=rockPlacements,elapsed=activeSeconds,
            metres=odometer,pair=paired,light=lamp,yaw=view.yaw,point=p,mark=mark,marked=marked};
        try{
            string path=SurveyFile(test);
            File.WriteAllText(path+".tmp",JsonUtility.ToJson(data,true));
            if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
            else File.Move(path+".tmp",path);
            Say("Stand gespeichert   ·   "+RegionName(),2.89f);saved=true;return true;
        }catch(System.Exception ex){Debug.LogWarning(ex.Message);Say("Zwischenstand konnte nicht gespeichert werden");return false;}
    }
    // Gameplay model. Only prolonged effort at altitude reduces sprint pace.
    public float ThinAir=>world.real?RidgeWorld.Ease(670,3360,p.y):0;
    void Breathe(Control c,float dt){
        float thin=ThinAir;
        bool sprint=c.run&&Velocity.sqrMagnitude>5;
        bool working=onSlope&&!c.gHold&&c.move.sqrMagnitude>.04f;
        float effort=working?.005f:sprint?.014f:0;
        if(effort>0)exertion=Min(1,exertion+dt*effort*thin);
        else exertion=Max(0,exertion-dt*(Velocity.sqrMagnitude<.06f?.047f:.023f)*(1-.38f*thin));
        FieldTick(c,dt);
        if(world.AtLip(p)&&Standing&&!CrossingIce)tip="J   ·   Leiter auflegen      G   ·   Balancieren";
        if(CampNearby()>=0&&Vector3.Distance(p,world.mast)>=2.7f)tip="T   ·   Ins Zelt      M   ·   Karte      R   ·   Seilschaft";
    }
    bool pendingCamp;
    void SurveyProgress(Control c){
        if(Airborne)return;
        UpdateTrack();
        int id=world.ClosestSite(p,112);
        if(summited&&id>0&&id<=downhill&&Vector3.Distance(p,world.resting[id])<38){
            downhill=id-1;pendingCamp=true;
        }
        if(id==6&&(Vector3.Distance(p,world.sites[6])>5||p.y<world.sites[6].y-.48f))id=-1;
        if(nearbyGoal>0&&(id!=nearbyGoal||CampNearby()==nearbyGoal))nearbyGoal=-1;
        if(id>0&&(visited&(1<<id))==0){
            if(!summited&&id<6&&CampNearby()!=id)nearbyGoal=id;
            visited|=1<<id;pendingCamp=true;
            if(id==6){summited=true;Impact(p,23);nearbyGoal=-1;downhill=5;logbook.peakClock=logbook.ascentClock;}
            Say(RidgeWorld.Stops[id]+" erreicht",3);
        }
        if(pendingCamp&&Standing&&!CrossingIce){if(SaveSurvey())Say(RegionName()+"   ·   Stand gespeichert",3);pendingCamp=false;}
        if(summited&&(id==0||id==6)&&phase==Phase.Trail){
            tip=id==6?"Enter   Gipfelbericht öffnen   /   oder selbst absteigen":"Enter   Tour abschließen";
            if(c.y){finished=true;Velocity=Vector3.zero;Pause(false);}
        }
    }
    public string RegionName(){
        if(!world.real)return RidgeWorld.Region(p);
        int site=world.ClosestSite(p,115);
        if(site>=0)return RidgeWorld.Stops[site];
        var k=world.sites[6];
        if(p.z<k.z&&p.x>k.x&&p.x<k.x+3250&&p.y>920)return p.y>3100?"Gipfelflanke":"Abruzzengrat";
        return p.y<700?"Gletscher":"Karakoram";
    }
}
