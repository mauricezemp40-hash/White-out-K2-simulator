using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Expedition {
    void TryRescue(){
        StartRidge(false,false,true);
        ridge.BeginSearch(true);
    }
}

sealed partial class RidgeGame {
    // Scripted game encounter on the first survey fracture. The climber and
    // haul are animated in world space. This is not a real rigging simulation.
    public enum AidState { Dormant, Search, Haul, Securing, Safe }
    public AidState aidState;
    public bool WorkingLine=>aidState==AidState.Haul||aidState==AidState.Securing;
    public bool rescueTrial;
    public bool HasSignal=>aidState!=AidState.Dormant&&aidState!=AidState.Safe;
    public Vector3 standPost,slotCentre;
    public float rescueSeconds,metresRaised,strain,winchClock,pullKick,helpFlash;
    public const float LineDepth=7.2f;
    public int nextGlove,misses,heldGusts,successfulPulls;
    public float Remaining=>Max(0,LineDepth-metresRaised);
    public float ToPost=>Distance(p,standPost);
    public float Sweep=>Repeat(winchClock,4.9f);
    public bool Loaded=>Sweep>=3.36f&&Sweep<4.46f;
    public bool Coming=>Sweep>=2.61f&&Sweep<3.36f;
    public bool CanWinch=>Standing&&!CrossingIce&&ToPost<3.45f&&p.z>standPost.z-1.07f;
    public bool OneHand=>prefs.oneHand;
    public bool NearCall=>aidState==AidState.Dormant&&!glacierTrial&&!logbook.rescued&&
        world.real&&p.z>world.sites[0].z+41&&sqrDistToRadio<165*165;
    float sqrDistToRadio=>(p-world.fractures[0].Middle).sqrMagnitude;
    bool loadHeld,loadSlipped,announcedCall,wasClipped;
    float nextRadio,pullAt,unhookTime,aidTipUntil;
    public string aidTip;
    void Note(string note,float duration=1.4f){aidTip=note;aidTipUntil=seconds+duration;}
    public string QuickNote=>seconds<aidTipUntil?aidTip:null;
    void RadioPing(float volume){
        var delta=standPost-p;
        stageSound.Play(hero.Hood+ClampMagnitude(delta,6),24,volume,quiet||test&&!audition);
        caption="[Notsignal im Eisbruch]";captionEnd=seconds+1.48f;
    }
    public void BeginSearch(bool trial){
        if(HasSignal||logbook.rescued)return;
        var f=world.fractures[0];
        int column=f.cols/2+10;
        slotCentre=f.Lip(column,1);
        for(int i=2;i<RidgeWorld.Break.Rows;i++){
            var q=f.Lip(column,i);
            if(q.y<slotCentre.y)slotCentre=q;
        }
        standPost=world.P(slotCentre.x,slotCentre.z+4.98f);
        standPost.y=world.Floor(standPost);
        aidState=AidState.Search;rescueTrial=trial;
        if(trial){
            glacierTrial=true;
            var start=world.P(world.sites[0].x+27,world.sites[0].z+54);
            start.y=world.Floor(start);
            logbook.minutes=469;logbook.started=true;UpdateSky();
            facing=BearingOf(standPost-start)-24;view.Set(facing,6.7f);
            StandAt(start);safe=previousPoint=start;track.Clear();showTrail=true;
            regionTime=0;Pause(false);
        }
        BuildWinch();
        RadioPing(.87f);nextRadio=seconds+6;
        Say("Notruf   /   Nordrand der Spalte   ·   M öffnet die Karte",4.12f);
        if(trial)Present(.02f,true);
    }
    void RescueTrail(float dt){
        if(NearCall&&!announcedCall){
            announcedCall=true;standPost=world.fractures[0].Middle;
            RadioPing(.63f);Say("Notruf im Eisbruch   ·   U zum Annehmen",5);
        }
        if(aidState!=AidState.Search)return;
        if(!rescueTrial&&ToPost>320){
            aidState=AidState.Dormant;
            if(station){
                Object.Destroy(station.gameObject);Object.Destroy(tow.gameObject);
                Object.Destroy(climberInSlot.root.gameObject);station=null;
            }
            metresRaised=strain=helpFlash=rescueSeconds=0;
            successfulPulls=nextGlove=misses=heldGusts=0;
            Say("Außer Funkreichweite   ·   Einsatz unterbrochen",2.65f);return;
        }
        rescueSeconds+=dt;
        if(seconds>=nextRadio&&ToPost<134){
            RadioPing(ToPost>40?.44f:.68f);
            nextRadio=seconds+Lerp(1.92f,6.48f,Clamp01(ToPost/73f));
        }
        if(CanWinch)tip="U   ·   Winde übernehmen";
    }
    bool RescueInput(ref Control c,float dt){
        if(aidState==AidState.Safe){
            if(rescueTrial&&c.y&&!test){Menu();return true;}
            return false;
        }
        if(c.aid&&!WorkingLine){
            if(NearCall){BeginSearch(false);return false;}
            if(aidState!=AidState.Search)return false;
            if(!CanWinch||IceWarning>0){
                Say(IceWarning>0?"Erst den Eisabbruch abwarten":"An die Winde auf der Nordseite gehen");return false;
            }
            if(paired&&rope.stress>.34f){Say("Erst das Seil entlasten");return false;}
            aidState=AidState.Haul;Velocity=zero;wasClipped=logbook.picks;logbook.picks=false;
            view.panorama=false;facing=BearingOf(standPost+back*1.8f-p);toastTime=0;
            loadHeld=loadSlipped=false;winchClock=0;pullAt=seconds;strain=.04f;
            Impact(p,4);Note("Abwechselnd mit links und rechts ziehen",1.53f);
            c.aid=false;
        }
        if(!WorkingLine)return false;
        rescueSeconds+=dt;
        if(logbook.started&&!summited)logbook.ascentClock+=dt;
        logbook.minutes+=dt*.124f;UpdateSky();
        if(c.aid&&aidState==AidState.Haul){
            aidState=AidState.Search;logbook.picks=wasClipped;
            Say("Winde arretiert   ·   U zum Weiterziehen");return false;
        }
        tip="";toastTime=0;Velocity=zero;
        pullKick=MoveTowards(pullKick,0,dt*2.77f);
        helpFlash=MoveTowards(helpFlash,0,dt*1.4f);
        if(aidState==AidState.Securing){
            unhookTime+=dt;
            if(unhookTime>=2.14f){
                aidState=AidState.Safe;logbook.rescued=true;logbook.picks=wasClipped;
                logbook.heat=Min(100,logbook.heat+8);logbook.meals=Min(4,logbook.meals+1);
                stageSound.Play(p,23,.94f,quiet||test&&!audition);
                if(!rescueTrial)Say("Gerettet   ·   Proviant erhalten",4);
                helpFlash=1;
            }
            return true;
        }
        bool hadLoad=Loaded;winchClock+=dt;
        if(!hadLoad&&Loaded){loadHeld=true;loadSlipped=false;Impact(standPost,13);}
        if(hadLoad&&!Loaded&&loadHeld){heldGusts++;Note("Böe gehalten",.83f);Impact(p,4);}
        if(Loaded){
            if(!c.gHold){
                strain+=dt*1.58f;loadHeld=false;
                if(!loadSlipped&&Sweep>3.68f){LoseGrip();loadSlipped=true;}
            }else strain=MoveTowards(strain,.13f,dt*1.12f);
        }else strain=MoveTowards(strain,0,dt*(c.gHold?.89f:.197f));
        strain=Clamp01(strain);
        bool tug=c.lmb||c.rmb;
        if(tug&&!c.gHold&&!Loaded&&seconds>=pullAt){
            bool hand=OneHand?c.lmb:(nextGlove==0?c.lmb:c.rmb)&&!(c.lmb&&c.rmb);
            if(!hand){Note(nextGlove==0||OneHand?"Linke Maustaste":"Rechte Maustaste",.71f);strain=Min(1,strain+.07f);}
            else if(strain>.74f){LoseGrip();}
            else{
                metresRaised=Min(LineDepth,metresRaised+.61f);
                successfulPulls++;nextGlove=1-nextGlove;pullKick=1;
                pullAt=seconds+.255f;strain=Min(1,strain+.213f);
                stageSound.Play(hero.Harness,21,.76f,quiet||test&&!audition);
                if(Remaining<=0){aidState=AidState.Securing;unhookTime=0;}
            }
        }
        return true;
    }
    void LoseGrip(){
        misses++;impactKick=.36f;
        metresRaised=Max(0,metresRaised-.73f);strain=.35f;
        pullAt=seconds+.46f;helpFlash=1;
        Note("Seil rutscht   ·   G halten",1.23f);
        stageSound.Play(standPost,13,.97f,quiet||test&&!audition);
    }
}
