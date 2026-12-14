using UnityEngine;
using static UnityEngine.Mathf;
using State=RidgeGame.Relay;

public partial class Expedition {
    void TryRadio(){StartRidge(false,false,true);ridge.RadioStart();}
    void SignalHUD(RidgeGame r){
        float x=W-365,y=29;
        bool back=r.radio==State.Return;
        string time=RidgeGame.ClockString(Max(0,RidgeGame.Limit-r.radioTime));
        if(r.RadioOver){
            bool clear=r.radio==State.Clear;
            x=W*.5f-238;y=H*.21f;
            Paper(x,y,476,122,bunker);Paper(x,y,476,3,clear?glacial:lampGold);
            PrintK(x,y+11,476,36,clear?"FUNKVERBINDUNG GESICHERT":"FUNKFENSTER GESCHLOSSEN",25,clear?glacial:lampGold,true,TextAnchor.MiddleCenter);
            PrintK(x,y+47,476,27,RidgeGame.ClockString(r.radioTime)+"     /     "+r.bandLocks+" von 2 Kanälen",18,chalk,true,TextAnchor.MiddleCenter);
            PrintK(x,y+80,476,28,"U    Noch einmal       ·       ENTER    Hauptmenü",18,chalk,false,TextAnchor.MiddleCenter);
            return;
        }
        Paper(x,y,333,97,bunker);Paper(x,y,3,97,back?glacial:lampGold);
        PrintK(x+17,y+6,221,25,back?"02    /    RÜCKWEG":"01    /    EISTOR",18,back?glacial:lampGold,true);
        if(r.radioTrial)PrintK(x+227,y+6,87,25,time,19,chalk,true,TextAnchor.MiddleRight);
        string heading=back?"Zurück zum roten Rauch":r.radio==State.Tune?"Antenne ausrichten":r.AtTuner?"U    /    Sender bedienen":"Peilsignal unter dem Eis";
        PrintK(x+17,y+34,300,25,heading,19,chalk,true);
        var target=(back?r.flarePost:r.aerial)-r.p;
        var az=Repeat(Atan2(target.x,target.z)*Rad2Deg,360);
        string info=r.radio==State.Tune?"Zwei Frequenzen synchronisieren":RoundToInt(target.magnitude)+" m     ·     "+RidgeGame.BearingLabel(az)+"   "+(RoundToInt(az)%360).ToString("000")+"°";
        PrintK(x+17,y+62,300,24,info,16,glacial);
        if(r.radio!=State.Tune)return;
        x=W*.5f-232;y=H-197;
        Color key=r.Locked?glacial:lampGold;
        Paper(x,y,464,153,bunker);
        PrintK(x+20,y+8,240,28,"KANAL    0"+(r.bandLocks+1)+"   /   02",18,chalk,true);
        PrintK(x+224,y+8,220,28,r.Locked?"HALTEN":"SIGNAL SUCHEN",17,key,true,TextAnchor.MiddleRight);
        Paper(x+20,y+45,424,35,rule);
        for(int k=0;k<=32;k++)Paper(x+20+424*k/32f,y+45,1,k%4==0?15:8,chalk);
        Paper(x+20+424*(r.Channel-.091f),y+45,424*.182f,35,new Color(.14f,.74f,.81f,.47f));
        Paper(x+18+424*r.tuner,y+40,4,45,key);
        Paper(x+20,y+95,424,4,rule);Paper(x+20,y+95,424*Clamp01(r.lockTime/1.03f),4,glacial);
        PrintK(x,y+105,464,35,"A / D    Ins blaue Feld steuern     ·     U    Lösen",17,chalk,false,TextAnchor.MiddleCenter);
    }
}
