using UnityEngine;
using static UnityEngine.Mathf;
using UnityEngine.InputSystem;

sealed partial class RidgeGame {
    [System.Serializable] public sealed class FieldLog {
        public int teaStops;
        public float minutes=430,health=100,heat=96,air=100,reserve=100;
        public int gear=1,meals=3,checkpoint,radio,evacs;
        public bool oxygen,contract,started,picks,rescued,relay;
        public float ascentClock,peakClock;
        public int StationCount{get{int count=0;for(int i=1;i<6;i++)if((radio&(1<<i))!=0)count++;return count;}}
    }
    public bool finder;
    float settled;
    public bool AnchoredRest=>phase==Phase.Rock&&settled>=1.5f;
    public float WindFrom=>Repeat(276+54*Sin(logbook.minutes*.063f)+11*Cos(seconds*.174f),360);
    public static string BearingLabel(float deg){
        int n=RoundToInt(Repeat(deg,360)/45)%8;
        return n switch{0=>"N",1=>"NO",2=>"O",3=>"SO",4=>"S",5=>"SW",6=>"W",_=>"NW"};
    }
    public FieldLog logbook=new();
    public float visor,wipeClock,front,night,hour;
    public int shelter=-1;
    public bool Indoors=>shelter>=0;
    public bool MaskOn=>logbook.oxygen&&logbook.reserve>0;
    public float SpeedFactor=>!world.real?1:(logbook.gear==0?1.115f:logbook.gear==1?1:.94f)*Lerp(.72f,1,Clamp01(logbook.air/40))*(TeaActive?1.2f:1);
    public float Capacity=>logbook.gear==0?64:logbook.gear==1?100:137;
    public int MealLimit=>logbook.gear==0?2:logbook.gear==1?3:4;
    public float Outside=>-8-p.y*.0058f-11*night-14*front;
    public int WindSpeed=>RoundToInt(11+ThinAir*32+front*56+Abs(sideWind)*11+Sin(seconds*.72f)*3);
    public static string TimeCode(float minutes){
        int mins=FloorToInt(Repeat(minutes,1440));return (mins/60).ToString("00")+":"+(mins%60).ToString("00");
    }
    public static float WeatherAt(float minutes){
        float u=Repeat(minutes-430,391);
        return Max(RidgeWorld.Ease(43,65,u)*RidgeWorld.Ease(103,80,u)*.85f,
            RidgeWorld.Ease(215,253,u)*RidgeWorld.Ease(308,268,u));
    }
    public static string Forecast(float m)=>WeatherAt(m)>.7f?"Sturm":WeatherAt(m)>.22f?"Schneefall":"Klar";
    public int CampNearby(){
        if(!Standing||CrossingIce)return -1;
        int id=world.ClosestSite(p,95);
        if(id<0||id>=6)return -1;
        return Vector3.Distance(p,world.resting[id])<(id==0?19:10)?id:-1;
    }
    public void UpdateSky(){
        hour=Repeat(logbook.minutes,1440)/60;
        float day=Sin((hour-6)*PI/12);
        night=RidgeWorld.Ease(.04f,-.19f,day);
        front=WeatherAt(logbook.minutes);
        if(radioTrial)front=RadioSky;
        if(rescueTrial){
            float squall=RidgeWorld.Ease(16,36,rescueSeconds)*RidgeWorld.Ease(63,48,rescueSeconds);
            front=Max(front,.68f*squall);
        }
        if(glacierTrial&&previewSky!=0){
            front=previewSky==2?.57f:previewSky==3?.96f:0;
            hour=previewSky==4?17.33f:previewSky==5?22.32f:previewSky==1?11.79f:8.94f;
            night=previewSky==5?1:0;
            day=Sin((hour-6)*PI/12);
        }
        duskAmount=1-RidgeWorld.Ease(.0f,.49f,day);
        stormAmount=front;
    }
    public void FieldTick(Control c,float dt){
        var b=logbook;
        if(!b.started&&Vector3.Distance(p,world.sites[0])>24){b.started=true;Say("Zeitmessung gestartet   /   B für Peilung",2.4f);}
        if(b.started&&!summited)b.ascentClock+=dt;
        b.minutes+=dt*.124f;
        UpdateSky();
        if(Vector3.Distance(p,world.mast)<2.7f&&Standing){
            if(c.f){b.contract=true;Impact(p,4);Say("Funkauftrag   ·   In fünf Lagern Wetterdaten senden",3);}
            tip=b.contract?"Messstation    /    "+b.StationCount+" von 5 Meldungen":"F    /    Auftrag am Wetterinstrument annehmen";
        }
        if(c.bottle){
            b.oxygen=!b.oxygen&&b.reserve>0;
            Impact(p,4);
            Say(b.oxygen?"Ventil offen   ·   Zusatzsauerstoff aktiv":b.reserve>0?"Ventil geschlossen":"Flasche leer",1.7f);
        }
        if(c.wipe){wipeClock=.53f;visor=0;Impact(hero.Hood,10);}
        wipeClock=Max(0,wipeClock-dt);
        visor=Clamp01(visor+dt*(front*.046f-.006f));
        bool resting=phase==Phase.Rock&&c.gHold&&c.move.sqrMagnitude<.01f&&strength>40;
        settled=resting?Min(2,settled+dt):0;
        if(c.meal){
            if(!Standing&&!AnchoredRest)Say(phase==Phase.Rock?"Stehen bleiben, G halten, dann H":"Zum Essen brauchst du festen Stand");
            else if(b.meals<1)Say("Proviant aufgebraucht");
            else if(b.health>=99&&b.heat>=95&&exertion<.1f)Say("Noch keine Stärkung nötig");
            else {b.meals--;b.health=Min(100,b.health+22);b.heat=Min(100,b.heat+29);exertion*=.2f;Say("Heißer Tee und Proviant   ·   "+b.meals+" übrig");Impact(p,10);}
        }
        float effort=climbing&&!c.gHold&&c.move.sqrMagnitude>.1f?.93f:Clamp01(Velocity.magnitude/4.5f);
        float thin=ThinAir;
        float cold=.012f+thin*.038f+front*.28f+night*.068f-effort*.039f;
        if(b.gear==0)cold+=.026f+thin*.031f;
        if(b.gear==2)cold-=.046f+.046f*front;
        if(CampNearby()>=0)cold=-.52f;
        b.heat=Clamp(b.heat-cold*dt,0,100);
        if(MaskOn){
            b.reserve=Max(0,b.reserve-dt*(.045f+.065f*effort+.015f*thin));
            if(b.reserve==0){b.oxygen=false;Say("Flasche leer   ·   Tempo reduzieren",4);}
        }
        float cost=thin*(.089f+.19f*effort)-.121f-(MaskOn?.47f:0);
        b.air=Clamp(b.air-cost*dt,0,100);
        b.health=Max(0,b.health-dt*(Max(0,15-b.heat)*.073f+Max(0,12-b.air)*.10f));
        if(b.health<=0){CollapseAtRest();return;}
        if(b.air<23&&!MaskOn&&b.reserve>0)tip="O   ·   Sauerstoff zuschalten";
        else if(b.heat<43&&climbing)tip=AnchoredRest?"G halten   ·   H für heißen Tee":"Kälte   ·   In Ruhe G halten und dann H drücken";
        else if(b.heat<20&&Standing)tip="H   ·   Proviant nutzen oder ein Lager aufsuchen";
        else if(visor>.53f)tip="X   ·   Brille abwischen";
    }
    public void Evacuate(){
        var b=logbook;b.evacs++;b.minutes+=120;
        safe=world.resting[b.checkpoint];world.NearMassif(safe);
        Recover();guest=world.P(safe.x+1.4f,safe.z);nina.Reset(guest,180);
        Supply();UpdateSky();SaveSurvey();Say("Rettung   /   "+RidgeWorld.Stops[b.checkpoint]+"   ·   Zwei Stunden verloren",5);
    }
    public void Supply(){
        var b=logbook;
        b.reserve=Capacity;b.meals=MealLimit;b.oxygen=false;b.health=b.heat=b.air=strength=100;visor=exertion=0;
    }
    public bool FieldKeys(){
        if(paused||finished||mapOpen)return false;
        if(Indoors){
            if(ExpeditionKey(Key.Escape)||ExpeditionKey(Key.T)||ExpeditionKey(Key.Enter))CampMode(false);
            return true;
        }
        if(radioTrial||radio==Relay.Tune)return false;
        if(ExpeditionKey(Key.K)&&AtTeaStove){ShareTea();return true;}
        if(ExpeditionKey(Key.T)){
            if(CampNearby()>=0)CampMode(true);else Say("T   ·   Nur in der Nähe der Zelte");
            return true;
        }
        return false;
    }
    public string campNote="";
    public void CampMode(bool enter){
        if(enter){
            int id=CampNearby();if(id<0)return;
            shelter=id;nearbyGoal=-1;logbook.checkpoint=id;Velocity=Vector3.zero;
            campNote="Geschützt vor Wind und Kälte";Impact(p,10);
            Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            Interior(true);
        }else{
            if(!Indoors)return;
            Interior(false);shelter=-1;Pause(false);
            UpdateSky();Present(.02f,true);SaveSurvey();
        }
    }
    public void Rest(int minutes){
        if(!Indoors)return;
        logbook.minutes+=minutes;Supply();UpdateSky();
        campNote=glacierTrial?"Erholt   /   Gletschertest ohne Speichern":SaveSurvey()?"Erholt   /   Vorräte ergänzt   /   Gespeichert":"Erholt   /   Speichern fehlgeschlagen";
    }
    public void Transmit(){
        if(!Indoors)return;
        if(shelter==0){logbook.contract=true;campNote="Auftrag aktiv   /   Messwerte aus fünf Lagern senden";}
        else if(logbook.contract){
            logbook.radio|=1<<shelter;
            campNote=logbook.StationCount==5?"Messnetz vollständig   /   Fünf Stationen online":"Funkbericht gesendet   /   "+logbook.StationCount+" von 5";
        }
        Impact(p,19);SaveSurvey();
    }
}
