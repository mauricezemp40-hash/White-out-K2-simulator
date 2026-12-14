using UnityEngine;
using static UnityEngine.Mathf;
using TourGame=RidgeGame;

public partial class Expedition {
    Texture2D halo;
    static Color slate=new(.023f,.057f,.096f,.83f);
    static Color gold=new(1,.713f,.33f);
    bool recoverPrompt;
    void GuideLine(float x,float y,string keys,string action){
        RectF(x,y+38,537,1,new Color(.78f,.85f,.92f,.15f));
        Text(x,y,151,38,keys,19,gold,true);
        Text(x+162,y,375,38,action,20,white);
    }
    void GuideColumn(float x,float y,string name,string[] lines){
        Text(x,y,515,35,name,26,white,true);
        for(int i=0;i<lines.Length;i+=2)GuideLine(x,y+46+i*22,lines[i],lines[i+1]);
    }
    void Guide(){
        if(ridge.page>0){SettingsPanel();return;}
        float y=(H-810)/2,x=(W-1270)/2;
        RectF(0,0,W,H,new Color(.011f,.031f,.057f,.87f));
        Text(x,y+51,640,36,"SUMMIT WHITEOUT    /    KARAKORAM",19,gold,true);
        Text(x-2,y+84,900,78,ridge.world.real?"K2   /   ABRUZZENGRAT":"DER ERSTE GRAT",66,white,true);
        if(Btn(x+909,y+98,300,52,"EINSTELLUNGEN"))ridge.page=1;
        Text(x,y+172,1210,36,ridge.HasSignal?"M   Spaltenkarte     /     J   Leiter     /     U   Winde bedienen oder sichern     /     G   Bremsen     /     Maustasten   Ziehen":ridge.world.real?"T   Zelt & Ausrüstung     /     O   Sauerstoff     /     H   Proviant     /     X   Brille wischen     /     J   Leiter auflegen oder einholen":"Freier Fels   /   F greifen, mit WASD klettern, G ausruhen, E abseilen. An den drei Routenstufen greifst du selbst.",23,pale);
        GuideColumn(x,y+237,"AM BERG",new[]{
            "W A S D   /   SHIFT","Gehen   /   Sprint      Leertaste springt","MAUS   /   RAD","Blick drehen   /   Abstand",
            "STRG LINKS   /   Q","Kletterblick   /   Schulter wechseln",ridge.world.real?"L   /   V   /   M":"L   /   V   /   B",ridge.world.real?"Lampe   /   Prognose   /   Karte":"Lampe   /   Wetter   /   Kompassziel",
            "R   /   ENTER   /   N",ridge.world.real?"Anseilen   /   annehmen   /   ablehnen":"Training anfragen   /   annehmen   /   ablehnen",
            "1   /   2   /   3","Warten   /   folgen   /   helfen",
            ridge.world.real?"I   /   B":"G   /   4",ridge.world.real?"Eisgeräte   /   Peilung umschalten":"Stabilisieren   /   Nina übt am Eisrand"});
        if(ridge.world.real)GuideColumn(x+660,y+237,"IM STEILGELÄNDE",new[]{
            "F","Greifen oder loslassen","W   /   S","Klettern oder absteigen",
            "A   /   D","Traversieren","G HALTEN",ridge.world.real?"Kraft sammeln   /   H für Tee":"Kraft sammeln",
            "LMB / RMB","Sofort greifen  /  W hält automatisch","E","Abseilen",
            "C / F2 / F6 / F8","Kamera  /  HUD  /  Gipfelblick  /  Foto"});
        else GuideColumn(x+660,y+237,"AN DER STUFE",new[]{
            "F","Kletterhaltung einnehmen oder verlassen","LINKSKLICK","Linke Hand setzen oder versetzen",
            "RECHTSKLICK","Rechte Hand setzen oder versetzen","W   /   S","Mit zwei Kontakten hoch oder ab",
            "A   /   D","Seitlich bewegen und neu greifen","LEERTASTE","Mit beiden Händen über die Lippe",
            "C   /   F2","Blick ausrichten   /   Anzeigen wechseln"});
        if(recoverPrompt){
            Text(x,y+621,1150,40,"Zur letzten sicheren Fläche zurück? Die Seilschaft wird dabei gelöst.",24,white);
            if(Btn(x,y+677,326,56,"ZURÜCKSETZEN",true)){recoverPrompt=false;ridge.Recover();}
            if(Btn(x+348,y+677,326,56,"ABBRECHEN"))recoverPrompt=false;
        }else{
            string saveText=ridge.world.real?"K2   /   "+ridge.RegionName():ridge.saved?"Stand im Hochlager gespeichert":"F im Hochlager speichert diese Runde";
            Text(x,y+618,1090,41,saveText+"     /     "+TourGame.ClockString(ridge.activeSeconds)+" min",20,pale);
            if(Btn(x,y+677,310,56,"WEITER",true))ridge.Pause(false);
            if(Btn(x+330,y+677,310,56,"ZUM LETZTEN STAND"))recoverPrompt=true;
            if(Btn(x+660,y+677,310,56,"HAUPTMENÜ"))ridge.Menu();
            if(Btn(x+990,y+677,219,56,"BEENDEN"))Application.Quit();
        }
    }
    void Results(){
        var r=ridge;
        float x=(W-1220)*.5f,y=(H-810)*.5f;
        RectF(0,0,x+984,H,new Color(.012f,.03f,.055f,.96f),fade);
        RectF(x,y+94,48,4,gold);
        Text(x+62,y+74,650,42,r.summited?"K2    /    KARAKORAM":"DER ERSTE GRAT    /    RUNDWEG",21,white,true);
        Text(x-2,y+126,900,97,r.summited&&r.RegionName()!="Basislager"?"GIPFEL ERREICHT":"ZURÜCK IM LAGER",79,white,true);
        Text(x,y+228,720,53,RoundToInt(r.odometer)+" m   /   "+(r.summited?r.rockPlacements:r.loaded)+" Handkontakte   /   "+r.rejected+" Fehlgriffe",25,pale);
        GuideLine(x,y+315,"HINAUF",r.summited?(r.RegionName()=="Basislager"?"K2 und zurück":"Basislager bis K2"):TourGame.RouteName(r.ascent));
        GuideLine(x,y+370,r.summited?"GRIFFWECHSEL":"HINUNTER",r.summited?r.rockPlacements.ToString():TourGame.RouteName(r.descent));
        GuideLine(x,y+425,r.summited?"GIPFELZEIT":"ZEIT",TourGame.ClockString(r.summited?r.logbook.peakClock:r.activeSeconds)+"   min / sek");
        GuideLine(x,y+480,"AUSRUTSCHER",r.slips.ToString());
        if(r.summited)GuideLine(x,y+535,"FUNKNETZ",r.logbook.StationCount+" / 5      ·      "+r.logbook.evacs+" Rettungen");
        else if(r.recoveries!=0)GuideLine(x,y+535,"RÜCKSETZUNGEN",r.recoveries.ToString());
        if(Btn(x,y+630,326,57,"HAUPTMENÜ",true))r.Menu();
        if(Btn(x+344,y+630,193,57,"BEENDEN"))Application.Quit();
    }
    void GripUI(){
        var r=ridge;
        if(halo==null){
            halo=new Texture2D(48,48,TextureFormat.RGBA32,false);
            for(int y=0;y<48;y++)for(int x=0;x<48;x++){
                float radius=new Vector2(x-23.5f,y-23.5f).magnitude;
                halo.SetPixel(x,y,new Color(1,1,1,Clamp01(2.63f-Abs(radius-19))));
            }
            halo.Apply();
        }
        for(int j=0;j<2;j++){
            var a=r.arms[j];
            var screen=cam.WorldToViewportPoint(a.preview.point);
            float x=screen.x*W,y=(1-screen.y)*H;
            var valid=a.preview.good;
            bool newHold=!a.Held||Vector3.Distance(a.contact,a.preview.point)>.09f;
            Color tint=valid?new Color(.87f,1,.98f,.89f):new Color(1,.48f,.23f);
            if(newHold&&!r.Busy&&screen.z>0){
                float rad=r.prefs.contrast?16:10;
                RectF(x-rad-2,y-rad-2,rad*2+4,rad*2+4,ink,halo);
                RectF(x-rad,y-rad,rad*2,rad*2,tint,halo);
                if(!valid){RectF(x-3.5f,y-1,7,2,ink);RectF(x-3,y-1.5f,6,2,tint);}
            }
            float bx=W/2+(j==0?-242:148),by=H-151;
            var c=a.Held?cyan:a.state==TourGame.Grip.Recoil?accent:white;
            float barX=j==0?bx+89:bx;
            RectF(barX-2,by-22,9,62,slate);
            float fill=58*a.reserve/100;
            RectF(barX,by+38-fill,5,fill,a.reserve<24?accent:c);
            RectF(barX-1,by+24,7,2,slate);
            float labelX=bx+(j==0?-4:11);
            RectF(labelX,by+4,87,36,slate);
            if(r.prefs.oneHand&&r.nextSide==j)RectF(labelX,by,87,3,gold);
            Text(labelX,by+4,87,36,(j==0?"L    ":"R    ")+(a.Held?"HÄLT":a.state==TourGame.Grip.Swing?"SETZT":!valid?"FEHLT":"FREI"),16,c,true,TextAnchor.MiddleCenter);
        }
    }
    partial void MoreHUD(){
        if(ridge.finished){Results();return;}
        if(ridge.paused){Guide();return;}
        recoverPrompt=false;
        if(ridge.clean)return;
        if(ridge.prefs.subtitles&&ridge.captionEnd>ridge.seconds){
            RectF(W-260,H-(ridge.world.real?258:111),223,32,slate);
            Text(W-251,H-(ridge.world.real?258:111),207,32,ridge.caption,17,white,false,TextAnchor.MiddleCenter);
        }
        if(ridge.phase==TourGame.Phase.Wall)GripUI();
        if(ridge.world.real)TrailPanel();
        if(!ridge.world.real&&ridge.exertion>.22f){
            RectF(32,174,186,33,slate);
            Text(44,174,155,33,"AUSDAUER    "+RoundToInt((1-ridge.exertion)*100)+" %",17,white,true);
            RectF(32,205,186*(1-ridge.exertion),3,ridge.exertion>.76f?accent:cyan);
        }
        if(ridge.compass!=0){
            var d=ridge.Beacon-ridge.p;
            string name=ridge.compass==1?"HOCHLAGER":ridge.compass==2?"K2   /   RELIEF":"BASISLAGER";
            float angle=DeltaAngle(ridge.view.yaw,Atan2(d.x,d.z)*Rad2Deg);
            float x=W*.5f-152;
            RectF(x,29,304,51,slate);
            Text(x+14,30,156,30,name,16,white,true);
            Text(x+135,30,155,30,d.magnitude>999?(d.magnitude*.001f).ToString("F2")+" km":RoundToInt(d.magnitude)+" m",16,white,true,TextAnchor.MiddleRight);
            RectF(x+13,67,278,1,pale);
            RectF(x+151,62,2,11,white);
            RectF(x+149+Clamp(angle/95,-1,1)*136,62,6,11,gold);
            if(ridge.world.real){
                if(Abs(ridge.sideWind)>.07f){
                    RectF(x+64,91,176,28,slate);
                    Text(x+64,91,176,28,ridge.sideWind>0?"SEITENWIND    ››":"‹‹    SEITENWIND",16,white,true,TextAnchor.MiddleCenter);
                }
            }
        }
        if(ridge.Free||ridge.Airborne)GripPanel();
        TeamHUD();
    }
    void GripPanel(){
            bool line=ridge.LineActive;
            string action=line?"ABSEILEN":ridge.phase==TourGame.Phase.Hang?"GEHALTEN":ridge.Airborne?
                ridge.Skidding?"RUTSCHEN":"IN DER LUFT":ridge.hardness>.66f?"STEILWAND":"FREIER FELS";
            string value=line?ridge.lineUsed.ToString("F1")+" / 40 m":ridge.Airborne?ridge.Velocity.magnitude.ToString("F1")+" m/s":RoundToInt(ridge.strength)+" %";
            float percent=line?1-ridge.lineUsed/40:ridge.Airborne?ridge.Velocity.magnitude/18:ridge.strength*.01f;
            Paper(32,111,233,39,slate);
            PrintK(45,112,140,36,action,16,white,true);
            PrintK(157,112,96,36,value,17,white,true,TextAnchor.MiddleRight);
            Paper(32,148,233*Clamp01(percent),3,percent<.25f?accent:gold);
            if(ridge.world.real&&ridge.phase==TourGame.Phase.Rock){
                bool rest=ridge.RestingGrip;
                bool hand=ridge.NeedsHand;
                var tint=rest?gold:glacial;
                string actionText=rest?"GESICHERT   /   RAST":hand?"KLICK   /   NACHGREIFEN":ridge.QuickGrip?"ZUG   /   SCHNELL":ridge.onSlope?"W   /   STEIGEN":"W   /   GREIFEN";
                Paper(32,156,233,32,slate);
                PrintK(45,156,218,30,actionText,16,tint,true);
                if(hand||rest)Paper(32,185,233*(rest?Clamp01(ridge.strength/39):ridge.GripProgress),3,tint);
            }
    }
    partial void TeamHUD();
}
