using UnityEngine;
using System;
using System.IO;
using static UnityEngine.Mathf;
using static Route;

public partial class Expedition {
    Font title,regular;
    Texture2D cover,fade,atlas;
    int page;
    readonly string[] ids={"E1","E2","E3","E4","E5","D1","D2","D3","D4"};
    readonly string[] names={"Vom Gletscher ins erste Lager","Die Mischwand","Schneebecken und Windgrat","Eistürme und breite Schulter","Bottleneck und Gipfelgrat","Die Spaltenleiter","Wand und Quersattel","Das Bottleneck","Unter dem Sérac"};
    readonly string[] notes={
        "Basislager  /  Moränenbogen  /  Spaltenleiter oder Felsrippe  /  Eisterrasse  /  Lager 1",
        "Lager 1  /  Schwarzes Band  /  Mischwand oder Felsbänder  /  Quersattel  /  Schrägplatte  /  Lager 2",
        "Lager 2  /  Windkante  /  Schneebecken oder Windgrat  /  Geländemulde  /  Sattelvorfeld  /  Lager 3",
        "Lager 3  /  Felskanzel  /  Eistürme oder Schuttbänder  /  Zwischenbank  /  Breite Schulter  /  Lager 4",
        "Lager 4  /  Felsnische  /  Bottleneck oder Mischgrat  /  Oberer Sattel  /  Gipfel",
        "Auf beiden Seiten der Spalte liegen gelbe Auflagen. Mit G setzt du die Leiter. Der Felsweg umgeht die Spalte.",
        "Die hellen Eisrinnen und dunklen Felsstufen treffen am Quersattel aufeinander.",
        "Zwei steile Stufen führen von der Felsnische zum Einstieg in die Traverse.",
        "Der schmale Quergang unter dem Überhang mündet in den oberen Sattel."};
    static readonly Color ink=new(.028f,.072f,.115f), white=new(.966f,.981f,1),
        accent=new(1,.49f,.19f), pale=new(.73f,.84f,.89f),cyan=new(.34f,.89f,.95f);
    float W,H,scale;
    GUIStyle label;
    void InitUI(){
        title=Resources.Load<Font>("BarlowCondensed-Bold");
        regular=Resources.Load<Font>("BarlowCondensed-SemiBold");
        cover=Resources.Load<Texture2D>("E1");atlas=cover;
        fade=new Texture2D(256,1,TextureFormat.RGBA32,false);fade.wrapMode=TextureWrapMode.Clamp;
        for(int i=0;i<256;i++){float f=i/255f;fade.SetPixel(i,0,new Color(1,1,1,1-SmoothStep(0,1,f)));}
        fade.Apply();
    }
    void Text(float x,float y,float w,float h,string text,int size,Color color,bool bold=false,TextAnchor align=TextAnchor.MiddleLeft){
        label??=new GUIStyle(GUI.skin.label){padding=new RectOffset(),clipping=TextClipping.Clip};
        label.font=bold?title:regular;label.fontSize=size;label.normal.textColor=color;
        label.alignment=align;label.wordWrap=false;
        GUI.Label(new Rect(x,y,w,h),text,label);
    }
    static void RectF(float x,float y,float w,float h,Color c,Texture tex=null){
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),tex?tex:Texture2D.whiteTexture);GUI.color=Color.white;
    }
    bool Btn(float x,float y,float w,float h,string text,bool primary=false){
        var r=new Rect(x,y,w,h);bool over=r.Contains(Event.current.mousePosition);
        RectF(x,y,w,h,over?white:primary?accent:new Color(.082f,.14f,.19f,.95f));
        var c=over||primary?ink:white;
        Text(x+20,y,w-42,h,text,22,c,true);
        Text(x+w-34,y,28,h,"›",29,c,true);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void Photo(Texture2D tex){
        GUI.DrawTexture(new Rect(0,0,W,H),tex,ScaleMode.ScaleAndCrop);
        RectF(0,0,W,H,new Color(.015f,.059f,.105f,.115f));
    }
    void Page(int amount){
        page=(page+amount+9)%9;atlas=Resources.Load<Texture2D>(ids[page]);
    }
    void Visit(ScreenMode next){previous=mode;Open(next);}
    void OnGUI(){
        scale=Min(Screen.width/1440f,Screen.height/810f);W=Screen.width/scale;H=Screen.height/scale;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        if(ridge!=null){RidgeOverlay();return;}
        float y=(H-810)*.5f, x=Max(72,(W-1440)*.5f+72);
        if(mode==ScreenMode.Start){
            Photo(cover);RectF(0,0,Max(W*.68f,x+720),H,new Color(.012f,.049f,.09f,.99f),fade);
            RectF(x,y+76,46,4,accent);Text(x+60,y+59,520,38,"KARAKORAM     /     K2      +      35° 53′ N     76° 30′ E",19,white);
            Text(x-4,y+118,712,127,"SUMMIT",128,white,true);
            Text(x-4,y+215,740,127,"WHITEOUT",128,white,true);
            Text(x,y+355,702,37,"K2    /    ABRUZZENGRAT     +     EXPEDITION  8.611 M",23,white,true);
            if(confirm){Confirm();return;}
            bool exists=File.Exists(save);
            bool saved=File.Exists(RidgeGame.PathFor(false));
            bool k2=File.Exists(RidgeGame.LastExpedition(false));
            if(Btn(x,y+425,360,56,"K2   /   EXPEDITION STARTEN",true))StartRidge(false,false,true);
            if(Btn(x+373,y+540,329,45,"F9    /    GLETSCHER TESTEN"))TryGlacier();
            if(Btn(x+373,y+644,329,45,"F11    /    FUNK IM EISTOR",true))TryRadio();
            if(Btn(x+373,y+592,329,45,"F10    /    SPALTENRETTUNG",true))TryRescue();
            if(k2&&Btn(x+373,y+425,329,56,"K2 FORTSETZEN"))StartRidge(true,false,true);
            if(Btn(x,y+488,360,45,"ÜBUNGSGRAT"))StartRidge(false);
            if(saved&&Btn(x+373,y+488,329,45,"ÜBUNG FORTSETZEN"))StartRidge(true);
            float row=y+540;
            if(Btn(x,row,360,45,exists?"LANGE ETAPPE   /   FORTSETZEN":"LANGE ETAPPE   /   LAGER 1"))Begin(exists);
            if(exists){row+=52;if(Btn(x,row,360,45,"LANGE ETAPPE NEU STARTEN")){previous=mode;confirm=true;}}
            if(Btn(x,row+52,360,45,"ATLAS   /   LANGE ETAPPE"))Visit(ScreenMode.Atlas);
            if(Btn(x,row+104,360,45,"BEENDEN"))Application.Quit();
            if(Btn(x+373,y+696,329,45,"F5    /    TEST AB LAGER I"))StartCampTest();
            Text(x,y+758,634,25,"T    LAGER     /     M    KARTE     /     B    PEILUNG     +     0.12",17,pale);
        }
        else if(mode==ScreenMode.Atlas){
            RectF(0,0,W,H,ink);
            float width=Min(W-136,(H-200)*16/9),left=(W-width)/2;
            Text(left,14,width,60,"ROUTENATLAS     /     "+ids[page]+"     "+names[page].ToUpperInvariant(),32,white,true);
            Text(left,18,width,54,page==0||page==5?"ETAPPE 01    ·    SPIELBAR":"KONZEPT    ·    VORSCHAU",19,accent,true,TextAnchor.MiddleRight);
            GUI.DrawTexture(new Rect(left,84,width,H-200),atlas,ScaleMode.ScaleToFit);
            Text(left,H-112,width,39,notes[page],21,white);
            if(Btn(left,H-64,140,45,"ZURÜCK"))Open(previous);
            Text(W*.5f-110,H-61,220,39,(page+1).ToString("00")+"    /    09",20,pale,false,TextAnchor.MiddleCenter);
            if(Btn(left+width-329,H-64,151,45,"VORHERIGES"))Page(-1);
            if(Btn(left+width-170,H-64,170,45,"NÄCHSTES",true))Page(1);
        }
        else if(mode==ScreenMode.Help){
            Photo(Resources.Load<Texture2D>("D1"));
            RectF(0,0,x+980,H,new Color(.016f,.049f,.091f,.98f));
            Text(x,y+36,900,62,"AUSRÜSTUNG & STEUERUNG",43,white,true);
            string[] keys={"W A S D   /   MAUS","UMSCHALT   /   LEER","F   /   R","E + BEWEGUNG","G","M   /   L","C   /   MAUSRAD","V   /   H","T","ESC   /   F1"};
            string[] info={"Gehen und umsehen. Richte den Blick in Gehrichtung.","Schneller gehen. Leertaste beim Gehen hilft, die Spur zu halten.","Steigeisen anlegen. Am Wandfuß oder oben ein Fixseil setzen.","Auf- oder abklettern. Am Seil hängend mit E zum Stand zurück.","Zwischen den gelben Auflagen die Leiter ausklappen.","Eigene gelbe Fahne setzen. Stirnlampe ein- oder ausschalten.","Ich- und Außenansicht wechseln. Kameraabstand einstellen.","Wetter wechseln. Am Zelt aufwärmen und auf klare Sicht warten.","Umkehren. Auch eine frühzeitige sichere Rückkehr zählt.","Pause oder Hilfe. Die Zwischenstände werden automatisch gesichert."};
            for(int i=0;i<keys.Length;i++){
                RectF(x,y+120+i*49,893,1,new Color(.32f,.47f,.57f,.5f));
                Text(x,y+120+i*49,204,48,keys[i],21,accent,true);
                Text(x+210,y+120+i*49,720,48,info[i],21,white);
            }
            Text(x,y+616,920,37,"W + Leertaste folgt der Spur. An der Gabelung zusätzlich A oder D halten.",22,pale);
            Text(x,y+651,920,37,"Klettern geht schneller mit abwechselnden Mausklicks links und rechts. Pausen geben Kraft.",21,pale);
            if(Btn(x,y+710,278,52,"ZURÜCK",true))Open(previous);
        }
        else if(mode==ScreenMode.Pause){
            RectF(0,0,W,H,new Color(.012f,.038f,.073f,.7f));
            Text(x,y+74,650,91,"RAST",84,white,true);
            Text(x,y+172,690,42,"Letzter Stand   /   "+Sector(rec.checkpoint,side)+"     •     "+Clock(rec.elapsed),23,white);
            if(Btn(x,y+244,374,52,"WEITER",true))Open(ScreenMode.Playing);
            if(Btn(x,y+304,374,49,"AUSRÜSTUNG & STEUERUNG"))Visit(ScreenMode.Help);
            if(Btn(x,y+361,374,49,"ROUTENATLAS"))Visit(ScreenMode.Atlas);
            if(Btn(x,y+418,374,49,fast?"GEHTEMPO    /    SCHNELL":"GEHTEMPO    /    NORMAL"))fast=!fast;
            if(Btn(x,y+475,374,49,lowSnow?"SCHNEEFALL    /    REDUZIERT":"SCHNEEFALL    /    NORMAL"))lowSnow=!lowSnow;
            if(Btn(x,y+532,374,49,muted?"TON    /    AUS":"TON    /    AN")){muted=!muted;AudioListener.volume=muted?0:1;}
            if(Btn(x,y+589,374,49,"LETZTEN STAND LADEN"))Begin(true);
            if(Btn(x,y+646,374,49,"ZUM HAUPTMENÜ")){Save();Open(ScreenMode.Start);}
        }
        else if(mode==ScreenMode.Finish){
            Photo(cover);RectF(0,0,W,H,new Color(.015f,.055f,.092f,.77f));
            Text(x,y+107,600,45,"ETAPPE   01     /     EXPEDITIONSBERICHT",23,accent,true);
            Text(x,y+152,1050,112,rec.camp?"LAGER 1 UND ZURÜCK":"SICHER UMGEKEHRT",86,white,true);
            string[] stats={"Höchster Punkt     /     "+Altitude(rec.top),"Aufstieg     /     "+Line(rec.ascent)+"     •     "+Clock(rec.upTime),"Abstieg     /     "+Line(rec.descent)+"     •     "+Clock(rec.elapsed-rec.upTime),"Kletterzeit     /     "+Clock(rec.climbTime)+"      •      Stürze     /     "+rec.falls,"Gesamt     /     "+Clock(rec.elapsed)+"     •     Basislager erreicht"};
            for(int i=0;i<stats.Length;i++)Text(x,y+297+i*55,850,48,stats[i],30,white);
            if(Btn(x,y+625,334,55,"HAUPTMENÜ",true))Open(ScreenMode.Start);
        }
        else HUD();
        if(noticeTime>0&&(mode==ScreenMode.Playing||mode==ScreenMode.Start)){
            RectF(W/2-330,31,660,44,new Color(.022f,.069f,.103f,.86f));
            Text(W/2-320,31,640,44,notice,21,white,false,TextAnchor.MiddleCenter);
        }
    }
    bool confirm;
    void Confirm(){
        RectF(0,0,W,H,new Color(.01f,.035f,.064f,.95f));
        Text(W/2-300,H/2-82,600,62,"Gespeicherten Stand ersetzen?",37,white,true);
        if(Btn(W/2-300,H/2,271,55,"ABBRECHEN"))confirm=false;
        if(Btn(W/2,H/2,300,55,"NEU STARTEN",true)){confirm=false;Begin(false);}
    }
    static string Clock(float sec)=>TimeSpan.FromSeconds(sec).ToString(@"hh\:mm\:ss");
    string Altitude(float y)=>(5000+RoundToInt(y/stageMax*1050))+" m";
    static string Line(int i)=>i<0?"Spaltenleiter":i>0?"Felsrippe":"Moränenbogen";
    void HUD(){
        Color panel=new Color(.018f,.055f,.093f,.87f);
        RectF(30,29,278,93,panel);RectF(30,29,4,93,accent);
        Text(50,39,240,24,"01    /    "+(down?"ZUM BASISLAGER":"NACH LAGER 1"),17,accent,true);
        Text(49,61,254,51,Sector(pos.z,side),34,white,true);
        RectF(W-250,29,220,67,panel);
        Text(W-234,35,100,51,Altitude(pos.y),29,white,true);
        Text(W-132,35,90,51,conditions[weatherIndex],19,white,false,TextAnchor.MiddleRight);
        RectF(30,H-114,248,84,panel);
        Text(47,H-104,75,27,"KRAFT",17,white,true);Text(47,H-70,74,27,"WÄRME",17,white,true);
        for(int i=0;i<2;i++){
            float v=i==0?stamina:heat;RectF(119,H-94+i*34,139,7,new Color(.31f,.37f,.42f));
            RectF(119,H-94+i*34,139*v/100,7,v<26?accent:i==0?cyan:white);
        }
        RectF(W-273,H-114,243,84,panel);
        Text(W-255,H-104,216,31,rec.crampons?"F   STEIGEISEN   /   AN":"F   STEIGEISEN   /   AUS",19,rec.crampons?cyan:white,true);
        Text(W-255,H-71,210,29,(lamp?"L   LICHT AN":"L   LICHT AUS")+"       F1   HILFE",17,pale);
        string prompt=safeHang?"E   Am Seil zurückziehen":hint;
        if(prompt!=""&&fallTime<=0){
            RectF(W/2-315,H-91,630,55,panel);RectF(W/2-315,H-91,4,55,accent);
            Text(W/2-309,H-91,618,55,prompt,22,white,false,TextAnchor.MiddleCenter);
        }
    }
}
