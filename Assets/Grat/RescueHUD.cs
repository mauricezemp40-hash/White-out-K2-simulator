using UnityEngine;
using static UnityEngine.Mathf;
public partial class Expedition {
    void RescueHUD(RidgeGame r){
        if(r.NearCall){
            if(r.IceWarning>0)return;
            Paper(W-302,29,270,38,bunker);
            PrintK(W-289,29,246,38,"NOTRUF    /    U   ·   Annehmen",18,lampGold,true);
            return;
        }
        if(r.aidState==RidgeGame.AidState.Safe){
            if(r.rescueTrial||r.helpFlash>0){
                float a=W*.5f-217;
                Paper(a,112,434,r.rescueTrial?106:69,bunker);
                Paper(a,112,434,3,glacial);
                PrintK(a,119,434,33,"BERGSTEIGER GERETTET",24,glacial,true,TextAnchor.MiddleCenter);
                PrintK(a,149,434,30,RidgeGame.ClockString(r.rescueSeconds)+"    /    "+r.successfulPulls+" Züge    /    "+r.misses+" Ausrutscher",18,chalk,true,TextAnchor.MiddleCenter);
                if(r.rescueTrial)PrintK(a,181,434,27,"ENTER   Hauptmenü      ·      oder weitergehen",17,chalk,false,TextAnchor.MiddleCenter);
            }
            return;
        }
        if(!r.HasSignal)return;
        if(!r.WorkingLine){
            float u=W-334;
            Paper(u,29,302,94,bunker);
            Paper(u,29,3,94,lampGold);
            PrintK(u+16,34,274,31,"NOTRUF    /    NORDKANTE",19,lampGold,true);
            PrintK(u+16,64,270,26,r.CanWinch?"U    ·    Winde übernehmen":RoundToInt(r.ToPost)+" m Luftlinie     /     M   Karte",18,chalk,true);
            PrintK(u+16,89,274,26,r.CanWinch?"Am Seil sichern und hochziehen":r.p.z<r.slotCentre.z?"Spalte umgehen oder J für Leiter":"Zur orangefarbenen Winde",17,glacial);
            return;
        }
        float x=W*.5f-205,y=H-172;
        bool stop=r.Loaded||r.Coming||r.strain>.74f;
        var tint=stop?lampGold:glacial;
        Paper(x,y,410,145,bunker);Paper(x,y,410,3,tint);
        PrintK(x+16,y+8,274,27,"SPALTENRETTUNG",18,chalk,true);
        PrintK(x+222,y+8,172,27,r.Remaining.ToString("F1")+" m  VERBLEIBEND",17,tint,true,TextAnchor.MiddleRight);
        Paper(x+15,y+39,380,5,rule);Paper(x+15,y+39,380*r.metresRaised/RidgeGame.LineDepth,5,glacial);
        string main=r.aidState==RidgeGame.AidState.Securing?"AUSSTIEG SICHERN":r.Loaded?"BÖE   /   G HALTEN":r.Coming?"BÖE NAHT   /   G HALTEN":stop?"G HALTEN   /   ENTLASTEN":
            (r.OneHand||r.nextGlove==0?"LINKE":"RECHTE")+" MAUSTASTE   ·   ZIEHEN";
        PrintK(x+7,y+47,396,37,main,22,tint,true,TextAnchor.MiddleCenter);
        PrintK(x+15,y+83,104,22,"SEILZUG",15,pale,true);
        Paper(x+93,y+90,302,8,rule);Paper(x+93,y+90,302*r.strain,8,r.strain>.74f?accent:tint);
        Paper(x+316,y+86,2,16,chalk);
        PrintK(x+15,y+108,380,28,r.QuickNote??"G    Bremsen       /       U    Winde verlassen",17,chalk,false,TextAnchor.MiddleCenter);
    }
}
