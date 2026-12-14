using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class RidgeGame {
    public int previewSky;
    bool restoreLamp;
    public string VisibleWeather=>front>.7f?"Sturm":front>.22f?"Schneefall":"Klar";
    public string PreviewName=>previewSky switch{
        1=>"MITTAG",2=>"SCHNEEFALL",3=>"STURM",4=>"ABENDLICHT",5=>"NACHT",_=>"WETTER WECHSELN"};
    public void CycleSky(){
        if(!glacierTrial)return;
        if(previewSky==0)restoreLamp=lamp;
        previewSky=(previewSky+1)%6;
        lamp=previewSky==5||restoreLamp;visor=0;UpdateSky();
        Say(previewSky==0?"Wetter   /   Automatisch":"Wetterprobe   /   "+PreviewName,1.4f);
    }
    public float windCountdown,blast,windGuard;
    float nextBlow,verticalTime,flakeBank;
    public int bracedBlows,badBlows;
    public bool WindHeld=>windGuard>.27f;
    public string BlastSide=>Vector3.Dot(Downwind,cam.transform.right)>0?"LINKS":"RECHTS";
    // Telegraph a burst as it crests a face. Missed protection costs grip and
    // ices the edge of the goggles. A burst never detaches a climber by itself.
    void RidgeFront(Control c,float dt){
        blast=MoveTowards(blast,0,dt*.56f);
        if(!onSlope||!climbing||p.y<1080||world.FloorNormal(p).y>.85f){
            windCountdown=windGuard=0;return;
        }
        verticalTime+=dt;
        if(windCountdown<=0&&verticalTime>16.5f&&seconds>nextBlow&&
           (front>.36f||Abs(sideWind)>.64f||verticalTime>57)){
            windCountdown=3.45f;
            stageSound.Play(hero.Hood+Downwind*(-3),15,.73f,quiet||test&&!audition);
            caption="[Wind am Grat]";captionEnd=seconds+1.72f;
        }
        if(windCountdown<=0)return;
        windCountdown=Max(0,windCountdown-dt);
        windGuard=c.gHold?windGuard+dt:0;
        if(!reduceWind){
            flakeBank+=dt*(8+(3.45f-windCountdown)*4);
            while(flakeBank>=1){
                flakeBank--;
                var at=hero.Hood-Downwind*4.71f+cam.transform.up*Range(-1.9f,3.21f)-cam.transform.forward*Range(-1.27f,1.17f);
                Stream(at,Downwind*Range(6.7f,10.8f)+Vector3.up*.6f,Range(1.1f,3.4f),1.07f,.105f);
            }
        }
        if(windCountdown>0)return;
        blast=1;nextBlow=seconds+92;verticalTime=0;
        if(WindHeld){
            bracedBlows++;Say("Böe abgefangen",1.65f);impactKick=Max(.16f,impactKick);
        }else{
            badBlows++;strength=Min(strength,Max(2,strength-12));
            visor=Clamp01(visor+.29f);
            impactKick=Max(.43f,impactKick);Say("Böe   ·   Griffkraft verloren   /   X Brille wischen",2.48f);
        }
        windGuard=0;
    }
}

public partial class Expedition {
    void CrosswindHUD(RidgeGame r){
        if(r.windCountdown<=0)return;
        var hue=r.WindHeld?glacial:lampGold;
        float x=W*.5f-192,y=108;
        Paper(x,y,384,67,bunker);
        PrintK(x+15,y+3,264,30,"STURMBÖE    /    VON "+r.BlastSide,19,hue,true);
        PrintK(x+286,y+3,81,30,r.windCountdown.ToString("F1")+" s",19,chalk,true,TextAnchor.MiddleRight);
        PrintK(x+15,y+32,350,28,r.WindHeld?"G weiter halten":"G halten und am Hang abstützen",18,chalk);
        Paper(x,y+64,384*r.windCountdown/3.45f,3,hue);
    }
}
