using UnityEngine;
using static UnityEngine.Mathf;

public partial class Expedition {
    static readonly Color chalk=new(.94f,.968f,.96f),lampGold=new(1,.663f,.254f),glacial=new(.455f,.88f,.94f);
    static readonly Color bunker=new(.018f,.045f,.066f,.91f),rule=new(.68f,.807f,.86f,.24f);
    static readonly string[] kits={"LEICHT","ALPIN","POLAR"};
    void TrailPanel(){
        var r=ridge;var d=r.logbook;
        float x=31,y=H-188;
        string yaw=RidgeGame.BearingLabel(r.view.yaw)+"   "+(RoundToInt(Repeat(r.view.yaw,360))%360).ToString("000")+"°";
        Paper(154,29,110,36,bunker);PrintK(154,29,110,36,yaw,18,chalk,true,TextAnchor.MiddleCenter);
        if(d.started){
            Paper(269,29,123,36,bunker);
            PrintK(269,29,123,36,RidgeGame.ClockString(d.ascentClock),18,lampGold,true,TextAnchor.MiddleCenter);
        }
        if(r.finder){
            var target=r.marked?r.mark:r.world.resting[r.Destination];
            var v=target-r.p;
            float bearing=Repeat(Atan2(v.x,v.z)*Rad2Deg,360);
            float angle=DeltaAngle(r.view.yaw,bearing);
            float k=W*.5f;
            Paper(k-158,29,316,65,bunker);
            string name=r.marked?"MARKE":RidgeWorld.SiteCodes[r.Destination];
            PrintK(k-144,30,290,33,name+"   /   "+RoundToInt(bearing)+"°     ·     "+(v.magnitude*.001f).ToString("F2")+" km Luftlinie",19,chalk,true,TextAnchor.MiddleCenter);
            Paper(k-134,76,268,1,pale);
            for(int j=-6;j<=6;j++)Paper(k+21*j,71,1,11,rule);
            Paper(k,68,2,18,chalk);
            Paper(k+Clamp(angle/90,-1,1)*134-3,70,7,14,lampGold);
        }
        Paper(x,y,250,154,bunker);
        Paper(x,y,3,154,glacial);
        PrintK(x+16,y+6,100,30,RidgeGame.TimeCode(r.hour*60+.0005f),22,chalk,true);
        PrintK(x+67,y+6,168,30,RoundToInt(r.Outside)+"°C   "+RidgeGame.BearingLabel(r.WindFrom)+"  "+r.WindSpeed+" km/h",17,glacial,false,TextAnchor.MiddleRight);
        Paper(x+16,y+39,218,1,rule);
        void Meter(int i,string name,float v,Color tint){
            float z=y+44+i*25;
            var c=v<24?accent:tint;
            PrintK(x+16,z,80,24,name,15,chalk,true);
            Paper(x+95,z+10,98,5,rule);Paper(x+95,z+10,98*Clamp01(v/100),5,c);
            PrintK(x+190,z,44,24,RoundToInt(v)+"",16,c,true,TextAnchor.MiddleRight);
        }
        Meter(0,"VITALITÄT",d.health,chalk);
        Meter(1,"AUSDAUER",100*(1-r.exertion),glacial);
        Meter(2,"WÄRME",d.heat,lampGold);
        Meter(3,"ATEM",d.air,glacial);
        float l=W-266;
        Paper(l,H-103,235,69,bunker);
        PrintK(l+15,H-100,210,30,"O    /    FLASCHE    "+RoundToInt(d.reserve*100/r.Capacity)+" %     "+(r.MaskOn?"AN":"AUS"),17,r.MaskOn?glacial:chalk,true);
        PrintK(l+15,H-70,210,30,"H    /    PROVIANT   × "+d.meals+"     ·     M   KARTE",16,pale);
        Paper(l,H-141,235,35,bunker);
        PrintK(l+15,H-138,211,28,r.VisibleWeather.ToUpperInvariant()+"     /     TAG "+(1+FloorToInt(d.minutes/1440))+"     ·     "+kits[d.gear],16,glacial,true);
        if(d.contract){
            Paper(l,H-179,235,35,bunker);
            PrintK(l+15,H-176,215,28,"FUNKNETZ     /     "+d.StationCount+" VON 5",16,lampGold,true);
        }
        if(d.picks||r.climbing){
            y-=36;
            Paper(x,y,250,32,bunker);
            string label=r.AnchoredRest?"H    /    TEE TRINKEN":d.picks?"I    /    EISGERÄTE AKTIV":"F    /    HALT LÖSEN";
            PrintK(x+15,y+1,228,29,label,17,r.AnchoredRest?lampGold:glacial,true);
        }
        if(r.CampNearby()>=0){
            y-=43;
            Paper(x,y,250,39,bunker);PrintK(x+15,y+2,230,35,r.AtTeaStove?"K   TEE       /       T   ZELT":"T    /    ZELT BETRETEN",19,lampGold,true);
        }
        if(r.TeaActive){
            y-=36;
            Paper(x,y,250,32,bunker);
            PrintK(x+15,y+1,226,29,"TEE    /    TEMPO +20 %     ·     "+CeilToInt(r.TeaLeft)+" s",16,lampGold,true);
        }
        if(r.glacierTrial&&!r.radioTrial&&!r.WorkingLine){
            Paper(l,H-179,235,33,bunker);
            PrintK(l+15,H-179,219,33,"F7   /   "+r.PreviewName,16,lampGold,true);
        }
        if(r.wipeClock>0){
            float q=(.53f-r.wipeClock)/.53f;
            Paper(0,H*(1-q),W,25,new Color(.73f,.86f,1,.18f*Sin(q*PI)));
        }
    }
    void CampPanel(){
        var r=ridge;var d=r.logbook;
        float x=62,y=(H-810)*.5f;
        Paper(0,0,554,H,new Color(.019f,.042f,.059f,.96f));
        Paper(554,0,1,H,new Color(.93f,.87f,.74f,.25f));
        PrintK(x,y+32,440,32,"K2     /     "+RidgeWorld.SiteCodes[r.shelter]+"      +      "+RoundToInt(r.p.y+4900)+" M",19,lampGold,true);
        PrintK(x-1,y+72,460,59,RidgeWorld.Stops[r.shelter].ToUpperInvariant(),r.shelter==1?39:49,chalk,true);
        PrintK(x,y+151,421,32,"WETTERFENSTER    /    TAG "+(1+FloorToInt(d.minutes/1440)),18,glacial,true);
        for(int j=0;j<4;j++){
            float m=d.minutes+j*60;
            float u=x+j*109;
            Paper(u,y+194,101,2,RidgeGame.WeatherAt(m)>.65f?accent:rule);
            PrintK(u,y+201,102,34,RidgeGame.TimeCode(m),24,chalk,true);
            PrintK(u,y+234,102,28,RidgeGame.Forecast(m),18,pale);
        }
        PrintK(x,y+290,440,29,"AUSRÜSTUNG    /    "+(d.gear==0?"TEMPO":d.gear==1?"ALLROUND":"KÄLTESCHUTZ"),18,glacial,true);
        for(int j=0;j<3;j++){
            float u=x+j*146;
            Paper(u,y+331,136,46,j==d.gear?lampGold:new Color(.09f,.16f,.19f));
            PrintK(u,y+331,136,46,kits[j],20,j==d.gear?ink:chalk,true,TextAnchor.MiddleCenter);
            if(!proof&&GUI.Button(new Rect(u,y+331,136,46),GUIContent.none,GUIStyle.none)){
                d.gear=j;d.reserve=Min(r.Capacity,d.reserve);d.meals=Min(r.MealLimit,d.meals);
                r.campNote="Ausrüstung gewählt   /   Mit Rast auffüllen";
            }
        }
        PrintK(x,y+387,458,33,"Flasche   "+RoundToInt(d.reserve)+" / "+r.Capacity+"     ·     Proviant   "+d.meals+" / "+r.MealLimit,20,chalk);
        PrintK(x,y+426,455,30,"Vitalität   "+RoundToInt(d.health)+" %     ·     Wärme   "+RoundToInt(d.heat)+" %",19,pale);
        if(ChartButton(x,y+481,205,48,"RAST   /   1 H"))r.Rest(60);
        if(ChartButton(x+217,y+481,211,48,"SCHLAF   /   6 H"))r.Rest(360);
        string radio=!d.contract?"AUFTRAG   /   WETTERNETZ":r.shelter==0?"FUNKNETZ   /   "+d.StationCount+" VON 5":(d.radio&(1<<r.shelter))==0?"WETTERDATEN SENDEN":"MESSUNG GESENDET";
        if(!d.contract&&r.shelter!=0)PrintK(x,y+544,455,49,"Auftrag im Basislager erhältlich",19,pale);
        else if(ChartButton(x,y+544,428,49,radio))r.Transmit();
        PrintK(x,y+609,464,32,r.campNote,18,lampGold);
        if(ChartButton(x,y+674,428,54,"T    /    SPEICHERN UND AUFBRECHEN",true))r.CampMode(false);
        PrintK(x,y+744,451,32,"Rast füllt die Flasche und den Proviant auf.",18,pale);
        Paper(W-261,H-77,229,42,bunker);
        PrintK(W-245,H-76,202,39,"DRAUSSEN    /    "+RoundToInt(r.Outside)+"°C",18,chalk,true);
    }
}
